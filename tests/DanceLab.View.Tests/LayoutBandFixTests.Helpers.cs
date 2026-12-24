using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные проверки правки первого контура T110y2f (specs/player/trial-layout-gesture.md,
    /// S149): один индикатор листания PageIndicator на все экраны (кольцо целиком внутри окна
    /// по правилу T110y1b и на экранах паузы, показ без поднятой руки), угловая кнопка
    /// PauseCameraCornerButton по надписи текущей страницы и повторный вход на «Изменить»
    /// без исключения «уже является логическим дочерним». Экраны строятся в корне 1320 на 780
    /// в потоке STA без окна (StaRunner), как в LayoutBandTests. С T110y3d здесь и возврат
    /// рамки экранов до игры после смены размера площади у свёрнутого корня.
    /// </summary>
    public partial class LayoutBandFixTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Допуск сравнений: 1 пиксель (бриф T110y1).</summary>
        private const double Px = 1.0;

        /// <summary>Демо-хранилище профилей с текущим «Демо» (S147).</summary>
        private static void DemoProfilesInto(PreGameChrome chrome)
        {
            chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: true));
        }

        /// <summary>Разметка окна с площадью явных размеров (как в BuildScreen LayoutFitsTests
        /// и как у окна: PlayArea.Layout при окнах не уже 1,65 к 1 равна окну): смену размера
        /// ловит SizeChanged корня — UpdateGridMetrics переигрывает геометрию рамки.</summary>
        private static void ArrangeAt(Grid window, Grid area, double width, double height)
        {
            var (areaWidth, areaHeight, top) = PlayArea.Layout(width, height);
            window.Width = width;
            window.Height = height;
            area.Width = areaWidth;
            area.Height = areaHeight;
            area.VerticalAlignment = VerticalAlignment.Top;
            area.Margin = new Thickness(0, top, 0, 0);
            window.Measure(new Size(width, height));
            window.Arrange(new Rect(0, 0, width, height));
            window.UpdateLayout();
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
    }
}
