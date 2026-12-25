// Тесты сущности GestureTargetScanner (T111f8in1): выбор корня паузы и итогов, кнопка «Нет»
// шапки как первая цель с границами в координатах корня, пропуск «Нет» вне визуального дерева,
// пустой выбор без меню паузы. Обход дерева без показанного окна цели не собирает (IsVisible
// вне показанного окна недоступен, ложь у всех элементов: прецедент проекта
// GestureTargetsHaveCommandsTests, дубль правила в LayoutFitsTargets.CollectTargets), поэтому
// факты сбора кнопок покрываются регрессиями, а здесь проверяется окно-независимая часть.
// Хост — заглушка IGestureScanHost на настоящем дереве WPF (StaRunner), окно не создаётся.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Сбор целей жестов (T111f8in1): корни паузы и вставка «Нет» шапки.</summary>
    public class GestureTargetScannerTests
    {
        /// <summary>Заглушка поверхности окна: корень и корни экранов паузы — настоящие панели.</summary>
        private sealed class HostStub : IGestureScanHost
        {
            public readonly Grid Shell = new Grid();
            public readonly Grid FinalBand = new Grid();
            public readonly Grid ViewsRoot = new Grid();
            public readonly Grid CameraRoot = new Grid();
            public readonly Grid MenuRoot = new Grid();
            public readonly Button NoButton = new Button();
            public bool FinalShown;
            public bool ViewsOpen = false;
            public bool CameraOpen;
            public bool MenuOpen;

            public HostStub()
            {
                Shell.Children.Add(FinalBand);
                Shell.Children.Add(ViewsRoot);
                Shell.Children.Add(CameraRoot);
                Shell.Children.Add(MenuRoot);
                // «Нет» прикрепляется фактом: отрыв кнопки от дерева — путь исключения (S155)
            }

            bool IGestureScanHost.FinalShown => FinalShown;
            Panel IGestureScanHost.FinalBandRoot => FinalBand;
            bool IGestureScanHost.PauseViewsOpen => ViewsOpen;
            Panel IGestureScanHost.PauseViewsRoot => ViewsRoot;
            bool IGestureScanHost.PauseCameraOpen => CameraOpen;
            Panel IGestureScanHost.PauseCameraRoot => CameraRoot;
            Panel IGestureScanHost.PauseMenuRoot => MenuRoot;
            Button IGestureScanHost.NoButton => NoButton;
            bool IGestureScanHost.PauseMenuOpen => MenuOpen;
            Grid IGestureScanHost.Shell => Shell;

            /// <summary>Раскладка дерева без окна: размеры панелей и кнопок, как в BandTests.</summary>
            public void Arrange()
            {
                Shell.Measure(new Size(1000.0, 800.0));
                Shell.Arrange(new Rect(0.0, 0.0, 1000.0, 800.0));
                Shell.UpdateLayout();
            }
        }

        private static void Run(Action<HostStub> body)
        {
            StaRunner.Run(() =>
            {
                var host = new HostStub();
                body(host);
            });
        }

        /// <summary>Итоговая карточка (S151, T110y4): видимая кнопка «Нет» шапки — первая цель
        /// с границами в координатах корня (S74); цели полосы итогов без показанного окна
        /// не собираются (IsVisible недоступен).</summary>
        [Fact]
        public void FinalShown_NoButtonVisible_IsFirstTarget_WithShellBounds()
        {
            Run(host =>
            {
                host.FinalBand.Children.Add(new Button());
                host.NoButton.Visibility = Visibility.Visible;
                host.FinalShown = true;
                host.MenuOpen = true; // меню паузы при итогах игнорируется выбором корня
                host.Shell.Children.Add(host.NoButton);
                host.Arrange();

                var targets = new GestureTargetScanner(host).CollectPauseGestureTargets();

                var single = Assert.Single(targets);
                Assert.Equal(host.NoButton, single.Element);
                Assert.True(single.Bounds.Width > 0);
            });
        }

        /// <summary>Открытый экран положений паузы (S148): ветка экрана положений — «Нет» шапки
        /// первая цель и здесь (все ветки паузы: меню, экран положений, «Ракурсы эталона»).</summary>
        [Fact]
        public void PauseCameraOpen_NoButton_IsFirstTarget()
        {
            Run(host =>
            {
                host.CameraRoot.Children.Add(new Button());
                host.MenuRoot.Children.Add(new Button());
                host.CameraOpen = true;
                host.MenuOpen = true;
                host.Shell.Children.Add(host.NoButton);
                host.Arrange();

                var targets = new GestureTargetScanner(host).CollectPauseGestureTargets();

                var single = Assert.Single(targets);
                Assert.Equal(host.NoButton, single.Element);
            });
        }

        /// <summary>«Нет» вне визуального дерева корня (S155): цели нет, обход не падает —
        /// InvalidOperationException перехватывается.</summary>
        [Fact]
        public void NoButtonOutsideShell_IsNotTarget_WithoutThrow()
        {
            Run(host =>
            {
                host.FinalShown = true; // ветка выбрана, вставка «Нет» уходит в путь исключения

                var targets = new GestureTargetScanner(host).CollectPauseGestureTargets();

                Assert.Empty(targets);
            });
        }

        /// <summary>Без открытых экранов и без меню паузы (S148) целей жеста нет; скрытая
        /// кнопка «Нет» (на итогах и в танце) среди целей не появляется.</summary>
        [Fact]
        public void HiddenNoButton_AndNothingOpen_GivesNoTargets()
        {
            Run(host =>
            {
                host.MenuRoot.Children.Add(new Button());
                host.NoButton.Visibility = Visibility.Collapsed;
                host.Shell.Children.Add(host.NoButton);
                host.Arrange();

                var targets = new GestureTargetScanner(host).CollectPauseGestureTargets();

                Assert.Empty(targets);
            });
        }
    }
}
