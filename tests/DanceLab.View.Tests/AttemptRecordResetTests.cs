// T112a4-a: состояние попытки — операции и чтения IAttemptActions фичи попытки: сброс прежней
// оценки (ResetAttemptState), оценщик и длины призрака по эталону (SetAttemptTrack), чтения
// AttemptOpen/LastScore/CoverageSum/CoverageCount и закрытие попытки (CloseAttempt). Хранилище
// прежнее: soloBody (IAttemptBody), GhostLen у UserBodyDisplay. Стенд — как в AttemptFeatureTests:
// фича со StubAttemptHost (тело — StubAttemptBody), создаётся и вызывается в одном STA-потоке;
// члены поверхности явные, зовутся через приведение к IAttemptActions.

using System;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class AttemptRecordResetTests
    {
        /// <summary>Эталон с длиной ноги, отличимой от умолчания призрака FromLeg(0.8).</summary>
        private static CanonicalTrack Track() => new CanonicalTrack(60.0, 0.713,
            new[] { new CanonicalFrame(0.0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0, 0) });

        private static AttemptScore Score() => new AttemptScore(0.5, 0.4, 1, 0.9, 0);

        /// <summary>Фича с заглушками создаётся и вызывается в одном STA-потоке (владение WPF),
        /// сборка — как в AttemptFeatureTests.</summary>
        private static void Run(Action<AttemptFeature, StubAttemptHost, StubAttemptBody> body)
        {
            var card = new StubAttemptCard();
            var media = new StubAttemptMedia();
            var history = new StubAttemptHistory();
            var login = new StubAttemptLogin();
            var views = new StubAttemptViews();
            var scene = new StubAttemptScene();
            var flow = new StubAttemptFlow();
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var host = new StubAttemptHost();
                host.SetupWpf();
                var feature = new AttemptFeature(host, view, null, new RestartState(), host.CarrierStateValue, host.MediaValue, host.Media2Value,
                    host.SpeedMediaValue, host.FollowerValue, host.PlayerPickerValue,
                    host.SoloBodyValue, host.DuoPlayersValue, host.StopPoseTrackersValue, host.StopPoseParamsValue,
                    host.CountdownTimerValue, () => card, () => media, () => history, () => login,
                    () => views, () => scene, flow);
                body(feature, host, host.SoloBodyValue);
            });
        }

        /// <summary>Сброс прежней оценки при смене записи (К1, T112a4-a): после оценки в теле
        /// оценщик null, оценка null, время NaN, накопители 0 и 0, попытка закрыта.</summary>
        [Fact]
        public void ResetAttemptState_AfterScoring_ResetsScoreAndClosesAttempt() =>
            Run((feature, host, body) =>
            {
                var attempt = (IAttemptActions)feature;
                body.Scorer = new AttemptScorer(Track(), new ScoringParams());
                body.LastScore = Score();
                body.LastScoredT = 12.5;
                body.CoverageSum = 2.5;
                body.CoverageCount = 4;
                body.AttemptOpen = true;

                attempt.ResetAttemptState();

                Assert.Null(body.Scorer);
                Assert.Null(body.LastScore);
                Assert.True(double.IsNaN(body.LastScoredT));
                Assert.Equal(0, body.CoverageSum);
                Assert.Equal(0, body.CoverageCount);
                Assert.False(body.AttemptOpen);
            });

        /// <summary>Оценщик и длины призрака по эталону (К1, T112a4-a): оценщик создан по треку
        /// и параметрам попытки, возвращённые длины — FromLeg(track.LegLengthM); те же длины читает
        /// вид пользователя (GhostLen у UserBodyDisplay через пересылку фичи).</summary>
        [Fact]
        public void SetAttemptTrack_CreatesScorer_ReturnsTrackLegLengths() =>
            Run((feature, host, body) =>
            {
                var attempt = (IAttemptActions)feature;
                var track = Track();

                var lengths = attempt.SetAttemptTrack(track);

                Assert.NotNull(body.Scorer);
                var expected = GhostLengths.FromLeg(track.LegLengthM);
                Assert.Equal(expected.Thigh, lengths.Thigh, 10);
                Assert.Equal(expected.Shin, lengths.Shin, 10);
                Assert.Equal(expected.UpperArm, lengths.UpperArm, 10);
                Assert.Equal(expected.LowerArm, lengths.LowerArm, 10);
                // вид пользователя читает те же длины: GhostLen ведёт к UserBodyDisplay той же фичи
                Assert.Equal(expected.Thigh, feature.ghostLen.Thigh, 10);
                Assert.Equal(expected.Shin, feature.ghostLen.Shin, 10);
            });

        /// <summary>Чтения состояния попытки (T112a4-a): возвращают значения тела, как окно
        /// возвращало их через IRecordCardHost и IHistoryHost.</summary>
        [Fact]
        public void AttemptStateReads_ReturnBodyValues() =>
            Run((feature, host, body) =>
            {
                var attempt = (IAttemptActions)feature;
                var score = Score();
                body.LastScore = score;
                body.CoverageSum = 2.5;
                body.CoverageCount = 4;
                body.AttemptOpen = true;

                Assert.True(attempt.AttemptOpen);
                Assert.Equal(score, attempt.LastScore);
                Assert.Equal(2.5, attempt.CoverageSum);
                Assert.Equal(4, attempt.CoverageCount);
            });

        /// <summary>Закрытие попытки (T112a4-a): AttemptOpen false, остальные поля состояния
        /// не тронуты.</summary>
        [Fact]
        public void CloseAttempt_ClosesAttemptOnly() =>
            Run((feature, host, body) =>
            {
                var attempt = (IAttemptActions)feature;
                var score = Score();
                body.AttemptOpen = true;
                body.LastScore = score;
                body.LastScoredT = 3.0;
                body.CoverageSum = 2.5;
                body.CoverageCount = 4;
                body.Scorer = new AttemptScorer(Track(), new ScoringParams());

                attempt.CloseAttempt();

                Assert.False(body.AttemptOpen);
                Assert.Equal(score, body.LastScore);
                Assert.Equal(3.0, body.LastScoredT);
                Assert.Equal(2.5, body.CoverageSum);
                Assert.Equal(4, body.CoverageCount);
                Assert.NotNull(body.Scorer);
            });

        /// <summary>Рестарт с нуля (T112a4-a2): ядро рестарта зовёт общий сброс продукта с флагом
        /// closeAttempt: false — открытая попытка остаётся открытой, поля оценки сброшены; оценщик
        /// не создаётся при Track == null и создаётся при Track != null.</summary>
        [Fact]
        public void RestartFromZeroCore_OpenAttemptStaysOpen_ResetsScore_ScorerByTrack() =>
            Run((feature, host, body) =>
            {
                body.AttemptOpen = true;
                body.LastScore = Score();
                body.LastScoredT = 12.5;
                body.CoverageSum = 2.5;
                body.CoverageCount = 4;

                ((IAttemptCoreActions)feature).RestartFromZeroCore(viaStartGate: false); // ядро рестарта продукта, Track == null

                Assert.True(body.AttemptOpen); // рестарт с нуля попытку не закрывает (флаг closeAttempt: false)
                Assert.Null(body.LastScore);
                Assert.True(double.IsNaN(body.LastScoredT));
                Assert.Equal(0, body.CoverageSum);
                Assert.Equal(0, body.CoverageCount);
                Assert.Null(body.Scorer); // трека нет — оценщик не создан (преждний оценщик не тронут)

                host.TrackValue = Track(); // тот же рестарт по ядру продукта: оценщик создаётся по треку
                ((IAttemptCoreActions)feature).RestartFromZeroCore(viaStartGate: false);

                Assert.True(body.AttemptOpen);
                Assert.NotNull(body.Scorer);
            });
    }
}
