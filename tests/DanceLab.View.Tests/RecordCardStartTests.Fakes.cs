// RecordCardStartTests.Fakes.cs — заглушки для тестов сущностей «старт попытки» и «чтение
// записи» (T111f8sl3): записывающие заглушки окна (IRecordCardHost), вида карточки
// (IRecordCardView), команд хода, истории, входа и часов. Окно не создаётся; элементы WPF
// требуют STA (StaRunner, как в RecordCardFeatureTests.Helpers.cs).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.View;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    /// <summary>Заглушка часов (StopwatchLike остаётся в окне), T111f8sl3.</summary>
    internal sealed class SplitClock : IRecordCardClock
    {
        public readonly List<string> Log = new List<string>();
        public void Restart() { Log.Add("Restart"); }
        public void SetRate(double rate) { Log.Add("SetRate " + rate.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)); }
    }

    /// <summary>Записывающая заглушка команд хода танца, T111f8sl3.</summary>
    internal sealed class SplitAttempt : IAttemptActions
    {
        public readonly List<string> Log = new List<string>();
        // --- состояние попытки (T112a4-a): чтения — поля заглушки, операции пишут в журнал ---
        public bool AttemptOpenValue;
        public AttemptScore? LastScoreValue { get; set; }
        public double CoverageSumValue { get; set; }
        public int CoverageCountValue { get; set; }
        public CanonicalTrack? SetAttemptTrackValue;

        public bool AttemptOpen => AttemptOpenValue;
        public AttemptScore? LastScore => LastScoreValue;
        public double CoverageSum => CoverageSumValue;
        public int CoverageCount => CoverageCountValue;
        public void CloseAttempt() { AttemptOpenValue = false; Log.Add("CloseAttempt"); }
        public void ResetAttemptState() => Log.Add("ResetAttemptState");
        public GhostLengths SetAttemptTrack(CanonicalTrack track) { SetAttemptTrackValue = track; Log.Add("SetAttemptTrack"); return GhostLengths.FromLeg(track.LegLengthM); }

        public bool CarrierHalted => PausedState;
        public bool PausedState;
        public void Hold() { PausedState = true; Log.Add("Hold"); }
        public void ResetForNewRecord() { PausedState = false; Log.Add("ResetForNewRecord"); }
        public void LeaveToPreGame() { Log.Add("LeaveToPreGame"); }
        public void BeginPreview() { Log.Add("BeginPreview"); }
        public void PreviewEnded() { Log.Add("PreviewEnded"); }
        public void ResumeOrHold(bool resume) { PausedState = !resume; Log.Add("ResumeOrHold " + resume); }
        public bool HoldAtZero(bool previewScreenOpen) { Log.Add("HoldAtZero " + previewScreenOpen); return true; }
        public bool ApplyStepToCarrier() { Log.Add("ApplyStepToCarrier"); return PausedState; }
        public void UpdatePlayButton() { Log.Add("UpdatePlayButton"); }
        public void StartAttempt() { Log.Add("StartAttempt"); }
        public void HideFinalOverlay() { Log.Add("HideFinalOverlay"); }
        public void RecomputeStopPoseIntervals() { Log.Add("RecomputeStopPoseIntervals"); }
        public IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals => Array.Empty<(double FromSec, double ToSec)>();
        public void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) { }
        public void RestartFromZero() { Log.Add("RestartFromZero"); }
        public void ClosePauseCameraScreens() { Log.Add("ClosePauseCameraScreens"); }
        public void ResetBodyCalibration() { Log.Add("ResetBodyCalibration"); }
    }

    /// <summary>Записывающая заглушка фичи истории, T111f8sl3.</summary>
    internal sealed class SplitHistory : IHistoryActions
    {
        public readonly List<string> Log = new List<string>();
        public void EnsureHistory() { Log.Add("EnsureHistory"); }
        public void DeleteHistoryFile(string profileId) { Log.Add("DeleteHistoryFile " + profileId); }
        public void AppendAttemptsForAll(bool done, double sec) { Log.Add("AppendAttemptsForAll " + done); }
        public string HistoryPath(string profileId) { Log.Add("HistoryPath " + profileId); return "history-" + profileId + ".tsv"; }
        public void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title)
        { style = "LO"; level = "basic"; typeNo = "5"; title = "title"; }
        public void AppendPreviewAttempt(AttemptRecord attempt) { }
    }

    /// <summary>Записывающая заглушка фичи входа, T111f8sl3.</summary>
    internal sealed class SplitLogin : ILoginActions
    {
        public readonly List<string> Log = new List<string>();
        public void UpdateDuoLoginPanel() { Log.Add("UpdateDuoLoginPanel"); }
        public BodyMeasures? LoginMeasures() { return null; }
        public double ProfileLegM() { return 0.9; }
        public void ShowPreGame(bool on) { Log.Add("ShowPreGame " + on); }
    }

    /// <summary>Записывающая заглушка вида карточки (PreGameChrome), T111f8sl3: строка
    /// состояния — операция ShowStatus, текст и подсказка записываются (T112s-c8a).</summary>
    internal sealed class SplitView : IRecordCardView
    {
        public readonly List<string> Log = new List<string>();
        public string? StatusTextValue;
        public string? StatusToolTipValue;
        public void SetRecord(RecordEntry entry) { Log.Add("SetRecord " + entry.Seq); }
        public void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current) { Log.Add("SetTakes " + takes.Count); }
        public void Show(PreGameScreen screen, string? remeasureProfileId = null) { Log.Add("Show " + screen); }
        public void SetSpeed(double speed) { Log.Add("SetSpeed " + speed.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)); }
        public void ShowStatus(string text, string toolTip)
        {
            StatusTextValue = text;
            StatusToolTipValue = toolTip;
            Log.Add("ShowStatus");
        }
    }

    /// <summary>Заглушка игрока пары (PlayerRun остаётся в окне), T111f8sl3.</summary>
    internal sealed class SplitDuoRun : IRecordCardDuoRun
    {
        public string? ProfileId;
        string? IRecordCardDuoRun.ProfileId => ProfileId;
        bool IRecordCardDuoRun.AttemptOpen { get; set; }
        AttemptScore? IRecordCardDuoRun.LastScore => null;
        double IRecordCardDuoRun.CoverageSum => 0;
        int IRecordCardDuoRun.CoverageCount => 0;
    }
}
