// Features/TutorialStepPlan.cs — план шагов обучения (T111f8sl19, дробление TutorialFeature):
// маска способов на время шага (S157, T157) и следующий включённый шаг плана
// после текущего (T111f4f, часть b). Чистые выборы над маской включателей и планом ядра;
// маску фича берёт у настроек (S156), план строит GestureLeader.TutorialPlan (S157).
using System.Collections.Generic;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Плановые выборы шага обучения (S157, T157, T111f4f часть b): маска способов
    /// на время шага и следующий включённый шаг плана после текущего.</summary>
    internal static class TutorialStepPlan
    {
        /// <summary>Маска на время шага (S157, T157): шаги наведения и остановки показ способа
        /// не сужают — наведение засчитывается любым включённым нажатием (удержание в том
        /// числе), остановка ведётся позой, маске не подвластной. Шаг показываемого способа
        /// оставляет включённым только его: нажатие другим способом не возникает.
        /// Маска приходит из настройки (S156), как окно раздаёт включатели при старте.</summary>
        internal static ConfirmMethods MaskForStep(ConfirmMethods mask, TutorialStep step)
        {
            if (step == TutorialStep.Point || step == TutorialStep.Stop)
            {
                return mask;
            }

            mask.Nod = step == TutorialStep.Nod;
            mask.Shake = step == TutorialStep.Shake;
            mask.SideArm = step == TutorialStep.SideArm;
            mask.Foot = step == TutorialStep.Foot;
            mask.CursorHold = step == TutorialStep.Hold;
            return mask;
        }

        /// <summary>Следующий включённый шаг плана после текущего (T111f4f, часть b): условие
        /// строки шага выбирает цель события шага; текущего нет в плане или после него
        /// включённых шагов нет — покачивание (Shake), как у безусловного варианта строки.</summary>
        internal static TutorialStep NextAfter(IReadOnlyList<TutorialStep> plan, TutorialStep current)
        {
            var index = -1;
            for (var i = 0; i < plan.Count; i++)
            {
                if (plan[i] == current)
                {
                    index = i;
                    break;
                }
            }

            return index < 0 || index + 1 >= plan.Count
                ? TutorialStep.Shake
                : plan[index + 1];
        }
    }
}
