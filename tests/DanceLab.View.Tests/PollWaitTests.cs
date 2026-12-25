// T111f8sd9: безоконная проверка ожидания условия (выделено из Regression/Drivers.cs):
// истинное условие возвращается сразу, ложное — по таймауту с итоговой проверкой,
// условие, ставшее истинным в середине опроса, ловится до таймаута. Окно не создаётся.

using System;
using System.Diagnostics;
using System.Threading.Tasks;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Ожидание условия с таймаутом (PollWait), без окна.</summary>
    public class PollWaitTests
    {
        [Fact]
        public async Task Until_TrueImmediately_ReturnsTrue()
        {
            var reached = await PollWait.Until(() => true, TimeSpan.FromSeconds(5));

            Assert.True(reached);
        }

        [Fact]
        public async Task Until_False_TimesOutAndReturnsFalse()
        {
            var watch = Stopwatch.StartNew();

            var reached = await PollWait.Until(() => false, TimeSpan.FromMilliseconds(300));

            watch.Stop();
            Assert.False(reached);
            Assert.True(watch.ElapsedMilliseconds >= 300,
                "вышли раньше таймаута: " + watch.ElapsedMilliseconds + " мс");
        }

        [Fact]
        public async Task Until_ConditionTurnsTrue_WaitsForIt()
        {
            var calls = 0;

            var reached = await PollWait.Until(() => ++calls >= 2, TimeSpan.FromSeconds(5));

            Assert.True(reached);
            Assert.True(calls >= 2, "условие проверялось меньше двух раз: " + calls);
        }
    }
}
