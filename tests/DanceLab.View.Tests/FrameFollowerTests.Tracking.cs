using System;
using System.Collections.Generic;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class FrameFollowerTests
    {
        [Fact]
        public void NoNearbyFrame_HoldsPreviousOutput()
        {
            // (S48 шаг 1) кадра ближе BboxWindowSec нет — выход последнего удачного тика
            // без изменений; у свежего follower — запасной вид; кадр вернулся — окно доезжает
            var rows = new double[62][];
            for (var i = 0; i < 31; i++)
            {
                rows[i] = new[] { i / 60.0, 550.0, 700.0, 500.0, 400.0, 600.0, 900.0 };
                rows[31 + i] = new[] { 3.0 + i / 60.0, 950.0, 700.0, 900.0, 400.0, 1000.0, 900.0 };
            }

            var f = new FrameFollower(Cam(rows));
            var r1 = f.Update(0.3, "c01", 1920, 1080, 1920, 1080, 1.0);
            Assert.True(r1.Box.IsValid);

            var r2 = f.Update(2.0, "c01", 1920, 1080, 1920, 1080, 1.0);
            Assert.Equal(r1.Zoom, r2.Zoom, 12);
            Assert.Equal(r1.PanX, r2.PanX, 12);
            Assert.Equal(r1.PanY, r2.PanY, 12);
            Assert.True(r2.Box.IsValid);
            Assert.Equal(r1.Box.Left, r2.Box.Left, 12);
            Assert.Equal(r1.Box.CurLeft, r2.Box.CurLeft, 12);

            var g = new FrameFollower(Cam(rows));
            var rg = g.Update(2.0, "c01", 1920, 1080, 1920, 1080, 1.0);
            Assert.Equal(FrameFollower.AutoZoomFallback, rg.Zoom, 12);
            Assert.Equal(0.0, rg.PanX, 12);
            Assert.False(rg.Box.IsValid);

            var r3 = f.Update(3.2, "c01", 1920, 1080, 1920, 1080, 1.0);
            Assert.True(r3.Box.IsValid);
            Assert.True(r3.Box.CurLeft > r1.Box.CurLeft + 100.0,
                    $"CurLeft после разрыва {r3.Box.CurLeft:0.###} против прежнего {r1.Box.CurLeft:0.###}");
        }

        [Fact]
        public void Reset_SnapsCentreNextTick()
        {
            // (S49) Reset: следующий тик ставит центр сразу в цель — выход совпадает со свежим follower
            var (_, rows) = MovingTrack();
            var cams = Cam(rows);

            var a = new FrameFollower(cams).Update(3.0, "c01", 618, 549, 1920, 1080, 1.0);

            var f2 = new FrameFollower(cams);
            for (var k = 0; k < 90; k++)
            {
                f2.Update(k / 30.0, "c01", 618, 549, 1920, 1080, 1.0);
            }

            f2.Reset(1.0);
            var b = f2.Update(3.0, "c01", 618, 549, 1920, 1080, 1.0);

            Assert.Equal(a.Zoom, b.Zoom, 12);
            Assert.Equal(a.PanX, b.PanX, 9);
            Assert.Equal(a.PanY, b.PanY, 9);
        }

        [Fact]
        public void LastTarget_MatchesFrame()
        {
            // (S34/S48) LastTarget: план кадра без слайдера и пределы панорамы тика
            var (track, rows) = MovingTrack();
            var plan = new FramingPlan(track, 618, 549, 1920, 1080);
            var f = new FrameFollower(Cam(rows));
            var s = Math.Min(618.0 / 1920.0, 549.0 / 1080.0);

            (double Zoom, double PanX, double PanY, ScreenBox Box) r = default;
            for (var k = 0; k <= 71; k++)
            {
                r = f.Update(k / 30.0, "c01", 618, 549, 1920, 1080, 1.0);
            }

            var i = track.IndexOfNearest(71 / 30.0);
            Assert.Equal(plan.Zoom(i), f.LastTarget.ZAutoTarget, 12);

            var maxPanX = Math.Max(0.0, (r.Zoom * s * 1920.0 - 618.0) / 2.0);
            var maxPanY = Math.Max(0.0, (r.Zoom * s * 1080.0 - 549.0) / 2.0);
            Assert.Equal(maxPanX, f.LastTarget.MaxPanX, 9);
            Assert.Equal(maxPanY, f.LastTarget.MaxPanY, 9);
        }

        [Fact]
        public void ScreenBox_UnionAndCurrentBySameMapping()
        {
            // (S26/S45/S47; тур run3, с 2026-12-14) объединённая рамка за BboxWindowSec
            // (оба кадра в окне ±0.7 с), рамка момента и RootX — одно и то же отображение
            // окна (масштаб z от центра, затем панорама); тик на t = 0.9 между кадрами
            // 0.6 и 1.4: доля f = 0.375, момент uMin = 650, uMax = 750, корень = 700
            var track = Cam(
                    new[] { 0.6, 550.0, 700.0, 500.0, 400.0, 600.0, 900.0 },
                    new[] { 1.4, 950.0, 700.0, 900.0, 400.0, 1000.0, 900.0 });
            var f = new FrameFollower(track);

            var r = f.Update(0.9, "c01", 1920, 1080, 1920, 1080, 1.0);
            var z = r.Zoom;
            Assert.True(r.Box.IsValid);

            var expLeft = 960.0 + (500.0 - 960.0) * z + r.PanX;
            var expRight = 960.0 + (1000.0 - 960.0) * z + r.PanX;
            var expTop = 540.0 + (400.0 - 540.0) * z + r.PanY;
            var expBottom = 540.0 + (975.0 - 540.0) * z + r.PanY;
            var expFeetY = expBottom - (FrameFollower.ShoePadRows - FrameFollower.FootRows) * z;
            Assert.True(Math.Abs(r.Box.Left - expLeft) <= 1e-6, $"Left {r.Box.Left:0.###} против {expLeft:0.###}");
            Assert.True(Math.Abs(r.Box.Right - expRight) <= 1e-6, $"Right {r.Box.Right:0.###} против {expRight:0.###}");
            Assert.True(Math.Abs(r.Box.Top - expTop) <= 1e-6, $"Top {r.Box.Top:0.###} против {expTop:0.###}");
            Assert.True(Math.Abs(r.Box.Bottom - expBottom) <= 1e-6, $"Bottom {r.Box.Bottom:0.###} против {expBottom:0.###}");
            Assert.True(Math.Abs(r.Box.FeetY - expFeetY) <= 1e-6, $"FeetY {r.Box.FeetY:0.###} против {expFeetY:0.###}");

            var expCurLeft = 960.0 + (650.0 - 960.0) * z + r.PanX;
            var expCurRight = 960.0 + (750.0 - 960.0) * z + r.PanX;
            var expCurTop = 540.0 + (400.0 - 540.0) * z + r.PanY;
            var expCurBottom = 540.0 + (975.0 - 540.0) * z + r.PanY;
            var expCurFeetY = expCurBottom - 45.0 * z;
            var expRootX = 960.0 + (700.0 - 960.0) * z + r.PanX;
            Assert.True(Math.Abs(r.Box.CurLeft - expCurLeft) <= 1e-6, $"CurLeft {r.Box.CurLeft:0.###} против {expCurLeft:0.###}");
            Assert.True(Math.Abs(r.Box.CurRight - expCurRight) <= 1e-6, $"CurRight {r.Box.CurRight:0.###} против {expCurRight:0.###}");
            Assert.True(Math.Abs(r.Box.CurTop - expCurTop) <= 1e-6, $"CurTop {r.Box.CurTop:0.###} против {expCurTop:0.###}");
            Assert.True(Math.Abs(r.Box.CurBottom - expCurBottom) <= 1e-6, $"CurBottom {r.Box.CurBottom:0.###} против {expCurBottom:0.###}");
            Assert.True(Math.Abs(r.Box.CurFeetY - expCurFeetY) <= 1e-6, $"CurFeetY {r.Box.CurFeetY:0.###} против {expCurFeetY:0.###}");
            Assert.True(Math.Abs(r.Box.RootX - expRootX) <= 1e-6, $"RootX {r.Box.RootX:0.###} против {expRootX:0.###}");
        }

        [Fact]
        public void RootX_FollowsInterpolatedRoot()
        {
            // (тур run3, с 2026-12-14) Box.RootX следует корню момента: при t = 0.05 (корень
            // 400 — интерполяция 150 -> 650) строго между тиками t = 0 (корень 150) и
            // t = 0.1 (корень 650); Reset перед каждым тиком — центр сразу в цель
            var f = new FrameFollower(Cam(
                    new[] { 0.0, 150.0, 250.0, 100.0, 100.0, 200.0, 400.0 },
                    new[] { 0.1, 650.0, 250.0, 600.0, 100.0, 700.0, 400.0 }));

            var r0 = f.Update(0.0, "c01", 600, 500, 1920, 1080, 1.0);
            f.Reset(1.0);
            var r05 = f.Update(0.05, "c01", 600, 500, 1920, 1080, 1.0);
            f.Reset(1.0);
            var r1 = f.Update(0.1, "c01", 600, 500, 1920, 1080, 1.0);

            Assert.False(double.IsNaN(r0.Box.RootX), "кадр t = 0 есть — RootX не NaN");
            Assert.False(double.IsNaN(r05.Box.RootX), "кадр t = 0.05 есть — RootX не NaN");
            Assert.False(double.IsNaN(r1.Box.RootX), "кадр t = 0.1 есть — RootX не NaN");
            var lo = Math.Min(r0.Box.RootX, r1.Box.RootX);
            var hi = Math.Max(r0.Box.RootX, r1.Box.RootX);
            Assert.True(r05.Box.RootX > lo && r05.Box.RootX < hi,
                    $"RootX при t = 0.05 ({r05.Box.RootX:0.###}) должен быть строго между {lo:0.###} и {hi:0.###}");
        }
    }
}
