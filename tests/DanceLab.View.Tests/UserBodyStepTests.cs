// tests/DanceLab.View.Tests/UserBodyStepTests.cs — T111f8u: безоконная проверка шага одного
// игрока UserBodyStep (тело StepUserBody из Features/AttemptFeature.cs, окружение приходит
// параметрами): готовый кадр демонстрации, пустые входы, условие скоринга (пауза, тот же t,
// новый t), сбор образца пола и порядок чтения пола, применение калибровки соло, сравнение
// на применённом сдвиге. Заглушка тела — StubAttemptBody из AttemptBodyStubs.cs,
// эталонные кадры и поза — как CanonSynth в тестах ядра. Окно не создаётся.

using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Шаг одного игрока без окна (T111f8u): семь фактов брифа на заглушке IAttemptBody.</summary>
    public class UserBodyStepTests
    {
        private readonly List<long> collectUs = new List<long>();
        private ReconstructedPose? collectPose;
        private double floorY = 0.9; // пол до сбора образца; сбор образца ставит 0.3, пол читается после сбора

        private static ReconstructedJoint J(string name, double x, double y, double z) =>
            new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1);

        /// <summary>Стоящая фигура лицом к +Z (как CanonSynth.Figure в тестах ядра).</summary>
        private static ReconstructedPose Pose() => new ReconstructedPose(1000, new List<ReconstructedJoint>
        {
            J("SpineBase", 0, 0.95, 0), J("SpineMid", 0, 1.25, 0), J("Neck", 0, 1.45, 0), J("Head", 0, 1.60, 0),
            J("ShoulderLeft", 0.25, 1.40, 0), J("ShoulderRight", -0.25, 1.40, 0),
            J("ElbowLeft", 0.25, 1.40, 0.28), J("ElbowRight", -0.25, 1.12, 0),
            J("WristLeft", 0.25, 1.40, 0.54), J("WristRight", -0.25, 0.86, 0),
            J("HipLeft", 0.10, 0.90, 0), J("HipRight", -0.10, 0.90, 0),
            J("KneeLeft", 0.10, 0.50, 0), J("KneeRight", -0.10, 0.50, 0),
            J("AnkleLeft", 0.10, 0.10, 0), J("AnkleRight", -0.10, 0.10, 0),
        });

        /// <summary>Кадр эталона: все восемь костей наклонены на angle вокруг X (как CanonSynth.Tilted).</summary>
        private static CanonicalFrame Tilted(double tSec, double angle)
        {
            var bones = new double[24];
            var valid = new bool[8];
            for (var i = 0; i < 8; i++)
            {
                bones[(i * 3) + 1] = -Math.Cos(angle);
                bones[(i * 3) + 2] = Math.Sin(angle);
                valid[i] = true;
            }

            return new CanonicalFrame(tSec, bones, valid, 0, 0, 0, 0, 0, 0.9, 0);
        }

        /// <summary>Эталонный трек из двух разных кадров на 0 и 2 с: сэмплы в разных точках различаются.</summary>
        private static CanonicalTrack Track() => new CanonicalTrack(60, 0.8,
            new List<CanonicalFrame> { Tilted(0, 0), Tilted(2, 0.5) }, "synth", null);

        private static Dictionary<string, LimbLengths> LegLengths() => new Dictionary<string, LimbLengths>
        {
            ["LegLeft"] = new LimbLengths(0.50, 0.45),
            ["LegRight"] = new LimbLengths(0.50, 0.45),
        };

        /// <summary>Шаг без окна: сбор образца пола записывает время кадра и ставит пол 0.3.</summary>
        private AttemptComparison? Step(IAttemptBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame, long deviceTimeUs,
            bool paused, bool score, Action<CalibrationResult>? solo, out CanonicalFrame? userFrame,
            Func<CanonicalTrack?>? track = null)
        {
            collectUs.Clear(); collectPose = null; floorY = 0.9;
            return UserBodyStep.Step(track ?? (() => Track()), body, t, pose, lengths, readyFrame, deviceTimeUs, 0.8,
                paused, score, CollectFloor, () => floorY, solo, out userFrame);
        }

        private void CollectFloor(ReconstructedPose pose, long deviceTimeUs)
        {
            collectUs.Add(deviceTimeUs); collectPose = pose;
            floorY = 0.3; // сбор образца «оценил» пол — функция пола возвращает это значение
        }

        /// <summary>Факт 1: readyFrame задан — LastFrame равен ему, сбор пола не зовётся, score false не обновляет оценку.</summary>
        [Fact]
        public void ReadyFrame_LastFrameReady_NoCollect_NoScore()
        {
            var body = new StubAttemptBody { Scorer = new AttemptScorer(Track()) };
            var ready = Tilted(1, 0.2);
            Step(body, 1, null, null, ready, 1000, paused: false, score: false, solo: null, out var frame);
            Assert.Same(ready, frame);
            Assert.Same(ready, body.LastFrame);
            Assert.Empty(collectUs);
            Assert.Null(body.LastScore);
            Assert.Equal(0, body.CoverageCount);
        }

        /// <summary>Факт 2: без позы, без длин и без трека — null, кадр последнего тика сброшен.</summary>
        [Fact]
        public void NullInputs_ReturnNull_LastFrameCleared()
        {
            var body = new StubAttemptBody { LastFrame = Tilted(0, 0) };
            Assert.Null(Step(body, 1, null, LegLengths(), null, 1000, false, true, null, out _));
            Assert.Null(body.LastFrame);

            Assert.Null(Step(body, 1, Pose(), null, null, 1000, false, true, null, out _));
            Assert.Null(body.LastFrame);

            Assert.Null(Step(body, 1, Pose(), LegLengths(), null, 1000, false, true, null, out _, track: () => null));
            Assert.Null(body.LastFrame);
        }

        /// <summary>Факт 3: условие скоринга — на паузе не копит, на том же t не копит, на новом t копит.</summary>
        [Fact]
        public void Scoring_PausedAndSameT_Skip_NewT_Updates()
        {
            var body = new StubAttemptBody { Scorer = new AttemptScorer(Track()) };
            Step(body, 1, Pose(), LegLengths(), null, 1000, paused: true, score: true, solo: null, out _);
            Assert.Null(body.LastScore); // на паузе оценка не обновляется
            Assert.Equal(0, body.CoverageCount);

            Step(body, 1, Pose(), LegLengths(), null, 2000, paused: false, score: true, solo: null, out _);
            Assert.Equal(1, body.CoverageCount); // новый t (LastScoredT был NaN): оценка пошла

            Step(body, 1, Pose(), LegLengths(), null, 3000, paused: false, score: true, solo: null, out _);
            Assert.Equal(1, body.CoverageCount); // тот же t: не обновляется

            Step(body, 2, Pose(), LegLengths(), null, 4000, paused: false, score: true, solo: null, out _);
            Assert.NotNull(body.LastScore); // новый t не на паузе: обновляется
            Assert.Equal(2, body.CoverageCount);
            Assert.Equal(2 * body.LastScore!.Coverage, body.CoverageSum, 10);
            Assert.Equal(2, body.LastScoredT, 10);
        }

        /// <summary>Факт 4: сбор пола зовётся с той же позой и временем кадра и только без readyFrame.</summary>
        [Fact]
        public void CollectFloorSample_OnlyOnLivePath_SameArgs()
        {
            var body = new StubAttemptBody();
            Step(body, 1, null, null, Tilted(1, 0.2), 1000, false, false, null, out _);
            Assert.Empty(collectUs);

            var pose = Pose();
            Step(body, 1, pose, LegLengths(), null, 1000, false, false, null, out _);
            Assert.Equal(new long[] { 1000 }, collectUs);
            Assert.Same(pose, collectPose);
        }

        /// <summary>Факт 5: пол читается после сбора образца — в кадре пол, поставленный сбором.</summary>
        [Fact]
        public void Floor_ReadAfterCollectSample()
        {
            var body = new StubAttemptBody();
            Step(body, 1, Pose(), LegLengths(), null, 1000, false, false, null, out var frame);
            Assert.Single(collectUs);
            Assert.Equal((0.95 - 0.3) / 0.8, frame!.RootHeight, 10); // корень 0.95 над полом 0.3, нога профиля 0.8
            Assert.NotEqual((0.95 - 0.9) / 0.8, frame.RootHeight, 10); // не значение пола до сбора
        }

        /// <summary>Факт 6: soloCalibrated зовётся при закрытии калибровки (окно 5 с открыто заранее,
        /// как в HudTextsTests.LegLine_Calibrated_LegReady) и не зовётся, когда он null.</summary>
        [Fact]
        public void SoloCalibrated_WhenCalibrationClosed_NullSkipped()
        {
            var calls = new List<CalibrationResult>();
            var open = new StubAttemptBody(); // окно сбора открыто этим же шагом, но не закрыто: колбэка нет
            Step(open, 1, Pose(), LegLengths(), null, 1000, false, false, calls.Add, out _);
            Assert.Empty(calls);

            var closed = new StubAttemptBody();
            Assert.Null(closed.Calibration.Collect(new Dictionary<string, LimbLengths>(), 1, DateTime.UtcNow.AddSeconds(-10)));
            Step(closed, 1, Pose(), LegLengths(), null, 2000, false, false, calls.Add, out _);
            Assert.Equal(0.95, Assert.Single(calls).LegM, 10); // 0.50 + 0.45 из LegLengths

            var pre = new StubAttemptBody();
            Assert.Null(pre.Calibration.Collect(LegLengths(), 1, DateTime.UtcNow.AddSeconds(-10)));
            Assert.NotNull(pre.Calibration.Collect(LegLengths(), 2, DateTime.UtcNow));
            AttemptComparison? result = null;
            CanonicalFrame? frame;
            var ex = Record.Exception(() => result = UserBodyStep.Step(() => Track(), pre, 1, Pose(), LegLengths(),
                null, 1000, 0.8, false, false, CollectFloor, () => floorY, null, out frame));
            Assert.Null(ex); // solo null: шаг не падает, применение калибровки — во фиче
            Assert.NotNull(result);
        }

        /// <summary>Факт 7: сравнение возвращается на применённом сдвиге — эталон на t - shift, не на t.</summary>
        [Fact]
        public void Comparison_SampledOnAppliedShift()
        {
            var body = new StubAttemptBody { LastScore = new AttemptScore(0.5, 0.75, 2, 0.8, 0.5) };
            var result = Step(body, 1, Pose(), LegLengths(), null, 1000, paused: false, score: false, solo: null, out var frame);
            Assert.Equal(AttemptComparer.Compare(Track().Sample(0.5), frame!).MeanDeviationRad, result!.MeanDeviationRad, 10);
            Assert.Equal(AttemptComparer.Compare(Track().Sample(0.5), frame!).Coverage, result.Coverage, 10);
            Assert.NotEqual(AttemptComparer.Compare(Track().Sample(1.0), frame!).MeanDeviationRad, result.MeanDeviationRad, 10);
        }
    }
}
