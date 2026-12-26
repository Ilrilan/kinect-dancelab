// T111f2c2: безоконная проверка жеста на кнопке с объявленной командой (specs/player/
// architecture.md, «Нажатие цели — один путь»): реальный GestureController с
// демо-позами наведения и кивка (GestureDemo, как в GestureHeadTests) и GestureInput:
// кивок на кнопке с объявленной командой Back подаёт в раковину Back с источником Gesture,
// и Click кнопки не поднимается (счётчик обработчика Click равен нулю); кивок на кнопке
// без команды поднимает только событие Activated (счётчик 1), Click не поднимает и
// ничего в раковину не подаёт (T111f12a, мост Click снят).
// Окно не создаётся (StaRunner).

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Кивок на кнопке: команда через источник или прежний Click — один путь.</summary>
    public class GestureInputActivatedTests
    {
        /// <summary>Размер окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Тик жестов окна: 1/30 секунды.</summary>
        private const double Step = 1.0 / 30.0;

        /// <summary>Раковина-сборщик, маршалер «исполнить сразу»; источник подписан на
        /// Activated, Shake и FreeNod контроллера.</summary>
        private static (GestureInput Source, GestureController Controller, List<FlowCommand> Commands) Setup()
        {
            var commands = new List<FlowCommand>();
            var input = new UserInput(
                commands.Add,
                action => action(), // маршалер «исполнить сразу»: источник и раковина в одном потоке
                new InputOptions { Mode = UiMode.Game, Gestures = true });
            var controller = new GestureController();
            var source = new GestureInput(controller, input, null);
            return (source, controller, commands);
        }

        /// <summary>Наведение курсора на кнопку и кивок на ней (S76): позы GestureDemo,
        /// как в GestureHeadTests.</summary>
        private static void HoverAndNod(GestureController controller, GestureTarget[] targets, double aimX, double aimY)
        {
            var aim = GestureDemo.PointAt(aimX, aimY, RootWidth, RootHeight);
            for (var i = 0; i < 10; i++)
            {
                controller.Step(Step, aim, targets, RootWidth, RootHeight, GestureDemo.Scene);
            }

            Assert.True(controller.CursorVisible, "наведению нужен видимый курсор");

            for (var i = 0; i < 3; i++)
            {
                controller.Step(Step, WithHeadShift(aim, 0.0, -0.10), targets, RootWidth, RootHeight, GestureDemo.Scene);
            }
        }

        /// <summary>Поза с головой, сдвинутой на dxM и dyM: кивок, не отпуская наведения.</summary>
        private static ReconstructedPose WithHeadShift(ReconstructedPose pose, double dxM, double dyM)
        {
            var joints = pose.Joints
                .Select(joint => joint.Name == "Head"
                    ? new ReconstructedJoint(joint.Name, joint.X + dxM, joint.Y + dyM, joint.Z, joint.Origin, joint.Confidence)
                    : joint)
                .ToList();
            return new ReconstructedPose(0, joints);
        }

        private static (GestureInput Source, GestureController Controller, List<FlowCommand> Commands, Button Button, GestureTarget[] Targets, double AimX, double AimY) SetupWithButton(
            (GestureInput Source, GestureController Controller, List<FlowCommand> Commands) setup)
        {
            var root = new Grid { Width = RootWidth, Height = RootHeight };
            var button = new Button { Width = 220, Height = 64, Content = "Назад" };
            root.Children.Add(button);
            root.Measure(new Size(RootWidth, RootHeight));
            root.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            root.UpdateLayout();
            var bounds = button.TransformToAncestor(root).TransformBounds(new Rect(button.RenderSize));
            var targets = new GestureTarget[] { new(button, bounds) };
            return (setup.Source, setup.Controller, setup.Commands, button, targets, bounds.Left + (bounds.Width / 2.0), bounds.Top + (bounds.Height / 2.0));
        }

        /// <summary>(а) Кивок на кнопке с объявленной командой Back: в раковине Back с
        /// источником Gesture, Click кнопки не поднимался (счётчик 0).</summary>
        [Fact]
        public void Nod_OnButtonWithBackCommand_SinkGetsBackGesture_ClickNotRaised()
        {
            StaRunner.Run(() =>
            {
                var (source, controller, commands) = Setup();
                var (_, _, _, button, targets, aimX, aimY) = SetupWithButton((source, controller, commands));
                FlowDecl.SetKind(button, CommandKind.Back);
                var clicks = 0;
                button.Click += (s, e) => clicks++;

                HoverAndNod(controller, targets, aimX, aimY);

                var command = Assert.Single(commands);
                Assert.Equal(CommandKind.Back, command.Kind);
                Assert.Null(command.TargetId);
                Assert.Equal(FlowSource.Gesture, command.Source);
                Assert.Equal(0, clicks);
            });
        }

        /// <summary>(б) Кивок на кнопке без команды: событие Activated поднято один раз,
        /// Click не поднят (счётчик 0), в UserInput ничего не подано (T111f12a).</summary>
        [Fact]
        public void Nod_OnButtonWithoutCommand_ActivatedRaised_ClickNotRaised_SinkEmpty()
        {
            StaRunner.Run(() =>
            {
                var (source, controller, commands) = Setup();
                var (_, _, _, button, targets, aimX, aimY) = SetupWithButton((source, controller, commands));
                var activations = 0;
                controller.Activated += _ => activations++;
                var clicks = 0;
                button.Click += (s, e) => clicks++;

                HoverAndNod(controller, targets, aimX, aimY);

                Assert.Equal(1, activations);
                Assert.Equal(0, clicks);
                Assert.Empty(commands);
            });
        }
    }
}
