// LoginReturnTests.Helpers.cs — помощники класса LoginReturnTests (T111f6b-4):
// заглушки StubProfiles и StubHost вынесены из LoginReturnTests.cs, чтобы файл
// проверок остался в пределах 200 строк кода. Окно не создаётся; заглушка хоста
// повторяет StubHost из LoginEntryStepTests.cs.

using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    public partial class LoginReturnTests
    {
        /// <summary>Заглушка поверхности профилей: счёт вызовов ApplyProfiles с флагом;
        /// операции записи хранилища ведут в состояние хоста, как у окна (T112s-c5).</summary>
        private sealed class StubProfiles : IProfilesActions
        {
            private readonly StubHost host;

            public StubProfiles(StubHost host) => this.host = host;

            public List<bool> ApplyCalls { get; } = new List<bool>();

            public void SaveProfiles() { }

            public void OpenProfiles() { }

            public void ApplyProfiles(bool openLibrary) => ApplyCalls.Add(openLibrary);

            public void ReplaceProfile(UserProfile profile)
            {
                host.Profiles = new ProfileStoreState(
                    host.Profiles.Profiles.Select(p => p.Id == profile.Id ? profile : p).ToList(),
                    host.Profiles.CurrentId);
            }

            public void SetCurrent(string id) => host.Profiles = new ProfileStoreState(host.Profiles.Profiles, id);

            public void ClearCurrent() => host.Profiles = new ProfileStoreState(host.Profiles.Profiles, null);
        }

        /// <summary>Заглушка окна (ILoginReturnHost) и раковины событий (IPreGameFlow):
        /// ступень и состояние профилей — простые поля.</summary>
        private sealed class StubHost : ILoginReturnHost, IPreGameFlow
        {
            public Stage Stage { get; set; } = Stage.Play;
            public ProfileStoreState Profiles { get; set; } = ProfileStoreState.Empty;

            public void Emit(CommandKind kind, string? targetId) { }
        }
    }
}
