// Features/LoginReturn.cs — тело возврата в начало по программе (S131, T131b2): часть фичи входа
// (T111f6b, specs/player/architecture.md). Прежде метод части окна; координатора фича не держит
// (правило зависимостей архитектуры: от координатора потока фичи не зависят, К7) — строку
// перехода и прыжок автомата ведёт слой потока (Flow/LoginReturnStep, T112s-c9).
using System;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Тело возврата в начало по программе (S131, T131b2): выбранный игрок пропал, а в центре
    /// дольше NewcomerSec стоит человек, не совпадающий по меркам ни с одним игроком, — пришедшего
    /// игра возвращает в начало: экран входа, режим и профили, ритуал «три счёта». Шедшую попытку
    /// (stage == Stage.Play) сбрасывает «К трекам» (BackToLibrary), поведение «К трекам» не меняется.
    /// Текущего профиля больше нет (список остаётся), ApplyProfiles снимает калибровку тела.
    /// Строк таблицы в начало нет — переход возможен с любого экрана, одну строку flow с причиной
    /// «возврат в начало: …» (T111f6b) пишет слой потока (LoginReturnStep), показы экранов внутри
    /// строк не пишут.</summary>
    internal sealed class LoginReturn
    {
        private readonly ILoginReturnHost host;
        private readonly SessionJournal? journal;
        private readonly Func<IProfilesActions> profilesFactory;
        private readonly Action backToLibrary;
        private readonly Action showLogin;

        internal LoginReturn(ILoginReturnHost host, SessionJournal? journal, Func<IProfilesActions> profilesFactory,
            Action backToLibrary, Action showLogin)
        {
            this.host = host;
            this.journal = journal;
            this.profilesFactory = profilesFactory;
            this.backToLibrary = backToLibrary;
            this.showLogin = showLogin;
        }

        /// <summary>Тело программного перехода: его исполняет слой потока внутри
        /// coordinator.Program (LoginReturnStep.ReturnToStart).</summary>
        internal void ReturnToStartBody(string reason)
        {
            if (host.Stage == Stage.Play)
            {
                journal?.Reason("возврат в начало: " + reason); // причина смены ступени и экрана (T110ad2)
                backToLibrary(); // сброс попытки тем же кодом, что «К трекам» (S66, S140): экран Menu
            }

            journal?.Reason("возврат в начало: " + reason); // причина смены экрана на вход (T110ad2)
            profilesFactory().ClearCurrent(); // текущего нет, список остаётся — пишет владелец профилей (T112s-c5)
            profilesFactory().ApplyProfiles(openLibrary: false); // калибровка тела снята
            showLogin(); // экран входа: ритуал «три счёта», места входа — с чистого листа (S58)
        }
    }
}
