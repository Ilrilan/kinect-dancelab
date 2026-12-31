// T112a5-c (specs/player/arch-critic-t109-change.md, секция T112a5): поверхность входа
// по потребителю LoginDuoStep — состав по facts-t112a5-login-host.md, вопрос 5.

using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность входа потребителя LoginDuoStep (T112a5-c, шаг счёта и панель
    /// вдвоём): тела кадра мест и панель входа вдвоём; счёт мест шаг пишет через часы
    /// ритуала.</summary>
    internal interface ILoginDuoStepHost
    {
        PlayerSession? Session { get; }
        ProfileStoreState Profiles { get; }
        PlayerSlots LoginSlots { get; }
        double RitualT { get; set; }
        double LeaderT { get; set; }
        bool RitualDemo { get; }
        bool RitualDemoStand { get; }
        double FloorYm { get; }
        RitualTracker[] DuoRitual { get; }
        RitualState[] DuoRitualState { get; }
        ProfileMatch[] DuoRitualMatch { get; }
        bool[] DuoRitualFinished { get; }
        UserProfile?[] DuoSlotProfiles { get; }
        bool[] DuoSoloAsked { get; }
        Action<string>? SaySink { get; }
        RitualLeader RitualLeader { get; }
        int DuoDemoLeftId { get; }
        int DuoDemoRightId { get; }
        ProfileMatch DemoDuoMatch(int side);
    }
}
