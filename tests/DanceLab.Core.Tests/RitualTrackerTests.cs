using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Отслеживатель ритуала (specs/player/trial-pre-game.md, S59, S63, T67): фазы, счёты, пропуски с запасом, таймаут, терминальные состояния и заморозка.</summary>
    public class RitualTrackerTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        private const double HeadY = 1.70;

        private const double FloorYm = 0.0;

        private const double UpperArmM = 0.28;

        private const double ForearmM = 0.26;

        /// <summary>Удержание, передаваемое трекеру: умолчание настроек (specs/player/trial-settings.md); числа шагов считаются от него.</summary>
        private const double HoldSec = TuningSettings.DefaultHoldSec;

        /// <summary>HoldSec в шагах 1/30 с (первый кадр начинает удержание, счёт на кадре через HoldSec).</summary>
        private static int HoldSteps()
        {
            return (int)Math.Round(HoldSec / Step);
        }

        /// <summary>TimeoutSec в шагах 1/30 с от первого кадра с человеком.</summary>
        private static int TimeoutSteps()
        {
            return (int)Math.Round(RitualTracker.TimeoutSec / Step);
        }

        private static ReconstructedJoint J(string name, double x, double y, double z)
        {
            return new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1);
        }

        /// <summary>Поза с заданными углами обеих рук (от вертикали вниз) и всеми нужными суставами; лодыжкам можно задать происхождение.</summary>
        private static ReconstructedPose Pose(double leftDeg, double rightDeg, JointOrigin ankleOrigin = JointOrigin.Measured)
        {
            var leftRad = leftDeg * Math.PI / 180.0;
            var rightRad = rightDeg * Math.PI / 180.0;
            var leftElbowX = -0.20 - (UpperArmM * Math.Sin(leftRad));
            var leftElbowY = 1.40 - (UpperArmM * Math.Cos(leftRad));
            var rightElbowX = 0.20 + (UpperArmM * Math.Sin(rightRad));
            var rightElbowY = 1.40 - (UpperArmM * Math.Cos(rightRad));
            var ankleConfidence = ankleOrigin == JointOrigin.Invalid ? 0.0 : 1.0;

            return new ReconstructedPose(0, new List<ReconstructedJoint>
            {
                J("Head", 0, HeadY, 0),
                J("ShoulderLeft", -0.20, 1.40, 0),
                J("ShoulderRight", 0.20, 1.40, 0),
                J("ElbowLeft", leftElbowX, leftElbowY, 0),
                J("ElbowRight", rightElbowX, rightElbowY, 0),
                J("WristLeft", leftElbowX - (ForearmM * Math.Sin(leftRad)), leftElbowY - (ForearmM * Math.Cos(leftRad)), 0),
                J("WristRight", rightElbowX + (ForearmM * Math.Sin(rightRad)), rightElbowY - (ForearmM * Math.Cos(rightRad)), 0),
                J("HipLeft", -0.10, 0.90, 0),
                J("HipRight", 0.10, 0.90, 0),
                J("KneeLeft", -0.10, 0.50, 0),
                J("KneeRight", 0.10, 0.50, 0),
                new ReconstructedJoint("AnkleLeft", -0.10, 0.10, 0, ankleOrigin, ankleConfidence),
                new ReconstructedJoint("AnkleRight", 0.10, 0.10, 0, ankleOrigin, ankleConfidence),
            });
        }

        /// <summary>Подаёт frames кадров подряд с шагом 1/30 с начиная с fromSec, возвращает состояние последнего.</summary>
        private static RitualState Run(RitualTracker tracker, double fromSec, int frames, double leftDeg, double rightDeg)
        {
            var state = tracker.Update(fromSec, Pose(leftDeg, rightDeg), FloorYm);
            for (var i = 1; i < frames; i++)
            {
                state = tracker.Update(fromSec + (i * Step), Pose(leftDeg, rightDeg), FloorYm);
            }

            return state;
        }

        /// <summary>Полный ритуал: Waiting → Settle с растущим прогрессом → три счёта → Done с мерками и углом 150.</summary>
        [Fact]
        public void FullRitual_CountsThreeTimesAndProducesMeasures()
        {
            var tracker = new RitualTracker(HoldSec);

            // До первого кадра человека — ожидание.
            var before = tracker.Update(0.0, null, FloorYm);
            Assert.Equal(RitualPhase.Waiting, before.Phase);
            Assert.True(before.Count == 0);
            Assert.Equal(0.0, before.Progress01, 1e-9);

            // Стойка: фаза Settle с растущим прогрессом, человек виден целиком.
            var first = tracker.Update(Step, Pose(0, 0), FloorYm);
            Assert.Equal(RitualPhase.Settle, first.Phase);
            Assert.True(first.FullyVisible);
            var tenth = tracker.Update(10 * Step, Pose(0, 0), FloorYm);
            Assert.Equal(RitualPhase.Settle, tenth.Phase);
            Assert.True(tenth.Progress01 > first.Progress01);

            // Стойка длительностью SettleSec завершается переходом в ArmsOut.
            var settled = Run(tracker, 11 * Step, 21, 0, 0);
            Assert.Equal(RitualPhase.ArmsOut, settled.Phase);

            // Угол 90, удержанный HoldSec от начала удержания (32/30): счёт 1 засчитан.
            var counted1 = Run(tracker, 32 * Step, HoldSteps() + 1, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted1.Phase);
            Assert.Equal(1, counted1.Count);

            // Угол 150, удержанный HoldSec: счёт 2 засчитан.
            var counted2 = Run(tracker, 153 * Step, HoldSteps() + 1, 150, 150);
            Assert.Equal(RitualPhase.ArmsDown, counted2.Phase);
            Assert.Equal(2, counted2.Count);

            // Угол 0, удержанный HoldSec: ритуал завершён.
            var done = Run(tracker, 274 * Step, HoldSteps() + 1, 0, 0);
            Assert.Equal(RitualPhase.Done, done.Phase);
            Assert.Equal(3, done.Count);
            Assert.Equal(1.0, done.Progress01, 1e-9);
            Assert.True(done.FullyVisible);

            // Мерки: рост по полу и макушке, угол — медиана образцов «вверх».
            Assert.NotNull(done.Measures);
            Assert.True(done.Measures!.IsValid);
            // рост буквально: голова на 1.70 над полом 0 плюс 0.18 до макушки (S134); ожидание числом, не формулой реализации
            Assert.Equal(1.88, done.Measures!.HeightM, 9);
            Assert.NotNull(done.ShoulderElevDeg);
            Assert.Equal(150.0, done.ShoulderElevDeg!.Value, 1e-9);
        }

        /// <summary>Удержание на 0,1 c короче HoldSec счёт не засчитывает, ровно HoldSec — засчитывает; прогресс равен доле удержания.</summary>
        [Fact]
        public void HoldJustUnderHoldSec_NotCounted_AtHoldSec_Counted()
        {
            var shortSteps = (int)Math.Round((HoldSec - 0.1) / Step); // HoldSec − 0,1 c в шагах 1/30 с
            var holdSteps = HoldSteps();                                            // HoldSec в шагах 1/30 с
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);                                           // стойка → ArmsOut на 31/30

            // Удержание 3,9 c (HoldSec − 0,1 c): счёта ещё нет, прогресс равен доле удержания.
            var almost = Run(tracker, 32 * Step, shortSteps + 1, 90, 90);           // кадры 32/30..149/30
            Assert.Equal(RitualPhase.ArmsOut, almost.Phase);
            Assert.True(almost.Count == 0);
            Assert.Equal((shortSteps * Step) / HoldSec, almost.Progress01, 9);

            // Ещё 0,1 c — суммарно ровно HoldSec от начала удержания (32/30): счёт 1 засчитан.
            var counted = Run(tracker, (33 + shortSteps) * Step, holdSteps - shortSteps, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }

        /// <summary>Руки опущены раньше удержания: возврат в Settle, счёт 0.</summary>
        [Fact]
        public void ArmsLoweredBeforeHold_ReturnsToSettleWithZeroCount()
        {
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);        // стойка → ArmsOut
            Run(tracker, 32 * Step, 9, 90, 90);  // 9 кадров = 8/30 c удержания — меньше HoldSec

            var lowered = tracker.Update(41 * Step, Pose(0, 0), FloorYm);

            Assert.Equal(RitualPhase.Settle, lowered.Phase);
            Assert.True(lowered.Count == 0);
        }

        /// <summary>Разница сторон больше SideDiffMaxDeg — кадр без человека; после RitualTracker.GraceSec состояние сброшено, ритуал проходит заново.</summary>
        [Fact]
        public void SideDifferenceTooBig_IsNoPerson_AndResetsAfterGrace()
        {
            var tracker = new RitualTracker(HoldSec);
            var t = Step;
            Run(tracker, t, 31, 0, 0);       // стойка → ArmsOut
            t += 31 * Step;
            Run(tracker, t, 9, 90, 90);      // часть удержания
            t += 9 * Step;

            // Левая 90, правая 20: разница 70 больше SideDiffMaxDeg.
            var absent = tracker.Update(t, Pose(90, 20), FloorYm);
            Assert.Equal(RitualPhase.Waiting, absent.Phase);
            t += Step;

            // Больше RitualTracker.GraceSec — полный сброс.
            t += RitualTracker.GraceSec + Step;
            var reset = tracker.Update(t, Pose(90, 20), FloorYm);
            Assert.Equal(RitualPhase.Waiting, reset.Phase);
            Assert.True(reset.Count == 0);
            t += Step;

            // Дальнейший правильный ритуал проходит с нуля до Done.
            Run(tracker, t, 31, 0, 0);
            t += 31 * Step;
            Run(tracker, t, HoldSteps() + 1, 90, 90);
            t += (HoldSteps() + 1) * Step;
            Run(tracker, t, HoldSteps() + 1, 150, 150);
            t += (HoldSteps() + 1) * Step;
            var done = Run(tracker, t, HoldSteps() + 1, 0, 0);

            Assert.Equal(RitualPhase.Done, done.Phase);
            Assert.Equal(3, done.Count);
        }

        /// <summary>Лодыжка с происхождением Invalid — человек виден не целиком, фаза Waiting.</summary>
        [Fact]
        public void AnkleWithInvalidOrigin_IsNoPerson()
        {
            var tracker = new RitualTracker(HoldSec);

            var state = tracker.Update(Step, Pose(0, 0, JointOrigin.Invalid), FloorYm);

            Assert.Equal(RitualPhase.Waiting, state.Phase);
            Assert.False(state.FullyVisible);
        }

        /// <summary>Короткий пропуск (один кадр) сохраняет прогресс удержания и не откладывает счёт.</summary>
        [Fact]
        public void ShortGap_KeepsHoldProgressAndCountsOnTime()
        {
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);        // стойка → ArmsOut
            Run(tracker, 32 * Step, 9, 90, 90);  // 9 кадров = 8/30 c удержания: начало = 32/30

            // Пропуск одного кадра: фаза Waiting.
            var gap = tracker.Update(41 * Step, null, FloorYm);
            Assert.Equal(RitualPhase.Waiting, gap.Phase);

            // Возврат: фаза ArmsOut, прогресс не меньше, чем перед пропуском.
            var resumed = tracker.Update(42 * Step, Pose(90, 90), FloorYm);
            Assert.Equal(RitualPhase.ArmsOut, resumed.Phase);
            Assert.True(resumed.Progress01 >= (8 * Step) / HoldSec);

            // Счёт 1 при 32/30 + HoldSec = 107/30 — как и без пропуска, то есть не позже плюс RitualTracker.GraceSec.
            var counted = Run(tracker, 43 * Step, HoldSteps() - 10, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }

        /// <summary>Таймаут без стойки: мерок нет, счёт 0, момент в пределах кадра от TimeoutSec.</summary>
        [Fact]
        public void Timeout_WithoutSettleSamples_GivesNullMeasures()
        {
            var tracker = new RitualTracker(HoldSec);
            RitualState state = null!;
            var timedOutAt = -1;
            var timeoutSteps = TimeoutSteps();
            for (var i = 0; i <= timeoutSteps + 5; i++)
            {
                state = tracker.Update(Step + (i * Step), Pose(60, 60), FloorYm);
                if (state.Phase == RitualPhase.TimedOut)
                {
                    timedOutAt = i;
                    break;
                }
            }

            Assert.Equal(RitualPhase.TimedOut, state.Phase);
            Assert.Null(state.Measures);
            Assert.True(state.Count == 0);

            // Не раньше TimeoutSec от первого кадра и не позже чем на кадр позже.
            Assert.InRange(timedOutAt, timeoutSteps, timeoutSteps + 1);
        }

        /// <summary>Таймаут после двух секунд стойки: мерки по образцам стойки валидны.</summary>
        [Fact]
        public void Timeout_AfterSettle_GivesValidMeasures()
        {
            var tracker = new RitualTracker(HoldSec);
            RitualState state = null!;
            for (var i = 0; i <= TimeoutSteps() + 5; i++)
            {
                // Стойка 2 c (кадры 0..59), затем угол 60.
                var angle = i < 60 ? 0.0 : 60.0;
                state = tracker.Update(Step + (i * Step), Pose(angle, angle), FloorYm);
                if (state.Phase == RitualPhase.TimedOut)
                {
                    break;
                }
            }

            Assert.Equal(RitualPhase.TimedOut, state.Phase);
            Assert.NotNull(state.Measures);
            Assert.True(state.Measures!.IsValid);
        }

        /// <summary>Done держится на любых кадрах, Reset возвращает Waiting, ритуал проходится заново.</summary>
        [Fact]
        public void DoneState_HoldsUntilReset_AndResetRestarts()
        {
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);
            Run(tracker, 32 * Step, HoldSteps() + 1, 90, 90);
            Run(tracker, 153 * Step, HoldSteps() + 1, 150, 150);
            var done = Run(tracker, 274 * Step, HoldSteps() + 1, 0, 0);
            Assert.Equal(RitualPhase.Done, done.Phase);
            Assert.NotNull(done.Measures);

            // Любые кадры после Done возвращают то же состояние с теми же мерками.
            var moreHuman = Run(tracker, 395 * Step, 5, 120, 120);
            var moreNull = tracker.Update(400 * Step + (2 * RitualTracker.GraceSec), null, FloorYm);
            Assert.Equal(RitualPhase.Done, moreHuman.Phase);
            Assert.Same(done.Measures, moreHuman.Measures);
            Assert.Equal(RitualPhase.Done, moreNull.Phase);
            Assert.Same(done.Measures, moreNull.Measures);
            Assert.Equal(done.ShoulderElevDeg, moreNull.ShoulderElevDeg);

            // Reset возвращает Waiting, ритуал проходится заново.
            tracker.Reset();
            var waiting = tracker.Update(404 * Step, null, FloorYm);
            Assert.Equal(RitualPhase.Waiting, waiting.Phase);
            var again = Run(tracker, 405 * Step, 31, 0, 0);
            Assert.Equal(RitualPhase.ArmsOut, again.Phase);
        }

        /// <summary>TimedOut держится на любых кадрах до Reset.</summary>
        [Fact]
        public void TimedOutState_HoldsUntilReset()
        {
            var tracker = new RitualTracker(HoldSec);
            RitualState timedOut = null!;
            for (var i = 0; i <= TimeoutSteps() + 5; i++)
            {
                timedOut = tracker.Update(Step + (i * Step), Pose(60, 60), FloorYm);
                if (timedOut.Phase == RitualPhase.TimedOut)
                {
                    break;
                }
            }

            Assert.Equal(RitualPhase.TimedOut, timedOut.Phase);

            var moreHuman = tracker.Update(Step + (901 * Step), Pose(0, 0), FloorYm);
            var moreNull = tracker.Update(Step + (902 * Step) + RitualTracker.GraceSec, null, FloorYm);
            Assert.Equal(RitualPhase.TimedOut, moreHuman.Phase);
            Assert.Equal(RitualPhase.TimedOut, moreNull.Phase);
        }

        /// <summary>Таймаут не сбрасывается одиночным пропуском: наступает через TimeoutSec от первого кадра.</summary>
        [Fact]
        public void Timeout_NotResetBySingleGap()
        {
            var tracker = new RitualTracker(HoldSec);
            RitualState state = null!;
            var timedOutAt = -1;
            var timeoutSteps = TimeoutSteps();
            for (var i = 0; i <= timeoutSteps + 10; i++)
            {
                // Один кадр без человека на четвёртой секунде (кадр 119 ≈ 4.0 c).
                ReconstructedPose? pose = i == 119 ? null : Pose(60, 60);
                state = tracker.Update(Step + (i * Step), pose, FloorYm);
                if (state.Phase == RitualPhase.TimedOut)
                {
                    timedOutAt = i;
                    break;
                }
            }

            Assert.Equal(RitualPhase.TimedOut, state.Phase);

            // Плюс-минус кадр от TimeoutSec от первого кадра.
            Assert.InRange(timedOutAt, timeoutSteps - 1, timeoutSteps + 2);
        }

        /// <summary>Угол между диапазонами замораживает прогресс: счёт сдвинут на длину заморозки, а не идёт по старому началу удержания.</summary>
        [Fact]
        public void Freeze_OutOfRangeAngle_ShiftsHoldInsteadOfReset()
        {
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);        // стойка → ArmsOut на 31/30
            Run(tracker, 32 * Step, 9, 90, 90);  // 9 кадров угла 90: начало удержания = 32/30

            // Угол 120 (между диапазонами) 0.3 c: фаза и счёт не меняются, прогресс заморожен.
            var frozen = Run(tracker, 41 * Step, 9, 120, 120);
            Assert.Equal(RitualPhase.ArmsOut, frozen.Phase);
            Assert.True(frozen.Count == 0);

            // Возврат к углу 90: начало удержания сдвинуто на 41/30, поэтому на кадре 32/30 + HoldSec = 107/30
            // счёта ещё нет — без заморозки счёт был бы именно там.
            var notYet = Run(tracker, 50 * Step, (32 + HoldSteps()) - 50 + 1, 90, 90); // кадры 50/30..152/30
            Assert.Equal(RitualPhase.ArmsOut, notYet.Phase);
            Assert.True(notYet.Count == 0);

            // Счёт при 41/30 + HoldSec = 116/30, то есть через HoldSec − 9/30 после возврата, а не через HoldSec.
            var counted = Run(tracker, 154 * Step, (41 + HoldSteps()) - 154 + 1, 90, 90); // кадры 154/30..161/30
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }

        /// <summary>После стойки руки ещё опущены: фаза ArmsOut ждёт подъёма без сброса, счёт потом засчитывается.</summary>
        [Fact]
        public void ArmsOutWaitingWithRestArms_KeepsPhaseAndCountsAfterRaise()
        {
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);        // стойка 1.0 c → ArmsOut на 31/30

            // Ещё 0.5 c стойки (угол 0): на каждом кадре фаза ArmsOut, счёт и прогресс нулевые.
            for (var i = 0; i < 15; i++)
            {
                var waiting = tracker.Update((32 + i) * Step, Pose(0, 0), FloorYm);
                Assert.Equal(RitualPhase.ArmsOut, waiting.Phase);
                Assert.True(waiting.Count == 0);
                Assert.Equal(0.0, waiting.Progress01, 1e-9);
            }

            // Угол 90, удержанный HoldSec от начала удержания (47/30): счёт при 47/30 + HoldSec.
            var counted = Run(tracker, 47 * Step, HoldSteps() + 1, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }

        /// <summary>Плавный подъём через низкие и средние углы до удержания: сброса нет, счёт 1 засчитывается.</summary>
        [Fact]
        public void SmoothRaiseThroughLowAngles_DoesNotResetAndCounts()
        {
            var tracker = new RitualTracker(HoldSec);
            Run(tracker, Step, 31, 0, 0);        // стойка 1.0 c → ArmsOut на 31/30

            Run(tracker, 32 * Step, 3, 20, 20);  // 0.1 c угла 20 (ниже RestMaxDeg): фаза ждёт подъёма
            Run(tracker, 35 * Step, 3, 50, 50);  // 0.1 c угла 50 (между диапазонами): заморозка, без сброса

            // Угол 90, удержанный HoldSec от начала удержания (38/30): счёт при 38/30 + HoldSec.
            var counted = Run(tracker, 38 * Step, HoldSteps() + 1, 90, 90);
            Assert.Equal(RitualPhase.ArmsUp, counted.Phase);
            Assert.Equal(1, counted.Count);
        }
    }
}
