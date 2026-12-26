// Группа «SideArm» файла ConfirmMethodsMaskTests.cs (разборка T111f8u6):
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
        public void SideArmDisabled_NoEvent_NoPress_NoInputLine_NoCounter()
        {
            var (controller, journal) = Setup(Only(nod: true, shake: true, sideArm: false, foot: true, cursorHold: true));
            var sideArms = 0;
            var activations = 0;
            controller.SideArm += () => sideArms++;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                // без цели: ни события SideArm, ни строки ввода side-arm, ни счётчика
                var pose = GestureDemo.WithSideArm(GestureDemo.PointAt(RootWidth / 2.0, RootHeight / 2.0, RootWidth, RootHeight), 90.0);
                for (var i = 0; i < 30; i++)
                {
                    controller.Step(Step, pose, Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                Assert.Equal(0, sideArms);
                Assert.Equal(0, controller.SideArmConfirmCount);
                Assert.Equal(0, InputLines(journal, "side-arm"));

                // с наведённой целью: нажатия нет, но включённое удержание нажимает — источник hold
                var (targets, _, presses) = BuildTarget(controller);
                Hover(controller, targets);
                StepFrames(controller, AimingWithSideArm(targets[0]), targets, 30);
                Assert.Equal(0, sideArms);
                StepFrames(controller, AimPose(targets[0]), targets, 80);
                Assert.Equal(1, activations);
                Assert.Equal("hold", controller.LastConfirmSource);
                Assert.Single(presses); // нажатие удержанием идёт путём кивка: Activated цели (S154, T111f12a)
            });
            journal.Dispose();
        }
    }
}
