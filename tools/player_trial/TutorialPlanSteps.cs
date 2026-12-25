// TutorialPlanSteps.cs — чистая логика шагов и плана обучения.
// Вынесено из PreGameChrome.Tutorial.cs (T111f8sl14): маска шагов «да», позиция шага
// в плане и поэлементное сравнение планов, без WPF и без состояния.

using System.Collections.Generic;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>
    /// Чистая логика шагов и плана обучения (T111f8sl14, specs/player/trial-gesture-menu.md,
    /// S157, T157): шаги «да», позиция шага в плане, поэлементное равенство планов.
    /// Без WPF и без состояния; код перенесён из PreGameChrome.Tutorial.cs без изменений.
    /// </summary>
    internal static class TutorialPlanSteps
    {
        /// <summary>Шаг «да» (S157, T157): кивок, вторая рука, нога, удержание — на них
        /// работают учебная кнопка и учебный курсор.</summary>
        internal static bool IsYesStep(TutorialStep step)
        {
            return step == TutorialStep.Nod || step == TutorialStep.SideArm
                || step == TutorialStep.Foot || step == TutorialStep.Hold;
        }
        /// <summary>Позиция шага в текущем плане (S157): шаг вне плана — −1 (все точки будущие).</summary>
        internal static int IndexInPlan(IReadOnlyList<TutorialStep> plan, TutorialStep step)
        {
            for (var i = 0; i < plan.Count; i++)
            {
                if (plan[i] == step)
                {
                    return i;
                }
            }

            return -1;
        }
        /// <summary>Планы совпадают поэлементно (S157): тот же план — перестройки нет.</summary>
        internal static bool SamePlan(IReadOnlyList<TutorialStep> first, IReadOnlyList<TutorialStep> second)
        {
            if (first.Count != second.Count)
            {
                return false;
            }

            for (var i = 0; i < first.Count; i++)
            {
                if (first[i] != second[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
