using System;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты SettingsWindowChrome (T111f8sl8): игровая площадь по PlayArea.Layout
    /// и полный экран пишутся в окно, чтение в момент вызова. T112s-c8 (правило 9 шаблона):
    /// размер обёртки — два double, площадка задаётся операцией SetPlayAreaSize; T112s-c8a:
    /// операции площадки — на IPlayAreaView (заглушка записывает вызовы), полный экран —
    /// на ISettingsHost; WPF-элементы не создаются, StaRunner не нужен.</summary>
    public class SettingsWindowChromeTests
    {
        /// <summary>Окно 1600 на 900 не уже 1,65 к 1: площадь равна окну, отступа нет.</summary>
        [Fact]
        public void ApplyPlayArea_WideHost_AreaEqualsHost()
        {
            var host = new StubSettingsHost();
            var playArea = new StubPlayAreaView { PlayAreaHostWidthValue = 1600, PlayAreaHostHeightValue = 900 };
            var chrome = new SettingsWindowChrome(host, playArea);

            chrome.ApplyPlayArea();

            Assert.Single(playArea.SetPlayAreaSizeCalls); // операция вида задана из фичи
            Assert.Equal((1600.0, 900.0, 0.0, 0.0, 0.0, 0.0), playArea.SetPlayAreaSizeCalls[0]);
        }

        /// <summary>Окно 1000 на 800 уже 1,65 к 1: высота площади по ширине, площадь стоит
        /// по центру по вертикали — сверху и снизу полосы цвета фона окна.</summary>
        [Fact]
        public void ApplyPlayArea_NarrowHost_AreaBelowAndCentered()
        {
            var host = new StubSettingsHost();
            var playArea = new StubPlayAreaView { PlayAreaHostWidthValue = 1000, PlayAreaHostHeightValue = 800 };
            var chrome = new SettingsWindowChrome(host, playArea);

            chrome.ApplyPlayArea();

            Assert.Single(playArea.SetPlayAreaSizeCalls);
            Assert.Equal((1000.0, 1000 / PlayArea.MinAspect, 0.0, (800 - 1000 / PlayArea.MinAspect) / 2.0, 0.0, 0.0), playArea.SetPlayAreaSizeCalls[0]);
        }

        /// <summary>Полный экран включён (specs/player/fullscreen.md, S2): максимумы в
        /// бесконечность, окно без стиля, без изменения размера, развёрнутое на максимум.</summary>
        [Fact]
        public void ApplyFullScreen_On_WindowFramelessMaximized()
        {
            var host = new StubSettingsHost();
            var chrome = new SettingsWindowChrome(host, new StubPlayAreaView());

            chrome.ApplyFullScreen(on: true);

            Assert.Equal(double.PositiveInfinity, host.MaxWidthValue);
            Assert.Equal(double.PositiveInfinity, host.MaxHeightValue);
            Assert.Equal(System.Windows.WindowStyle.None, host.WindowStyleValue);
            Assert.Equal(System.Windows.ResizeMode.NoResize, host.ResizeModeValue);
            Assert.Equal(System.Windows.WindowState.Maximized, host.WindowStateValue);
        }

        /// <summary>Полный экран выключен: прежние максимумы, рамка и изменение размера
        /// возвращаются, окно в обычном состоянии.</summary>
        [Fact]
        public void ApplyFullScreen_Off_RestoresNormalMaxima()
        {
            var host = new StubSettingsHost();
            var chrome = new SettingsWindowChrome(host, new StubPlayAreaView());

            chrome.ApplyFullScreen(on: true);
            chrome.ApplyFullScreen(on: false);

            Assert.Equal(1320, host.MaxWidthValue);
            Assert.Equal(780, host.MaxHeightValue);
            Assert.Equal(System.Windows.WindowStyle.SingleBorderWindow, host.WindowStyleValue);
            Assert.Equal(System.Windows.ResizeMode.CanResize, host.ResizeModeValue);
            Assert.Equal(System.Windows.WindowState.Normal, host.WindowStateValue);
        }
    }
}
