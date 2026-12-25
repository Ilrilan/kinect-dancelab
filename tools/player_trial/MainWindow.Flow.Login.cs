// MainWindow.Flow.Login.cs — окно: подписки на события вида семейства Login (T111f5d2,
// specs/player/trial-architecture.md): вход и дуэт (LoginFeature); отказ вопроса входа и
// «Игроки» по экрану кнопки. Строки подписок перенесены из MainWindow.cs
// слово в слово; порядок подписок прежний: вызовы методов стоят в MainWindow.cs на местах
// первых строк блока. T111f5d2a3: те же тела зовут регистрации действий таблицы
// (RegisterLoginFlowActions). T111f5d2e: подписки DuoPlayRequested, DuoSoloRequested,
// DuoSlotAccepted, DuoSlotProfile, DuoSlotNewProfile и DuoJoinRequested сняты: единственные
// подъёмы были на кнопках, те подают команды таблицы. T111f4k2: подписки LoginAccepted,
// DuoConfirmRequested и DuoDeclineRequested сняты: подъёмов у событий не осталось, кивки,
// покачивания и голос идут строками таблицы шагов. T111f4 (вход вдвоём): подписка DuoAnswerRequested снята —
// голос «да»/«нет» без места идёт командами Confirm и Cancel в строки шага Duo.
// T111f5d2z1: подписка PlayersCountSelected снята, единственные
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

        /// <summary>«Выбрать профиль» ряда входа (T111f5d2ze): действие строки таблицы
        /// переходов, открывает список OpenProfiles (MainWindow.Flow.Profiles.cs).</summary>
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

        /// <summary>Действие Duo.AskSolo строки Press Duo.AskSolo:&lt;место&gt; (T111f4, вход
        /// вдвоём): флаг вопроса места и обновление панели.</summary>
        void AskSolo(PlayerSide side);

        /// <summary>Действие Duo.VoiceYes строки Confirm шага Duo (T111f4, вход вдвоём,
        /// поправка 25.12.2026 11:20): голосовое «да» без места — в правило ответов мест фичи.</summary>
        void VoiceYes();

        /// <summary>Действие Duo.VoiceNo строки Cancel шага Duo (T111f4, вход вдвоём):
        /// голосовое «нет» без места — в правило ответов мест фичи.</summary>
        void VoiceNo();

        /// <summary>Действие Login.DuoLost строки события LoginOutcome с условием
        /// RitualBodiesLost (T111f4, вход вдвоём): тела мест пропали, вход вдвоём выключается.</summary>
        void DuoLost();
    }

    internal sealed partial class MainWindow : ILoginFlowNode
    {
        internal void SubscribeLoginFlow() // internal: WindowCommandInput (T111f8mw2)
        {
            // подписка LoginAccepted снята (T111f4k2): подъёмов у события нет, «Это я» ведёт
            // действие строки таблицы (Targets.LoginThisIsMe, реестр ниже)
            // Читатель шага входа (T111f4, «Механизм» п.1): линза читает вид — те же значения,
            // что ключ ряда кнопок (LoginStep, PreGameChrome.Login.cs).
            stepReaders.Register(PreGameScreen.Login, () => preGame.LoginStep());
            // Условия исхода счёта (T111f4, правило связки): событие LoginOutcome несёт исход
            // в TargetId (RitualOutcomes), совпадение профиля фича считает по данным
            // (MatchKind); образец: SceneSolved* в MainWindow.Flow.Scene.cs.
            guards.Register(PreGameGuards.RitualRestart, step => step.Command.TargetId == RitualOutcomes.Restart);
            guards.Register(PreGameGuards.RitualRemeasured, step => step.Command.TargetId == RitualOutcomes.Remeasured);
            guards.Register(PreGameGuards.RitualDoneKnown, step => step.Command.TargetId == RitualOutcomes.Done && login.MatchKind() == "Known");
            guards.Register(PreGameGuards.RitualDoneSuggest, step => step.Command.TargetId == RitualOutcomes.Done && login.MatchKind() == "Suggest");
            guards.Register(PreGameGuards.RitualDoneNone, step => step.Command.TargetId == RitualOutcomes.Done && login.MatchKind() == "None");
            guards.Register(PreGameGuards.RitualTimedOutKnown, step => step.Command.TargetId == RitualOutcomes.TimedOut && login.MatchKind() == "Known");
            guards.Register(PreGameGuards.RitualTimedOutSuggest, step => step.Command.TargetId == RitualOutcomes.TimedOut && login.MatchKind() == "Suggest");
            guards.Register(PreGameGuards.RitualTimedOutNone, step => step.Command.TargetId == RitualOutcomes.TimedOut && login.MatchKind() == "None");
            // Вопрос «Играем вдвоём?» (T111f4k2): кивок и покачивание на шагах Counting и
            // Question идут строками шагов, клетки Confirm и Cancel стоят под этим условием.
            // Условие читает те же данные, по которым вид показывает вопрос (LoginDuoConfirmOffer,
            // PreGameChrome.Login.cs), и ничего не меняет.
            guards.Register(PreGameGuards.DuoConfirmOffer, step => preGame.LoginDuoConfirmOffer);
            // Условия входа вдвоём (T111f4, поправка 25.12.2026 12:10): каждое условие Duo
            // читает закрепление профиля за местом из аргумента цели и условие своего варианта
            // входа, RitualBodiesLost — исход события. Источники вариантов те же, что у общих
            // условий «Вход»: Profiles.TutorialDue() (MainWindow.Flow.Profiles.cs) и требования
            // сцены окна (реализации IMiscFlowNode в MainWindow.Flow.Misc.cs). Условия читают
            // данные и ничего не меняют.
            guards.Register(PreGameGuards.DuoSoloTutorialDue, step =>
                login.DuoSlotProfilePinned(SideOf(Targets.AfterColon(step))) && Profiles.TutorialDue());
            guards.Register(PreGameGuards.DuoSoloSceneCheckNoScreen, step =>
                login.DuoSlotProfilePinned(SideOf(Targets.AfterColon(step))) && session != null && scene.Screen == null);
            guards.Register(PreGameGuards.DuoSoloSceneCheckWanted, step =>
                login.DuoSlotProfilePinned(SideOf(Targets.AfterColon(step))) && session != null && scene.Screen != null);
            guards.Register(PreGameGuards.RitualBodiesLost, step => step.Command.TargetId == RitualOutcomes.BodiesLost);
        }

        internal void SubscribeLoginDuoFlow() // internal: WindowCommandInput (T111f8mw2)
        {
            // подписки DuoPlayRequested, DuoSoloRequested, DuoSlotAccepted, DuoSlotProfile,
            // DuoSlotNewProfile и DuoJoinRequested сняты (T111f5d2e): единственные подъёмы были
            // на кнопках, те объявляют команды Duo.Play, Duo.Solo:, Duo.SlotAccept:,
            // Duo.SlotProfile:, Duo.SlotNewProfile: и Duo.Join; действия те же (реестр ниже).
            // Подписка DuoAnswerRequested снята (T111f4, вход вдвоём): голос «да»/«нет»
            // без места идёт командами Confirm и Cancel в строки шага Duo (реестр ниже).
            // Подписки DuoConfirmRequested и DuoDeclineRequested сняты (T111f4k2): кивок и
            // покачивание вопроса входа ведут клетки Confirm и Cancel шагов Counting и
            // Question (условие DuoConfirmOffer), тела остались действиями строк (реестр ниже).
        }

        /// <summary>Действие Login.ThisIsMe строки таблицы переходов (T111f5d2a3; прежде —
        /// тело подписки LoginAccepted): есть ритуальный профиль — вход, иначе главное меню.</summary>
        private void EnterAsCurrentProfile()
        {
            if (ritualState.RitualMatch.Profile != null)
            {
                EnterAs(ritualState.RitualMatch.Profile, ritualState.RitualMeasures);
            }
            else
            {
                Profiles.remeasureProfileId = null;
                preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
            }
        }

        /// <summary>Тело команды Ritual.RemeasureMeasures (T111f5d2z; прежде — тело подписки
        /// RitualRequested, T111f5d2a3); id редактируемого профиля знает вид
        /// (editingProfileId).</summary>
        private void RemeasureMeasures(string? id)
        {
            Profiles.remeasureProfileId = id;
            ShowLogin();
        }

        /// <summary>Действие Duo.Confirm строки таблицы шагов (T111f5d2a3; прежде — тело
        /// подписок DuoJoinRequested и DuoConfirmRequested).</summary>
        private void EnterDuoMode()
        {
            SwitchLoginMode(toDuo: true);
        }

        /// <summary>Действие Duo.Decline строки таблицы шагов (T111f5d2a3; прежде — тело
        /// подписки DuoDeclineRequested): отказ запоминается, вопрос скрыт.</summary>
        private void DeclineDuoConfirm()
        {
            windowLoginState.DuoConfirmDeclined = true;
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
            actions.Register(Targets.DuoAskSoloPrefix, step => node.AskSolo(SideOf(Targets.AfterColon(step)))); // вопрос «войти одному?»: команду подаёт только фича (T111f4, вход вдвоём)
            actions.Register(Targets.DuoVoiceYes, step => node.VoiceYes()); // голос «да» без места шага Duo: путь решает правило ответов (T111f4)
            actions.Register(Targets.DuoVoiceNo, step => node.VoiceNo()); // голос «нет» без места шага Duo (T111f4)
            actions.Register(Targets.LoginDuoLost, step => node.DuoLost()); // тела мест пропали из кадра: вход вдвоём выключается (T111f4)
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
        void ILoginFlowNode.OpenProfilesFromLogin() => OpenProfiles(); // прежнее действие кнопки «Выбрать профиль» ряда (MainWindow.Flow.Profiles.cs)
        void ILoginFlowNode.RitualRestart() => login.RitualRestart(); // фича входа: тело прежней ветки RestartDue (T111f4)
        void ILoginFlowNode.RitualResult() => login.RitualResult(); // данные исхода уже записаны (T111f4)
        void ILoginFlowNode.RitualEnter() => login.RitualEnter(); // вход узнанного профиля (T111f4)
        void ILoginFlowNode.RitualRemeasured() => login.RitualRemeasured(); // конец перезаписи мерок (T111f4)
        void ILoginFlowNode.AskSolo(PlayerSide side) => login.AskSolo(side); // флаг вопроса места и панель (T111f4, вход вдвоём)
        void ILoginFlowNode.VoiceYes() => ApplyDuoAnswer(null, true); // голос «да» без места: правило ответов мест (T111f4)
        void ILoginFlowNode.VoiceNo() => ApplyDuoAnswer(null, false); // голос «нет» без места (T111f4)
        void ILoginFlowNode.DuoLost() => login.DuoLost(); // тела мест пропали: вход вдвоём выключается (T111f4)
    }
}
