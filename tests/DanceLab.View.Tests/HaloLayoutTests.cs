using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты раскладки ореолов HaloLayout (T111f8sk3, S95): группы полосы и прочих
    /// целей, выбор цели по курсору с гистерезисом. Без окна; WPF-элементы в STA (StaRunner).</summary>
    public class HaloLayoutTests
    {
        private const double Width = 1320.0;

        private const double Height = 780.0;

        /// <summary>Минимальная сторона зоны: MinZoneFrac · height (S95).</summary>
        private const double MinSide = 195.0;

        /// <summary>Цель без раскладки: границы заданы напрямую, Tag — для группы полосы.</summary>
        private static GestureTarget Target(double x, double y, double w, double h, string? tag = null)
        {
            return new GestureTarget(new Button { Tag = tag }, new Rect(x, y, w, h));
        }

        [Fact]
        public void PlainZoneGrowsToMinSideKeepingOrder()
        {
            StaRunner.Run(() =>
            {
                var targets = new[] { Target(60, 300, 220, 64), Target(1040, 300, 220, 64) };
                var built = HaloLayout.Build(targets, Width, Height);
                Assert.Equal(2, built.Length);
                // обе зоны растут до минимальной стороны, центр на кнопке, порядок targets
                Assert.Equal(60.0, built[0].X);
                Assert.Equal(1040.0, built[1].X);
                Assert.Equal(MinSide, built[0].Height, 5);
                Assert.Equal(332.0 - (MinSide / 2.0), built[0].Y, 5);
            });
        }

        [Fact]
        public void StripZoneKeepsButtonWidth()
        {
            StaRunner.Run(() =>
            {
                // кнопка полосы (Tag «band-target», T110y1): ширина зоны по границам кнопки,
                // прочая цель той же ширины растёт до минимальной стороны
                var strip = HaloLayout.Build(new[] { Target(60, 300, 100, 64, "band-target") }, Width, Height);
                Assert.Equal(100.0, strip[0].Width, 5);
                var plain = HaloLayout.Build(new[] { Target(60, 300, 100, 64) }, Width, Height);
                Assert.Equal(MinSide, plain[0].Width, 5);
            });
        }

        [Fact]
        public void PickKeepPicksZoneUnderCursor()
        {
            StaRunner.Run(() =>
            {
                var targets = new[] { Target(60, 300, 220, 64) };
                var built = HaloLayout.Build(targets, Width, Height);
                // центр зоны кнопки (170, 332) — без прежнего выбора выбирается она
                var keep = HaloLayout.PickKeep(built, 170.0, 332.0, Height, -1);
                Assert.Equal(0, keep);
            });
        }

        [Fact]
        public void PickKeepHoldsWithinHysteresis()
        {
            StaRunner.Run(() =>
            {
                var targets = new[] { Target(60, 300, 220, 64) };
                var built = HaloLayout.Build(targets, Width, Height);
                // курсор чуть за правым краем ореола (280 + 5, меньше HystFrac · height = 11,7):
                // выбранный элемент держится
                var keep = HaloLayout.PickKeep(built, 285.0, 332.0, Height, 0);
                Assert.Equal(0, keep);
            });
        }

        [Fact]
        public void PickKeepDropsFarCursor()
        {
            StaRunner.Run(() =>
            {
                var targets = new[] { Target(60, 300, 220, 64) };
                var built = HaloLayout.Build(targets, Width, Height);
                var keep = HaloLayout.PickKeep(built, 1300.0, 700.0, Height, 0);
                Assert.Equal(-1, keep);
            });
        }

        [Fact]
        public void PickKeepSwitchesToZoneUnderCursor()
        {
            StaRunner.Run(() =>
            {
                var targets = new[] { Target(60, 300, 220, 64), Target(1040, 300, 220, 64) };
                var built = HaloLayout.Build(targets, Width, Height);
                // выбиралась левая цель, курсор встал в центр правой: выбор переходит
                var keep = HaloLayout.PickKeep(built, 1150.0, 332.0, Height, 0);
                Assert.Equal(1, keep);
            });
        }

        [Fact]
        public void PickKeepOutOfRangeIndexFallsToPick()
        {
            StaRunner.Run(() =>
            {
                var targets = new[] { Target(60, 300, 220, 64), Target(1040, 300, 220, 64) };
                var built = HaloLayout.Build(targets, Width, Height);
                var keep = HaloLayout.PickKeep(built, 170.0, 332.0, Height, 9);
                Assert.Equal(0, keep);
            });
        }
    }
}
