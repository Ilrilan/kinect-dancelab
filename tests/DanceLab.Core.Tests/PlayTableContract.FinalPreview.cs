namespace DanceLab.Core.Tests
{
internal static partial class PlayTableContract
    {

        /// <summary>Строки итогов и показа: Final, Preview.</summary>
        private static readonly string[] FinalPreview =
        {
            "Final | Retry | [GateWanted] StartHeld -> WaitStartPose",
            "Final | Retry | Start -> Countdown",
            "Final | Start | [GateWanted] StartHeld -> WaitStartPose",
            "Final | Start | Start -> Countdown",
            "Final | ToTracks | LeaveFinal -> PreGame.Menu",
            "Final | Restart | [GateWanted] RestartHeld -> WaitStartPose",
            "Final | Restart | [CountdownRunning] RestartCountdown -> Countdown",
            "Final | Restart | Restart -> Playing",
            "Final | Press:PlayPause | [CarrierMoving] Pause -> Final",
            "Final | Press:PlayPause | [CarrierAtEnd] RestartFromEnd -> Playing",
            "Final | Press:PlayPause | [CarrierOpen] Resume -> Final",
            "Preview | PlaybackEnded | PreviewEndByCarrier -> PreGame.PreviewDone",
            "Preview | StopPoseFired | PreviewEndByPose -> PreGame.PreviewDone",
            "Preview | Press:StopPreview | PreviewEnd -> PreGame.PreviewDone",
            "Preview | ToTracks | LeaveAttempt -> PreGame.Menu",
            "Preview | Start | [GateWanted] StartHeld -> Preview",
            "Preview | Start | Start -> Preview",
            "Preview | CountdownTick | [CountdownNotLastTick] CountdownTickStep -> Preview",
            "Preview | CountdownTick | PreviewCountdownEnd -> Preview",
            "Preview | Press:Speed:<значение> | Speed: -> Preview", // T111f11a
        };
    }
}
