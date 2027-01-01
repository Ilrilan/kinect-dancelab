// LoginReturnTests.cs — возврат в начало по программе как часть фичи входа (T111f6b): тесты
// собирают шаг слоя потока LoginReturnStep (T112s-c9) с настоящим координатором; из ступени
// Play он пишет одну строку flow «Program» с причиной «возврат в начало»
// (строку пишет координатор методом Program), сбрасывает попытку через BackToLibrary один раз,
// зовёт ApplyProfiles(false) один раз и снимает текущий профиль; из ступени PreGame «К трекам»
// не зовётся, строка та же с экрана Menu. Журнал — SessionJournal.Start во временном каталоге.
// Окно не создаётся; заглушки StubProfiles и StubHost лежат в LoginReturnTests.Helpers.cs.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class LoginReturnTests : IDisposable
    {
        private readonly string root;

        public LoginReturnTests()
        {
            root = Path.Combine(Path.GetTempPath(), "login-return-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        /// <summary>Строки flow журнала (файл открыт писателем: FileShare.ReadWrite, как в FlowCoordinatorQueueTests).</summary>
        private static string[] FlowLines(SessionJournal journal)
        {
            using var stream = new FileStream(journal.Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream, new UTF8Encoding(false));
            var lines = new List<string>();
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                var parsed = JournalLine.Parse(line);
                if (parsed.Kind == "flow")
                {
                    lines.Add(parsed.Details);
                }
            }

            return lines.ToArray();
        }

        /// <summary>Возврат из ступени Play: одна строка flow «Play → PreGame.Login; Program; возврат
        /// в начало: причина», BackToLibrary один раз, ApplyProfiles(false) один раз, текущий профиль снят.</summary>
        [Fact]
        public void ReturnToStart_FromPlay_WritesOneLine_ResetsProfile_CallsLibrary()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var lens = FlowState.Play(string.Empty);
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.Play(string.Empty));
            var coordinator = new FlowCoordinator(machine, new FlowActions(), new FlowGuards(), journal, () => lens);
            var profile = UserProfile.Create("игрок", "#224488", new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
            var host = new StubHost
            {
                Stage = Stage.Play,
                Profiles = new ProfileStoreState(new[] { profile }, profile.Id),
            };
            var profiles = new StubProfiles(host);
            var libraryCalls = 0;
            var feature = new LoginReturn(
                host, journal, () => profiles, () => libraryCalls++,
                () => lens = FlowState.PreGame(PreGameScreen.Login));
            var step = new LoginReturnStep(coordinator, feature); // шаг слоя потока ведёт координатор (T112s-c9)

            step.ReturnToStart("причина");

            Assert.Equal(
                "Play → PreGame.Login; Program; возврат в начало: причина",
                Assert.Single(FlowLines(journal)));
            Assert.Equal(1, libraryCalls); // сброс попытки тем же кодом, что «К трекам»
            Assert.False(Assert.Single(profiles.ApplyCalls)); // ApplyProfiles(openLibrary: false)
            Assert.Null(host.Profiles.CurrentId); // текущего профиля больше нет
            journal.Dispose();
        }

        /// <summary>Возврат из ступени PreGame: «К трекам» не зовётся, строка
        /// «PreGame.Menu → PreGame.Login; Program; возврат в начало: причина».</summary>
        [Fact]
        public void ReturnToStart_FromPreGame_DoesNotCallLibrary()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var lens = FlowState.PreGame(PreGameScreen.Menu);
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Menu));
            var coordinator = new FlowCoordinator(machine, new FlowActions(), new FlowGuards(), journal, () => lens);
            var host = new StubHost { Stage = Stage.PreGame, Profiles = ProfileStoreState.Empty };
            var profiles = new StubProfiles(host);
            var libraryCalls = 0;
            var feature = new LoginReturn(
                host, journal, () => profiles, () => libraryCalls++,
                () => lens = FlowState.PreGame(PreGameScreen.Login));
            var step = new LoginReturnStep(coordinator, feature); // шаг слоя потока ведёт координатор (T112s-c9)

            step.ReturnToStart("причина");

            Assert.Equal(0, libraryCalls); // вне Play сброс попытки не нужен
            Assert.Equal(
                "PreGame.Menu → PreGame.Login; Program; возврат в начало: причина",
                Assert.Single(FlowLines(journal)));
            Assert.Null(host.Profiles.CurrentId);
            journal.Dispose();
        }

        /// <summary>Возврат из ступени Play без журнала (null в координатор и в фичу): не бросает,
        /// BackToLibrary один раз, ApplyProfiles(false) один раз, текущий профиль снят.</summary>
        [Fact]
        public void ReturnToStart_NoJournal_ResetsProfileAndCallsLibrary()
        {
            var lens = FlowState.Play(string.Empty);
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.Play(string.Empty));
            var coordinator = new FlowCoordinator(machine, new FlowActions(), new FlowGuards(), null, () => lens);
            var profile = UserProfile.Create("игрок", "#224488", new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
            var host = new StubHost
            {
                Stage = Stage.Play,
                Profiles = new ProfileStoreState(new[] { profile }, profile.Id),
            };
            var profiles = new StubProfiles(host);
            var libraryCalls = 0;
            var feature = new LoginReturn(
                host, null, () => profiles, () => libraryCalls++,
                () => lens = FlowState.PreGame(PreGameScreen.Login));
            var step = new LoginReturnStep(coordinator, feature); // шаг слоя потока ведёт координатор (T112s-c9)

            step.ReturnToStart("причина");

            Assert.Equal(1, libraryCalls); // сброс попытки тем же кодом, что «К трекам»
            Assert.False(Assert.Single(profiles.ApplyCalls)); // ApplyProfiles(openLibrary: false)
            Assert.Null(host.Profiles.CurrentId); // текущего профиля больше нет
        }

        /// <summary>После возврата список профилей остаётся: одна запись, текущего профиля нет.</summary>
        [Fact]
        public void ReturnToStart_KeepsProfileList()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var lens = FlowState.Play(string.Empty);
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.Play(string.Empty));
            var coordinator = new FlowCoordinator(machine, new FlowActions(), new FlowGuards(), journal, () => lens);
            var profile = UserProfile.Create("игрок", "#224488", new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
            var host = new StubHost
            {
                Stage = Stage.Play,
                Profiles = new ProfileStoreState(new[] { profile }, profile.Id),
            };
            var profiles = new StubProfiles(host);
            var libraryCalls = 0;
            var feature = new LoginReturn(
                host, journal, () => profiles, () => libraryCalls++,
                () => lens = FlowState.PreGame(PreGameScreen.Login));
            var step = new LoginReturnStep(coordinator, feature); // шаг слоя потока ведёт координатор (T112s-c9)

            step.ReturnToStart("причина");

            Assert.Equal(profile.Id, Assert.Single(host.Profiles.Profiles).Id); // список профилей тот же
            Assert.Null(host.Profiles.CurrentId); // текущего профиля больше нет
            journal.Dispose();
        }

    }
}
