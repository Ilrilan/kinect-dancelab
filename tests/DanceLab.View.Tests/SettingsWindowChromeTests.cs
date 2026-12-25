using System;
using System.Windows;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты SettingsWindowChrome (T111f8sl8): игровая площадь по PlayArea.Layout
    /// и полный экран пишутся в окно через ISettingsHost, чтение в момент вызова.</summary>
    public class SettingsWindowChromeTests
    {
        /// <summary>Окно 1600 на 900 не уже 1,65 к 1: площадь равна окну, сдвига нет.</summary>
        [Fact]
        public void ApplyPlayArea_WideHost_AreaEqualsHost()
        {
            StaRunner.Run(() =>
            {
                var host = ArrangeHost(1600, 900);
                var chrome = new SettingsWindowChrome(host);

                chrome.ApplyPlayArea();

                Assert.Equal(1600, host.PlayAreaValue.Width);
                Assert.Equal(900, host.PlayAreaValue.Height);
                Assert.Equal(new Thickness(0, 0, 0, 0), host.PlayAreaValue.Margin);
            });
        }

        /// <summary>Окно 1000 на 800 уже 1,65 к 1: высота площади по ширине, площадь стоит
        /// по центру по вертикали — сверху и снизу полосы цвета фона окна.</summary>
        [Fact]
        public void ApplyPlayArea_NarrowHost_AreaBelowAndCentered()
        {
            StaRunner.Run(() =>
            {
                var host = ArrangeHost(1000, 800);
                var chrome = new SettingsWindowChrome(host);

                chrome.ApplyPlayArea();

                Assert.Equal(1000, host.PlayAreaValue.Width);
                Assert.Equal(1000 / PlayArea.MinAspect, host.PlayAreaValue.Height);
                Assert.Equal(new Thickness(0, (800 - 1000 / PlayArea.MinAspect) / 2.0, 0, 0), host.PlayAreaValue.Margin);
            });
        }

        /// <summary>Полный экран включён (specs/player/trial-fullscreen.md, S2): максимумы в
        /// бесконечность, окно без стиля, без изменения размера, развёрнутое на максимум.</summary>
        [Fact]
        public void ApplyFullScreen_On_WindowFramelessMaximized()
        {
            var host = new StubSettingsHost();
            var chrome = new SettingsWindowChrome(host);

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
            var chrome = new SettingsWindowChrome(host);

            chrome.ApplyFullScreen(on: true);
            chrome.ApplyFullScreen(on: false);

            Assert.Equal(1320, host.MaxWidthValue);
            Assert.Equal(780, host.MaxHeightValue);
            Assert.Equal(System.Windows.WindowStyle.SingleBorderWindow, host.WindowStyleValue);
            Assert.Equal(System.Windows.ResizeMode.CanResize, host.ResizeModeValue);
            Assert.Equal(System.Windows.WindowState.Normal, host.WindowStateValue);
        }

        /// <summary>Обёртка игровой площади размером width на height: ActualWidth и
        /// ActualHeight задаются Measure и Arrange, как их раскладывает окно.</summary>
        private static StubSettingsHost ArrangeHost(double width, double height)
        {
            var host = new StubSettingsHost
            {
                PlayAreaHostValue = new Grid(),
                PlayAreaValue = new Grid()
            };
            host.PlayAreaHostValue.Measure(new Size(width, height));
            host.PlayAreaHostValue.Arrange(new Rect(0, 0, width, height));
            return host;
        }
    }
}
