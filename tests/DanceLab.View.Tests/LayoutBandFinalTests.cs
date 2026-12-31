using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка итоговой карточки с полосой кнопок снизу (T110y4,
    /// specs/player/layout-gesture.md, S151, редакция 3, контракт «Окно», пункт про
    /// паузу и итоги): GameChrome строится в корне 1320 на 780 в потоке STA без окна
    /// (StaRunner), как в тесте меню паузы LayoutBandTests. Проверки:
    /// - на итогах внизу экрана полоса из двух кнопок «Старт» и «К трекам» по
    ///   StripMath.Slots(2, W, H, false): ширина 390 (кнопки не шире 0,50 H), ряд по центру,
    ///   верх 0,774 H, высота 0,164 H (допуск 1 пиксель); Fits по BuildStrip истинно;
    /// - кнопки полосы — цели жеста (Tag «band-target»), строка подсказки над полосой —
    ///   текст словаря GestureHints.GestureHintFinal («Рука: наведите на кнопку ·
    ///   Кивок: да»: на итогах покачивание ничего не делает, S151);
    /// - нижняя полоса HUD на итогах скрыта (правило UpdateBottomVisibility, T110y1b),
    ///   верхняя видна; уход с итогов ShowFinal(null) возвращает нижнюю полосу.
    /// </summary>
    public class LayoutBandFinalTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Допуск сравнений: 1 пиксель (как в LayoutBandTests).</summary>
        private const double Px = 1.0;

        /// <summary>Итоговая карточка (S151, T110y4): две кнопки полосы по Slots(2), ширина 390
        /// по центру, Fits истинно, строка подсказки — словарь жестов; нижняя полоса HUD на
        /// итогах скрыта, верхняя видна; ShowFinal(null) возвращает нижнюю полосу.</summary>
        [Fact]
        public void FinalCard_BandOfTwo_ByStripMath_BottomHudHidden()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var game = new GameChrome();
                    game.SetWindowSize(RootWidth, RootHeight);
                    game.ShowFinal("Трек пройден", "64%", "Грубые ошибки: 1");
                    var host = new Grid { Width = RootWidth, Height = RootHeight };
                    host.Children.Add(game.Overlay);
                    host.Measure(new Size(RootWidth, RootHeight));
                    host.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                    host.UpdateLayout();

                    // полоса итогов: две видимые доступные кнопки, цели жеста
                    var buttons = DescendantButtons(game.FinalBandRoot)
                        .Where(b => b.Visibility == Visibility.Visible && b.IsEnabled).ToList();
                    Assert.Equal(2, buttons.Count);
                    Assert.Equal("Старт", ButtonLabel(buttons[0]));
                    Assert.Equal("К трекам", ButtonLabel(buttons[1]));
                    Assert.All(buttons, b => Assert.Equal("band-target", b.Tag as string));

                    // геометрия по StripMath.Slots(2, W, H, false): ширина 390 (слот шире
                    // 0,50 H приравнивается к 0,50 H), ряд по центру, верх 0,774 H,
                    // высота 0,164 H
                    var slots = StripMath.Slots(2, RootWidth, RootHeight, false);
                    var rects = new List<Rect>();
                    for (var i = 0; i < buttons.Count; i++)
                    {
                        var rect = buttons[i].TransformToAncestor(host)
                            .TransformBounds(new Rect(buttons[i].RenderSize));
                        rects.Add(rect);
                        Assert.True(Math.Abs(rect.X - slots[i].X) <= Px,
                            "кнопка итогов " + i + ": X " + rect.X.ToString("0.00", CultureInfo.InvariantCulture)
                            + ", ожидался слот " + slots[i].X.ToString("0.00", CultureInfo.InvariantCulture));
                        Assert.True(Math.Abs(rect.Width - slots[i].Width) <= Px,
                            "кнопка итогов " + i + ": ширина " + rect.Width.ToString("0.00", CultureInfo.InvariantCulture)
                            + ", ожидалось " + slots[i].Width.ToString("0.00", CultureInfo.InvariantCulture));
                        Assert.True(Math.Abs(rect.Width - 390.0) <= Px,
                            "кнопка итогов " + i + " шире 0,50 H: " + rect.Width.ToString("0.00", CultureInfo.InvariantCulture));
                        Assert.True(Math.Abs(rect.Y - StripMath.BandTopFrac * RootHeight) <= Px,
                            "кнопка итогов " + i + ": верх " + rect.Y.ToString("0.00", CultureInfo.InvariantCulture)
                            + ", ожидался 0,774 H");
                        Assert.True(Math.Abs(rect.Height - StripMath.BandHeightFrac * RootHeight) <= Px,
                            "кнопка итогов " + i + ": высота " + rect.Height.ToString("0.00", CultureInfo.InvariantCulture));
                    }

                    // ряд по центру: левый отступ равен правому
                    var leftMargin = rects[0].X;
                    var rightMargin = RootWidth - (rects[1].X + rects[1].Width);
                    Assert.True(Math.Abs(leftMargin - rightMargin) <= Px,
                        "полоса итогов из двух не по центру: слева " + leftMargin.ToString("0.00", CultureInfo.InvariantCulture)
                        + ", справа " + rightMargin.ToString("0.00", CultureInfo.InvariantCulture));

                    // Fits по BuildStrip (S141): зоны кнопок полосы не сжаты
                    var zones = buttons.Select(b => ZoneOf(b, host)).ToList();
                    var built = GestureTargetsMath.BuildStrip(zones, RootWidth, RootHeight);
                    Assert.True(GestureTargetsMath.Fits(built, RootHeight),
                        "полоса итогов не проходит Fits по BuildStrip");

                    // строка подсказки над полосой — словарь жестов на итогах (S151):
                    // покачивание на итогах ничего не делает, слов про него нет
                    var hint = Descendants(game.FinalBandRoot)
                        .OfType<TextBlock>()
                        .FirstOrDefault(t => (t.Tag as string) == "no-gesture"
                            && t.Text == GestureHints.GestureHintFinal);
                    Assert.True(hint != null, "строка подсказки полосы итогов не найдена");
                    Assert.Equal("Рука: наведите на кнопку · Кивок: да · Голос: назовите команду", GestureHints.GestureHintFinal); // голос слушает и на итоговой карточке (S151, ux-login 7)

                    // нижняя полоса HUD на итогах скрыта, верхняя видна (S151, T110y1b)
                    Assert.Equal(Visibility.Collapsed, game.Bottom.Visibility);
                    Assert.Equal(Visibility.Visible, game.Top.Visibility);

                    // уход с итогов: полоса итогов скрыта, нижняя полоса HUD вернулась
                    game.ShowFinal(null, null, null);
                    host.UpdateLayout();
                    Assert.Equal(Visibility.Collapsed, game.FinalBandRoot.Visibility);
                    Assert.Equal(Visibility.Visible, game.Bottom.Visibility);
                    result = ("final-band", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "итоговая карточка без окна не строится: " + string.Join("; ", failures));
            Assert.True(result != null, "итоговая карточка не проверена");
        }

        // ------------------------------------------------------------------
        // Построение и измерение (вспомогательные методы — копии из LayoutBandTests)
        // ------------------------------------------------------------------

        private static Rect RectOf(FrameworkElement element, Grid host)
        {
            return element.TransformToAncestor(host).TransformBounds(new Rect(element.RenderSize));
        }

        private static Zone ZoneOf(FrameworkElement element, Grid host)
        {
            var rect = RectOf(element, host);
            return new Zone(rect.Left, rect.Top, rect.Width, rect.Height);
        }

        private static string ButtonLabel(Button button)
        {
            return button.Content is TextBlock label ? label.Text : button.GetType().Name;
        }

        private static IEnumerable<FrameworkElement> Descendants(DependencyObject node)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (child is FrameworkElement element)
                {
                    yield return element;
                }

                foreach (var descendant in Descendants(child))
                {
                    yield return descendant;
                }
            }
        }

        private static IEnumerable<Button> DescendantButtons(DependencyObject node)
        {
            foreach (var element in Descendants(node))
            {
                if (element is Button button)
                {
                    yield return button;
                }
            }
        }
    }
}
