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
    }
}
