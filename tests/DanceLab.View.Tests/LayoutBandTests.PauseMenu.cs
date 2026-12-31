using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class LayoutBandTests
    {
        // ------------------------------------------------------------------
        // 4. Меню паузы (GameChrome без окна): полоса четырёх по Slots(4).
        // ------------------------------------------------------------------

        [Fact]
        public void PauseMenu_FourBandButtons_ByStripMath()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var game = new GameChrome();
                    game.SetWindowSize(RootWidth, RootHeight);
                    game.SetPauseMenuHint(string.Empty);
                    game.SetPauseMenu(true);
                    var host = new Grid { Width = RootWidth, Height = RootHeight };
                    host.Children.Add(game.Overlay);
                    host.Measure(new Size(RootWidth, RootHeight));
                    host.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                    host.UpdateLayout();
                    var buttons = DescendantButtons(game.PauseMenuRoot)
                        .Where(b => b.Visibility == Visibility.Visible && b.IsEnabled).ToList();
                    Assert.Equal(4, buttons.Count);
                    var slots = StripMath.Slots(4, RootWidth, RootHeight, false);
                    for (var i = 0; i < buttons.Count; i++)
                    {
                        var rect = buttons[i].TransformToAncestor(host)
                            .TransformBounds(new Rect(buttons[i].RenderSize));
                        Assert.True(Math.Abs(rect.Width - slots[i].Width) <= Px,
                            "кнопка паузы " + i + ": ширина " + rect.Width.ToString("0.00", CultureInfo.InvariantCulture)
                            + ", ожидалось " + slots[i].Width.ToString("0.00", CultureInfo.InvariantCulture));
                        Assert.True(Math.Abs(rect.Y - StripMath.BandTopFrac * RootHeight) <= Px,
                            "кнопка паузы " + i + ": верх " + rect.Y.ToString("0.00", CultureInfo.InvariantCulture));
                    }

                    // нижняя полоса HUD на паузе скрыта, верхняя видна (S148)
                    Assert.Equal(Visibility.Collapsed, game.Bottom.Visibility);
                    Assert.Equal(Visibility.Visible, game.Top.Visibility);
                    result = ("pause", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "меню паузы без окна не строится: " + string.Join("; ", failures));
            Assert.True(result != null, "меню паузы не проверено");
        }

        // ------------------------------------------------------------------
        // 7. Нижняя полоса HUD: повторные SetPauseMenu(false) не возвращают полосу,
        //    скрытую методом видимости (правка первого контура T110y1b, пункт 6:
        //    после F4 полоса снова становилась видимой).
        // ------------------------------------------------------------------

        [Fact]
        public void PauseMenu_RepeatedClose_DoesNotShowHiddenBottom()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var game = new GameChrome();
                    game.UpdateBottomVisibility(false); // как после F4: отладка прячет полосу
                    Assert.Equal(Visibility.Collapsed, game.Bottom.Visibility);
                    game.SetPauseMenu(false);
                    game.SetPauseMenu(false);
                    game.SetPauseMenu(false);
                    Assert.Equal(Visibility.Collapsed, game.Bottom.Visibility);

                    // в игровом оформлении полоса видна, меню паузы прячет её, закрытие возвращает
                    game.UpdateBottomVisibility(true);
                    Assert.Equal(Visibility.Visible, game.Bottom.Visibility);
                    game.SetPauseMenu(true);
                    Assert.Equal(Visibility.Collapsed, game.Bottom.Visibility);
                    game.SetPauseMenu(false);
                    Assert.Equal(Visibility.Visible, game.Bottom.Visibility);

                    // строка подсказки меню паузы получает текст из словаря (S148, T110y1b):
                    // как подсказка полосы, но без «и назад» — на паузе покачивание продолжает танец;
                    // на паузе голос слушает (S84), и строка его называет (T112z-e3-a-b)
                    Assert.Equal("Рука: наведите на кнопку · Кивок: да · Покачивание: нет", GestureHints.GestureHintPause);
                    // главное меню — та же строка словаря без «и назад» и без слова про голос (T110y2f, labels.md)
                    Assert.Equal("Рука: наведите на кнопку · Кивок: да · Покачивание: нет", GestureHints.GestureHintMenu);
                    var chrome = new PreGameChrome();
                    Assert.Equal("Рука: наведите на кнопку · Кивок: да · Покачивание: нет · Голос: назовите команду",
                        chrome.MenuHintText);
                    result = ("pause-bottom", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "нижняя полоса без окна не проверена: " + string.Join("; ", failures));
            Assert.True(result != null, "нижняя полоса не проверена");
        }
    }
}
