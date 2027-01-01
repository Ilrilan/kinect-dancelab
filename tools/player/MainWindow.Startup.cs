// MainWindow.Startup.cs — запуск: аргументы и ApplyStartup, тики окна (OnTick, TickCore), сторож.
// Часы трека, сброс часов и диагностика рестарта вынесены в TrackClock (T111f8st3): окно
// реализует его поверхность ITrackClockHost явно, вызовы идут через переходники window.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/architecture.md,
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

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window, ITrackClockHost
    {

        /// <summary>Пуск: эталон, видео, сенсор (--no-sensor пропускает), затем снимок --shot.
        /// Тело в WindowStartup (T111f8st4).</summary>
        private Task ApplyStartup() => WindowStartup.Apply(this); // без async: пустой async даёт CS1998 (предупреждения считаются ошибками)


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
            WatchAttemptSession(); // сторож сессии nuitrack-триала (T19), работает в обоих режимах окна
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
            UpdateDuoLayout(); // игровой экран вдвоём: сетка трёх колонок вместо views (duel, T107e)
            if (track == null)
            {
                UpdateVideoFrame(ClockSeconds()); // следящий кадр не зависит от эталонного трека
                return;
            }

            var t = ClockSeconds();
            // конец записи без видео (specs/player/sound.md, раздел 3, T91): время трека
            // достигло последнего кадра эталона — музыка на паузу и итог тем же путём, что конец
            // видео (FinishPlayback); у записи с видео конец остаётся концом видео
            if (carrierState.MediaOk && !carrierState.VideoOk && !paused && !finalShown && track.Frames.Count > 0
                    && t >= track.Frames[track.Frames.Count - 1].TSec)
            {
                FinishPlayback();
            }

            UpdateVideoFrame(t);
            ghost.SetReference(track.Sample(t));
            if (secondGhost.Visibility == Visibility.Visible)
            {
                // вторая сцена (S133, S6, T109ze-b): тот же кадр эталона под своим углом,
                // слои игроков парной игры — вместе с ней; перерисовка вручную
                UpdateSecondSceneView(track.Sample(t));
            }
            UpdateLive(t);
            UpdateStopPoseTick(t); // поза остановки (S101): каждый тик идущего трека, кадр игрока — из UpdateLive
            UpdateStartGateTick(); // ожидание начальной позы (S104): каждый тик, кадр игрока — из UpdateLive
            if (!previewMode)
            {
                UpdateZones(t); // зоны игрового экрана вдвоём (duel, S5, T107e); в показе призраков зон нет (S106, T109o2)
            }
            if (tick % 6 == 0)
            {
                UpdateHud(t);
                UpdateGameChrome(t);
            }
        }


        /// <summary>
        /// Вторая сцена второго вида (S133, S6, T109ze-b): призрак эталона и слои игроков
        /// парной игры получают один кадр эталона — списком, без повторов строк по три раза.
        /// Перерисовка вручную: SetFrame основного призрака вторую сцену не касается. Запасной
        /// широкий вид по текущему размеру холста на каждом тике (S133, T109zg): первый рендер
        /// холста случается до разметки окна, и кадр, посчитанный для панели 0x0 (framed=true
        /// в OnRender), рисует фигуру мимо холста — панель второго вида у записи без видео
        /// оставалась пустой; запасной вид без рамки танцора не сглаживается, поэтому пересчёт
        /// на каждом тике даёт тот же результат, что у основного призрака в ветке !videoOk
        /// (StepVideoFrame).
        /// </summary>
        private void UpdateSecondSceneView(CanonicalFrame reference)
        {
            ShowSecondSceneLayers(); // пустые слои соло не закрашивают сцену (S6, S7, T109ze-a5)
            foreach (var canvas in secondSceneCanvases)
            {
                canvas.SetReference(reference);
                canvas.SetFrame(false, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
                    canvas.ActualWidth, canvas.ActualHeight, 1.0);
            }
        }


        /// <summary>
        /// Слои игроков второй сцены показываются только вдвоём (S6, S7, T109ze-a5): в одиночной
        /// игре они не кормятся и пусты, а пустой GhostCanvas рисует непрозрачный фон на весь
        /// холст прежде порога 50 пикселей — два пустых слоя закрашивали призрак эталона
        /// второй сцены. Правило одно: зовут его тик второй сцены, отказ файла второй камеры
        /// (Media2Failed через ICarrierEventsHost) и контроллер второго вида после смены
        /// показа второй сцены (ShowSecondScene через IViewsHost). Решение о видимости —
        /// чистая функция SecondViewLayout.UserLayersVisible (T109ze-a7): входы «вторая сцена
        /// показана», «идёт парная игра» и «у игрока есть кадр» (T112z-e5-b), все ветки под фактом.
        /// </summary>
        internal void ShowSecondSceneLayers()
        {
            var sceneShown = secondGhost.Visibility == Visibility.Visible;
            var duo = DuoAttemptOn();
            // слой игрока без тела пустой GhostCanvas закрашивает непрозрачным фоном вторую
            // сцену целиком (T112z-e5, ux-game-duo замечание 3): у игрока без кадра слой скрыт
            // (вход правила, T112z-e5-b), обе части окна второго вида рисуются и после потери
            // игрока (game-duo-lost, S8)
            secondUserLeft.Visibility = SecondViewLayout.UserLayersVisible(sceneShown, duo, duoPlayers[0].LastFrame != null)
                ? Visibility.Visible : Visibility.Collapsed;
            secondUserRight.Visibility = SecondViewLayout.UserLayersVisible(sceneShown, duo, duoPlayers[1].LastFrame != null)
                ? Visibility.Visible : Visibility.Collapsed;
        }


        /// <summary>
        /// Читает <seq>.cams.json (следящий кадр, S21/T12): по камерам кадры {t, root:[u,v],
        /// bbox:[uMin,vMin,uMax,vMax]} с t в секундах. Нет файла/камеры — авто-кадр работает
        /// в fallback (база 1.6, центр кадра). Возвращает словарь камер → CamTrack (T22):
        /// разбор в RunData.LoadCameras (S49), математика следящего кадра — в
        /// DanceLab.View.FrameFollower.
        /// </summary>
        private Dictionary<string, CamTrack> LoadCamRoot(string path)
        {
            try
            {
                var cameras = RunData.LoadCameras(path);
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


        /// <summary>Реальное время между тиками сцены: тело в TrackClock (T111f8st3).</summary>
        private double SceneDt() => trackClock.SceneDt();


        /// <summary>Строка таймлайна после «Сначала»: тело в TrackClock (T111f8st3).</summary>
        internal void RestartDiag(string who, string extra) => trackClock.RestartDiag(who, extra); // internal: CarrierWindowHost (T111f8mw4)


        /// <summary>Мастер-часы (S1): позиция носителя — видео или музыки; тело в TrackClock (T111f8st3).</summary>
        internal double ClockSeconds() => trackClock.ClockSeconds(); // internal: Regression/MusicPlaybackRegression.cs, MusicStageHalfRegression.cs, MusicSpeedGuardRegression.cs, MusicShortWavRegression.cs (T111f8sr)


        /// <summary>Защита часов трека после «Сначала» (T106h): тело в TrackClock (T111f8st3).</summary>
        private void GuardRestartClock() => trackClock.GuardRestartClock();

        // --- T111f8mw: члены перенесены сюда из MainWindow.cs по основному месту использования, текст без изменений ---
        internal Options opts; // internal: Regression/CaptureRunRegression (T111f8sr) // не readonly: «Старт» из карточки меняет запись (specs/player/pre-game.md, S66, T70)
        internal DateTime restartClockStartUtc { get => restartState.ClockStartUtc; set => restartState.ClockStartUtc = value; } // internal: Regression/MusicSpeedGuardRegression.cs (T111f8sr)
        /// <summary>Экраны до трека (specs/player/pre-game.md, S64, T68): шапка и библиотека.</summary>
        internal readonly PreGameChrome preGame = new PreGameChrome(); // internal: Regression/PreGameUiChecks (К16-b)
        internal bool ritualFrozen;                                // часы стоят (снимки состояний); internal: StartupLoginShots, StartupDuoShots (T111f8st2)
        /// <summary>Верхняя граница прогона демо-ритуала в регрессиях и снимках (секунды
        /// ритуала, T110v): конец расписания руководителя, задержка демо-человека, удержание
        /// счёта, устаканивание и запас. Считается от настройки при обращении (T110ae2):
        /// смена удержания поднимает её сама; циклы с прерыванием (середина счёта,
        /// Done, таймаут) выходят раньше границы.</summary>
        internal double RitualDemoLimitSec => ritualState.RitualLeader.DurationSec + RitualDemo.LagSec // internal: Regression/PreGameLoginRegression (К16-d)
            + settingsState.Tuning.HoldSec + RitualTracker.SettleSec + 2.0;
        /// <summary>Игра вдвоём (duel, S1-S3, T107c): поднимается «Играть вдвоём», правый
        /// игрок живёт только здесь — хранилище профилей не меняется.</summary>
        internal bool duo; // internal: Regression/DuoLoginEntranceRegression (T111f8sr)
        /// <summary>Демо-вход вдвоём (состояния снимков login-duo и регрессия duo): два демо-человека по сторонам.</summary>
        internal bool duoLoginDemo; // internal: Regression/DuoLoginConfirmRegression (T111f8sr)
        /// <summary>Сцена комнаты (specs/player/scene.md, S110): загружена при старте окна; экран сцены ведёт курсор жеста (S115). В регрессиях и на снимках читается data/preview/scene-demo.json, иначе data/scene/scene.json.</summary>
        internal SceneSettings scene = SceneSettings.Empty; // internal: StartupLoginShots, StartupProfileShots (T111f8st2)
        internal bool gesturesFrozen = false;                     // часы жестов стоят (снимки состояний); internal: ShotBeams (T111f8st1)
        /// <summary>Хранилище профилей запуска (S67, T71): список и текущий профиль. Шов для
        /// регрессий: путь записи один — операция владельца LoadAtStart (T112s-c5).</summary>
        internal ProfileStoreState profiles { get => Profiles.profiles; set => Profiles.LoadAtStart(value); } // internal: Regression/PreGameLoginRegression читает (К16-d), Regression/PreGameRitualProfilesRegression пишет (К16-i)
        /// <summary>Каталог записей набора (S64, T68): грузится для --game-state library.</summary>
        internal List<RecordEntry> catalog = new List<RecordEntry>(); // internal: Regression/UiPreviewOfferRegression.cs (T111f8sr)
        /// <summary>История попыток текущего профиля в памяти окна (history, раздел 6,
        /// T103d2a): читается при первом показе экрана профиля или карточки записи (не при старте
        /// окна), держится до смены профиля и пополняется после каждой записанной попытки.</summary>
        internal IReadOnlyList<AttemptRecord> history => historyFeature.history; // только чтение: дозапись — операция владельца (T112s-c5); internal: Regression/PreGameHistoryAttemptsRegression, PreGameDemoHistoryRegression, PreGameHistoryTailRegression (T111f8sr)
        private int tick;
        private double lastVideoSeconds;
        // водители снимков и тура (T111f8sl35b): создаются лениво, хранятся вместе
        private ShotDrivers? _shotDrivers;
        internal ShotDrivers shotDrivers => _shotDrivers ??= new ShotDrivers(this); // internal: ShotBeams (T111f8st1)
        private TrackClock? _trackClock; // часы трека и сброс часов (T111f8st3)
        /// <summary>Часы трека, сброс часов, диагностика рестарта и шаг сцены (T111f8st3):
        /// ленивый экземпляр; состояние рестарта и носителей остаётся в окне.</summary>
        private TrackClock trackClock
        {
            get
            {
                if (_trackClock == null)
                {
                    _trackClock = new TrackClock(this);
                    _trackClock.Clock = Clock; // часы трека живут на часах окна (T112s-a9)
                }
                return _trackClock;
            }
        }

        // --- Поверхность ITrackClockHost (T111f8st3): окно реализует её явно, по строке на член ---
        bool ITrackClockHost.StartGate => startGate;
        bool ITrackClockHost.MediaOk => carrierState.MediaOk;
        bool ITrackClockHost.VideoOk => carrierState.VideoOk;
        IMusicClock ITrackClockHost.FallbackClock => restartState.FallbackClock;
        bool ITrackClockHost.SwitchingCamera => carrierState.SwitchingCamera;
        bool ITrackClockHost.MusicEnded => carrierState.MusicEnded;
        double ITrackClockHost.MusicEndSeconds => carrierState.MusicEndSeconds;
        IMusicClock ITrackClockHost.MusicTailClock => carrierState.MusicTailClock;
        TimeSpan ITrackClockHost.MediaPosition { get => media.Position; set => media.Position = value; }
        double ITrackClockHost.LastVideoSeconds { get => lastVideoSeconds; set => lastVideoSeconds = value; }
        DateTime ITrackClockHost.RestartClockGuardUtc => restartState.ClockGuardUtc;
        DateTime ITrackClockHost.RestartClockStartUtc { get => restartClockStartUtc; set => restartClockStartUtc = value; }
        double ITrackClockHost.SpeedFactor => speedFactor;
        int ITrackClockHost.RestartClockFixes { get => restartState.ClockFixes; set => restartState.ClockFixes = value; }
        bool ITrackClockHost.RestartDiagActive => RestartDiagActive;
        List<string> ITrackClockHost.RestartDiagLines => restartState.DiagLines;
        int ITrackClockHost.RestartDiagRun => restartState.DiagRun;
        System.Diagnostics.Stopwatch ITrackClockHost.RestartDiagClock => restartState.DiagClock;
    }
}
