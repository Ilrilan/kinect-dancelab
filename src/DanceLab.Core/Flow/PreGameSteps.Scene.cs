// T111f4a: шаги семейства Scene (specs/player/trial-pregame-states.md, «Шаги экранов»):
// стадии полной настройки сцены, точки быстрой проверки, полоса параметров сцены.

namespace DanceLab.Core.Flow
{
    /// <summary>Часть PreGameSteps: шаги семейства Scene (T111f4a).</summary>
    public static partial class PreGameSteps
    {
        /// <summary>SceneSetup: стадии полной настройки сцены.</summary>
        internal static readonly string[] SceneSetupSteps =
        {
            "Diagonal",
            "Ready",
            "Place",
            "Points",
            "Retry",
            "AccuracyLow",
            "Done",
        };

        /// <summary>SceneCheck: быстрая проверка без экрана, точки 1-3, провал и итог.</summary>
        internal static readonly string[] SceneCheckSteps =
        {
            "NoScreen",
            "Point1",
            "Point2",
            "Point3",
            "Failed",
            "Done",
        };

        /// <summary>SceneParams: полоса диагонали, полоса высоты и работа без сцены.</summary>
        internal static readonly string[] SceneParamsSteps = { "Diagonal", "Height", "NoScene" };
    }
}
