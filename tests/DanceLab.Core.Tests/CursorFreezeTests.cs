using System;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Поверхность вынесенной заморозки курсора (T111f8sa8): первый кадр выдаёт вход как есть,
    /// внутри полосы выданное заморожено, при выходе сдвигается к границе полосы (направление
    /// deadbandDeg, начало луча deadbandM), в покое подтягивание ограничено pullStepDeg, сброс
    /// заново инициализирует входом. Арифметика фактов точная (шаги 5 и 10 градусов, полосы
    /// 1,0 градуса и 0,1 метра). Прежние факты (GestureCalmTests) не менялись.
    /// </summary>
    public class CursorFreezeTests
    {
        private static readonly Vec3 Origin = new Vec3(0.1, 1.4, 2.5);

        [Fact]
        public void Feed_FirstFrame_ReturnsInputAsIs()
        {
            var freeze = new CursorFreeze(1.0, 0.1);
            var issued = freeze.Feed(8.0, 10.0, Origin);
            Assert.Equal(8.0, issued.AzimuthDeg, 9);
            Assert.Equal(10.0, issued.ElevationDeg, 9);
            Assert.Equal(Origin.X, issued.Origin.X, 9);
            Assert.Equal(Origin.Y, issued.Origin.Y, 9);
            Assert.Equal(Origin.Z, issued.Origin.Z, 9);
        }

        [Fact]
        public void Feed_InsideDeadband_IssuedFrozen()
        {
            var freeze = new CursorFreeze(1.0, 0.1);
            freeze.Feed(8.0, 10.0, Origin);
            var issued = freeze.Feed(8.05, 9.95, Origin);
            Assert.Equal(8.0, issued.AzimuthDeg, 9);
            Assert.Equal(10.0, issued.ElevationDeg, 9);
            Assert.Equal(Origin.X, issued.Origin.X, 9);
        }

        [Fact]
        public void Feed_BeyondDeadband_IssuedAtBandEdge()
        {
            var freeze = new CursorFreeze(1.0, 0.1);
            freeze.Feed(8.0, 10.0, Origin);
            var issued = freeze.Feed(13.0, 10.0, Origin);
            // Расстояние до входа стало равно полосе: 13 - 12 = 1,0 градус.
            Assert.Equal(12.0, issued.AzimuthDeg, 9);
            Assert.Equal(10.0, issued.ElevationDeg, 9);
        }

        [Fact]
        public void Feed_OriginBeyondDeadband_MovesToBandEdge()
        {
            var zero = new Vec3(0.0, 0.0, 0.0);
            var freeze = new CursorFreeze(1.0, 0.1);
            freeze.Feed(8.0, 10.0, zero);
            var issued = freeze.Feed(8.0, 10.0, new Vec3(0.5, 0.0, 0.0));
            Assert.Equal(0.4, issued.Origin.X, 9);
            // Следующий кадр с тем же началом: оно уже на границе полосы, не двигается.
            issued = freeze.Feed(8.0, 10.0, new Vec3(0.5, 0.0, 0.0));
            Assert.Equal(0.4, issued.Origin.X, 9);
        }

        [Fact]
        public void Feed_Calm_PullLimitedByStep()
        {
            var freeze = new CursorFreeze(1.0, 0.1);
            freeze.Feed(0.0, 0.0, Origin);
            var issued = freeze.Feed(10.0, 0.0, Origin, calm: true, pullStepDeg: 2.0);
            Assert.Equal(2.0, issued.AzimuthDeg, 9);
            issued = freeze.Feed(10.0, 0.0, Origin, calm: true, pullStepDeg: 2.0);
            // Шаг за кадр ровно pullStepDeg: 0 -> 2 -> 4 (к сглаженному на 10 осталось 2).
            Assert.Equal(4.0, issued.AzimuthDeg, 9);
        }

        [Fact]
        public void Feed_Calm_WithinStep_SnapsToInput()
        {
            var freeze = new CursorFreeze(1.0, 0.1);
            freeze.Feed(0.0, 0.0, Origin);
            var issued = freeze.Feed(1.5, 0.0, Origin, calm: true, pullStepDeg: 2.0);
            Assert.Equal(1.5, issued.AzimuthDeg, 9);
        }

        [Fact]
        public void Reset_NextFrame_ReturnsInputAsIs()
        {
            var freeze = new CursorFreeze(1.0, 0.1);
            freeze.Feed(8.0, 10.0, Origin);
            var moved = freeze.Feed(20.0, 10.0, Origin);
            Assert.True(Math.Abs(moved.AzimuthDeg - 8.0) > 1e-9, "выданное не сдвинулось");
            freeze.Reset();
            var issued = freeze.Feed(3.0, 4.0, Origin);
            Assert.Equal(3.0, issued.AzimuthDeg, 9);
            Assert.Equal(4.0, issued.ElevationDeg, 9);
            Assert.Equal(Origin.X, issued.Origin.X, 9);
        }
    }
}
