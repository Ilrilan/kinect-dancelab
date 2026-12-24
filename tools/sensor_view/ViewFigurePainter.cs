// T111f8sh4: рисование фигуры человека (кости, суставы с качеством, метки Л/П) и предикаты
// состояния сустава, вынесено из SkeletonCanvas по правилу размеров файлов. Код перенесён слово в слово.

using System;
using System.Windows;
using System.Windows.Media;
using DanceLab.Capture;
using DanceLab.View;

namespace SensorView
{
    /// <summary>Рисует палочную фигуру человека: кости по топологии трекера, суставы по качеству (слабые пунктиром, достроенные золотом), метки Л/П у кистей.</summary>
    internal static class ViewFigurePainter
    {
        private static readonly Color LeftColor = Color.FromRgb(0x42, 0xa5, 0xf5);
        private static readonly Color RightColor = Color.FromRgb(0xff, 0x9a, 0x3c);
        private static readonly Color CenterColor = Color.FromRgb(0xe0, 0xe0, 0xe0);

        internal static void DrawUser(DrawingContext dc, TrackedUser user, Func<double, double, Point> map, string trackerId, ViewKind kind, double pixelsPerDip)
        {
            var useZ = kind == ViewKind.Top;
            Point? Pos(RawJoint? j)
            {
                if (j == null || IsMissing(j))
                {
                    return null;
                }

                return map(j.X, useZ ? j.Z : j.Y);
            }

            RawJoint? Find(string name)
            {
                for (var i = 0; i < user.Joints.Count; i++)
                {
                    if (user.Joints[i].Name == name)
                    {
                        return user.Joints[i];
                    }
                }

                return null;
            }

            foreach (var bone in Topology.Bones(trackerId))
            {
                var ja = Find(bone[0]);
                var jb = Find(bone[1]);
                var a = Pos(ja);
                var b = Pos(jb);
                if (a == null || b == null)
                {
                    continue;
                }

                var side = Topology.SideOf(bone[1]) != Side.Center ? Topology.SideOf(bone[1]) : Topology.SideOf(bone[0]);
                var weak = IsWeak(ja!) || IsWeak(jb!);
                var color = SideColor(side);
                var pen = new Pen(new SolidColorBrush(color) { Opacity = weak ? 0.45 : 1.0 }, 3) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
                if (weak)
                {
                    pen.DashStyle = DashStyles.Dot;
                }

                dc.DrawLine(pen, a.Value, b.Value);
            }

            for (var i = 0; i < user.Joints.Count; i++)
            {
                var j = user.Joints[i];
                var p = Pos(j);
                if (p == null)
                {
                    continue;
                }

                var rebuilt = IsRebuilt(j);
                var brush = new SolidColorBrush(rebuilt ? Colors.Gold : SideColor(Topology.SideOf(j.Name)));
                if (rebuilt)
                {
                    dc.DrawEllipse(null, new Pen(brush, 2.5), p.Value, 6, 6);
                    dc.DrawEllipse(brush, null, p.Value, 2, 2);
                }
                else if (IsWeak(j))
                {
                    dc.DrawEllipse(null, new Pen(brush, 1.5), p.Value, 4, 4);
                }
                else
                {
                    dc.DrawEllipse(brush, null, p.Value, 4, 4);
                }
            }

            var lw = Find(trackerId == Topology.Nuitrack ? "LeftHand" : "HandLeft");
            var rw = Find(trackerId == Topology.Nuitrack ? "RightHand" : "HandRight");
            var pl = Pos(lw);
            var pr = Pos(rw);
            if (pl != null)
            {
                ViewGridPainter.Text(dc, "Л", pl.Value.X + 8, pl.Value.Y - 8, 16, new SolidColorBrush(LeftColor), pixelsPerDip);
            }

            if (pr != null)
            {
                ViewGridPainter.Text(dc, "П", pr.Value.X + 8, pr.Value.Y - 8, 16, new SolidColorBrush(RightColor), pixelsPerDip);
            }
        }

        internal static Color SideColor(Side side) => side == Side.Left ? LeftColor : side == Side.Right ? RightColor : CenterColor;

        /// <summary>Трекер не нашёл сустав (Nuitrack отдаёт нули с уверенностью 0).</summary>
        internal static bool IsMissing(RawJoint j) =>
            j.State == "not-tracked" || j.Conf == 0 || (Math.Abs(j.X) < 0.01 && Math.Abs(j.Y) < 0.01 && Math.Abs(j.Z) < 0.01);

        internal static bool IsRebuilt(RawJoint j) => j.State == "reconstructed" || j.State == "extrapolated";

        internal static bool IsWeak(RawJoint j) => j.State == "inferred" || IsRebuilt(j) || (j.Conf.HasValue && j.Conf.Value < 0.3);
    }
}
