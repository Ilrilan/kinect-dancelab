// T111f8sd6: безоконные проверки визуального дерева экранов ракурсов паузы
// PauseScreensView (вынесено из PauseCameraScreens, T111f8 «Размеры файлов»):
// построение корней с тегами и скрытыми, порядок в слое наложений, команда закрытия
// от затемнений, размеры подложек, показ и сокрытие индикатора листания.
// Поток STA (StaRunner), окно не создаётся — как в PauseCameraScreensTests.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Визуальное дерево PauseScreensView (T111f8sd6): по факту на обязанность —
    /// корни и теги, порядок в слое, закрытие от затемнений, размеры подложек, индикатор.</summary>
    public class PauseScreensViewTests
    {
        /// <summary>Размеры площади тестов («Считалка», как в PauseCameraScreensTests).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Счётчики команд закрытия от затемнений двух экранов.</summary>
        private sealed class Counters
        {
            public int CameraDim;
            public int ViewsDim;
        }

        /// <summary>Дерево строится в одном STA-потоке (владение WPF).</summary>
        private static void Run(Action<PauseScreensView, Counters> body)
        {
            var counters = new Counters();
            StaRunner.Run(() =>
            {
                var view = new PauseScreensView(
                    cameraDimClick: () => counters.CameraDim++,
                    viewsDimClick: () => counters.ViewsDim++);
                body(view, counters);
            });
        }

        /// <summary>(а) Корни обоих экранов построены скрытыми, теги прежние: «pause-camera»
        /// и «pause-views» (S148, S146).</summary>
        [Fact]
        public void Constructor_RootsCollapsed_WithTags()
        {
            Run((view, counters) =>
            {
                Assert.Equal(Visibility.Collapsed, view.CameraMenu.Visibility);
                Assert.Equal(Visibility.Collapsed, view.ViewsMenu.Visibility);
                Assert.Equal("pause-camera", view.CameraMenu.Tag);
                Assert.Equal("pause-views", view.ViewsMenu.Tag);
            });
        }

        /// <summary>(б) Присоединение к слою наложений в прежнем порядке: экран положений,
        /// затем «Ракурсы эталона» (T111f8j).</summary>
        [Fact]
        public void AttachTo_AddsRootsInOrder()
        {
            Run((view, counters) =>
            {
                var overlay = new Grid();
                view.AttachTo(overlay);
                Assert.Equal(2, overlay.Children.Count);
                Assert.Same(view.CameraMenu, overlay.Children[0]);
                Assert.Same(view.ViewsMenu, overlay.Children[1]);
            });
        }

        /// <summary>(в) Щелчок по затемнению каждого экрана зовёт переданное действие
        /// закрытия (команда через окно, T111f3b3).</summary>
        [Fact]
        public void DimClick_RaisesCloseActions()
        {
            Run((view, counters) =>
            {
                RaiseLeftButtonDown(view.CameraDim);
                RaiseLeftButtonDown(view.ViewsDim);
                Assert.Equal(1, counters.CameraDim);
                Assert.Equal(1, counters.ViewsDim);
            });
        }

        /// <summary>(г) Размеры подложек: высота по долям (0,05 + зазор StripMath.BandGapFrac
        /// + полоса + 0,062) H, четыре строки с высотами долей (S148, T110y2; ревью
        /// T112z-e5-c — заголовок целиком выше ореолов полосы).</summary>
        [Fact]
        public void SizeHosts_AppliesHostHeightAndRows()
        {
            Run((view, counters) =>
            {
                view.SizeHosts(RootHeight);
                var rows = new[] { 0.05, StripMath.BandGapFrac, StripMath.BandHeightFrac, 0.062 };
                var hostHeight = (rows[0] + rows[1] + rows[2] + rows[3]) * RootHeight;
                foreach (var host in new[] { view.CameraHost, view.ViewsHost })
                {
                    Assert.Equal(hostHeight, host.Height, 5);
                    for (var i = 0; i < rows.Length; i++)
                    {
                        Assert.Equal(rows[i] * RootHeight, host.RowDefinitions[i].Height.Value, 5);
                    }
                }
            });
        }

        /// <summary>(д) Индикатор листания: после раскладки «›» показывает кольцо и стрелку,
        /// «Ракурсы эталона» остаются скрытыми (S149, T110y2).</summary>
        [Fact]
        public void LayoutIndicator_ForwardShown_CameraShownViewsHidden()
        {
            Run((view, counters) =>
            {
                view.LayoutIndicator(RootWidth, RootHeight, 120.0);
                Assert.False(view.PageIndicatorViews.IsVisible);
                Assert.False(view.PageIndicatorCamera.IsVisible);
                view.SetIndicator(true, false, 0.0, 0.0);
                Assert.True(view.PageIndicatorCamera.IsVisible);
                Assert.Equal(Visibility.Visible, view.PageIndicatorCamera.RingForwardElement.Visibility);
                Assert.Equal(Visibility.Visible, view.PageIndicatorCamera.ArrowForwardElement.Visibility);
                Assert.Equal(Visibility.Hidden, view.PageIndicatorCamera.RingBackwardElement.Visibility);
            });
        }

        /// <summary>Щелчок по элементу без окна (поток STA): левая кнопка мыши вниз.</summary>
        private static void RaiseLeftButtonDown(UIElement element)
        {
            element.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
            {
                RoutedEvent = UIElement.MouseLeftButtonDownEvent,
            });
        }
    }
}
