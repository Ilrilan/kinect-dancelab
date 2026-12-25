using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Поверхность ReplayDebugText (T111f8sl5): строка отладки игры по записи (T111b) —
    /// «запись: файл · секунда с из длительность · людей в кадре: N», числа в инвариантной
    /// культуре с одним знаком после точки. Вынесено из MainWindow.Capture.cs
    /// (формат статусной строки в UpdateReplayDebug).</summary>
    public class ReplayDebugTextTests
    {
        [Fact]
        public void Format_UsesInvariantCultureOneDecimal()
        {
            Assert.Equal("запись: rec.bin · 12.3 с из 45.6 · людей в кадре: 3",
                ReplayDebugText.Format("rec.bin", 12.34, 45.6, 3));
        }

        [Fact]
        public void Format_RoundsSecToOneDecimal()
        {
            Assert.Equal("запись: a.bin · 1.3 с из 0.0 · людей в кадре: 0",
                ReplayDebugText.Format("a.bin", 1.26, 0.0, 0));
        }

        [Fact]
        public void Format_ZeroSecAndPeopleCount()
        {
            Assert.Equal("запись: x.bin · 0.0 с из 100.0 · людей в кадре: 12",
                ReplayDebugText.Format("x.bin", 0.0, 100.0, 12));
        }
    }
}
