// T111f4d: имена условий строк шагов семейства Scene (specs/player/trial-pregame-states.md,
// «Условия», «Требования к задачам и брифам» п.5): таблица называет условия этими именами,
// окно регистрирует проверки по тем же именам в FlowGuards
// (MainWindow.Flow.<семейство>.cs, Register<семейство>FlowGuards); условие читает данные
// и прежний шаг, ничего не меняет.

namespace DanceLab.Core.Flow
{
    /// <summary>Часть PreGameGuards: условия семейства Scene (T111f4d).</summary>
    public static partial class PreGameGuards
    {
        /// <summary>Confirm на шаге AccuracyLow настройки сцены: источник не жест (голосовое
        /// «да» задержки не имеет), либо задержка кивка истекла (AccuracyLowNodDelaySec).</summary>
        public const string AccuracyLowNodAllowed = "AccuracyLowNodAllowed";

        /// <summary>Elapsed на шаге Points настройки сцены (T111f4d): пауза круга назначена
        /// и часы настройки дошли до её конца.</summary>
        public const string SceneSetupPauseOver = "SceneSetupPauseOver";

        /// <summary>SceneSolved на шаге Points настройки сцены (T111f4d, часть b2): решатель
        /// не сошёлся, показы места не считаются. Условия читают исход из TargetId события
        /// SceneSolved; строка ведёт на свой шаг и своё действие.</summary>
        public const string SceneSolvedRetry = "SceneSolvedRetry";

        /// <summary>SceneSolved на шаге Points (T111f4d, часть b2): место решено,
        /// в круге есть следующее.</summary>
        public const string SceneSolvedPlace = "SceneSolvedPlace";

        /// <summary>SceneSolved на шаге Points (T111f4d, часть b2): конец круга в допуске,
        /// сцена записана.</summary>
        public const string SceneSolvedSaved = "SceneSolvedSaved";

        /// <summary>SceneSolved на шаге Points (T111f4d, часть b2): конец круга вне допуска,
        /// круг не последний — пауза круга.</summary>
        public const string SceneSolvedSecondRound = "SceneSolvedSecondRound";

        /// <summary>SceneSolved на шаге Points (T111f4d, часть b2): конец круга вне допуска,
        /// круг последний.</summary>
        public const string SceneSolvedAccuracyLow = "SceneSolvedAccuracyLow";

        /// <summary>SceneParams.Open на строке экрана Menu (T111f4c): сцены нет, экран
        /// открывается на шаге NoScene («Настроить сцену», кивок ведёт полную настройку).
        /// Читает данные вида (HasScene).</summary>
        public const string SceneParamsNoScene = "SceneParamsNoScene";

        /// <summary>SceneCheckPoint на шаге Point3 быстрой проверки (T111f4, часть e):
        /// средняя ошибка зафиксированных точек не выше допуска — итог «сцена верна».
        /// Читает данные фичи (средняя по sceneCheckErrors против SceneCheckTolM).</summary>
        public const string SceneCheckPassed = "SceneCheckPassed";
    }
}
