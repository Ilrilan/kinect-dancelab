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
    /// <summary>
    /// Безоконная проверка новой рамки «Кнопки снизу» (T110y1, specs/player/layout-gesture.md,
    /// редакция 3: «Считалка», S141, S143, S148, S149, контракт «Безоконная проверка раскладки»):
    /// экран строится в корне 1320 на 780 в потоке STA без окна (StaRunner), разметка
    /// Measure/Arrange/UpdateLayout, цели собираются по правилу окна CollectGestureTargets
    /// (видимые доступные кнопки без Tag «no-gesture» и некнопочные элементы с объявленной командой), зоны полосы —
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
    ///
    /// Проверки по правке первого контура T110y1b (снимки ведущего проекта):
    /// - шапка на экранах рамки у верхнего края: низ плашек не ниже 0,12 H, верх поля
    ///   содержания не выше 0,15 H (пункт 1);
    /// - кольцо индикатора листания целиком внутри окна с отступом не меньше 6 пикселей
    ///   на «Стиле», диаметр — меньшее из 0,113 H и (поле − 12) (пункт 3);
    /// - нижняя полоса HUD: повторные SetPauseMenu(false) не возвращают полосу, скрытую
    ///   UpdateBottomVisibility(false) (пункт 6); строка подсказки меню паузы — текст
    ///   словаря без «и назад» (пункт 2).
    /// </summary>
    public partial class LayoutBandTests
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

            /// <summary>Границы целей ряда содержания (Tag «band-target» над карточкой записи,
            /// T110y2): полоса — ниже 0,7 высоты, ряд — выше.</summary>
            public List<Zone> RowBounds = new List<Zone>();

            /// <summary>Имена целей ряда содержания в порядке сбора (T110y2).</summary>
            public List<string> RowNames = new List<string>();

            /// <summary>Fits по зонам ряда содержания.</summary>
            public bool RowFits;

            /// <summary>Границы всех целей в порядке сбора.</summary>
            public List<Zone> AllBounds = new List<Zone>();

            /// <summary>Имена целей (текст кнопки) в порядке сбора.</summary>
            public List<string> Names = new List<string>();

            /// <summary>Зоны полосы по GestureTargetsMath.BuildStrip.</summary>
            public List<Zone> StripZones = new List<Zone>();

            /// <summary>Fits по зонам полосы.</summary>
            public bool StripFits;

            /// <summary>Прямоугольники видимых плашек шапки в координатах площади (T110y1b).</summary>
            public List<Rect> HeaderPlateRects = new List<Rect>();

            /// <summary>Прямоугольник поля содержания в координатах площади (T110y1b).</summary>
            public Rect ContentRect;

            /// <summary>Прямоугольники видимых колец индикатора листания в координатах площади (T110y1b).</summary>
            public List<Rect> RingRects = new List<Rect>();

            /// <summary>Прямоугольник карточки записи в координатах площади (правка T110y2f).</summary>
            public Rect CardRect = Rect.Empty;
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
            var row = new List<FrameworkElement>();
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
                        var bound = new Zone(rect.Left, rect.Top, rect.Width, rect.Height);
                        if (rect.Top < 0.7 * height)
                        {
                            layout.RowBounds.Add(bound); // ряд содержания над карточкой записи (T110y2)
                            layout.RowNames.Add(layout.Names[layout.Names.Count - 1]);
                            row.Add(button);
                        }
                        else
                        {
                            layout.BandBounds.Add(bound); // полоса снизу (T110y1)
                            band.Add(button);
                        }
                    }
                    else
                    {
                        other.Add(button);
                    }
                }
            }

            var bandZones = GestureTargetsMath.BuildStrip(
                band.Select(b => ZoneOf(b, area)).ToList(), width, height);
            var rowZones = GestureTargetsMath.BuildStrip(
                row.Select(b => ZoneOf(b, area)).ToList(), width, height);
            var otherZones = GestureTargetsMath.Build(
                other.Select(b => ZoneOf(b, area)).ToList(), width, height);
            layout.StripZones = bandZones.ToList();
            layout.StripFits = GestureTargetsMath.Fits(layout.StripZones, height);
            layout.RowFits = GestureTargetsMath.Fits(rowZones, height);
            foreach (var plate in chrome.HeaderPlates())
            {
                layout.HeaderPlateRects.Add(plate.TransformToAncestor(area)
                    .TransformBounds(new Rect(plate.RenderSize)));
            }

            layout.ContentRect = chrome.ContentPanel.TransformToAncestor(area)
                .TransformBounds(new Rect(chrome.ContentPanel.RenderSize));
            var card = chrome.ContentPanel.Children.OfType<Border>().FirstOrDefault();
            if (card != null)
            {
                layout.CardRect = card.TransformToAncestor(area)
                    .TransformBounds(new Rect(card.RenderSize));
            }

            foreach (var ring in new[] { chrome.PageRingForwardElement, chrome.PageRingBackwardElement })
            {
                if (ring.Visibility == Visibility.Visible)
                {
                    layout.RingRects.Add(ring.TransformToAncestor(area)
                        .TransformBounds(new Rect(ring.RenderSize)));
                }
            }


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
            var catalog = RecordCatalog.LoadGame(System.IO.Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), "dancelab-tests-no-data"));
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
