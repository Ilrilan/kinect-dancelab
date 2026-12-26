// Группа «Nod» файла ConfirmMethodsMaskTests.cs (разборка T111f8u6):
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
        public void NodDisabled_NoPress_NoFreeNod_NoPhantomAfterEnable()
        {
            // удержание в этой проверке выключено: нажатия держит только кивок
            var (controller, journal) = Setup(Only(nod: false, shake: true, sideArm: true, foot: true, cursorHold: false));
            var freeNods = 0;
            var activations = 0;
            controller.FreeNod += () => freeNods++;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, _, presses) = BuildTarget(controller);

                // стойка первой: база головы трекера равна первому кадру — с неё кивок и замечается
                Stance(controller, 30);

                // кивок без цели: FreeNod не зовётся
                for (var i = 0; i < 60; i++)
                {
                    controller.Step(Step, GestureDemo.Nod(-0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                Assert.Equal(0, freeNods);
                Stance(controller, 30);

                // кивок с наведённой целью: нажатия нет
                Hover(controller, targets);
                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, 20);
                Assert.Equal(0, activations);
                Assert.Empty(presses);

                // включение кивка на продолжающемся кивке не даёт фантомного нажатия:
                // сигнал nodWasOn вёлся и при выключенном способе (S156)
                controller.Methods = Only(nod: true, shake: true, sideArm: true, foot: true, cursorHold: false);
                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, 20);
                Assert.Equal(0, activations);
                Assert.Empty(presses);

                // новый кивок после возврата головы нажимает цель, как прежде
                StepFrames(controller, AimPose(targets[0]), targets, 45);
                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, 60);
                Assert.Equal(1, activations);
                Assert.Single(presses);
            });
            journal.Dispose();
        }
    }
}
