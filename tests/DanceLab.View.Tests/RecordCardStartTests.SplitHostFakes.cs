// RecordCardStartTests.SplitHostFakes.cs — заглушка окна SplitHost (T111f8sl3): вынесена
// из RecordCardStartTests.Fakes.cs по правилу размеров файлов (T112a4-b2). Окно не
// создаётся; элементы WPF требуют STA (StaRunner, как в RecordCardFeatureTests.Helpers.cs).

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
        public readonly StubGhostCanvas GhostStub = new StubGhostCanvas(); // записывающие заглушки призраков: ревью
        public readonly StubGhostCanvas ZoneGhostLeftStub = new StubGhostCanvas(); // T112s-c7 проверяет вызовы
        public readonly StubGhostCanvas ZoneGhostRightStub = new StubGhostCanvas(); // ResetFrame/SetGroundShift
        public bool MediaOkValue;
        public TimeSpan? PendingRestoreValue;
        public bool PendingResumeValue;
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
        void IRecordCardFeatureHost.ShowStatus(string text, string toolTip)
        {
            StatusBlock.Text = text;
            StatusBlock.ToolTip = toolTip;
        }
        void IRecordCardLoaderHost.ShowStatus(string text, string toolTip) => ((IRecordCardFeatureHost)this).ShowStatus(text, toolTip);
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
        bool IRecordCardLoaderHost.MusicEnded => MusicEndedValue;
        bool IRecordCardSpeedHost.MusicEnded => ((IRecordCardLoaderHost)this).MusicEnded;
        int IRecordCardFeatureHost.MediaGeneration { get => MediaGenerationValue; set => MediaGenerationValue = value; }
        int IRecordCardLoaderHost.MediaGeneration => ((IRecordCardFeatureHost)this).MediaGeneration;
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
        IGhostCanvasView IRecordCardLoaderHost.Ghost => GhostStub;
        /// <summary>Холсты второй сцены одним членом (T112a3): те же холсты, что заглушка держит поимённо.</summary>
        IReadOnlyList<GhostCanvas> IRecordCardLoaderHost.SecondSceneCanvases => new GhostCanvas[] { SecondGhostValue, SecondUserLeftValue, SecondUserRightValue };
        IGhostCanvasView IRecordCardLoaderHost.ZoneGhostLeft => ZoneGhostLeftStub;
        IGhostCanvasView IRecordCardLoaderHost.ZoneGhostRight => ZoneGhostRightStub;
        bool IRecordCardLoaderHost.MediaOk => MediaOkValue;
        bool IRecordCardFeatureHost.MediaOk => ((IRecordCardLoaderHost)this).MediaOk;
        bool IRecordCardSpeedHost.MediaOk => ((IRecordCardLoaderHost)this).MediaOk;
        bool IRecordCardStartHost.MediaOk => ((IRecordCardLoaderHost)this).MediaOk;
        bool IRecordCardLoaderHost.VideoOk { get => VideoOkValue; set => VideoOkValue = value; }
        bool IRecordCardLoaderHost.Media2Ok => Media2OkValue;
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
}
