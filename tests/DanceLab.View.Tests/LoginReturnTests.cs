// LoginReturnTests.cs — возврат в начало по программе как часть фичи входа (T111f6b):
// из ступени Play ReturnToStart пишет одну строку flow «Program» с причиной «возврат в начало»
// (строку пишет координатор методом Program), сбрасывает попытку через BackToLibrary один раз,
// зовёт ApplyProfiles(false) один раз и снимает текущий профиль; из ступени PreGame «К трекам»
// не зовётся, строка та же с экрана Menu. Журнал — SessionJournal.Start во временном каталоге.
// Окно не создаётся; заглушка хоста — копия StubHost из LoginEntryStepTests.cs.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class LoginReturnTests : IDisposable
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

        /// <summary>Заглушка поверхности профилей: счёт вызовов ApplyProfiles с флагом.</summary>
        private sealed class StubProfiles : IProfilesActions
        {
            public List<bool> ApplyCalls { get; } = new List<bool>();

            public void SaveProfiles() { }

            public void OpenProfiles() { }

            public void ApplyProfiles(bool openLibrary) => ApplyCalls.Add(openLibrary);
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
            var profiles = new StubProfiles();
            var libraryCalls = 0;
            var feature = new LoginReturn(
                host, journal, () => profiles, () => libraryCalls++,
                () => lens = FlowState.PreGame(PreGameScreen.Login), coordinator);

            feature.ReturnToStart("причина");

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
            var profiles = new StubProfiles();
            var libraryCalls = 0;
            var feature = new LoginReturn(
                host, journal, () => profiles, () => libraryCalls++,
                () => lens = FlowState.PreGame(PreGameScreen.Login), coordinator);

            feature.ReturnToStart("причина");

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
            var profiles = new StubProfiles();
            var libraryCalls = 0;
            var feature = new LoginReturn(
                host, null, () => profiles, () => libraryCalls++,
                () => lens = FlowState.PreGame(PreGameScreen.Login), coordinator);

            feature.ReturnToStart("причина");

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
            var profiles = new StubProfiles();
            var libraryCalls = 0;
            var feature = new LoginReturn(
                host, journal, () => profiles, () => libraryCalls++,
                () => lens = FlowState.PreGame(PreGameScreen.Login), coordinator);

            feature.ReturnToStart("причина");

            Assert.Equal(profile.Id, Assert.Single(host.Profiles.Profiles).Id); // список профилей тот же
            Assert.Null(host.Profiles.CurrentId); // текущего профиля больше нет
            journal.Dispose();
        }

        /// <summary>Заглушка окна (ILoginHost) и раковины событий (IPreGameFlow): общее состояние —
        /// простые поля, счёт и руководитель — настоящие типы ядра, подаваемые события записываются.</summary>
        private sealed class StubHost : ILoginHost, IPreGameFlow
        {
            public int KnownBuildsCount { get; private set; }

            public Stage Stage { get; set; } = Stage.Play;
            public RitualState LastRitualState { get; set; } = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            public Options Opts => null!;
            public PlayerSession? Session { get; set; }
            public UiMode UiMode { get; set; } = UiMode.Game;
            public ProfileStoreState Profiles { get; set; } = ProfileStoreState.Empty;
            public DanceLab.Core.Canonical.CanonicalTrack? Track { get; set; }
            public bool Duo { get; set; }
            public int PlayersCount { get; set; }
            public PlayerSlots LoginSlots { get; set; } = new PlayerSlots();
            public RitualTracker Ritual { get; set; } = new RitualTracker();
            public double RitualT { get; set; }
            public double LeaderT { get; set; }
            public bool RitualFinished { get; set; }
            public bool RitualFrozen { get; set; }
            public DateTime RitualLastTickUtc { get; set; }
            public ProfileMatch RitualMatch { get; set; } = new ProfileMatch(null, 0.0);
            public BodyMeasures? RitualMeasures { get; set; }
            public bool RitualDemo { get; set; }
            public bool RitualDemoStand { get; set; }
            public string? RemeasureProfileId { get; set; }
            public double FloorYm => 0.0;
            public double RitualFacingRad { get; set; } = double.NaN;
            public DanceLab.Core.Scene.Vec3? RitualRootPos { get; set; }
            public RitualTracker[] DuoRitual { get; set; } = new[] { new RitualTracker(), new RitualTracker() };
            public RitualState[] DuoRitualState { get; } = new[] { new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false), new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false) };
            public ProfileMatch[] DuoRitualMatch { get; } = new[] { new ProfileMatch(null, 0.0), new ProfileMatch(null, 0.0) };
            public bool[] DuoRitualFinished { get; } = new[] { false, false };
            public UserProfile?[] DuoSlotProfiles { get; } = new UserProfile?[2];
            public bool[] DuoSoloAsked { get; } = new[] { false, false };
            public int? DuoSlotChoosing { get; set; }
            public int? DuoSlotCreating { get; set; }
            public bool DuoConfirmDeclined { get; set; }
            public bool DuoLoginDemo { get; set; }
            public int? DuoDemoRightBodyId { get; set; }
            public Action<string>? SaySink => null;
            public int LoginDemoPeople { get; set; } = -1;
            public System.Windows.Controls.DockPanel PlayRoot => null!;
            public RitualLeader RitualLeader { get; } = new RitualLeader(TuningSettings.DefaultHoldSec);
            public int DuoDemoLeftId => 9001;
            public int DuoDemoRightId => 9002;
            public int? PlayerId { get; set; }

            public ProfileMatch DemoDuoMatch(int side) => new ProfileMatch(null, 0.0);
            public void EnterDuo() { }
            public string DuoHeaderText() => string.Empty;
            public void FillDemoPlayer(int index, PlayerSide side, UserProfile? profile) { }
            public void ApplyKnownBuilds() => KnownBuildsCount++;

            public void Emit(CommandKind kind, string? targetId) { }
        }
    }
}
