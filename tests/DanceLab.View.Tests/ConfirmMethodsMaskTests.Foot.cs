// Группа «Foot» файла ConfirmMethodsMaskTests.cs (разборка T111f8u6):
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
        public void FootDisabled_NoEvent_NoPress_NoInputLine()
        {
            var (controller, journal) = Setup(Only(nod: true, shake: true, sideArm: true, foot: false, cursorHold: true));
            var foots = new List<FootSide>();
            var activations = 0;
            controller.Foot += side => foots.Add(side);
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                // без цели: ни события Foot, ни строки ввода foot
                var pose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, FootOutMetres);
                for (var i = 0; i < 45; i++)
                {
                    controller.Step(Step, pose, Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                var poseLeft = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Left, FootOutMetres);
                for (var i = 0; i < 45; i++)
                {
                    controller.Step(Step, poseLeft, Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                Assert.Empty(foots);
                Assert.Equal(0, InputLines(journal, "foot"));

                // с наведённой целью правая нога цели не нажимает
                var (targets, _, presses) = BuildTarget(controller);
                Hover(controller, targets);
                StepFrames(controller, AimingWithFoot(targets[0], FootSide.Right), targets, 45);
                Assert.Equal(0, activations);
                Assert.Empty(presses);
            });
            journal.Dispose();
        }
    }
}
