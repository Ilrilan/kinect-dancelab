using System;
using System.Collections.Generic;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class FrameFollowerTests
    {
        [Fact]
        public void MissingCamera_BoxIsInvalid()
        {
            // (T24) камеры/данных нет: рамка = default(ScreenBox), IsValid == false
            var f = new FrameFollower(SingleCam(new[] { 1.0, 250.0, 100.0, 390.0, 260.0 }));

            var r = Tick(f, 1.0, camera: "c99");

            Assert.False(r.Box.IsValid);
        }

        [Fact]
        public void LastTarget_MissingCamera_ZAutoTargetIsFallback()
        {
            // (E37/T34, S34) запасной вид (камеры без данных): ZAutoTarget = AutoZoomFallback;
            // пределы панорамы — по формуле от возвращённого зума (1.6 при слайдере 1, s = 1)
            var f = new FrameFollower(SingleCam(new[] { 1.0, 250.0, 100.0, 390.0, 260.0 }));

            var r = Tick(f, 1.0, camera: "c99");

            Assert.Equal(FrameFollower.AutoZoomFallback, f.LastTarget.ZAutoTarget, 12);
            Assert.Equal(Math.Max(0.0, ((r.Zoom * 1.0 * 640.0) - 640.0) / 2.0), f.LastTarget.MaxPanX, 12);
            Assert.Equal(Math.Max(0.0, ((r.Zoom * 1.0 * 360.0) - 360.0) / 2.0), f.LastTarget.MaxPanY, 12);
        }

        [Fact]
        public void RootXFollowsCurrentFrame()
        {
            // (S45/E57) Box.RootX — экранная X корня кадра, БЛИЖАЙШЕГО к t (u = 520: root
            // и центр рамки текущего кадра совпадают), тем же отображением, что Left/Right;
            // объединённая рамка окна ±0.7 с шире (центр u = 420) — при откате к ней RootX
            // ушёл бы на 100·z пикселей (≈900 при z ≈ 9)
            var f = new FrameFollower(new Dictionary<string, CamTrack> { ["c01"] = RoundedTimesTrack() });

            (double Zoom, double PanX, double PanY, ScreenBox Box) r = default;
            for (var k = 1; k <= 60; k++)
            {
                r = f.Update(2.0, "c01", 1920, 1080, 1920, 1080, 3.0);
            }

            var expected = 1920.0 / 2 + (520.0 - 1920.0 / 2) * r.Zoom + r.PanX;
            Assert.False(double.IsNaN(r.Box.RootX), "кадр t = 2.0 есть — RootX не NaN");
            Assert.True(Math.Abs(r.Box.RootX - expected) <= 0.5,
                    $"RootX {r.Box.RootX:0.###} против центра текущего кадра {expected:0.###}");
            // и это не центр объединённой рамки: расхождение 100·z много больше допуска
            Assert.True(Math.Abs(r.Box.RootX - r.Box.CenterX) > 100.0,
                    $"RootX {r.Box.RootX:0.###} совпал с центром объединённой рамки {r.Box.CenterX:0.###}");
        }

        [Fact]
        public void CurrentFrameBoxFollowsCurrentFrame()
        {
            // (S47/E60a) с кадра 100 (t = 1.6667) танцор «ниже»: vMin 140 -> 200 (сдвиг вниз
            // на 60 px), vMax без изменений. Объединённая рамка окна ±0.7 с охватывает оба
            // положения (высота (200 + ShoePadRows − 140)·s·z), рамка ТЕКУЩЕГО кадра
            // (ближайшего к 2.0) — только новое положение (vMin = 200). CurTop/CurBottom/
            // CurFeetY считаются по текущей рамке тем же отображением, что Top/Bottom/FeetY.
            var f = new FrameFollower(new Dictionary<string, CamTrack>
            {
                ["c01"] = RoundedTimesTrack(lowerFromFrame: 100, lowerRows: 60.0),
            });

            (double Zoom, double PanX, double PanY, ScreenBox Box) r = default;
            for (var k = 1; k <= 60; k++)
            {
                r = f.Update(2.0, "c01", 1920, 1080, 1920, 1080, 3.0);
            }

            var z = r.Zoom;
            Assert.False(double.IsNaN(r.Box.CurTop), "кадр t = 2.0 есть — CurTop не NaN");
            Assert.False(double.IsNaN(r.Box.CurBottom), "кадр t = 2.0 есть — CurBottom не NaN");
            Assert.False(double.IsNaN(r.Box.CurFeetY), "кадр t = 2.0 есть — CurFeetY не NaN");
            Assert.False(double.IsNaN(r.Box.CurLeft), "кадр t = 2.0 есть — CurLeft не NaN");
            Assert.False(double.IsNaN(r.Box.CurRight), "кадр t = 2.0 есть — CurRight не NaN");

            // высота рамки текущего кадра: (vMax + ShoePadRows − vMin)·s·z (vMin = 200,
            // vMax = 200 ближайшего кадра), s = 1 (окно = источник 1920x1080)
            var curHeight = (200.0 + FrameFollower.ShoePadRows - 200.0) * 1.0 * z;
            Assert.True(Math.Abs(r.Box.CurBottom - r.Box.CurTop - curHeight) <= 0.5,
                    $"высота Cur-рамки {r.Box.CurBottom - r.Box.CurTop:0.###} против текущей {curHeight:0.###}");
            // линия обуви текущего кадра: CurBottom − (ShoePadRows − FootRows)·s·z
            Assert.True(Math.Abs(r.Box.CurFeetY
                    - (r.Box.CurBottom - (FrameFollower.ShoePadRows - FrameFollower.FootRows) * 1.0 * z)) <= 0.5,
                    $"CurFeetY {r.Box.CurFeetY:0.###} против {r.Box.CurBottom - (FrameFollower.ShoePadRows - FrameFollower.FootRows) * 1.0 * z:0.###}");

            // объединённая рамка выше текущей: её vMin = 140, разница высот 60·z
            Assert.True(r.Box.Height > r.Box.CurBottom - r.Box.CurTop,
                    $"объединённая высота {r.Box.Height:0.###} должна быть больше текущей {r.Box.CurBottom - r.Box.CurTop:0.###}");
        }

        [Fact]
        public void NoCamera_FallbackView()
        {
            // (E37, блок A) камеры нет: запасной вид — зум AutoZoomFallback·слайдер, панорама 0, рамки нет
            var f = new FrameFollower(new Dictionary<string, CamTrack>());

            var r = f.Update(1.0, "c01", 640, 360, 640, 360, 1.0);

            Assert.Equal(FrameFollower.AutoZoomFallback, r.Zoom, 12);
            Assert.Equal(0.0, r.PanX, 12);
            Assert.Equal(0.0, r.PanY, 12);
            Assert.False(r.Box.IsValid);
            Assert.Equal(FrameFollower.AutoZoomFallback, f.LastTarget.ZAutoTarget, 12);
        }
    }
}
