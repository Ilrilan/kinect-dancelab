// T112a5-c (specs/player/arch-critic-t109-change.md, секция T112a5): поверхность входа
// по потребителю LoginSoloStep — состав по facts-t112a5-login-host.md, вопрос 5.

using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность входа потребителя LoginSoloStep (T112a5-c, шаг счёта соло):
    /// ритуал «три счёта», узнавание профиля и подсказки; счётчики ритуала шаг пишет.</summary>
    internal interface ILoginSoloStepHost
    {
        PlayerSession? Session { get; }
        ProfileStoreState Profiles { get; }
        RitualTracker Ritual { get; }
        RitualState LastRitualState { get; set; }
        double RitualT { get; set; }
        double LeaderT { get; set; }
        bool RitualFinished { get; set; }
        ProfileMatch RitualMatch { get; set; }
        BodyMeasures? RitualMeasures { get; set; }
        bool RitualDemo { get; }
        bool RitualDemoStand { get; }
        string? RemeasureProfileId { get; }
        double FloorYm { get; }
        double RitualFacingRad { get; set; }
        DanceLab.Core.Scene.Vec3? RitualRootPos { get; set; }
        Action<string>? SaySink { get; }
        int LoginDemoPeople { get; }
        RitualLeader RitualLeader { get; }
        int? PlayerId { get; }
    }
}
