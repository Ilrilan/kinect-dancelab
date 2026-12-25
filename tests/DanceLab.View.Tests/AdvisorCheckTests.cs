// Поверхность AdvisorCheck.Sec (T111f8sg6, вынесен из Program.cs): инвариантный формат
// секунд с одной десятой. Сам Run требует установленной локальной модели советов,
// поэтому без окна тестируется только чистый форматтер.
using System.Diagnostics;
using System.Threading;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class AdvisorCheckTests
    {
        [Fact]
        public void Sec_FreshStopwatch_Zero()
        {
            Assert.Equal("0.0", AdvisorCheck.Sec(new Stopwatch()));
        }

        [Fact]
        public void Sec_RoundsToOneDecimal()
        {
            var sw = Stopwatch.StartNew();
            Thread.Sleep(170);
            sw.Stop();
            Assert.Equal("0.2", AdvisorCheck.Sec(sw));
        }

        [Fact]
        public void Sec_InvariantDecimalSeparator()
        {
            var sw = Stopwatch.StartNew();
            sw.Stop();
            var text = AdvisorCheck.Sec(sw);
            Assert.True(text.Length >= 3);
            Assert.Equal('.', text[text.Length - 2]);
        }
    }
}
