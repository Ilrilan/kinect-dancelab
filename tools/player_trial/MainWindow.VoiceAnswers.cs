// T111f4b3: голос на экранах-вопросах по шагам (specs/player/trial-pregame-states.md,
// «Механизм», пункт 7). Прежде перечень экранов-вопросов задавали пары ответов вида
// (PreGameChrome.SceneSetup.cs, PreGameChrome.SceneCheck.cs, PreGameChrome.SceneParams.cs,
// PreGameChrome.Settings.cs); после снятия пар голос слушает по шагу экрана из линзы.
// Из таблицы перечень не выводится: клетка Cancel есть и на экранах, где голос не слушает.

namespace PlayerTrial
{
    using DanceLab.Core.Flow;

    /// <summary>Часть MainWindow: перечень шагов-вопросов голоса (T111f4b3).</summary>
    internal sealed partial class MainWindow
    {
        /// <summary>Голос слушает на шаге-вопросе экрана (T111f4b3): настройки — любой шаг;
        /// настройка сцены — Diagonal, Ready, Retry, AccuracyLow, Done; быстрая проверка —
        /// NoScreen, Failed; параметры сцены — NoScene. Остальные шаги и экраны — ложь.</summary>
        internal static bool VoiceQuestionStep(PreGameScreen screen, string step)
        {
            switch (screen)
            {
                case PreGameScreen.Settings:
                    return true; // настройки: любой шаг
                case PreGameScreen.SceneSetup:
                    return step is "Diagonal" or "Ready" or "Retry" or "AccuracyLow" or "Done";
                case PreGameScreen.SceneCheck:
                    return step is "NoScreen" or "Failed";
                case PreGameScreen.SceneParams:
                    return step is "NoScene";
                default:
                    return false;
            }
        }
    }
}
