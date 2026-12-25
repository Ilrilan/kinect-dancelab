using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class AttemptPlaybackTests
    {

        /// <summary>Факт 6: ResumeFromPause без отметки отката зовёт TogglePlay — выход по охране носителя, ничего не пишет;
        /// шаг PauseMenu без суффикса .Stop отметки отката не несёт (C1c-1).</summary>
        [Fact]
        public void ResumeFromPause_WithoutRollback_IsQuiet() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            flow.Step = PlaySteps.PauseMenu; // пауза без позы остановки: шаг без суффикса .Stop
            playback.ResumeFromPause();
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
            Assert.False(flags.ResumeCountdown);
            Assert.False(flags.StopPoseRollback);
        });

        /// <summary>Факт (B1): действие Pause — пауза с меню паузы: отметка отката снята,
        /// носитель на паузе, меню открыто, кнопка синхронна; шага нет: его пишет автомат.</summary>
        [Fact]
        public void Pause_OpensMenu_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            flow.Step = PlaySteps.PauseMenu; // строка Pause ведёт в PauseMenu до действия
            playback.Pause();
            Assert.True(carrier.Halted);
            Assert.False(flags.StopPoseRollback);
            Assert.True(flags.PauseMenuOpen);
            Assert.Contains("SetPauseMenu True", view.Calls);
            Assert.Contains("SetPlayButton True", view.Calls);
        });

        /// <summary>Факт (B1): действие Resume — продолжение с места: отметка отката снята,
        /// меню закрыто, носитель пущен (вызовы вида и владельца); шага нет.</summary>
        [Fact]
        public void Resume_PlaysFromPlace_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            flow.Step = PlaySteps.Playing; // строка Resume ведёт в Playing до действия: отметку отката и меню снимает шаг
            playback.Resume();
            Assert.False(carrier.Halted);
            Assert.False(flags.StopPoseRollback); // ResumePrep
            Assert.False(flags.PauseMenuOpen);
            Assert.Contains("ClosePauseCameraScreensCore", owner.Calls);
            Assert.Contains("SetPlayButton False", view.Calls);
        });

        /// <summary>Факт (B1): действие ResumeTail — часы хвоста пущены со скоростью владельца,
        /// отметка снята, меню закрыто; шага нет.</summary>
        [Fact]
        public void ResumeTail_RestoresTailClock_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            flow.Step = PlaySteps.Playing; // строка ResumeTail ведёт в Playing до действия: отметку отката и меню снимает шаг
            playback.ResumeTail();
            Assert.False(carrier.Halted);
            Assert.False(flags.StopPoseRollback);
            Assert.False(flags.PauseMenuOpen);
            Assert.Equal(owner.SpeedFactor, owner.TailClock.LastRate); // часы хвоста идут (S4, T98c)
        });

        /// <summary>Факт (B1): действие ResumeWithRollback — прежний путь «Продолжить» с откатом:
        /// отметка снимается, отсчёт «Приготовиться» 3 с без пуска; шага нет.</summary>
        [Fact]
        public void ResumeWithRollback_CountdownPrepare_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            flow.Step = PlaySteps.Prepare; // строка ResumeWithRollback ведёт в Prepare до действия: отметку отката снимает шаг, шаг даёт «Приготовиться»
            playback.ResumeWithRollback();
            Assert.False(flags.StopPoseRollback); // отметка снята шагом (S102)
            Assert.True(flags.ResumeCountdown);
            Assert.Equal(3, state.CountdownRemaining);
            Assert.True(carrier.Halted); // пуска нет: отсчёт «Приготовиться» (S102)
            Assert.Contains("ShowPrepare Приготовиться", view.Calls);
        });

        /// <summary>Факт (B1): действия PrepareEnd, PrepareEndTail и PrepareEndHalted — конец
        /// отсчёта «Приготовиться» без шага: остаток обнулён, отметку «Приготовиться» снимает шаг,
        /// куда строка ведёт автомат до действия (C1c-1); Tail пускает часы хвоста, Halted не
        /// пускает трек (остаётся на паузе).</summary>
        [Fact]
        public void PrepareEnd_andTail_andHalted_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            flow.Step = PlaySteps.Prepare; state.CountdownRemaining = 1; // шёл отсчёт «Приготовиться»
            flow.Step = PlaySteps.Playing; // строка PrepareEnd ведёт в Playing до действия
            playback.PrepareEnd();
            Assert.Equal(0, state.CountdownRemaining);
            Assert.False(flags.ResumeCountdown); // отметка «Приготовиться» снята
            Assert.False(carrier.Halted); // обычный пуск
            Assert.Contains("ShowPrepare null", view.Calls);

            carrier.Halted = true; flow.Step = PlaySteps.Prepare; state.CountdownRemaining = 1;
            flow.Step = PlaySteps.Playing; // строка PrepareEndTail ведёт в Playing до действия
            playback.PrepareEndTail();
            Assert.Equal(0, state.CountdownRemaining);
            Assert.False(carrier.Halted);
            Assert.Equal(owner.SpeedFactor, owner.TailClock.LastRate); // часы хвоста

            carrier.Halted = true; flow.Step = PlaySteps.Prepare; state.CountdownRemaining = 1;
            flow.Step = PlaySteps.Paused; // строка PrepareEndHalted (носитель закрыт) ведёт в Paused до действия
            playback.PrepareEndHalted();
            Assert.Equal(0, state.CountdownRemaining);
            Assert.True(carrier.Halted); // носитель не открыт: пуск не нужен
        });

        /// <summary>Факт (B1): путь RestartFromEnd — подготовка продолжения и пуск с нуля через
        /// шов владельца RestartFromZeroByEffect (зовёт restart.Restart задачи B2; сам путь фичи
        /// ведёт факт координатора Final | Press PlayPause на конце); шага нет.</summary>
        [Fact]
        public void RestartFromEnd_CallsRestartByEffect_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            playback.PrepareEndRestart(); // тот же шов, что у RestartFromEnd фичи
            Assert.Contains("RestartFromZeroByEffect", owner.Calls);
            Assert.False(flags.PauseMenuOpen); // ResumePrep
        });

        /// <summary>Факт (B3): действие PauseFromStopPose — пауза с отметкой отката и меню,
        /// кнопка синхронна; шага нет: его пишет автомат.</summary>
        [Fact]
        public void PauseFromStopPose_SetsRollback_NoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            flow.Step = PlaySteps.PauseMenu + PlaySteps.StopSuffix; // строка позы остановки ведёт в PauseMenu.Stop до действия
            playback.PauseFromStopPose();
            Assert.True(carrier.Halted);
            Assert.True(flags.StopPoseRollback);
            Assert.True(flags.PauseMenuOpen);
            Assert.Contains("SetPlayButton True", view.Calls);
        });
    }
}
