using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;

namespace DanceLab.View.Tests
{
    /// <summary>Общий строитель экрана входа для тестов вида: текст построения входа живёт здесь
    /// в одном месте (раньше тела повторялись в LoginPanelFitsTests.Helpers.cs и
    /// LoginDuoConfirmTests.Helpers.cs, свои копии были ещё в семи файлах). Строит экран входа
    /// без окна в STA-потоке; замер выполняется там же, свойства WPF чужого потока читать нельзя.</summary>
    internal static class LoginBuild
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Строит экран входа в окне тестов 1320 на 780. По умолчанию: подача после
        /// показа экрана, два прохода разметки; measure получает chrome и корень chrome.Root.</summary>
        internal static void Build(Action<PreGameChrome>? feed, Action<PreGameChrome, Grid> measure,
            bool feedBeforeShow = false, Action<PreGameChrome>? beforeLayout = null, int passes = 2)
        {
            Build(RootWidth, RootHeight, feed, measure, feedBeforeShow, beforeLayout, passes);
        }

        /// <summary>Строит экран входа в окне тестов 1320 на 780; measure получает только chrome.</summary>
        internal static void Build(Action<PreGameChrome> feed, Action<PreGameChrome> measure,
            bool feedBeforeShow = false, Action<PreGameChrome>? beforeLayout = null, int passes = 2)
        {
            Build(RootWidth, RootHeight, feed, (chrome, _) => measure(chrome), feedBeforeShow, beforeLayout, passes);
        }

        /// <summary>Строит экран входа без окна: корень окна rootWidth на rootHeight, обёртка
        /// игровой площади (PlayArea.Layout, как окно), в площади chrome.Root; экран показан до
        /// подачи (или после неё при feedBeforeShow), beforeLayout выполняется до первой разметки,
        /// один или два прохода разметки (passes) — второй догоняет ширины и высоты панелей от
        /// SizeChanged входа. Замер выполняется в том же STA-потоке.</summary>
        internal static void Build(double rootWidth, double rootHeight,
            Action<PreGameChrome>? feed, Action<PreGameChrome, Grid> measure,
            bool feedBeforeShow = false, Action<PreGameChrome>? beforeLayout = null, int passes = 2)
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
                if (feedBeforeShow)
                {
                    feed?.Invoke(chrome);
                }

                chrome.Show(PreGameScreen.Login);
                if (!feedBeforeShow)
                {
                    feed?.Invoke(chrome);
                }

                beforeLayout?.Invoke(chrome); // до Measure/Arrange
                for (var i = 0; i < passes; i++)
                {
                    Arrange(window, rootWidth, rootHeight);
                }

                measure(chrome, chromeRoot);
                GC.KeepAlive(chromeRoot);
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
