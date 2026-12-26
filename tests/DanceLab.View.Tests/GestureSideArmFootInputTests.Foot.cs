// Группа «Foot» файла GestureSideArmFootInputTests.cs (разборка T111f8u6):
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
        /// <summary>Поза наведения на цель с выдвинутой ногой side: рука указывает в ту же точку.</summary>
        private static ReconstructedPose AimingWithFoot(GestureTarget target, FootSide side)
        {
            var aim = AimPose(target);
            return GestureDemo.WithFootOut(aim, side, FootOutMetres);
        }

        private static void AssertCancel(List<FlowCommand> commands)
        {
            var command = Assert.Single(commands);
            Assert.Equal(CommandKind.Cancel, command.Kind);
            Assert.Null(command.TargetId);
            Assert.Equal(FlowSource.Gesture, command.Source);
        }

        [Fact]
        public void FootRight_NoTarget_GameMode_OneConfirmAndInputLine()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            FootExtended(controller, FootSide.Right, 40); // удержание 1,2 с: подтверждение на 36-м кадре

            AssertConfirm(commands);

            var line = SingleInput(journal, "foot");
            Assert.StartsWith("нога правая; ", line.Details);
            Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "foot").ToArray());
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void FootRight_HeldLonger_StillOneConfirm_SecondAfterReturn()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            FootExtended(controller, FootSide.Right, 90); // нога выдвинута 3 секунды: подтверждение одно
            AssertConfirm(commands);

            commands.Clear();
            Stance(controller); // нога возвращена: выдвижение взводится заново
            FootExtended(controller, FootSide.Right, 40);

            AssertConfirm(commands); // правая — «да»: второе подтверждение после возврата
            var footLines = ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "foot").ToArray();
            Assert.Equal(2, footLines.Length);
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void FootLeft_NoTarget_GameMode_OneCancel()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            FootExtended(controller, FootSide.Left, 40);

            AssertCancel(commands);
            var line = SingleInput(journal, "foot");
            Assert.StartsWith("нога левая; ", line.Details);
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void FootRight_WithTarget_ActivatesTarget_PressWithTarget_NoFreeConfirm()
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
                StepFrames(controller, AimingWithFoot(targets[0], FootSide.Right), targets, 40);

                Assert.Equal(1, activations);
                Assert.Equal(button, activated);
                Assert.Equal("foot", controller.LastConfirmSource);
                var press = Assert.Single(commands); // один путь нажатия цели: Press с целью (T111f12a)
                Assert.Equal(CommandKind.Press, press.Kind);
                Assert.Equal("input-target", press.TargetId);
                Assert.Equal(FlowSource.Gesture, press.Source);
                Assert.DoesNotContain(ParseAll(journal.Path), l => l.Kind == "input" && l.What == "foot");
            });
            journal.Dispose();
            source.Dispose();
        }

        [Fact]
        public void FootLeft_WithTarget_NeverActivates_Cancel()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);
            var activations = 0;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, _) = BuildTarget();

                Hover(controller, targets);
                StepFrames(controller, AimingWithFoot(targets[0], FootSide.Left), targets, 40);

                Assert.Equal(0, activations); // левая нога — всегда «нет», цель не нажимает
                AssertCancel(commands); // команды только «отмена»: Press с целью не подавался
                var line = SingleInput(journal, "foot");
                Assert.StartsWith("нога левая; ", line.Details);
            });
            journal.Dispose();
            source.Dispose();
        }
    }
}
