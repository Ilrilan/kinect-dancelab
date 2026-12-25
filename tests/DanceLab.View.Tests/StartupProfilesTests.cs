// Поверхность StartupProfiles (T111f8st1, вынесен из MainWindow.Startup.cs): выбор
// хранилища профилей по плану старта. Только демо-хранилища: рабочий файл профилей
// в тестах не читается.
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class StartupProfilesTests
    {
        [Fact]
        public void DuoRegressionWithoutState_DemoPair_NoCurrent()
        {
            var profiles = StartupProfiles.Load(null, new Options { Regress = "duo" }, "unused",
                () => ProfileStoreState.Empty);
            Assert.Null(profiles.CurrentId);
            Assert.Contains(profiles.Profiles, p => p.Name == "Аня");
            Assert.Contains(profiles.Profiles, p => p.Name == "Гость");
            Assert.DoesNotContain(profiles.Profiles, p => p.Name == "Демо");
        }

        [Fact]
        public void LoginState_DemoPair_NoCurrent()
        {
            var profiles = StartupProfiles.Load("login", new Options(), "unused",
                () => ProfileStoreState.Empty);
            Assert.Null(profiles.CurrentId);
            Assert.DoesNotContain(profiles.Profiles, p => p.Name == "Демо");
        }

        [Fact]
        public void LoginKnownState_DemoProfilePresent_NoCurrent()
        {
            var profiles = StartupProfiles.Load("login-known", new Options(), "unused",
                () => ProfileStoreState.Empty);
            Assert.Null(profiles.CurrentId);
            Assert.Contains(profiles.Profiles, p => p.Name == "Демо");
        }

        [Fact]
        public void RecordDuoState_TakesDelegateResult()
        {
            var expected = ProfileStoreState.Empty;
            var actual = StartupProfiles.Load("record-duo", new Options(), "unused", () => expected);
            Assert.Same(expected, actual);
        }
    }
}
