// T111f4d (часть a): часть каталога состояний обхода — состояния шагов семейства Scene:
// семь шагов настройки сцены, подача — показ экрана SceneSetup и стадия
// (SetSceneSetupStep), чтобы тест обхода проверил команды целей на каждом шаге.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using PlayerTrial;
using static DanceLab.View.Tests.LayoutFitsProfilesData;

namespace DanceLab.View.Tests
{
    /// <summary>Часть GestureTargetsTree: состояния шагов семейства Scene (T111f4d).</summary>
    internal static partial class GestureTargetsTree
    {
        /// <summary>Семь шагов настройки сцены (T111f4d): полоса шага и её команды.</summary>
        internal static IEnumerable<State> SceneVariants()
        {
            yield return new State("Настройка: диагональ", PreGameScreen.SceneSetup,
                c => SetupInto(c, PreGameChrome.SceneSetupStep.Diagonal), null);
            yield return new State("Настройка: готовность", PreGameScreen.SceneSetup,
                c => SetupInto(c, PreGameChrome.SceneSetupStep.Ready), null);
            yield return new State("Настройка: место", PreGameScreen.SceneSetup,
                c => SetupInto(c, PreGameChrome.SceneSetupStep.Place), null);
            yield return new State("Настройка: показы точек", PreGameScreen.SceneSetup,
                c => SetupInto(c, PreGameChrome.SceneSetupStep.Points), null);
            yield return new State("Настройка: повтор показа", PreGameScreen.SceneSetup,
                c => SetupInto(c, PreGameChrome.SceneSetupStep.Retry), null);
            yield return new State("Настройка: точность низка", PreGameScreen.SceneSetup,
                c => SetupInto(c, PreGameChrome.SceneSetupStep.AccuracyLow), null);
            yield return new State("Настройка: итог", PreGameScreen.SceneSetup,
                c => SetupInto(c, PreGameChrome.SceneSetupStep.Done), null);
        }

        /// <summary>Подача шага настройки: профили для шапки, экран SceneSetup и стадия.</summary>
        private static void SetupInto(PreGameChrome chrome, PreGameChrome.SceneSetupStep step)
        {
            DemoProfilesInto(chrome);
            chrome.Show(PreGameScreen.SceneSetup);
            chrome.SetSceneSetupStep(step);
        }
    }
}
