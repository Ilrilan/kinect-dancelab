// MainWindow.Capture.cs — сенсор: трекер, запись, воспроизведение, сторож сессии.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
// Дробление по правилу размеров владельца (T111f8cv1): часы воспроизведения (ReplayClock),
// запись кнопкой «Запись» (SessionRecorder) и жизненный цикл сеанса сенсора
// (SensorSessionController с AttemptSessionWatchdog) вынесены в Features; окно держит поля
// этих типов и переходники с прежними именами, типами и доступностью, а поверхности
// ISensorSessionHost и ISessionRecorderHost реализует явно, по одной строке на член.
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
    internal sealed partial class MainWindow : Window, ISensorSessionHost, ISensorSessionView, ISessionRecorderHost
    {

        /// <summary>Переключение режима мгновенное (S16): тело в SensorSessionController (T111f8cv1).</summary>
        internal void OnModeChanged() => sensorSession.OnModeChanged(this); // internal: WindowChromeSetup (T111f8mw3)


        internal static int NearestUserId(SkeletonFrame frame, string trackerId) => CapturePeople.NearestUserId(frame, trackerId); // логика вынесена в CapturePeople (T111f8sl5); internal: InputWindowHost (T111f8in4)


        /// <summary>Выбор игрока — единственный владелец решения «кто игрок» (принцип 2, S131, T131b1):
        /// окно не выбирает игрока само, а каждый тик подаёт пикеру людей кадра и читает его выходы.</summary>
        internal readonly PlayerPicker playerPicker = new PlayerPicker(); // internal: Regression/PreGameNewcomerJournalRegression (T111f8sr)

        /// <summary>Подмена кадров прогоном (T131b2): список не null — UpdatePlayerPicker подаёт его
        /// вместо людей кадра, время двигает сам прогон аргументом; в конце шага прогон ставит null.</summary>
        internal List<PersonAt>? playerPickerFeed; // internal: Regression/PreGameNewcomerJournalRegression (T111f8sr)

        /// <summary>Предохранитель возврата (T131b2): истинен, пока возврат в начало выполняется, —
        /// повторный вход внутрь ReturnToStart из следующего Update невозможен.</summary>
        private bool returningToStart;


        /// <summary>Подача кадра пикеру (specs/player/scene.md, «Окно и захват», S131, T131b1):
        /// люди кадра с мерками и время сессии; дальше окно читает только его выходы (PlayerId и др.).
        /// Сессии или кадра нет — пикер не зовётся (нет ни людей, ни времени). Подмена прогоном
        /// (playerPickerFeed, T131b2): вместо людей кадра идёт список прогона, время — аргумент.
        /// После Update — возврат в начало по новичку (S131, T131b2): NewcomerId не пуст и возврат
        /// сейчас не выполняется — ReturnToStart; после возврата сложений нет, и NewcomerId
        /// обнуляется сам при следующем Update.</summary>
        internal void UpdatePlayerPicker(double? tSec = null) // internal: Regression/PreGameNewcomerJournalRegression (T111f8sr)
        {
            var s = session;
            double time;
            List<PersonAt> people;
            if (playerPickerFeed != null)
            {
                time = tSec ?? 0.0; // время двигает прогон; без аргумента — нуль часов пикера
                people = playerPickerFeed;
            }
            else
            {
                var frame = s?.Latest;
                if (s == null || frame == null)
                {
                    return;
                }

                ReconstructedPose? PoseOf(int id)
                {
                    return s.TryGetUser(id, out var pose, out _) ? pose : null;
                }

                // пол мерок — тот же, что в ритуале (StepRitual): демо считается от нуля
                var floor = ritualState.RitualDemo ? 0.0 : sceneFeature.FloorYm;
                time = s.Elapsed.TotalSeconds;
                people = CollectPeople(frame, s.TrackerId, PoseOf, floor);
            }

            // перезапуск сессии — время идёт назад, пикер сам сбрасывает наблюдения (контракт ядра)
            playerPicker.Update(time, people);
            gesturePersonId = playerPicker.PlayerId; // поле жестов — единственный мост к читателям вне потока интерфейса
            if (s != null)
            {
                s.FaceBodyId = playerPicker.PlayerId; // S132: лицо Kinect ведёт тело игрока; сессии нет — не пишется
            }
            if (playerPicker.NewcomerId != null && !returningToStart)
            {
                var newcomerId = playerPicker.NewcomerId.Value;
                returningToStart = true;
                try
                {
                    ReturnToStart("новичок в центре, человек " + newcomerId.ToString(CultureInfo.InvariantCulture));
                }
                finally
                {
                    returningToStart = false;
                }
            }
        }


        /// <summary>Люди кадра для пикера (S131, T131b1): на каждого человека — корень сырого кадра
        /// (то же имя и та же глубина, что в NearestUserId: модуль Z) и мерки по позе этого человека
        /// (BodyMeasures.FromPose с полом сцены — та же функция, что ритуал и узнавание). Позы нет —
        /// мерки null; корневого сустава нет — человек в кадр пикера не идёт (как в CollectBodySpots).</summary>
        internal static List<PersonAt> CollectPeople(SkeletonFrame frame, string trackerId, Func<int, ReconstructedPose?> poseOf, double floorYm) => CapturePeople.CollectPeople(frame, trackerId, poseOf, floorYm); // логика вынесена в CapturePeople (T111f8sl5)


        /// <summary>Известные сложения пикеру (редакция 3, «Окно и захват»): мерки выбранных профилей —
        /// те, что определили ритуал «три счёта»; зовётся при любом изменении профилей (ApplyProfiles)
        /// и при сбросе входа вдвоём (ResetDuoLogin).</summary>
        private void ApplyKnownBuilds()
        {
            playerPicker.SetKnownBuilds(KnownBuilds(duoSlotProfiles, profiles.Current));
        }


        /// <summary>Чистая сборка списка сложений (без окна): играют вдвоём (оба места закрепили
        /// профили) — мерки каждого профиля с валидным Reference; иначе соло — мерки текущего
        /// профиля, если валидны; действительных нет — пустой список (правило входа).</summary>
        internal static List<BodyMeasures> KnownBuilds(UserProfile?[] duoSlotProfiles, UserProfile? current) => PlayerKnownBuilds.Collect(duoSlotProfiles, current); // логика вынесена в PlayerKnownBuilds (T111f8sl5)


        /// <summary>Значения параметра --tracker: kinect, nuitrack-native, nuitrack-ai (nuitrack то же, что nuitrack-ai).</summary>
        internal static int IndexOfTracker(string name) => TrackerKeys.IndexOf(name); // логика вынесена в TrackerKeys (T111f8sl5); internal: WindowChromeSetup (T111f8mw3)


        internal async Task OnTrackerChanged() => await sensorSession.OnTrackerChanged(this); // internal: WindowChromeSetup (T111f8mw3)


        internal async Task OnSensorButton() => await sensorSession.OnSensorButton(this); // internal: WindowChromeSetup (T111f8mw3)


        /// <summary>Запись сессии по кнопке: тело в SessionRecorder (T111f8cv1).</summary>
        internal void ToggleRecord() => sessionRecord.ToggleRecord(this); // internal: WindowChromeSetup (T111f8mw3)


        /// <summary>Остановка записи: тело в SessionRecorder (T111f8cv1); зовут StopNow и контроллер через ISensorSessionHost.</summary>
        private int StopRecorder() => sessionRecord.StopRecorder(this);


        /// <summary>Сторож сессии Nuitrack-триала (T19): тело в AttemptSessionWatchdog (T111f8cv1).</summary>
        private void WatchAttemptSession() => sensorSession.WatchAttemptSession(this);


        /// <summary>Кадр записи: часы в ReplayClock (T111f8cv1), гейт регрессии остаётся в окне.</summary>
        private void TrackReplayFrame(SkeletonFrame frame)
        {
            replayClock.TrackFrame(frame.DeviceTimeUs);
            if (opts.Regress == "capture")
            {
                TrackCaptureGestures(); // протокол --regress capture (T111c): кадр записи в отдельный трекер жестов
            }
        }


        /// <summary>Секунда записи по последнему пришедшему кадру (T111b, T111c): часы в ReplayClock;
        /// кадра ещё не было — 0.</summary>
        internal double ReplaySec() => replayClock.Sec; // internal: Regression/CaptureRunRegression (T111f8sr)


        /// <summary>Строка отладки игры по записи (T111b): «запись: &lt;имя файла&gt; · &lt;секунда&gt; с
        /// из &lt;длительность&gt; · людей в кадре: N» в статусной строке — там же, где окно показывает
        /// прочие отладочные сведения (SayDebug/SetStatus), не чаще 4 раз в секунду. Без --replay
        /// и без запущенной сессии статусную строку не трогает.</summary>
        private void UpdateReplayDebug()
        {
            var s = session;
            var nowTicks = Clock.UtcNow.Ticks; // часы окна (T112s-a7)
            if (s == null || opts.Replay == null || lastReplayDebugTicks + 2_500_000 > nowTicks)
            {
                return;
            }

            double sec = ReplaySec(); // секунда записи по последнему кадру (T111b, T111c)

            var duration = s.Source is IRecordDurationSource recorded ? recorded.DurationSec : 0;
            var people = s.Latest?.Users.Count ?? 0;
            SetStatus(ReplayDebugText.Format(Path.GetFileName(opts.Replay), sec, duration, people)); // формат строки вынесен в ReplayDebugText (T111f8sl5)
            lastReplayDebugTicks = nowTicks;
        }


        /// <summary>Старт сенсора: тело в SensorSessionController (T111f8cv1); зовут прямой старт игры и регрессии.</summary>
        internal async Task StartAsync() => await sensorSession.StartAsync(this); // internal: WindowStartup (T111f8st4)


        private void StopNow()
        {
            AppendAttemptsForAll(done: false, sec: ClockSeconds()); // прерванная попытка до остановки сенсора (history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            timer.Stop();
            countdownTimer.Stop();
            RemoveSpeedSound(); // закрытие окна: второй элемент останавливается и закрывается (T106b)
            media2.Close(); // закрытие окна: носитель второго вида тоже закрывается (T109zb)
            StopRecorder();
            advisor?.StopNow(); // модель останавливается с окном (history, раздел 5, T103d2b)
            advisor?.Dispose();
            var old = session;
            if (old != null)
            {
                old.Source.FrameReceived -= TrackFloorY;
            }

            try
            {
                old?.Dispose();
            }
            catch (Exception)
            {
                // закрытие окна
            }

            session = null;
            preGame.SetSensor(false); // окно закрыто, «Перезаписать мерки» недоступна (S67, T71)
            sceneFeature.ClearRawFloor();

            StopSessionRecorder(); // запись скелета останавливается раньше журнала (T110ad2, контракт «Закрытие»)
            journal?.Note("event", "запись скелета: " + sessionSkeletonFrames.ToString(CultureInfo.InvariantCulture)
                + " кадров"); // кадры скелета — в итог закрытия (S2; сигнатура Dispose из T110ad1 не меняется)
            journal?.Dispose(); // строка exit — в конце StopNow (T110ad2, контракт «Закрытие»)
        }

        // --- T111f8mw: члены перенесены сюда из MainWindow.cs по основному месту использования, текст без изменений ---
        internal readonly Button sensorButton = new Button { Content = "Старт сенсора", Width = 110, Margin = new Thickness(0, 8, 8, 8) }; // internal: WindowChromeSetup (T111f8mw3)
        internal PlayerSession? session; // internal: Regression/PreGamePlaybackRegression (T111f8sr); осталось полем окна: прежний читатель отражением (FlowTutorialStepsTests, T111f8cv1)
        private string SelectedKey => debugPanel.TrackerBox.SelectedIndex == 2 ? "nuitrack-ai" : debugPanel.TrackerBox.SelectedIndex == 1 ? "nuitrack-native" : "kinect";
        // --- T111f8cv1: вынесенные части окна; окно подаёт себя хостом параметром метода ---
        private readonly ReplayClock replayClock = new ReplayClock(); // часы воспроизведения записи (B2)
        private readonly SessionRecorder sessionRecord = new SessionRecorder(); // запись кнопкой «Запись»
        private readonly SensorSessionController sensorSession; // сеанс сенсора и сторож триала (B3); создаёт конструктор окна с часами окна (T112s-a9)
        // --replay (specs/player/replay.md, раздел «Игра», T111b): троттлинг строки отладки
        // не чаще 4 раз в секунду; часы записи (первый и последний кадр) — в ReplayClock
        private long lastReplayDebugTicks; // Clock.UtcNow.Ticks: 250 мс = 2 500 000 тиков

        /// <summary>Сенсор должен идти: состояние в SensorSessionController, переходник с прежним
        /// именем для прямого старта игры (T111f8cv1).</summary>
        internal bool wantRunning // internal: WindowStartup (T111f8st4)
        {
            get => sensorSession.WantRunning;
            set => sensorSession.WantRunning = value;
        }

        // --- T111f8cv1: явные реализации поверхностей вынесенных типов, по одной строке на член ---
        bool ISensorSessionHost.SensorSceneModeSelected => debugPanel.ModeBox.SelectedIndex == 1; // индекс 1 — «Сцена сенсора» списка панели отладки (T112s-c6g)
        void ISensorSessionHost.SetTrackerBoxEnabled(bool enabled) => debugPanel.TrackerBox.IsEnabled = enabled; // список трекера остаётся у панели отладки окна (T112s-c6g)
        void ISensorSessionHost.SetSensorButtonEnabled(bool enabled) => sensorButton.IsEnabled = enabled;
        void ISensorSessionHost.SetSensorButtonText(string text) => sensorButton.Content = text;
        void ISensorSessionView.ShowViews(bool visible) => views.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        void ISensorSessionView.ShowSceneView(bool visible) => sensorPanel.SceneView.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        bool ISensorSessionHost.SceneMode { get => mode == AppMode.Scene; set => mode = value ? AppMode.Scene : AppMode.Probe; }
        PlayerSession? ISensorSessionHost.Session { get => session; set => session = value; }
        string ISensorSessionHost.SelectedKey => SelectedKey;
        Options ISensorSessionHost.Opts => opts;
        SessionJournal? ISensorSessionHost.Journal => journal;
        LiveRecorder? ISensorSessionHost.SessionRecorder { set => sessionRecorder = value; }
        DateTime ISensorSessionHost.LastSensorFrameUtc { set => lastSensorFrameUtc = value; }
        void ISensorSessionHost.SetStatus(string text) => SetStatus(text);
        void ISensorSessionHost.ResetBodyCalibration() => ResetBodyCalibration();
        void ISensorSessionHost.ResetReplayClock() => replayClock.Reset();
        void ISensorSessionHost.TrackFloorY(SkeletonFrame frame) => TrackFloorY(frame);
        void ISensorSessionHost.TrackReplayFrame(SkeletonFrame frame) => TrackReplayFrame(frame);
        void ISensorSessionHost.StopSessionRecorder() => StopSessionRecorder();
        int ISensorSessionHost.StopRecorder() => StopRecorder();
        void ISensorSessionHost.SetSensorIndicator(bool running) => preGame.SetSensor(running); // индикатор сенсора и «Перезаписать мерки» остаются у окна (T112a2-a)
        void ISensorSessionHost.SetGhostUser(CanonicalFrame? frame, double[]? deviationRad) => game.SetGhostUser(frame, deviationRad); // обе сцены (S135, T109ze-a2)
        ISceneActions ISensorSessionHost.SceneActions => sceneFeature; // контроллеру отдаётся узкая поверхность сцены (T112a2-a)
        PlayerSession? ISessionRecorderHost.session => session;
        string ISessionRecorderHost.Seq => opts.Seq;
        void ISessionRecorderHost.SetStatus(string text) => SetStatus(text);
        string ISessionRecorderHost.RepoRoot() => RepoRoot();
        string ISessionRecorderHost.recordButtonText { set => debugPanel.RecordButton.Content = value; }
    }
}
