// Shots/GameShots.cs — снимки состояний (--game-state, --gesture-shot, --tutorial-shot) и тур снимков.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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
                var source = CanonicalSourceReader.ReadCanonicalSource(canonicalPath);

                // моменты тура: из --tour-times либо пять равномерных точек от длительности эталона
                // (последний кадр track.Frames; совсем короткая запись — минимум 0.4 с)
                var duration = track.Frames.Count > 0 ? track.Frames[track.Frames.Count - 1].TSec : 0;
                if (duration < 0.4)
                {
                    duration = 0.4;
                }

                var moments = opts.TourTimes ?? TourSchedule.Times(duration, 5);
                var zooms = opts.TourZooms ?? new double[] { 1.0, 2.0, 3.0 };
                Say("seq=" + opts.Seq + " source=" + source + " moments=" + TourSheetWriter.JoinNums(moments, inv) + " zooms=" + TourSheetWriter.JoinNums(zooms, inv));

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
                    var minOpaque = TourBitmapChecks.MinSceneOpaquePx(rows, TourTsvColumns);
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
                            TourSheetWriter.SaveTourSheet(seqDir, opts.Seq, source, t, z, cells, inv);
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

            var before = TourBitmapChecks.CaptureElement(videoPanel);
            var beforeHash = before == null ? 0 : TourBitmapChecks.ImageHash(before);

            var sw = System.Diagnostics.Stopwatch.StartNew();
            media.Position = TimeSpan.FromSeconds(t);
            while (sw.ElapsedMilliseconds < 2000)
            {
                await Task.Delay(250);
                var now = TourBitmapChecks.CaptureElement(videoPanel);
                if (now != null && TourBitmapChecks.ImageHash(now) != beforeHash)
                {
                    break; // кадр сменился
                }
            }

            return (int)sw.ElapsedMilliseconds;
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

            var videoShot = TourBitmapChecks.CaptureElement(videoPanel);
            var sceneShot = TourBitmapChecks.CaptureElement(ghostPanel)!;

            // число непрозрачных пикселей кадра сцены (альфа > 0): 0 — призрак и HUD не отрисовались
            var sceneOpaquePx = TourBitmapChecks.CountOpaquePixels(sceneShot);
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

            return TourTsvRow.BuildTourRow(cam, t, z, source, last, inv, sceneOpaquePx, follower, media, videoPanel, videoOk, mediaOk, camTracks, ghost, ghostPanel, opts.Seq);
        }


    }
}
