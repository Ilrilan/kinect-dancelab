using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SettingsFeatureTests
    {

        /// <summary>Полный экран (specs/player/trial-fullscreen.md, S2): истина — окно без стиля,
        /// без изменения размера, развёрнутое на максимум; ложь — прежние максимумы и рамка.</summary>
        [Fact]
        public void ApplyFullScreen_TurnsOnAndOff_WindowProperties()
        {
            feature.ApplyFullScreen(on: true);

            Assert.Equal(double.PositiveInfinity, host.MaxWidthValue);
            Assert.Equal(double.PositiveInfinity, host.MaxHeightValue);
            Assert.Equal(System.Windows.WindowStyle.None, host.WindowStyleValue);
            Assert.Equal(System.Windows.ResizeMode.NoResize, host.ResizeModeValue);
            Assert.Equal(System.Windows.WindowState.Maximized, host.WindowStateValue);

            feature.ApplyFullScreen(on: false);

            Assert.Equal(1320, host.MaxWidthValue);
            Assert.Equal(780, host.MaxHeightValue);
            Assert.Equal(System.Windows.WindowStyle.SingleBorderWindow, host.WindowStyleValue);
            Assert.Equal(System.Windows.ResizeMode.CanResize, host.ResizeModeValue);
            Assert.Equal(System.Windows.WindowState.Normal, host.WindowStateValue);
        }
    }
}
