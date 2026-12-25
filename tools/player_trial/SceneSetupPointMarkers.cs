// SceneSetupPointMarkers.cs — показ точек шага показов полной настройки сцены: кружки пяти
// точек, подсвеченная точка, кольцо заполнения удержания (S112, T110s2; T111f8sl7).
// Вынесено из PreGameChrome.SceneSetup.cs: чистый перенос тел ApplySceneSetupDots,
// ApplySceneSetupPoint и ApplySceneSetupRing; состояние остаётся в PreGameChrome и подаётся
// параметрами, поведение прежнее (specs/player/trial-pre-game.md).

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace PlayerTrial
{
    /// <summary>
    /// Показ точек шага показов полной настройки сцены (S112, T110s2): кружки пяти точек
    /// по долям игровой площади, позиция подсвеченной точки, кольцо заполнения удержания.
    /// T111f8sl7: вынесено из PreGameChrome.SceneSetup.cs без изменения поведения;
    /// зависимости подаются параметрами, состояние ведёт PreGameChrome.
    /// </summary>
    internal static class SceneSetupPointMarkers
    {
        /// <summary>Кружки пяти точек калибровки (S112, T110s2): пиксель точки —
        /// (U · W; (1 − V) · H) игровой площади; текущая подсвечена акцентом.</summary>
        public static void ApplyDots(Ellipse[] dots, (double U, double V)[] fractions,
            double areaWidth, double areaHeight, int pointIndex)
        {
            if (areaWidth <= 0 || areaHeight <= 0)
            {
                return; // площадь ещё не sized
            }

            for (var i = 0; i < dots.Length; i++)
            {
                var (u, v) = fractions[i];
                var x = u * areaWidth;
                var y = (1.0 - v) * areaHeight;
                Canvas.SetLeft(dots[i], x - (dots[i].Width / 2.0));
                Canvas.SetTop(dots[i], y - (dots[i].Height / 2.0));
                var current = i == pointIndex;
                dots[i].Fill = current ? GameStyle.Solid(GameStyle.AccentColor) : GameStyle.Solid(GameStyle.DimColor);
                dots[i].Opacity = current ? 1.0 : 0.55;
            }
        }
        /// <summary>Подсвеченная точка и кольцо по сохранённым долям (S112, T110s2):
        /// наружный диаметр кольца вдвое больше кружка — 48 пикселей.</summary>
        public static void ApplyPoint(Ellipse ringTrack, double pointU, double pointV,
            double areaWidth, double areaHeight)
        {
            if (areaWidth <= 0 || areaHeight <= 0)
            {
                return; // площадь ещё не sized
            }

            var x = pointU * areaWidth;
            var y = (1.0 - pointV) * areaHeight;
            Canvas.SetLeft(ringTrack, x - (ringTrack.Width / 2.0));
            Canvas.SetTop(ringTrack, y - (ringTrack.Height / 2.0));
        }
        /// <summary>Заполнение кольца удержания (S112, T110s2): дуга с центром в точке,
        /// от верха по часовой; доля 0 — дуги нет, 1 — замкнутая окружность.</summary>
        public static void ApplyRing(Path ring, Ellipse ringTrack, bool pointsLayerVisible,
            double pointU, double pointV, double areaWidth, double areaHeight, double ringProgress)
        {
            if (areaWidth <= 0 || areaHeight <= 0)
            {
                return;
            }

            var radius = ringTrack.Width / 2.0;
            var x = pointU * areaWidth;
            var y = (1.0 - pointV) * areaHeight;
            if (ringProgress <= 0.0)
            {
                ring.Visibility = Visibility.Hidden;
                ringTrack.Visibility = pointsLayerVisible
                    ? Visibility.Visible : Visibility.Hidden;
                return;
            }

            ring.Visibility = Visibility.Visible;
            ringTrack.Visibility = Visibility.Visible;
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
