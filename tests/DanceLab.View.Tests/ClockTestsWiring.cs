// T112s-a9 (правка по ревью): тесты проводки трёх необязательных параметров часов.
// На месте вызова проверяется, что подставные часы вызывающего класса доходят до метода:
// AttemptHudOps.LegHudLine (текст строки ноги), AttemptRestart.RestartFromZero (отметки
// в заглушке владельца), AttemptLiveRun.StepUserBody (окно калибровки соло). Окна WPF
// тесты не создают; носители и таймер живут на STA-потоке StaRunner.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Проводка часов вызывающего (T112s-a9): фиксированный момент отличим от
    /// системного времени, результат на месте вызова считается по подставным часам.</summary>
    public class ClockTestsWiring
    {
        private static readonly DateTime FixedUtc = new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        private static Dictionary<string, LimbLengths> LegLengths() => new Dictionary<string, LimbLengths>
        {
            ["LegLeft"] = new LimbLengths(0.50, 0.45),
            ["LegRight"] = new LimbLengths(0.50, 0.45),
        };

        private static CanonicalTrack Track() => new CanonicalTrack(60, 0.8, new List<CanonicalFrame>
        {
            new CanonicalFrame(0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0.9, 0),
            new CanonicalFrame(2, new double[24], new bool[8], 0, 0, 0, 0, 0, 0.9, 0),
        }, "synth", null);

        /// <summary>Факт: LegHudLine считает секунды калибровки от подставных часов сущности:
        /// окно сбора открыто на T-2с, подставные часы дают «калибрую 2 с», после шага 3 с;
        /// на системных часах строка была бы другой.</summary>
        [Fact]
        public void LegHudLine_FakeClock_SecondsFromOpsClock()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHudOpsHost();
                var view = new StubAttemptView();
                var state = new PlayState();
                var flags = new AttemptFlags(new StubAttemptFlow(), new CarrierState());
                var body = new StubAttemptBody();
                var ops = new AttemptHudOps(host, view, state, flags, body, null!, () => new StubAttemptScene());
                var clock = new FakeClock(FixedUtc);
                ops.Clock = clock;
                host.OptsValue.NoSensor = false;
                using var session = new PlayerSession("kinect", new StubSource(), () => null, () => "test");
                host.SessionValue = session;
                body.Calibration.Collect(new Dictionary<string, LimbLengths>(), 1, FixedUtc.AddSeconds(-2)); // окно сбора открыто 2 с назад по часам
                Assert.Equal("нога: калибрую 2 с", ops.LegHudLine(CultureInfo.InvariantCulture, seen: true));
                clock.AdvanceSeconds(1);
                Assert.Equal("нога: калибрую 3 с", ops.LegHudLine(CultureInfo.InvariantCulture, seen: true));
            });
        }

        /// <summary>Факт: RestartFromZero пишет окно защиты часов и штамп звука скорости от
        /// подставных часов AttemptRestart (часы окна через AttemptParts), а не от системных:
        /// обе отметки в заглушке владельца равны показанию подставных часов.</summary>
        [Fact]
        public void RestartFromZero_FakeClock_StampsFromRestartClock()
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var state = new PlayState();
                var owner = new RecordingRestartOwner();
                var timer = new DispatcherTimer();
                var flow = new StubAttemptFlow();
                var carrier = new CarrierState();
                var flags = new AttemptFlags(flow, carrier);
                var media = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
                var media2 = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
                var speedMedia = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
                var restart = new AttemptRestart(view, state, flags, carrier, media, media2, speedMedia, timer, null, owner,
                    () => owner, () => owner); // main зовёт history() безусловно до FromZero: RecordingRestartOwner реализует оба интерфейса
                owner.MediaOk = true;
                owner.VideoOk = false;
                owner.SpeedSoundFile = "x.wav";
                owner.SpeedSoundOpened = true;
                media.Source = new Uri("file:///C:/tmp/x.wav");
                var clock = new FakeClock(FixedUtc);
                restart.Clock = clock;
                restart.RestartFromZeroCore(); // путь RestartCore (AttemptRestart.cs:209-266) доходит до FromZero безусловно
                Assert.Equal(clock.UtcNow, owner.RestartClockGuardUtcValue);
                Assert.Equal(clock.UtcNow, owner.SpeedSoundAppliedUtcValue);
            });
        }

        /// <summary>Факт: окно калибровки соло в StepUserBody закрывается по подставным часам
        /// живого тика: первый вызов открывает окно на T, после шага подставных часов на 10 с
        /// калибровка зафиксирована; на системных часах за время теста она не закрылась бы.</summary>
        [Fact]
        public void StepUserBody_FakeClock_CalibrationByLiveRunClock()
        {
            var host = new StubLiveRunHost();
            var view = new StubAttemptView();
            var state = new PlayState();
            var body = new StubAttemptBody();
            var scene = new StubAttemptScene();
            var flags = new AttemptFlags(new StubAttemptFlow(), new CarrierState());
            var display = new UserBodyDisplay(view, body, state, () => host.TrackValue, () => scene);
            var picker = new PlayerPicker();
            var liveRun = new AttemptLiveRun(host, view, state, flags, body, display, picker, () => scene);
            var clock = new FakeClock(FixedUtc);
            liveRun.Clock = clock;
            host.TrackValue = Track();
            var pose = GestureDemo.Stance();
            liveRun.StepUserBody(body, 1.0, pose, LegLengths(), null, 1000, 0.86, out _);
            Assert.False(body.Calibration.Calibrated); // окно открыто на показании подставных часов
            clock.AdvanceSeconds(10);
            liveRun.StepUserBody(body, 2.0, pose, LegLengths(), null, 2000, 0.86, out _);
            Assert.True(body.Calibration.Calibrated); // окно закрылось по подставным часам
        }

        /// <summary>Факт: AttemptParts присваивает рестарту именно переданные фиче часы:
        /// AttemptFeature получает подставные часы, Parts.Restart.Clock тот же экземпляр;
        /// тест падает, если присваивание restart.Clock в AttemptParts убрать.</summary>
        [Fact]
        public void AttemptParts_FakeClock_RestartKeepsWiredClock()
        {
            StaRunner.Run(() =>
            {
                var host = new StubAttemptHost();
                host.SetupWpf();
                var card = new StubAttemptCard();
                var media = new StubAttemptMedia();
                var history = new StubAttemptHistory();
                var login = new StubAttemptLogin();
                var views = new StubAttemptViews();
                var scene = new StubAttemptScene();
                var clock = new FakeClock(FixedUtc);
                var feature = new AttemptFeature(host, new StubAttemptView(), null, new RestartState(), host.CarrierStateValue,
                    host.MediaValue, host.Media2Value, host.SpeedMediaValue, host.FollowerValue, host.PlayerPickerValue,
                    host.SoloBodyValue, host.DuoPlayersValue, host.StopPoseTrackersValue, host.StopPoseParamsValue,
                    host.CountdownTimerValue, () => card, () => media, () => history, () => login,
                    () => views, () => scene, new StubAttemptFlow(), clock);
                Assert.Same(clock, feature.Parts.Restart.Clock); // рестарт живёт на переданных часах окна
            });
        }

        /// <summary>Минимальный источник позы для сессии заглушки: путь LegHudLine тело сессии не читает.</summary>
        private sealed class StubSource : IPoseSource
        {
            public string TrackerId => "kinect";
            public SensorInfo Sensor => null!;
            public bool IsAvailable => false;
            event Action<SkeletonFrame> IPoseSource.FrameReceived { add { } remove { } }
            public void Start() { }
            public void Stop() { }
            public void Dispose() { }
        }
    }
}
