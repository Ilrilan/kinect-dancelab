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
