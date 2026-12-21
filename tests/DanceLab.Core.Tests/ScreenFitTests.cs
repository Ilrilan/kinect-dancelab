// T111f8o: тесты ядра — «экран помещается в сетку» (specs/player/trial-layout-gesture.md,
// S141, «Считалка»): ScreenFit.Fits — перенос ScreenFits из окна (T111f8).

using System.Collections.Generic;
using DanceLab.Core.Gestures;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Gestures (T111f8o): правило «экран помещается в сетку».</summary>
    public class ScreenFitTests
    {
        /// <summary>(1) Пустой список зон: проверка проходит.</summary>
        [Fact]
        public void EmptyZones_Fit()
        {
            Assert.True(ScreenFit.Fits(new List<Zone>(), 780.0));
        }

        /// <summary>(2) Целей больше MaxTargets — проверка не проходит, независимо от самих зон.</summary>
        [Fact]
        public void MoreThanMaxTargets_DoesNotFit()
        {
            var zones = new List<Zone>();
            for (var i = 0; i <= GestureTargetsMath.MaxTargets; i++)
            {
                zones.Add(new Zone(0.0, 470.0, 300.0, 300.0));
            }

            Assert.True(zones.Count > GestureTargetsMath.MaxTargets);
            Assert.False(ScreenFit.Fits(zones, 780.0));
        }

        /// <summary>(3) Зона шапки (у верхнего края, Y не больше 0,5) не считается: сжатая
        /// шапка проверке не мешает, а та же сжатая зона в основном поле — мешает.</summary>
        [Fact]
        public void HeaderZone_NotCounted()
        {
            var header = new List<Zone> { new Zone(0.0, 0.0, 40.0, 40.0) };
            Assert.True(ScreenFit.Fits(header, 780.0)); // сжатая зона шапки не мешает

            var mainField = new List<Zone> { new Zone(0.0, 470.0, 40.0, 40.0) };
            Assert.False(ScreenFit.Fits(mainField, 780.0)); // та же сжатая зона в основном поле мешает
        }

        /// <summary>(4) Сжатая зона основного поля (сторона меньше 0,25 H = 195) — проверка не проходит.</summary>
        [Fact]
        public void CompressedMainFieldZone_DoesNotFit()
        {
            var zones = new List<Zone>
            {
                new Zone(0.0, 470.0, 400.0, 300.0),
                new Zone(410.0, 470.0, 40.0, 300.0), // ширина меньше 0,25 H = 195
            };
            Assert.False(ScreenFit.Fits(zones, 780.0));
        }

        /// <summary>(5) Нормальные зоны основного поля — проверка проходит.</summary>
        [Fact]
        public void NormalMainFieldZones_Fit()
        {
            var zones = new List<Zone>
            {
                new Zone(20.0, 470.0, 300.0, 300.0),
                new Zone(340.0, 470.0, 300.0, 300.0),
                new Zone(660.0, 470.0, 300.0, 300.0),
            };
            Assert.True(ScreenFit.Fits(zones, 780.0));
        }
    }
}
