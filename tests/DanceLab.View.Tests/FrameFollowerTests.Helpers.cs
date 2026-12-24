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
    public partial class FrameFollowerTests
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
    }
}
