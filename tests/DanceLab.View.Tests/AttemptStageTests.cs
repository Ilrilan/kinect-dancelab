// T111f3c1b: безоконная проверка постановки шага фичей попытки (specs/player/trial-play-states.md,
// «Этап T111f3c1»): AttemptFeature.StagePlay ставит ровно то, что ставили снятые установщики
// IGameChecks (Paused, Playing, Countdown, Preview), остальные поля не трогает и шаг автомата не
// пишет — его ведёт окно (IGameChecks.StagePlay) тем же единственным методом записи (AttemptFlow.Jump).
// С задачи C1c-1 изменения автомата (specs/player/trial-architecture-change.md) шесть признаков хода
// выводятся из шага (AttemptFlags): метод их не пишет, тест ставит шаг двойнику потока; добавлены
// шаги, где носитель стоит (ожидание позы, меню паузы, экраны паузы): их ставят проверки и снимки.
// Шаги с суффиксом .Stop и чужие имена — ArgumentException. Сводка фичи — как в AttemptStepTests
// (заглушки IAttemptView/IAttemptHost, STA-поток), окно не создаётся.

using System;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Постановка шага фичей попытки: данные носителя по шагу (носитель стоит или идёт) и
    /// остаток отсчёта на ступени Play (C1c-2), шаги с суффиксом .Stop и чужие имена — исключение.</summary>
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
            Run((feature, _, host, flow) =>
            {
                flow.Step = PlaySteps.Preview; // признак показа выводится из шага (C1c-1)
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
            Run((feature, _, host, flow) =>
            {
                host.CarrierStateValue.Halted = true;
                flow.Step = PlaySteps.Preview; // признак показа выводится из шага (C1c-1)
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
            Run((feature, _, host, flow) =>
            {
                host.CarrierStateValue.Halted = true;
                flow.Step = PlaySteps.Preview; // признак показа выводится из шага (C1c-1)
                feature.StagePlay(PlaySteps.Countdown);
                Assert.Equal(3, feature.CountdownRemaining);
                Assert.True(feature.Paused);
                Assert.True(feature.PreviewMode);
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>Stage(Preview) (C1c-1): признак показа метод не пишет, его даёт шаг автомата;
        /// пауза и остаток отсчёта не меняются, шаг автомату ставит окно, этот метод его не пишет.</summary>
        [Fact]
        public void Stage_Preview_FlagComesFromStep()
        {
            Run((feature, _, host, flow) =>
            {
                host.CarrierStateValue.Halted = true;
                feature.CountdownRemaining = 2;
                feature.StagePlay(PlaySteps.Preview);
                Assert.False(feature.PreviewMode); // признак хода выводится из шага, а шаг этот метод не пишет
                Assert.True(feature.Paused); // остальные поля не меняются
                Assert.Equal(2, feature.CountdownRemaining);
                Assert.Empty(flow.Jumps);
                flow.Step = PlaySteps.Preview; // шаг ставит окно через AttemptFlow.Jump
                Assert.True(feature.PreviewMode);
            });
        }

        /// <summary>Шаг Final (B7c): признак итога проверка не ставит (итог показал настоящий метод
        /// ShowFinalOverlay), данные носителя — стоит: носитель на итоговом экране стоит (C1c-2);
        /// шаг автомата этот метод не пишет — его ведёт окно.</summary>
        [Fact]
        public void Stage_Final_SetsCarrierHalted_NoFlag()
        {
            Run((feature, _, host, flow) =>
            {
                host.CarrierStateValue.Halted = false; // носитель шёл
                feature.StagePlay(PlaySteps.Final);
                Assert.True(host.CarrierStateValue.Halted); // данные носителя по шагу
                Assert.True(feature.Paused); // вне ступени Play признак паузы читает данные носителя
                Assert.False(feature.FinalShown); // признак итога выводится из шага, а шаг этот метод не пишет
                Assert.Empty(flow.Jumps); // шаг автомата ведёт окно, этот метод его не пишет
            });
        }

        /// <summary>Шаги с суффиксом .Stop и чужое имя — ArgumentException, поля и шаг автомата не
        /// трогаются: паузу позой остановки ставит только автомат по строке (C1c-1: меню паузы и
        /// экраны паузы принимаются, их ставят проверки и снимки).</summary>
        [Fact]
        public void Stage_StopSuffixAndForeignStep_Throw()
        {
            Run((feature, _, host, flow) =>
            {
                Assert.Throws<ArgumentException>(() => feature.StagePlay(PlaySteps.PauseMenu + PlaySteps.StopSuffix));
                Assert.Throws<ArgumentException>(() => feature.StagePlay(PlaySteps.Paused + PlaySteps.StopSuffix));
                Assert.Throws<ArgumentException>(() => feature.StagePlay("чужой-шаг"));
                Assert.False(feature.Paused);
                Assert.False(feature.PreviewMode);
                Assert.Equal(0, feature.CountdownRemaining);
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>Шаги, где носитель стоит (C1c-1): ожидание начальной позы, меню паузы и экраны
        /// паузы принимаются — их ставят проверки и снимки перед прямым открытием вида. Метод ставит
        /// только паузу, остальные поля не меняются, шаг автомата не пишет; признак меню читается
        /// из шага, который ставит окно.</summary>
        [Theory]
        [InlineData(PlaySteps.WaitStartPose)]
        [InlineData(PlaySteps.PauseMenu)]
        [InlineData(PlaySteps.PauseCamera)]
        [InlineData(PlaySteps.PauseViews)]
        public void Stage_StandingSteps_SetOnlyPaused(string step)
        {
            Run((feature, _, host, flow) =>
            {
                feature.StagePlay(step);
                Assert.True(feature.Paused);
                Assert.False(feature.PreviewMode); // признак выводится из шага, а шаг этот метод не пишет
                Assert.Equal(0, feature.CountdownRemaining);
                Assert.Empty(flow.Jumps); // шаг автомата ведёт окно, этот метод его не пишет
            });
        }
    }
}
