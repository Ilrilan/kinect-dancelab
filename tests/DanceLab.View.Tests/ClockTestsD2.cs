// T112s-a9: чтения часов частей A, B1, B2 на подставных часах с фиксированным моментом,
// без создания окна WPF. Места: три необязательных параметра часов (пункт 2 брифа),
// ворота, поза остановки, тики трекера, итог проверки, тикер обучения (пункты 6 и 7).
// Подкладка: общая FakeClock (FakeClock.cs). Окна WPF тесты не создают; MediaElement
// у рестарта запускается на STA-потоке StaRunner, как в RestartMediaTests.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Чтения часов на подставных часах (T112s-a9): фиксированный момент отличим от
    /// системного времени, интервалы и штампы считаются показаниями FakeClock.</summary>
    public class ClockTestsD2
    {
        private static readonly DateTime FixedUtc = new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private static Dictionary<string, LimbLengths> LegLengths() => new Dictionary<string, LimbLengths>
        {
            ["LegLeft"] = new LimbLengths(0.50, 0.45),
            ["LegRight"] = new LimbLengths(0.50, 0.45),
        };

        private static CanonicalTrack Track()
        {
            return new CanonicalTrack(60, 0.8, new List<CanonicalFrame>
            {
                new CanonicalFrame(0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0.9, 0),
                new CanonicalFrame(2, new double[24], new bool[8], 0, 0, 0, 0, 0, 0.9, 0),
            }, "synth", null);
        }

        // --- пункт 2: три необязательных параметра часов получают часы вызывающего ---

        /// <summary>Факт: секунды калибровки в строке ноги считаются от показания подставных
        /// часов (HudTexts.LegLine), а не от системного сейчас: окно открыто на момент T-2с,
        /// подставные часы дают 2 с и после шага 3 с; на системных часах строка была бы другой.</summary>
        [Fact]
        public void HudTexts_LegLine_FakeClock_CalibratingSeconds()
        {
            var cal = new BodyCalibration();
            Assert.Null(cal.Collect(new Dictionary<string, LimbLengths>(), 1, FixedUtc.AddSeconds(-2)));
            var clock = new FakeClock(FixedUtc);
            Assert.Equal("нога: калибрую 2 с", HudTexts.LegLine(Inv, false, true, cal, clock));
            clock.AdvanceSeconds(1);
            Assert.Equal("нога: калибрую 3 с", HudTexts.LegLine(Inv, false, true, cal, clock));
        }

        /// <summary>Факт: RestartMedia.FromZero пишет окно защиты часов и штамп звука скорости
        /// от часов вызывающего (AttemptRestart получает часы окна и передаёт их дальше).</summary>
        [Fact]
        public void RestartMedia_FromZero_FakeClock_StampsFromCallerClock()
        {
            StaRunner.Run(() =>
            {
                var owner = new RecordingRestartOwner();
                var media = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
                var media2 = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
                var speedMedia = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
                owner.MediaOk = true;
                owner.VideoOk = false;
                owner.SpeedSoundFile = "x.wav";
                owner.SpeedSoundOpened = true;
                media.Source = new Uri("file:///C:/tmp/x.wav");
                var clock = new FakeClock(FixedUtc);
                Func<IRecordCardActions> card = () => throw new NotSupportedException("card не зовётся в тесте FromZero");
                RestartMedia.FromZero(owner, media, media2, speedMedia, card, stoppedAtZero: false, clock);
                Assert.Equal(clock.UtcNow, owner.SpeedSoundAppliedUtcValue);
                Assert.Equal(clock.UtcNow, owner.RestartClockGuardUtcValue);
            });
        }

        /// <summary>Факт: окно калибровки соло в UserBodyStep.Step закрывается по показанию
        /// подставных часов: 0 с и 1 с не закрывают, 10 с закрывают и зовут действие соло.</summary>
        [Fact]
        public void UserBodyStep_Step_FakeClock_CalibrationWindowByClock()
        {
            var body = new StubAttemptBody();
            var clock = new FakeClock(FixedUtc);
            CalibrationResult? solo = null;
            var track = Track();
            var pose = GestureDemo.Stance();
            CanonicalFrame? frame;
            UserBodyStep.Step(() => track, body, 1.0, pose, LegLengths(), null, 1000, 0.8, paused: false, score: false,
                (p, us) => { }, () => 0.9, r => solo = r, out frame, clock);
            Assert.Null(solo); // окно калибровки открыто на показании подставных часов
            clock.AdvanceSeconds(1);
            UserBodyStep.Step(() => track, body, 2.0, pose, LegLengths(), null, 2000, 0.8, paused: false, score: false,
                (p, us) => { }, () => 0.9, r => solo = r, out frame, clock);
            Assert.Null(solo); // 1 с внутри окна: не закрылось
            clock.AdvanceSeconds(9);
            UserBodyStep.Step(() => track, body, 3.0, pose, LegLengths(), null, 3000, 0.8, paused: false, score: false,
                (p, us) => { }, () => 0.9, r => solo = r, out frame, clock);
            Assert.NotNull(solo); // 10 с: окно закрылось по подставным часам
        }

        // --- пункт 6: чтения части A на подставных часах без окна ---

        /// <summary>Факт: ожидание начальной позы срабатывает по подставным часам сущности:
        /// удержание открывается на показании подставных часов, после 3.6 с подставных часов
        /// (больше HoldSec умолчания 2.5) подаётся EmitStartPoseHeld; на системных часах за
        /// время теста порог не наберётся. Сторож сенсора здесь не участвует.</summary>
        [Fact]
        public void AttemptStartGateOps_FakeClock_HoldFromClock()
        {
            var host = new StubStartGateOpsHost();
            var view = new StubAttemptView();
            var clock = new FakeClock(FixedUtc);
            var ops = new AttemptStartGateOps(_ => true, host, view) { Clock = clock };
            host.StartGateValue = true;
            host.TrackValue = new CanonicalTrack(25.0, 0.8, new[] { StopPoseDemo.Pose() });
            host.HasPoseSourceValue = true;
            host.SoloBodyValue.LastFrame = StopPoseDemo.Pose();
            ops.UpdateStartGateTick(); // удержание открыто на показании подставных часов
            Assert.Equal(0, host.HeldCount);
            for (var i = 0; i < 12 && host.HeldCount == 0; i++)
            {
                clock.AdvanceSeconds(0.3);
                ops.UpdateStartGateTick();
            }

            Assert.Equal(1, host.HeldCount); // сработало на первом достижении HoldSec по подставным часам
        }

        /// <summary>Факт: поза остановки в кадре срабатывает по подставным часам: порог HoldSec
        /// 0.3 с набирается подстановкой по 0.05 с за тик (лимит тика 0.1 с); на системных часах
        /// десяток тиков подряд набрал бы на порядки меньше.</summary>
        [Fact]
        public void AttemptStopPoseOps_FakeClock_FireByClock()
        {
            var host = new StubStopPoseOpsHost();
            var view = new StubAttemptView();
            var clock = new FakeClock(FixedUtc);
            var trackers = new[] { new StopPoseTracker(host.ParamsValue) };
            var ops = new AttemptStopPoseOps(trackers, host.ParamsValue, host, view) { Clock = clock };
            host.ParamsValue.HoldSec = 0.3;
            host.TrackValue = new CanonicalTrack(25.0, 0.8, new[] { StopPoseDemo.Pose() });
            host.SoloBodyValue.LastFrame = StopPoseDemo.Pose();
            ops.UpdateStopPoseTick(12.0); // удержание открыто на показании подставных часов
            Assert.Empty(host.FiredPlayers);
            for (var i = 0; i < 20 && host.FiredPlayers.Count == 0; i++)
            {
                clock.AdvanceSeconds(0.05);
                ops.UpdateStopPoseTick(12.0 + (0.25 * (i + 1)));
            }

            Assert.Contains(0, host.FiredPlayers); // 1 с подставных часов: сработало
        }

        /// <summary>Факт: тик кадра записи пишется от подставных часов (captureLastFrameTicks),
        /// каждый Track обновляет поле значением Clock.UtcNow.Ticks.</summary>
        [Fact]
        public void CaptureGestureTracker_FakeClock_FrameTicksFromClock()
        {
            var clock = new FakeClock(FixedUtc);
            var tracker = new CaptureGestureTracker { Clock = clock };
            var host = new TrackerHost();
            tracker.Track(host);
            Assert.Equal(clock.UtcNow.Ticks, tracker.captureLastFrameTicks);
            clock.AdvanceSeconds(2);
            tracker.Track(host);
            Assert.Equal(clock.UtcNow.Ticks, tracker.captureLastFrameTicks);
        }

        // --- пункт 7: места частей B1 и B2, проверяемые без окна ---

        /// <summary>Факт: итог «сцена верна» ставит штамп проверки в сцену от подставных часов
        /// (SceneCheckFinish.WithCheck), а не от системного сейчас.</summary>
        [Fact]
        public void SceneCheckFinish_FakeClock_CheckStampFromClock()
        {
            var clock = new FakeClock(FixedUtc);
            var host = new StubSceneCheckHost();
            var view = new StubSceneCheckView();
            var state = new SceneCheckState();
            var finish = new SceneCheckFinish(host, new RecordingSceneCheckActions(), view, state, null) { Clock = clock };
            state.sceneCheckActive = true;
            state.sceneCheckErrors[0] = 0.02;
            state.sceneCheckErrors[1] = 0.04;
            state.sceneCheckErrors[2] = 0.03;
            finish.FinishSceneCheck(true);
            Assert.Equal(clock.UtcNow, host.SceneValue.CheckedUtc);
        }

        /// <summary>Факт: интервал тиков обучения считается по подставным часам: первый тик 0,
        /// после шага подставных часов на 0.05 с интервал 0.05 (зажим 0.1 не режет).</summary>
        [Fact]
        public void TutorialStepTicker_FakeClock_DtFromClock()
        {
            var clock = new FakeClock(FixedUtc);
            var ticker = new TutorialStepTicker(new TutorialHostStub(), new TutorialViewStub(), new GestureController(), null,
                new StopPoseTracker(new StopPoseParams()), new TutorialSpeaker(), new RecordingPreGameFlow(),
                () => null, () => { }, () => { }) { Clock = clock };
            Assert.Equal(0.0, ticker.Dt());
            clock.AdvanceSeconds(0.05);
            Assert.Equal(0.05, ticker.Dt(), 3);
        }

        /// <summary>Хост трекера протокола записи: двух членов интерфейса достаточно для тика.</summary>
        private sealed class TrackerHost : ICaptureGestureTrackerHost
        {
            public double ReplaySec() => 0;
            public ReconstructedPose? NearestPoseForGestures(bool hold) => null;
        }
    }
}
