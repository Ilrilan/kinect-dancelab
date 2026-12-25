// T111f4f: имена условий строк шагов обучения семейства Misc (specs/player/trial-pregame-states.md,
// «Условия»): два условия цели «Вход» общие для нескольких семейств; регистрирует их
// только семейство Misc, один раз (MainWindow.Flow.Misc.cs, RegisterMiscFlowGuards).
// Условие читает данные и прежний шаг, ничего не меняет. Поправка T111f4f: условие
// TutorialDue снято вместе с вариантом «заново с шага наведения» — обучение только что
// пройдено или пропущено, заново оно не открывается; у фичи остался метод TutorialDue
// (S80, открытие после входа), таблица на него не опирается.

namespace DanceLab.Core.Flow
{
    /// <summary>Часть PreGameGuards: условия семейства Misc (T111f4f).</summary>
    public static partial class PreGameGuards
    {
        /// <summary>Сенсорная сессия есть, у сцены нет экрана: предложение
        /// «Настроить сцену»/«Позже» (S114, T110b).</summary>
        public const string SceneCheckNoScreen = "SceneCheckNoScreen";

        /// <summary>Сенсорная сессия есть, у сцены есть экран: быстрая
        /// проверка точками (S114, T109s).</summary>
        public const string SceneCheckWanted = "SceneCheckWanted";

        /// <summary>Следующий включённый шаг плана обучения — кивок (T111f4f, часть b):
        /// условие варианта строки шага, событие шага ведёт на следующий включённый шаг.</summary>
        public const string TutorialNextNod = "TutorialNextNod";

        /// <summary>Следующий включённый шаг плана обучения — вторая рука (T111f4f, часть b).</summary>
        public const string TutorialNextSideArm = "TutorialNextSideArm";

        /// <summary>Следующий включённый шаг плана обучения — нога (T111f4f, часть b).</summary>
        public const string TutorialNextFoot = "TutorialNextFoot";

        /// <summary>Следующий включённый шаг плана обучения — удержание (T111f4f, часть b);
        /// без условия строка ведёт в покачивание: включённых шагов после текущего нет.</summary>
        public const string TutorialNextHold = "TutorialNextHold";
    }
}
