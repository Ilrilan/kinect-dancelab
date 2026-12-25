using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class LoginDuoConfirmTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Строит экран входа без окна: корень окна 1320 на 780, обёртка игровой площади
        /// (PlayArea.Layout, как окно и LoginLayoutTests), в площади chrome.Root; экран показан до
        /// подачи, два прохода разметки — второй после смен подачи. Замер выполняется в том же
        /// STA-потоке: свойства WPF чужого потока читать нельзя.</summary>
        private static void BuildLogin(Action<PreGameChrome> feed, Action<PreGameChrome, Grid> measure)
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var chromeRoot = (Grid)chrome.Root;
                var (areaWidth, areaHeight, top) = PlayArea.Layout(RootWidth, RootHeight);
                var window = new Grid { Width = RootWidth, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top; // сдвиг сверху, полосы поровну
                area.Margin = new Thickness(0, top, 0, 0);
                chrome.Show(PreGameScreen.Login);
                feed(chrome);
                Arrange(window, RootWidth, RootHeight);
                Arrange(window, RootWidth, RootHeight); // второй проход: ширины панелей от SizeChanged
                measure(chrome, chromeRoot);
            });
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        /// <summary>Текст содержимого кнопки: TextBlock подписи или строка.</summary>
        private static string ContentText(Button button)
        {
            return button.Content switch
            {
                TextBlock label => label.Text,
                string text => text,
                _ => string.Empty,
            };
        }

        private static IEnumerable<DependencyObject> Descendants(DependencyObject node)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                yield return child;
                foreach (var nested in Descendants(child))
                {
                    yield return nested;
                }
            }
        }
    }
}
