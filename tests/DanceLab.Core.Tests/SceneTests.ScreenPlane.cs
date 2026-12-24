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
        public void ScreenPlane_Point_GivesEdgesFromSpec()
        {
            var screen = new ScreenPlane(new Vec3(0, 1.2, 0), 0, 0, 1.439, 0.809);

            var bottomLeft = screen.Point(0, 0);
            AssertNear(-0.7195, bottomLeft.X, 1e-9, "левый край X");
            AssertNear(0.7955, bottomLeft.Y, 1e-9, "низ Y");
            AssertNear(0.0, bottomLeft.Z, 1e-9, "низ Z");

            var topRight = screen.Point(1, 1);
            AssertNear(0.7195, topRight.X, 1e-9, "правый край X");
            AssertNear(1.6045, topRight.Y, 1e-9, "верх Y");
            AssertNear(0.0, topRight.Z, 1e-9, "верх Z");
        }

        [Fact]
        public void ScreenPlane_Intersect_CrossingGivesPointAwayGivesNull()
        {
            var screen = new ScreenPlane(new Vec3(0, 1.2, 0), 0, 0, 1.439, 0.809);

            var hit = screen.Intersect(new Vec3(0, 1.2, 2.5), new Vec3(0, 0, -1));
            Assert.NotNull(hit);
            AssertNear(0.5, hit!.Value.U, 1e-9, "пересечение U");
            AssertNear(0.5, hit!.Value.V, 1e-9, "пересечение V");

            Assert.Null(screen.Intersect(new Vec3(0, 1.2, 2.5), new Vec3(0, 0, 1)));
        }
    }
}
