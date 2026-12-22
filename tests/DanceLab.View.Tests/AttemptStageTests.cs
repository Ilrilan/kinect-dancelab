// T111f3c1b: безоконная проверка постановки шага фичей попытки (specs/player/trial-play-states.md,
// «Этап T111f3c1»): AttemptFeature.StagePlay ставит ровно тот флаг, что ставили снятые
// установщики IGameChecks (Paused, Playing, Countdown, Preview), остальные поля не трогает
// и шаг автомата не пишет — его ведёт окно (IGameChecks.StagePlay) тем же единственным
// методом записи (AttemptFlow.Jump). Прочие шаги (в том числе с суффиксом .Stop) —
// ArgumentException: их водители ставят настоящими методами фичи. Сводка фичи — как в
// AttemptStepTests (заглушки IAttemptView/IAttemptHost, STA-поток), окно не создаётся.

using System;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Постановка шага фичей попытки: ровно один флаг на шаг, прочие шаги — исключение.</summary>
    public class AttemptStageTests
    {
        /// <summary>Фича с заглушками и двойником потока, создаётся и вызывается в одном STA-потоке
        /// (владение WPF) — та же сводка, что в AttemptStepTests.Run.</summary>
        private static void Run(Action<AttemptFeature, StubAttemptView, StubAttemptHost, StubAttemptFlow> body)
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var host = new StubAttemptHost();
                host.SetupWpf();
                var flow = new StubAttemptFlow();
                var feature = new AttemptFeature(host, view, null, new RestartState(), host.CarrierStateValue, host.MediaValue, host.Media2Value,
                    host.SpeedMediaValue, host.FollowerValue, host.PlayerPickerValue,
                    host.SoloBodyValue, host.DuoPlayersValue, host.StopPoseTrackersValue, host.StopPoseParamsValue,
                    host.CountdownTimerValue, () => new StubAttemptCard(), () => new StubAttemptMedia(),
                    () => new StubAttemptHistory(), () => new StubAttemptLogin(), () => new StubAttemptViews(),
                    () => new StubAttemptScene(), flow);
                body(feature, view, host, flow);
            });
        }

        /// <summary>Stage(Paused): пауза ставится, остальные поля не меняются, шаг автомата не пишется.</summary>
        [Fact]
        public void Stage_Paused_SetsOnlyPaused()
        {
            Run((feature, _, _, flow) =>
            {
                feature.PreviewMode = true;
                feature.CountdownRemaining = 2;
                feature.StagePlay(PlaySteps.Paused);
                Assert.True(feature.Paused);
                Assert.True(feature.PreviewMode); // остальные поля не меняются
                Assert.Equal(2, feature.CountdownRemaining);
                Assert.Empty(flow.Jumps); // шаг автомата ведёт окно, этот метод его не пишет
            });
        }

        /// <summary>Stage(Playing): пауза снимается, остальные поля не меняются, шаг автомата не пишется.</summary>
        [Fact]
        public void Stage_Playing_ClearsOnlyPaused()
        {
            Run((feature, _, _, flow) =>
            {
                feature.Paused = true;
                feature.PreviewMode = true;
                feature.CountdownRemaining = 2;
                feature.StagePlay(PlaySteps.Playing);
                Assert.False(feature.Paused);
                Assert.True(feature.PreviewMode);
                Assert.Equal(2, feature.CountdownRemaining);
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>Stage(Countdown): остаток отсчёта 3, остальные поля не меняются, шаг автомата не пишется.</summary>
        [Fact]
        public void Stage_Countdown_SetsOnlyCountdown()
        {
            Run((feature, _, _, flow) =>
            {
                feature.Paused = true;
                feature.PreviewMode = true;
                feature.StagePlay(PlaySteps.Countdown);
                Assert.Equal(3, feature.CountdownRemaining);
                Assert.True(feature.Paused);
                Assert.True(feature.PreviewMode);
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>Stage(Preview): режим показа включается, остальные поля не меняются, шаг автомата не пишется.</summary>
        [Fact]
        public void Stage_Preview_SetsOnlyPreview()
        {
            Run((feature, _, _, flow) =>
            {
                feature.Paused = true;
                feature.CountdownRemaining = 2;
                feature.StagePlay(PlaySteps.Preview);
                Assert.True(feature.PreviewMode);
                Assert.True(feature.Paused);
                Assert.Equal(2, feature.CountdownRemaining);
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>Шаг Final (B7c): поля проверка не ставит (итог показал настоящий метод
        /// ShowFinalOverlay), шаг автомата этот метод не пишет — его ведёт окно.</summary>
        [Fact]
        public void Stage_Final_SetsNoFlags()
        {
            Run((feature, _, _, flow) =>
            {
                feature.StagePlay(PlaySteps.Final);
                Assert.False(feature.Paused);
                Assert.False(feature.PreviewMode);
                Assert.Empty(flow.Jumps); // шаг автомата ведёт окно, этот метод его не пишет
            });
        }

        /// <summary>Прочие шаги (в том числе пауза с суффиксом .Stop) — ArgumentException,
        /// поля и шаг автомата не трогаются: их ставят настоящие методы фичи.</summary>
        [Fact]
        public void Stage_OtherStep_Throws()
        {
            Run((feature, _, _, flow) =>
            {
                Assert.Throws<ArgumentException>(() => feature.StagePlay(PlaySteps.PauseMenu));
                Assert.Throws<ArgumentException>(() => feature.StagePlay(PlaySteps.Paused + PlaySteps.StopSuffix));
                Assert.Throws<ArgumentException>(() => feature.StagePlay("чужой-шаг"));
                Assert.False(feature.Paused);
                Assert.False(feature.PreviewMode);
                Assert.Equal(0, feature.CountdownRemaining);
                Assert.Empty(flow.Jumps);
            });
        }
    }
}
