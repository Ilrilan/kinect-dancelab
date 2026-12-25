// Группа «PauseScreens» файла AttemptFeatureTests.cs (разборка T111f8u21):
// сценарий исходного файла — см. шапку AttemptFeatureTests.Helpers.cs.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{

    public partial class AttemptFeatureTests
    {
        /// <summary>Факт 22: поверхность ракурсов (T111f5b3-2) — экраны ракурсов паузы берут
        /// положения и номера камер у ракурсов на прежнем месте (S148).</summary>
        [Fact]
        public void PauseCameraOpen_CallsViewsSurfaces()
        {
            Run((feature, view, host) =>
            {
                host.UiModeValue = UiMode.Game;
                host.CarrierStateValue.Halted = true;
                feature.PauseCameraOpen(); // действие строки (B5); совместимый вход OpenPauseCameraScreens снят в B7c
                Assert.Contains("CardViewCameras", views.Calls);
                Assert.Equal(2, views.Calls.Count(c => c.StartsWith("CameraNumber"))); // текущий и второй ракурс
                Assert.Contains("OpenPauseCamera", view.Calls);
            });
        }

        /// <summary>Факт 22а (B5): условие CameraScreensOnPlay только читает: в игре на ступени
        /// Play с открытым носителем — да; с закрытым носителем и вне игры — нет (S103, T109le3).</summary>
        [Fact]
        public void CameraScreensOnPlay_GamePlayMediaOk_True_Otherwise_False()
        {
            Run((feature, view, host) =>
            {
                host.UiModeValue = UiMode.Game;
                host.CarrierStateValue.MediaOk = true;
                Assert.True(feature.CameraScreensOnPlay()); // игра, ступень Play, носитель открыт

                host.CarrierStateValue.MediaOk = false;
                Assert.False(feature.CameraScreensOnPlay()); // носитель закрыт

                host.UiModeValue = UiMode.Debug;
                host.CarrierStateValue.MediaOk = true;
                Assert.False(feature.CameraScreensOnPlay()); // вне игры
            });
        }
    }
}
