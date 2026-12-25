// T111f8sl7: проверка показа точек шага показов полной настройки (SceneSetupPointMarkers,
// вынесен из PreGameChrome.SceneSetup.cs): кружки по долям площади, подсветка текущей точки,
// уход от нулевой площади, позиция кольца, скрытие дуги при пустом удержании, замыкание
// окружности при полной доле. Без окна, WPF-элементы в STA-потоке.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Показ точек полной настройки (T111f8sl7): раскладка кружков и кольца
    /// по долям игровой площади и геометрия дуги удержания.</summary>
    public class SceneSetupPointMarkersTests
    {
        /// <summary>Точки калибровки в долях площади (S112, T110s2) — те же числа, что
        /// у PreGameChrome.SceneSetupTargetFractions.</summary>
        private static readonly (double U, double V)[] Fractions =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        private static Ellipse[] MakeDots()
        {
            var dots = new Ellipse[5];
            for (var i = 0; i < dots.Length; i++)
            {
                dots[i] = new Ellipse { Width = 24, Height = 24 };
            }

            return dots;
        }

        /// <summary>Пиксель точки — (U · W; (1 − V) · H) площади минус половина кружка.</summary>
        [Fact]
        public void ApplyDots_PlacesDotsByAreaFractions()
        {
            StaRunner.Run(() =>
            {
                var dots = MakeDots();
                SceneSetupPointMarkers.ApplyDots(dots, Fractions, 400, 200, 0);
                Assert.Equal(48.0, Canvas.GetLeft(dots[1]), 6);
                Assert.Equal(18.0, Canvas.GetTop(dots[1]), 6);
                Assert.Equal(48.0, Canvas.GetLeft(dots[4]), 6);
                Assert.Equal(158.0, Canvas.GetTop(dots[4]), 6);
            });
        }

        /// <summary>Текущая точка непрозрачная, остальные тусклые (S112, T110s2).</summary>
        [Fact]
        public void ApplyDots_HighlightsOnlyCurrent()
        {
            StaRunner.Run(() =>
            {
                var dots = MakeDots();
                SceneSetupPointMarkers.ApplyDots(dots, Fractions, 400, 200, 2);
                Assert.Equal(1.0, dots[2].Opacity, 6);
                Assert.Equal(0.55, dots[1].Opacity, 6);
                Assert.Equal(0.55, dots[3].Opacity, 6);
            });
        }

        /// <summary>Площадь ещё не sized — раскладки нет.</summary>
        [Fact]
        public void ApplyDots_SkipsWhileAreaUnsized()
        {
            StaRunner.Run(() =>
            {
                var dots = MakeDots();
                SceneSetupPointMarkers.ApplyDots(dots, Fractions, 0, 0, 2);
                Assert.True(double.IsNaN(Canvas.GetLeft(dots[0])));
            });
        }

        /// <summary>Кольцо центрируется на подсвеченной точке (S112, T110s2).</summary>
        [Fact]
        public void ApplyPoint_CentersRingTrackOnPoint()
        {
            StaRunner.Run(() =>
            {
                var track = new Ellipse { Width = 48, Height = 48 };
                SceneSetupPointMarkers.ApplyPoint(track, 0.25, 0.75, 400, 200);
                Assert.Equal(76.0, Canvas.GetLeft(track), 6);
                Assert.Equal(26.0, Canvas.GetTop(track), 6);
            });
        }

        /// <summary>Доля 0 — дуги нет: кольцо скрыто, контур виден на шаге показов.</summary>
        [Fact]
        public void ApplyRing_ZeroProgressHidesArc()
        {
            StaRunner.Run(() =>
            {
                var ring = new Path();
                var track = new Ellipse { Width = 48, Height = 48 };
                SceneSetupPointMarkers.ApplyRing(ring, track, true, 0.5, 0.5, 400, 200, 0.0);
                Assert.Equal(Visibility.Hidden, ring.Visibility);
                Assert.Equal(Visibility.Visible, track.Visibility);
                Assert.Null(ring.Data);
            });
        }

        /// <summary>Доля 1 — замкнутая окружность из одной дуги с центром в точке.</summary>
        [Fact]
        public void ApplyRing_FullProgressClosesFigure()
        {
            StaRunner.Run(() =>
            {
                var ring = new Path();
                var track = new Ellipse { Width = 48, Height = 48 };
                SceneSetupPointMarkers.ApplyRing(ring, track, true, 0.5, 0.5, 400, 200, 1.0);
                Assert.Equal(Visibility.Visible, ring.Visibility);
                var geometry = Assert.IsType<PathGeometry>(ring.Data);
                var figure = geometry.Figures[0];
                Assert.True(figure.IsClosed);
                Assert.Single(figure.Segments);
                Assert.Equal(new Point(200, 76), figure.StartPoint);
            });
        }
    }
}
