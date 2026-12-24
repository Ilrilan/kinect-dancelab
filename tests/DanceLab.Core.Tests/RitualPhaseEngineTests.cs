using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Фазы и переходы RitualPhaseEngine (T111f8sb2): стойка, счёты, возврат, заморозка, таймаут, Done.</summary>
    public class RitualPhaseEngineTests
    {
        /// <summary>Удержание движка: целые секунды для простых ожиданий.</summary>
        private const double HoldSec = 2.0;

        /// <summary>Мерки, отличающиеся только ростом, чтобы медианы различались.</summary>
        private static BodyMeasures M(double heightM)
        {
            return new BodyMeasures(heightM, 0.40, 0.90, 0.54, 0.80, 0.50, 0.0);
        }

        private static RitualPhaseEngine Engine()
        {
            return new RitualPhaseEngine(HoldSec);
        }

        /// <summary>Стойка: EnterSettle в 1.0, шаг в 2.0 (SettleSec) переводит в ArmsOut.</summary>
        private static RitualPhaseEngine Settled()
        {
            var engine = Engine();
            engine.EnterSettle(1.0);
            engine.Step(1.0 + RitualTracker.SettleSec, RitualTracker.SettleSec, 0.0, M(1.80), true);
            return engine;
        }

        [Fact]
        public void FreshEngine_IsWaiting_ZeroCount_NoProgress()
        {
            var engine = Engine();

            Assert.Equal(RitualPhase.Waiting, engine.Phase);
            Assert.Equal(0, engine.Count);
            var state = engine.CurrentState(5.0, false);
            Assert.Equal(RitualPhase.Waiting, state.Phase);
            Assert.Equal(0.0, state.Progress01, 9);
            Assert.False(state.FullyVisible);
        }

        [Fact]
        public void Settle_TracksProgress_CompletesToArmsOut()
        {
            var engine = Engine();
            engine.EnterSettle(1.0);

            var half = engine.CurrentState(1.5, true);
            Assert.Equal(RitualPhase.Settle, half.Phase);
            Assert.Equal(0.5, half.Progress01, 9);
            Assert.True(half.FullyVisible);

            Assert.Null(engine.Step(2.0, 1.0, 0.0, M(1.80), true));
            Assert.Equal(RitualPhase.ArmsOut, engine.Phase);
        }

        [Fact]
        public void Settle_ArmsRaisedEarly_RestartsSettle()
        {
            var engine = Engine();
            engine.EnterSettle(1.0);

            // Руки поднялись на середине стойки: стойка начинается заново с 1.5.
            Assert.Null(engine.Step(1.5, 0.5, 90.0, M(1.80), true));
            Assert.Equal(RitualPhase.Settle, engine.Phase);

            // Полной стойки от перезапуска ещё нет.
            Assert.Null(engine.Step(2.0, 0.5, 0.0, M(1.80), true));
            Assert.Null(engine.Step(2.4, 0.4, 0.0, M(1.80), true));
            Assert.Equal(RitualPhase.Settle, engine.Phase);

            // Стойка от перезапуска (1.5) до 2.5 завершается переходом в ArmsOut.
            Assert.Null(engine.Step(2.5, 0.1, 0.0, M(1.80), true));
            Assert.Equal(RitualPhase.ArmsOut, engine.Phase);
        }

        [Fact]
        public void FullRun_ThreeCounts_EndsInDone_WithMeasuresAndAngle()
        {
            var engine = Settled();

            // Удержание «в стороны»: начало в 3.0, счёт 1 в 5.0 (HoldSec = 2.0), медиана 1.80 и 1.90.
            Assert.Null(engine.Step(3.0, 1.0, 90.0, M(1.80), true));
            Assert.Null(engine.Step(5.0, 2.0, 90.0, M(1.90), true));
            Assert.Equal(RitualPhase.ArmsUp, engine.Phase);
            Assert.Equal(1, engine.Count);

            // Удержание «вверх»: счёт 2 в 8.0, медиана углов 150.
            Assert.Null(engine.Step(6.0, 1.0, 150.0, M(1.80), true));
            Assert.Null(engine.Step(8.0, 2.0, 150.0, M(1.80), true));
            Assert.Equal(RitualPhase.ArmsDown, engine.Phase);
            Assert.Equal(2, engine.Count);

            // Удержание «вниз»: Done в 11.0, мерки по медиане «в стороны», угол по медиане «вверх».
            Assert.Null(engine.Step(9.0, 1.0, 0.0, M(1.80), true));
            var done = engine.Step(11.0, 2.0, 0.0, M(1.80), true);
            Assert.NotNull(done);
            Assert.Equal(RitualPhase.Done, done!.Phase);
            Assert.Equal(3, done.Count);
            Assert.Equal(1.0, done.Progress01, 9);
            Assert.True(done.FullyVisible);
            Assert.NotNull(done.Measures);
            Assert.Equal(1.85, done.Measures!.HeightM, 9);
            Assert.Equal(150.0, done.ShoulderElevDeg!.Value, 9);
        }

        [Fact]
        public void ArmsLoweredAfterHoldStarted_ReturnsToSettle_CountReset_SamplesCleared()
        {
            var engine = Settled();
            engine.Step(3.0, 1.0, 90.0, M(1.90), true); // начало удержания, образец 1.90
            engine.Step(4.0, 1.0, 0.0, M(1.80), true);  // руки опущены: возврат в стойку

            Assert.Equal(RitualPhase.Settle, engine.Phase);
            Assert.Equal(0, engine.Count);

            // Стойка заново: SettleSec от 4.0, затем новый счёт с новыми образцами.
            Assert.Null(engine.Step(5.0, 1.0, 0.0, M(1.80), true));
            Assert.Equal(RitualPhase.ArmsOut, engine.Phase);
            Assert.Null(engine.Step(6.0, 1.0, 90.0, M(1.80), true));
            Assert.Null(engine.Step(8.0, 2.0, 90.0, M(1.80), true));
            Assert.Equal(RitualPhase.ArmsUp, engine.Phase);
            Assert.Equal(1, engine.Count);
            Assert.Null(engine.Step(9.0, 1.0, 150.0, M(1.80), true));
            Assert.Null(engine.Step(11.0, 2.0, 150.0, M(1.80), true));
            Assert.Null(engine.Step(12.0, 1.0, 0.0, M(1.80), true));

            // Мерки Done только из новых образцов (1.80): старый образец 1.90 обнулён.
            var done = engine.Step(14.0, 2.0, 0.0, M(1.80), true);
            Assert.NotNull(done);
            Assert.Equal(RitualPhase.Done, done!.Phase);
            Assert.Equal(1.80, done.Measures!.HeightM, 9);
            Assert.Equal(150.0, done.ShoulderElevDeg!.Value, 9);
        }

        [Fact]
        public void OutOfRangeAngle_FreezesHoldProgress_AndShiftsCompletion()
        {
            var engine = Settled();
            engine.Step(3.0, 1.0, 90.0, M(1.80), true); // начало удержания в 3.0

            // Угол 120 (между диапазонами) в 3.3: заморозка сдвигает начало удержания на 0.3.
            Assert.Null(engine.Step(3.3, 0.3, 120.0, M(1.80), true));
            Assert.Equal(RitualPhase.ArmsOut, engine.Phase);
            Assert.Equal(0, engine.Count);
            Assert.Equal(0.0, engine.CurrentState(3.3, true).Progress01, 9);

            // Без заморозки счёт был бы в 5.0; со сдвигом начала на 3.3 счёт приходит в 5.3.
            Assert.Null(engine.Step(5.0, 1.7, 90.0, M(1.80), true));
            Assert.Equal(RitualPhase.ArmsOut, engine.Phase);
            Assert.Null(engine.Step(5.3, 0.3, 90.0, M(1.80), true));
            Assert.Equal(RitualPhase.ArmsUp, engine.Phase);
            Assert.Equal(1, engine.Count);
        }

        [Fact]
        public void EnterTimedOut_StateHolds_WithSettleMeasures()
        {
            var engine = Engine();
            engine.EnterSettle(1.0);
            for (var i = 0; i < RitualTracker.MinMeasures; i++)
            {
                Assert.Null(engine.Step(1.1 + (i * 0.1), 0.1, 0.0, M(1.80 + (i * 0.01)), true));
            }

            var timedOut = engine.EnterTimedOut(true);

            Assert.Equal(RitualPhase.TimedOut, timedOut.Phase);
            Assert.Equal(0, timedOut.Count);
            Assert.Equal(0.0, timedOut.Progress01, 9);
            Assert.True(timedOut.FullyVisible);
            Assert.NotNull(timedOut.Measures);
            Assert.Equal(1.82, timedOut.Measures!.HeightM, 9); // медиана стойки 1.80..1.84

            // Состояние держится до Reset без изменений.
            var held = engine.TimedOutState();
            Assert.Equal(RitualPhase.TimedOut, held.Phase);
            Assert.Equal(1.82, held.Measures!.HeightM, 9);
        }
    }
}
