// Группа «CursorHold» файла ConfirmMethodsMaskTests.cs (разборка T111f8u6):
// сценарий исходного файла — см. шапку ConfirmMethodsMaskTests.Helpers.cs.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class ConfirmMethodsMaskTests : IDisposable
    {
        [Fact]
        public void CursorHoldDisabled_NoHoldPress_NoAccumulation_NoInputLine()
        {
            var (controller, journal) = Setup(Only(nod: true, shake: true, sideArm: true, foot: true, cursorHold: false));
            var activations = 0;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, _, presses) = BuildTarget(controller);

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 100); // дольше полного удержания 2,5 с

                Assert.Equal(0, activations);
                Assert.Empty(presses);
                Assert.Equal(0.0, controller.HoldElapsedSec);
                Assert.Equal(0.0, controller.HoldProgress);
                Assert.Equal(0, InputLines(journal, "hold"));

                // включённый кивок на той же цели нажимает её: удержание мешать не должно
                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, 15);
                Assert.Equal(1, activations);
                Assert.Equal("nod", controller.LastConfirmSource);
            });
            journal.Dispose();
        }
    }
}
