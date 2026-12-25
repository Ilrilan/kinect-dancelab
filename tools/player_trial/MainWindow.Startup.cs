// MainWindow.Startup.cs — запуск: аргументы и ApplyStartup, тики окна (OnTick, TickCore), сторож и диагностика рестарта.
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

        /// <summary>Пуск: эталон, видео, сенсор (--no-sensor пропускает), затем снимок --shot.</summary>
        private async Task ApplyStartup()
        {
            // план старта (T111f8st1): путь сцены, состояние снимка до игры, прямой старт,
            // демонстрационная история; сцена пишется в тот же файл после ритуала и быстрой
            // проверки (T109s), файла нет — пустое состояние (демо-подмена в отладке)
            var plan = StartupPlan.From(opts, RepoRoot());
            scenePath = plan.ScenePath;
            var sceneAtStart = SceneStore.Load(scenePath);
            scene = sceneAtStart.Current;
            journal?.Note("event", "сцена при старте: " + (scene.Screen != null ? "экран есть" : "экрана нет")
                + ", версий " + (sceneAtStart.Versions.Count + 1).ToString(CultureInfo.InvariantCulture)); // сцена при старте (T110ad2)
            preGame.SetScene(scene); // таблица «Параметров сцены» строится по сцене запуска (S117, T109t1)

            var preGameState = plan.PreGameState;
            var playDirectly = plan.PlayDirectly;
            if ((opts.Ui == "game" || opts.Regress == "capture") && !playDirectly)
            {
                SetUiMode(UiMode.Game);
                ritualDemo = opts.RitualDemo; // демо-ритуал без сенсора (--ritual-demo, S71, T72b)
                if (opts.Regress == "pregame")
                {
                    // регрессия pregame идёт по набору регрессии, как раньше (specs/player/trial-catalog.md, раздел 4)
                    catalog = RecordCatalog.Load(Path.Combine(RepoRoot(), "specs", "player", "trial-set.txt"));
                    RecordCatalog.EnsureStats(catalog);
                }
                else
                {
                    // обычный запуск игры и снимки состояний: каталог для игры, показатели из готовой
                    // таблицы; записи без строки таблицы досчитываются при старте (S1, S6, раздел 4)
                    catalog = RecordCatalog.LoadGame(Path.Combine(RepoRoot(), "specs", "player"));
                    RecordCatalog.EnsureStats(catalog, RepoRoot(),
                        StatsTable.Load(Path.Combine(RepoRoot(), "data", "derived", "trial", "stats.tsv")));
                }
                // демо-хранилище или рабочий файл и демо-история — по плану старта (T111f8st1):
                // рабочий файл не читается и не пишется в снимках и демо (S68, T72b)
                demoHistory = plan.DemoHistoryWanted;
                profiles = StartupProfiles.Load(preGameState, opts, profilesPath, DuoDemoProfiles);
                appliedProfileId = profiles.CurrentId;
                preGame.SetProfiles(profiles);
                var entry = catalog.FirstOrDefault(e => e.Seq == opts.Seq);
                preGame.SetRecords(catalog, entry?.GenreCode ?? "LO"); // открыта вкладка «Базовые» (T95, раздел 6)
                if (opts.Regress == "catalog")
                {
                    // регрессия каталога (T96, specs/player/trial-catalog.md, раздел 11): сразу записи
                    // стиля, вкладка «Базовые», как на входе обычного запуска после выбора стиля
                    preGame.Show(PreGameScreen.Records);
                }
                else if (preGameState == null)
                {
                    if (opts.Regress == "duo")
                    {
                        // регрессия duo (trial-duel, раздел 4, T107c): демо-вход вдвоём, сценарий ведёт шаги сам
                        ritualDemo = true;
                        duoLoginDemo = true;
                        ShowLogin();
                    }
                    else if (opts.Players == 2)
                    {
                        // демо вдвоём без сенсора (--players 2, S12, T107c): duo включён, игроки
                        // «Аня» и «Гость», вход пропускается — сразу библиотека
                        StartDuoDemo();
                    }
                    else
                    {
                        // обычный старт в игре (S58, T72b): вход первым экраном, библиотека после входа
                        ShowLogin();
                    }
                }
                else if (StartupLoginShots.Apply(this, preGameState)) { }
                else if (await StartupRecordShots.Apply(this, preGameState, entry)) { }
                else if (StartupDuoShots.Apply(this, preGameState)) { }
                else if (StartupProfileShots.Apply(this, preGameState)) { }

                ShotBeams.Apply(this, preGameState); // демо-лучи снимков состояний и заморозки часов (T111f8st1)

                if (opts.Regress == "pregame")
                {
                    await RunPreGameRegression();
                    return;
                }

                if (opts.Regress == "catalog")
                {
                    await RunCatalogRegression();
                    return;
                }

                if (opts.Regress == "duo")
                {
                    await RunDuoRegression();
                    return;
                }

                if (!opts.NoSensor)
                {
                    wantRunning = true;
                    await StartAsync();
                }

                if (opts.Regress == "capture")
                {
                    // --regress capture (specs/player/trial-replay.md, S126, T111c): игра идёт по записи
                    // от начала до конца, окно пишет протокол событий и итог RESULT, затем закрывается
                    await RunCaptureRegression();
                    return;
                }

                // обычный запуск игры (specs/player/trial-fullscreen.md, S1): игровое оформление без состояния
                // снимка, регрессии и снимка (тур отсечён playDirectly), или --fullscreen (S3) со снимком:
                // полный экран после первого показа экранов до трека, чтобы раскладка построилась на размер экрана
                if ((preGameState == null && opts.Regress == null && opts.ShotPath == null) || opts.FullScreen)
                {
                    ApplyFullScreen(true);
                }

                await shotDrivers.Screen.ShotIfRequested();
                return;
            }

            if (opts.Ui == "game") { SetUiMode(UiMode.Game); } // игровое оформление, ступень Play: запись грузится сразу (S57)
            LoadRecord(opts.Seq);

            if (opts.GameState == "stop-pose")
            {
                // снимок позы остановки (S101, T109le): синтетический кадр подан с самого
                // старта окна — удержание идёт, пока играет носитель, и пауза с меню придёт
                // через HoldSec; снимок с --shot-after ~3.5 ловит последние секунды удержания
                stopPoseDemoFrame = StopPoseDemo.Pose();
            }

            if (!opts.NoSensor)
            {
                wantRunning = true;
                await StartAsync();
            }
            else if (videoOk)
            {
                SetStatus(mode == AppMode.Scene
                        ? "Сцена сенсора: сенсор не запущен, «Старт сенсора» его запускает."
                        : "Идёт проба: " + opts.Seq + ", без сенсора (--no-sensor). Space: пауза/плей, R: рестарт.");
            }

            // регрессионный сценарий (T23, S57): закрытие окна в конце сценария,
            // поэтому раньше --shot (одновременно их не задают)
            if (opts.Regress == "media")
            {
                await RunMediaRegression();
            }
            else if (opts.Regress == "ui")
            {
                await RunUiRegression();
            }
            else if (opts.Regress == "music")
            {
                await RunMusicRegression();
            }

            // тур ракурсов (S34): вместо --shot, окно закрывается в конце тура
            if (opts.Tour != null)
            {
                await shotDrivers.Tour.RunTourAsync();
                return;
            }

            if (opts.FullScreen)
            {
                ApplyFullScreen(true); // --fullscreen (specs/player/trial-fullscreen.md, S3): полный экран и со снимком
            }

            await shotDrivers.Screen.ShotIfRequested();
        }


        internal void OnTick() // internal: Regression/PreGameLoginRegression (К16-d)
        {
            journal?.BeginTick(); // начало тика окна (T110ad2): наблюдение состояний, сброс причины
            try
            {
                TickCore();
            }
            finally
            {
                journal?.EndTick(); // зовётся и при раннем return из тела тика (контракт «Тик»)
            }
        }


        private void TickCore()
        {
            tick++;
            GuardRestartClock(); // часы трека не прыгают после «Сначала» (T106h), до всех потребителей ClockSeconds
            WatchTrialSession(); // сторож сессии nuitrack-триала (T19), работает в обоих режимах окна
            UpdateReplayDebug(); // строка отладки игры по записи (--replay, T111b), не чаще 4 раз в секунду
            SnapshotCapturePlane(); // --regress capture (T111c): плоскость экрана и размер окна для протокола
            UpdateFloor(); // пол сцены (T17): FloorY Kinect приоритетен, сглаживание 0.3 на тик
            if (tick % FloorRecalcTicks == 0)
            {
                RecalcFloor(); // пол по лодыжкам (S15, fallback): не чаще раза в секунду
            }

            UpdatePlayerPicker(); // люди кадра — пикеру, чтение игрока из его выходов (S131, T131b1); до return режима Scene

            JournalSensor(); // строка sensor раз в секунду и строка gap о пропуске кадров (S5, T110ad2)
            TrackSpeedSound(); // подготовленный звук за часами трека (T106b): позиция, пуск и пауза
            UpdateSecondView(); // второй вид эталона за основным носителем (S131, T109zb): размер панели, позиция media2

            if (mode == AppMode.Scene)
            {
                UpdateScene();
                return;
            }

            UpdateRitual(); // ритуал входа (S58-S63): на экране входа записи нет, поэтому до проверки track
            UpdateGestures(); // тик жестов (S72-S77, T76)
            var sceneDt = SceneDt(); // реальное время между тиками, не больше 0.1 секунды (T109t3): один раз за тик
            StepSceneCheck(sceneDt); // тик быстрой проверки сцены (S114, T109s)
            StepSceneSetup(sceneDt); // тик полной настройки сцены (S112, S113, T109t2)
            UpdateScene3d(); // живые люди на 3D сцене (S118, T109t2)
            StepTutorial(TutorialDt()); // тик обучения (S80, S81, T78)
            UpdateVoice(); // голос слушает только там, где разрешено (S84, T82)
            UpdateDuoLayout(); // игровой экран вдвоём: сетка трёх колонок вместо views (trial-duel, T107e)
            if (track == null)
            {
                UpdateVideoFrame(ClockSeconds()); // следящий кадр не зависит от эталонного трека
                return;
            }

            var t = ClockSeconds();
            // конец записи без видео (specs/player/trial-sound.md, раздел 3, T91): время трека
            // достигло последнего кадра эталона — музыка на паузу и итог тем же путём, что конец
            // видео (FinishPlayback); у записи с видео конец остаётся концом видео
            if (mediaOk && !videoOk && !paused && !finalShown && track.Frames.Count > 0
                    && t >= track.Frames[track.Frames.Count - 1].TSec)
            {
                FinishPlayback();
            }

            UpdateVideoFrame(t);
            ghost.SetReference(track.Sample(t));
            if (secondGhost.Visibility == Visibility.Visible)
            {
                // призрак второго вида (S133): тот же кадр эталона, своя камера; перерисовка
                // вручную — SetFrame основного призрака его не касается
                secondGhost.SetReference(track.Sample(t));
                // запасной широкий вид по текущему размеру холста на каждом тике (S133, T109zg):
                // первый рендер холста случается до разметки окна, и кадр, посчитанный для панели
                // 0x0 (framed=true в OnRender), рисует фигуру мимо холста — панель второго вида
                // у записи без видео оставалась пустой; запасной вид без рамки танцора не
                // сглаживается, поэтому пересчёт на каждом тике даёт тот же результат, что
                // у основного призрака в ветке !videoOk (StepVideoFrame)
                secondGhost.SetFrame(false, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
                    secondGhost.ActualWidth, secondGhost.ActualHeight, 1.0);
            }
            UpdateLive(t);
            UpdateStopPoseTick(t); // поза остановки (S101): каждый тик идущего трека, кадр игрока — из UpdateLive
            UpdateStartGateTick(); // ожидание начальной позы (S104): каждый тик, кадр игрока — из UpdateLive
            if (!previewMode)
            {
                UpdateZones(t); // зоны игрового экрана вдвоём (trial-duel, S5, T107e); в показе призраков зон нет (S106, T109o2)
            }
            if (tick % 6 == 0)
            {
                UpdateHud(t);
                UpdateGameChrome(t);
            }
        }


        /// <summary>
        /// Читает <seq>.cams.json (следящий кадр, S21/T12): по камерам кадры {t, root:[u,v],
        /// bbox:[uMin,vMin,uMax,vMax]} с t в секундах. Нет файла/камеры — авто-кадр работает
        /// в fallback (база 1.6, центр кадра). Возвращает словарь камер → CamTrack (T22):
        /// разбор в TrialData.LoadCameras (S49), математика следящего кадра — в
        /// DanceLab.View.FrameFollower.
        /// </summary>
        private Dictionary<string, CamTrack> LoadCamRoot(string path)
        {
            try
            {
                var cameras = TrialData.LoadCameras(path);
                if (cameras.Count == 0)
                {
                    SetStatus("cams.json без ключа cameras: авто-кадр в fallback (" + path + ").");
                }

                return cameras;
            }
            catch (Exception ex)
            {
                SetStatus("cams.json не загрузился: авто-кадр в fallback (" + ex.Message + ").");
                return new Dictionary<string, CamTrack>();
            }
        }


        /// <summary>Реальное время между тиками сцены — быстрой проверки (S114) и полной настройки
        /// (S112, S113), не больше 0.1 секунды на тик (T109t3): удержания считаются в секундах
        /// настенных, а не в тиках таймера. По образцу TutorialDt; зовётся один раз за тик OnTick,
        /// часы «от прошлого вызова» дважды за тик звать нельзя.</summary>
        private double SceneDt()
        {
            var now = DateTime.UtcNow;
            var dt = sceneLastTickUtc == DateTime.MinValue ? 0.0 : (now - sceneLastTickUtc).TotalSeconds;
            sceneLastTickUtc = now;
            return Math.Max(0.0, Math.Min(0.1, dt));
        }


        /// <summary>Строка таймлайна после «Сначала»: время от нажатия и событие-источник.
        /// Значения передаёт вызывающий код — метод сам не читает media.Position и
        /// speedMedia.Position: лишнее чтение в паузе переоткрытия меняет гонку (T106h).</summary>
        private void RestartDiag(string who, string extra)
        {
            if (!RestartDiagActive)
            {
                return;
            }

            restartDiagLines.Add("диаг R#" + restartDiagRun.ToString(CultureInfo.InvariantCulture)
                + " dt=" + restartDiagClock.Elapsed.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture)
                + " " + who
                + (extra.Length > 0 ? " " + extra : string.Empty));
        }


        /// <summary>
        /// Мастер-часы (S1): позиция носителя — видео или музыки (specs/player/trial-sound.md, раздел 2);
        /// при переключении ракурса (S19) позиция держится на последнем значении, чтобы призраки не
        /// прыгали на ноль, пока MediaElement перезагружает файл. После конца файла музыки (S4, T98c,
        /// раздел 3) — время конца файла плюс резервные часы, пущенные в этот момент с текущей
        /// скоростью; пауза их останавливает, продолжение пускает, смена скорости действует.
        /// </summary>
        internal double ClockSeconds() // internal: Regression/MusicPlaybackRegression.cs, MusicStageHalfRegression.cs, MusicSpeedGuardRegression.cs, MusicShortWavRegression.cs (T111f8sr)
        {
            if (startGate)
            {
                // Ожидание начальной позы (S104, T109zg): часы трека стоят на нуле при любом
                // носителе — видео и музыка стоят на нуле сами, резервные часы маскируются,
                // чтобы призрак не танцевал, пока игрок встаёт в позу первого движения
                return 0;
            }

            if (!mediaOk)
            {
                return fallbackClock.TotalSeconds;
            }

            if (switchingCamera)
            {
                return lastVideoSeconds;
            }

            if (musicEnded)
            {
                return musicEndSeconds + musicTailClock.TotalSeconds;
            }

            lastVideoSeconds = media.Position.TotalSeconds;
            return lastVideoSeconds;
        }


        /// <summary>Защита часов трека после «Сначала» у записи с музыкой (T106h): после
        /// переоткрытия на ступени не 1 носитель в первые доли секунды уводит позицию вперёд
        /// (скорость звукового тракта — обратная ступени, пока не применится SpeedRatio),
        /// часы прыгают к 0.5-0.8 с и все потребители времени трека — второй элемент, призрак,
        /// HUD — прыгают вместе с ними. В окне 2 с после «Сначала» позиция, опережающая линию
        /// «время с нуля часов × ступень» больше допуска 0.12 с, возвращается на линию.
        /// Отставание (мёртвое время до хода часов, ступень 2) не трогается: часы сами
        /// догоняют линию, когда носитель начинает играть. У видео путь Stop+Play стабилен —
        /// защита не нужна и не включается.</summary>
        private void GuardRestartClock()
        {
            if (!mediaOk || videoOk || switchingCamera || musicEnded)
            {
                return;
            }

            var sinceRestart = (DateTime.UtcNow - restartClockGuardUtc).TotalSeconds;
            if (sinceRestart < 0 || sinceRestart > 2.0)
            {
                return;
            }

            var pos = media.Position.TotalSeconds;
            if (restartClockStartUtc == DateTime.MinValue)
            {
                // часы ещё не пошли с нуля: запомнить момент первого хода (молчание до этого — норма)
                if (pos > 0.001)
                {
                    restartClockStartUtc = DateTime.UtcNow;
                }

                return;
            }

            var bound = (DateTime.UtcNow - restartClockStartUtc).TotalSeconds * Math.Abs(speedFactor) + 0.12;
            if (pos > bound)
            {
                var wasPos = pos;
                media.Position = TimeSpan.FromSeconds(bound - 0.12); // на линию: скачок переоткрытия
                restartClockFixes++;
                RestartDiag("защита-часов", "clock_было=" + wasPos.ToString("0.000", CultureInfo.InvariantCulture)
                    + " clock_стало=" + (bound - 0.12).ToString("0.000", CultureInfo.InvariantCulture)
                    + " от_нуля=" + (DateTime.UtcNow - restartClockStartUtc).TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture));
            }
        }

        // --- T111f8mw: члены перенесены сюда из MainWindow.cs по основному месту использования, текст без изменений ---
        internal Options opts; // internal: Regression/CaptureRunRegression (T111f8sr) // не readonly: «Старт» из карточки меняет запись (specs/player/trial-pre-game.md, S66, T70)
        internal DateTime restartClockStartUtc { get => restartState.ClockStartUtc; set => restartState.ClockStartUtc = value; } // internal: Regression/MusicSpeedGuardRegression.cs (T111f8sr)
        /// <summary>Экраны до трека (specs/player/trial-pre-game.md, S64, T68): шапка и библиотека.</summary>
        internal readonly PreGameChrome preGame = new PreGameChrome(); // internal: Regression/PreGameUiChecks (К16-b)
        internal RitualState lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false); // internal: Regression/CaptureRunRegression (T111f8sr)
        internal bool ritualDemo;                                  // демо-человек вместо сенсора; internal: StartupLoginShots, StartupDuoShots (T111f8st2)
        internal bool ritualFrozen;                                // часы стоят (снимки состояний); internal: StartupLoginShots, StartupDuoShots (T111f8st2)
        internal bool ritualDemoStand;                               // демо-человек стоит неподвижно (таймаут); internal: StartupLoginShots (T111f8st2)
        /// <summary>Верхняя граница прогона демо-ритуала в регрессиях и снимках (секунды
        /// ритуала, T110v): конец расписания руководителя, задержка демо-человека, удержание
        /// счёта, устаканивание и запас. Считается от настройки при обращении (T110ae2):
        /// смена удержания поднимает её сама; циклы с прерыванием (середина счёта,
        /// Done, таймаут) выходят раньше границы.</summary>
        internal double RitualDemoLimitSec => ritualLeader.DurationSec + RitualDemo.LagSec // internal: Regression/PreGameLoginRegression (К16-d)
            + tuning.HoldSec + RitualTracker.SettleSec + 2.0;
        /// <summary>Игра вдвоём (trial-duel, S1-S3, T107c): поднимается «Играть вдвоём», правый
        /// игрок живёт только здесь — хранилище профилей не меняется.</summary>
        internal bool duo; // internal: Regression/DuoLoginEntranceRegression (T111f8sr)
        /// <summary>Демо-вход вдвоём (состояния снимков login-duo и регрессия duo): два демо-человека по сторонам.</summary>
        internal bool duoLoginDemo; // internal: Regression/DuoLoginConfirmRegression (T111f8sr)
        /// <summary>Сцена комнаты (specs/player/trial-scene.md, S110): загружена при старте окна; экран сцены ведёт курсор жеста (S115). В регрессиях и на снимках читается data/preview/scene-demo.json, иначе data/scene/scene.json.</summary>
        internal SceneSettings scene = SceneSettings.Empty; // internal: StartupLoginShots, StartupProfileShots (T111f8st2)
        internal bool gesturesFrozen = false;                     // часы жестов стоят (снимки состояний); internal: ShotBeams (T111f8st1)
        private DateTime sceneLastTickUtc = DateTime.MinValue; // часы реального времени сцены: проверка и настройка (T109t3)
        /// <summary>Хранилище профилей запуска (S67, T71): список и текущий профиль.</summary>
        internal ProfileStoreState profiles { get => Profiles.profiles; set => Profiles.profiles = value; } // internal: Regression/PreGameLoginRegression читает (К16-d), Regression/PreGameRitualProfilesRegression пишет (К16-i)
        /// <summary>Каталог записей набора (S64, T68): грузится для --game-state library.</summary>
        internal List<RecordEntry> catalog = new List<RecordEntry>(); // internal: Regression/UiPreviewOfferRegression.cs (T111f8sr)
        /// <summary>История попыток текущего профиля в памяти окна (trial-history, раздел 6,
        /// T103d2a): читается при первом показе экрана профиля или карточки записи (не при старте
        /// окна), держится до смены профиля и пополняется после каждой записанной попытки.</summary>
        internal IReadOnlyList<TrialAttempt> history { get => historyFeature.history; set => historyFeature.history = value; } // internal: Regression/PreGameHistoryAttemptsRegression, PreGameDemoHistoryRegression, PreGameHistoryTailRegression (T111f8sr)
        private int tick;
        private double lastVideoSeconds;
        // водители снимков и тура (T111f8sl35b): создаются лениво, хранятся вместе
        private ShotDrivers? _shotDrivers;
        internal ShotDrivers shotDrivers => _shotDrivers ??= new ShotDrivers(this); // internal: ShotBeams (T111f8st1)
    }
}
