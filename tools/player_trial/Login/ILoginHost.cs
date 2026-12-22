// T111f8ai (T111f8, шаг Л-1, specs/player/trial-architecture.md): контракт ILoginHost —
// перенесено слово в слово из Features/LoginFeature.cs (разбор arch-facts-login-scene-setup-split.md, Л-1).

using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Поверхность окна на время переноса (шаблон выноса, T111f5b, пункт 3): общее
    /// состояние приложения и члены окна вне области, которые перенесённый код входа зовёт.
    /// Реализуется окном явной реализацией интерфейса; сужается с каждым шагом.</summary>
    internal interface ILoginHost
    {
        Stage Stage { get; set; }
        RitualState LastRitualState { get; set; }
        Options Opts { get; }
        PlayerSession? Session { get; }
        UiMode UiMode { get; }
        ProfileStoreState Profiles { get; set; }
        CanonicalTrack? Track { get; }
        bool Duo { get; set; }
        int PlayersCount { get; set; }
        PlayerSlots LoginSlots { get; set; }
        RitualTracker Ritual { get; }
        double RitualT { get; set; }
        double LeaderT { get; set; }
        bool RitualFinished { get; set; }
        bool RitualFrozen { get; set; }
        DateTime RitualLastTickUtc { get; set; }
        ProfileMatch RitualMatch { get; set; }
        BodyMeasures? RitualMeasures { get; set; }
        bool RitualDemo { get; }
        bool RitualDemoStand { get; }
        string? RemeasureProfileId { get; set; }
        double FloorYm { get; }
        double RitualFacingRad { get; set; }
        DanceLab.Core.Scene.Vec3? RitualRootPos { get; set; }
        RitualTracker[] DuoRitual { get; }
        RitualState[] DuoRitualState { get; }
        ProfileMatch[] DuoRitualMatch { get; }
        bool[] DuoRitualFinished { get; }
        UserProfile?[] DuoSlotProfiles { get; }
        bool[] DuoSoloAsked { get; }
        int? DuoSlotChoosing { get; set; }
        int? DuoSlotCreating { get; set; }
        bool DuoConfirmDeclined { get; set; }
        bool DuoLoginDemo { get; }
        int? DuoDemoRightBodyId { get; set; }
        Action<string>? SaySink { get; }
        int LoginDemoPeople { get; }
        System.Windows.Controls.DockPanel PlayRoot { get; }
        RitualLeader RitualLeader { get; }
        int DuoDemoLeftId { get; }
        int DuoDemoRightId { get; }
        ProfileMatch DemoDuoMatch(int side);
        void EnterDuo();
        string DuoHeaderText();
        void FillDemoPlayer(int index, PlayerSide side, UserProfile? profile);
        void ApplyKnownBuilds();
        int? PlayerId { get; }
    }
}
