// SceneCheckMockLayout.cs — разметка макета быстрой проверки: рамка 16:9, точка, кольцо
// удержания (S114, T109t4, T110s3; T111f8sl31). Вынесено из PreGameChrome.SceneCheck.cs:
// чистый перенос методов UpdateSceneCheckMockSize/ApplySceneCheckPoint/ApplySceneCheckRing,
// элементы и состояние проверки передаются параметрами.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace DanceLab.Player
{
    /// <summary>
    /// Разметка макета быстрой проверки (S114, T109t4, T110s3): наибольший прямоугольник
    /// 16:9 области хоста в рамке, подсвеченная точка по долям u/v, дуга кольца удержания.
    /// T111f8sl31: вынесено из PreGameChrome.SceneCheck.cs без изменения поведения.
    /// </summary>
    internal sealed class SceneCheckMockLayout
    {
        private readonly FrameworkElement view;
        private readonly Grid host;
        private readonly FrameworkElement frame;
        private readonly UIElement point;
        private readonly FrameworkElement ringTrack;
        private readonly Path ring;

        public SceneCheckMockLayout(FrameworkElement view, Grid host, FrameworkElement frame,
            UIElement point, FrameworkElement ringTrack, Path ring)
        {
            this.view = view;
            this.host = host;
            this.frame = frame;
            this.point = point;
            this.ringTrack = ringTrack;
            this.ring = ring;
        }

        /// <summary>Размер макета проверки (T109t4): наибольший прямоугольник 16:9 области
        /// колонок 1-4 от ряда 1 до ряда 2; рамка акцентная 2 пикселя, точка пересчитывается.</summary>
        public void ApplyMockSize(double pointU, double pointV, double ringProgress)
        {
            var regionWidth = host.ActualWidth;
            var regionHeight = host.ActualHeight;
            if (regionWidth <= 0 || regionHeight <= 0)
            {
                return; // область ещё не размечена
            }

            var mockHeight = Math.Min(regionHeight, regionWidth * 9.0 / 16.0);
            var mockWidth = mockHeight * 16.0 / 9.0;
            frame.Width = mockWidth;
            frame.Height = mockHeight;
            ApplyPoint(pointU, pointV, ringProgress);
        }

        /// <summary>Точка проверки на макете по долям u/v (T109t4): с отступом от краёв на
        /// радиус круга; макет ещё не sized — позиция от нуля, пересчитает размер. Кольцо
        /// заполнения стоит вокруг точки (S114, T110s3), как на шаге показов (T110s2).</summary>
        public void ApplyPoint(double pointU, double pointV, double ringProgress)
        {
            var width = view.ActualWidth > 0 ? view.ActualWidth : view.Width;
            var height = view.ActualHeight > 0 ? view.ActualHeight : view.Height;
            if (width <= 0 || height <= 0 || double.IsNaN(width) || double.IsNaN(height))
            {
                return;
            }

            var x = Math.Max(12.0, Math.Min(width - 12.0, pointU * width));
            var y = Math.Max(12.0, Math.Min(height - 12.0, (1.0 - pointV) * height));
            Canvas.SetLeft(point, x - 12.0);
            Canvas.SetTop(point, y - 12.0);
            Canvas.SetLeft(ringTrack, x - (ringTrack.Width / 2.0));
            Canvas.SetTop(ringTrack, y - (ringTrack.Height / 2.0));
            ApplyRing(pointU, pointV, ringProgress);
        }

        /// <summary>Заполнение кольца удержания проверки (S114, T110s3): дуга с центром в
        /// точке, от верха по часовой; доля 0 — дуги нет, 1 — замкнутая окружность; геометрия
        /// та же, что у кольца шага показов полной настройки (T110s2).</summary>
        public void ApplyRing(double pointU, double pointV, double ringProgress)
        {
            var width = view.ActualWidth > 0 ? view.ActualWidth : view.Width;
            var height = view.ActualHeight > 0 ? view.ActualHeight : view.Height;
            if (width <= 0 || height <= 0 || double.IsNaN(width) || double.IsNaN(height))
            {
                return;
            }

            var radius = ringTrack.Width / 2.0;
            var x = Math.Max(12.0, Math.Min(width - 12.0, pointU * width));
            var y = Math.Max(12.0, Math.Min(height - 12.0, (1.0 - pointV) * height));
            if (ringProgress <= 0.0)
            {
                ring.Visibility = Visibility.Hidden;
                return;
            }

            ring.Visibility = Visibility.Visible;
            var progress = Math.Min(ringProgress, 1.0);
            var sweep = 2.0 * Math.PI * progress;
            var endX = x + (radius * Math.Sin(sweep));
            var endY = y - (radius * Math.Cos(sweep));
            var figure = new PathFigure
            {
                StartPoint = new Point(x, y - radius),
                IsClosed = progress >= 1.0,
            };
            figure.Segments.Add(new ArcSegment
            {
                Point = new Point(endX, endY),
                Size = new Size(radius, radius),
                IsLargeArc = progress > 0.5,
                SweepDirection = SweepDirection.Clockwise,
            });
            ring.StrokeStartLineCap = PenLineCap.Round;
            ring.StrokeEndLineCap = PenLineCap.Round;
            ring.Data = new PathGeometry(new[] { figure });
        }
    }
}
