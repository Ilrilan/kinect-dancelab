// T111f8sl19: зачёт нажатия учебной кнопки (TutorialActivationRule) — сверка источника
// нажатия с шагом обучения; признак учебной кнопки правило получает от вида (T112s-c6i).
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Зачёт нажатия учебной кнопки (T111f8sl19): обучение идёт, источник нажатия
    /// совпадает с шагом «да» (вторая рука, нога, удержание) и вид подал признак учебной
    /// кнопки; шаги кивка и наведения правило не засчитывает. WPF-элементы в STA.</summary>
    public class TutorialActivationRuleTests
    {
        [Fact]
        public void Counts_ForHoldStepWithMatchingSourceAndButton()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                Assert.True(TutorialActivationRule.Counts(button, TutorialStep.Hold, tutorialOn: true, "hold", isPracticeElement: true));
            });
        }

        [Fact]
        public void Counts_ForSideArmAndFootSources()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                Assert.True(TutorialActivationRule.Counts(button, TutorialStep.SideArm, tutorialOn: true, "side-arm", isPracticeElement: true));
                Assert.True(TutorialActivationRule.Counts(button, TutorialStep.Foot, tutorialOn: true, "foot", isPracticeElement: true));
            });
        }

        [Fact]
        public void DoesNotCount_ForNodStepEvenWithSource()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                Assert.False(TutorialActivationRule.Counts(button, TutorialStep.Nod, tutorialOn: true, "nod", isPracticeElement: true));
            });
        }

        [Fact]
        public void DoesNotCount_WhenSourceDiffersFromStep()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                Assert.False(TutorialActivationRule.Counts(button, TutorialStep.Hold, tutorialOn: true, "side-arm", isPracticeElement: true));
            });
        }

        [Fact]
        public void DoesNotCount_WhenTutorialIsOff()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                Assert.False(TutorialActivationRule.Counts(button, TutorialStep.Hold, tutorialOn: false, "hold", isPracticeElement: true));
            });
        }

        [Fact]
        public void DoesNotCount_ForOtherElement()
        {
            StaRunner.Run(() =>
            {
                var button = new Button();
                Assert.False(TutorialActivationRule.Counts(new Button(), TutorialStep.Hold, tutorialOn: true, "hold", isPracticeElement: false));
            });
        }
    }
}
