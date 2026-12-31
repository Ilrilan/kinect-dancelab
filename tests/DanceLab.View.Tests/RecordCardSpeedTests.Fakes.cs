// Fakes файла RecordCardSpeedTests.cs (T111f8sl23): заглушки окна, хода танца и носителей
// для проверки смены скорости без окна — шаблон RecordCardFeatureTests.Stubs.cs: STA через
// StaRunner, элементы WPF создаются в STA-потоке, наружу выходят числа и строки.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Core.Flow;
using DanceLab.View;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class RecordCardSpeedTests
    {
        /// <summary>Записывающая заглушка вида карточки: только скорость.</summary>
        private sealed class SpeedView : IRecordCardView
        {
            public double Speed = -1;
            public void SetRecord(RecordEntry entry) { }
            public void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current) { }
            public void Show(PreGameScreen screen, string? remeasureProfileId = null) { }
            public void SetSpeed(double speed) { Speed = speed; }
        }

        /// <summary>Записывающая заглушка игрового вида: только скорость.</summary>
        private sealed class SpeedGameView : IRecordCardGameView
        {
            public double Speed = -1;
            public void SetTrack(string title) { }
            public void SetPreview(bool on) { }
            public void SetSpeed(double speed) { Speed = speed; }
            public void HideAllOverlays() { }
            public void SetGhostUser(DanceLab.Core.Canonical.CanonicalFrame? frame, double[]? deviationRad) { } // канал фичи попытки (S135)
        }

        /// <summary>Заглушка часов (StopwatchLike остаётся в окне).</summary>
        private sealed class StubClock : IRecordCardClock
        {
            public readonly List<string> Log = new List<string>();
            public void Restart() { Log.Add("Restart"); }
            public void SetRate(double rate) { Log.Add("SetRate " + rate.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)); }
        }

        /// <summary>Записывающая заглушка команд хода танца.</summary>
        private sealed class StubAttempt : IAttemptActions
        {
            public readonly List<string> Log = new List<string>();
            public bool PausedState;

            private void Note(string entry) => Log.Add(entry);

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
            public IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals => Array.Empty<(double FromSec, double ToSec)>();
            public void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) { }
            public void RestartFromZero() { Note("RestartFromZero"); }
            public void ClosePauseCameraScreens() { Note("ClosePauseCameraScreens"); }
            public void ResetBodyCalibration() { Note("ResetBodyCalibration"); }
        }

        /// <summary>Записывающая заглушка фичи носителей.</summary>
        private sealed class StubMedia : IMediaActions
        {
            public readonly List<string> Log = new List<string>();
            public string Pos() { Log.Add("Pos"); return "0.000"; }
            public void EndPreview(bool done, double sec) { Log.Add("EndPreview " + done); }
            public void ApplyVideoLayout() { Log.Add("ApplyVideoLayout"); }
            public Task EnsureMusicOpenedAsync(int generation, string musicPath) { Log.Add("EnsureMusicOpenedAsync " + generation); return Task.CompletedTask; }
            public void ApplySpeedSound() { Log.Add("ApplySpeedSound"); }
            public void RemoveSpeedSound() { Log.Add("RemoveSpeedSound"); }
            public string? FindVideo(string? fileName) { Log.Add("FindVideo " + (fileName ?? "null")); return null; }
            public string? FindMusic(string seq) { Log.Add("FindMusic " + seq); return null; }
            public string? MusicFromCatalog(string seq) { Log.Add("MusicFromCatalog " + seq); return null; }
        }

        /// <summary>Заглушка окна: состояние, которое читает и пишет смена скорости.</summary>
        private sealed class StubHost : IRecordCardHost
        {
            public readonly TextBlock StatusBlock = new TextBlock();
            public readonly TextBlock SpeedValueBlock = new TextBlock { Text = "x1.0" };
            public List<RecordEntry> CatalogValue = new List<RecordEntry>();
            public string CardSeqValue = "";
            public double SpeedFactorValue = 1.0;
            public int ViewCountValue = 1;
            public bool MusicEndedValue;
            public int MediaGenerationValue;
            public readonly Slider SpeedSliderValue = new Slider { Minimum = 0.0, Maximum = 10.0, Value = 1.0 };
            public readonly MediaElement MediaValue = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
            public readonly MediaElement Media2Value = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close, IsMuted = true, Volume = 0 };
            public bool MediaOkValue;
            public bool Media2OkValue;
            public DateTime RestartClockGuardUtcValue;
            public int ShowSpeedCalls;
            public readonly StubClock Fallback = new StubClock();
            public readonly StubClock MusicTail = new StubClock();

            TextBlock IRecordCardHost.Status => StatusBlock;
            public void ShowSpeed(double value, string text)
            {
                ShowSpeedCalls++;
                SpeedSliderValue.Value = value;
                SpeedValueBlock.Text = text;
            }
            Options IRecordCardHost.Opts { get => new Options(); set { } }
            List<RecordEntry> IRecordCardHost.Catalog { get => CatalogValue; set => CatalogValue = value; }
            string IRecordCardHost.CardSeq { get => CardSeqValue; set => CardSeqValue = value; }
            double IRecordCardHost.SpeedFactor { get => SpeedFactorValue; set => SpeedFactorValue = value; }
            string? IRecordCardHost.PreviewOfferShownSeq { get => null; set { } }
            int IRecordCardHost.SecondViewCorrections { get => 0; set { } }
            string? IRecordCardHost.CurrentVideoFile2 { get => null; set { } }
            string? IRecordCardHost.CurrentVideoFile { get => null; set { } }
            int IRecordCardHost.ViewCount => ViewCountValue;
            double IRecordCardHost.ReferenceGroundShift { get => 0; set { } }
            IReadOnlyList<AttemptRecord> IRecordCardHost.History => Array.Empty<AttemptRecord>();
            CanonicalTrack? IRecordCardHost.Track { get => null; set { } }
            Dictionary<string, CamTrack> IRecordCardHost.CamTracks { get => new Dictionary<string, CamTrack>(); set { } }
            FrameFollower IRecordCardHost.Follower { get => new FrameFollower(new Dictionary<string, CamTrack>()); set { } }
            string? IRecordCardHost.CurrentMusicFile { get => null; set { } }
            bool IRecordCardHost.MusicEnded { get => MusicEndedValue; set => MusicEndedValue = value; }
            int IRecordCardHost.MediaGeneration { get => MediaGenerationValue; set => MediaGenerationValue = value; }
            double IRecordCardHost.LastVideoSeconds { get => 0; set { } }
            MediaElement IRecordCardHost.Media => MediaValue;
            MediaElement IRecordCardHost.Media2 => Media2Value;
            MediaElement IRecordCardHost.SpeedMedia => new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
            GhostCanvas IRecordCardHost.Ghost => new GhostCanvas();
            /// <summary>Холсты второй сцены одним членом (T112a3): список хранится один раз.</summary>
            IReadOnlyList<GhostCanvas> IRecordCardHost.SecondSceneCanvases { get; } = new GhostCanvas[] { new GhostCanvas(), new GhostCanvas(), new GhostCanvas() };
            GhostCanvas IRecordCardHost.ZoneGhostLeft => new GhostCanvas();
            GhostCanvas IRecordCardHost.ZoneGhostRight => new GhostCanvas();
            bool IRecordCardHost.MediaOk { get => MediaOkValue; set => MediaOkValue = value; }
            bool IRecordCardHost.VideoOk { get => false; set { } }
            bool IRecordCardHost.Media2Ok { get => Media2OkValue; set => Media2OkValue = value; }
            string? IRecordCardHost.SpeedSoundFile => null;
            string? IRecordCardHost.CurrentCamera { get => null; set { } }
            string? IRecordCardHost.ViewCamera => null;
            UiMode IRecordCardHost.UiMode => UiMode.Debug;
            DateTime IRecordCardHost.RestartClockGuardUtc { get => RestartClockGuardUtcValue; set => RestartClockGuardUtcValue = value; }
            IRecordCardClock IRecordCardHost.FallbackClock => Fallback;
            IRecordCardClock IRecordCardHost.MusicTailClock => MusicTail;
            IRecordCardDuoRun[] IRecordCardHost.DuoPlayers => new IRecordCardDuoRun[0];

            double IRecordCardHost.ClockSeconds() => 7.5;
            Dictionary<string, CamTrack> IRecordCardHost.LoadCamRoot(string path) => new Dictionary<string, CamTrack>();
            string IRecordCardHost.RepoRoot() => System.IO.Path.Combine(System.IO.Path.GetTempPath(), "record-card-speed-tests");
            bool IRecordCardHost.DuoAttemptOn() => false;
        }

        /// <summary>Смена скорости выполняется в STA-потоке (элементы WPF), наружу выходят числа и строки.</summary>
        private static T InSta<T>(Func<StubHost, SpeedView, SpeedGameView, StubAttempt, StubMedia, T> action)
        {
            T result = default!;
            StaRunner.Run(() =>
            {
                var host = new StubHost();
                var view = new SpeedView();
                var game = new SpeedGameView();
                var attempt = new StubAttempt();
                var media = new StubMedia();
                result = action(host, view, game, attempt, media);
            });
            return result;
        }
    }
}
