// Тесты сущности AttemptLiveRun (T111f8af3): живой тик фичи попытки — без сессии тик сбрасывает
// показ тела и не пишет оценку, в показе скоринг отключён, тик вдвоём уходит в хост, сброс
// калибровки доходит до показа тела. Хост сущности — локальная заглушка, вид и сцена —
// существующие заглушки; окно не запускается.
using System;
using System.Collections.Generic;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка фичи и окна для живого тика (T111f8af3): ровно члены
    /// IAttemptLiveHost; перевод тика вдвоём считает счётчиком.</summary>
    internal sealed class StubLiveRunHost : IAttemptLiveHost
    {
        public bool DuoAttemptOnValue = false;
        public int DuoUpdateCount;
        public Options OptsValue = new Options();
        public CanonicalTrack? TrackValue = null;
        public PlayerSession? SessionValue = null;

        public PlayerSession? Session => SessionValue;
        public Options Opts => OptsValue;
        public CanonicalTrack? Track => TrackValue;
        public bool DuoAttemptOn() => DuoAttemptOnValue;
        public void UpdateLiveDuo(double t) => DuoUpdateCount++;
        public bool CoverageOk(AttemptComparison comparison) => true; // правило покрытия: заглушка всегда true
        public double PoseScore01(double meanDevRad) => 0.5;
        public double ProfileLegM() => 0.86;
    }

    public class AttemptLiveRunTests
    {
        private static (AttemptLiveRun Run, StubLiveRunHost Host, StubAttemptView View, PlayState State,
            StubAttemptBody Body, StubAttemptScene Scene, PlayerPicker Picker, StubAttemptFlow Flow) Create()
        {
            var host = new StubLiveRunHost();
            var view = new StubAttemptView();
            var state = new PlayState();
            var body = new StubAttemptBody();
            var scene = new StubAttemptScene();
            var flow = new StubAttemptFlow(); // двойник потока: шаг ставит тест, как автомат до действия
            var flags = new AttemptFlags(flow, new CarrierState()); // признаки хода из шага и данных носителя (C1c)
            var display = new UserBodyDisplay(view, body, state, () => host.TrackValue, () => scene); // показ тела (T111f8sl15)
            var picker = new PlayerPicker();
            return (new AttemptLiveRun(host, view, state, flags, body, display, picker, () => scene),
                host, view, state, body, scene, picker, flow);
        }

        /// <summary>Канонический кадр-пустышка в момент tSec: кости без валидных значений.</summary>
        private static CanonicalFrame EmptyFrame(double tSec)
        {
            return new CanonicalFrame(tSec, new double[CanonicalFrame.BoneCount * 3], new bool[CanonicalFrame.BoneCount],
                0.0, 0.0, 0.0, 0.0, 0.0, 1.14, 0.0);
        }

        /// <summary>Игрок входом в центре зоны становится игроком (как в PlayerPickerTests).</summary>
        private static void PickPlayer(PlayerPicker picker, int id)
        {
            for (var t = 0.0; t <= 6.0 && picker.PlayerId != id; t += 1.0 / 30.0)
            {
                picker.Update(t, new[] { new PersonAt(id, 2.0, 0.0, 1.0, null) });
            }
        }

        /// <summary>Кадр с одним человеком (id) и рукой из трёх суставов: достройка даёт позу.</summary>
        private static SkeletonFrame FrameWithUser(int id)
        {
            var joints = new List<RawJoint>
            {
                new RawJoint("ShoulderLeft", 0.2, 0.4, 2.5, null, "tracked"),
                new RawJoint("ElbowLeft", 0.35, 0.15, 2.6, null, "tracked"),
                new RawJoint("WristLeft", 0.45, -0.05, 2.7, null, "tracked")
            };
            return new SkeletonFrame(33333L, 637000000000000000L, new List<TrackedUser> { new TrackedUser(id, joints) }, null);
        }

        /// <summary>Без сессии тик сбрасывает показ тела: призрак пуст, процент позы обнулён,
        /// кадр игрока сброшен, оценка не пишется.</summary>
        [Fact]
        public void Tick_NoSession_ResetsDisplay_NoScore()
        {
            var (run, _, view, state, body, _, _, _) = Create();
            state.LivePose01 = 0.7;
            state.LivePoseValid = true;

            run.UpdateLive(12.0); // сессии нет и демо нет: тик сбрасывает показ тела

            Assert.Contains("SetGhostUser False", view.Calls);
            Assert.Equal(0, state.LivePose01);
            Assert.False(state.LivePoseValid);
            Assert.Null(body.LastFrame);
            Assert.Null(body.LastScore); // оценка не пишется
        }

        /// <summary>В показе (шаг Preview) тик не пишет оценку: скоринг отключён, процент позы
        /// не пересчитывается, призрак игрока отключён (S106, T109o2).</summary>
        [Fact]
        public void Tick_PreviewMode_DoesNotScore()
        {
            var (run, host, view, state, body, _, picker, flow) = Create();
            var track = new CanonicalTrack(25.0, 0.8, new[] { EmptyFrame(2.5) });
            host.TrackValue = track;
            body.Scorer = new AttemptScorer(track);
            state.LivePose01 = 0.7;
            state.LivePoseValid = true;
            flow.Step = PlaySteps.Preview; // показ (S106): оценка не ведётся
            var source = new FakeSource();
            using var session = new PlayerSession("kinect", source, () => null, () => "test");
            PickPlayer(picker, 7);
            source.Push(FrameWithUser(7)); // игрок в кадре
            host.SessionValue = session;
            Assert.Equal(7, picker.PlayerId); // рамка факта: пикер выбрал игрока

            run.UpdateLive(12.0);

            Assert.Null(body.LastScore); // в показе оценка не пишется
            Assert.Equal(0.7, state.LivePose01); // процент позы в показе не пересчитывается
            Assert.True(state.LivePoseValid);
            Assert.Contains("SetGhostUser False", view.Calls); // призрак игрока в показе отключён (S106)
        }

        /// <summary>При игре вдвоём тик целиком уходит в UpdateLiveDuo хоста: соло-показ
        /// не трогается (trial-duel, T107d).</summary>
        [Fact]
        public void Tick_DuoAttempt_TicksToHost()
        {
            var (run, host, view, _, _, _, _, _) = Create();
            host.DuoAttemptOnValue = true;

            run.UpdateLive(5.0);

            Assert.Equal(1, host.DuoUpdateCount);
            Assert.Empty(view.Calls); // соло-показ не трогается
        }

        /// <summary>Сброс калибровки доходит до показа тела: калибровка сброшена, сцена сбрасывает
        /// пол, пропорции призрака идут от трека (T19, UserBodyDisplay).</summary>
        [Fact]
        public void ResetBodyCalibration_ReachesBodyDisplay()
        {
            var (run, host, view, _, body, scene, _, _) = Create();
            host.TrackValue = new CanonicalTrack(25.0, 0.8, new[] { EmptyFrame(2.5) });
            body.Calibration.Collect(new Dictionary<string, LimbLengths>(), 12345L, DateTime.UtcNow); // сбор начат
            Assert.True(body.Calibration.CalibStart.HasValue); // рамка факта: калибровка собиралась

            run.ResetBodyCalibration(); // смена трекера сбрасывает калибровку ноги и оценку пола (T19)

            Assert.False(body.Calibration.CalibStart.HasValue); // калибровка сброшена
            Assert.Contains("ResetFloor", scene.Calls); // сцена сбрасывает пол
            Assert.Contains("SetGhostLengths", view.Calls); // пропорции призрака идут от трека
        }

        /// <summary>Фейковый источник позы: кадры подаются вручную, сенсор не нужен.</summary>
        private sealed class FakeSource : IPoseSource
        {
            public string TrackerId => "kinect-sdk-2";

            public SensorInfo Sensor { get; } = new SensorInfo("fake", null, null, null);

            public bool IsAvailable => true;

            public event Action<SkeletonFrame>? FrameReceived;

            public void Start()
            {
            }

            public void Stop()
            {
            }

            public void Dispose()
            {
            }

            public void Push(SkeletonFrame frame)
            {
                FrameReceived?.Invoke(frame);
            }
        }
    }
}
