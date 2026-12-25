// T111f8sl10: отсчёт «Приготовиться» (PrepareCountdown) без окна: тип строится со
// StubAttemptView, SplitOwner (IPlaybackOwner) и настоящим DispatcherTimer в STA-потоке;
// носители — настоящие MediaElement без источника (MediaOk ставит тест); закрытие меню — счётчик.

using System;
using System.Windows.Controls;
using System.Windows.Threading;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Отсчёт «Приготовиться» (T111f8sl10): «Продолжить» с откатом на момент начала
    /// позы остановки (ResumeWithRollback) и конец отсчёта (PrepareEndCore).</summary>
    public sealed class PrepareCountdownTests
    {
        private static void Run(Action<PrepareCountdown, StubAttemptView, SplitOwner, PlayState, DispatcherTimer, SplitCalls> body)
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var state = new PlayState();
                var owner = new SplitOwner();
                var carrier = new CarrierState();
                var media = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual }; // носителем управляет тело
                var media2 = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual };
                var timer = new DispatcherTimer();
                var calls = new SplitCalls();
                var countdown = new PrepareCountdown(view, state, media, media2, timer, owner, () => calls.CloseMenu++);
                body(countdown, view, owner, state, timer, calls);
            });
        }

        /// <summary>Факт: продолжение с откатом — остаток 3, отсчёт перезапущен, меню уходит,
        /// диагностика и экраны ракурсов через владельца, текст «Приготовиться» показан (S102).</summary>
        [Fact]
        public void ResumeWithRollback_PrepareThreeSeconds()
        {
            Run((countdown, view, owner, state, timer, calls) =>
            {
                owner.MediaOk = true;
                owner.StopPoseStartClock = 5.5;
                countdown.ResumeWithRollback();
                Assert.Equal(3, state.CountdownRemaining);
                Assert.True(timer.IsEnabled); // отсчёт перезапущен
                Assert.Equal(1, calls.CloseMenu); // меню уходит, идёт отсчёт (T111f3c1a)
                Assert.Contains("RestartDiag продолжить-откат", owner.Calls);
                Assert.Contains("ClosePauseCameraScreensCore", owner.Calls);
                Assert.Contains("SetCountdown 3", view.Calls);
                Assert.Contains("ShowPrepare Приготовиться", view.Calls);
            });
        }

        /// <summary>Факт: откат у музыки (не видео) закрывает окно защиты часов
        /// (trial-sound.md, раздел 4): иначе защита вернёт носитель с точки отката.</summary>
        [Fact]
        public void ResumeWithRollback_MusicClosesClockGuard()
        {
            Run((countdown, view, owner, state, timer, calls) =>
            {
                owner.MediaOk = true;
                owner.VideoOk = false; // музыка
                countdown.ResumeWithRollback();
                Assert.True(owner.GuardReset); // окно защиты часов закрыто
            });
        }

        /// <summary>Факт: в игровом режиме оверлей отсчёта не ставится: отсчёт рисует игровой слой.</summary>
        [Fact]
        public void ResumeWithRollback_GameModeOverlayOff()
        {
            Run((countdown, view, owner, state, timer, calls) =>
            {
                owner.MediaOk = true;
                owner.UiMode = UiMode.Game;
                countdown.ResumeWithRollback();
                Assert.Contains("SetCountdownOverlay False", view.Calls);
            });
        }

        /// <summary>Факт: конец отсчёта — остаток обнулён, часы остановлены, число и текст
        /// «Приготовиться» скрыты, оверлей снят (B1).</summary>
        [Fact]
        public void PrepareEndCore_HidesCountdown()
        {
            Run((countdown, view, owner, state, timer, calls) =>
            {
                state.CountdownRemaining = 1;
                timer.Start(); // шёл отсчёт «Приготовиться»
                countdown.PrepareEndCore();
                Assert.Equal(0, state.CountdownRemaining);
                Assert.False(timer.IsEnabled);
                Assert.Contains("SetCountdownOverlay False", view.Calls);
                Assert.Contains("ShowCountdown null", view.Calls);
                Assert.Contains("ShowPrepare null", view.Calls);
            });
        }
    }
}
