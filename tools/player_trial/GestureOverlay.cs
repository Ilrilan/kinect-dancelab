using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace PlayerTrial
{
    /// <summary>
    /// Прозрачный слой жестов поверх обеих ступеней окна (specs/player/trial-gesture-menu.md, S74, S75, T76):
    /// курсор (полупрозрачный тёмный диск 26 с белой обводкой), кольцо задержки (окружность 44 на тёмной дорожке, от вертикали
    /// по часовой), рамка активного элемента (отступ 6, радиус 12). Мышь слой не перехватывает.
    /// </summary>
    internal sealed class GestureOverlay
    {
        private const double RingDiameter = 44.0;

        private readonly Ellipse cursor = new Ellipse
        {
            Width = 26,
            Height = 26,
            StrokeThickness = 2.5,
            Stroke = Brushes.White,
            Fill = new SolidColorBrush(Color.FromArgb(0xA6, 0x2A, 0x2C, 0x34)), // полупрозрачный тёмный диск: виден на светлой кнопке, надпись под ним читается
        };

        private readonly Ellipse ring = new Ellipse
        {
            Width = RingDiameter,
            Height = RingDiameter,
            StrokeThickness = 4,
            Stroke = GameStyle.Solid(GameStyle.ScoreColor),
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            RenderTransform = new RotateTransform(-90.0),
            RenderTransformOrigin = new Point(0.5, 0.5),
            Visibility = Visibility.Collapsed,
        };

        private readonly Ellipse ringTrack = new Ellipse
        {
            Width = RingDiameter,
            Height = RingDiameter,
            StrokeThickness = 4,
            Stroke = new SolidColorBrush(Color.FromArgb(0xD8, 0x0B, 0x0C, 0x10)), // тёмная дорожка под кольцом: видна и на светлой кнопке
            Visibility = Visibility.Collapsed,
        };

        private readonly Border frame = new Border
        {
            BorderThickness = new Thickness(2),
            BorderBrush = GameStyle.Solid(GameStyle.AccentColor),
            CornerRadius = new CornerRadius(12),
            Visibility = Visibility.Collapsed,
        };

        /// <summary>Слой в корневой сетке окна; скрыт, пока жестов нет.</summary>
        public Canvas Root { get; } = new Canvas { IsHitTestVisible = false, ClipToBounds = true, Visibility = Visibility.Collapsed };

        public GestureOverlay()
        {
            Root.Children.Add(frame);
            Root.Children.Add(ringTrack);
            Root.Children.Add(ring);
            Root.Children.Add(cursor);
        }

        /// <summary>Курсор в координатах окна; dwell01 больше нуля показывает кольцо задержки; рамка активного элемента снимается.</summary>
        public void SetCursor(double x, double y, double dwell01)
        {
            Root.Visibility = Visibility.Visible;
            Canvas.SetLeft(cursor, x - 13.0);
            Canvas.SetTop(cursor, y - 13.0);

            var circumference = Math.PI * RingDiameter;
            var filled = Math.Max(0.0, Math.Min(1.0, dwell01)) * circumference;
            ring.StrokeDashArray = new DoubleCollection { Math.Max(0.01, filled), circumference + 1.0 };
            ring.Visibility = dwell01 > 0.0 ? Visibility.Visible : Visibility.Collapsed;
            ringTrack.Visibility = ring.Visibility;
            Canvas.SetLeft(ringTrack, x - (RingDiameter / 2.0));
            Canvas.SetTop(ringTrack, y - (RingDiameter / 2.0));
            Canvas.SetLeft(ring, x - (RingDiameter / 2.0));
            Canvas.SetTop(ring, y - (RingDiameter / 2.0));
            frame.Visibility = Visibility.Collapsed;
        }

        /// <summary>Рамка активного элемента вокруг его границ с отступом 6.</summary>
        public void Highlight(Rect bounds)
        {
            frame.Visibility = Visibility.Visible;
            Canvas.SetLeft(frame, bounds.Left - 6.0);
            Canvas.SetTop(frame, bounds.Top - 6.0);
            frame.Width = bounds.Width + 12.0;
            frame.Height = bounds.Height + 12.0;
        }

        /// <summary>Слой пуст и скрыт.</summary>
        public void Clear()
        {
            frame.Visibility = Visibility.Collapsed;
            ring.Visibility = Visibility.Collapsed;
            ringTrack.Visibility = Visibility.Collapsed;
            Root.Visibility = Visibility.Collapsed;
        }
    }
}
