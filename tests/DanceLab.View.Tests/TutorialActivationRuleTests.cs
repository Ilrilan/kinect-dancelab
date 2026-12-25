// T111f8sl19: зачёт нажатия учебной кнопки (TutorialActivationRule) — сверка источника
// нажатия с шагом обучения.
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Зачёт нажатия учебной кнопки (T111f8sl19): обучение идёт, источник нажатия
    /// совпадает с шагом «да» (вторая рука, нога, удержание) и нажата именно учебная кнопка
    /// вида; шаги кивка и наведения правило не засчитывает. WPF-элементы в STA.</summary>
    public class TutorialActivationRuleTests
    {
        [Fact]
        public void Counts_ForHoldStepWithMatchingSourceAndButton()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                Assert.True(TutorialActivationRule.Counts(button, TutorialStep.Hold, tutorialOn: true, "hold", button));
            });
        }

        [Fact]
        public void Counts_ForSideArmAndFootSources()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                Assert.True(TutorialActivationRule.Counts(button, TutorialStep.SideArm, tutorialOn: true, "side-arm", button));
                Assert.True(TutorialActivationRule.Counts(button, TutorialStep.Foot, tutorialOn: true, "foot", button));
            });
        }

        [Fact]
        public void DoesNotCount_ForNodStepEvenWithSource()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                Assert.False(TutorialActivationRule.Counts(button, TutorialStep.Nod, tutorialOn: true, "nod", button));
            });
        }

        [Fact]
        public void DoesNotCount_WhenSourceDiffersFromStep()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                Assert.False(TutorialActivationRule.Counts(button, TutorialStep.Hold, tutorialOn: true, "side-arm", button));
            });
        }

        [Fact]
        public void DoesNotCount_WhenTutorialIsOff()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                Assert.False(TutorialActivationRule.Counts(button, TutorialStep.Hold, tutorialOn: false, "hold", button));
            });
        }

        [Fact]
        public void DoesNotCount_ForOtherElement()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                Assert.False(TutorialActivationRule.Counts(new Button(), TutorialStep.Hold, tutorialOn: true, "hold", button));
            });
        }
    }
}
