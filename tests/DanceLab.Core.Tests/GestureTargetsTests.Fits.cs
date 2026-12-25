using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using Xunit;
using static DanceLab.Core.Tests.GestureTargetsHelpers;

namespace DanceLab.Core.Tests
{
    public partial class GestureTargetsTests
    {

        [Fact]
        public void Fits_NineZonesOfGrid3x3_True()
        {
            // Девять зон 195 на 195 с шагом 273 (зона плюс зазор), центры в окне 1320 на 780.
            var zones = new List<Zone>();
            double[] xs = { 387.0, 660.0, 933.0 };
            double[] ys = { 117.0, 390.0, 663.0 };
            foreach (var y in ys)
            {
                foreach (var x in xs)
                {
                    zones.Add(new Zone(x - MinSide / 2.0, y - MinSide / 2.0, MinSide, MinSide));
                }
            }

            Assert.True(GestureTargetsMath.Fits(zones, Height));
        }

        [Fact]
        public void Build_Grid3x3OfButtons_FitsTrue()
        {
            // Кнопки 100 на 50 на сетке с шагом 273: зазор между зонами ровно 78, зоны не подрезаются.
            var bounds = new List<Zone>();
            double[] xs = { 387.0, 660.0, 933.0 };
            double[] ys = { 117.0, 390.0, 663.0 };
            foreach (var y in ys)
            {
                foreach (var x in xs)
                {
                    bounds.Add(new Zone(x - 50.0, y - 25.0, 100.0, 50.0));
                }
            }

            var zones = GestureTargetsMath.Build(bounds, Width, Height);

            Assert.Equal(9, zones.Count);
            foreach (var zone in zones)
            {
                Assert.True(Math.Abs(zone.Width - MinSide) <= Eps, "ширина зоны сетки " + zone.Width);
                Assert.True(Math.Abs(zone.Height - MinSide) <= Eps, "высота зоны сетки " + zone.Height);
            }

            Assert.True(GestureTargetsMath.Fits(zones, Height));
        }

        [Fact]
        public void Fits_ThirteenZones_TrueByCount()
        {
            // Тринадцать зон 195 на 195, разнесённые шире любого окна: ровно MaxTargets —
            // 12 плюс кнопка «Нет» в шапке (S155); по числу проходят; ширина окна в Fits не входит.
            var zones = new List<Zone>();
            for (var i = 0; i < 13; i++)
            {
                zones.Add(new Zone(i * 1000.0, 0.0, MinSide, MinSide));
            }

            Assert.Equal(13, zones.Count);
            Assert.True(GestureTargetsMath.Fits(zones, Height));
        }

        [Fact]
        public void Fits_FourteenZones_FalseByCount()
        {
            // Четырнадцать зон 195 на 195: больше MaxTargets (13 с кнопкой «Нет», S155).
            var zones = new List<Zone>();
            for (var i = 0; i < 14; i++)
            {
                zones.Add(new Zone(i * 1000.0, 0.0, MinSide, MinSide));
            }

            Assert.Equal(14, zones.Count);
            Assert.False(GestureTargetsMath.Fits(zones, Height));
        }

        [Fact]
        public void Fits_RowOfButtonsWithStep40_False()
        {
            // Десять кнопок 100 на 50 с шагом 40: зоны подрезаются зазором ниже минимальной стороны.
            var bounds = new List<Zone>();
            for (var i = 0; i < 10; i++)
            {
                bounds.Add(new Zone(100.0 + i * 40.0, 365.0, 100.0, 50.0));
            }

            var zones = GestureTargetsMath.Build(bounds, Width, Height);

            Assert.False(GestureTargetsMath.Fits(zones, Height));
        }
    }
}