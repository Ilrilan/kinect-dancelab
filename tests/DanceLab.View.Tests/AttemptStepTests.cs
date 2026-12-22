// T111f3c1a: безоконная проверка записи шага автомата фичей попытки (specs/player/trial-play-states.md,
// «Этап T111f3c1»): каждый вход одной группой записей флагов пишет один переход в конце группы —
// StepTo(Outcome(шаг по условиям метода)); вне ступени Play (flow.Step пуст у двойника) переходов нет.
// Двойник StubAttemptFlow записывает Jumps; сводка фичи — как в AttemptEventTests
// (заглушки IAttemptView/IAttemptHost, STA-поток), окно не создаётся. Сверку с линзой
// (расхождение «флаги разошлись») здесь не проверяем: у двойника линзы нет, она в AttemptFlowTests.

using System;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Шаг автомата, который пишет фича попытки: переходы входов по условиям методов.</summary>
    public class AttemptStepTests
    {
        /// <summary>Фича с заглушками и двойником потока, создаётся и вызывается в одном STA-потоке
        /// (владение WPF) — та же сводка, что в AttemptFeatureTests.Run.</summary>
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

        /// <summary>Вне ступени Play (Step пуст) переходов нет: граница контракта T111f3c1.</summary>
        [Fact]
        public void OutsidePlayStage_NoJumps()
        {
            Run((feature, _, _, flow) =>
            {
                feature.SetPauseMenu(true);
                feature.HideFinalOverlay();
                Assert.Empty(flow.Jumps);
            });
        }
        /// <summary>TogglePlay (B7d): совместимый вход шаг не пишет ни на паузе, ни при
        /// продолжении — на ступени Play в нужный шаг ведёт автомат по строке (S102).</summary>
        [Fact]
        public void TogglePlay_DoesNotWriteStep()
        {
            Run((feature, _, host, flow) =>
            {
                host.CarrierStateValue.MediaOk = true;
                host.MediaValue.LoadedBehavior = MediaState.Manual; // носителем управляет фича (S102)
                flow.Step = "Playing";
                feature.TogglePlay(); // пауза трека
                feature.TogglePlay(); // продолжение с места паузы
                Assert.Empty(flow.Jumps);
            });
        }
        /// <summary>FireStopPose (B7d): шаг не пишет — на шаге Playing паузу с суффиксом .Stop
        /// ведёт автомат действием PauseByStopPose (S102).</summary>
        [Fact]
        public void FireStopPose_DoesNotWriteStep()
        {
            Run((feature, _, host, flow) =>
            {
                host.CarrierStateValue.MediaOk = true;
                host.MediaValue.LoadedBehavior = MediaState.Manual; // носителем управляет фича (S102)
                flow.Step = "Playing";
                feature.FireStopPose(0);
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>PreviewEndByPose (B4): действие строки показа зовёт media.EndPreview(done: false)
        /// на прежнем месте (S106, T109o2); шага нет: его пишет автомат.</summary>
        [Fact]
        public void PreviewEndByPose_CallsMediaEndPreview_WritesNoStep()
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var host = new StubAttemptHost();
                host.SetupWpf();
                var flow = new StubAttemptFlow();
                var media = new StubAttemptMedia();
                var feature = new AttemptFeature(host, view, null, new RestartState(), host.CarrierStateValue, host.MediaValue, host.Media2Value,
                    host.SpeedMediaValue, host.FollowerValue, host.PlayerPickerValue,
                    host.SoloBodyValue, host.DuoPlayersValue, host.StopPoseTrackersValue, host.StopPoseParamsValue,
                    host.CountdownTimerValue, () => new StubAttemptCard(), () => media,
                    () => new StubAttemptHistory(), () => new StubAttemptLogin(), () => new StubAttemptViews(),
                    () => new StubAttemptScene(), flow);
                feature.PreviewMode = true;
                host.ClockSecondsValue = 12.5;
                feature.PreviewEndByPose();
                Assert.Equal(new[] { "EndPreview False 12.5" }, media.Calls); // конец показа (S106, T109o2)
                Assert.Empty(flow.Jumps); // шага нет: его пишет автомат
            });
        }

        /// <summary>RestartFromZero: без отсчёта и без ожидания → Playing, во время отсчёта →
        /// Countdown, через ожидание позы → WaitStartPose (S14, S104, T109m5).</summary>
        [Fact]
        public void RestartFromZero_Playing_Countdown_WaitStartPose()
        {
            Run((feature, _, host, flow) =>
            {
                flow.Step = "Playing";
                feature.RestartFromZero(); // таймер стоит, ожидания нет
                Assert.Equal(new[] { "Playing" }, flow.Jumps);
                host.StartGateSessionDemoValue = true; // суррогат сессии: ожидание включается (T109zg)
                feature.RestartFromZero(viaStartGate: true);
                Assert.Equal(new[] { "Playing", "WaitStartPose" }, flow.Jumps);
                host.CountdownTimerValue.Start(); // «Сначала» во время отсчёта перезапускает его (T109m5)
                feature.RestartFromZero();
                Assert.Equal(new[] { "Playing", "WaitStartPose", "Countdown" }, flow.Jumps);
            });
        }

        /// <summary>ResumeFromPause (B7d): шаг не пишет ни без отката, ни с откатом — на
        /// ступени Play продолжение ведёт автомат по строке (S102).</summary>
        [Fact]
        public void ResumeFromPause_DoesNotWriteStep()
        {
            Run((feature, _, host, flow) =>
            {
                host.CarrierStateValue.MediaOk = true;
                host.MediaValue.LoadedBehavior = MediaState.Manual; // носителем управляет фича (S102)
                feature.Paused = true;
                flow.Step = "PauseMenu";
                feature.ResumeFromPause();
                Assert.Empty(flow.Jumps);
                feature.Paused = true;
                feature.StopPoseRollback = true;
                flow.Step = "PauseMenu.Stop";
                feature.ResumeFromPause();
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>FinishPlayback (B7d): шаг не пишет — на ступени Play итог ведёт автомат
        /// по концу носителя (T20, S28).</summary>
        [Fact]
        public void FinishPlayback_DoesNotWriteStep()
        {
            Run((feature, _, _, flow) =>
            {
                flow.Step = "Playing";
                feature.FinishPlayback();
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>HideFinalOverlay (B7c): шаг не пишет ни на паузе, ни под карточкой с идущим
        /// треком — на ступени Play в нужный шаг ведёт автомат по строке.</summary>
        [Fact]
        public void HideFinalOverlay_DoesNotWriteStep()
        {
            Run((feature, _, _, flow) =>
            {
                feature.Paused = true;
                flow.Step = "PauseMenu";
                feature.HideFinalOverlay(); // на паузе
                feature.Paused = false;
                feature.HideFinalOverlay(); // под карточкой с идущим треком
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>Экраны паузы: «Ракурсы эталона» и возврат на экран положений шаг не пишут:
        /// с задачи B5 его пишет автомат по строке (S146, S148); пересылку виду покрывает
        /// AttemptPauseScreensTests.</summary>
        [Fact]
        public void PauseScreens_ViewsOpen_And_Close_DontWriteStep()
        {
            Run((feature, _, _, flow) =>
            {
                feature.OpenPauseViewsScreen();
                feature.ClosePauseViewsToCamera();
                Assert.Empty(flow.Jumps);
            });
        }
    }
}
