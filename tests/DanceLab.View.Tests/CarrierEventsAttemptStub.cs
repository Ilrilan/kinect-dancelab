// T112a1-a: заглушка IAttemptActions с журналом вызовов для тестов CarrierEvents. После снятия
// трёх проходных операций с ICarrierEventsHost обработчик CarrierEvents зовёт операции попытки
// отложенно (Func<IAttemptActions>); их вызовы и возвращаемые значения проверяет эта заглушка.
// Существующие заглушки не подходят: StubMediaAttempt связан со StubMediaHost,
// ProfilesAttemptStub закрыт внутри другого класса (ProfilesFeatureTests.Helpers.cs).

using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка фичи хода танца: журнал вызовов операций, возвращаемые
    /// значения операций носителя задают тесты (ветки restore и hold обработчика MediaOpened).</summary>
    internal sealed class StubCarrierAttempt : IAttemptActions
    {
        public List<string> Calls { get; } = new List<string>();

        // возвращаемые значения операций носителя: ветка hold обработчика MediaOpened (T112w-d, T112w-d2)
        public bool HoldAtZeroReturnValue;
        public bool ApplyStepToCarrierReturnValue;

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
        public void CloseAttempt() { AttemptOpenValue = false; Calls.Add("CloseAttempt"); }
        public void ResetAttemptState() => Calls.Add("ResetAttemptState");
        public GhostLengths SetAttemptTrack(CanonicalTrack track) { SetAttemptTrackValue = track; Calls.Add("SetAttemptTrack"); return GhostLengths.FromLeg(track.LegLengthM); }

        public bool CarrierHalted => false;
        public void Hold() => Calls.Add("Hold");
        public void ResetForNewRecord() => Calls.Add("ResetForNewRecord");
        public void LeaveToPreGame() => Calls.Add("LeaveToPreGame");
        public void BeginPreview() => Calls.Add("BeginPreview");
        public void PreviewEnded() => Calls.Add("PreviewEnded");
        public void ResumeOrHold(bool resume) => Calls.Add("ResumeOrHold " + resume);
        public bool HoldAtZero(bool previewScreenOpen) { Calls.Add("HoldAtZero " + previewScreenOpen); return HoldAtZeroReturnValue; }
        public bool ApplyStepToCarrier() { Calls.Add("ApplyStepToCarrier"); return ApplyStepToCarrierReturnValue; }
        public void UpdatePlayButton() => Calls.Add("UpdatePlayButton");
        public void StartAttempt() => Calls.Add("StartAttempt");
        public void HideFinalOverlay() => Calls.Add("HideFinalOverlay");
        public void RecomputeStopPoseIntervals() => Calls.Add("RecomputeStopPoseIntervals");
        public IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals => Array.Empty<(double FromSec, double ToSec)>();
        public void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) { }
        public void RestartFromZero() => Calls.Add("RestartFromZero");
        public void ClosePauseCameraScreens() => Calls.Add("ClosePauseCameraScreens");
        public void ResetBodyCalibration() => Calls.Add("ResetBodyCalibration");
    }
}
