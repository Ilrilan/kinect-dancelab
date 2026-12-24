using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using DanceLab.Capture;
using DanceLab.View;

namespace SensorView
{
    internal enum ViewKind
    {
        Front,
        Top,
    }

    /// <summary>Рисует скелет одним проходом OnRender (без элементов Shape): вид спереди (x, y) или сверху (x, z).</summary>
    internal sealed class SkeletonCanvas : FrameworkElement
    {
        private static readonly Brush Background = ViewGridPainter.Freeze(new SolidColorBrush(Color.FromRgb(0x14, 0x15, 0x19)));

        private readonly ViewKind kind;
        private SkeletonFrame? frame;
        private string trackerId = Topology.Kinect;
        private double[]? floor;
        private double hfovRad = 70.0 * Math.PI / 180.0;
        private string title;

        public SkeletonCanvas(ViewKind kind, string title)
        {
            this.kind = kind;
            this.title = title;
            ClipToBounds = true;
        }

        private double scalePx = 1;

        /// <summary>Рисовать полупрозрачный силуэт («призрак») под палочным скелетом.</summary>
        public bool ShowGhost { get; set; } = true;

        private string? faceText;
        private bool faceOk;

        /// <summary>Метка «лицо найдено или нет» в правом верхнем углу (Kinect Face API), null убирает.</summary>
        public void SetFace(string? text, bool ok)
        {
            if (faceText == text && faceOk == ok)
            {
                return;
            }

            faceText = text;
            faceOk = ok;
            InvalidateVisual();
        }

        private string? overlay;
        private bool overlayRed;

        /// <summary>Крупная надпись по центру (обратный отсчёт, идёт запись), null убирает.</summary>
        public void SetOverlay(string? text, bool red)
        {
            if (overlay == text && overlayRed == red)
            {
                return;
            }

            overlay = text;
            overlayRed = red;
            InvalidateVisual();
        }

        public void SetData(SkeletonFrame? newFrame, string newTrackerId, double[]? newFloor, double? newHFovRad)
        {
            frame = newFrame;
            trackerId = newTrackerId;
            floor = newFloor;
            if (newHFovRad.HasValue)
            {
                hfovRad = newHFovRad.Value;
            }

            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            var w = ActualWidth;
            var h = ActualHeight;
            dc.DrawRectangle(Background, null, new Rect(0, 0, w, h));
            if (w < 50 || h < 50)
            {
                return;
            }

            var sign = Topology.ScreenXSign(trackerId);
            Func<double, double, Point> map;
            double scale;

            if (kind == ViewKind.Front)
            {
                scale = h / 3.0;
                var shiftX = FirstUserRootX();
                var cx = (w / 2) - (sign * shiftX * scale);
                var cy = h * 0.58;
                map = (x, y) => new Point(cx + (sign * x * scale), cy - (y * scale));
                ViewGridPainter.DrawFrontGrid(dc, w, h, cx, cy, scale, floor, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            }
            else
            {
                scale = Math.Min((h - 40) / 5.0, w / 5.0);
                var cx = w / 2;
                map = (x, z) => new Point(cx + (sign * x * scale), h - 20 - (z * scale));
                ViewGridPainter.DrawTopGrid(dc, w, h, cx, scale, hfovRad, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            }

            scalePx = scale;
            if (faceText != null)
            {
                var fb = new SolidColorBrush(faceOk ? Color.FromRgb(0x66, 0xbb, 0x6a) : Color.FromRgb(0xef, 0x53, 0x50));
                var ft = new FormattedText(faceText, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Segoe UI Semibold"), 15, fb, VisualTreeHelper.GetDpi(this).PixelsPerDip);
                dc.DrawText(ft, new Point(w - ft.Width - 10, 8));
            }

            ViewGridPainter.Text(dc, title, 8, 6, 13, ViewGridPainter.LabelBrush, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            if (overlay != null)
            {
                var ft = new FormattedText(overlay, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Segoe UI Semibold"), Math.Max(16, Math.Min(w / 14, 44)), overlayRed ? Brushes.OrangeRed : Brushes.Gold, VisualTreeHelper.GetDpi(this).PixelsPerDip);
                dc.DrawText(ft, new Point((w - ft.Width) / 2, (h - ft.Height) / 3));
            }

            if (frame == null)
            {
                return;
            }

            for (var u = 0; u < frame.Users.Count; u++)
            {
                var user = frame.Users[u];
                if (ShowGhost)
                {
                    ViewGhostPainter.DrawGhost(dc, user, map, trackerId, kind, scalePx);
                }

                ViewFigurePainter.DrawUser(dc, user, map, trackerId, kind, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            }
        }

        private double FirstUserRootX()
        {
            if (frame == null || frame.Users.Count == 0)
            {
                return 0;
            }

            var root = Topology.Root(trackerId);
            foreach (var j in frame.Users[0].Joints)
            {
                if (j.Name == root && !ViewFigurePainter.IsMissing(j))
                {
                    return j.X;
                }
            }

            return 0;
        }
    }
}
