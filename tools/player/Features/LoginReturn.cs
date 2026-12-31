// Features/LoginReturn.cs — возврат в начало по программе (S131, T131b2): часть фичи входа (T111f6b,
// specs/player/architecture.md, задача T111f6b). Прежде метод части окна; строку перехода ведёт
// координатор (Program), окно даёт лишь нужные ему действия.
using System;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Возврат в начало по программе (S131, T131b2): выбранный игрок пропал, а в центре
    /// дольше NewcomerSec стоит человек, не совпадающий по меркам ни с одним игроком, — пришедшего
    /// игра возвращает в начало: экран входа, режим и профили, ритуал «три счёта». Шедшую попытку
    /// (stage == Stage.Play) сбрасывает «К трекам» (BackToLibrary), поведение «К трекам» не меняется.
    /// Текущего профиля больше нет (список остаётся), ApplyProfiles снимает калибровку тела.
    /// Строк таблицы в начало нет — переход пишет координатор одной строкой flow с причиной
    /// «возврат в начало: …» (T111f6b), показы экранов внутри строк не пишут.</summary>
    internal sealed class LoginReturn
    {
        private readonly ILoginReturnHost host;
        private readonly SessionJournal? journal;
        private readonly Func<IProfilesActions> profilesFactory;
        private readonly Action backToLibrary;
        private readonly Action showLogin;
        private readonly FlowCoordinator coordinator;

        internal LoginReturn(ILoginReturnHost host, SessionJournal? journal, Func<IProfilesActions> profilesFactory,
            Action backToLibrary, Action showLogin, FlowCoordinator coordinator)
        {
            this.host = host;
            this.journal = journal;
            this.profilesFactory = profilesFactory;
            this.backToLibrary = backToLibrary;
            this.showLogin = showLogin;
            this.coordinator = coordinator;
        }

        internal void ReturnToStart(string reason)
        {
            coordinator.Program("возврат в начало: " + reason, () =>
            {
                if (host.Stage == Stage.Play)
                {
                    journal?.Reason("возврат в начало: " + reason); // причина смены ступени и экрана (T110ad2)
                    backToLibrary(); // сброс попытки тем же кодом, что «К трекам» (S66, S140): экран Menu
                }

                journal?.Reason("возврат в начало: " + reason); // причина смены экрана на вход (T110ad2)
                host.Profiles = new ProfileStoreState(host.Profiles.Profiles, null); // текущего нет, список остаётся
                profilesFactory().ApplyProfiles(openLibrary: false); // калибровка тела снята
                showLogin(); // экран входа: ритуал «три счёта», места входа — с чистого листа (S58)
            });
        }
    }
}
