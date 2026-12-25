// T111f8sl19: ход шага обучения по тикам (TutorialStepTicker) — реальное время между тиками,
// часы наставника, заморозка часов и уход из обучения.
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Ход шага обучения по тикам (T111f8sl19): первое реальное время нулевое,
    /// дальше в пределах одной десятой; замороженные часы стоят; уход из режима игры
    /// возвращает маску способов и сообщает о выходе из обучения.</summary>
    public class TutorialStepTickerTests
    {
        private bool maskRestored;

        private TutorialStepTicker MakeTicker(TutorialHostStub host, TutorialViewStub view, out RecordingPreGameFlow flow)
        {
            flow = new RecordingPreGameFlow();
            maskRestored = false;
            return new TutorialStepTicker(host, view, new GestureController(), null,
                new StopPoseTracker(new StopPoseParams()), new TutorialSpeaker(), flow,
                () => null, () => { }, () => maskRestored = true);
        }

        [Fact]
        public void Dt_FirstTickIsZero()
        {
            var ticker = MakeTicker(new TutorialHostStub(), new TutorialViewStub(), out _);
            Assert.Equal(0.0, ticker.Dt());
        }

        [Fact]
        public void Dt_NextTickIsWithinTenth()
        {
            var ticker = MakeTicker(new TutorialHostStub(), new TutorialViewStub(), out _);
            ticker.Dt();
            Assert.InRange(ticker.Dt(), 0.0, 0.1);
        }

        [Fact]
        public void Step_FrozenKeepsClock()
        {
            var ticker = MakeTicker(new TutorialHostStub(), new TutorialViewStub(), out _);
            ticker.ResetStep();
            var left = ticker.Step(0.5, tutorialOn: true, tutorialFrozen: true, tutorialStep: TutorialStep.Point);
            Assert.False(left);
            Assert.Equal(0.0, ticker.T);
        }

        [Fact]
        public void Step_PointAdvancesClock()
        {
            var ticker = MakeTicker(new TutorialHostStub(), new TutorialViewStub(), out _);
            ticker.ResetStep();
            ticker.Step(0.25, tutorialOn: true, tutorialFrozen: false, tutorialStep: TutorialStep.Point);
            Assert.Equal(0.25, ticker.T, 3);
        }

        [Fact]
        public void Step_LeavingTutorialRestoresMaskAndReports()
        {
            var host = new TutorialHostStub { UiMode = UiMode.Debug };
            var ticker = MakeTicker(host, new TutorialViewStub(), out _);
            var left = ticker.Step(0.1, tutorialOn: true, tutorialFrozen: false, tutorialStep: TutorialStep.Point);
            Assert.True(left);
            Assert.True(maskRestored);
        }
    }
}
