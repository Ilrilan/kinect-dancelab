using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка новой рамки «Кнопки снизу» (T110y1, specs/player/trial-layout-gesture.md,
    /// редакция 3: «Считалка», S141, S143, S148, S149, контракт «Безоконная проверка раскладки»):
    /// экран строится в корне 1320 на 780 в потоке STA без окна (StaRunner), разметка
    /// Measure/Arrange/UpdateLayout, цели собираются по правилу окна CollectGestureTargets
    /// (видимые доступные кнопки без Tag «no-gesture» и элементы с Gesture.Action), зоны полосы —
    /// по BuildStrip, прочих целей — по Build.
    ///
    /// Проверки по брифу T110y1:
    /// - главное меню: пять кнопок полосы, слоты по StripMath.Slots(5, 1320, 780, false) —
    ///   X 48,36; 297,85; 547,34; 796,84; 1046,33, ширина 225,31, верх 603,72, высота 127,92
    ///   (допуск 1 пиксель); Fits истинно по BuildStrip; полоса не ниже 0,774 H. Бриф ждёт
    ///   7 целей на меню: по коду их 6 — в шапке меню одна плашка (профиль), «‹ Назад» нет
    ///   (S142); расхождение брифа с кодом записано в отчёт задачи, тест держит 6;
    /// - «Стиль», страница 1: пять кнопок с листанием шириной 209,4 и полем 88,14,
    ///   индикатор листания показан;
    /// - узкое окно 1287 на 780 (площадь 1,65 к 1): Fits истинно, кнопка не уже 0,25 H;
    /// - меню паузы (GameChrome без окна): четыре кнопки шириной 287,7 по
    ///   StripMath.Slots(4, W, H, false).
    /// </summary>
    public class LayoutBandTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Ширина узкого окна (площадь 1,65 к 1, «Считалка»): 1287 на 780.</summary>
        private const double NarrowRootWidth = 1287.0;

        /// <summary>Допуск сравнений: 1 пиксель (бриф T110y1).</summary>
        private const double Px = 1.0;

        private sealed class BandLayout
        {
            public PreGameChrome Chrome = null!;
            public double Width;
            public double Height;

            /// <summary>Границы целей полосы (Tag «band-target») в порядке сбора.</summary>
            public List<Zone> BandBounds = new List<Zone>();

            /// <summary>Границы всех целей в порядке сбора.</summary>
            public List<Zone> AllBounds = new List<Zone>();

            /// <summary>Имена целей (текст кнопки) в порядке сбора.</summary>
            public List<string> Names = new List<string>();

            /// <summary>Зоны полосы по GestureTargetsMath.BuildStrip.</summary>
            public List<Zone> StripZones = new List<Zone>();

            /// <summary>Fits по зонам полосы.</summary>
            public bool StripFits;
        }

        // ------------------------------------------------------------------
        // 1. Главное меню: полоса из пяти по счёту «Считалки».
        // ------------------------------------------------------------------

        [Fact]
        public void MenuScreen_BandButtons_ByStripMath()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Menu);
            });

            Assert.True(layout.Chrome.IsBandFrame, "главное меню в новой рамке");
            Assert.Equal(5, layout.BandBounds.Count);
            var slots = StripMath.Slots(5, layout.Width, layout.Height, false);
            var expectedX = new[] { 48.36, 297.85, 547.34, 796.84, 1046.33 };
            for (var i = 0; i < layout.BandBounds.Count; i++)
            {
                var bound = layout.BandBounds[i];
                Assert.True(Math.Abs(bound.X - expectedX[i]) <= Px,
                    "кнопка " + i + " меню: X " + bound.X.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось " + expectedX[i].ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(bound.X - slots[i].X) <= Px,
                    "кнопка " + i + " меню: X не из StripMath.Slots");
                Assert.True(Math.Abs(bound.Width - slots[i].Width) <= Px,
                    "кнопка " + i + " меню: ширина " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось " + slots[i].Width.ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(bound.Y - StripMath.BandTopFrac * layout.Height) <= Px,
                    "кнопка " + i + " меню: верх " + bound.Y.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидался 0,774 H");
                Assert.True(Math.Abs(bound.Height - StripMath.BandHeightFrac * layout.Height) <= Px,
                    "кнопка " + i + " меню: высота " + bound.Height.ToString("0.00", CultureInfo.InvariantCulture));
            }

            // полоса не ниже 0,774 H: верх всех кнопок полосы
            Assert.True(layout.BandBounds.All(b => b.Y >= StripMath.BandTopFrac * layout.Height - Px),
                "кнопки полосы выше 0,774 H");

            // Fits по зонам полосы (BuildStrip)
            Assert.True(layout.StripFits, "полоса главного меню не проходит Fits по BuildStrip");

            // целей на меню: 6 — плашка профиля в шапке и пять кнопок полосы («‹ Назад»
            // в шапке меню нет, S142); бриф ждал 7 — расхождение записано в отчёт задачи
            Assert.Equal(6, layout.AllBounds.Count);
        }

        // ------------------------------------------------------------------
        // 2. «Стиль», страница 1: пять кнопок с листанием, индикатор показан.
        // ------------------------------------------------------------------

        [Fact]
        public void StylesScreen_Page1_PagedBand_WithIndicator()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                GameCatalogInto(chrome);
                chrome.Show(PreGameScreen.Styles);
            });

            Assert.True(layout.Chrome.IsBandFrame, "«Стиль» в новой рамке");
            Assert.Equal(5, layout.BandBounds.Count);
            var slots = StripMath.Slots(5, layout.Width, layout.Height, true);
            for (var i = 0; i < layout.BandBounds.Count; i++)
            {
                Assert.True(Math.Abs(layout.BandBounds[i].Width - slots[i].Width) <= Px,
                    "кнопка " + i + " стиля: ширина " + layout.BandBounds[i].Width.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось " + slots[i].Width.ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(layout.BandBounds[i].X - slots[i].X) <= Px,
                    "кнопка " + i + " стиля: X " + layout.BandBounds[i].X.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось " + slots[i].X.ToString("0.00", CultureInfo.InvariantCulture));
            }

            // поле с листанием 88,14 (0,113 H): первая кнопка от левого края площади
            Assert.True(Math.Abs(layout.BandBounds[0].X - 0.113 * layout.Height) <= Px,
                "поле листаемой полосы " + layout.BandBounds[0].X.ToString("0.00", CultureInfo.InvariantCulture)
                + ", ожидалось " + (0.113 * layout.Height).ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(layout.StripFits, "полоса «Стиля» не проходит Fits по BuildStrip");
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания не показан на странице 1");
            Assert.Equal(4, layout.Chrome.StylesPageCount);
            Assert.Equal(0, layout.Chrome.StylesPage);
            Assert.Equal(5, layout.Chrome.BandTitles.Count);
        }

        // ------------------------------------------------------------------
        // 3. Узкое окно 1287 на 780: площадь 1,65 к 1, полоса помещается.
        // ------------------------------------------------------------------

        [Fact]
        public void NarrowArea_StylesBand_Fits_NotNarrowerThanQuarter()
        {
            var layout = BuildScreen(NarrowRootWidth, chrome =>
            {
                GameCatalogInto(chrome);
                chrome.Show(PreGameScreen.Styles);
            });

            Assert.True(layout.StripFits, "полоса «Стиля» на площади 1,65 к 1 не проходит Fits");
            var minSide = GestureTargetsMath.MinZoneFrac * layout.Height;
            foreach (var bound in layout.BandBounds)
            {
                Assert.True(bound.Width >= minSide - Px,
                    "кнопка полосы уже 0,25 H: " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture));
            }
        }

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
        // Построение и измерение
        // ------------------------------------------------------------------

        private static BandLayout BuildScreen(double width, Action<PreGameChrome> feed)
        {
            BandLayout? result = null;
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var (areaWidth, areaHeight, top) = PlayArea.Layout(width, RootHeight);
                var window = new Grid { Width = width, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top;
                area.Margin = new Thickness(0, top, 0, 0);
                feed(chrome);
                Arrange(window, width, RootHeight);
                Arrange(window, width, RootHeight);
                result = MeasureTargets(chrome, area, areaWidth, areaHeight);
            });
            return result!;
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        /// <summary>Цели и зоны: сбор по правилу окна CollectGestureTargets (видимость по
        /// Visibility вдоль предков — без окна IsVisible может быть ложью), зоны полосы по
        /// BuildStrip, прочих целей по Build; группы не расталкиваются, как в слое жестов.</summary>
        private static BandLayout MeasureTargets(PreGameChrome chrome, Grid area, double width, double height)
        {
            var layout = new BandLayout { Chrome = chrome, Width = width, Height = height };
            var band = new List<FrameworkElement>();
            var other = new List<FrameworkElement>();
            foreach (var element in Descendants(chrome.GestureRoot!))
            {
                if (element is Button button && VisibleToRoot(button, area) && button.IsEnabled
                    && (button.Tag as string) != "no-gesture")
                {
                    var rect = button.TransformToAncestor(area).TransformBounds(new Rect(button.RenderSize));
                    if (rect.Width <= 0 || rect.Height <= 0)
                    {
                        continue;
                    }

                    layout.AllBounds.Add(new Zone(rect.Left, rect.Top, rect.Width, rect.Height));
                    layout.Names.Add(button.Content as TextBlock is TextBlock label ? label.Text : button.GetType().Name);
                    if ((button.Tag as string) == "band-target")
                    {
                        layout.BandBounds.Add(new Zone(rect.Left, rect.Top, rect.Width, rect.Height));
                        band.Add(button);
                    }
                    else
                    {
                        other.Add(button);
                    }
                }
            }

            var bandZones = GestureTargetsMath.BuildStrip(
                band.Select(b => ZoneOf(b, area)).ToList(), width, height);
            var otherZones = GestureTargetsMath.Build(
                other.Select(b => ZoneOf(b, area)).ToList(), width, height);
            layout.StripZones = bandZones.ToList();
            layout.StripFits = GestureTargetsMath.Fits(layout.StripZones, height);
            return layout;
        }

        private static Zone ZoneOf(FrameworkElement element, Grid area)
        {
            var rect = element.TransformToAncestor(area).TransformBounds(new Rect(element.RenderSize));
            return new Zone(rect.Left, rect.Top, rect.Width, rect.Height);
        }

        private static IEnumerable<FrameworkElement> Descendants(DependencyObject node)
        {
            var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(node, i);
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

        /// <summary>Видимость по цепочке предков до корня (замена IsVisible без показанного окна).</summary>
        private static bool VisibleToRoot(FrameworkElement element, DependencyObject root)
        {
            var node = (DependencyObject)element;
            while (node != null)
            {
                if (node is FrameworkElement frameworkElement && frameworkElement.Visibility != Visibility.Visible)
                {
                    return false;
                }

                if (ReferenceEquals(node, root))
                {
                    return true;
                }

                node = System.Windows.Media.VisualTreeHelper.GetParent(node);
            }

            return false;
        }

        /// <summary>Каталог игры и «Стиль» (S143): страница 1, как в LayoutFitsTests.</summary>
        private static void GameCatalogInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(System.IO.Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"));
            chrome.SetRecords(catalog, "LO");
            chrome.Show(PreGameScreen.Styles);
        }

        /// <summary>Демо-профили (как в LayoutFitsTests): «Демо» есть, текущего нет.</summary>
        private static void DemoProfilesInto(PreGameChrome chrome)
        {
            chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: false));
        }
    }
}
