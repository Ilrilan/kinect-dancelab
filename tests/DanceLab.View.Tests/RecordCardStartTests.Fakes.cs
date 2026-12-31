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
    /// <summary>Записывающая заглушка окна (все члены вне области карточки), T111f8sl3.</summary>
    internal sealed class SplitHost : IRecordCardHost
    {
        public readonly List<string> Log = new List<string>();
        public readonly TextBlock StatusBlock = new TextBlock();
        public readonly TextBlock SpeedValueBlock = new TextBlock { Text = "x1.0" };
        public Options OptsValue = new Options();
        public List<RecordEntry> CatalogValue = new List<RecordEntry>();
        public AttemptScorer? ScorerValue;
        public AttemptScore? LastScoreValue;
        public bool AttemptOpenValue;
        public double CoverageSumValue;
        public int CoverageCountValue;
        public double LastScoredTValue;
        public GhostLengths GhostLenValue = GhostLengths.FromLeg(0.8);
        public string CardSeqValue = "";
        public double SpeedFactorValue = 1.0;
        public string? PreviewOfferShownSeqValue;
        public int SecondViewCorrectionsValue;
        public string? CurrentVideoFile2Value;
        public string? CurrentVideoFileValue;
        public int ViewCountValue = 1;
        public double ReferenceGroundShiftValue;
        public IReadOnlyList<AttemptRecord> HistoryValue = Array.Empty<AttemptRecord>();
        public CanonicalTrack? TrackValue;
        public Dictionary<string, CamTrack> CamTracksValue = new Dictionary<string, CamTrack>();
        public FrameFollower FollowerValue = new FrameFollower(new Dictionary<string, CamTrack>());
        public ScoringParams ScoringParamsValue = new ScoringParams();
        public string? CurrentMusicFileValue;
        public bool MusicEndedValue;
        public int MediaGenerationValue;
        public double LastVideoSecondsValue;
        public readonly Slider SpeedSliderValue = new Slider { Width = 120, Minimum = 0.2, Maximum = 2.0, Value = 1.0 };
        public readonly MediaElement MediaValue = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
        public readonly MediaElement Media2Value = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close, IsMuted = true, Volume = 0 };
        public readonly MediaElement SpeedMediaValue = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close, Visibility = Visibility.Collapsed };
        public readonly GhostCanvas GhostValue = new GhostCanvas();
        public readonly GhostCanvas SecondGhostValue = new GhostCanvas { ShowFloor = false, ShowLabels = false, ShowDirectionArrow = false };
        public readonly GhostCanvas SecondUserLeftValue = new GhostCanvas { ShowFloor = false, ShowLabels = false, ShowDirectionArrow = false, UserAtReferenceRoot = true, ReferenceOpacity = 0 }; // слой игрока второй сцены (S6, T109ze-b)
        public readonly GhostCanvas SecondUserRightValue = new GhostCanvas { ShowFloor = false, ShowLabels = false, ShowDirectionArrow = false, UserAtReferenceRoot = true, ReferenceOpacity = 0 };
        public readonly GhostCanvas ZoneGhostLeftValue = new GhostCanvas();
        public readonly GhostCanvas ZoneGhostRightValue = new GhostCanvas();
        public bool MediaOkValue;
        public bool VideoOkValue;
        public bool Media2OkValue;
        public string? SpeedSoundFileValue = null;
        public string? CurrentCameraValue;
        public string? ViewCameraValue = null;
        public UiMode UiModeValue = UiMode.Debug;
        public DateTime RestartClockGuardUtcValue;
        public readonly SplitClock Fallback = new SplitClock();
        public readonly SplitClock MusicTail = new SplitClock();
        public IRecordCardDuoRun[] DuoPlayersValue = Array.Empty<IRecordCardDuoRun>();

        TextBlock IRecordCardHost.Status => StatusBlock;
        public void ShowSpeed(double value, string text)
        {
            SpeedSliderValue.Value = value;
            SpeedValueBlock.Text = text;
        }
        Options IRecordCardHost.Opts { get => OptsValue; set { OptsValue = value; Log.Add("Opts=" + value.Seq); } }
        List<RecordEntry> IRecordCardHost.Catalog { get => CatalogValue; set => CatalogValue = value; }
        AttemptScorer? IRecordCardHost.Scorer { get => ScorerValue; set => ScorerValue = value; }
        AttemptScore? IRecordCardHost.LastScore { get => LastScoreValue; set => LastScoreValue = value; }
        bool IRecordCardHost.AttemptOpen { get => AttemptOpenValue; set => AttemptOpenValue = value; }
        double IRecordCardHost.CoverageSum { get => CoverageSumValue; set => CoverageSumValue = value; }
        int IRecordCardHost.CoverageCount { get => CoverageCountValue; set => CoverageCountValue = value; }
        double IRecordCardHost.LastScoredT { get => LastScoredTValue; set => LastScoredTValue = value; }
        GhostLengths IRecordCardHost.GhostLen { get => GhostLenValue; set => GhostLenValue = value; }
        string IRecordCardHost.CardSeq { get => CardSeqValue; set => CardSeqValue = value; }
        double IRecordCardHost.SpeedFactor { get => SpeedFactorValue; set => SpeedFactorValue = value; }
        string? IRecordCardHost.PreviewOfferShownSeq { get => PreviewOfferShownSeqValue; set => PreviewOfferShownSeqValue = value; }
        int IRecordCardHost.SecondViewCorrections { get => SecondViewCorrectionsValue; set => SecondViewCorrectionsValue = value; }
        string? IRecordCardHost.CurrentVideoFile2 { get => CurrentVideoFile2Value; set => CurrentVideoFile2Value = value; }
        string? IRecordCardHost.CurrentVideoFile { get => CurrentVideoFileValue; set => CurrentVideoFileValue = value; }
        int IRecordCardHost.ViewCount => ViewCountValue;
        double IRecordCardHost.ReferenceGroundShift { get => ReferenceGroundShiftValue; set => ReferenceGroundShiftValue = value; }
        IReadOnlyList<AttemptRecord> IRecordCardHost.History => HistoryValue;
        CanonicalTrack? IRecordCardHost.Track { get => TrackValue; set => TrackValue = value; }
        Dictionary<string, CamTrack> IRecordCardHost.CamTracks { get => CamTracksValue; set => CamTracksValue = value; }
        FrameFollower IRecordCardHost.Follower { get => FollowerValue; set => FollowerValue = value; }
        ScoringParams IRecordCardHost.AttemptParams => ScoringParamsValue;
        string? IRecordCardHost.CurrentMusicFile { get => CurrentMusicFileValue; set => CurrentMusicFileValue = value; }
        bool IRecordCardHost.MusicEnded { get => MusicEndedValue; set => MusicEndedValue = value; }
        int IRecordCardHost.MediaGeneration { get => MediaGenerationValue; set => MediaGenerationValue = value; }
        double IRecordCardHost.LastVideoSeconds { get => LastVideoSecondsValue; set => LastVideoSecondsValue = value; }
        MediaElement IRecordCardHost.Media => MediaValue;
        MediaElement IRecordCardHost.Media2 => Media2Value;
        MediaElement IRecordCardHost.SpeedMedia => SpeedMediaValue;
        GhostCanvas IRecordCardHost.Ghost => GhostValue;
        /// <summary>Холсты второй сцены одним членом (T112a3): те же холсты, что заглушка держит поимённо.</summary>
        IReadOnlyList<GhostCanvas> IRecordCardHost.SecondSceneCanvases => new GhostCanvas[] { SecondGhostValue, SecondUserLeftValue, SecondUserRightValue };
        GhostCanvas IRecordCardHost.ZoneGhostLeft => ZoneGhostLeftValue;
        GhostCanvas IRecordCardHost.ZoneGhostRight => ZoneGhostRightValue;
        bool IRecordCardHost.MediaOk { get => MediaOkValue; set => MediaOkValue = value; }
        bool IRecordCardHost.VideoOk { get => VideoOkValue; set => VideoOkValue = value; }
        bool IRecordCardHost.Media2Ok { get => Media2OkValue; set => Media2OkValue = value; }
        string? IRecordCardHost.SpeedSoundFile => SpeedSoundFileValue;
        string? IRecordCardHost.CurrentCamera { get => CurrentCameraValue; set => CurrentCameraValue = value; }
        string? IRecordCardHost.ViewCamera => ViewCameraValue;
        UiMode IRecordCardHost.UiMode => UiModeValue;
        DateTime IRecordCardHost.RestartClockGuardUtc { get => RestartClockGuardUtcValue; set => RestartClockGuardUtcValue = value; }
        IRecordCardClock IRecordCardHost.FallbackClock => Fallback;
        IRecordCardClock IRecordCardHost.MusicTailClock => MusicTail;
        IRecordCardDuoRun[] IRecordCardHost.DuoPlayers => DuoPlayersValue;

        double IRecordCardHost.ClockSeconds() => 7.5;
        Dictionary<string, CamTrack> IRecordCardHost.LoadCamRoot(string path) => new Dictionary<string, CamTrack>();
        string IRecordCardHost.RepoRoot() => RepoRootValue ?? System.IO.Path.Combine(System.IO.Path.GetTempPath(), "record-card-split-tests-" + Guid.NewGuid().ToString("N"));
        /// <summary>Подставной корень репозитория (факт Х3, T112a3): каноническая фикстура во
        /// временном каталоге; null — прежнее поведение, случайный пустой каталог.</summary>
        public string? RepoRootValue;
        bool IRecordCardHost.DuoAttemptOn() => DuoAttemptOnValue;
        public bool DuoAttemptOnValue;
    }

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

    /// <summary>Записывающая заглушка вида карточки (PreGameChrome), T111f8sl3.</summary>
    internal sealed class SplitView : IRecordCardView
    {
        public readonly List<string> Log = new List<string>();
        public void SetRecord(RecordEntry entry) { Log.Add("SetRecord " + entry.Seq); }
        public void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current) { Log.Add("SetTakes " + takes.Count); }
        public void Show(PreGameScreen screen, string? remeasureProfileId = null) { Log.Add("Show " + screen); }
        public void SetSpeed(double speed) { Log.Add("SetSpeed " + speed.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)); }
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
