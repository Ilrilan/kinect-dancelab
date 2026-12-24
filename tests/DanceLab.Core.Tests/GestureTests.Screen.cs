using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;
using static DanceLab.Core.Tests.GestureTestsHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>Демо-сцена и математика экрана GestureMath (FromScreen/ToScreen).</summary>
    public class GestureScreenTests
    {
        [Fact]
        public void DemoScene_65InchInFrontOfDemoPerson()
        {
            var scene = GestureDemo.Scene;
            AssertClose(0.0, scene.Center.X);
            AssertClose(1.2, scene.Center.Y);
            AssertClose(-2.5, scene.Center.Z);
            AssertClose(0.0, scene.YawDeg);
            AssertClose(0.0, scene.PitchDeg);
            AssertClose(65.0, scene.DiagonalIn);
        }

        [Fact]
        public void ToScreen_ClampsCursorInsideTenthMargin_MissGivesNull()
        {
            var scene = GestureDemo.Scene;
            var shoulder = new DanceLab.Core.Scene.Vec3(-0.20, 1.42, 2.5);

            // Далеко вбок и высоко над экраном: курсор прижат к границе доли 1,1 (и −0,1 по y).
            var side = GestureMath.ToScreen(GestureMath.FromScreen(20.0, 0.5, scene, shoulder), scene, WindowW, WindowH)!.Value;
            Assert.InRange(side.X / WindowW, -0.1 - 1e-9, 1.1 + 1e-9);
            Assert.InRange(side.Y / WindowH, -0.1 - 1e-9, 1.1 + 1e-9);
            Assert.True(side.X <= (1.1 * WindowW) + 1e-9, "x вбок " + side.X);
            AssertClose(1.1 * WindowW, side.X);

            var up = GestureMath.ToScreen(GestureMath.FromScreen(0.5, 30.0, scene, shoulder), scene, WindowW, WindowH)!.Value;
            Assert.InRange(up.X / WindowW, -0.1 - 1e-9, 1.1 + 1e-9);
            Assert.InRange(up.Y / WindowH, -0.1 - 1e-9, 1.1 + 1e-9);
            Assert.True(up.Y >= (-0.1 * WindowH) - 1e-9, "y вверх " + up.Y);
            AssertClose(-78.0, up.Y);

            // Луч от экрана: пересечения нет, null.
            var away = new DanceLab.Core.Scene.AimRay(shoulder, new DanceLab.Core.Scene.Vec3(0.0, 0.0, 1.0));
            Assert.False(GestureMath.ToScreen(away, scene, WindowW, WindowH).HasValue);
        }

        [Fact]
        public void FromScreen_ToScreen_SceneRoundTrip()
        {
            var scene = GestureDemo.Scene;
            var shoulder = new DanceLab.Core.Scene.Vec3(-0.20, 1.42, 2.5);
            var points = new[]
            {
                (0.5, 0.5), (0.0, 0.0), (1.0, 1.0), (200.0 / WindowW, 1.0 - (600.0 / WindowH)), (0.25, 0.75),
            };
            foreach (var (u, v) in points)
            {
                var ray = GestureMath.FromScreen(u, v, scene, shoulder);
                AssertClose(shoulder.X, ray.Origin.X);
                AssertClose(shoulder.Y, ray.Origin.Y);
                AssertClose(shoulder.Z, ray.Origin.Z);
                AssertClose(1.0, ray.Direction.Length);

                var back = GestureMath.ToScreen(ray, scene, WindowW, WindowH);
                Assert.True(back.HasValue, "луч на u=" + u + " не пересёк экран");
                AssertClose(u * WindowW, back!.Value.X);
                AssertClose((1.0 - v) * WindowH, back.Value.Y);
            }
        }
    }
}
