// Attempt/PlayState.cs — держатель состояния хода на ступени Play (T111f8t,
// specs/player/trial-architecture.md, задача T111f8, строка T111f8t–T111f8x): восемь
// флагов хода и четыре поля показа, вынесенные из Features/AttemptFeature.cs. Фича
// читает и пишет их через закрытые свойства-пересылки с прежними именами — тела
// методов фичи не менялись. По этапу T111f3c2 (specs/player/trial-play-states.md)
// флаги станут производными от шага автомата, и переписываться будет один этот класс.
using System;

namespace PlayerTrial
{
    /// <summary>Состояние хода на ступени Play: восемь флагов хода (Paused, PreviewMode,
    /// ResumeCountdown, StopPoseRollback, StartGate, CountdownRemaining, FinalShown,
    /// PauseMenuOpen) и четыре поля показа (FinalDurationSec, LastUserSeen, LivePose01,
    /// LivePoseValid). Начальные значения — как у прежних полей фичи (false, 0, null).</summary>
    internal sealed class PlayState
    {
        public bool Paused { get; set; }
        public bool PreviewMode { get; set; }
        public bool ResumeCountdown { get; set; }
        public bool StopPoseRollback { get; set; }
        public bool StartGate { get; set; }
        public int CountdownRemaining { get; set; }
        public bool FinalShown { get; set; }
        public bool PauseMenuOpen { get; set; }
        public double FinalDurationSec { get; set; }
        public DateTime? LastUserSeen { get; set; }
        public double LivePose01 { get; set; }
        public bool LivePoseValid { get; set; }

        /// <summary>Часы трека на начало позы остановки (HoldStartTrackSec сработавшего трекера);
        /// ходовое состояние попытки (T111f8ab: прежде было поле окна).</summary>
        public double StopPoseStartClock { get; set; }
    }
}
