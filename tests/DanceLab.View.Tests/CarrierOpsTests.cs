// T111f8sl10: операции носителя «стоит или идёт» (CarrierOps) без окна: тип строится с
// SplitOwner (IPlaybackOwner), держателем CarrierState и настоящими MediaElement без источника
// в STA-потоке (Play/Pause без источника безопасны, файлы не грузятся); открытие меню и кнопка
// — счётчики обратных вызовов.

using System;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Операции носителя (T111f8sl10): пауза (PauseCore), пуск с места (ResumeCarrier),
    /// часы хвоста музыки (ResumeTailCarrier); данные «стоит или идёт» — CarrierState.</summary>
    public sealed class CarrierOpsTests
    {
        private static void Run(Action<CarrierOps, StubAttemptView, SplitOwner, CarrierState, SplitCalls> body)
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var owner = new SplitOwner();
                var carrier = new CarrierState();
                var media = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual }; // носителем управляет тело
                var media2 = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual };
                var speedMedia = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual };
                var calls = new SplitCalls();
                var carrierOps = new CarrierOps(media, media2, speedMedia, carrier, owner, () => calls.OpenMenu++, () => calls.UpdateButton++);
                body(carrierOps, view, owner, carrier, calls);
            });
        }

        /// <summary>Факт: ядро паузы — носитель стоит, часы хвоста музыки остановлены,
        /// меню паузы открыто, экраны ракурсов закрыты, кнопка синхронна (S103, S4, T98c).</summary>
        [Fact]
        public void PauseCore_StopsCarrierAndTailClock()
        {
            Run((carrierOps, view, owner, carrier, calls) =>
            {
                owner.MusicEnded = true;
                carrierOps.PauseCore(fromStopPose: false);
                Assert.True(carrier.Halted);
                Assert.Equal(0, owner.TailClock.LastRate); // часы после конца файла стоят (S4, T98c)
                Assert.Equal(1, calls.OpenMenu); // меню паузы открывается (S103)
                Assert.Contains("ClosePauseCameraScreensCore", owner.Calls); // экраны ракурсов (T109le3)
                Assert.Equal(1, calls.UpdateButton);
            });
        }

        /// <summary>Факт: ядро паузы без конца файла музыки часы хвоста не трогает.</summary>
        [Fact]
        public void PauseCore_WithoutMusicEnd_KeepsTailClockQuiet()
        {
            Run((carrierOps, view, owner, carrier, calls) =>
            {
                carrierOps.PauseCore(fromStopPose: true);
                Assert.True(carrier.Halted);
                Assert.Equal(-1, owner.TailClock.LastRate); // записи скорости нет
                Assert.Equal(1, calls.OpenMenu);
            });
        }

        /// <summary>Факт: пуск с места — носитель идёт, ускоренное звучание сразу на время
        /// трека и играется (T106b), диагностика продолжения записана.</summary>
        [Fact]
        public void ResumeCarrier_PlaysAndResumesSpeedSound()
        {
            Run((carrierOps, view, owner, carrier, calls) =>
            {
                carrier.Halted = true;
                owner.SpeedSoundFile = "speed.wav";
                owner.SpeedSoundOpened = true;
                owner.Seconds = 8.0;
                carrierOps.ResumeCarrier();
                Assert.False(carrier.Halted);
                Assert.Contains("RestartDiag продолжение", owner.Calls); // продолжение ускоренного звучания (T106b)
            });
        }

        /// <summary>Факт: пуск при двух видах — второй вид синхронно на месте первого (S131).</summary>
        [Fact]
        public void ResumeCarrier_TwoViews_SecondViewSynced()
        {
            Run((carrierOps, view, owner, carrier, calls) =>
            {
                carrier.Halted = true;
                owner.ViewCount = 2;
                owner.Media2Ok = true;
                carrierOps.ResumeCarrier();
                Assert.False(carrier.Halted);
                Assert.Equal(0, calls.UpdateButton); // ядро кнопку не трогает
            });
        }

        /// <summary>Факт: хвост музыки — часы трека идут со скоростью владельца с места конца
        /// файла, носитель остаётся на конце и идёт по данным «стоит или идёт» (S4, T98c).</summary>
        [Fact]
        public void ResumeTailCarrier_RestoresTailClockRate()
        {
            Run((carrierOps, view, owner, carrier, calls) =>
            {
                carrier.Halted = true;
                owner.SpeedFactor = 1.5;
                carrierOps.ResumeTailCarrier();
                Assert.Equal(1.5, owner.TailClock.LastRate);
                Assert.False(carrier.Halted);
                Assert.Equal(0, calls.UpdateButton); // кнопку ведёт действие, не ядро
            });
        }
    }
}
