// T111f8x2 (T111f8, specs/player/trial-architecture.md): записывающая заглушка владельца
// IRestartOwner для безоконных фактов AttemptRestart — по строке на член контракта.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using PlayerTrial;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающий владелец (IRestartOwner, T111f8x2): читаемые флаги и вызовы тел
    /// AttemptRestart; SoloBody — StubAttemptBody, FallbackClock — счётные часы,
    /// RestartDiagClock — настоящий Stopwatch.</summary>
    internal sealed class RecordingRestartOwner : IRestartOwner
    {
        public List<string> Calls = new List<string>(); public List<string> Steps = new List<string>();
        public (bool Done, double Sec)? AppendAttemptsArgs;
        public bool MediaOk { get; set; } public bool Media2Ok { get; set; } public bool VideoOk { get; set; }
        public bool MusicEnded { get; set; } public bool SpeedSoundOpened { get; set; }
        public int ViewCount { get; set; } = 1; public double Seconds { get; set; }
        public int MediaGeneration { get; set; } public string? CurrentMusicFile { get; set; }
        public string? SpeedSoundFile { get; set; } public double SpeedSoundStep { get; } = 1.0;
        public DateTime SpeedSoundAppliedUtc { set { } } public string? SpeedSoundPendingSource { set { } }
        public DateTime RestartClockGuardUtc { set { } } public DateTime RestartClockStartUtc { set { } }
        public int RestartClockFixes { set { } }
        public Stopwatch RestartDiagClock { get; } = new Stopwatch();
        public int RestartDiagRun { get; set; }
        public List<string> RestartDiagLines { get; } = new List<string>();
        public UiMode UiMode { get; set; } = UiMode.Debug;
        public int CountdownIndex { get; set; }
        public CanonicalTrack? Track { get; set; }
        public string Seq { get; } = "seq";
        public string? Regress { get; set; }
        public TrialParams TrialParams { get; } = new TrialParams();
        public bool StartGateWantedValue { get; set; } // имя с Value: в контракте есть метод StartGateWanted()
        public CountingClock Clock { get; } = new CountingClock();
        public IAttemptBody SoloBody { get; } = new StubAttemptBody();
        public IAttemptClock FallbackClock => Clock;
        public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);
        public void SetStatus(string text) => Calls.Add("SetStatus " + text);
        public string AttemptPlayersText() => "игроки"; public void HideFinalOverlayCore() => Calls.Add("HideFinalOverlayCore");
        public void SetPauseMenuCore(bool open) => Calls.Add("SetPauseMenuCore " + open);
        public void ClosePauseCameraScreensCore() => Calls.Add("ClosePauseCameraScreensCore");
        public void UpdatePlayButton() => Calls.Add("UpdatePlayButton");
        public void StepTo(string step) { Steps.Add(step); Calls.Add("StepTo " + step); }
        public void StepByFlags(PlayFlags flags) => Calls.Add("StepByFlags");
        public bool StartGateWanted() => StartGateWantedValue;
        public void ResumeAfterPrepareCountdown() => Calls.Add("ResumeAfterPrepareCountdown");
        public void AppendAttemptsForAll(bool done, double sec) { AppendAttemptsArgs = (done, sec); Calls.Add("AppendAttemptsForAll"); }
        public void ResetStopPoseTrackers() => Calls.Add("ResetStopPoseTrackers");
        public void ResetStartGateHold() => Calls.Add("ResetStartGateHold");
        public bool DuoAttemptOn() => false;
        public void StartDuoAttempt() => Calls.Add("StartDuoAttempt");
        public double ClockSeconds() => Seconds;
    }

    /// <summary>Часы резерва с подсчётом перезапусков (IAttemptClock): факт «Сначала» без носителя
    /// считает Restart часы резерва, общий StubAttemptClock вызовы не запоминает.</summary>
    internal sealed class CountingClock : IAttemptClock
    {
        public int Restarts;
        public void SetRate(double rate) { } public void Restart() => Restarts++;
    }
}
