using System;
using System.Collections.Generic;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Тесты следящего кадра по плану трека (S48).
    /// Окно 640x360 и видео 640x360 дают s = 1 — формулы зума и панорамы читаются напрямую.
    /// </summary>
    public class FrameFollowerTests
    {
        private const double Eps = 1e-9;

        /// <summary>Один тик Update с окном 640x360, видео 640x360, слайдер 1.0 (без масштаба).</summary>
        private static (double Zoom, double PanX, double PanY, ScreenBox Box) Tick(
                FrameFollower f, double t, string camera = "c01", double slider = 1.0)
        {
            return f.Update(t, camera, 640, 360, 640, 360, slider);
        }

        /// <summary>Словарь с одной камерой; кадры [t, uMin, vMin, uMax, vMax], root = центр bbox.</summary>
        private static Dictionary<string, CamTrack> SingleCam(params double[][] frames)
        {
            var rows = new double[frames.Length][];
            for (var i = 0; i < frames.Length; i++)
            {
                var f = frames[i];
                rows[i] = new[] { f[0], (f[1] + f[3]) / 2, (f[2] + f[4]) / 2, f[1], f[2], f[3], f[4] };
            }

            return new Dictionary<string, CamTrack> { ["c01"] = new CamTrack(rows) };
        }

        /// <summary>
        /// Трек 200 кадров (T44/E56): времена как в cams.json — Math.Round(i/60.0, 4);
        /// bbox 250..390 x 140..200, с кадра 100 (t = 1.6667) сдвинут вправо на 200 px
        /// (450..590); root = центр bbox. lowerFromFrame (E60a/S47): с этого кадра vMin
        /// сдвинут вниз на lowerRows (танцор ниже), vMax без изменений.
        /// </summary>
        private static CamTrack RoundedTimesTrack(int lowerFromFrame = int.MaxValue, double lowerRows = 0.0)
        {
            var rows = new double[200][];
            for (var i = 0; i < 200; i++)
            {
                var shift = i >= 100 ? 200.0 : 0.0;
                var vMin = i >= lowerFromFrame ? 140.0 + lowerRows : 140.0;
                rows[i] = new[]
                {
                    Math.Round(i / 60.0, 4),
                    320.0 + shift, 170.0,
                    250.0 + shift, vMin, 390.0 + shift, 200.0,
                };
            }

            return new CamTrack(rows);
        }

        [Fact]
        public void CamTrack_BoxUnionInsideWindow()
        {
            // CamTrack напрямую: объединение bbox кадров в окне, пустое окно -> false
            var track = new CamTrack(new[]
            {
                new[] { 0.0, 320.0, 180.0, 100.0, 50.0, 200.0, 150.0 },
                new[] { 1.0, 320.0, 180.0, 300.0, 100.0, 500.0, 250.0 },
                new[] { 2.0, 320.0, 180.0, 20.0, 30.0, 600.0, 400.0 },
            });

            Assert.Equal(3, track.Count);

            // окно 1.0 с на t=1.0: [0.0 .. 2.0] включительно (условие <=) — все три кадра,
            // объединение (20, 30, 600, 400)
            Assert.True(track.TryGetBox(1.0, 1.0, out var box));
            Assert.Equal(20.0, box.UMin, 12);  // от кадра t=2 (на верхней границе окна)
            Assert.Equal(30.0, box.VMin, 12);  // от кадра t=2
            Assert.Equal(600.0, box.UMax, 12);
            Assert.Equal(400.0, box.VMax, 12);

            // узкое окно 0.1 с на t=1.0 содержит один кадр t=1.0: его bbox без соседей
            Assert.True(track.TryGetBox(1.0, 0.1, out var one));
            Assert.Equal(300.0, one.UMin, 12);
            Assert.Equal(100.0, one.VMin, 12);
            Assert.Equal(500.0, one.UMax, 12);
            Assert.Equal(250.0, one.VMax, 12);

            // окно между кадрами пусто
            Assert.False(track.TryGetBox(1.5, 0.2, out var none));
            Assert.False(new CamTrack(Array.Empty<double[]>()).TryGetBox(0.0, 0.7, out _));
        }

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
        public void NearestFrameFoundWithRoundedTimes()
        {
            // (T44/E56) времена кадров округлены до 4 знаков (1.6667), тики таймера дают
            // числа вида 1.666666…: TryGetBox с окном 0 промахивается, TryGetNearest
            // находит ближайший кадр. С кадра 100 bbox сдвинут вправо на 200 px — по
            // рамке видно, какой кадр нашёлся.
            var track = RoundedTimesTrack();

            // воспроизводим проблему: точного кадра 1.6733 нет
            Assert.False(track.TryGetBox(1.6733, 0.0, out _));

            // t = 1.6733 = 1.6667 + 0.0066: ближайший — кадр 100, bbox уже сдвинут
            Assert.True(track.TryGetNearest(1.6733, out var tFrame, out var box));
            Assert.Equal(1.6667, tFrame, 12);
            Assert.Equal(450.0, box.UMin, 12);
            Assert.Equal(140.0, box.VMin, 12);
            Assert.Equal(590.0, box.UMax, 12);
            Assert.Equal(200.0, box.VMax, 12);

            // t = 1.6597 = 1.6667 − 0.007: сосед 1.65 дальше (0.0097 > 0.007) — снова кадр 100
            Assert.True(track.TryGetNearest(1.6597, out tFrame, out box));
            Assert.Equal(1.6667, tFrame, 12);

            // t = 1.68: |1.68−1.6833| = 0.0033 < |1.68−1.6667| = 0.0133 — ближайший кадр 101
            Assert.True(track.TryGetNearest(1.68, out tFrame, out box));
            Assert.Equal(1.6833, tFrame, 12);

            // t = 1.72 между кадрами 1.7167 и 1.7333: ближе 1.7167 (0.0033 против 0.0133)
            Assert.True(track.TryGetNearest(1.72, out tFrame, out box));
            Assert.Equal(1.7167, tFrame, 12);

            // за пределами трека дальше maxGapSec: последний кадр 3.3167, 5.0 дальше 0.05
            Assert.False(track.TryGetNearest(5.0, out _, out _));

            // пустой трек — false
            Assert.False(new CamTrack(Array.Empty<double[]>()).TryGetNearest(1.0, out _, out _));
        }

        [Fact]
        public void NearestRootMatchesFrame()
        {
            // (T44/E56) TryGetRootNearest для t = 1.6733 возвращает root кадра 1.6667
            // (root = центр bbox, сдвинутого с кадра 100: (320+200, 170) = (520, 170))
            var track = RoundedTimesTrack();

            Assert.True(track.TryGetRootNearest(1.6733, out var root));
            Assert.Equal(520.0, root.U, 12);
            Assert.Equal(170.0, root.V, 12);

            // вне трека дальше 0.05 — false
            Assert.False(track.TryGetRootNearest(5.0, out _));

            // TryGetRoot (точное совпадение, отчёт тура) не тронут: 1.6733 промах,
            // 2.0 = 120/60 находит кадр 120 как раньше
            Assert.False(track.TryGetRoot(1.6733, out _));
            Assert.True(track.TryGetRoot(2.0, out var exact));
            Assert.Equal(520.0, exact.U, 12);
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

        /// <summary>Словарь с одной камерой из полных строк [t, rootU, rootV, uMin, vMin, uMax, vMax].</summary>
        private static Dictionary<string, CamTrack> Cam(params double[][] rows) => new Dictionary<string, CamTrack> { ["c01"] = new CamTrack(rows) };

        /// <summary>Трек 600 кадров (10 с, 60 кадров в секунду): танцор ходит влево-вправо на 300 px с периодом 4 с и каждые 2 с на 0.3 с поднимает руки (vMin 400 → 300).</summary>
        private static (CamTrack Track, double[][] Rows) MovingTrack()
        {
            var rows = new double[600][];
            for (var i = 0; i < 600; i++)
            {
                var t = i / 60.0;
                var centre = 960.0 + (300.0 * Math.Sin(2.0 * Math.PI * t / 4.0));
                var phase = t % 2.0;
                var vMin = phase >= 1.0 && phase < 1.3 ? 300.0 : 400.0;
                rows[i] = new[] { t, centre, 880.0, centre - 70.0, vMin, centre + 70.0, 980.0 };
            }

            return (new CamTrack(rows), rows);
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
        public void Moment_InterpolatedBetweenDetections()
        {
            // (тур run3, с 2026-12-14) TryGetMoment: рамка и корень момента линейно
            // интерполируются между обнаружениями; до первого и после последнего — крайнее
            var track = Cam(
                    new[] { 0.0, 150.0, 250.0, 100.0, 100.0, 200.0, 400.0 },
                    new[] { 0.1, 650.0, 250.0, 600.0, 100.0, 700.0, 400.0 })["c01"];

            // середина: f = 0.5 — все края и корень между соседями
            Assert.True(track.TryGetMoment(0.05, out var uMin, out var vMin, out var uMax, out var vMax, out var rootU));
            Assert.Equal(350.0, uMin, 12);
            Assert.Equal(100.0, vMin, 12);
            Assert.Equal(450.0, uMax, 12);
            Assert.Equal(400.0, vMax, 12);
            Assert.Equal(400.0, rootU, 12);

            // после последнего обнаружения — рамка и корень крайнего
            Assert.True(track.TryGetMoment(0.2, out uMin, out vMin, out uMax, out vMax, out rootU));
            Assert.Equal(600.0, uMin, 12);
            Assert.Equal(100.0, vMin, 12);
            Assert.Equal(700.0, uMax, 12);
            Assert.Equal(400.0, vMax, 12);
            Assert.Equal(650.0, rootU, 12);

            // до первого обнаружения — рамка и корень крайнего
            Assert.True(track.TryGetMoment(-1.0, out uMin, out vMin, out uMax, out vMax, out rootU));
            Assert.Equal(100.0, uMin, 12);
            Assert.Equal(100.0, vMin, 12);
            Assert.Equal(200.0, uMax, 12);
            Assert.Equal(400.0, vMax, 12);
            Assert.Equal(150.0, rootU, 12);

            // пустой трек — false
            Assert.False(new CamTrack(Array.Empty<double[]>()).TryGetMoment(0.0, out _, out _, out _, out _, out _));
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
