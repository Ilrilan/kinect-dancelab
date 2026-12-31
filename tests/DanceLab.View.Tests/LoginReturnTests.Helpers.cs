// LoginReturnTests.Helpers.cs — помощники класса LoginReturnTests (T111f6b-4):
// заглушки StubProfiles и StubHost вынесены из LoginReturnTests.cs, чтобы файл
// проверок остался в пределах 200 строк кода. Окно не создаётся; заглушка хоста
// повторяет StubHost из LoginEntryStepTests.cs.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    public partial class LoginReturnTests
    {
        /// <summary>Заглушка поверхности профилей: счёт вызовов ApplyProfiles с флагом.</summary>
        private sealed class StubProfiles : IProfilesActions
        {
            public List<bool> ApplyCalls { get; } = new List<bool>();

            public void SaveProfiles() { }

            public void OpenProfiles() { }

            public void ApplyProfiles(bool openLibrary) => ApplyCalls.Add(openLibrary);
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
