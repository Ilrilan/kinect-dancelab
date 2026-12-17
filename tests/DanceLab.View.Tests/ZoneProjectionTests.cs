using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Тесты математики зоны игрока (specs/player/trial-duel.md, Contract 2, S5, T107f):
    /// AxisCenterX — игрок в корне эталона даёт ось в середине зоны, сдвиг игрока по
    /// горизонтали уводит ось на 0,5 · масштаб от середины в сторону большего x, глубина
    /// дальше/ближе эталона даёт перспективный множитель 0,8 и 4/3, глубина за камерой
    /// не делит на ноль; ZoneScale — отношение высот с потолком в масштабе центра.
    /// Ожидания буквальные.
    /// </summary>
    public class ZoneProjectionTests
    {
        [Fact]
        public void PlayerAtReferenceRoot_AxisIsZoneMiddle()
        {
            var frame = new ZoneFrame(scale: 200, floorY: 500, rootX: 0.3, rootZ: 2.5,
                referenceX: 0.3, referenceZ: 2.5);

            var axis = ZoneProjection.AxisCenterX(frame, zoneWidth: 640);

            Assert.Equal(320, axis, 12);
        }

        [Fact]
        public void PlayerHalfMeterAside_AxisShiftsByHalfMeterTimesScaleTowardGreaterX()
        {
            // Игрок на 0,5 м правее эталона (экранная ось холста растёт в сторону
            // меньшего мирового x, знак формулы — с плюсом): ось на 0,5 · масштаб
            // правее середины зоны
            var frame = new ZoneFrame(scale: 200, floorY: 500, rootX: 0.8, rootZ: 2.5,
                referenceX: 0.3, referenceZ: 2.5);

            var axis = ZoneProjection.AxisCenterX(frame, zoneWidth: 640);

            Assert.Equal(320 + 100, axis, 12);
        }

        [Fact]
        public void PlayerOneMeterFarther_PerspectiveFactorIsPointEight()
        {
            // f = 4 / (4 + 1) = 0,8: смещение по горизонтали сжимается до 0,8 · масштаб
            var frame = new ZoneFrame(scale: 200, floorY: 500, rootX: 0.8, rootZ: 3.5,
                referenceX: 0.3, referenceZ: 2.5);

            var axis = ZoneProjection.AxisCenterX(frame, zoneWidth: 640);

            Assert.Equal(320 + (0.5 * 0.8 * 200), axis, 12);
        }

        [Fact]
        public void PlayerOneMeterCloser_PerspectiveFactorIsFourThirds()
        {
            // f = 4 / (4 − 1) = 4/3: смещение по горизонтали растягивается до 4/3 · масштаб
            var frame = new ZoneFrame(scale: 200, floorY: 500, rootX: 0.8, rootZ: 1.5,
                referenceX: 0.3, referenceZ: 2.5);

            var axis = ZoneProjection.AxisCenterX(frame, zoneWidth: 640);

            Assert.Equal(320 + (0.5 * 4.0 / 3.0 * 200), axis, 12);
        }

        [Fact]
        public void DepthAtCameraPlane_DoesNotDivideByZero()
        {
            // Игрок ровно в плоскости камеры: знаменатель 4 + (0 − 4) = 0 — защита 1e-6,
            // результат конечен
            var frame = new ZoneFrame(scale: 200, floorY: 500, rootX: 0.8, rootZ: 0.0,
                referenceX: 0.3, referenceZ: 4.0);

            var axis = ZoneProjection.AxisCenterX(frame, zoneWidth: 640);

            Assert.False(double.IsInfinity(axis) || double.IsNaN(axis));
        }

        [Fact]
        public void EqualHeights_ZoneScaleIsCenterScale()
        {
            Assert.Equal(150, ZoneProjection.ZoneScale(centerScale: 150, zoneHeightPx: 400, centerHeightPx: 400), 12);
        }

        [Fact]
        public void ZoneBelowCenter_ScaleShrinksProportionally()
        {
            // Холст зоны вдвое ниже холста центра: масштаб вдвое меньше масштаба центра
            Assert.Equal(75, ZoneProjection.ZoneScale(centerScale: 150, zoneHeightPx: 200, centerHeightPx: 400), 12);
        }

        [Fact]
        public void ZoneAboveCenter_ScaleIsCenterScale()
        {
            // Холст зоны выше холста центра: масштаб не растёт, равен масштабу центра
            Assert.Equal(150, ZoneProjection.ZoneScale(centerScale: 150, zoneHeightPx: 500, centerHeightPx: 400), 12);
        }

        [Fact]
        public void NonPositiveZoneHeight_ScaleIsCenterScale()
        {
            Assert.Equal(150, ZoneProjection.ZoneScale(centerScale: 150, zoneHeightPx: 0, centerHeightPx: 400), 12);
            Assert.Equal(150, ZoneProjection.ZoneScale(centerScale: 150, zoneHeightPx: -20, centerHeightPx: 400), 12);
            Assert.Equal(150, ZoneProjection.ZoneScale(centerScale: 150, zoneHeightPx: double.NaN, centerHeightPx: 400), 12);
        }
    }
}
