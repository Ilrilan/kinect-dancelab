// MainWindow.Flow.Profiles.cs — окно: подписки на события вида семейства Profiles
// (T111f5d2, specs/player/trial-architecture.md): профили (ProfilesFeature) и
// история-советчик (HistoryFeature). Строки подписок перенесены из MainWindow.cs
// слово в слово; порядок подписок прежний: вызовы методов стоят в MainWindow.cs
// на местах первых строк блока. T111f5d2a3: те же тела зовут регистрации действий
// таблицы (RegisterProfilesFlowActions). T111f5d2f: кнопки вида подают команды напрямую;
// подписка ProfileSelected снята (после перевода «Танцевать» подъёмов не осталось).
// T111f4k2: подписка ProfileOpened снята, подъёмов у события нет: плашку профиля ведёт
// таблица переходов (цель Profile.Open). Остальные подписки остались: события поднимают
// редактор и удаление.
// T111f4: шаги списка «Кто играет» читает читатель шага экрана Profiles (ListStep фичи
// профилей по адресу возврата и флагам), условия строк закрытия списка регистрирует
// RegisterProfilesFlowGuards (specs/player/trial-pregame-states.md, «Профили и редактор»).
using System;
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
        void EditSelectedProfile();
        void OpenDeleteScreen();
        void CancelDeleteScreen();
        void OpenNewProfileFromList();
        void SelectProfileCard(string id);
        void PickProfileColour(int index);
        void CancelProfileEditor();

        /// <summary>Экран, с которого открыт список профилей: куда ведёт закрытие
        /// с шага Plain (S67, T111f4).</summary>
        PreGameScreen ProfileReturnScreen { get; }
    }

    internal sealed partial class MainWindow : IProfilesFlowNode
    {
        internal void SubscribeProfilesFlow() // internal: WindowCommandInput (T111f8mw2)
        {
            // подписка ProfileOpened снята (T111f4k2): подъёмов нет, плашку профиля ведёт
            // таблица переходов (цель Profile.Open, действие OpenProfiles)
            preGame.ProfileClosed += CloseProfiles; // «Назад» на профиле, «Отмена» в перезаписи мерок (S67)
            // читатель шага списка «Кто играет» (T111f4): шаг из флагов фичи профилей
            // и адреса возврата вида (ProfilesFeature.ListStep), в порядке CloseProfiles
            stepReaders.Register(PreGameScreen.Profiles, () => Profiles.ListStep(preGame.ProfileReturnScreen));
            // читатель шага карточки профиля (T111f4): DuoSlot при выбираемом месте, иначе Plain
            stepReaders.Register(PreGameScreen.Profile, () => Profiles.CardStep());
            // условие строки выбора профиля (T111f4): тот же предикат, что решает путь
            // после применения профилей (лямбда на данные фичи, как условия списка)
            guards.Register(PreGameGuards.TutorialDue, step => Profiles.TutorialDue());
        }

        internal void SubscribeProfilesEditFlow() // internal: WindowCommandInput (T111f8mw2)
        {
            // читатель шага редактора (T111f4): режим из флагов вида (PreGameChrome.EditorStep)
            stepReaders.Register(PreGameScreen.ProfileEdit, () => preGame.EditorStep());
            preGame.ProfileCreated += (name, color) => CreateProfile(name, color);
            preGame.ProfileEdited += (id, name, color) => EditProfile(id, name, color);
            preGame.ProfileDeleted += id => DeleteProfile(id); // подъём остался в ConfirmProfileDelete (T111f5d2f)
        }

        internal void SubscribeProfilesHistoryFlow() // internal: WindowCommandInput (T111f8mw2)
        {
            preGame.RecommendSectionShown += AdvisorOnSectionShown;
            preGame.ScreenShown += OnPreGameScreenShown;
        }

        /// <summary>Условия строк семейства Profiles до игры (T111f4c-j) регистрируются здесь.
        /// T111f4: условия закрытия списка с шага Plain — по одному на каждый экран, для
        /// которого PreGameGuards.ProfilesReturn даёт константу; условие сравнивает адрес
        /// возврата списка с экраном строки (specs/player/trial-pregame-states.md).</summary>
        internal static void RegisterProfilesFlowGuards(FlowGuards guards, IProfilesFlowNode node)
        {
            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                var guard = PreGameGuards.ProfilesReturn(screen);
                if (guard == null)
                {
                    continue;
                }

                var returnScreen = screen; // экран в локальную до лямбды
                guards.Register(guard, step => node.ProfileReturnScreen == returnScreen);
            }
        }

        /// <summary>Регистрации действий строк Press целей до игры семейства Profiles
        /// (T111f5d2a3, specs/player/trial-architecture.md:341): имена — ключи целей таблицы,
        /// тела — те же методы узла, что зовут подписки; ввидовые Show идут через ShowScreen.
        /// Регистрации зовут переведённые кнопки видов; поведение игры не меняется.</summary>
        internal static void RegisterProfilesFlowActions(FlowActions actions, IProfilesFlowNode node)
        {
            actions.Register(Targets.ProfileOpen, step => node.OpenProfiles()); // плашка шапки на всех экранах до игры (PreGameChrome.cs:1299)
            actions.Register(Targets.ProfileClose, step => node.CloseProfiles()); // мост: путь ведёт CloseProfiles (ProfilesFeature.cs:302)
            actions.Register(Targets.ProfileSave, step => node.SaveProfile()); // мост: путь решают CreateProfile/EditProfile
            actions.Register(Targets.ProfileSelectPrefix, step => node.SelectProfile(Targets.AfterColon(step)));
            actions.Register(Targets.ProfileDelete, step => node.DeleteSelectedProfile()); // мост: прежнее действие «Удалить», после удаления список «Кто играет» (T111f5d2f)
            actions.Register(Targets.ProfileDeleteScreen, step => node.OpenDeleteScreen()); // «Удалить» на профиле: прежнее действие кнопки OpenProfileDelete (PreGameChrome.Profiles.cs:415)
            actions.Register(Targets.ProfileDeleteCancel, step => node.CancelDeleteScreen()); // «Отмена» экрана «Удалить»: прежнее действие кнопки (PreGameChrome.Profiles.cs:920)
            actions.Register(Targets.ProfileEdit, step => node.EditSelectedProfile()); // «Изменить»: прежнее действие кнопки OpenProfileEdit (PreGameChrome.Profiles.cs:414)
            actions.Register(Targets.ProfileHistory, step => node.ShowScreen(PreGameScreen.History)); // «История»: Show в виде (PreGameChrome.Profiles.cs:416)
            actions.Register(Targets.ProfileNextUp, step => node.ShowScreen(PreGameScreen.NextUp)); // «Что потренировать»: Show в виде (PreGameChrome.Profiles.cs:417)
            actions.Register(Targets.ProfileMeasures, step => node.ShowScreen(PreGameScreen.Measures)); // «Мерки»: Show в виде (PreGameChrome.Profiles.cs:418)
            actions.Register(Targets.ProfileColours, step => node.ShowScreen(PreGameScreen.ProfileColours)); // «Цвет ›»: Show в виде (PreGameChrome.Profiles.cs:762)
            actions.Register(Targets.ProfileNew, step => node.OpenNewProfileFromList()); // «Новый профиль» списка: редактор в режиме создания (T111f5d2z1)
            actions.Register(Targets.ProfileCardPrefix, step => node.SelectProfileCard(Targets.AfterColon(step))); // карточка игрока списка (T111f5d2z1)
            actions.Register(Targets.ProfileColourPrefix, step => node.PickProfileColour(Targets.Number(step))); // пятно палитры экрана цветов (T111f5d2z1)
            actions.Register(Targets.ProfileEditCancel, step => node.CancelProfileEditor()); // мост: закрывает профиль или ведёт назад, путь решает вид (T111f5d2z1)
        }

        // Явные реализации узла семейства Profiles (T111f5d2a3): переход к методам окна.
        void IProfilesFlowNode.ShowScreen(PreGameScreen screen) => preGame.Show(screen);
        void IProfilesFlowNode.OpenProfiles() => OpenProfiles();
        void IProfilesFlowNode.CloseProfiles() => CloseProfiles();
        void IProfilesFlowNode.SelectProfile(string id) => SelectProfile(id);
        void IProfilesFlowNode.DeleteSelectedProfile() => preGame.ConfirmProfileDelete(); // прежнее действие кнопки «Удалить» (T111f5d2f)
        void IProfilesFlowNode.SaveProfile() => preGame.SaveEditorFromBand(); // прежнее действие кнопки «Сохранить» (T111f5d2f)
        void IProfilesFlowNode.EditSelectedProfile() => preGame.OpenProfileEdit(); // прежнее действие кнопки «Изменить» (T111f5d2f)
        void IProfilesFlowNode.OpenDeleteScreen() => preGame.OpenProfileDelete(); // прежнее действие кнопки «Удалить» экрана профиля (T111f5d2f)
        void IProfilesFlowNode.CancelDeleteScreen() => preGame.CancelProfileDelete(); // прежнее действие кнопки «Отмена» подтверждения (T111f5d2f)
        void IProfilesFlowNode.OpenNewProfileFromList() => preGame.OpenNewProfileFromList(); // прежнее тело кнопки «Новый профиль» списка (T111f5d2z1)
        void IProfilesFlowNode.SelectProfileCard(string id) => preGame.SelectProfileRow(id); // прежнее действие карточки игрока (T111f5d2z1)
        void IProfilesFlowNode.PickProfileColour(int index) => preGame.PickEditorColour(index); // прежнее тело пятна палитры (T111f5d2z1)
        void IProfilesFlowNode.CancelProfileEditor() => preGame.CancelEditor(); // мост: «Отмена» редактора, прежнее действие кнопки (T111f5d2z1)
        PreGameScreen IProfilesFlowNode.ProfileReturnScreen => preGame.ProfileReturnScreen; // экран, с которого открыт список (S67, T111f4)
    }
}
