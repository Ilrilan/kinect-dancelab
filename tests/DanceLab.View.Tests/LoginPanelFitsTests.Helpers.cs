using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.View.Tests
{
    public partial class LoginPanelFitsTests
    {
        /// <summary>Строит экран входа без окна: корень окна rootWidth на rootHeight, обёртка
        /// игровой площади (PlayArea.Layout, как окно и LoginLayoutTests), в площади chrome.Root;
        /// экран показан до подачи, два прохода разметки — второй догоняет ширины и высоты панелей
        /// от SizeChanged входа. Замер выполняется в том же STA-потоке: свойства WPF чужого
        /// потока читать нельзя.</summary>
        private static void BuildLogin(double rootWidth, double rootHeight,
            Action<PreGameChrome> feed, Action<PreGameChrome, Grid> measure)
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var chromeRoot = (Grid)chrome.Root;
                var (areaWidth, areaHeight, top) = PlayArea.Layout(rootWidth, rootHeight);
                var window = new Grid { Width = rootWidth, Height = rootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top; // сдвиг сверху, полосы поровну
                area.Margin = new Thickness(0, top, 0, 0);
                chrome.Show(PreGameScreen.Login);
                feed(chrome);
                Arrange(window, rootWidth, rootHeight);
                Arrange(window, rootWidth, rootHeight); // второй проход: размеры панелей от SizeChanged
                measure(chrome, chromeRoot);
            });
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }
    }
}
