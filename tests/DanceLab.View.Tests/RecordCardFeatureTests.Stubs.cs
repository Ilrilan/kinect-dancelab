// Заглушки файла RecordCardFeatureTests.cs (разборка T111f8u21): вложенные классы-заглушки
// фичи «карточка записи» — сценарий исходного файла см. в шапке RecordCardFeatureTests.Helpers.cs.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Core.Flow;
using DanceLab.View;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    public partial class RecordCardFeatureTests
    {
        /// <summary>Записывающая заглушка вида карточки (PreGameChrome): строка состояния —
        /// операция ShowStatus, текст и подсказка записываются (T112s-c8a).</summary>
        private sealed class StubView : IRecordCardView
        {
            public readonly List<string> Log = new List<string>();
            public RecordEntry? LastRecord;
            public IReadOnlyList<RecordEntry>? LastTakes;
            public string? StatusTextValue;
            public string? StatusToolTipValue;

            public void SetRecord(RecordEntry entry) { LastRecord = entry; Log.Add("SetRecord " + entry.Seq); }
            public void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current) { LastTakes = takes; Log.Add("SetTakes " + takes.Count); }
            public void Show(PreGameScreen screen, string? remeasureProfileId = null) { Log.Add("Show " + screen); }
            public void SetSpeed(double speed) { Log.Add("SetSpeed " + speed.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)); }
            public void ShowStatus(string text, string toolTip)
            {
                StatusTextValue = text;
                StatusToolTipValue = toolTip;
                Log.Add("ShowStatus");
            }
        }

        /// <summary>Записывающая заглушка игрового вида (GameChrome).</summary>
        private sealed class StubGameView : IRecordCardGameView
        {
            public readonly List<string> Log = new List<string>();

            public void SetTrack(string title) { Log.Add("SetTrack " + title); }
            public void SetPreview(bool on) { Log.Add("SetPreview " + on); }
            public void SetSpeed(double speed) { Log.Add("SetSpeed " + speed.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)); }
            public void HideAllOverlays() { Log.Add("HideAllOverlays"); }
            public void SetGhostUser(DanceLab.Core.Canonical.CanonicalFrame? frame, double[]? deviationRad) { Log.Add("SetGhostUser"); } // канал фичи попытки (S135)
        }

        /// <summary>Заглушка часов (StopwatchLike остаётся в окне).</summary>
        private sealed class StubClock : IRecordCardClock
        {
            public readonly List<string> Log = new List<string>();
            public void Restart() { Log.Add("Restart"); }
            public void SetRate(double rate) { Log.Add("SetRate " + rate.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)); }
        }

        /// <summary>Записывающая заглушка команд хода танца (T111f3-lite): фича зовёт команды,
        /// заглушка пишет факт и ведёт признак паузы, как владелец; общий журнал с заглушкой окна —
        /// для проверки порядка «история, затем команда».</summary>
        private sealed class StubAttempt : IAttemptActions
        {
            public readonly List<string> Log = new List<string>();
            private readonly List<string>? shared;

            public StubAttempt(List<string>? shared = null) => this.shared = shared;

            private void Note(string entry)
            {
                Log.Add(entry);
                shared?.Add("attempt:" + entry);
            }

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
            public void CloseAttempt() { AttemptOpenValue = false; Note("CloseAttempt"); }
            public void ResetAttemptState() => Note("ResetAttemptState");
            public GhostLengths SetAttemptTrack(CanonicalTrack track) { SetAttemptTrackValue = track; Note("SetAttemptTrack"); return GhostLengths.FromLeg(track.LegLengthM); }

            public bool CarrierHalted => PausedState;
            public bool PausedState;
            public void Hold() { PausedState = true; Note("Hold"); }
            public void ResetForNewRecord() { PausedState = false; Note("ResetForNewRecord"); }
            public void LeaveToPreGame() { Note("LeaveToPreGame"); }
            public void BeginPreview() { Note("BeginPreview"); }
            public void PreviewEnded() { Note("PreviewEnded"); }
            public void ResumeOrHold(bool resume) { PausedState = !resume; Note("ResumeOrHold " + resume); }
            public bool HoldAtZero(bool previewScreenOpen) { Note("HoldAtZero " + previewScreenOpen); return true; }
            public bool ApplyStepToCarrier() { Note("ApplyStepToCarrier"); return PausedState; }
            public void UpdatePlayButton() { Note("UpdatePlayButton"); }
            public void StartAttempt() { Note("StartAttempt"); }
            public void HideFinalOverlay() { Note("HideFinalOverlay"); }
            public void RecomputeStopPoseIntervals() { Note("RecomputeStopPoseIntervals"); }
            public IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals => Array.Empty<(double FromSec, double ToSec)>(); // T111f8c
            public void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) { }
            public void RestartFromZero() { Note("RestartFromZero"); }
            public void ClosePauseCameraScreens() { Note("ClosePauseCameraScreens"); }
            public void ResetBodyCalibration() { Note("ResetBodyCalibration"); }
        }

        /// <summary>Записывающая заглушка фичи носителей (правило 9, T111f5b3-2): карточка зовёт
        /// музыку и звук скорости на прежнем месте. Сброс носителей (T112s-c3) эмулирует эффекты
        /// операции владельца, как SplitMedia: флаги носителей сбрасываются, второй элемент
        /// закрывается (без эмуляции MediaOk оставался бы true и ветки носителей карточки
        /// шли бы не по продукту).</summary>
        private sealed class StubMedia : IMediaActions
        {
            public readonly List<string> Log = new List<string>();
            public StubHost? Host; // каркас подключает заглушку окна: сброс носителей пишет её состояние (T112s-c3)
            public string Pos() { Log.Add("Pos"); return "0.000"; }
            public void EndPreview(bool done, double sec) { Log.Add("EndPreview " + done); }
            public void ApplyVideoLayout() { Log.Add("ApplyVideoLayout"); }
            public Task EnsureMusicOpenedAsync(int generation, string musicPath) { Log.Add("EnsureMusicOpenedAsync " + generation); return Task.CompletedTask; }
            public void ApplySpeedSound() { Log.Add("ApplySpeedSound"); }
            public string? FindVideo(string? fileName) { Log.Add("FindVideo " + (fileName ?? "null")); return null; }
            public string? FindMusic(string seq) { Log.Add("FindMusic " + seq); return null; }
            public string? MusicFromCatalog(string seq) { Log.Add("MusicFromCatalog " + seq); return null; }
            public void ResetForNewRecord()
            {
                Log.Add("ResetForNewRecord"); // сброс носителей одной операцией владельца (T112s-c3)
                Log.Add("RemoveSpeedSound"); // внутри операции: запись сменилась, второй элемент закрыт (T106b)
                if (Host == null) { return; }

                Host.Media2OkValue = false;
                Host.Media2Value.Stop();
                Host.Media2Value.Close();
                Host.MediaOkValue = false;
                Host.VideoOkValue = false;
                Host.MusicEndedValue = false;
                Host.CurrentMusicFileValue = null;
                Host.MediaGenerationValue++;
            }
        }

        /// <summary>Записывающая заглушка фичи истории (правило 9, T111f5b3-2): карточка читает
        /// историю и пишет попытки на прежнем месте.</summary>
        private sealed class StubHistory : IHistoryActions
        {
            public readonly List<string> Log = new List<string>();
            private readonly List<string>? shared;

            public StubHistory(List<string>? shared = null) => this.shared = shared;

            private void Note(string entry)
            {
                Log.Add(entry);
                shared?.Add("history:" + entry);
            }

            public void EnsureHistory() { Note("EnsureHistory"); }
            public void DeleteHistoryFile(string profileId) { Note("DeleteHistoryFile " + profileId); }
            public void AppendAttemptsForAll(bool done, double sec) { Note("AppendAttemptsForAll " + done + " " + sec.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)); }
            public string HistoryPath(string profileId) { Note("HistoryPath " + profileId); return "history-" + profileId + ".tsv"; }
            public void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title)
            { style = "LO"; level = "basic"; typeNo = "5"; title = "title"; Note("CatalogHistoryFields"); }
            public void AppendPreviewAttempt(AttemptRecord attempt) { }
        }

        /// <summary>Записывающая заглушка фичи ракурсов (правило 9, T111f5b3-2): карточка зовёт
        /// подпись «Ракурс», ряд ракурсов и источник второго вида на прежнем месте.</summary>
        private sealed class StubViews : IViewsActions
        {
            public readonly List<string> Log = new List<string>();
            public List<int> CardViewCameras() { Log.Add("CardViewCameras"); return new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 }; }
            public int CameraNumber(string? camera) { Log.Add("CameraNumber " + (camera ?? "null")); return 1; }
            public void UpdateCardViewCamera() { Log.Add("UpdateCardViewCamera"); }
            public void PopulateAngles(string? videoPath) { Log.Add("PopulateAngles " + (videoPath ?? "null")); }
            public void ApplySecondViewSource() { Log.Add("ApplySecondViewSource"); }
            public string? CurrentCamera => "c01";
            public int ViewCount => 1;
            public string SecondViewCamera => "c03";
            public double ZoomValue => 1.0;
        }

        /// <summary>Записывающая заглушка фичи входа (правило 9, T111f5b3-2): карточка зовёт
        /// показ экранов до игры на прежнем месте.</summary>
        private sealed class StubLogin : ILoginActions
        {
            public readonly List<string> Log = new List<string>();
            public void UpdateDuoLoginPanel() { Log.Add("UpdateDuoLoginPanel"); }
            public BodyMeasures? LoginMeasures() { Log.Add("LoginMeasures"); return null; }
            public double ProfileLegM() { Log.Add("ProfileLegM"); return 0.9; }
            public void ShowPreGame(bool on) { Log.Add("ShowPreGame " + on); }
        }
    }
}
