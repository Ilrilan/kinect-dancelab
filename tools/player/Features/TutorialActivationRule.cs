// Features/TutorialActivationRule.cs — зачёт нажатия учебной кнопки (T111f8sl19, дробление
// TutorialFeature): шаги «да» новых способов засчитывает фича (S157, T157).
using System.Windows;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Засчёт шагов «да» новых способов (S157, T157): рука наведена на учебную
    /// кнопку, показываемый способ нажал её. Шаг кивка считает окно (S82, OnGestureActivated),
    /// шаг наведения — счёт курсора (StepTutorial); шаги второй руки, ноги и удержания —
    /// фича: маска шага оставляет один способ, и нажать кнопку может только он. Источник
    /// нажатия сверяется с шагом: обработчик окна на том же событии уже перевёл шаг кивка —
    /// без сверки его нажатие засчиталось бы фичей второй раз (уже на новом шаге).
    /// Учебная кнопка остаётся у вида (T112s-c6i): вид подаёт признак учебной кнопки
    /// нажатого элемента, правило сравнения с кнопкой не делает.</summary>
    internal static class TutorialActivationRule
    {
        /// <summary>Нажатие элемента засчитывает текущий шаг: обучение идёт, источник нажатия
        /// совпадает с шагом «да» и вид подал признак учебной кнопки.</summary>
        internal static bool Counts(FrameworkElement element, TutorialStep step, bool tutorialOn,
            string? lastConfirmSource, bool isPracticeElement)
        {
            var source = step switch
            {
                TutorialStep.SideArm => "side-arm",
                TutorialStep.Foot => "foot",
                TutorialStep.Hold => "hold",
                _ => string.Empty, // шаги кивка и наведения считает не фича (S82, StepTutorial)
            };

            if (!tutorialOn || source == string.Empty || lastConfirmSource != source)
            {
                return false;
            }

            return isPracticeElement;
        }
    }
}
