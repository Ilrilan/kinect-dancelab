// B7a: безоконная проверка программных входов попытки (specs/player/trial-architecture-change.md,
// задача B7a): вход в показ и вход в попытку по программе заканчиваются программным переходом
// (NoteProgram: шаг и причина), ResetForNewRecord и PreviewEnded пишут только данные, шага нет.
// LeaveToPreGame шага не пишет: следом окно меняет ступень. Сводка фичи — как в AttemptStageTests
// (заглушки IAttemptView/IAttemptHost, STA-поток), окно не создаётся.

using System;
using System.Linq;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Программные входы попытки: известный шаг пишется программным переходом, остальные — только данные.</summary>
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
                var feature = new AttemptFeature(host, view, null, new RestartState(), host.CarrierStateValue, host.MediaValue, host.Media2Value,
                    host.SpeedMediaValue, host.FollowerValue, host.PlayerPickerValue,
                    host.SoloBodyValue, host.DuoPlayersValue, host.StopPoseTrackersValue, host.StopPoseParamsValue,
                    host.CountdownTimerValue, () => new StubAttemptCard(), () => new StubAttemptMedia(),
                    () => new StubAttemptHistory(), () => new StubAttemptLogin(), () => new StubAttemptViews(),
                    () => new StubAttemptScene(), flow);
                body(feature, view, host, flow);
            });
        }

        /// <summary>ResetForNewRecord на ступени Play: только данные, шага нет (B7a).</summary>
        [Fact]
        public void ResetForNewRecord_OnPlayStage_NoStep()
        {
            Run((feature, _, host, flow) =>
            {
                flow.Step = PlaySteps.Playing; // фича «на ступени»
                host.CarrierStateValue.Halted = true; // носитель стоял
                ((IAttemptActions)feature).ResetForNewRecord();
                Assert.False(host.CarrierStateValue.Halted); // пауза носителя снята: это данные носителя, шаг их не выводит
                Assert.Empty(flow.Jumps);
                Assert.Empty(flow.ProgramNotes);
            });
        }

        /// <summary>ResetForNewRecord вне ступени: только данные о носителе, шага нет.</summary>
        [Fact]
        public void ResetForNewRecord_OutsideStage_NoStep()
        {
            Run((feature, _, host, flow) =>
            {
                host.CarrierStateValue.Halted = true;
                ((IAttemptActions)feature).ResetForNewRecord();
                Assert.False(feature.Paused); // вне ступени Play признак паузы читает данные носителя
                Assert.Empty(flow.Jumps);
                Assert.Empty(flow.ProgramNotes);
            });
        }

        /// <summary>BeginPreview на ступени Play: программный переход в шаг Preview с причиной «показ»,
        /// записей шага нет (B7a).</summary>
        [Fact]
        public void BeginPreview_OnPlayStage_NotesProgramTransitionToPreview()
        {
            Run((feature, _, _, flow) =>
            {
                flow.Step = PlaySteps.Playing; // фича «на ступени»
                ((IAttemptActions)feature).BeginPreview();
                Assert.True(feature.PreviewMode);
                Assert.Equal(new[] { PlaySteps.Preview }, flow.ProgramNotes.Select(p => p.Step).ToArray());
                Assert.Equal("показ", flow.ProgramNotes[0].Reason);
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>BeginPreview из библиотеки: тот же программный переход — вход в показ всегда ведёт
        /// в шаг Preview, автомат попадает на ступень Play записью координатора (B7a).</summary>
        [Fact]
        public void BeginPreview_FromLibrary_NotesProgramTransitionToPreview()
        {
            Run((feature, _, _, flow) =>
            {
                ((IAttemptActions)feature).BeginPreview();
                Assert.True(feature.PreviewMode);
                Assert.Equal(new[] { PlaySteps.Preview }, flow.ProgramNotes.Select(p => p.Step).ToArray());
                Assert.Equal("показ", flow.ProgramNotes[0].Reason);
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>PreviewEnded на ступени Play: только вид, шага нет (B7a): цель строки задаёт
        /// автомат до действия, поэтому признак показа к моменту действия уже снят (C1c-1).</summary>
        [Fact]
        public void PreviewEnded_OnPlayStage_NoStep()
        {
            Run((feature, _, _, flow) =>
            {
                flow.Step = PlaySteps.Preview; // фича «на ступени»: показ идёт
                Assert.True(feature.PreviewMode);
                flow.Step = string.Empty; // автомат уже ведёт на экран после показа: цель строки PreGame.PreviewDone
                ((IAttemptActions)feature).PreviewEnded();
                Assert.False(feature.PreviewMode);
                Assert.Empty(flow.Jumps);
                Assert.Empty(flow.ProgramNotes);
            });
        }

        /// <summary>PreviewEnded вне ступени: только данные о носителе, шага нет.</summary>
        [Fact]
        public void PreviewEnded_OutsideStage_NoStep()
        {
            Run((feature, _, _, flow) =>
            {
                ((IAttemptActions)feature).PreviewEnded();
                Assert.False(feature.PreviewMode);
                Assert.Empty(flow.Jumps);
                Assert.Empty(flow.ProgramNotes);
            });
        }

        /// <summary>Вход в попытку по программе без ожидания позы: программный переход в шаг Countdown
        /// до тела (C1c-2), записей шага нет (B7a, S14).</summary>
        [Fact]
        public void StartAttempt_WithoutGate_NotesProgramTransitionToCountdown()
        {
            Run((feature, _, host, flow) =>
            {
                host.ReadStep = () => flow.Step; // шаг в момент, когда тело читает у окна длительность отсчёта
                host.MediaValue.LoadedBehavior = System.Windows.Controls.MediaState.Manual; // старт останавливает носитель безусловно (C1c-2)
                feature.StartAttempt();
                Assert.Equal(new[] { PlaySteps.Countdown }, flow.ProgramNotes.Select(p => p.Step).ToArray());
                Assert.Equal("попытка: старт", flow.ProgramNotes[0].Reason);
                Assert.Equal(PlaySteps.Countdown, host.BodySteps[0]); // шаг написан до тела
                Assert.Empty(flow.Jumps);
            });
        }

        /// <summary>Вход в попытку по программе с ожиданием позы (суррогат сессии): программный
        /// переход в шаг WaitStartPose до тела (B7a, S104, C1c-2).</summary>
        [Fact]
        public void StartAttempt_WithGate_NotesProgramTransitionToWaitStartPose()
        {
            Run((feature, _, host, flow) =>
            {
                host.ReadStep = () => flow.Step; // шаг в момент, когда тело читает у окна часы
                host.MediaValue.LoadedBehavior = System.Windows.Controls.MediaState.Manual; // старт останавливает носитель безусловно (C1c-2)
                host.StartGateSessionDemoValue = true;
                feature.StartAttempt();
                Assert.Equal(new[] { PlaySteps.WaitStartPose }, flow.ProgramNotes.Select(p => p.Step).ToArray());
                Assert.Equal(PlaySteps.WaitStartPose, host.BodySteps[0]); // шаг написан до тела
                Assert.Equal("попытка: ожидание начальной позы", flow.ProgramNotes[0].Reason);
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
                feature.SetPauseMenu(true); // меню открыто (S103); шаг вход не пишет (B7d-1)
                flow.Jumps.Clear(); // факт — сам LeaveToPreGame: записей после него быть не должно
                view.Calls.Clear();
                ((IAttemptActions)feature).LeaveToPreGame();
                Assert.False(feature.PauseMenuOpen);
                Assert.Empty(flow.Jumps); // записи шага нет
            });
        }
    }
}
