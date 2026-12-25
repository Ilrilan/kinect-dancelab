// T111f8sl19: план шагов обучения (TutorialStepPlan) — маска способов на время шага
// и следующий включённый шаг плана после текущего.
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>План шагов обучения (T111f8sl19): сужение маски включателей до показываемого
    /// способа (шаги наведения и остановки маску не меняют) и выбор следующего включённого
    /// шага плана с fallback на покачивание.</summary>
    public class TutorialStepPlanTests
    {
        private static ConfirmMethods Mask(bool nod = true, bool shake = true, bool sideArm = true, bool foot = true, bool cursorHold = true)
        {
            return new ConfirmMethods
            {
                Nod = nod,
                Shake = shake,
                SideArm = sideArm,
                Foot = foot,
                CursorHold = cursorHold
            };
        }

        [Fact]
        public void MaskForStep_PointKeepsEnabledMask()
        {
            var mask = TutorialStepPlan.MaskForStep(Mask(), TutorialStep.Point);
            Assert.True(mask.Nod);
            Assert.True(mask.Shake);
            Assert.True(mask.SideArm);
            Assert.True(mask.Foot);
            Assert.True(mask.CursorHold);
        }

        [Fact]
        public void MaskForStep_StopKeepsEnabledMask()
        {
            var mask = TutorialStepPlan.MaskForStep(Mask(nod: false, foot: false), TutorialStep.Stop);
            Assert.False(mask.Nod);
            Assert.True(mask.Shake);
            Assert.True(mask.SideArm);
            Assert.False(mask.Foot);
            Assert.True(mask.CursorHold);
        }

        [Fact]
        public void MaskForStep_NarrowsToShownMethodOnly()
        {
            var mask = TutorialStepPlan.MaskForStep(Mask(), TutorialStep.Foot);
            Assert.True(mask.Foot);
            Assert.False(mask.Nod);
            Assert.False(mask.Shake);
            Assert.False(mask.SideArm);
            Assert.False(mask.CursorHold);
        }

        [Fact]
        public void MaskForStep_EnablesShownMethodEvenIfDisabled()
        {
            var mask = TutorialStepPlan.MaskForStep(Mask(cursorHold: false), TutorialStep.Hold);
            Assert.True(mask.CursorHold);
            Assert.False(mask.Nod);
            Assert.False(mask.Shake);
        }

        [Fact]
        public void NextAfter_ReturnsNextEnabledPlanStep()
        {
            TutorialStep[] plan = { TutorialStep.Point, TutorialStep.Nod, TutorialStep.SideArm };
            Assert.Equal(TutorialStep.SideArm, TutorialStepPlan.NextAfter(plan, TutorialStep.Nod));
        }

        [Fact]
        public void NextAfter_AfterLastEnabledStepFallsToShake()
        {
            TutorialStep[] plan = { TutorialStep.Point, TutorialStep.Nod };
            Assert.Equal(TutorialStep.Shake, TutorialStepPlan.NextAfter(plan, TutorialStep.Nod));
        }

        [Fact]
        public void NextAfter_CurrentOutsidePlanFallsToShake()
        {
            TutorialStep[] plan = { TutorialStep.Point, TutorialStep.Nod };
            Assert.Equal(TutorialStep.Shake, TutorialStepPlan.NextAfter(plan, TutorialStep.Stop));
        }
    }
}
