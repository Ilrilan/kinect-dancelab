// Группа «AllEnabled» файла ConfirmMethodsMaskTests.cs (разборка T111f8u6):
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
        /// <summary>Все способы включены — как прежде (S156): кивок нажимает цель, покачивание
        /// и события второй руки и ноги поднимаются, удержание нажимает, строки пишутся.</summary>
        [Fact]
        public void AllEnabled_WorksAsBefore()
        {
            var (controller, journal) = Setup(ConfirmMethods.All);
            var freeNods = 0;
            var shakes = 0;
            var sideArms = 0;
            var footSides = new List<FootSide>();
            var activations = 0;
            controller.FreeNod += () => freeNods++;
            controller.Shake += () => shakes++;
            controller.SideArm += () => sideArms++;
            controller.Foot += side => footSides.Add(side);
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, _, presses) = BuildTarget(controller);

                // кивок с целью: нажатие
                Hover(controller, targets);
                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, 15);
                Assert.Equal(1, activations);
                Assert.Single(presses);

                // покачивание: пауза стойкой длиннее кулдауна трекера (CooldownSec 0,8 с)
                Stance(controller, 60);
                for (var i = 0; i < 9; i++)
                {
                    controller.Step(Step, GestureDemo.Shake(0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                for (var i = 0; i < 9; i++)
                {
                    controller.Step(Step, GestureDemo.Shake(-0.10), Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                Assert.Equal(1, shakes);

                // вторая рука без цели
                Stance(controller, 60);
                var sidePose = GestureDemo.WithSideArm(GestureDemo.PointAt(RootWidth / 2.0, RootHeight / 2.0, RootWidth, RootHeight), 90.0);
                for (var i = 0; i < 30; i++)
                {
                    controller.Step(Step, sidePose, Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                Assert.Equal(1, sideArms);
                Assert.True(controller.SideArmConfirmCount >= 1, "счётчик второй руки растёт");

                // нога без цели
                Stance(controller, 60);
                var footPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, FootOutMetres);
                for (var i = 0; i < 45; i++)
                {
                    controller.Step(Step, footPose, Array.Empty<GestureTarget>(), RootWidth, RootHeight, null);
                }

                Assert.Single(footSides);
                Assert.Equal(FootSide.Right, footSides[0]);

                // удержание с целью
                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 80);
                Assert.Equal(2, activations);
                Assert.Equal("hold", controller.LastConfirmSource);
                Assert.Equal(2, presses.Count);

                Assert.Equal(1, InputLines(journal, "side-arm"));
                Assert.Equal(1, InputLines(journal, "foot"));
                Assert.Equal(1, InputLines(journal, "hold"));
            });
            journal.Dispose();
        }
    }
}
