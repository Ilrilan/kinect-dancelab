// Shots/GameShots.cs — снимки состояний (--game-state, --gesture-shot, --tutorial-shot) и тур снимков.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>
        /// Снимок жеста (specs/player/trial-gesture-menu.md, редакция 2, S83): демо-человек наводит руку
        /// на кнопку с таким текстом: курсор под рукой, ореолы всех целей показаны, ореол кнопки выбран.
        /// Часы жестов останавливаются, чтобы слой не менялся до снимка.
        /// </summary>
        private void ApplyGestureShot(string buttonText)
        {
            var root = preGame.GestureRoot;
            shell.UpdateLayout();
            var button = root == null ? null : FindButtonByText(root, buttonText);
            if (button == null)
            {
                SetStatus("Снимок жеста: кнопка «" + buttonText + "» не найдена.");
                return;
            }

            var aim = GestureAimAt(button);
            DriveGestures(GesturePointAt(aim.X, aim.Y), 9);
            Checks.SetGesturesFrozen(true);
        }


        /// <summary>
        /// Снимок шага обучения (specs/player/trial-gesture-menu.md, S83, редакция 2; редакция 3,
        /// T109ze: добавлен tutorial-stop; S157, T157: шаги новых способов tutorial-sidearm,
        /// tutorial-foot, tutorial-hold): шаг по имени состояния, наставник на 0.3 секунде
        /// показа, часы потом стоят.
        /// </summary>
        private void ApplyTutorialShot(string state)
        {
            var step = state == "tutorial-point" ? TutorialStep.Point
                : state == "tutorial-nod" ? TutorialStep.Nod
                : state == "tutorial-sidearm" ? TutorialStep.SideArm
                : state == "tutorial-foot" ? TutorialStep.Foot
                : state == "tutorial-hold" ? TutorialStep.Hold
                : state == "tutorial-shake" ? TutorialStep.Shake
                : TutorialStep.Stop;
            var shift = GestureLeader.HeadShift(step, 0.3);
            // наставник шага остановки стоит в позе остановки, как в потоке обучения (S137, T109ze)
            var leader = step == TutorialStep.Stop ? StopPoseDemo.Pose() : GestureLeader.PoseAt(step, 0.3);
            preGame.SetConfirmMethods(tutorial.StepMethodsMask(step)); // подсказка снимка — по маске шага, как в настоящем потоке (T157b, T157c)
            preGame.Show(PreGameScreen.Tutorial);
            preGame.ShowTutorial(step, leader, null, shift.XM, shift.YM, 0.3);
            Checks.SetGesturesFrozen(true);
            tutorialFrozen = true;
        }


        /// <summary>Визуальная приёмка: --shot файл.png [--shot-after сек], после снимка окно закрывается.</summary>
        private async Task ShotIfRequested()
        {
            var shot = opts.ShotPath;
            if (shot == null)
            {
                return;
            }

            await Task.Delay(TimeSpan.FromSeconds(opts.ShotAfterSec));
            var full = Path.IsPathRooted(shot) ? shot : Path.Combine(RepoRoot(), shot);
            ApplyGameStateForShot();
            // слой должен успеть разложиться и доиграть анимацию, иначе на снимке его нет (S57)
            await Task.Delay(TimeSpan.FromMilliseconds(600));
            SavePng(full);
            Close();
        }


        /// <summary>Состояние игрового экрана на снимке (S57, --game-state): пауза, отсчёт, карточка результатов или меню ракурса.</summary>
        private void ApplyGameStateForShot()
        {
            switch (opts.GameState)
            {
                case "pause":
                    // пауза открывает меню паузы (S103, T109le): планшет с четырьмя кнопками
                    if (mediaOk && !paused)
                    {
                        Checks.StagePlay(PlaySteps.PauseMenu); // шаг меню паузы: признак «меню открыто» выводится из шага (C1c-1)
                        media.Pause();
                    }
                    UpdatePlayButton();
                    SetPauseMenu(true);
                    break;
                case "pause-menu":
                    // то же состояние под явным именем (S103, T109le)
                    if (mediaOk && !paused)
                    {
                        Checks.StagePlay(PlaySteps.PauseMenu); // шаг меню паузы: признак «меню открыто» выводится из шага (C1c-1)
                        media.Pause();
                    }
                    UpdatePlayButton();
                    SetPauseMenu(true);
                    break;
                case "camera-view-pause":
                case "camera":
                    // экран положений на паузе (S148, T109le; прежнее имя camera — экран
                    // положений вместо кольца): пауза с меню и поверх — экран «Ракурс»
                    if (mediaOk && !paused)
                    {
                        Checks.StagePlay(PlaySteps.PauseMenu); // шаг меню паузы: признак «меню открыто» выводится из шага (C1c-1)
                        media.Pause();
                    }
                    UpdatePlayButton();
                    SetPauseMenu(true);
                    attemptFeature.PauseCameraOpen(); // снимок: экран положений на стоящей паузе (B7c: совместимый вход снят, шаг автомата ставит следующая строка, C1c-1)
                    Checks.StagePlay(PlaySteps.PauseCamera); // шаг экрана «Ракурс» над меню: признак меню выводится из шага (C1c-1)
                    break;
                case "two-views":
                case "two-views-no-video":
                    // два ракурса эталона на снимке (S131-S133, T109zb): панель показывается даже
                    // без --views 2; no-video отличается записью без файла видео — второй вид
                    // сам уходит в призрак (ApplySecondViewSource), носитель на паузе для снимка
                    SetViewCount(2);
                    if (mediaOk && !paused)
                    {
                        Checks.StagePlay(PlaySteps.Paused);
                        media.Pause();
                    }

                    UpdatePlayButton();
                    break;
                case "countdown":
                    StartAttempt();
                    Checks.StagePlay(PlaySteps.Countdown);
                    countdownText.Text = "3";
                    game.ShowCountdown(3);
                    break;
                case "final":
                    if (mediaOk && !paused)
                    {
                        Checks.StagePlay(PlaySteps.Paused);
                        media.Pause();
                    }
                    ShowFinalOverlay();
                    Checks.StagePlay(PlaySteps.Final); // шаг итога ставит проверка после ShowFinalOverlay (B7c, C0)
                    break;
                case "gesture-pause":
                {
                    // снимок жеста на паузе (S83, редакция 2; T109le): курсор под рукой на
                    // «К треках» меню паузы, ореолы целей показаны, часы жестов потом стоят
                    if (mediaOk && !paused)
                    {
                        Checks.StagePlay(PlaySteps.PauseMenu); // шаг меню паузы: признак «меню открыто» выводится из шага (C1c-1)
                        media.Pause();
                    }

                    UpdatePlayButton();
                    SetPauseMenu(true);
                    shell.UpdateLayout();
                    var tracks = FindButtonByText(game.PauseMenuRoot!, "К трекам");
                    if (tracks != null)
                    {
                        var aim = GestureAimAt(tracks);
                        DriveGestures(GesturePointAt(aim.X, aim.Y), 9);
                        Checks.SetGesturesFrozen(true);
                    }

                    break;
                }
                case "stop-pose":
                    // поза остановки на снимке (S101, T109le): трек идёт, синтетический кадр
                    // StopPoseDemo.Pose() уже подан при старте окна (удержание идёт с открытия
                    // носителя) — к моменту снимка до паузы остаётся мало; пауза с меню придёт
                    // через HoldSec после старта удержания
                    if (mediaOk && paused)
                    {
                        Checks.StagePlay(PlaySteps.Playing);
                        media.Play();
                    }
                    UpdatePlayButton();
                    break;
                case "start-gate":
                    // Ожидание начальной позы (S104, T109n; T109lm по снимку): суррогат сессии
                    // и кадр эталона из середины танца как кадр игрока — тот же приём, что в
                    // блоке ожидания RunUiRegression и правка T109lk: стойка StopPoseDemo
                    // проходит правило «встал» по среднему отклонению и закрывала ожидание
                    // отсчётом. Ожидание открыто, носитель на нуле и стоит, отсчёта нет,
                    // подсказку называет несовпадающие конечности на каждом тике
                    // UpdateStartGateTick
                    startGateSessionDemo = true;
                    startGateDemoFrame = track!.Sample(TrackDurationSec() * 0.5);
                    RestartFromZero(viaStartGate: true);
                    Checks.StagePlay(PlaySteps.WaitStartPose); // шаг ожидания: признак ожидания выводится из шага (C1c-1)
                    UpdateStartGateTick();
                    UpdatePlayButton();
                    break;
                case "preview":
                    // Режим показа (S106, T109o2): носитель уже играет с нуля (прямой пуск без
                    // состояния — запись грузится при старте окна), надпись «Показ» и кнопка
                    // «Остановить показ»; оценка не считается (сенсора на снимке нет)
                    Checks.StagePlay(PlaySteps.Preview);
                    game.SetPreview(true);
                    break;
                case "settings-methods":
                    // Снимок страницы «Способы подтверждения» настроек (S156, S157, T157):
                    // экран открывается программно, без жеста, затем — вторая страница кнопкой «›» полосы
                    preGame.Show(PreGameScreen.Settings);
                    preGame.SettingsMethodsForwardButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    break;
            }

            UpdateGameChrome(ClockSeconds());
        }


        /// <summary>
        /// Тур ракурсов (S34, T35, часть 2): один запуск без сенсора обходит камеры записи с файлами,
        /// на каждый момент и множитель «Кадр» ставит видео на паузу, прокручивает сглаживание кадра
        /// с шагом тика за 3 с до момента, снимает панели видео и сцены в лист «девять ракурсов»
        /// sheet-z&lt;Z&gt;-t&lt;T&gt;.png и пишет строку числового отчёта в tour.tsv; ход тура — в tour.log.
        /// Таймер окна остановлен: кадр, призрак и HUD обновляются только командами тура.
        /// TourExitCode: 0 — PASS, 1 — FAIL; окно закрывается в конце тура.
        /// </summary>
        private async Task RunTourAsync()
        {
            var inv = CultureInfo.InvariantCulture;
            var seqDir = RepoPath(Path.Combine(opts.Tour!, opts.Seq));
            var logPath = Path.Combine(seqDir, "tour.log");
            var tsvPath = Path.Combine(seqDir, "tour.tsv");
            var log = new List<string>();
            var failures = new List<string>();

            // старый tour.log удаляется до первых записей в лог: ранние WARN этого запуска
            // не должны дописаться в файл прошлого прогона и потеряться при удалении
            if (File.Exists(logPath))
            {
                File.Delete(logPath);
            }

            // лог пишется построчно, порциями по несколько строк
            void FlushLog()
            {
                if (log.Count > 0)
                {
                    File.AppendAllLines(logPath, log);
                    log.Clear();
                }
            }

            void Say(string line)
            {
                log.Add(line);
                if (log.Count >= 4)
                {
                    FlushLog();
                }
            }

            try
            {
                if (track == null)
                {
                    // каталог записи не создаётся: своего лога у записи нет, строка провала
                    // идёт в журнал ошибок набора каталога тура
                    TourExitCode = 1;
                    File.AppendAllText(
                        RepoPath(Path.Combine(opts.Tour!, "tour-set-errors.log")),
                        opts.Seq + ": RESULT: FAIL: эталон не загрузился" + Environment.NewLine);
                    Close();
                    return;
                }

                Directory.CreateDirectory(seqDir); // каталог записи только при загрузившемся эталоне

                timer.Stop();
                if (uiMode != UiMode.Debug) { SetUiMode(UiMode.Debug); } // тур всегда работает в отладке (S57)
                Checks.StagePlay(PlaySteps.Paused);
                media.Pause();
                UpdatePlayButton();
                if (speedSoundFile != null)
                {
                    speedMedia.Pause(); // тур ставит носитель на паузу — и второй (T106b); тиков нет
                }

                var canonicalPath = Path.Combine(RepoRoot(), "data", "derived", "trial", opts.Seq + ".canonical.json");
                var source = ReadCanonicalSource(canonicalPath);

                // моменты тура: из --tour-times либо пять равномерных точек от длительности эталона
                // (последний кадр track.Frames; совсем короткая запись — минимум 0.4 с)
                var duration = track.Frames.Count > 0 ? track.Frames[track.Frames.Count - 1].TSec : 0;
                if (duration < 0.4)
                {
                    duration = 0.4;
                }

                var moments = opts.TourTimes ?? TourSchedule.Times(duration, 5);
                var zooms = opts.TourZooms ?? new double[] { 1.0, 2.0, 3.0 };
                Say("seq=" + opts.Seq + " source=" + source + " moments=" + JoinNums(moments, inv) + " zooms=" + JoinNums(zooms, inv));

                // камеры с файлами видео: имя track.Video с заменённым кодом камеры (как в SwitchAngle)
                var camFiles = new List<(string Cam, string VideoPath)>();
                var videoName = track.Video;
                if (videoName != null && Regex.IsMatch(videoName, "c\\d\\d"))
                {
                    var camMatch = Regex.Match(videoName, "c\\d\\d");
                    for (var i = 1; i <= 9; i++)
                    {
                        var cam = "c" + i.ToString("00", inv);
                        var name = videoName.Remove(camMatch.Index, camMatch.Length).Insert(camMatch.Index, cam);
                        var path = FindVideo(name);
                        if (path == null)
                        {
                            Say("WARN камера " + cam + ": нет файла видео");
                            continue;
                        }

                        camFiles.Add((cam, path));
                    }
                }
                else
                {
                    for (var i = 1; i <= 9; i++)
                    {
                        Say("WARN камера c" + i.ToString("00", inv) + ": нет файла видео");
                    }
                }

                var noVideo = camFiles.Count == 0;
                if (noVideo)
                {
                    Say("видео нет ни у одной камеры: тур без видео, сцена в запасном широком виде");
                }

                // каждый запуск тура начинает отчёт заново: заголовок tour.tsv пишется всегда,
                // tour.log удалён в начале метода, чтобы дописывание строк шло с начала
                File.WriteAllText(tsvPath, string.Join("\t", TourTsvColumns) + Environment.NewLine);

                // кадры листов по ключу (момент, множитель), собираются за весь обход камер
                var shots = new Dictionary<(double T, double Z), List<(string Cam, BitmapSource? Video, BitmapSource Scene)>>();

                foreach (var (cam, videoPath) in camFiles)
                {
                    currentCamera = cam;
                    ghost.CameraYawRad = YawRad(cam);
                    Checks.SetMediaOk(false);
                    media.Source = new Uri(videoPath);
                    media.Play();
                    var opened = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15));
                    if (!opened)
                    {
                        Say("FAIL камера " + cam + ": видео не открылось за 15 с");
                        failures.Add("камера " + cam + ": видео не открылось за 15 с");
                        continue;
                    }

                    media.Pause();
                    var rows = new List<string>();
                    foreach (var t in moments)
                    {
                        var waited = await SeekTourMomentAsync(t, noVideo);
                        if (waited > 750)
                        {
                            Say("кадр ждал " + waited + " мс (" + cam + ", t=" + t.ToString(inv) + ")");
                        }

                        foreach (var z in zooms)
                        {
                            rows.Add(await TourZoomStepAsync(cam, t, z, source, noVideo, shots));
                        }

                        FlushLog();
                    }

                    File.AppendAllLines(tsvPath, rows);
                    var minOpaque = MinSceneOpaquePx(rows);
                    Say("камера " + cam + ": " + moments.Count + " моментов, " + zooms.Count + " зумов, "
                        + rows.Count + " строк, sceneOpaquePx минимум " + minOpaque.ToString(inv));
                    if (minOpaque == 0)
                    {
                        failures.Add("камера " + cam + ": кадр сцены пуст");
                    }
                }

                if (noVideo)
                {
                    // режим без видео: строки по (момент, множитель) с пустым cam и пустыми столбцами рамки
                    var rows = new List<string>();
                    foreach (var t in moments)
                    {
                        var waited = await SeekTourMomentAsync(t, noVideo);
                        foreach (var z in zooms)
                        {
                            rows.Add(await TourZoomStepAsync(string.Empty, t, z, source, noVideo, shots));
                        }

                        FlushLog();
                    }

                    File.AppendAllLines(tsvPath, rows);
                    Say("без видео: " + moments.Count + " моментов, " + zooms.Count + " зумов, " + rows.Count + " строк");
                }

                FlushLog();

                // листы после обхода всех камер: сетка 3 на 3 по камерам на каждый (момент, множитель)
                foreach (var t in moments)
                {
                    foreach (var z in zooms)
                    {
                        if (shots.TryGetValue((t, z), out var cells) && cells.Count > 0)
                        {
                            SaveTourSheet(seqDir, opts.Seq, source, t, z, cells, inv);
                        }
                    }
                }

                TourExitCode = failures.Count == 0 ? 0 : 1;
                Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            }
            catch (Exception ex)
            {
                TourExitCode = 1;
                Say("RESULT: FAIL: " + ex.GetType().Name + ": " + ex.Message);
            }

            try
            {
                FlushLog();
            }
            catch (Exception)
            {
                TourExitCode = 1; // лог не записался: вердикт тура недоказуем, считаем тур проваленным
            }

            Close();
        }


        /// <summary>Перемотка тура (S34) на момент с ожиданием смены кадра видео: после перемотки
        /// тур ждёт смены кадра видео (S34, с 2026-12-14: тур run3 снял в одном ракурсе кадр
        /// предыдущего момента), снимки панели каждые 250 мс, не дольше 2000 мс, продолжать после
        /// первого отличного снимка. Возвращает, сколько миллисекунд ждали после перемотки
        /// (0 без видео). Вызывается один раз на (камера, момент); зумы момента обходятся
        /// без повторной перемотки.</summary>
        private async Task<int> SeekTourMomentAsync(double t, bool noVideo)
        {
            if (noVideo)
            {
                return 0;
            }

            var before = CaptureElement(videoPanel);
            var beforeHash = before == null ? 0 : ImageHash(before);

            var sw = System.Diagnostics.Stopwatch.StartNew();
            media.Position = TimeSpan.FromSeconds(t);
            while (sw.ElapsedMilliseconds < 2000)
            {
                await Task.Delay(250);
                var now = CaptureElement(videoPanel);
                if (now != null && ImageHash(now) != beforeHash)
                {
                    break; // кадр сменился
                }
            }

            return (int)sw.ElapsedMilliseconds;
        }


        /// <summary>Дёшевый хеш пикселей снимка для сравнения двух кадров одной панели: снимок
        /// приводится к Bgra32 (FormatConvertedBitmap, если формат другой), пиксели копируются в
        /// массив байт, FNV-1a по каждому четвёртому байту (синий канал — содержимое кадра, альфа у
        /// непрозрачного рендера постоянна и смены кадра не покажет); любое исключение даёт 0.</summary>
        private static int ImageHash(BitmapSource bmp)
        {
            try
            {
                if (bmp.Format != PixelFormats.Bgra32)
                {
                    bmp = new FormatConvertedBitmap(bmp, PixelFormats.Bgra32, null, 0);
                }

                var pixels = new byte[bmp.PixelWidth * bmp.PixelHeight * 4];
                bmp.CopyPixels(pixels, bmp.PixelWidth * 4, 0);
                unchecked
                {
                    var hash = (int)2166136261;
                    for (var i = 0; i < pixels.Length; i += 4)
                    {
                        hash = (hash ^ pixels[i]) * 16777619;
                    }

                    return hash;
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }


        /// <summary>Шаг тура на (камера, момент, множитель) после перемотки момента: множитель
        /// слайдера, прогон сглаживания (свежий FrameFollower, сброс кадра сцены, 90 тиков
        /// по 1/30 с от t−3 с), HUD и компоновка, снимки панелей видео и сцены в shots, строка отчёта.</summary>
        private async Task<string> TourZoomStepAsync(string cam, double t, double z, string source, bool noVideo,
                Dictionary<(double T, double Z), List<(string Cam, BitmapSource? Video, BitmapSource Scene)>> shots)
        {
            var inv = CultureInfo.InvariantCulture;

            zoomSlider.Value = z;

            // прогон сглаживания: свежий следящий кадр, сброс кадра сцены, тики от t−3 с до t
            follower = new FrameFollower(camTracks);
            ghost.ResetFrame();
            var last = (Zoom: 1.0, PanX: 0.0, PanY: 0.0, Box: default(ScreenBox));
            for (var k = 0; k <= 89; k++)
            {
                var tt = Math.Max(0, t - 3.0 + k / 30.0);
                last = StepVideoFrame(tt);
                ghost.SetReference(track!.Sample(tt));
            }

            UpdateHud(t);
            UpdateLayout();

            // GhostCanvas не успевает отрисоваться до снимка: ожидание диспетчера не
            // гарантирует проход отрисовки окна (WPF рендерит по своему таймеру) —
            // ждём несколько кадров отрисовки (250 мс при 60 Гц)
            ghost.InvalidateVisual();
            await Task.Delay(250);

            var videoShot = CaptureElement(videoPanel);
            var sceneShot = CaptureElement(ghostPanel)!;

            // число непрозрачных пикселей кадра сцены (альфа > 0): 0 — призрак и HUD не отрисовались
            var sceneOpaquePx = CountOpaquePixels(sceneShot);
            if (!shots.TryGetValue((t, z), out var cells))
            {
                cells = new List<(string Cam, BitmapSource? Video, BitmapSource Scene)>();
                shots[(t, z)] = cells;
            }

            if (noVideo)
            {
                // одна сцена на (момент, множитель) — в листе идёт в ячейки всех девяти камер
                for (var i = 1; i <= 9; i++)
                {
                    cells.Add(("c" + i.ToString("00", inv), null, sceneShot));
                }
            }
            else
            {
                cells.Add((cam, videoShot, sceneShot));
            }

            return BuildTourRow(cam, t, z, source, last, inv, sceneOpaquePx);
        }


        /// <summary>Строка tour.tsv (S34): числа InvariantCulture «0.###», пустое поле — значения нет.
        /// Рамка cur* — bbox текущего кадра cams.json этой камеры (без расширения по времени и без
        /// запаса обуви) тем же отображением, что строит FrameFollower; ghost* — ReferenceBounds;
        /// feetDy — низ габарита призрака минус линия ног танцора, пересчитанная в панель сцены;
        /// sceneOpaquePx — число непрозрачных пикселей кадра сцены; curRootDx — корень танцора
        /// текущего кадра cams.json тем же отображением минус половина ширины окна; ghostRootDx —
        /// проекция корня эталон-призрака (ReferenceRootX) минус половина ширины панели сцены.</summary>
        private string BuildTourRow(string cam, double t, double z, string source,
                (double Zoom, double PanX, double PanY, ScreenBox Box) step, CultureInfo inv, int sceneOpaquePx)
        {
            string Num(double v) => v.ToString("0.###", inv);

            var target = follower.LastTarget;
            var winW = media.ActualWidth;
            var winH = videoPanel.ActualHeight;
            var videoW = (double)media.NaturalVideoWidth;
            var videoH = (double)media.NaturalVideoHeight;
            var hasVideo = videoOk && mediaOk && videoW > 0 && winW > 0 && winH > 0;
            var panAtLimitX = target.MaxPanX > 0 && Math.Abs(step.PanX) >= target.MaxPanX - 0.5;
            var panAtLimitY = target.MaxPanY > 0 && Math.Abs(step.PanY) >= target.MaxPanY - 0.5;

            var boxLeft = string.Empty;
            var boxTop = string.Empty;
            var boxRight = string.Empty;
            var boxBottom = string.Empty;
            var feetY = string.Empty;
            var boxCenterDx = string.Empty;
            if (step.Box.IsValid)
            {
                boxLeft = Num(step.Box.Left);
                boxTop = Num(step.Box.Top);
                boxRight = Num(step.Box.Right);
                boxBottom = Num(step.Box.Bottom);
                feetY = Num(step.Box.FeetY);
                boxCenterDx = Num(step.Box.CenterX - (winW / 2.0));
            }

            var curLeft = string.Empty;
            var curTop = string.Empty;
            var curRight = string.Empty;
            var curBottom = string.Empty;
            var curRootDx = string.Empty;
            if (hasVideo && cam.Length > 0 && camTracks.TryGetValue(cam, out var camTrack)
                    && camTrack.TryGetBox(t, 0.0, out var cur))
            {
                var s = Math.Min(winW / videoW, winH / videoH);
                curLeft = Num((winW / 2.0) + ((cur.UMin - (videoW / 2.0)) * s * step.Zoom) + step.PanX);
                curTop = Num((winH / 2.0) + ((cur.VMin - (videoH / 2.0)) * s * step.Zoom) + step.PanY);
                curRight = Num((winW / 2.0) + ((cur.UMax - (videoW / 2.0)) * s * step.Zoom) + step.PanX);
                curBottom = Num((winH / 2.0) + ((cur.VMax - (videoH / 2.0)) * s * step.Zoom) + step.PanY);

                // корень танцора кадра ровно t: то же отображение, z — итоговый зум шага (step.Zoom)
                if (camTrack.TryGetRoot(t, out var root))
                {
                    curRootDx = Num(((root.U - (videoW / 2.0)) * s * step.Zoom) + step.PanX);
                }
            }

            var bounds = ghost.ReferenceBounds();
            var ghostLeft = string.Empty;
            var ghostTop = string.Empty;
            var ghostRight = string.Empty;
            var ghostBottom = string.Empty;
            var feetDy = string.Empty;
            if (!bounds.IsEmpty && winH > 0)
            {
                ghostLeft = Num(bounds.Left);
                ghostTop = Num(bounds.Top);
                ghostRight = Num(bounds.Right);
                ghostBottom = Num(bounds.Bottom);
                var gh = ghostPanel.ActualHeight;
                feetDy = Num(bounds.Bottom - (step.Box.FeetY * (gh / winH)));
            }

            // проекция корня эталон-призрака относительно центра панели сцены; эталона нет — NaN
            var ghostRootDx = string.Empty;
            var rootX = ghost.ReferenceRootX();
            var panelW = ghostPanel.ActualWidth;
            if (!double.IsNaN(rootX) && panelW > 0)
            {
                ghostRootDx = Num(rootX - (panelW / 2.0));
            }

            var cols = new[]
            {
                opts.Seq, source, cam, Num(t), Num(z), Num(step.Zoom), Num(target.ZAutoTarget),
                Num(step.PanX), Num(step.PanY),
                panAtLimitX ? "1" : "0", panAtLimitY ? "1" : "0",
                Num(winW), Num(winH), Num(videoW), Num(videoH),
                boxLeft, boxTop, boxRight, boxBottom, feetY, boxCenterDx,
                curLeft, curTop, curRight, curBottom,
                ghostLeft, ghostTop, ghostRight, ghostBottom, feetDy,
                sceneOpaquePx.ToString(inv),
                curRootDx, ghostRootDx,
            };
            return string.Join("\t", cols);
        }


        /// <summary>Минимум столбца sceneOpaquePx по строкам tour.tsv; нет ни одного числа — 0.
        /// Столбец ищется по имени в TourTsvColumns: он больше не последний (дальше curRootDx и
        /// ghostRootDx, S34/E54).</summary>
        private static int MinSceneOpaquePx(IEnumerable<string> rows)
        {
            var opaqueIndex = Array.IndexOf(TourTsvColumns, "sceneOpaquePx");
            var min = int.MaxValue;
            foreach (var row in rows)
            {
                var cols = row.Split('\t');
                if (cols.Length > opaqueIndex && int.TryParse(cols[opaqueIndex], out var v) && v < min)
                {
                    min = v;
                }
            }

            return min == int.MaxValue ? 0 : min;
        }


        /// <summary>Лист «девять ракурсов» sheet-z&lt;Z&gt;-t&lt;T&gt;.png (S34): фон #0A0B0E, строка-заголовок,
        /// сетка 3 на 3 по камерам, в ячейке подпись камеры и кадры видео и сцены по 300 px шириной
        /// (высота по пропорции исходника), в режиме без видео — только кадр сцены; зазоры 8 px.</summary>
        private static void SaveTourSheet(string dir, string seq, string source, double t, double z,
                List<(string Cam, BitmapSource? Video, BitmapSource Scene)> cells, CultureInfo inv)
        {
            const double FrameW = 300.0;
            const double Gap = 8.0;
            const double CaptionH = 16.0;
            const double HeaderH = 24.0;
            var columns = 3;

            double FrameH(BitmapSource bmp) => bmp.PixelWidth > 0 ? FrameW * bmp.PixelHeight / bmp.PixelWidth : FrameW * 9.0 / 16.0;

            // камеры по порядку номера слева направо и сверху вниз
            var ordered = new List<(string Cam, BitmapSource? Video, BitmapSource Scene)>(cells);
            ordered.Sort((a, b) => string.CompareOrdinal(a.Cam, b.Cam));

            // высоты строк по самой высокой ячейке строки, верха строк, итоговый размер листа
            var rowHeights = new double[columns];
            for (var i = 0; i < ordered.Count; i++)
            {
                var frameH = Math.Max(
                    ordered[i].Video == null ? 0 : FrameH(ordered[i].Video!),
                    FrameH(ordered[i].Scene));
                rowHeights[i / columns] = Math.Max(rowHeights[i / columns], CaptionH + frameH);
            }

            var rowTops = new double[columns];
            var y = HeaderH + Gap;
            for (var r = 0; r < columns; r++)
            {
                rowTops[r] = y;
                y += rowHeights[r] + Gap;
            }

            var cellW = ordered.Count > 0 && ordered[0].Video != null ? (2 * FrameW) + Gap : FrameW;
            var width = (4 * Gap) + (columns * cellW);
            var height = y;

            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0x0A, 0x0B, 0x0E)), null, new Rect(0, 0, width, height));
                var header = new FormattedText(
                    seq + "  источник " + source + "  Кадр x" + z.ToString("0.0", inv) + "  t=" + t.ToString("0.0", inv) + " с",
                    inv, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 14, Brushes.White, 1.0);
                dc.DrawText(header, new Point(Gap, 4));

                var caption = new Typeface("Segoe UI");
                for (var i = 0; i < ordered.Count; i++)
                {
                    var x0 = Gap + ((i % columns) * (cellW + Gap));
                    var y0 = rowTops[i / columns];
                    dc.DrawText(new FormattedText(ordered[i].Cam, inv, FlowDirection.LeftToRight, caption, 12, Brushes.White, 1.0),
                        new Point(x0, y0));

                    var frameY = y0 + CaptionH;
                    if (ordered[i].Video != null)
                    {
                        dc.DrawImage(ordered[i].Video, new Rect(x0, frameY, FrameW, FrameH(ordered[i].Video!)));
                        dc.DrawImage(ordered[i].Scene, new Rect(x0 + FrameW + Gap, frameY, FrameW, FrameH(ordered[i].Scene)));
                    }
                    else
                    {
                        dc.DrawImage(ordered[i].Scene, new Rect(x0, frameY, FrameW, FrameH(ordered[i].Scene)));
                    }
                }
            }

            var bmp = new RenderTargetBitmap((int)Math.Round(width), (int)Math.Round(height), 96, 96, PixelFormats.Pbgra32);
            bmp.Render(dv);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            var path = Path.Combine(dir, "sheet-z" + z.ToString("0.0", inv) + "-t" + t.ToString("0.0", inv) + ".png");
            using (var fs = File.Create(path))
            {
                enc.Save(fs);
            }
        }


        /// <summary>Снимок элемента в PNG-совместимый BitmapSource (панели тура); пустой элемент — null.
        /// Рендер через VisualBrush: RenderTargetBitmap.Render(элемент-потомок) рисует содержимое со
        /// сдвигом VisualOffset элемента внутри окна — панель сцены (вторая колонка сетки) уезжала
        /// целиком за границы снимка, кадр выходил пустым; кисть же рисует содержимое от (0, 0).</summary>
        private static BitmapSource? CaptureElement(FrameworkElement element)
        {
            var w = (int)Math.Round(element.ActualWidth);
            var h = (int)Math.Round(element.ActualHeight);
            if (w <= 0 || h <= 0)
            {
                return null;
            }

            var rect = new System.Windows.Shapes.Rectangle
            {
                Width = w,
                Height = h,
                Fill = new VisualBrush(element),
            };
            rect.Measure(new Size(w, h));
            rect.Arrange(new Rect(0, 0, w, h));

            var bmp = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(rect);
            bmp.Freeze();
            return bmp;
        }


        /// <summary>Число непрозрачных пикселей кадра (байт альфы, каждый четвёртый, больше 0); null — 0.</summary>
        private static int CountOpaquePixels(BitmapSource? bmp)
        {
            if (bmp == null)
            {
                return 0;
            }

            var pixels = new byte[bmp.PixelWidth * bmp.PixelHeight * 4];
            bmp.CopyPixels(pixels, bmp.PixelWidth * 4, 0);
            var count = 0;
            for (var i = 3; i < pixels.Length; i += 4)
            {
                if (pixels[i] > 0)
                {
                    count++;
                }
            }

            return count;
        }


        /// <summary>Поле source из canonical.json записи (как LoadCamRoot — JsonDocument); нет поля — пусто.</summary>
        private static string ReadCanonicalSource(string path)
        {
            try
            {
                using var stream = File.OpenRead(path);
                using var doc = JsonDocument.Parse(stream);
                return doc.RootElement.TryGetProperty("source", out var s) && s.ValueKind == JsonValueKind.String
                        ? s.GetString() ?? string.Empty
                        : string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }


        /// <summary>Список чисел через запятую для строки tour.log (InvariantCulture, одна десятая минимум).</summary>
        private static string JoinNums(IEnumerable<double> values, CultureInfo inv)
        {
            var parts = new List<string>();
            foreach (var v in values)
            {
                parts.Add(v.ToString("0.0#", inv));
            }

            return string.Join(",", parts);
        }
    }
}
