using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class LayoutBandFixTests
    {
        /// <summary>Отступ кольца индикатора листания от края окна, пикселей (T110y1b).</summary>
        private const double RingEdge = 6.0;

        /// <summary>Индикатор листания экрана положений паузы (S149, правка T110y2f): на
        /// странице 1 кольцо «›» целиком внутри игровой площади с отступом не меньше 6 пикселей,
        /// диаметр min(0,113 H; поле − 12) = 76,14, центр — середина бокового поля справа и
        /// центр полосы по вертикали; стрелка 0,06 H = 46,8. Показ ставит построение полосы —
        /// без SetPausePageIndicator из теста; на «Ракурсах эталона» индикатор скрыт.</summary>
        [Fact]
        public void PauseCameraScreen_Page1_IndicatorRing_InsideArea()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var game = new GameChrome();
                    game.SetWindowSize(RootWidth, RootHeight);
                    game.SetPauseCameraScreens(new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, 1, 1, 3);
                    game.OpenPauseCamera(); // показ индикатора — от построения полосы (S149)
                    var host = new Grid { Width = RootWidth, Height = RootHeight };
                    host.Children.Add(game.Overlay);
                    host.Measure(new Size(RootWidth, RootHeight));
                    host.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                    host.UpdateLayout();

                    Assert.True(game.PausePageIndicatorVisible,
                        "индикатор листания не показан на странице 1 сразу после открытия экрана");
                    var ring = game.PausePageRingForwardElement;
                    Assert.Equal(Visibility.Visible, ring.Visibility);
                    var rect = ring.TransformToAncestor(host).TransformBounds(new Rect(ring.RenderSize));
                    Assert.True(rect.Left >= RingEdge - Px,
                        "кольцо ближе 6 пикселей к левому краю: " + rect.Left.ToString("0.00", CultureInfo.InvariantCulture));
                    Assert.True(rect.Top >= RingEdge - Px,
                        "кольцо ближе 6 пикселей к верхнему краю: " + rect.Top.ToString("0.00", CultureInfo.InvariantCulture));
                    Assert.True(rect.Right <= RootWidth - RingEdge + Px,
                        "кольцо ближе 6 пикселей к правому краю: правый край " + rect.Right.ToString("0.00", CultureInfo.InvariantCulture));
                    Assert.True(rect.Bottom <= RootHeight - RingEdge + Px,
                        "кольцо ближе 6 пикселей к нижнему краю: " + rect.Bottom.ToString("0.00", CultureInfo.InvariantCulture));

                    // диаметр — меньшее из 0,113 H (88,14) и (поле − 12) = 76,14; центр — середина
                    // бокового поля справа и центр полосы (0,05 заголовка + зазор + полполосы)
                    var margin = 0.113 * RootHeight;
                    var expectedDiameter = Math.Min(0.113 * RootHeight, margin - 12.0);
                    Assert.True(Math.Abs(rect.Width - expectedDiameter) <= Px,
                        "диаметр кольца " + rect.Width.ToString("0.00", CultureInfo.InvariantCulture)
                        + ", ожидалось " + expectedDiameter.ToString("0.00", CultureInfo.InvariantCulture));
                    Assert.True(Math.Abs((rect.Left + rect.Right) / 2.0 - (RootWidth - margin / 2.0)) <= Px,
                        "центр кольца не в середине бокового поля справа");
                    // центр полосы внутри подложки экрана (0,05 заголовка + зазор
                    // StripMath.BandGapFrac + полполосы) плюс верх подложки в окне — без окна
                    // выравнивание видит холст
                    var canvas = (Canvas)ring.Parent;
                    var canvasRect = canvas.TransformToAncestor(host).TransformBounds(new Rect(canvas.RenderSize));
                    var centerY = canvasRect.Top + (0.05 + StripMath.BandGapFrac + StripMath.BandHeightFrac / 2.0) * RootHeight;
                    Assert.True(Math.Abs((rect.Top + rect.Bottom) / 2.0 - centerY) <= Px,
                        "центр кольца не в центре полосы по вертикали");

                    // стрелка «›» шрифтом 0,06 H = 46,8 (правка T110y1b)
                    var arrow = (TextBlock)game.PausePageArrowForwardElement;
                    Assert.Equal(Visibility.Visible, arrow.Visibility);
                    Assert.True(Math.Abs(arrow.FontSize - 0.06 * RootHeight) <= Px,
                        "шрифт стрелки " + arrow.FontSize.ToString("0.00", CultureInfo.InvariantCulture)
                        + ", ожидался " + (0.06 * RootHeight).ToString("0.00", CultureInfo.InvariantCulture));

                    // «Ракурсы эталона» через угловую кнопку страницы 2: индикатор скрыт.
                    // Кнопка объявляет Press PauseViewsScreen (T111f5d2p), экран открывает
                    // действие таблицы (OpenViews) — зовём его же, как проводку окна
                    game.TurnPauseCameraPage(1);
                    host.UpdateLayout();
                    var corner = DescendantButtons(game.PauseCameraRoot)
                        .First(b => b.Content is TextBlock text && text.Text == "Ракурсы ›");
                    Assert.Equal(CommandKind.Press, FlowDecl.GetKind(corner));
                    Assert.Equal(Targets.PauseViewsScreen, FlowDecl.GetTarget(corner));
                    game.OpenPauseViews();
                    host.UpdateLayout();
                    Assert.False(game.PausePageIndicatorVisible,
                        "индикатор листания показан на «Ракурсах эталона»");
                    result = ("pause-indicator", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "индикатор паузы без окна не проверен: " + string.Join("; ", failures));
            Assert.True(result != null, "индикатор паузы не проверен");
        }

        /// <summary>Угловая кнопка экрана положений паузы (S146, правка T110y2f): на странице 1
        /// её нет (null), после листания на страницу 2 — кнопка «Ракурсы ›» самой страницы.</summary>
        [Fact]
        public void PauseCameraScreen_CornerButton_ByPage()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var game = new GameChrome();
                    game.SetWindowSize(RootWidth, RootHeight);
                    game.SetPauseCameraScreens(new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, 1, 1, 3);
                    game.OpenPauseCamera();
                    var host = new Grid { Width = RootWidth, Height = RootHeight };
                    host.Children.Add(game.Overlay);
                    host.Measure(new Size(RootWidth, RootHeight));
                    host.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                    host.UpdateLayout();

                    Assert.Null(game.PauseCameraCornerButton); // страница 1: пять положений без угла
                    game.TurnPauseCameraPage(1);
                    host.UpdateLayout();
                    var expected = DescendantButtons(game.PauseCameraRoot)
                        .First(b => b.Content is TextBlock text && text.Text == "Ракурсы ›");
                    Assert.Same(expected, game.PauseCameraCornerButton);
                    result = ("pause-corner", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "угловая кнопка паузы без окна не проверена: " + string.Join("; ", failures));
            Assert.True(result != null, "угловая кнопка паузы не проверена");
        }
    }
}
