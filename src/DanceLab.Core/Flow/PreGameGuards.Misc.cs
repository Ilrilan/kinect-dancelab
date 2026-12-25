// T111f4f: имена условий строк шагов обучения семейства Misc (specs/player/trial-pregame-states.md,
// «Условия»): три условия цели «Вход» общие для нескольких семейств; регистрирует их
// только семейство Misc, один раз (MainWindow.Flow.Misc.cs, RegisterMiscFlowGuards).
// Условие читает данные и прежний шаг, ничего не меняет.

namespace DanceLab.Core.Flow
{
    /// <summary>Часть PreGameGuards: условия семейства Misc (T111f4f).</summary>
    public static partial class PreGameGuards
    {
        /// <summary>Сенсорная сессия есть, открыто меню и обучение назначено (не пройдено):
        /// после пропуска обучение открывается заново с шага наведения.</summary>
        public const string TutorialDue = "TutorialDue";

        /// <summary>Сенсорная сессия есть, открыто меню, у сцены нет экрана: предложение
        /// «Настроить сцену»/«Позже» (S114, T110b).</summary>
        public const string SceneCheckNoScreen = "SceneCheckNoScreen";

        /// <summary>Сенсорная сессия есть, открыто меню, у сцены есть экран: быстрая
        /// проверка точками (S114, T109s).</summary>
        public const string SceneCheckWanted = "SceneCheckWanted";
    }
}
