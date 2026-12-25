// T111f4 (вход без вдвоём): имена условий строк шагов входа (specs/player/trial-pregame-states.md,
// «Вход (экран Login)», поправка 25.12.2026 08:45): таблица называет условия этими именами,
// окно регистрирует проверки по тем же именам в FlowGuards (MainWindow.Flow.Login.cs,
// SubscribeLoginFlow); условие читает исход события в TargetId и данные совпадения профиля,
// ничего не меняет. Исходы события — константы RitualOutcomes.

namespace DanceLab.Core.Flow
{
    /// <summary>Часть PreGameGuards: условия строк шагов входа (T111f4).</summary>
    public static partial class PreGameGuards
    {
        /// <summary>Исход события — перезапуск счёта (RitualOutcomes.Restart).</summary>
        public const string RitualRestart = "RitualRestart";

        /// <summary>Исход события — перезапись мерок окончена (RitualOutcomes.Remeasured).</summary>
        public const string RitualRemeasured = "RitualRemeasured";

        /// <summary>Счёт окончен, профиль узнан: исход RitualDone и совпадение Known.</summary>
        public const string RitualDoneKnown = "RitualDoneKnown";

        /// <summary>Счёт окончен, профиль предложен: исход RitualDone и совпадение Suggest.</summary>
        public const string RitualDoneSuggest = "RitualDoneSuggest";

        /// <summary>Счёт окончен без совпадения: исход RitualDone и совпадение None.</summary>
        public const string RitualDoneNone = "RitualDoneNone";

        /// <summary>Счёт не окончен по времени, профиль узнан: исход RitualTimedOut и совпадение Known.</summary>
        public const string RitualTimedOutKnown = "RitualTimedOutKnown";

        /// <summary>Счёт не окончен по времени, профиль предложен: исход RitualTimedOut и совпадение Suggest.</summary>
        public const string RitualTimedOutSuggest = "RitualTimedOutSuggest";

        /// <summary>Счёт не окончен по времени без совпадения: исход RitualTimedOut и совпадение None.</summary>
        public const string RitualTimedOutNone = "RitualTimedOutNone";

        // Условия вариантов строки Duo.Solo (T111f4, вход вдвоём, поправка 25.12.2026 12:10):
        // каждое истинно, когда за местом из аргумента цели закреплён профиль и выполнено
        // условие варианта входа; спрашивает фичу входа (MainWindow.Flow.Login.cs).
        /// <summary>Закреплён профиль и обучение назрело: вариант «Вход» ведёт на Tutorial.Point.</summary>
        public const string DuoSoloTutorialDue = "DuoSoloTutorialDue";

        /// <summary>Закреплён профиль и экран не настроен: вариант «Вход» ведёт на SceneCheck.NoScreen.</summary>
        public const string DuoSoloSceneCheckNoScreen = "DuoSoloSceneCheckNoScreen";

        /// <summary>Закреплён профиль и проверка запрошена: вариант «Вход» ведёт на SceneCheck.Point1.</summary>
        public const string DuoSoloSceneCheckWanted = "DuoSoloSceneCheckWanted";

        /// <summary>Тела входа вдвоём пропали из кадра (RitualOutcomes.BodiesLost в TargetId).</summary>
        public const string RitualBodiesLost = "RitualBodiesLost";

        // Вопрос «Играем вдвоём?» на входе (T111f4k2): кивок и покачивание на шагах Counting
        // и Question идут строками шагов, клетки Confirm и Cancel стоят под этим условием;
        // окно регистрирует проверку по тому же имени (MainWindow.Flow.Login.cs).
        /// <summary>На входе показан вопрос «Играем вдвоём?» (LoginDuoConfirmOffer вида,
        /// PreGameChrome.Login.cs).</summary>
        public const string DuoConfirmOffer = "DuoConfirmOffer";
    }
}
