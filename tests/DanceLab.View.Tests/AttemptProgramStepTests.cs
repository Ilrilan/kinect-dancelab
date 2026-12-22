// T111f3c1b: безоконная проверка шага на программных переходах ступени Play, которых нет
// в таблице (specs/player/trial-play-states.md, этап T111f3c1, часть 2): ResetForNewRecord,
// BeginPreview и PreviewEnded на ступени Play пишут шаг в конце группы записей; вне ступени
// StepTo молчит — только данные о носителе. LeaveToPreGame шага не пишет: следом окно меняет
// ступень. Сводка фичи — как в AttemptStageTests (заглушки IAttemptView/IAttemptHost,
// STA-поток), окно не создаётся.

using System;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Программные переходы попытки: на ступени пишут шаг, вне её — нет.</summary>
    public class AttemptProgramStepTests
    {
        /// <summary>Фича с заглушками и двойником потока, создаётся и вызывается в одном STA-потоке
        /// (владение WPF) — та же сводка, что в AttemptStageTests.Run.</summary>
        private static void Run(Action<AttemptFeature, StubAttemptView, StubAttemptHost, StubAttemptFlow> body)
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var host = new StubAttemptHost();
                host.SetupWpf();
                var flow = new StubAttemptFlow();
                var feature = new AttemptFeature(host, view, null, host.MediaValue, host.Media2Value,
                    host.SpeedMediaValue, host.FollowerValue, host.PlayerPickerValue,
                    host.SoloBodyValue, host.DuoPlayersValue, host.StopPoseTrackersValue, host.StopPoseParamsValue,
                    host.CountdownTimerValue, () => new StubAttemptCard(), () => new StubAttemptMedia(),
                    () => new StubAttemptHistory(), () => new StubAttemptLogin(), () => new StubAttemptViews(),
                    () => new StubAttemptScene(), flow);
                body(feature, view, host, flow);
            });
        }

        /// <summary>ResetForNewRecord на ступени Play: группа записей кончается шагом по полям.</summary>
        [Fact]
        public void ResetForNewRecord_OnPlayStage_WritesStep()
        {
            Run((feature, _, _, flow) =>
            {
                flow.Step = PlaySteps.Playing; // фича «на ступени»
                feature.Paused = true;
                ((IAttemptActions)feature).ResetForNewRecord();
                Assert.False(feature.Paused);
                Assert.Equal(new[] { PlaySteps.Playing }, flow.Jumps); // пауза снята: шаг Playing
            });
        }

        /// <summary>ResetForNewRecord вне ступени: только данные о носителе, шага нет.</summary>
        [Fact]
        public void ResetForNewRecord_OutsideStage_NoStep()
        {
            Run((feature, _, _, flow) =>
            {
                feature.Paused = true;
                ((IAttemptActions)feature).ResetForNewRecord();
                Assert.False(feature.Paused);
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>BeginPreview на ступени Play: шаг входа в показ.</summary>
        [Fact]
        public void BeginPreview_OnPlayStage_WritesPreviewStep()
        {
            Run((feature, _, _, flow) =>
            {
                flow.Step = PlaySteps.Playing; // фича «на ступени»
                ((IAttemptActions)feature).BeginPreview();
                Assert.True(feature.PreviewMode);
                Assert.Equal(new[] { PlaySteps.Preview }, flow.Jumps);
            });
        }

        /// <summary>BeginPreview из библиотеки: автомат ещё вне ступени — шага нет (правило
        /// границы координатора переведёт его по записанным флагам).</summary>
        [Fact]
        public void BeginPreview_FromLibrary_NoStep()
        {
            Run((feature, _, _, flow) =>
            {
                ((IAttemptActions)feature).BeginPreview();
                Assert.True(feature.PreviewMode);
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>PreviewEnded на ступени Play: группа записей кончается шагом по полям.</summary>
        [Fact]
        public void PreviewEnded_OnPlayStage_WritesStep()
        {
            Run((feature, _, _, flow) =>
            {
                flow.Step = PlaySteps.Preview; // фича «на ступени»
                feature.PreviewMode = true;
                ((IAttemptActions)feature).PreviewEnded();
                Assert.False(feature.PreviewMode);
                Assert.Equal(new[] { PlaySteps.Playing }, flow.Jumps); // показ выключен: шаг Playing
            });
        }

        /// <summary>PreviewEnded вне ступени: только данные о носителе, шага нет.</summary>
        [Fact]
        public void PreviewEnded_OutsideStage_NoStep()
        {
            Run((feature, _, _, flow) =>
            {
                feature.PreviewMode = true;
                ((IAttemptActions)feature).PreviewEnded();
                Assert.False(feature.PreviewMode);
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>LeaveToPreGame шага не пишет и на ступени: следом окно меняет ступень.</summary>
        [Fact]
        public void LeaveToPreGame_OnPlayStage_NoStep()
        {
            Run((feature, view, _, flow) =>
            {
                flow.Step = PlaySteps.Playing; // фича «на ступени»
                feature.SetPauseMenu(true); // открытие меню само пишет шаг (S103)
                flow.Jumps.Clear(); // факт — сам LeaveToPreGame: записей после него быть не должно
                view.Calls.Clear();
                ((IAttemptActions)feature).LeaveToPreGame();
                Assert.Contains("SetPauseMenu False", view.Calls); // меню закрыто видом: признак читается из шага (T111f3c2b), следом ступень сменит окно
                Assert.Empty(flow.Jumps); // записи шага нет
            });
        }
    }
}
