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
        /// <summary>Возврат к экранам до игры после смены размера окна (T110y3d): главное меню
        /// размечается в площади 1320 на 780; корень сворачивается (игра), площадь уменьшается
        /// до 1100 на 660 — SizeChanged у свёрнутого корня не приходит, строки рамки остаются
        /// от прежней высоты; после показа корня («К трекам», ApplyStage) рамка пересчитывается
        /// от площади: низ корня равен высоте площади, шапка и кнопки полосы целиком внутри.</summary>
        [Fact]
        public void MainMenu_AfterShowInShrunkArea_FitsShrunkArea()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var chrome = new PreGameChrome();
                    DemoProfilesInto(chrome);
                    var window = new Grid();
                    var area = new Grid(); // площадь — родитель корня, как shell у окна
                    window.Children.Add(area);
                    area.Children.Add(chrome.Root);
                    chrome.Show(PreGameScreen.Menu);
                    ArrangeAt(window, area, RootWidth, RootHeight); // 1320 на 780

                    // свёрнутый корень (игра): площадь уменьшается, SizeChanged не приходит;
                    // очередь разметки вычищена целиком, как у окна после смены размера
                    chrome.Root.Visibility = Visibility.Collapsed;
                    ArrangeAt(window, area, 1100.0, 660.0);
                    area.UpdateLayout();

                    // показ корня («К трекам», ApplyStage): рамка пересчитывается от площади,
                    // потому что SizeChanged у корня после показа может не прийти (T110y3d);
                    // дальше — пассивный проход разметки, как у окна перед проверкой раскладки
                    chrome.Root.Visibility = Visibility.Visible;
                    chrome.RefreshBandFrame();
                    chrome.Root.UpdateLayout();

                    var rootRect = chrome.Root.TransformToAncestor(area)
                        .TransformBounds(new Rect(chrome.Root.RenderSize));
                    Assert.True(Math.Abs(rootRect.Bottom - 660.0) <= Px,
                        "низ корня " + rootRect.Bottom.ToString("0.0", CultureInfo.InvariantCulture)
                        + " не равен высоте площади 660: высота корня "
                        + chrome.Root.ActualHeight.ToString("0.0", CultureInfo.InvariantCulture));
                    var clipped = new List<string>();
                    foreach (var button in DescendantButtons(chrome.Root))
                    {
                        if (button.Visibility != Visibility.Visible)
                        {
                            continue;
                        }

                        var rect = button.TransformToAncestor(area)
                            .TransformBounds(new Rect(button.RenderSize));
                        if (rect.Bottom > 660.0 + Px || rect.Right > 1100.0 + Px
                            || rect.Top < -Px || rect.Left < -Px)
                        {
                            clipped.Add((button.Content is TextBlock text ? text.Text : button.Tag?.ToString() ?? "?")
                                + " " + rect.Left.ToString("0", CultureInfo.InvariantCulture)
                                + "," + rect.Top.ToString("0", CultureInfo.InvariantCulture) + " "
                                + rect.Width.ToString("0", CultureInfo.InvariantCulture)
                                + "x" + rect.Height.ToString("0", CultureInfo.InvariantCulture));
                        }
                    }

                    Assert.True(clipped.Count == 0,
                        "кнопки за пределами площади 1100 на 660 после показа корня: "
                        + string.Join("; ", clipped));
                    result = ("menu-after-shrink", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0,
                "меню после смены площади не проверено: " + string.Join("; ", failures));
            Assert.True(result != null, "меню после смены площади не проверено");
        }

        /// <summary>Видимое уменьшение площади на том же экране (T110y3d2): меню 1320 на 780,
        /// корень всё время виден, площадь уменьшается до 1100 на 660 — без смены экрана и без
        /// явного вызова RefreshBandFrame рамка следует за площадью: низ корня равен высоте
        /// площади (допуск 1 пиксель), шапка и кнопки полосы целиком внутри.</summary>
        [Fact]
        public void MainMenu_VisibleShrink_FollowsArea()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var chrome = new PreGameChrome();
                    DemoProfilesInto(chrome);
                    var window = new Grid();
                    var area = new Grid(); // площадь — родитель корня, как shell у окна
                    window.Children.Add(area);
                    area.Children.Add(chrome.Root);
                    chrome.Show(PreGameScreen.Menu);
                    ArrangeAt(window, area, RootWidth, RootHeight); // 1320 на 780

                    // уменьшение окна (F11, мышью) на том же экране: SizeChanged у корня не
                    // приходит, пока сумму абсолютных строк никто не пересчитает (T110y3d2)
                    ArrangeAt(window, area, 1100.0, 660.0);
                    area.UpdateLayout();
                    window.UpdateLayout();

                    var rootRect = chrome.Root.TransformToAncestor(area)
                        .TransformBounds(new Rect(chrome.Root.RenderSize));
                    Assert.True(Math.Abs(rootRect.Bottom - 660.0) <= Px,
                        "низ корня " + rootRect.Bottom.ToString("0.0", CultureInfo.InvariantCulture)
                        + " не равен высоте площади 660: высота корня "
                        + chrome.Root.ActualHeight.ToString("0.0", CultureInfo.InvariantCulture));
                    var clipped = new List<string>();
                    foreach (var button in DescendantButtons(chrome.Root))
                    {
                        if (button.Visibility != Visibility.Visible)
                        {
                            continue;
                        }

                        var rect = button.TransformToAncestor(area)
                            .TransformBounds(new Rect(button.RenderSize));
                        if (rect.Bottom > 660.0 + Px || rect.Right > 1100.0 + Px
                            || rect.Top < -Px || rect.Left < -Px)
                        {
                            clipped.Add((button.Content is TextBlock text ? text.Text : button.Tag?.ToString() ?? "?")
                                + " " + rect.Left.ToString("0", CultureInfo.InvariantCulture)
                                + "," + rect.Top.ToString("0", CultureInfo.InvariantCulture) + " "
                                + rect.Width.ToString("0", CultureInfo.InvariantCulture)
                                + "x" + rect.Height.ToString("0", CultureInfo.InvariantCulture));
                        }
                    }

                    Assert.True(clipped.Count == 0,
                        "кнопки за пределами площади 1100 на 660: " + string.Join("; ", clipped));
                    result = ("menu-visible-shrink", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0,
                "меню при видимом уменьшении не проверено: " + string.Join("; ", failures));
            Assert.True(result != null, "меню при видимом уменьшении не проверено");
        }
    }
}
