// Разборка T111f8u19: общие помощники исходного SceneParamsHeightScreenTests.cs (S133).

    /// <summary>Экран «Параметры сцены», высота сенсора от пола: общие помощники групп тестов.</summary>

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SceneParamsHeightScreenTests
    {
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Сцена с измеренным полом 1,067 м, без внесённой высоты (S133).</summary>
        private static SceneSettings MeasuredScene() => SceneSettings.Empty
            .WithScreen(new ScreenPlane(new Vec3(0.0, -0.07, 2.5), 0.0, 0.0, 1.439, 0.809), DateTime.UtcNow)
            .WithFloor(new FloorInfo(1.067, 0.0, 0.0))
            .WithFacing(0.0, new Vec3(0.0, 0.95, 0.0));

        /// <summary>Снимок экрана, всё снято внутри STA-потока.</summary>
        private sealed class Screen
        {
            public PreGameChrome Chrome = null!;

            public Grid Root = null!;

            /// <summary>Тексты таблицы в порядке строк: имя, значение, пометка.</summary>
            public List<string> TableTexts = new List<string>();

            public List<string> DiagonalTitles = new List<string>();

            public List<string> HeightTitles = new List<string>();

            public string ParamsText = string.Empty;

            public double? SelectedHeightStep;

            public bool SelectedHeightBySensor;
        }

        private static Screen Capture(PreGameChrome chrome, Grid root)
        {
            var shot = new Screen
            {
                Chrome = chrome,
                Root = root,
                ParamsText = chrome.SceneParamsText,
                SelectedHeightStep = chrome.SelectedSensorHeightStep,
                SelectedHeightBySensor = chrome.SelectedSensorHeightBySensor,
            };
            foreach (var title in chrome.DiagonalButtonTitles)
            {
                shot.DiagonalTitles.Add(title);
            }

            foreach (var title in chrome.HeightButtonTitles)
            {
                shot.HeightTitles.Add(title);
            }

            foreach (var element in Descendants(chrome.SceneParamsTableVisual))
            {
                if (element is TextBlock text)
                {
                    shot.TableTexts.Add(text.Text);
                }
            }

            return shot;
        }

        /// <summary>Строит экран «Параметры сцены» без окна: feed задаёт сцену и экран,
        /// interact — нажатия кнопок полосы между двумя разметками.</summary>
        private static Screen Build(Action<PreGameChrome> feed, Action<PreGameChrome>? interact = null)
        {
            Screen? result = null;
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var chromeRoot = (Grid)chrome.Root;
                var window = new Grid { Width = RootWidth, Height = RootHeight };
                window.Children.Add(chrome.Root);
                feed(chrome);
                Arrange(window);
                interact?.Invoke(chrome);
                Arrange(window);
                result = Capture(chrome, chromeRoot);
            });
            return result!;
        }

        private static void Arrange(Grid window)
        {
            window.Measure(new Size(RootWidth, RootHeight));
            window.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            window.UpdateLayout();
        }

        private static IEnumerable<DependencyObject> ChildrenOf(DependencyObject node)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                yield return VisualTreeHelper.GetChild(node, i);
            }
        }

        private static IEnumerable<DependencyObject> Descendants(DependencyObject node)
        {
            foreach (var child in ChildrenOf(node))
            {
                yield return child;
                foreach (var descendant in Descendants(child))
                {
                    yield return descendant;
                }
            }
        }

        /// <summary>Строки таблицы снимком: имя, значение, пометка одной строки высоты сенсора.</summary>
        private static (string Value, string Mark) HeightRow(IReadOnlyList<string> texts)
        {
            for (var i = 0; i + 2 < texts.Count; i++)
            {
                if (texts[i] == "Высота сенсора от пола")
                {
                    return (texts[i + 1], texts[i + 2]);
                }
            }

            return (string.Empty, string.Empty);
        }

    }
}
