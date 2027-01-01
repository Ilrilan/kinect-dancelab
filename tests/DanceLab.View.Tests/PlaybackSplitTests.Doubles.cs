// T111f8sl10: общие двойники тестов вынесенных типов AttemptPlayback (AttemptFinalizer, CarrierOps,
// PrepareCountdown, PlayEntries): записывающий владелец IPlaybackOwner, часы трека IAttemptClock
// и счётчик обратных вызовов. По образцу AttemptPlaybackTests.Helpers (RecordingOwner, StubClock):
// факты без окна, в STA-потоке (StaRunner), носители — настоящие MediaElement без источника.

using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающий владелец (IPlaybackOwner): читаемые флаги и вызовы тел вынесенных типов.
    /// С T112s-b11 владелец же служит IHistoryActions: историю AttemptFinalizer пишет напрямую,
    /// вызовы видны через AppendAttemptsArgs и Calls.</summary>
    internal sealed class SplitOwner : IPlaybackOwner, IHistoryActions
    {
        public List<string> Calls = new List<string>();
        public (bool Done, double Sec)? EndPreviewArgs, AppendAttemptsArgs;
        public bool GuardReset;
        public bool MediaOk { get; set; }
        public bool Media2Ok { get; set; }
        public bool VideoOk { get; set; } = true;
        public bool MusicEnded { get; set; }
        public bool SpeedSoundOpened { get; set; }
        public double SpeedFactor { get; set; } = 1.0;
        public double SpeedSoundStep { get; set; } = 1.0;
        public int ViewCount { get; set; } = 1;
        public double StopPoseStartClock { get; set; }
        public double Seconds { get; set; }
        // T112s-c10a: операции IRestartClockGuardOps вместо снятого set-члена: Clear писал MinValue, Arm — now
        public void ClearRestartClockGuard() { GuardReset = true; }
        public void ArmRestartClockGuard(DateTime nowUtc) { GuardReset = false; }
        public string? SpeedSoundFile { get; set; }
        public UiMode UiMode { get; set; } = UiMode.Debug;
        public string MenuHintText { get; } = "подсказка владельца";
        public SplitTailClock TailClock { get; } = new SplitTailClock();
        public IAttemptClock MusicTailClock => TailClock;
        public string Pos() => "pos";
        public double ClockSeconds() => Seconds;
        public void EndPreview(bool done, double sec) { EndPreviewArgs = (done, sec); Calls.Add("EndPreview"); }
        public void AppendAttemptsForAll(bool done, double sec) { AppendAttemptsArgs = (done, sec); Calls.Add("AppendAttemptsForAll"); }
        public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);
        public void RestartFromZeroCore(bool viaStartGate = false) { } // в фактах не зовётся: ветки рестарта закрыты охранами
        public void RestartFromZeroByEffect(string fromStep) => Calls.Add("RestartFromZeroByEffect");
        public void ClosePauseCameraScreensCore() => Calls.Add("ClosePauseCameraScreensCore");
        public void ShowFinalOverlayByMode() => Calls.Add("ShowFinalOverlayByMode");
        // --- IHistoryActions (T112s-b11): факты читают только AppendAttemptsForAll, прочее пусто ---
        public void EnsureHistory() { }
        public void DeleteHistoryFile(string profileId) { }
        public void AppendPreviewAttempt(AttemptRecord attempt) { }
        public string HistoryPath(string profileId) => "history";
        public void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title) { style = ""; level = ""; typeNo = ""; title = ""; }
    }

    /// <summary>Заглушка часов трека (IAttemptClock): факты не ведут музыку, хранят запись скорости.</summary>
    internal sealed class SplitTailClock : IAttemptClock
    {
        public double LastRate = -1;
        public void SetRate(double rate) => LastRate = rate;
        public void Restart() { }
    }

    /// <summary>Счётчик обратных вызовов (кнопка, меню, подготовка продолжения): замыкание из STA-потока.</summary>
    internal sealed class SplitCalls
    {
        public int UpdateButton;
        public int OpenMenu;
        public int CloseMenu;
        public int ResumePrep;
    }
}
