// MainWindow.Flow.Profiles.cs — окно: подписки на события вида семейства Profiles
// (T111f5d2, specs/player/trial-architecture.md): профили (ProfilesFeature) и
// история-советчик (HistoryFeature). Строки подписок перенесены из MainWindow.cs
// слово в слово; порядок подписок прежний: вызовы методов стоят в MainWindow.cs
// на местах первых строк блока. T111f5d2a3: те же тела зовут регистрации действий
// таблицы (RegisterProfilesFlowActions); подписки и события не сняты.
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность узла семейства Profiles для регистраций действий таблицы
    /// (T111f5d2a3): подписка и регистрация зовут один метод; окно реализует явно.</summary>
    internal interface IProfilesFlowNode
    {
        /// <summary>Показ экрана до игры: ввидовые переходы «кнопка сама звала Show».</summary>
        void ShowScreen(PreGameScreen screen);

        void OpenProfiles();
        void CloseProfiles();
        void SaveProfile();
        void SelectProfile(string id);
        void DeleteSelectedProfile();
    }

    internal sealed partial class MainWindow : IProfilesFlowNode
    {
        private void SubscribeProfilesFlow()
        {
            preGame.ProfileOpened += () => OpenProfiles();
            preGame.ProfileClosed += CloseProfiles; // «Назад» на профиле, «Отмена» в перезаписи мерок (S67)
        }

        private void SubscribeProfilesEditFlow()
        {
            preGame.ProfileCreated += (name, color) => CreateProfile(name, color);
            preGame.ProfileEdited += (id, name, color) => EditProfile(id, name, color);
            preGame.ProfileSelected += id => SelectProfile(id);
            preGame.ProfileDeleted += id => DeleteProfile(id);
        }

        private void SubscribeProfilesHistoryFlow()
        {
            preGame.RecommendSectionShown += AdvisorOnSectionShown;
            preGame.ScreenShown += OnPreGameScreenShown;
        }

        /// <summary>Регистрации действий строк Press целей до игры семейства Profiles
        /// (T111f5d2a3, specs/player/trial-architecture.md:341): имена — ключи целей таблицы,
        /// тела — те же методы узла, что зовут подписки; ввидовые Show идут через ShowScreen.
        /// Регистрации никто не зовёт: поведение игры не меняется (перевод кнопок —
        /// следующие задачи семейств).</summary>
        internal static void RegisterProfilesFlowActions(FlowActions actions, IProfilesFlowNode node)
        {
            actions.Register(Targets.ProfileOpen, step => node.OpenProfiles()); // плашка шапки на всех экранах до игры (PreGameChrome.cs:1299)
            actions.Register(Targets.ProfileClose, step => node.CloseProfiles()); // мост: путь ведёт CloseProfiles (ProfilesFeature.cs:302)
            actions.Register(Targets.ProfileSave, step => node.SaveProfile()); // мост: путь решают CreateProfile/EditProfile
            actions.Register(Targets.ProfileSelectPrefix, step => node.SelectProfile(Targets.AfterColon(step)));
            actions.Register(Targets.ProfileDelete, step => node.DeleteSelectedProfile()); // мост: Show(Profile) после удаления; id знает вид
            actions.Register(Targets.ProfileDeleteScreen, step => node.ShowScreen(PreGameScreen.ProfileDelete)); // «Удалить» на профиле: Show в виде (PreGameChrome.Profiles.cs:415)
            actions.Register(Targets.ProfileDeleteCancel, step => node.ShowScreen(PreGameScreen.Profile)); // «Отмена» экрана «Удалить»: Show в виде (PreGameChrome.Profiles.cs:920)
            actions.Register(Targets.ProfileEdit, step => node.ShowScreen(PreGameScreen.ProfileEdit)); // «Изменить»: Show в виде (PreGameChrome.Profiles.cs:414)
            actions.Register(Targets.ProfileHistory, step => node.ShowScreen(PreGameScreen.History)); // «История»: Show в виде (PreGameChrome.Profiles.cs:416)
            actions.Register(Targets.ProfileNextUp, step => node.ShowScreen(PreGameScreen.NextUp)); // «Что потренировать»: Show в виде (PreGameChrome.Profiles.cs:417)
            actions.Register(Targets.ProfileMeasures, step => node.ShowScreen(PreGameScreen.Measures)); // «Мерки»: Show в виде (PreGameChrome.Profiles.cs:418)
            actions.Register(Targets.ProfileColours, step => node.ShowScreen(PreGameScreen.ProfileColours)); // «Цвет ›»: Show в виде (PreGameChrome.Profiles.cs:762)
        }

        // Явные реализации узла семейства Profiles (T111f5d2a3): переход к методам окна.
        void IProfilesFlowNode.ShowScreen(PreGameScreen screen) => preGame.Show(screen);
        void IProfilesFlowNode.OpenProfiles() => OpenProfiles();
        void IProfilesFlowNode.CloseProfiles() => CloseProfiles();
        void IProfilesFlowNode.SelectProfile(string id) => SelectProfile(id);
        void IProfilesFlowNode.DeleteSelectedProfile()
        {
            // id удаляемого профиля знает вид (кнопка «Удалить» экрана «Удалить» поднимает
            // ProfileDeleted с ним, PreGameChrome.Profiles.cs:905); у шага его нет. До перевода
            // вида на действия таблицы (T111f5d2c) путь решает подписка; регистрации никто
            // не зовёт (поведение игры не меняется).
        }
        void IProfilesFlowNode.SaveProfile()
        {
            // «Сохранить» решает вид (SaveEditor приватен, PreGameChrome.Profiles.cs:991):
            // ProfileCreated или ProfileEdited уходят с аргументами кнопки, которых у шага нет.
            // До перевода вида на действия таблицы (T111f5d2c) имя зарегистрировано, путь
            // решают подписки; регистрации никто не зовёт (поведение игры не меняется).
        }
    }
}
