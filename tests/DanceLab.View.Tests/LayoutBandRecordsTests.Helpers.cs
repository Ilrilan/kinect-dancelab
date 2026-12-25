using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    // T111f8u7: общие помощники группы LayoutBandRecordsTests — построение экрана без окна,
    // измерение целей и данные экранов; тесты по группам в файлах
    // LayoutBandRecordsTests.<Группа>.cs.
    internal static class LayoutBandRecordsHelpers
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        internal const double RootWidth = 1320.0;
        internal const double RootHeight = 780.0;

        /// <summary>Допуск сравнений: 1 пиксель (бриф T110y1).</summary>
        internal const double Px = 1.0;

        internal static BandLayout BuildScreen(double width, Action<PreGameChrome> feed)
        {
            return BuildScreen(width, RootHeight, feed);
        }

        internal static BandLayout BuildScreen(double width, double height, Action<PreGameChrome> feed)
        {
            BandLayout? result = null;
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var (areaWidth, areaHeight, top) = PlayArea.Layout(width, height);
                var window = new Grid { Width = width, Height = height };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top;
                area.Margin = new Thickness(0, top, 0, 0);
                feed(chrome);
                Arrange(window, width, height);
                Arrange(window, width, height);
                result = MeasureTargets(chrome, area, areaWidth, areaHeight);
            });
            return result!;
        }

        internal static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        /// <summary>Цели и зоны: сбор по правилу окна CollectGestureTargets; полоса — цели
        /// Tag «band-target» ниже 0,7 высоты, ряд — выше (карточки ряда — Border с Gesture,
        /// поэтому собираются не только кнопки); зоны по BuildStrip (T110y1). Значения
        /// дерева WPF снимаются внутри STA.</summary>
        internal static BandLayout MeasureTargets(PreGameChrome chrome, Grid area, double width, double height)
        {
            var layout = new BandLayout { Chrome = chrome, Width = width, Height = height };
            var band = new List<FrameworkElement>();
            var row = new List<FrameworkElement>();
            foreach (var element in Descendants(chrome.GestureRoot!))
            {
                if ((element.Tag as string) == "band-target" && VisibleToRoot(element, area))
                {
                    var rect = element.TransformToAncestor(area).TransformBounds(new Rect(element.RenderSize));
                    if (rect.Width <= 0 || rect.Height <= 0)
                    {
                        continue;
                    }

                    var bound = new Zone(rect.Left, rect.Top, rect.Width, rect.Height);
                    if (rect.Top < 0.7 * height)
                    {
                        layout.RowBounds.Add(bound); // ряд карточек поля содержания (T110y3a)
                        row.Add(element);
                    }
                    else
                    {
                        layout.BandBounds.Add(bound); // полоса снизу (T110y1)
                        band.Add(element);
                    }
                }
            }

            var bandZones = GestureTargetsMath.BuildStrip(
                band.Select(b => ZoneOf(b, area)).ToList(), width, height);
            var rowZones = GestureTargetsMath.BuildStrip(
                row.Select(b => ZoneOf(b, area)).ToList(), width, height);
            layout.StripFits = GestureTargetsMath.Fits(bandZones, height);
            layout.RowFits = GestureTargetsMath.Fits(rowZones, height);
            foreach (var plate in chrome.HeaderPlates())
            {
                layout.HeaderPlateRects.Add(plate.TransformToAncestor(area)
                    .TransformBounds(new Rect(plate.RenderSize)));
            }

            layout.ContentRect = chrome.ContentPanel.TransformToAncestor(area)
                .TransformBounds(new Rect(chrome.ContentPanel.RenderSize));
            layout.ContentChildCount = chrome.ContentPanel.Children.Count;
            layout.HasContentBorder = chrome.ContentPanel.Children.OfType<Border>().Any();
            foreach (var ring in new[] { chrome.PageRingForwardElement, chrome.PageRingBackwardElement })
            {
                if (ring.Visibility == Visibility.Visible)
                {
                    layout.RingRects.Add(ring.TransformToAncestor(area)
                        .TransformBounds(new Rect(ring.RenderSize)));
                }
            }

            if (chrome.TutorialMentorPanelVisual.Visibility == Visibility.Visible)
            {
                var mentorRect = chrome.TutorialMentorPanelVisual.TransformToAncestor(area)
                    .TransformBounds(new Rect(chrome.TutorialMentorPanelVisual.RenderSize));
                layout.MentorLeft = mentorRect.Left;
                layout.MentorRight = mentorRect.Right;
            }

            if (chrome.TutorialInfoPanelAttached
                    && chrome.TutorialInfoPanelVisual.Visibility == Visibility.Visible)
            {
                layout.TutorialTitleRect = chrome.TutorialTitleVisual.TransformToAncestor(area)
                    .TransformBounds(new Rect(chrome.TutorialTitleVisual.RenderSize));
                layout.TutorialCaptionRect = chrome.TutorialCaptionVisual.TransformToAncestor(area)
                    .TransformBounds(new Rect(chrome.TutorialCaptionVisual.RenderSize));
                var dotRects = chrome.TutorialDotVisuals.Select(d =>
                    d.TransformToAncestor(area).TransformBounds(new Rect(d.RenderSize))).ToList();
                if (dotRects.Count > 0)
                {
                    var dots = dotRects[0];
                    foreach (var dot in dotRects.Skip(1))
                    {
                        dots.Union(dot);
                    }

                    layout.TutorialDotsRect = dots;
                }

                layout.TutorialStepsLeftRect = chrome.TutorialStepsLeftVisual.TransformToAncestor(area)
                    .TransformBounds(new Rect(chrome.TutorialStepsLeftVisual.RenderSize));
                layout.TutorialStepsLeftText = chrome.TutorialStepsLeftText; // чтение внутри STA (сродство потоков)
                layout.TutorialDotsFilled = chrome.TutorialDotVisuals
                    .Select(d => ((System.Windows.Shapes.Ellipse)d).Fill != null).ToList();
            }

            return layout;
        }

        internal static Zone ZoneOf(FrameworkElement element, Grid area)
        {
            var rect = element.TransformToAncestor(area).TransformBounds(new Rect(element.RenderSize));
            return new Zone(rect.Left, rect.Top, rect.Width, rect.Height);
        }

        internal static IEnumerable<FrameworkElement> Descendants(DependencyObject node)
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

        /// <summary>Видимость по цепочке предков до корня (замена IsVisible без окна).</summary>
        internal static bool VisibleToRoot(FrameworkElement element, DependencyObject root)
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

        /// <summary>«Записи» LO (S144): каталог игры, выбранный стиль LO, вкладка базовых.</summary>
        internal static void RecordsInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                Path.Combine(Path.GetTempPath(), "dancelab-tests-no-data"));
            chrome.SetRecords(catalog, "LO");
            chrome.Show(PreGameScreen.Records);
        }

        /// <summary>Демо-профили (как в LayoutFitsTests): «Демо» есть, текущего нет.</summary>
        internal static void DemoProfilesInto(PreGameChrome chrome)
        {
            chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: false));
        }
    }
}
