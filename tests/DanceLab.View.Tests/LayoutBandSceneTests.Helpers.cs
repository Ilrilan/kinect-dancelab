using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    // T111f8u7: общие помощники группы LayoutBandSceneTests — построение экрана без окна,
    // измерение целей и данные экранов; тесты по группам в файлах
    // LayoutBandSceneTests.<Группа>.cs.
    internal static class LayoutBandSceneHelpers
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        internal const double RootWidth = 1320.0;
        internal const double RootHeight = 780.0;

        /// <summary>Допуск сравнений: 1 пиксель.</summary>
        internal const double Px = 1.0;

        internal static SceneLayout BuildScreen(double width, Action<PreGameChrome> feed)
        {
            SceneLayout? result = null;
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

        internal static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        /// <summary>Цели и зоны: сбор по правилу окна CollectGestureTargets (видимость по
        /// Visibility вдоль предков — без окна IsVisible может быть ложью), зоны полосы по
        /// BuildStrip.</summary>
        internal static SceneLayout MeasureTargets(PreGameChrome chrome, Grid area, double width, double height)
        {
            var layout = new SceneLayout { Chrome = chrome, Area = area, Width = width, Height = height };
            var band = new List<FrameworkElement>();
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
                }
            }

            var stripZones = GestureTargetsMath.BuildStrip(
                band.Select(b => ZoneOf(b, area)).ToList(), width, height);
            layout.StripZones = stripZones.ToList();
            layout.StripFits = GestureTargetsMath.Fits(layout.StripZones, height);

            // тексты и прямоугольники экранов сцены: только внутри STA (WPF-объекты)
            layout.SceneCheckMock = chrome.SceneCheckViewRect();
            layout.SceneSetupMock = chrome.SceneSetupMockRect();
            layout.SceneSetupText = chrome.SceneSetupTextRect();
            layout.Scene3dCanvasHeight = chrome.Scene3dCanvas.ActualHeight;
            foreach (var element in Descendants(chrome.Root))
            {
                if (element is TextBlock block && block.Text.Length > 0)
                {
                    var rect = block.TransformToAncestor(area).TransformBounds(new Rect(block.RenderSize));
                    layout.Texts.Add((block.Text, rect, block.FontSize));
                }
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

        /// <summary>Видимость по цепочке предков до корня (замена IsVisible без показанного окна).</summary>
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

        /// <summary>Известная сцена для экранов сцены: демо-экран 65″, пол 1,2 метра,
        /// направление 0, точка игрока (0; 0,95; 0), проверка 0,05 метра (как DemoSceneParams
        /// окна).</summary>
        internal static SceneSettings DemoScene() => SceneSettings.Empty
            .WithScreen(GestureDemo.Scene, DateTime.UtcNow)
            .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
            .WithFacing(0.0, new Vec3(0.0, 0.95, 0.0))
            .WithCheck(0.05, DateTime.UtcNow);

        /// <summary>Демо-профили: «Демо» есть, текущего нет.</summary>
        internal static void DemoProfilesInto(PreGameChrome chrome)
        {
            chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: false));
        }
    }

    /// <summary>Снимок раскладки экранов сцены (T111f8u7, из LayoutBandSceneTests).</summary>
    internal sealed class SceneLayout
    {
        public PreGameChrome Chrome = null!;

        /// <summary>Обёртка игровой площади: координаты прямоугольников снимаются к ней.</summary>
        public Grid Area = null!;
        public double Width;
        public double Height;

        /// <summary>Границы всех целей в порядке сбора.</summary>
        public List<Zone> AllBounds = new List<Zone>();

        /// <summary>Границы целей полосы (Tag «band-target»).</summary>
        public List<Zone> BandBounds = new List<Zone>();

        /// <summary>Имена целей (текст кнопки) в порядке сбора.</summary>
        public List<string> Names = new List<string>();

        /// <summary>Зоны полосы по GestureTargetsMath.BuildStrip.</summary>
        public List<Zone> StripZones = new List<Zone>();

        /// <summary>Тексты дерева (текст, прямоугольник в координатах площади, шрифт),
        /// снятые внутри STA-потока: WPF-объекты чужого потока читать нельзя.</summary>
        public List<(string Text, Rect Rect, double Font)> Texts = new List<(string, Rect, double)>();

        /// <summary>Прямоугольник макета быстрой проверки, снят внутри STA.</summary>
        public Rect SceneCheckMock;

        /// <summary>Прямоугольники макета и колонки текста полной настройки, сняты внутри STA.</summary>
        public Rect SceneSetupMock;

        public Rect SceneSetupText;

        /// <summary>Высота холста 3D сцены, снята внутри STA.</summary>
        public double Scene3dCanvasHeight;

        /// <summary>Прямоугольник текста по точному тексту; нет — Rect.Empty (данные
        /// сняты внутри STA, здесь только фильтр).</summary>
        public Rect TextRect(string text)
        {
            foreach (var entry in Texts)
            {
                if (entry.Text == text)
                {
                    return entry.Rect;
                }
            }

            return Rect.Empty;
        }

        /// <summary>Шрифт текста по точному тексту; нет — −1.</summary>
        public double TextFont(string text)
        {
            foreach (var entry in Texts)
            {
                if (entry.Text == text)
                {
                    return entry.Font;
                }
            }

            return -1;
        }

        /// <summary>Fits по зонам полосы.</summary>
        public bool StripFits;
    }
}
