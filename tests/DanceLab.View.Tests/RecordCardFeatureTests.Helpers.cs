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
// сам факт вызова; с T112s-c6c проверяется и факт вызова LoadRecord (заголовок на виде от
// переданного фиче загрузчика), видео и эталон по-прежнему не проверяются.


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
            public bool MusicEndedValue = false; // сброс носителей теперь пишет заглушка фичи носителей (T112s-c3)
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
            public TimeSpan? PendingRestoreValue = null; // слот очищает заглушка фичи носителей (T112s-c3)
            public bool PendingResumeValue = false;
            public bool VideoOkValue;
            public bool Media2OkValue = false; // сброс носителей теперь пишет заглушка фичи носителей (T112s-c3)
            public string? SpeedSoundFileValue = null;
            public string? CurrentCameraValue;
            public string? ViewCameraValue = null;
            public UiMode UiModeValue = UiMode.Debug;
            public DateTime RestartClockGuardUtcValue;
            public readonly StubClock Fallback = new StubClock();
            public readonly StubClock MusicTail = new StubClock();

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
            IGhostCanvasView IRecordCardLoaderHost.Ghost => GhostValue;
            /// <summary>Холсты второй сцены одним членом (T112a3): те же холсты, что заглушка держит поимённо.</summary>
            IReadOnlyList<GhostCanvas> IRecordCardLoaderHost.SecondSceneCanvases => new GhostCanvas[] { SecondGhostValue, SecondUserLeftValue, SecondUserRightValue };
            IGhostCanvasView IRecordCardLoaderHost.ZoneGhostLeft => ZoneGhostLeftValue;
            IGhostCanvasView IRecordCardLoaderHost.ZoneGhostRight => ZoneGhostRightValue;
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
            IRecordCardDuoRun[] IRecordCardStartHost.DuoPlayers => new IRecordCardDuoRun[0];

            double IRecordCardFeatureHost.ClockSeconds() => 7.5;
            Dictionary<string, CamTrack> IRecordCardLoaderHost.LoadCamRoot(string path) => new Dictionary<string, CamTrack>();
            string IRecordCardFeatureHost.RepoRoot() => System.IO.Path.Combine(System.IO.Path.GetTempPath(), "record-card-tests-" + Guid.NewGuid().ToString("N"));
            string IRecordCardLoaderHost.RepoRoot() => ((IRecordCardFeatureHost)this).RepoRoot();
            bool IRecordCardStartHost.DuoAttemptOn() => false;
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
                // хранилище чтения записи строит окно-аналог и передаёт фиче (T112s-c6c);
                // заголовок по имени записи, как вне каталога (RecordCardLoaderTests)
                var loader = new RecordCardLoader(host, game, () => attempt, () => media, () => views, seq => null);
                var feature = new RecordCardFeature(host, view, game, () => attempt, () => media, () => history, () => views, () => login, host, host, host, loader);
                result = action(feature, view, game, host, attempt, media, history, views, login);
            });
            return result;
        }

        /// <summary>Факт (T112s-c6c): фича читает запись переданным ей загрузчиком — хранилище
        /// доходит до соавтора: после LoadRecord заголовок трека на игровом экране поставил
        /// переданный загрузчик (SetTrack на виде); потеря передачи упала бы как NRE.</summary>
        [Fact]
        public void LoadRecord_UsesLoaderPassedFromWindow()
        {
            var gameLog = InSta((feature, _, game, _, _, _, _, _, _) =>
            {
                feature.LoadRecord("abc");
                return game.Log.ToArray();
            });
            Assert.Contains("SetTrack abc", gameLog);
        }
    }
}
