// MainWindow.Flow.Login.cs — окно: подписки на события вида семейства Login (T111f5d2,
// specs/player/trial-architecture.md): вход и дуэт (LoginFeature); «Играть вдвоём», отказ
// вопроса входа и «Игроки» по экрану кнопки. Строки подписок перенесены из MainWindow.cs
// слово в слово; порядок подписок прежний: вызовы методов стоят в MainWindow.cs на местах
// первых строк блока. T111f5d2a3: те же тела зовут регистрации действий таблицы
// (RegisterLoginFlowActions); подписки и события не сняты: кнопки видов ещё поднимают
// события, их переводят следующие задачи семейств.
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
    }

    internal sealed partial class MainWindow : ILoginFlowNode
    {
        private void SubscribeLoginFlow()
        {
            preGame.LoginAccepted += EnterAsCurrentProfile; // «Это я» на входе (S60, S61, T72b)
            preGame.RitualRequested += id => RemeasureMeasures(id); // «Перезаписать мерки» на профиле (S67, T72b); «Повторить» на входе больше нет (trial-scene S111, T109s)
        }

        private void SubscribeLoginDuoFlow()
        {
            preGame.DuoPlayRequested += EnterDuo; // «Играть вдвоём» на входе (trial-duel, раздел 4, T107c)
            preGame.DuoSoloRequested += EnterSolo; // «Войти одному» под именем места (trial-duel, раздел 4)
            preGame.DuoSlotAccepted += AcceptDuoSlot; // «Это я» места: профиль закрепляется за местом (T107c2)
            preGame.DuoSlotProfile += OpenDuoSlotProfiles; // «Выбрать профиль» места (T107c2)
            preGame.DuoSlotNewProfile += OpenDuoSlotNewProfile; // «Новый профиль» места (T107c2)
            preGame.DuoAnswerRequested += yes => ApplyDuoAnswer(null, yes); // голос «да»/«нет» на входе вдвоём: ответ без места (T110aa, S23)
            preGame.DuoJoinRequested += EnterDuoMode; // «Войти вдвоём» с одиночного входа (T107c2)
            preGame.DuoConfirmRequested += EnterDuoMode; // «Да, вдвоём» вопроса входа (trial-duel-change, T110z1)
            preGame.DuoDeclineRequested += DeclineDuoConfirm; // «Нет, один» вопроса входа: отказ запоминается, вопрос скрыт (T110z1, S13)
        }

        private void SubscribeLoginPlayersFlow()
        {
            preGame.PlayersCountSelected += SetPlayersCount; // «Игроки: 1 · 2» на карточке записи (trial-duel, раздел 4)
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

        /// <summary>Тело подписки RitualRequested (T111f5d2a3); id редактируемого профиля
        /// знает вид (editingProfileId, PreGameChrome.cs:534).</summary>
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

        /// <summary>Регистрации действий строк Press целей до игры семейства Login
        /// (T111f5d2a3, specs/player/trial-architecture.md:341): имена — ключи целей таблицы,
        /// тела — те же методы узла, что зовут подписки. Регистрации никто не зовёт:
        /// поведение игры не меняется (перевод кнопок — следующие задачи семейств).</summary>
        internal static void RegisterLoginFlowActions(FlowActions actions, ILoginFlowNode node)
        {
            actions.Register(Targets.LoginThisIsMe, step => node.EnterAsCurrentProfile());
            actions.Register(Targets.LoginNewProfile, step => node.ShowScreen(PreGameScreen.ProfileEdit)); // «Новый профиль»: вид звал Show(ProfileEdit) (PreGameChrome.Login.cs:786, 793)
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
        }

        // Явные реализации узла семейства Login (T111f5d2a3): переход к методам окна.
        void ILoginFlowNode.ShowScreen(PreGameScreen screen) => preGame.Show(screen);
        void ILoginFlowNode.EnterAsCurrentProfile() => EnterAsCurrentProfile();
        void ILoginFlowNode.RemeasureMeasures() => RemeasureMeasures(null); // id знает вид (PreGameChrome.cs:534); до перевода вида путь решает подписка RitualRequested
        void ILoginFlowNode.EnterDuo() => EnterDuo();
        void ILoginFlowNode.EnterSolo(PlayerSide side) => EnterSolo(side);
        void ILoginFlowNode.AcceptDuoSlot(PlayerSide side) => AcceptDuoSlot(side);
        void ILoginFlowNode.OpenDuoSlotProfiles(PlayerSide side) => OpenDuoSlotProfiles(side);
        void ILoginFlowNode.OpenDuoSlotNewProfile(PlayerSide side) => OpenDuoSlotNewProfile(side);
        void ILoginFlowNode.EnterDuoMode() => EnterDuoMode();
        void ILoginFlowNode.DeclineDuoConfirm() => DeclineDuoConfirm();
        void ILoginFlowNode.SetPlayersCount(int count) => SetPlayersCount(count);
    }
}
