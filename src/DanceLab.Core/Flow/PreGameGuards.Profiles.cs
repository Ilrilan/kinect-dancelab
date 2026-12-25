// T111f4: имена условий строк шагов списка профилей (specs/player/trial-pregame-states.md,
// «Профили и редактор»): таблица называет условия этими именами, окно регистрирует
// проверки по тем же именам в FlowGuards (MainWindow.Flow.Profiles.cs,
// RegisterProfilesFlowGuards); условие читает адрес возврата списка, ничего не меняет.
// Условие на каждый экран вне поддерева профилей, кроме Login: с шага Plain закрытие
// списка ведёт на экран, откуда список открыт; с FromLogin и DuoSlot — на вход,
// с Remeasure — на карточку профиля (без условий).

namespace DanceLab.Core.Flow
{
    /// <summary>Часть PreGameGuards: условия семейства Profiles (T111f4).</summary>
    public static partial class PreGameGuards
    {
        /// <summary>Адрес возврата списка — главное меню (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnMenu = "ProfilesReturnMenu";

        /// <summary>Адрес возврата списка — стиль (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnStyles = "ProfilesReturnStyles";

        /// <summary>Адрес возврата списка — записи стиля (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnRecords = "ProfilesReturnRecords";

        /// <summary>Адрес возврата списка — карточка записи (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnRecord = "ProfilesReturnRecord";

        /// <summary>Адрес возврата списка — ракурс (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnCamera = "ProfilesReturnCamera";

        /// <summary>Адрес возврата списка — ракурсы эталона (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnViews = "ProfilesReturnViews";

        /// <summary>Адрес возврата списка — предложение показа (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnPreviewOffer = "ProfilesReturnPreviewOffer";

        /// <summary>Адрес возврата списка — показ закончен (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnPreviewDone = "ProfilesReturnPreviewDone";

        /// <summary>Адрес возврата списка — обучение жестам (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnTutorial = "ProfilesReturnTutorial";

        /// <summary>Адрес возврата списка — быстрая проверка сцены (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnSceneCheck = "ProfilesReturnSceneCheck";

        /// <summary>Адрес возврата списка — параметры сцены (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnSceneParams = "ProfilesReturnSceneParams";

        /// <summary>Адрес возврата списка — полная настройка сцены (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnSceneSetup = "ProfilesReturnSceneSetup";

        /// <summary>Адрес возврата списка — 3D сцена (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnScene3d = "ProfilesReturnScene3d";

        /// <summary>Адрес возврата списка — настройки (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnSettings = "ProfilesReturnSettings";

        /// <summary>Адрес возврата списка — заглушка (T111f4, specs/player/trial-pregame-states.md).</summary>
        public const string ProfilesReturnStub = "ProfilesReturnStub";

        /// <summary>Обучение ещё не пройдено и пора его показать (T111f4): тот же
        /// предикат, что решает путь после применения профилей; условие строки выбора
        /// профиля на карточке (specs/player/trial-pregame-states.md, таблица шагов
        /// Profile, строки 52-53).</summary>
        public const string TutorialDue = "TutorialDue";

        /// <summary>Константа условия экрана возврата списка (T111f4): экран из пятнадцати
        /// вне поддерева профилей даёт свою константу, остальные — null: восемь экранов
        /// поддерева профилей (Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete,
        /// History, NextUp, Measures) и Login — адрес возврата Login читатель даёт шагом
        /// FromLogin, безусловная строка которого ведёт на Login.</summary>
        public static string? ProfilesReturn(PreGameScreen screen) // public: окно зовёт из RegisterProfilesFlowGuards, Core открывает internals только тестам ядра
        {
            switch (screen)
            {
                case PreGameScreen.Menu: return ProfilesReturnMenu;
                case PreGameScreen.Styles: return ProfilesReturnStyles;
                case PreGameScreen.Records: return ProfilesReturnRecords;
                case PreGameScreen.Record: return ProfilesReturnRecord;
                case PreGameScreen.Camera: return ProfilesReturnCamera;
                case PreGameScreen.Views: return ProfilesReturnViews;
                case PreGameScreen.PreviewOffer: return ProfilesReturnPreviewOffer;
                case PreGameScreen.PreviewDone: return ProfilesReturnPreviewDone;
                case PreGameScreen.Tutorial: return ProfilesReturnTutorial;
                case PreGameScreen.SceneCheck: return ProfilesReturnSceneCheck;
                case PreGameScreen.SceneParams: return ProfilesReturnSceneParams;
                case PreGameScreen.SceneSetup: return ProfilesReturnSceneSetup;
                case PreGameScreen.Scene3d: return ProfilesReturnScene3d;
                case PreGameScreen.Settings: return ProfilesReturnSettings;
                case PreGameScreen.Stub: return ProfilesReturnStub;
                default: return null;
            }
        }
    }
}
