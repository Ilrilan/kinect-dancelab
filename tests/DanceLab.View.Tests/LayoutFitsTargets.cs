using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsScreen;

namespace DanceLab.View.Tests
{
    /// <summary>Измерение и описание целей (T109lt2, T109lt3): сбор целей, метрики раскладки, прямоугольники и шрифты текстов.</summary>
    internal static class LayoutFitsTargets
    {
        /// <summary>Шрифт TextBlock с точным текстом в поддереве; текста нет — −1.</summary>
        internal static double FontSizeOfText(DependencyObject node, string text)
        {
            if (text.Length == 0)
            {
                return -1;
            }

            foreach (var element in Descendants(node))
            {
                if (element is TextBlock block && block.Text == text)
                {
                    return block.FontSize;
                }
            }

            return -1;
        }

        /// <summary>Прямоугольник TextBlock с точным текстом в координатах площади; текста нет — Rect.Empty.</summary>
        internal static Rect RectOfText(DependencyObject node, FrameworkElement area, string text)
        {
            foreach (var element in Descendants(node))
            {
                if (element is TextBlock block && block.Text == text)
                {
                    return block.TransformToAncestor(area).TransformBounds(new Rect(block.RenderSize));
                }
            }

            return Rect.Empty;
        }

        /// <summary>Границы целей и зоны: то же преобразование, что у окна (MainWindow.cs,
        /// CollectGestureTargets): TransformToAncestor к игровой площади, цели без нулевой
        /// стороны. Один общий вызов GestureTargetsMath.Build по всем целям с размерами
        /// площади, как у окна (T109lf); цель классифицируется строкой прямого предка в
        /// корневой сетке chrome (0 — шапка, 2 — ряд 1, 4 — ряд 2, прочее — содержимое
        /// прежних экранов).</summary>
        internal static LayoutFitsLayout MeasureTargets(PreGameChrome chrome, Grid chromeRoot, Grid area, double width, double height)
        {
            var layout = new LayoutFitsLayout { Chrome = chrome, ChromeRoot = chromeRoot, Width = width, Height = height };
            layout.RowHeights = chromeRoot.RowDefinitions.Select(r => r.ActualHeight).ToArray();
            layout.NameFieldFound = Descendants(chromeRoot).Any(
                d => d is TextBox box && VisibleToRoot(box, area)); // поле имени «Изменить» (S147)
            var gestureRoot = chrome.GestureRoot;
            if (gestureRoot != null)
            {
                foreach (var element in CollectTargets(gestureRoot, area))
                {
                    var rect = element.TransformToAncestor(area).TransformBounds(new Rect(element.RenderSize));
                    if (rect.Width > 0 && rect.Height > 0)
                    {
                        layout.Targets.Add(new LayoutFitsTargetInfo
                        {
                            Element = element,
                            Name = DescribeElement(element),
                            Column = Grid.GetColumn(element), // внутри STA: WPF-объект
                            Row = ClassifyTargetRow(element, chromeRoot, chrome.ContentPanel),
                            Bound = new Zone(rect.Left, rect.Top, rect.Width, rect.Height),
                            Zone = default,
                        });
                    }
                }
            }

            var bounds = layout.Targets.Select(t => t.Bound).ToList();
            // зоны по правилу окна (T110y1): кнопки полосы (Tag «band-target») — BuildStrip,
            // прочие — Build; группы между собой не расталкиваются, как в слое жестов
            var stripIndexes = new List<int>();
            var otherIndexes = new List<int>();
            for (var i = 0; i < layout.Targets.Count; i++)
            {
                if ((layout.Targets[i].Element.Tag as string) == "band-target")
                {
                    stripIndexes.Add(i);
                }
                else
                {
                    otherIndexes.Add(i);
                }
            }

            var stripBounds = stripIndexes.Select(i => bounds[i]).ToList();
            var otherBounds = otherIndexes.Select(i => bounds[i]).ToList();
            var builtStrip = GestureTargetsMath.BuildStrip(stripBounds, width, height);
            var builtOther = GestureTargetsMath.Build(otherBounds, width, height);
            var zones = new Zone[layout.Targets.Count];
            for (var i = 0; i < stripIndexes.Count; i++)
            {
                zones[stripIndexes[i]] = builtStrip[i];
            }

            for (var i = 0; i < otherIndexes.Count; i++)
            {
                zones[otherIndexes[i]] = builtOther[i];
            }

            for (var i = 0; i < layout.Targets.Count; i++)
            {
                layout.Targets[i].Zone = zones[i];
                // цели полосы и ряда содержания уже стоят в FieldZones через builtStrip
                // (Tag «band-target», T110y2): второй раз их считать нельзя — иначе Fits
                // видит двойников и превышение MaxTargets
                if ((layout.Targets[i].Row == 2 || layout.Targets[i].Row == 4)
                    && (layout.Targets[i].Element.Tag as string) != "band-target")
                {
                    layout.FieldZones.Add(zones[i]);
                }
            }

            layout.StripCount = stripIndexes.Count;
            layout.StripZones = builtStrip.ToList();
            foreach (var zone in builtStrip)
            {
                layout.FieldZones.Add(zone); // полоса — поле новой рамки (T110y1)
            }

            layout.FieldFits = GestureTargetsMath.Fits(layout.FieldZones, height);
            layout.AllFits = GestureTargetsMath.Fits(zones, height);
            layout.Tightest = DescribeTightest(zones, height);
            layout.TightestField = DescribeTightest(layout.FieldZones, height);
            return layout;
        }

