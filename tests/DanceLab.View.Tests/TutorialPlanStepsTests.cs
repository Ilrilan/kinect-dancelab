using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты чистой логики шагов и плана обучения (T111f8sl14): шаги «да»,
    /// позиция шага в плане, поэлементное равенство планов. WPF не нужен.
    /// </summary>
    public class TutorialPlanStepsTests
    {
        [Fact]
        public void IsYesStep_TrueForYesSteps_FalseForOthers()
        {
            Assert.True(TutorialPlanSteps.IsYesStep(TutorialStep.Nod));
            Assert.True(TutorialPlanSteps.IsYesStep(TutorialStep.SideArm));
            Assert.True(TutorialPlanSteps.IsYesStep(TutorialStep.Foot));
            Assert.True(TutorialPlanSteps.IsYesStep(TutorialStep.Hold));
            Assert.False(TutorialPlanSteps.IsYesStep(TutorialStep.Point));
            Assert.False(TutorialPlanSteps.IsYesStep(TutorialStep.Shake));
            Assert.False(TutorialPlanSteps.IsYesStep(TutorialStep.Stop));
        }

        [Fact]
        public void IndexInPlan_FindsPosition_AndMinusOneOutside()
        {
            var plan = new[] { TutorialStep.Point, TutorialStep.Nod, TutorialStep.Hold };
            Assert.Equal(0, TutorialPlanSteps.IndexInPlan(plan, TutorialStep.Point));
            Assert.Equal(1, TutorialPlanSteps.IndexInPlan(plan, TutorialStep.Nod));
            Assert.Equal(2, TutorialPlanSteps.IndexInPlan(plan, TutorialStep.Hold));
            Assert.Equal(-1, TutorialPlanSteps.IndexInPlan(plan, TutorialStep.Stop));
        }

        [Fact]
        public void SamePlan_TrueOnlyForElementwiseEqualPlans()
        {
            var plan = new[] { TutorialStep.Point, TutorialStep.Nod };
            var same = new[] { TutorialStep.Point, TutorialStep.Nod };
            var otherOrder = new[] { TutorialStep.Nod, TutorialStep.Point };
            var otherCount = new[] { TutorialStep.Point };
            Assert.True(TutorialPlanSteps.SamePlan(plan, same));
            Assert.False(TutorialPlanSteps.SamePlan(plan, otherOrder));
            Assert.False(TutorialPlanSteps.SamePlan(plan, otherCount));
        }
    }
}
