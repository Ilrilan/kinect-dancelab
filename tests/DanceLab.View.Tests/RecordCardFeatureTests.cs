// T111f5b: безоконная проверка фичи «карточка записи и каталог» (specs/player/trial-architecture.md,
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
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordCardFeatureTests
    {
        /// <summary>Записывающая заглушка вида карточки (PreGameChrome).</summary>
        private sealed class StubView : IRecordCardView
        {
            public readonly List<string> Log = new List<string>();
            public RecordEntry? LastRecord;
            public IReadOnlyList<RecordEntry>? LastTakes;

            public void SetRecord(RecordEntry entry) { LastRecord = entry; Log.Add("SetRecord " + entry.Seq); }
            public void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current) { LastTakes = takes; Log.Add("SetTakes " + takes.Count); }
            public void Show(PreGameScreen screen, string? remeasureProfileId = null) { Log.Add("Show " + screen); }
            public void SetSpeed(double speed) { Log.Add("SetSpeed " + speed.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)); }
        }

        /// <summary>Записывающая заглушка игрового вида (GameChrome).</summary>
        private sealed class StubGameView : IRecordCardGameView
        {
            public readonly List<string> Log = new List<string>();

            public void SetTrack(string title) { Log.Add("SetTrack " + title); }
            public void SetPreview(bool on) { Log.Add("SetPreview " + on); }
            public void SetSpeed(double speed) { Log.Add("SetSpeed " + speed.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)); }
            public void HideAllOverlays() { Log.Add("HideAllOverlays"); }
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
        /// музыку и звук скорости на прежнем месте.</summary>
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


        /// <summary>Записывающая заглушка окна (все члены вне области карточки).</summary>
        private sealed class StubHost : IRecordCardHost
        {
            public readonly List<string> Log = new List<string>();
            public readonly TextBlock StatusBlock = new TextBlock();
            public readonly TextBlock SpeedValueBlock = new TextBlock { Text = "x1.0" };
            public Options OptsValue = new Options();
            public List<RecordEntry> CatalogValue = new List<RecordEntry>();
            public TrialScorer? ScorerValue;
            public TrialScore? LastScoreValue;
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
            public IReadOnlyList<TrialAttempt> HistoryValue = Array.Empty<TrialAttempt>();
            public CanonicalTrack? TrackValue;
            public Dictionary<string, CamTrack> CamTracksValue = new Dictionary<string, CamTrack>();
            public FrameFollower FollowerValue = new FrameFollower(new Dictionary<string, CamTrack>());
            public TrialParams TrialParamsValue = new TrialParams();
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
            TextBlock IRecordCardHost.SpeedValue => SpeedValueBlock;
            Options IRecordCardHost.Opts { get => OptsValue; set { OptsValue = value; Log.Add("Opts=" + value.Seq); } }
            List<RecordEntry> IRecordCardHost.Catalog { get => CatalogValue; set => CatalogValue = value; }
            TrialScorer? IRecordCardHost.Scorer { get => ScorerValue; set => ScorerValue = value; }
            TrialScore? IRecordCardHost.LastScore { get => LastScoreValue; set => LastScoreValue = value; }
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
            IReadOnlyList<TrialAttempt> IRecordCardHost.History => HistoryValue;
            CanonicalTrack? IRecordCardHost.Track { get => TrackValue; set => TrackValue = value; }
            Dictionary<string, CamTrack> IRecordCardHost.CamTracks { get => CamTracksValue; set => CamTracksValue = value; }
            FrameFollower IRecordCardHost.Follower { get => FollowerValue; set => FollowerValue = value; }
            TrialParams IRecordCardHost.TrialParams => TrialParamsValue;
            string? IRecordCardHost.CurrentMusicFile { get => CurrentMusicFileValue; set => CurrentMusicFileValue = value; }
            bool IRecordCardHost.MusicEnded { get => MusicEndedValue; set => MusicEndedValue = value; }
            int IRecordCardHost.MediaGeneration { get => MediaGenerationValue; set => MediaGenerationValue = value; }
            double IRecordCardHost.LastVideoSeconds { get => LastVideoSecondsValue; set => LastVideoSecondsValue = value; }
            Slider IRecordCardHost.SpeedSlider => SpeedSliderValue;
            MediaElement IRecordCardHost.Media => MediaValue;
            MediaElement IRecordCardHost.Media2 => Media2Value;
            MediaElement IRecordCardHost.SpeedMedia => SpeedMediaValue;
            GhostCanvas IRecordCardHost.Ghost => GhostValue;
            GhostCanvas IRecordCardHost.SecondGhost => SecondGhostValue;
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

        [Fact]
        public void OpenRecord_ShowsCard_AndRemembersTakeSelection()
        {
            var (viewLog, gameLog, lastRecordSeq, takesCount, historyLog, viewsLog) = InSta((feature, view, game, host, attempt, media, history, views, login) =>
            {
                host.CatalogValue.Add(Entry("gLO_sBM_cAll_d04_mLO5_ch02", "LO", false, "5"));
                feature.OpenRecord("gLO_sBM_cAll_d04_mLO5_ch02");
                return (view.Log.ToArray(), game.Log.ToArray(), view.LastRecord?.Seq, view.LastTakes?.Count ?? 0, history.Log.ToArray(), views.Log.ToArray());
            });
            Assert.Equal(new[] { "SetRecord gLO_sBM_cAll_d04_mLO5_ch02", "SetTakes 1", "Show Record", "SetSpeed 1.0" }, viewLog);
            Assert.Equal("gLO_sBM_cAll_d04_mLO5_ch02", lastRecordSeq);
            Assert.Equal(1, takesCount); // полный ряд исполнений связки того же стиля, класса и номера (T95, раздел 5)
            Assert.Contains("EnsureHistory", historyLog); // история читается при первом показе карточки (поверхность истории, T111f5b3-2)
            Assert.Contains("UpdateCardViewCamera", viewsLog); // подпись «Ракурс» — поверхность ракурсов (T111f5b3-2)
            Assert.Empty(gameLog); // игровой вид карточкой не трогается
        }

        [Fact]
        public void OpenRecord_UnknownSeq_DoesNothing()
        {
            var (viewLog, viewsLog) = InSta((feature, view, game, host, attempt, media, history, views, login) =>
            {
                feature.OpenRecord("gXX_sBM_cAll_d01_mXX1_ch01");
                return (view.Log.ToArray(), views.Log.ToArray());
            });
            Assert.Empty(viewLog);
            Assert.DoesNotContain("UpdateCardViewCamera", viewsLog);
        }

        [Fact]
        public void ResolveTake_ReturnsRememberedTake_OfSameGroup()
        {
            var resolved = InSta((feature, view, game, host, attempt) =>
            {
                var first = Entry("gLO_sBM_cAll_d04_mLO5_ch02", "LO", false, "5", "d04");
                var second = Entry("gLO_sBM_cAll_d14_mLO5_ch02", "LO", false, "5", "d14");
                host.CatalogValue.AddRange(new[] { first, second });
                feature.OpenRecord(second.Seq); // выбрано исполнение d14
                return feature.ResolveTake(first.Seq); // из библиотеки берётся запомненное (T95, раздел 5)
            });
            Assert.Equal("gLO_sBM_cAll_d14_mLO5_ch02", resolved);
        }

        [Fact]
        public void ResolveTake_WithoutSelection_ReturnsRequestedSeq()
        {
            var resolved = InSta((feature, view, game, host, attempt) =>
            {
                host.CatalogValue.Add(Entry("gLO_sBM_cAll_d04_mLO5_ch02", "LO", false, "5"));
                return feature.ResolveTake("gLO_sBM_cAll_d04_mLO5_ch02");
            });
            Assert.Equal("gLO_sBM_cAll_d04_mLO5_ch02", resolved);
        }

        [Fact]
        public void TakesOf_FullRecord_IsSingleItself()
        {
            var (count, allFull, firstSeq) = InSta((feature, view, game, host, attempt) =>
            {
                var full = new RecordEntry("gLO_fd052", "LO", false, "fd052", "smpl", full: true);
                host.CatalogValue.Add(full);
                host.CatalogValue.Add(Entry("gLO_sBM_cAll_d04_mLO5_ch02", "LO", false, "5", "d04"));
                var takes = feature.TakesOf(full);
                return (takes.Count, takes.All(t => t.Full), takes[0].Seq);
            });
            Assert.Equal(1, count); // полный танец — единственное исполнение сам (trial-catalog, раздел 12)
            Assert.True(allFull);
            Assert.Equal("gLO_fd052", firstSeq);
        }

        [Fact]
        public void TakesOf_SameGenreClassNumber_SortedByDancer()
        {
            // порядок CompareTakes не должен зависеть от файлов данных машины: имена с _cXX_
            // не вида g.._s.._cAll_… (RecordCatalog.VideoCameras) — список камер пуст без единого
            // обращения к диску, HasVideo ложь у обеих записей; номер танцора — цифры, как даёт
            // RecordCatalog («04»), TryParse сравнивает 4 < 14 (T95, раздел 5: «затем по номеру танцора»)
            var (count, firstDancer, secondDancer) = InSta((feature, view, game, host, attempt) =>
            {
                host.CatalogValue.Add(Entry("gXX_sBM_cXX_d14_mXX5_ch02", "XX", false, "5", "14"));
                host.CatalogValue.Add(Entry("gXX_sBM_cXX_d04_mXX5_ch01", "XX", false, "5", "04"));
                var takes = feature.TakesOf(host.CatalogValue[0]);
                return (takes.Count, takes[0].Dancer, takes[1].Dancer);
            });
            Assert.Equal(2, count);
            Assert.Equal("04", firstDancer); // порядок CompareTakes: по номеру танцора (T95, раздел 5)
            Assert.Equal("14", secondDancer);
        }

        [Fact]
        public void StartFromCard_FirstStart_ShowsPreviewOffer_AndRecordsIt()
        {
            var (viewLog, gameLog, optsSeq, attemptLog, mediaLog, viewsLog, loginLog) = InSta((feature, view, game, host, attempt, media, history, views, login) =>
            {
                host.CatalogValue.Add(Entry("gLO_sBM_cAll_d04_mLO5_ch02", "LO", false, "5"));
                host.MediaOkValue = true; // носитель открыт: предложение показа ставит его на паузу командой хода
                feature.OpenRecord("gLO_sBM_cAll_d04_mLO5_ch02");
                host.Log.Clear();
                view.Log.Clear();
                game.Log.Clear();
                attempt.Log.Clear();
                media.Log.Clear();
                views.Log.Clear();
                login.Log.Clear();
                feature.StartFromCard();
                return (view.Log.ToArray(), game.Log.ToArray(), host.OptsValue.Seq, attempt.Log.ToArray(), media.Log.ToArray(), views.Log.ToArray(), login.Log.ToArray());
            });
            // предложение показа (S106, T109o2): история пуста — запись ещё не протанцована
            Assert.Contains("Show PreviewOffer", viewLog);
            Assert.DoesNotContain("StartAttempt", attemptLog); // «Старт» попытки — поверхность хода танца (T111f5b3-2)
            Assert.DoesNotContain("ShowPreGame False", loginLog); // показ — поверхность входа (T111f5b3-2)
            Assert.Contains("UpdatePlayButton", attemptLog); // кнопка «Плей/Пауза» — поверхность хода танца, прежнее место (T111f3-lite)
            // «Старт» карточки грузит запись карточки (S66): opts.Seq = cardSeq
            Assert.Equal("gLO_sBM_cAll_d04_mLO5_ch02", optsSeq);
            Assert.Contains("SetTrack LO · базовый · mLO5", gameLog); // заголовок в отладке по имени (S52)
            Assert.Contains("RemoveSpeedSound", mediaLog); // запись сменилась: второй элемент закрыт (T106b, поверхность носителей)
            Assert.Contains("RestartFromZero", attemptLog); // рестарт с нуля — поверхность хода танца
            Assert.Contains(viewsLog, c => c.StartsWith("PopulateAngles")); // ряд ракурсов — поверхность ракурсов
            // команды хода на прежнем месте (T111f3-lite): загрузка записи — ResetForNewRecord;
            // в ветке предложения показа Hold не звенит: LoadRecord закрыл носитель (mediaOk=false,
            // MediaOpened асинхронный и в тесте не приходит) — как и в прежнем коде окна
            Assert.Contains("ResetForNewRecord", attemptLog);
            Assert.DoesNotContain("Hold", attemptLog);
        }

        [Fact]
        public void StartFromCard_SecondStart_GoesToAttempt_NotPreviewAgain()
        {
            var (viewLog, attemptLog, loginLog) = InSta((feature, view, game, host, attempt, media, history, views, login) =>
            {
                host.CatalogValue.Add(Entry("gLO_sBM_cAll_d04_mLO5_ch02", "LO", false, "5"));
                feature.OpenRecord("gLO_sBM_cAll_d04_mLO5_ch02");
                feature.StartFromCard(); // первый «Старт» — предложение показа
                attempt.Log.Clear();
                login.Log.Clear();
                view.Log.Clear();
                feature.StartFromCard(); // второй — предложения больше нет
                return (view.Log.ToArray(), attempt.Log.ToArray(), login.Log.ToArray());
            });
            Assert.DoesNotContain("Show PreviewOffer", viewLog); // один раз на запись за запуск окна (S106)
            Assert.Contains("ShowPreGame False", loginLog); // показ — поверхность входа (T111f5b3-2)
            Assert.Contains("StartAttempt", attemptLog); // старт попытки — поверхность хода танца (T111f5b3-2)
        }

        [Fact]
        public void BackToLibrary_ResetsPlaybackState_AndRoutesToMenu()
        {
            var (viewLog, hostLog, gameLog, fallbackLog, attemptLog, historyLog, loginLog) = InSta((feature, view, game, host, attempt, media, history, views, login) =>
            {
                host.MediaOkValue = true; // носитель открыт: «К трекам» ставит его на паузу командой хода
                feature.BackToLibrary();
                return (view.Log.ToArray(), host.Log.ToArray(), game.Log.ToArray(), host.Fallback.Log.ToArray(), attempt.Log.ToArray(), history.Log.ToArray(), login.Log.ToArray());
            });
            // неоконченная попытка пишется в историю (trial-history, раздел 2) с часами носителя —
            // запись истории предшествует команде хода (T111f3-lite): общий журнал заглушек
            Assert.Contains("AppendAttemptsForAll False 7.5", historyLog); // история — поверхность истории (T111f5b3-2)
            Assert.True(Array.IndexOf(hostLog, "history:AppendAttemptsForAll False 7.5") < Array.IndexOf(hostLog, "attempt:LeaveToPreGame"));
            // команда хода на прежнем месте (T111f3-lite): ожидание позы, показ, меню и отсчёт закрыты
            Assert.Contains("LeaveToPreGame", attemptLog);
            Assert.Contains("Hold", attemptLog); // рядом с media.Pause()
            Assert.Contains("HideAllOverlays", gameLog);
            Assert.Contains("UpdatePlayButton", attemptLog); // кнопка — поверхность хода танца
            Assert.Contains("Show Menu", viewLog); // «К трекам» — главное меню (S140, T109lb)
            Assert.Contains("ShowPreGame True", loginLog); // показ — поверхность входа (T111f5b3-2)
            Assert.Empty(fallbackLog); // часы резервные «К трекам» не трогает (Restart лишь в LoadRecord)
        }

        [Fact]
        public void OnSpeedChanged_DefaultSliderValue_AppliesSpeedEverywhere()
        {
            var (viewLog, gameLog, fallbackLog, speedText, attemptLog, mediaLog) = InSta((feature, view, game, host, attempt, media, history, views, login) =>
            {
                feature.OnSpeedChanged();
                return (view.Log.ToArray(), game.Log.ToArray(), host.Fallback.Log.ToArray(), host.SpeedValueBlock.Text, attempt.Log.ToArray(), media.Log.ToArray());
            });
            Assert.Equal("x1.0", speedText);
            Assert.Contains("SetSpeed 1.0", gameLog); // игровой экран
            Assert.Contains("SetSpeed 1.0", viewLog); // ряд «Скорость» карточки (S92, T93)
            Assert.Contains("SetRate 1.0", fallbackLog); // коэффициент резервных часов (S17)
            Assert.Contains("RecomputeStopPoseIntervals", attemptLog); // порог интервалов позы (S102, поверхность хода танца)
            Assert.Contains("ApplySpeedSound", mediaLog); // подготовленный звук (T106b, поверхность носителей)
        }

        [Fact]
        public void SetStatus_WritesStatusLineText_AndToolTip()
        {
            var (text, toolTip) = InSta((feature, view, game, host, attempt) =>
            {
                feature.SetStatus("проверка");
                return (host.StatusBlock.Text, host.StatusBlock.ToolTip as string);
            });
            Assert.Equal("проверка", text);
            Assert.Equal("проверка", toolTip);
        }

        [Fact]
        public void GameTrackTitle_DebugForm_BuildsFromName()
        {
            // статический разбор имени без окна и без экземпляра фичи (S52)
            var title = RecordCardFeature.GameTrackTitle("gLO_sBM_cAll_d14_mLO5_ch02", gameForm: false, entry: null);
            Assert.Equal("LO · базовый · mLO5", title);
        }
    }
}
