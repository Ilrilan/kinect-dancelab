// Группа «Hud» файла AttemptFeatureTests.cs (разборка T111f8u21):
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
        /// <summary>Факт 9: строка состояния HUD без сессии (S30) — вид получил «без сенсора»
        /// и время; в отладке HUD и есть строка состояния (T111f5e: показ через IAttemptView).</summary>
        [Fact]
        public void UpdateHud_NoSession_RecordsHudText()
        {
            Run((feature, view, _) =>
            {
                feature.UpdateHud(75.0);
                Assert.Equal(new[] { "SetHud без сенсора | Время: 01:15" }, view.Calls);
            });
        }
        /// <summary>Факт 23: поверхность сцены (T111f5b3-2) — строка HUD пола берётся у сцены
        /// на прежнем месте: до ветки «без сенсора» (S15, S30).</summary>
        [Fact]
        public void UpdateHud_CallsSceneFloorHudLine()
        {
            Run((feature, view, host) =>
            {
                feature.UpdateHud(75.0);
                Assert.Equal(new[] { "FloorHudLine" }, scene.Calls); // S15: строка пола у сцены
                Assert.Contains("без сенсора", view.Calls[0]);
            });
        }
    }
}
