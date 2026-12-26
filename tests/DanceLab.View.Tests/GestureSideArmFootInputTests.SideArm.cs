// Группа «SideArm» файла GestureSideArmFootInputTests.cs (разборка T111f8u6):
// сценарий исходного файла — см. шапку GestureSideArmFootInputTests.Helpers.cs.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class GestureSideArmFootInputTests : IDisposable
    {
        /// <summary>Поза наведения на цель со второй рукой в стороне под 90 градусов.</summary>
        private static ReconstructedPose AimingWithSideArm(GestureTarget target)
        {
            return GestureDemo.WithSideArm(AimPose(target), 90.0);
        }

        [Fact]
        public void SideArm_NoTarget_GameMode_OneConfirmAndInputLine()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            SideArmOut(controller, SideArmConfirmFrames); // HoldOnSec 8 кадров + окно 0,3 с: подтверждение на 18-м кадре

            AssertConfirm(commands);
            Assert.Equal(1, controller.SideArmConfirmCount);
            Assert.Equal(string.Empty, controller.LastConfirmSource); // нажатия цели не было

            var line = SingleInput(journal, "side-arm");
            Assert.StartsWith("вторая рука в сторону; ", line.Details);
            Assert.DoesNotContain(ParseAll(journal.Path), l => l.Kind == "input" && l.What == "nod");
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void SideArm_HeldLonger_StillOneConfirm_SecondAfterReturn()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            SideArmOut(controller, 90); // держится 3 секунды: по одному подтверждению на выдвижение
            Assert.Equal(1, controller.SideArmConfirmCount);
            AssertConfirm(commands);

            commands.Clear();
            Stance(controller); // рука опущена: следующее выдвижение взводится заново
            SideArmOut(controller, SideArmConfirmFrames);

            Assert.Equal(2, controller.SideArmConfirmCount);
            AssertConfirm(commands);
            var sideArmLines = ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "side-arm").ToArray();
            Assert.Equal(2, sideArmLines.Length);
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void SideArm_WithTarget_ActivatesTarget_PressWithTarget_NoFreeConfirm()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);
            var activations = 0;
            FrameworkElement? activated = null;
            controller.Activated += element =>
            {
                activations++;
                activated = element;
            };

            StaRunner.Run(() =>
            {
                var (targets, button) = BuildTarget();

                Hover(controller, targets);
                StepFrames(controller, AimingWithSideArm(targets[0]), targets, 15); // 0,5 с в стороне: одно подтверждение

                Assert.Equal(1, activations);
                Assert.Equal(button, activated);
                Assert.Equal("side-arm", controller.LastConfirmSource);
                Assert.Equal(1, controller.SideArmConfirmCount);
                var press = Assert.Single(commands); // один путь нажатия цели: Press с целью, свободного «да» нет (T111f12a)
                Assert.Equal(CommandKind.Press, press.Kind);
                Assert.Equal("input-target", press.TargetId);
                Assert.Equal(FlowSource.Gesture, press.Source);
                Assert.DoesNotContain(ParseAll(journal.Path), l => l.Kind == "input" && l.What == "side-arm");

                // держится в стороне 2 секунды — по-прежнему одно нажатие (проверка (а) спеки T110ah)
                StepFrames(controller, AimingWithSideArm(targets[0]), targets, 60);
                Assert.Equal(1, activations);
                Assert.Single(commands); // по-прежнему одна команда: повторного нажатия нет
            });
            journal.Dispose();
            source.Dispose();
        }
    }
}
