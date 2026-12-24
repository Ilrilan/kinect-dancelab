using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using Xunit;
using static DanceLab.Core.Tests.SceneTestHelpers;

namespace DanceLab.Core.Tests
{
    public partial class SceneTests
    {
        [Fact]
        public void FloorGeometry_FromPlane_GivesHeightAndZeroTilts()
        {
            var floor = FloorGeometry.FromPlane(0, -1, 0, 1.2);

            AssertNear(1.2, floor.SensorHeightM, 1e-9, "высота");
            AssertNear(0.0, floor.PitchDeg, 1e-9, "тангаж");
            AssertNear(0.0, floor.RollDeg, 1e-9, "крен");
        }

        /// <summary>Нормаль, повёрнутая вокруг X на 5 градусов, даёт тангаж 5 и крен 0; вокруг Z — наоборот.</summary>
        [Fact]
        public void FloorGeometry_FromPlane_FiveDegreeTilts()
        {
            var angle = 5.0 * Math.PI / 180.0;
            var sin = Math.Sin(angle);
            var cos = Math.Cos(angle);

            var pitched = FloorGeometry.FromPlane(0, cos, sin, -1.5);
            AssertNear(5.0, pitched.PitchDeg, 1e-6, "тангаж");
            AssertNear(0.0, pitched.RollDeg, 1e-6, "крен");
            AssertNear(1.5, pitched.SensorHeightM, 1e-9, "высота");

            var rolled = FloorGeometry.FromPlane(-sin, cos, 0, 0.8);
            AssertNear(0.0, rolled.PitchDeg, 1e-6, "тангаж");
            AssertNear(5.0, rolled.RollDeg, 1e-6, "крен");
        }
    }
}
