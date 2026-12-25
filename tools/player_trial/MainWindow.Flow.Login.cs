// MainWindow.Flow.Login.cs — окно: подписки на события вида семейства Login (T111f5d2,
// specs/player/trial-architecture.md): вход и дуэт (LoginFeature); отказ вопроса входа и
// «Игроки» по экрану кнопки. Строки подписок перенесены из MainWindow.cs
// слово в слово; порядок подписок прежний: вызовы методов стоят в MainWindow.cs на местах
// первых строк блока. T111f5d2a3: те же тела зовут регистрации действий таблицы
// (RegisterLoginFlowActions). T111f5d2e: подписки DuoPlayRequested, DuoSoloRequested,
// DuoSlotAccepted, DuoSlotProfile, DuoSlotNewProfile и DuoJoinRequested сняты: единственные
// подъёмы были на кнопках, те подают команды таблицы; LoginAccepted,
// DuoAnswerRequested, DuoConfirmRequested и DuoDeclineRequested остались (кивки,
// покачивания, голос). T111f5d2z1: подписка PlayersCountSelected снята, единственные
// подъёмы были на кнопках «Один»/«Вдвоём» карточки записи, те объявляют команды
// Players.Count:1/2 (действие то же в реестре ниже). T111f5d2z: подписка
// RitualRequested снята: подъёмов нет, «Перезаписать мерки» редактора подаёт команду
// Ritual.RemeasureMeasures, тело то же (реестр ниже).
using System;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность узла семейства Login для регистраций действий таблицы
    /// (T111f5d2a3): подписка и регистрация зовут один метод; окно реализует явно.</summary>
    internal interface ILoginFlowNode
    {
        /// <summary>Показ экрана до игры: ввидовые переходы «кнопка сама звала Show».</summary>
        void ShowScreen(PreGameScreen screen);

        void EnterAsCurrentProfile();
        void RemeasureMeasures();
        void EnterDuo();
        void EnterSolo(PlayerSide side);
        void AcceptDuoSlot(PlayerSide side);
        void OpenDuoSlotProfiles(PlayerSide side);
        void OpenDuoSlotNewProfile(PlayerSide side);
        void EnterDuoMode();
        void DeclineDuoConfirm();
        void SetPlayersCount(int count);

        /// <summary>«Новый профиль» на входе (T111f5d2e): прежняя кнопка звала метод вида,
        /// тот открывает редактор в режиме создания и показывает экран «Изменить».</summary>
        void OpenNewProfileScreen();

        /// <summary>«Выбрать профиль» ряда входа (T111f5d2ze): прежняя кнопка поднимала
        /// ProfileOpened, подписка звала OpenProfiles (MainWindow.Flow.Profiles.cs:38).</summary>
        void OpenProfilesFromLogin();

        /// <summary>Действие Login.RitualRestart строки события LoginOutcome (T111f4):
        /// перезапуск счёта входа.</summary>
        void RitualRestart();

        /// <summary>Действие Login.RitualResult строк события LoginOutcome (T111f4): данные
        /// исхода фича записала до события, тело пустое.</summary>
        void RitualResult();

        /// <summary>Действие Login.Enter строк события LoginOutcome (T111f4): вход узнанного
        /// профиля после приветствия.</summary>
        void RitualEnter();

        /// <summary>Действие Login.RemeasureDone строки события LoginOutcome шага Remeasure
        /// (T111f4): конец перезаписи мерок.</summary>
        void RitualRemeasured();
    }

    internal sealed partial class MainWindow : ILoginFlowNode
    {
        private void SubscribeLoginFlow()
        {
            preGame.LoginAccepted += EnterAsCurrentProfile; // «Это я» на входе (S60, S61, T72b)
            // Читатель шага входа (T111f4, «Механизм» п.1): линза читает вид — те же значения,
            // что ключ ряда кнопок (LoginStep, PreGameChrome.Login.cs).
            stepReaders.Register(PreGameScreen.Login, () => preGame.LoginStep());
            // Условия исхода счёта (T111f4, правило связки): событие LoginOutcome несёт исход
            // в TargetId (RitualOutcomes), совпадение профиля фича считает по данным
            // (MatchKind); образец: SceneSolved* в MainWindow.Flow.Scene.cs.
            guards.Register(PreGameGuards.RitualRestart, step => step.Command.TargetId == RitualOutcomes.Restart);
            guards.Register(PreGameGuards.RitualGreet, step => step.Command.TargetId == RitualOutcomes.Greet);
            guards.Register(PreGameGuards.RitualRemeasured, step => step.Command.TargetId == RitualOutcomes.Remeasured);
            guards.Register(PreGameGuards.RitualDoneKnown, step => step.Command.TargetId == RitualOutcomes.Done && login.MatchKind() == "Known");
            guards.Register(PreGameGuards.RitualDoneSuggest, step => step.Command.TargetId == RitualOutcomes.Done && login.MatchKind() == "Suggest");
            guards.Register(PreGameGuards.RitualDoneNone, step => step.Command.TargetId == RitualOutcomes.Done && login.MatchKind() == "None");
            guards.Register(PreGameGuards.RitualTimedOutKnown, step => step.Command.TargetId == RitualOutcomes.TimedOut && login.MatchKind() == "Known");
            guards.Register(PreGameGuards.RitualTimedOutSuggest, step => step.Command.TargetId == RitualOutcomes.TimedOut && login.MatchKind() == "Suggest");
            guards.Register(PreGameGuards.RitualTimedOutNone, step => step.Command.TargetId == RitualOutcomes.TimedOut && login.MatchKind() == "None");
        }

        private void SubscribeLoginDuoFlow()
        {
            // подписки DuoPlayRequested, DuoSoloRequested, DuoSlotAccepted, DuoSlotProfile,
            // DuoSlotNewProfile и DuoJoinRequested сняты (T111f5d2e): единственные подъёмы были
            // на кнопках, те объявляют команды Duo.Play, Duo.Solo:, Duo.SlotAccept:,
            // Duo.SlotProfile:, Duo.SlotNewProfile: и Duo.Join; действия те же (реестр ниже)
            preGame.DuoAnswerRequested += yes => ApplyDuoAnswer(null, yes); // голос «да»/«нет» на входе вдвоём: ответ без места (T110aa, S23)
            preGame.DuoConfirmRequested += EnterDuoMode; // «Да, вдвоём» вопроса входа (trial-duel-change, T110z1): кивок зовёт событие
            preGame.DuoDeclineRequested += DeclineDuoConfirm; // «Нет, один» вопроса входа: отказ запоминается, вопрос скрыт (T110z1, S13); покачивание зовёт событие
        }

        /// <summary>Тело подписки LoginAccepted (T111f5d2a3): есть ритуальный профиль —
        /// вход, иначе главное меню.</summary>
        private void EnterAsCurrentProfile()
        {
            if (ritualMatch.Profile != null)
            {
                EnterAs(ritualMatch.Profile, ritualMeasures);
            }
            else
            {
                remeasureProfileId = null;
                preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
            }
        }

        /// <summary>Тело команды Ritual.RemeasureMeasures (T111f5d2z; прежде — тело подписки
        /// RitualRequested, T111f5d2a3); id редактируемого профиля знает вид
        /// (editingProfileId).</summary>
        private void RemeasureMeasures(string? id)
        {
            remeasureProfileId = id;
            ShowLogin();
        }

        /// <summary>Тело подписок DuoJoinRequested и DuoConfirmRequested (T111f5d2a3).</summary>
        private void EnterDuoMode()
        {
            SwitchLoginMode(toDuo: true);
        }

        /// <summary>Тело подписки DuoDeclineRequested (T111f5d2a3): отказ запоминается,
        /// вопрос скрыт.</summary>
        private void DeclineDuoConfirm()
        {
            duoConfirmDeclined = true;
            preGame.SetDuoConfirmOffer(false);
        }

        /// <summary>Сторона места цели Duo.*:Left|Right — значение PlayerSide.</summary>
        private static PlayerSide SideOf(string side)
        {
            return (PlayerSide)Enum.Parse(typeof(PlayerSide), side, false);
        }

        /// <summary>Условия строк семейства Login до игры (T111f4c-j) регистрируются здесь.</summary>
        internal static void RegisterLoginFlowGuards(FlowGuards guards, ILoginFlowNode node)
        {
        }

        /// <summary>Регистрации действий строк Press целей до игры семейства Login
        /// (T111f5d2a3, specs/player/trial-architecture.md:341): имена — ключи целей таблицы,
        /// тела — те же методы узла, что зовут подписки; кнопки целей подают команды с
        /// T111f5d2e.</summary>
        internal static void RegisterLoginFlowActions(FlowActions actions, ILoginFlowNode node)
        {
            actions.Register(Targets.LoginThisIsMe, step => node.EnterAsCurrentProfile());
            actions.Register(Targets.LoginNewProfile, step => node.OpenNewProfileScreen()); // вид звал OpenNewProfileScreen: редактор в режиме создания и Show(ProfileEdit) (PreGameChrome.Profiles.cs)
            actions.Register(Targets.RemeasureMeasures, step => node.RemeasureMeasures()); // мост: ShowLogin, id ведёт вид
            actions.Register(Targets.DuoPlay, step => node.EnterDuo());
            actions.Register(Targets.DuoSoloPrefix, step => node.EnterSolo(SideOf(Targets.AfterColon(step))));
            actions.Register(Targets.DuoSlotAcceptPrefix, step => node.AcceptDuoSlot(SideOf(Targets.AfterColon(step))));
            actions.Register(Targets.DuoSlotProfilePrefix, step => node.OpenDuoSlotProfiles(SideOf(Targets.AfterColon(step))));
            actions.Register(Targets.DuoSlotNewProfilePrefix, step => node.OpenDuoSlotNewProfile(SideOf(Targets.AfterColon(step))));
            actions.Register(Targets.DuoJoin, step => node.EnterDuoMode());
            actions.Register(Targets.DuoConfirm, step => node.EnterDuoMode());
            actions.Register(Targets.DuoDecline, step => node.DeclineDuoConfirm());
            actions.Register(Targets.PlayersCountPrefix, step => node.SetPlayersCount(Targets.Number(step)));
            actions.Register(Targets.LoginPickProfile, step => node.OpenProfilesFromLogin()); // вид звал OpenProfiles: выбор профиля с входа (MainWindow.Flow.Profiles.cs:38)
            actions.Register(Targets.LoginRitualRestart, step => node.RitualRestart()); // событие исхода счёта: перезапуск счёта (T111f4)
            actions.Register(Targets.LoginRitualResult, step => node.RitualResult()); // событие исхода счёта: данные уже записаны (T111f4)
            actions.Register(Targets.LoginEnter, step => node.RitualEnter()); // событие исхода счёта: приветствие, вход (T111f4)
            actions.Register(Targets.LoginRemeasureDone, step => node.RitualRemeasured()); // событие исхода счёта шага Remeasure: конец перезаписи (T111f4)
        }

        // Явные реализации узла семейства Login (T111f5d2a3): переход к методам окна.
        void ILoginFlowNode.ShowScreen(PreGameScreen screen) => preGame.Show(screen);
        void ILoginFlowNode.EnterAsCurrentProfile() => EnterAsCurrentProfile();
        void ILoginFlowNode.RemeasureMeasures() => RemeasureMeasures(preGame.EditingProfileId); // id редактируемого профиля знает вид (T111f5d2e, editingProfileId)
        void ILoginFlowNode.EnterDuo() => EnterDuo();
        void ILoginFlowNode.EnterSolo(PlayerSide side) => EnterSolo(side);
        void ILoginFlowNode.AcceptDuoSlot(PlayerSide side) => AcceptDuoSlot(side);
        void ILoginFlowNode.OpenDuoSlotProfiles(PlayerSide side) => OpenDuoSlotProfiles(side);
        void ILoginFlowNode.OpenDuoSlotNewProfile(PlayerSide side) => OpenDuoSlotNewProfile(side);
        void ILoginFlowNode.EnterDuoMode() => EnterDuoMode();
        void ILoginFlowNode.DeclineDuoConfirm() => DeclineDuoConfirm();
        void ILoginFlowNode.SetPlayersCount(int count) => SetPlayersCount(count);
        void ILoginFlowNode.OpenNewProfileScreen() => preGame.OpenNewProfileScreen(); // прежнее действие кнопок ряда (PreGameChrome.Login.cs:786, 793)
        void ILoginFlowNode.OpenProfilesFromLogin() => OpenProfiles(); // прежнее действие кнопки «Выбрать профиль» ряда: то же, что подписка ProfileOpened (MainWindow.Flow.Profiles.cs:38)
        void ILoginFlowNode.RitualRestart() => login.RitualRestart(); // фича входа: тело прежней ветки RestartDue (T111f4)
        void ILoginFlowNode.RitualResult() => login.RitualResult(); // данные исхода уже записаны (T111f4)
        void ILoginFlowNode.RitualEnter() => login.RitualEnter(); // вход узнанного профиля (T111f4)
        void ILoginFlowNode.RitualRemeasured() => login.RitualRemeasured(); // конец перезаписи мерок (T111f4)
    }
}
