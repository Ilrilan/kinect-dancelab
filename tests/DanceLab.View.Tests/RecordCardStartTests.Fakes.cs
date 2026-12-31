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

        // --- T112a4-b: реализация называется по объявившему интерфейсу; у члена в
        // нескольких поверхностях тело одно, остальные переходят к нему строкой ---
        TextBlock IRecordCardFeatureHost.Status => StatusBlock;
        TextBlock IRecordCardLoaderHost.Status => ((IRecordCardFeatureHost)this).Status;
        public void ShowSpeed(double value, string text)
        {
            SpeedSliderValue.Value = value;
            SpeedValueBlock.Text = text;
        }
        Options IRecordCardStartHost.Opts { get => OptsValue; set { OptsValue = value; Log.Add("Opts=" + value.Seq); } }
        Options IRecordCardLoaderHost.Opts => ((IRecordCardStartHost)this).Opts;
        List<RecordEntry> IRecordCardFeatureHost.Catalog => CatalogValue;
        string IRecordCardFeatureHost.CardSeq { get => CardSeqValue; set => CardSeqValue = value; }
        string IRecordCardStartHost.CardSeq => ((IRecordCardFeatureHost)this).CardSeq;
        double IRecordCardSpeedHost.SpeedFactor { get => SpeedFactorValue; set => SpeedFactorValue = value; }
        double IRecordCardFeatureHost.SpeedFactor => ((IRecordCardSpeedHost)this).SpeedFactor;
        string? IRecordCardStartHost.PreviewOfferShownSeq { get => PreviewOfferShownSeqValue; set => PreviewOfferShownSeqValue = value; }
        int IRecordCardLoaderHost.SecondViewCorrections { get => SecondViewCorrectionsValue; set => SecondViewCorrectionsValue = value; }
        string? IRecordCardLoaderHost.CurrentVideoFile2 { get => CurrentVideoFile2Value; set => CurrentVideoFile2Value = value; }
        string? IRecordCardLoaderHost.CurrentVideoFile { get => CurrentVideoFileValue; set => CurrentVideoFileValue = value; }
        int IRecordCardFeatureHost.ViewCount => ViewCountValue;
        int IRecordCardSpeedHost.ViewCount => ((IRecordCardFeatureHost)this).ViewCount;
        int IRecordCardStartHost.ViewCount => ((IRecordCardFeatureHost)this).ViewCount;
        double IRecordCardLoaderHost.ReferenceGroundShift { get => ReferenceGroundShiftValue; set => ReferenceGroundShiftValue = value; }
        IReadOnlyList<AttemptRecord> IRecordCardStartHost.History => HistoryValue;
        CanonicalTrack? IRecordCardLoaderHost.Track { get => TrackValue; set => TrackValue = value; }
        Dictionary<string, CamTrack> IRecordCardLoaderHost.CamTracks { get => CamTracksValue; set => CamTracksValue = value; }
        FrameFollower IRecordCardLoaderHost.Follower { get => FollowerValue; set => FollowerValue = value; }
        string? IRecordCardLoaderHost.CurrentMusicFile { get => CurrentMusicFileValue; set => CurrentMusicFileValue = value; }
        bool IRecordCardLoaderHost.MusicEnded { get => MusicEndedValue; set => MusicEndedValue = value; }
        bool IRecordCardSpeedHost.MusicEnded => ((IRecordCardLoaderHost)this).MusicEnded;
        int IRecordCardFeatureHost.MediaGeneration { get => MediaGenerationValue; set => MediaGenerationValue = value; }
        int IRecordCardLoaderHost.MediaGeneration { get => ((IRecordCardFeatureHost)this).MediaGeneration; set => ((IRecordCardFeatureHost)this).MediaGeneration = value; }
        double IRecordCardLoaderHost.LastVideoSeconds { get => LastVideoSecondsValue; set => LastVideoSecondsValue = value; }
        MediaElement IRecordCardFeatureHost.Media => MediaValue;
        MediaElement IRecordCardLoaderHost.Media => ((IRecordCardFeatureHost)this).Media;
        MediaElement IRecordCardSpeedHost.Media => ((IRecordCardFeatureHost)this).Media;
        MediaElement IRecordCardStartHost.Media => ((IRecordCardFeatureHost)this).Media;
        MediaElement IRecordCardFeatureHost.Media2 => Media2Value;
        MediaElement IRecordCardLoaderHost.Media2 => ((IRecordCardFeatureHost)this).Media2;
        MediaElement IRecordCardSpeedHost.Media2 => ((IRecordCardFeatureHost)this).Media2;
        MediaElement IRecordCardStartHost.Media2 => ((IRecordCardFeatureHost)this).Media2;
        MediaElement IRecordCardFeatureHost.SpeedMedia => SpeedMediaValue;
        MediaElement IRecordCardStartHost.SpeedMedia => ((IRecordCardFeatureHost)this).SpeedMedia;
        GhostCanvas IRecordCardLoaderHost.Ghost => GhostValue;
        /// <summary>Холсты второй сцены одним членом (T112a3): те же холсты, что заглушка держит поимённо.</summary>
        IReadOnlyList<GhostCanvas> IRecordCardLoaderHost.SecondSceneCanvases => new GhostCanvas[] { SecondGhostValue, SecondUserLeftValue, SecondUserRightValue };
        GhostCanvas IRecordCardLoaderHost.ZoneGhostLeft => ZoneGhostLeftValue;
        GhostCanvas IRecordCardLoaderHost.ZoneGhostRight => ZoneGhostRightValue;
        bool IRecordCardLoaderHost.MediaOk { get => MediaOkValue; set => MediaOkValue = value; }
        bool IRecordCardFeatureHost.MediaOk => ((IRecordCardLoaderHost)this).MediaOk;
        bool IRecordCardSpeedHost.MediaOk => ((IRecordCardLoaderHost)this).MediaOk;
        bool IRecordCardStartHost.MediaOk => ((IRecordCardLoaderHost)this).MediaOk;
        bool IRecordCardLoaderHost.VideoOk { get => VideoOkValue; set => VideoOkValue = value; }
        bool IRecordCardLoaderHost.Media2Ok { get => Media2OkValue; set => Media2OkValue = value; }
        bool IRecordCardFeatureHost.Media2Ok => ((IRecordCardLoaderHost)this).Media2Ok;
        bool IRecordCardSpeedHost.Media2Ok => ((IRecordCardLoaderHost)this).Media2Ok;
        bool IRecordCardStartHost.Media2Ok => ((IRecordCardLoaderHost)this).Media2Ok;
        string? IRecordCardFeatureHost.SpeedSoundFile => SpeedSoundFileValue;
        string? IRecordCardStartHost.SpeedSoundFile => ((IRecordCardFeatureHost)this).SpeedSoundFile;
        string? IRecordCardLoaderHost.CurrentCamera { get => CurrentCameraValue; set => CurrentCameraValue = value; }
        string? IRecordCardLoaderHost.ViewCamera => ViewCameraValue;
        UiMode IRecordCardLoaderHost.UiMode => UiModeValue;
        DateTime IRecordCardSpeedHost.RestartClockGuardUtc { get => RestartClockGuardUtcValue; set => RestartClockGuardUtcValue = value; }
        IRecordCardClock IRecordCardLoaderHost.FallbackClock => Fallback;
        IRecordCardClock IRecordCardSpeedHost.FallbackClock => ((IRecordCardLoaderHost)this).FallbackClock;
        IRecordCardClock IRecordCardSpeedHost.MusicTailClock => MusicTail;
        IRecordCardDuoRun[] IRecordCardStartHost.DuoPlayers => DuoPlayersValue;

        double IRecordCardFeatureHost.ClockSeconds() => 7.5;
        Dictionary<string, CamTrack> IRecordCardLoaderHost.LoadCamRoot(string path) => new Dictionary<string, CamTrack>();
        string IRecordCardFeatureHost.RepoRoot() => RepoRootValue ?? System.IO.Path.Combine(System.IO.Path.GetTempPath(), "record-card-split-tests-" + Guid.NewGuid().ToString("N"));
        /// <summary>Подставной корень репозитория (факт Х3, T112a3): каноническая фикстура во
        /// временном каталоге; null — прежнее поведение, случайный пустой каталог.</summary>
        public string? RepoRootValue;
        string IRecordCardLoaderHost.RepoRoot() => ((IRecordCardFeatureHost)this).RepoRoot();
        bool IRecordCardStartHost.DuoAttemptOn() => DuoAttemptOnValue;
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
