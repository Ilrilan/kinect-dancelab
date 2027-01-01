// T111f8x2 (T111f8, specs/player/architecture.md): записывающая заглушка владельца
// IRestartOwner для безоконных фактов AttemptRestart — по строке на член контракта.
// T112s-b11: владелец же служит IHistoryActions и IRecordCardActions — историю и статус
// попытка пишет напрямую, вызовы видны через AppendAttemptsArgs и Calls.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающий владелец (IRestartOwner, T111f8x2): читаемые флаги и вызовы тел
    /// AttemptRestart; SoloBody — StubAttemptBody, FallbackClock — счётные часы,
    /// RestartDiagClock — настоящий Stopwatch.</summary>
    internal sealed class RecordingRestartOwner : IRestartOwner, IHistoryActions, IRecordCardActions
    {
        public List<string> Calls = new List<string>();
        public (bool Done, double Sec)? AppendAttemptsArgs;
        public bool MediaOk { get; set; } public bool Media2Ok { get; set; } public bool VideoOk { get; set; }
        public bool MusicEnded { get; set; } public bool SpeedSoundOpened { get; set; }
        public int ViewCount { get; set; } = 1; public double Seconds { get; set; }
        public int MediaGeneration { get; set; } public string? CurrentMusicFile { get; set; }
        public string? SpeedSoundFile { get; set; } public double SpeedSoundStep { get; } = 1.0;
        public DateTime SpeedSoundAppliedUtcValue; public string? SpeedSoundPendingSourceValue; // значения пишутся для тестов часов (T112s-a9)
        public DateTime RestartClockGuardUtcValue; public DateTime RestartClockStartUtcValue; public int RestartClockFixesValue;
        // T112s-c10a: операции владельца IRestartStateOps вместо снятых set-членов: те же записи значений
        public void ClearRestartClockGuard() { RestartClockGuardUtcValue = DateTime.MinValue; }
        public void ArmRestartClockGuard(DateTime nowUtc) { RestartClockGuardUtcValue = nowUtc; }
        public void ResetRestartClock() { RestartClockStartUtcValue = DateTime.MinValue; RestartClockFixesValue = 0; }
        public void ResetSpeedSoundForRestart(DateTime nowUtc, string? pendingSource) { SpeedSoundOpened = false; SpeedSoundAppliedUtcValue = nowUtc; SpeedSoundPendingSourceValue = pendingSource; }
        public void NextMediaGeneration() { MediaGeneration++; }
        public void ClearMusicEnded() { MusicEnded = false; }
        public void NextRestartDiagRun() { RestartDiagRun++; }
        public Stopwatch RestartDiagClock { get; } = new Stopwatch();
        public int RestartDiagRun { get; set; }
        public List<string> RestartDiagLines { get; } = new List<string>();
        public UiMode UiMode { get; set; } = UiMode.Debug;
        public int CountdownIndex { get; set; }
        public CanonicalTrack? Track { get; set; }
        public string Seq { get; } = "seq";
        public string? Regress { get; set; }
        public bool StartGateWantedValue { get; set; } // имя с Value: в контракте есть метод StartGateWanted()
        public CountingClock Clock { get; } = new CountingClock();
        public IAttemptBody SoloBody { get; } = new StubAttemptBody();
        public IAttemptClock FallbackClock => Clock;
        // --- состояние попытки (T112a4-a2): тело сброса не повторяем, его пишет продукт
        // (AttemptOwnerHost.ResetScoreFields); заглушка пишет вызов с флагом в журнал,
        // как соседние записи; сбрасываемые поля тесты после рестарта не читают ---
        public void ResetScoreFields(bool closeAttempt) => Calls.Add("ResetScoreFields(" + (closeAttempt ? "true" : "false") + ")");
        public void SetTrackScorer(CanonicalTrack? track) { if (track != null) { SoloBody.Scorer = new AttemptScorer(track, new ScoringParams()); } }
        public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);
        public void SetStatus(string text) => Calls.Add("SetStatus " + text); // IRecordCardActions (T112s-b11)
        public string AttemptPlayersText() => "игроки"; public void HideFinalOverlayCore() => Calls.Add("HideFinalOverlayCore");
        public void SetPauseMenuCore(bool open) => Calls.Add("SetPauseMenuCore " + open);
        public void ClosePauseCameraScreensCore() => Calls.Add("ClosePauseCameraScreensCore");
        public void UpdatePlayButton() => Calls.Add("UpdatePlayButton");
        public bool StartGateWanted() => StartGateWantedValue;
        public void AppendAttemptsForAll(bool done, double sec) { AppendAttemptsArgs = (done, sec); Calls.Add("AppendAttemptsForAll"); } // IHistoryActions (T112s-b11)
        public void ResetStopPoseTrackers() => Calls.Add("ResetStopPoseTrackers");
        public void ResetStartGateHold() => Calls.Add("ResetStartGateHold");
        public bool DuoAttemptOn() => false;
        public void StartDuoAttempt() => Calls.Add("StartDuoAttempt");
        public double StopPoseStartClock { get; set; } // слой носителя (T112s-b9): факты AttemptRestart его не зовут
        public string Pos() => "pos";
        public double ClockSeconds() => Seconds;
        // --- IHistoryActions и IRecordCardActions (T112s-b11): факты читают AppendAttemptsForAll
        // и SetStatus выше, прочее пусто ---
        public void EnsureHistory() { }
        public void DeleteHistoryFile(string profileId) { }
        public string HistoryPath(string profileId) => "history";
        public void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title) { style = ""; level = ""; typeNo = ""; title = ""; }
        public void AppendPreviewAttempt(AttemptRecord attempt) { }
        public void BackToLibrary() { }
        public RecordEntry? TitleEntry(string seq) => null;
    }

    /// <summary>Часы резерва с подсчётом перезапусков (IAttemptClock): факт «Сначала» без носителя
    /// считает Restart часы резерва, общий StubAttemptClock вызовы не запоминает.</summary>
    internal sealed class CountingClock : IAttemptClock
    {
        public int Restarts;
        public void SetRate(double rate) { } public void Restart() => Restarts++;
    }
}
