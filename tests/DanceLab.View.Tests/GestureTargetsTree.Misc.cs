// T111f4c: часть каталога состояний обхода — состояния шагов семейства Misc (T111f4c-j):
// два шага экрана настроек — страница удержания и страница способов (подача: экран
// Settings и страница). T111f4f: семь шагов экрана обучения (подача: экран Tutorial
// и шаг; наставник синтетический — GestureLeader.PoseAt, как на реальном экране).

using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Settings;

namespace DanceLab.View.Tests
{
    /// <summary>Часть GestureTargetsTree: состояния шагов семейства Misc (T111f4c-j).</summary>
    internal static partial class GestureTargetsTree
    {
        /// <summary>Состояния шагов семейства Misc (T111f4c): шаги экрана настроек (T111f4c)
        /// и семь шагов экрана обучения (T111f4f).</summary>
        internal static IEnumerable<State> MiscVariants()
        {
            yield return new State(
                "Настройки: шаг удержания",
                PreGameScreen.Settings,
                c => { c.SetTuning(new TuningSettings(2.5)); c.Show(PreGameScreen.Settings); },
                null);
            yield return new State(
                "Настройки: страница способов",
                PreGameScreen.Settings,
                c => { c.SetTuning(new TuningSettings(2.5)); c.Show(PreGameScreen.Settings); },
                (c, r) => c.ShowMethodsPage());
            yield return TutorialState("Обучение: шаг наведения", TutorialStep.Point);
            yield return TutorialState("Обучение: шаг кивка", TutorialStep.Nod);
            yield return TutorialState("Обучение: шаг второй руки", TutorialStep.SideArm);
            yield return TutorialState("Обучение: шаг ноги", TutorialStep.Foot);
            yield return TutorialState("Обучение: шаг удержания", TutorialStep.Hold);
            yield return TutorialState("Обучение: шаг покачивания", TutorialStep.Shake);
            yield return TutorialState("Обучение: шаг остановки", TutorialStep.Stop);
        }

        /// <summary>Состояние шага обучения (T111f4f): экран Tutorial и шаг; время шага
        /// нулевое — курсор и наставник в начальной фазе.</summary>
        private static State TutorialState(string label, TutorialStep step)
        {
            return new State(
                label,
                PreGameScreen.Tutorial,
                c => { c.Show(PreGameScreen.Tutorial); c.ShowTutorial(step, GestureLeader.PoseAt(step, 0.0), null, 0.0, 0.0, 0.0); },
                null);
        }
    }
}
