// T111f8sl19: зачёт нажатия учебной кнопки (TutorialActivationRule) — сверка источника
// нажатия с шагом обучения; признак учебной кнопки правило получает от вида (T112s-c6i).
// Правило — чистая функция (ревью T112s-c6i): без элементов WPF и без STA.
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Зачёт нажатия учебной кнопки (T111f8sl19): обучение идёт, источник нажатия
    /// совпадает с шагом «да» (вторая рука, нога, удержание) и вид подал признак учебной
    /// кнопки; шаги кивка и наведения правило не засчитывает.</summary>
    public class TutorialActivationRuleTests
    {
        [Fact]
        public void Counts_ForHoldStepWithMatchingSourceAndPracticeFlag()
        {
            Assert.True(TutorialActivationRule.Counts(TutorialStep.Hold, tutorialOn: true, "hold", isPracticeElement: true));
        }

        [Fact]
        public void Counts_ForSideArmAndFootSources()
        {
            Assert.True(TutorialActivationRule.Counts(TutorialStep.SideArm, tutorialOn: true, "side-arm", isPracticeElement: true));
            Assert.True(TutorialActivationRule.Counts(TutorialStep.Foot, tutorialOn: true, "foot", isPracticeElement: true));
        }

        [Fact]
        public void DoesNotCount_ForNodStepEvenWithSource()
        {
            Assert.False(TutorialActivationRule.Counts(TutorialStep.Nod, tutorialOn: true, "nod", isPracticeElement: true));
        }

        [Fact]
        public void DoesNotCount_WhenSourceDiffersFromStep()
        {
            Assert.False(TutorialActivationRule.Counts(TutorialStep.Hold, tutorialOn: true, "side-arm", isPracticeElement: true));
        }

        [Fact]
        public void DoesNotCount_WhenTutorialIsOff()
        {
            Assert.False(TutorialActivationRule.Counts(TutorialStep.Hold, tutorialOn: false, "hold", isPracticeElement: true));
        }

        [Fact]
        public void DoesNotCount_WhenPracticeFlagIsFalse()
        {
            Assert.False(TutorialActivationRule.Counts(TutorialStep.Hold, tutorialOn: true, "hold", isPracticeElement: false));
        }
    }
}
