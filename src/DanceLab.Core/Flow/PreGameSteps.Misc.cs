// T111f4a: шаги семейства Misc (specs/player/trial-pregame-states.md, «Шаги экранов»):
// шаги обучения жестам и страницы настроек.

namespace DanceLab.Core.Flow
{
    /// <summary>Часть PreGameSteps: шаги семейства Misc (T111f4a).</summary>
    public static partial class PreGameSteps
    {
        /// <summary>Tutorial: шаги обучения жестам.</summary>
        internal static readonly string[] TutorialSteps =
        {
            "Point",
            "Nod",
            "SideArm",
            "Foot",
            "Hold",
            "Shake",
            "Stop",
        };

        /// <summary>Settings: страницы «Удержание позы и жеста» и «Способы подтверждения».</summary>
        internal static readonly string[] SettingsSteps = { "Hold", "Methods" };
    }
}
