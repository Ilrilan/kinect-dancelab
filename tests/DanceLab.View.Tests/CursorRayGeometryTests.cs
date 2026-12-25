using System;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Геометрия лучей CursorRayGeometry (T111f8sd3): азимут и угол места по формуле
    /// трекера Atan2(vX, −vZ), угол между направлениями, приведение угла к интервалу.
    /// Окно не запускается.
    /// </summary>
    public class CursorRayGeometryTests
    {
        private static readonly Vec3 Origin = new Vec3(0.0, 1.5, 0.0);
        private const double ArmM = 0.6;

        /// <summary>Единичное направление луча по азимуту и углу над горизонтом (градусы),
        /// согласованное с формулой трекера Atan2(vX, −vZ).</summary>
        private static Vec3 Dir(double azDeg, double elDeg)
        {
            var az = azDeg * Math.PI / 180.0;
            var el = elDeg * Math.PI / 180.0;
            return new Vec3(Math.Cos(el) * Math.Sin(az), Math.Sin(el), -Math.Cos(el) * Math.Cos(az));
        }

        private static Vec3 Tip(double azDeg, double elDeg)
        {
            return Origin + (Dir(azDeg, elDeg) * ArmM);
        }

        [Fact]
        public void AzimuthDeg_MatchesTrackerFormula()
        {
            Assert.Equal(0.0, CursorRayGeometry.AzimuthDeg(Origin, Tip(0.0, 0.0)), 6);
            Assert.Equal(90.0, CursorRayGeometry.AzimuthDeg(Origin, Tip(90.0, 0.0)), 6);
            Assert.Equal(-90.0, CursorRayGeometry.AzimuthDeg(Origin, Tip(-90.0, 0.0)), 6);
        }

        [Fact]
        public void ElevationDeg_AboveAndBelowHorizon()
        {
            Assert.Equal(30.0, CursorRayGeometry.ElevationDeg(Origin, Tip(0.0, 30.0)), 6);
            Assert.Equal(-20.0, CursorRayGeometry.ElevationDeg(Origin, Tip(0.0, -20.0)), 6);
        }

        [Fact]
        public void ZeroRay_GivesNaN()
        {
            Assert.True(double.IsNaN(CursorRayGeometry.AzimuthDeg(Origin, Origin)));
            Assert.True(double.IsNaN(CursorRayGeometry.ElevationDeg(Origin, Origin)));
        }

        [Fact]
        public void AngleBetweenDeg_RightAngleAndSameDirection()
        {
            Assert.Equal(90.0,
                CursorRayGeometry.AngleBetweenDeg(Origin, Tip(0.0, 0.0), Origin, Tip(90.0, 0.0)), 6);
            Assert.Equal(0.0,
                CursorRayGeometry.AngleBetweenDeg(Origin, Tip(45.0, 10.0), Origin, Tip(45.0, 10.0)), 6);
        }

        [Fact]
        public void AngleBetweenDeg_ZeroRay_NaN()
        {
            Assert.True(double.IsNaN(
                CursorRayGeometry.AngleBetweenDeg(Origin, Origin, Origin, Tip(0.0, 0.0))));
        }

        [Fact]
        public void WrapDegrees_FoldsIntoInterval()
        {
            Assert.Equal(-170.0, CursorRayGeometry.WrapDegrees(190.0), 10);
            Assert.Equal(170.0, CursorRayGeometry.WrapDegrees(-190.0), 10);
            Assert.Equal(10.0, CursorRayGeometry.WrapDegrees(370.0), 10);
            Assert.Equal(0.0, CursorRayGeometry.WrapDegrees(0.0), 10);
        }
    }
}
