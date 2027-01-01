// T112a5-c (specs/player/arch-critic-t109-change.md, секция T112a5): поверхность входа
// по потребителю LoginEntryStep — состав по facts-t112a5-login-host.md, вопрос 5.

using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность входа потребителя LoginEntryStep (T112a5-c, вход, смена режима
    /// и тик входа): ступень и экраны входа, ритуал и места вдвоём, сложения по профилям;
    /// тик входа пишет счётчики и выбор места.</summary>
    internal interface ILoginEntryStepHost
    {
        Stage Stage { get; set; }
        PlayerSession? Session { get; }
        UiMode UiMode { get; }
        PlayerSlots LoginSlots { get; set; }
        RitualTracker Ritual { get; }
        RitualState LastRitualState { get; set; }
        double RitualT { get; set; }
        double LeaderT { get; set; }
        bool RitualFinished { get; set; }
        bool RitualFrozen { get; set; }
        DateTime RitualLastTickUtc { get; set; }
        ProfileMatch RitualMatch { get; set; }
        BodyMeasures? RitualMeasures { get; set; }
        bool RitualDemo { get; }
        string? RemeasureProfileId { get; }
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
        int LoginDemoPeople { get; }
        /// <summary>Показать или скрыть корень игры (T112s-c8): операция вида вместо члена
        /// DockPanel; элемент остаётся у окна.</summary>
        void ShowGameRoot(bool on);
        RitualLeader RitualLeader { get; }
        void ApplyKnownBuilds();
    }
}
