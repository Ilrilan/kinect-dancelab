// T111f8sl10: входы экранов до игры (PlayEntries) без окна: тип строится с двойником потока
// StubAttemptFlow (признаки хода — из шага автомата, C1c-1), SplitOwner, соседними типами
// CarrierOps и PrepareCountdown с настоящими MediaElement без источника в STA-потоке;
// подготовка продолжения, меню и кнопка — счётчики обратных вызовов.

using System;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Входы PlayOrResume, ResumeFromPause и TogglePlay (T111f8sl10): маршрутизация
    /// по признакам хода, ветки зовут соседние типы и не дублируют тела; шаг входы не пишут.</summary>
    public sealed class PlayEntriesTests
    {
        private static void Run(Action<PlayEntries, StubAttemptView, SplitOwner, PlayState, CarrierState, StubAttemptFlow, SplitCalls> body)
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var state = new PlayState();
                var owner = new SplitOwner();
                var flow = new StubAttemptFlow(); // двойник потока: шаг ставит тест, как автомат до действия
                var carrier = new CarrierState();
                var flags = new AttemptFlags(flow, carrier);
                var media = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual }; // носителем управляет тело
                var media2 = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual };
                var speedMedia = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual };
                var timer = new DispatcherTimer();
                var calls = new SplitCalls();
                var carrierOps = new CarrierOps(media, media2, speedMedia, carrier, owner, () => calls.OpenMenu++, () => calls.UpdateButton++);
                var countdown = new PrepareCountdown(view, state, media, media2, timer, owner, () => calls.CloseMenu++);
                var entries = new PlayEntries(flags, state, media, owner, carrierOps, countdown, () => calls.ResumePrep++, () => calls.UpdateButton++);
                body(entries, view, owner, state, carrier, flow, calls);
            });
        }

        /// <summary>Факт: пауза без отметки отката — продолжение с места: подготовка, пуск
        /// носителя, кнопка; меню не открывается и отсчёт не заводится (S102).</summary>
        [Fact]
        public void PlayOrResume_PausedWithoutRollback_ResumesFromPlace()
        {
            Run((entries, view, owner, state, carrier, flow, calls) =>
            {
                owner.MediaOk = true;
                carrier.Halted = true;
                flow.Step = PlaySteps.PauseMenu; // пауза без позы остановки: шаг без суффикса .Stop (C1c-1)
                entries.PlayOrResume();
                Assert.False(carrier.Halted); // носитель пущен
                Assert.Equal(1, calls.ResumePrep);
                Assert.Equal(1, calls.UpdateButton);
                Assert.Equal(0, calls.OpenMenu);
                Assert.Equal(0, calls.CloseMenu); // отсчёт «Приготовиться» не заводится
            });
        }

        /// <summary>Факт: пауза позой остановки — откат: отсчёт «Приготовиться» 3 с, меню
        /// закрыто, пуска нет (S102).</summary>
        [Fact]
        public void PlayOrResume_PausedWithRollback_StartsCountdown()
        {
            Run((entries, view, owner, state, carrier, flow, calls) =>
            {
                carrier.Halted = true;
                flow.Step = PlaySteps.PauseMenu + PlaySteps.StopSuffix; // пауза позой остановки: отметка отката
                entries.PlayOrResume();
                Assert.Equal(3, state.CountdownRemaining);
                Assert.Equal(1, calls.CloseMenu); // меню уходит, идёт отсчёт
                Assert.Equal(0, calls.ResumePrep); // пуска нет: отсчёт «Приготовиться» (S102)
                Assert.Contains("ShowPrepare Приготовиться", view.Calls);
            });
        }

        /// <summary>Факт: TogglePlay на идущем треке — пауза: носитель стоит, меню открыто,
        /// кнопка синхронна (S102, S103).</summary>
        [Fact]
        public void TogglePlay_Playing_PausesCarrier()
        {
            Run((entries, view, owner, state, carrier, flow, calls) =>
            {
                owner.MediaOk = true;
                flow.Step = PlaySteps.Playing; // трек идёт: признак паузы ложен (C1c-2)
                entries.TogglePlay();
                Assert.True(carrier.Halted);
                Assert.Equal(1, calls.OpenMenu); // меню паузы открыто (S103)
                Assert.Equal(1, calls.UpdateButton);
            });
        }

        /// <summary>Факт: охраны TogglePlay — носитель не открыт и ожидание начальной позы:
        /// вход молчит, никаких вызовов (S104).</summary>
        [Fact]
        public void TogglePlay_Guards_Quiet()
        {
            Run((entries, view, owner, state, carrier, flow, calls) =>
            {
                entries.TogglePlay(); // носитель не открыт (MediaOk = false)
                Assert.Equal(0, calls.ResumePrep);
                Assert.Equal(0, calls.UpdateButton);
                Assert.Empty(owner.Calls);
                owner.MediaOk = true;
                flow.Step = PlaySteps.WaitStartPose; // ожидание начальной позы (S104)
                entries.TogglePlay();
                Assert.Equal(0, calls.UpdateButton);
                Assert.Empty(owner.Calls);
            });
        }

        /// <summary>Факт: «Продолжить» при ожидании начальной позы не работает, трек ждёт позу (S104).</summary>
        [Fact]
        public void ResumeFromPause_StartGate_Quiet()
        {
            Run((entries, view, owner, state, carrier, flow, calls) =>
            {
                carrier.Halted = true;
                flow.Step = PlaySteps.WaitStartPose; // ожидание начальной позы (S104)
                entries.ResumeFromPause();
                Assert.Equal(0, state.CountdownRemaining);
                Assert.Equal(0, calls.UpdateButton);
                Assert.Empty(owner.Calls);
            });
        }
    }
}
