using System;
using System.Collections.Generic;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class FrameFollowerTests
    {
        [Fact]
        public void ZoomEqualsPlanAtSlider1()
        {
            // (S48) зум тика без сглаживания: первый же тик равен плану Z_i
            var track = SingleCam(new[] { 1.0, 250.0, 100.0, 390.0, 260.0 });
            var plan = new FramingPlan(track["c01"], 640, 360, 640, 360);
            var f = new FrameFollower(track);

            var r = Tick(f, 1.0);

            Assert.Equal(plan.Zoom(0), r.Zoom, 9);
            Assert.Equal(plan.Zoom(0), f.LastTarget.ZAutoTarget, 9);
        }

        [Fact]
        public void SliderMultipliesPlan()
        {
            // (S48) слайдер — множитель к плану с потолком MaxTotalZoom
            var track = SingleCam(new[] { 1.0, 250.0, 100.0, 390.0, 260.0 });
            var plan = new FramingPlan(track["c01"], 640, 360, 640, 360);
            var f = new FrameFollower(track);
            var r = Tick(f, 1.0, slider: 2.0);
            Assert.Equal(Math.Min(plan.Zoom(0) * 2.0, FrameFollower.MaxTotalZoom), r.Zoom, 9);

            // крошечная рамка: план упирается в MaxAutoZoom, слайдер 3 даёт ровно MaxTotalZoom
            var tiny = Cam(new[] { new[] { 1.0, 960.0, 540.0, 959.0, 500.0, 961.0, 502.0 } });
            var tinyPlan = new FramingPlan(tiny["c01"], 618, 549, 1920, 1080);
            var tinyF = new FrameFollower(tiny);
            var tinyR = tinyF.Update(1.0, "c01", 618, 549, 1920, 1080, 3.0);
            Assert.Equal(FramingPlan.MaxAutoZoom, tinyPlan.Zoom(0), 9);
            Assert.Equal(FrameFollower.MaxTotalZoom, tinyR.Zoom, 9);
        }

        [Fact]
        public void RootCentred_FeetOnBottomEdge()
        {
            // (S49) при слайдере 1: танцор bbox 800..1120 x 350..950, корень u = 900:
            // корень в центре окна по горизонтали, низ рамки с полями на нижней кромке
            // окна (опора на линию ног)
            var track = Cam(new[] { new[] { 1.0, 900.0, 700.0, 800.0, 350.0, 1120.0, 950.0 } });
            var plan = new FramingPlan(track["c01"], 618, 549, 1920, 1080);
            var f = new FrameFollower(track);

            (double Zoom, double PanX, double PanY, ScreenBox Box) r = default;
            for (var k = 0; k < 90; k++)
            {
                r = f.Update(1.0, "c01", 618, 549, 1920, 1080, 1.0);
            }

            var s = Math.Min(618.0 / 1920.0, 549.0 / 1080.0);
            var z = r.Zoom;
            plan.Box(0, out _, out _, out _, out var pb);

            var rootScreen = 309.0 + (900.0 - 960.0) * s * z + r.PanX;
            Assert.True(Math.Abs(rootScreen - 309.0) <= 0.5,
                    $"корень на экране {rootScreen:0.###} против 309 (z {z:0.###}, panX {r.PanX:0.###})");
            var feetScreen = 274.5 + (pb - 540.0) * s * z + r.PanY;
            Assert.True(Math.Abs(feetScreen - 549.0) <= 0.5,
                    $"низ рамки с полями на экране {feetScreen:0.###} против 549 (pb {pb:0.##}, z {z:0.###}, panY {r.PanY:0.###})");
            Assert.True(Math.Abs(r.Box.RootX - 309.0) <= 0.5,
                    $"Box.RootX {r.Box.RootX:0.###} против 309");
        }

        [Fact]
        public void VisibleBoxInsideWindow_MovingTrack()
        {
            // (S49) 10 с ходьбы и подъёмов рук: видимая рамка кадра (запасы головы и обуви)
            // целиком в окне на каждом тике, панорама в пределах, зум равен плану с клампом
            var (track, rows) = MovingTrack();
            var plan = new FramingPlan(track, 618, 549, 1920, 1080);
            var f = new FrameFollower(Cam(rows));
            var s = Math.Min(618.0 / 1920.0, 549.0 / 1080.0);

            for (var k = 0; k < 300; k++)
            {
                var t = k / 30.0;
                var r = f.Update(t, "c01", 618, 549, 1920, 1080, 1.0);
                var i = track.IndexOfNearest(t);
                var row = rows[i];

                var expectedZoom = Math.Max(1.0, Math.Min(FrameFollower.MaxTotalZoom, plan.Zoom(i)));
                Assert.True(Math.Abs(r.Zoom - expectedZoom) <= 1e-9,
                        $"t {t:0.###}: зум {r.Zoom:0.#########} против плана {expectedZoom:0.#########}");

                var uMin = row[3];
                var vMin = row[4] - FramingPlan.HeadPadRows;
                var uMax = row[5];
                var vMax = row[6] + FrameFollower.ShoePadRows;
                var xl = 309.0 + (uMin - 960.0) * s * r.Zoom + r.PanX;
                var xr = 309.0 + (uMax - 960.0) * s * r.Zoom + r.PanX;
                var yt = 274.5 + (vMin - 540.0) * s * r.Zoom + r.PanY;
                var yb = 274.5 + (vMax - 540.0) * s * r.Zoom + r.PanY;
                Assert.True(xl >= 0.5 && yt >= 0.5 && xr <= 617.5 && yb <= 548.5,
                        $"t {t:0.###}: рамка на экране x [{xl:0.###} .. {xr:0.###}], y [{yt:0.###} .. {yb:0.###}]");

                var maxPanX = Math.Max(0.0, (r.Zoom * s * 1920.0 - 618.0) / 2.0);
                var maxPanY = Math.Max(0.0, (r.Zoom * s * 1080.0 - 549.0) / 2.0);
                Assert.True(Math.Abs(r.PanX) <= maxPanX + 1e-6,
                        $"t {t:0.###}: |PanX| {Math.Abs(r.PanX):0.###} против предела {maxPanX:0.###}");
                Assert.True(Math.Abs(r.PanY) <= maxPanY + 1e-6,
                        $"t {t:0.###}: |PanY| {Math.Abs(r.PanY):0.###} против предела {maxPanY:0.###}");
            }
        }

        [Fact]
        public void Slider3_RootStaysInWindow()
        {
            // (S49, ожидание набора) на x3 корень танцора в окне в каждом тике, панорама в пределах
            var (track, rows) = MovingTrack();
            var f = new FrameFollower(Cam(rows));
            var s = Math.Min(618.0 / 1920.0, 549.0 / 1080.0);

            for (var k = 0; k < 300; k++)
            {
                var t = k / 30.0;
                var r = f.Update(t, "c01", 618, 549, 1920, 1080, 3.0);
                var row = rows[track.IndexOfNearest(t)];

                var rx = 309.0 + (row[1] - 960.0) * s * r.Zoom + r.PanX;
                Assert.True(rx >= -0.5 && rx <= 618.5,
                        $"t {t:0.###}: корень на экране x {rx:0.###} (zoom {r.Zoom:0.###}, panX {r.PanX:0.###})");
                var ry = 274.5 + ((row[4] - FramingPlan.HeadPadRows + row[6] + FrameFollower.ShoePadRows) / 2.0 - 540.0)
                        * s * r.Zoom + r.PanY;
                Assert.True(ry >= -0.5 && ry <= 549.5,
                        $"t {t:0.###}: центр тела на экране y {ry:0.###} (zoom {r.Zoom:0.###}, panY {r.PanY:0.###})");

                var maxPanX = Math.Max(0.0, (r.Zoom * s * 1920.0 - 618.0) / 2.0);
                var maxPanY = Math.Max(0.0, (r.Zoom * s * 1080.0 - 549.0) / 2.0);
                Assert.True(Math.Abs(r.PanX) <= maxPanX + 1e-6,
                        $"t {t:0.###}: |PanX| {Math.Abs(r.PanX):0.###} против предела {maxPanX:0.###}");
                Assert.True(Math.Abs(r.PanY) <= maxPanY + 1e-6,
                        $"t {t:0.###}: |PanY| {Math.Abs(r.PanY):0.###} против предела {maxPanY:0.###}");
            }
        }
    }
}
