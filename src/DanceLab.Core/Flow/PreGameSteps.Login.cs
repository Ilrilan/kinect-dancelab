// T111f4a: шаги семейства Login (specs/player/trial-pregame-states.md, «Шаги экранов»):
// счёт входа, вопрос входа вдвоём, работа без сенсора, ряды по исходу счёта
// (окончен / не окончен по времени, узнано / предложено / никого), перезапись мерок,
// вход вдвоём.

namespace DanceLab.Core.Flow
{
    /// <summary>Часть PreGameSteps: шаги семейства Login (T111f4a).</summary>
    public static partial class PreGameSteps
    {
        /// <summary>Login: ситуации входа из ключа ряда кнопок вида (loginButtonsKey).</summary>
        internal static readonly string[] LoginSteps =
        {
            "Counting",
            "Question",
            "NoSensor",
            "Done.Known",
            "Done.Suggest",
            "Done.None",
            "TimedOut.Known",
            "TimedOut.Suggest",
            "TimedOut.None",
            "Remeasure",
            "Duo",
        };
    }
}
