// Разборка T111f8u21: общие помощники исходного RecordCardFeatureTests.cs.
// T111f5b: безоконная проверка фичи «карточка записи и каталог» (specs/player/architecture.md,
// раздел «Фичи», шаблон выноса, шаг 6): фича с подставными поверхностями — записывающие заглушки
// вида (IRecordCardView, IRecordCardGameView) и окна (IRecordCardHost). После вызова метода фичи
// заглушки записали ожидаемые вызовы с ожидаемыми аргументами, состояние фичи меняется как в
// прежнем коде окна (доказательство поведением: ResolveTake помнит исполнение, повторный
// «Старт» не показывает предложение). Окно не создаётся; конструктор фичи строит носители
// записи и призраков — элементы WPF требуют STA (StaRunner, как в LayoutFitsTests), поэтому
// и действия фичи, и снятие показаний заглушек идут в STA-потоке, наружу выходят строки.
// Методы с медиа и файлами (LoadRecord в части видео/эталона, EnsureMusicOpenedAsync,
// ApplySpeedSound, PopulateAngles) без окна не проверяются — заглушки окна фиксируют только
// сам факт вызова.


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
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class RecordCardFeatureTests
    {
        /// <summary>Записывающая заглушка окна (все члены вне области карточки).</summary>
        private sealed class StubHost : IRecordCardHost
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
            public readonly Slider SpeedSliderValue = new Slider { Width = 120, Minimum = 0.2, Maximum = 2.0, TickFrequency = 0.1, IsSnapToTickEnabled = true, SmallChange = 0.1, Value = 1.0, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 8, 8, 8) };
            public readonly MediaElement MediaValue = new MediaElement { Stretch = Stretch.Uniform, LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close, ScrubbingEnabled = true };
            public readonly MediaElement Media2Value = new MediaElement { Stretch = Stretch.Uniform, LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close, ScrubbingEnabled = true, IsMuted = true, Volume = 0 };
            public readonly MediaElement SpeedMediaValue = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close, ScrubbingEnabled = true, Visibility = Visibility.Collapsed };
            public readonly GhostCanvas GhostValue = new GhostCanvas { UserAtReferenceRoot = true };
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
            public readonly StubClock Fallback = new StubClock();
            public readonly StubClock MusicTail = new StubClock();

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
            GhostCanvas IRecordCardHost.SecondGhost => SecondGhostValue;
            GhostCanvas IRecordCardHost.SecondUserLeft => SecondUserLeftValue;       // слои игроков второй сцены (S6, T109ze-b)
            GhostCanvas IRecordCardHost.SecondUserRight => SecondUserRightValue;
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
            IRecordCardDuoRun[] IRecordCardHost.DuoPlayers => new IRecordCardDuoRun[0];

            double IRecordCardHost.ClockSeconds() => 7.5;
            Dictionary<string, CamTrack> IRecordCardHost.LoadCamRoot(string path) => new Dictionary<string, CamTrack>();
            string IRecordCardHost.RepoRoot() => System.IO.Path.Combine(System.IO.Path.GetTempPath(), "record-card-tests-" + Guid.NewGuid().ToString("N"));
            bool IRecordCardHost.DuoAttemptOn() => false;
        }

        private static RecordEntry Entry(string seq, string genre, bool advanced, string typeNo, string dancer = "")
        {
            return new RecordEntry(seq, genre, advanced, typeNo, "smpl", full: false, dancer: dancer);
        }

        private static T InSta<T>(Func<RecordCardFeature, StubView, StubGameView, StubHost, StubAttempt, T> action)
            => InSta((feature, view, game, host, attempt, media, history, views, login) => action(feature, view, game, host, attempt));

        private static T InSta<T>(Func<RecordCardFeature, StubView, StubGameView, StubHost, StubAttempt, StubMedia, StubHistory, StubViews, StubLogin, T> action)
        {
            T result = default!;
            StaRunner.Run(() =>
            {
                var view = new StubView();
                var game = new StubGameView();
                var host = new StubHost();
                var attempt = new StubAttempt(host.Log);
                var history = new StubHistory(host.Log);
                var media = new StubMedia();
                var views = new StubViews();
                var login = new StubLogin();
                var feature = new RecordCardFeature(host, view, game, () => attempt, () => media, () => history, () => views, () => login);
                result = action(feature, view, game, host, attempt, media, history, views, login);
            });
            return result;
        }

    }
}