        /// <summary>Сбор целей — дубль правила окна CollectGestureTargets (MainWindow.cs), с той
        /// разницей, что видимость определяется по свойству Visibility вдоль предков до корня:
        /// у элемента без показанного окна IsVisible может быть ложью. Позже правило стоит
        /// вынести в общий помощник окна и теста.</summary>
        internal static List<FrameworkElement> CollectTargets(DependencyObject root, DependencyObject visualRoot)
        {
            var list = new List<FrameworkElement>();
            CollectTargets(root, visualRoot, list);
            return list;
        }

        internal static void CollectTargets(DependencyObject node, DependencyObject visualRoot, List<FrameworkElement> list)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (child is FrameworkElement element && VisibleToRoot(element, visualRoot)
                    && (element.Tag as string) != "no-gesture"
                    && ((element is Button button && button.IsEnabled) || Gesture.GetAction(element) != null
                        || FlowDecl.GetKind(element) != null)) // некнопочный с командой — тоже цель (T111f5d2i)
                {
                    list.Add(element);
                }
                if (child is Visual || child is System.Windows.Media.Media3D.Visual3D)
                {
                    CollectTargets(child, visualRoot, list);
                }
            }
        }

        internal static string DescribeElement(FrameworkElement element)
        {
            if (element is Button button)
            {
                var text = button.Content switch
                {
                    string s => s,
                    TextBlock block => block.Text,
                    Panel panel => string.Join(" ", panel.Children.OfType<TextBlock>().Select(b => b.Text)),
                    _ => string.Empty,
                };
                if (text.Length > 0)
                {
                    return "«" + text + "»";
                }
            }

            return element.GetType().Name;
        }

        /// <summary>Самая сжатая зона: наименьшая из меньших сторон; для сообщений с числами.
        /// Минимум стороны считается от высоты игровой площади (T109lf).</summary>
        internal static string DescribeTightest(IReadOnlyList<Zone> zones, double height)
        {
            if (zones.Count == 0)
            {
                return "нет зон";
            }

            var best = 0;
            for (var i = 1; i < zones.Count; i++)
            {
                if (Math.Min(zones[i].Width, zones[i].Height) < Math.Min(zones[best].Width, zones[best].Height))
                {
                    best = i;
                }
            }

            var minSide = GestureTargetsMath.MinZoneFrac * height;
            var zone = zones[best];
            return "зона " + best.ToString(CultureInfo.InvariantCulture) + ": "
                + zone.Width.ToString("0", CultureInfo.InvariantCulture) + "x"
                + zone.Height.ToString("0", CultureInfo.InvariantCulture)
                + " при минимуме стороны " + minSide.ToString("0", CultureInfo.InvariantCulture);
        }
    }
}
