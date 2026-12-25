// T111f8sd1: тесты одноразового таймера выгрузки AdvisorUnloadTimer (вынесен из
// AdvisorClient.cs): Start, Cancel и их повторения безопасны, до истечения интервала
// ни лога, ни колбэка остановки. Тик по истечении пяти минут не проверяется: без окна
// нет насоса сообщений Dispatcher, DispatcherTimer не тикает.

using System;
using System.Collections.Generic;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Таймер выгрузки AdvisorUnloadTimer (T111f8sd1): Start/Cancel и повторения
    /// не бросают исключений и не срабатывают раньше времени.</summary>
    public class AdvisorUnloadTimerTests
    {
        [Fact]
        public void Cancel_BeforeStart_NoThrowAndNoCallback()
        {
            var log = new List<string>();
            var unloaded = 0;
            var timer = new AdvisorUnloadTimer(TimeSpan.FromMinutes(5), log.Add, () => unloaded++);
            timer.Cancel();
            Assert.Empty(log);
            Assert.Equal(0, unloaded);
        }

        [Fact]
        public void Start_DoesNotFireImmediately()
        {
            var log = new List<string>();
            var unloaded = 0;
            var timer = new AdvisorUnloadTimer(TimeSpan.FromMinutes(5), log.Add, () => unloaded++);
            timer.Start();
            Assert.Empty(log);
            Assert.Equal(0, unloaded);
        }

        [Fact]
        public void StartCancelStart_RestartsWithoutPrematureUnload()
        {
            var log = new List<string>();
            var unloaded = 0;
            var timer = new AdvisorUnloadTimer(TimeSpan.FromMinutes(5), log.Add, () => unloaded++);
            timer.Start();
            timer.Cancel(); // раздел открыт снова: отсчёт сброшен
            timer.Start();
            Assert.Empty(log);
            Assert.Equal(0, unloaded);
        }
    }
}
