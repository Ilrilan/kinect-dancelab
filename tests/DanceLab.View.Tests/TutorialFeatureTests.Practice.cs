using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Capture;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{

    public partial class TutorialFeatureTests
    {
        /// <summary>Размер окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Тик жестов окна: 1/30 секунды.</summary>
        private const double Step = 1.0 / 30.0;

        /// <summary>Кадров удержания до нажатия: 2,5 с по 1/30 (как в GestureHoldTests).</summary>
        private const int HoldFrames = 80;

        /// <summary>S157, T157: на шаге кивка удержание кнопку не нажимает — реальный контроллер
        /// с кнопкой-целью, время удержания из настроек тактами по 1/30 с (окно не создаётся,
        /// StaRunner). Маска шага кивка оставляет один кивок, накопление не идёт.</summary>
        [Fact]
        public void NodStep_HoldDoesNotPressButton()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var controller = new GestureController();
            var feature = MakeFeature(host, view, controller, out var flow);
            feature.OpenTutorial();
            StepByRow(feature); // шаг кивка
            Assert.Equal(TutorialStep.Nod, feature.tutorialStep);

            StaRunner.Run(() =>
            {
                var (targets, button, activations) = BuildTarget(controller);
                view.PracticeButton = button;

                var aim = AimPose(targets[0]);
                StepFrames(controller, aim, targets, 10); // курсор на кнопке
                Assert.True(controller.HasTarget, "наведению нужна цель");

                StepFrames(controller, aim, targets, HoldFrames); // дольше времени удержания

                Assert.Empty(activations); // на шаге кивка удержание кнопку не нажимает
                Assert.Equal(0.0, controller.HoldElapsedSec); // накопление не велось
                Assert.Single(flow.Events); // событие только от сетапа: шаг не засчитан
                Assert.Equal(TutorialStep.Nod, feature.tutorialStep); // шаг не засчитан
            });
        }

        /// <summary>S157, T157: на шаге удержания кивок кнопку не нажимает (маска шага оставляет
        /// только удержание), а само удержание на кнопке шаг засчитывает — после нажатия
        /// открыт следующий шаг плана, покачивание.</summary>
        [Fact]
        public void HoldStep_NodDoesNotPress_HoldDoes()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var controller = new GestureController();
            var feature = MakeFeature(host, view, controller, out var flow);
            feature.OpenTutorial();
            StepByRow(feature); // Nod
            StepByRow(feature); // SideArm
            StepByRow(feature); // Foot
            StepByRow(feature); // Hold
            Assert.Equal(TutorialStep.Hold, feature.tutorialStep);

            StaRunner.Run(() =>
            {
                var (targets, button, activations) = BuildTarget(controller);
                view.PracticeButton = button;

                var aim = AimPose(targets[0]);
                StepFrames(controller, aim, targets, 10); // курсор на кнопке
                StepFrames(controller, AimingWithNod(targets[0]), targets, 3); // кивок, не отпуская наведения

                Assert.Empty(activations); // на шаге удержания кивок кнопку не нажимает
                Assert.Equal(TutorialStep.Hold, feature.tutorialStep);

                StepFrames(controller, aim, targets, HoldFrames + 40); // удержание из настроек; после кивка сглаженному курсору нужно время вернуться в ореол

                Assert.Single(activations); // удержание нажало кнопку — шаг засчитан
                Assert.Equal("hold", controller.LastConfirmSource);
                Assert.Equal(5, flow.Events.Count); // четыре от сетапа и одно от нажатия
                Assert.Equal(CommandKind.TutorialStepDone, flow.Events[flow.Events.Count - 1].Kind);
                Assert.Equal(TutorialStep.Hold, feature.tutorialStep); // фича шаг не меняет

                feature.StartTutorialStep(feature.NextPlannedTutorialStep()); // действие строки
                Assert.Equal(TutorialStep.Shake, feature.tutorialStep); // следующий шаг плана
            });
        }

        /// <summary>S157, T157: шаг второй руки засчитывается, когда рука наведена на учебную
        /// кнопку и вторая рука нажимает её — как шаг кивка.</summary>
        [Fact]
        public void SideArmStep_SideArmPressOnButton_CountsStep()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var controller = new GestureController();
            var feature = MakeFeature(host, view, controller, out var flow);
            feature.OpenTutorial();
            StepByRow(feature); // шаг кивка
            StepByRow(feature); // шаг второй руки
            Assert.Equal(TutorialStep.SideArm, feature.tutorialStep);

            StaRunner.Run(() =>
            {
                var (targets, button, activations) = BuildTarget(controller);
                view.PracticeButton = button;

                var aim = AimPose(targets[0]);
                StepFrames(controller, aim, targets, 10); // курсор на кнопке
                StepFrames(controller, GestureDemo.WithSideArm(aim, 90.0), targets, 20); // вторая рука в стороне

                Assert.Single(activations); // вторая рука нажала учебную кнопку
                Assert.Equal("side-arm", controller.LastConfirmSource);
                Assert.Equal(3, flow.Events.Count); // два от сетапа и одно от нажатия
                Assert.Equal(CommandKind.TutorialStepDone, flow.Events[flow.Events.Count - 1].Kind);
                Assert.Equal(TutorialStep.SideArm, feature.tutorialStep); // фича шаг не меняет

                feature.StartTutorialStep(feature.NextPlannedTutorialStep()); // действие строки
                Assert.Equal(TutorialStep.Foot, feature.tutorialStep); // следующий шаг плана
            });
        }

        /// <summary>S157, ревью T112s-c6i: на шаге «да» нажатие другого элемента (не учебная
        /// кнопка вида) шаг не засчитывает — признак учебной кнопки подаёт вид, у другого
        /// элемента он ложный. Настоящие элементы WPF в STA.</summary>
        [Fact]
        public void SideArmStep_PressOnOtherElement_DoesNotCount()
        {
            var host = HostWithOpenProfile();
            host.Tuning = Tuning(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true);
            var view = new TutorialViewStub();
            var controller = new GestureController();
            var feature = MakeFeature(host, view, controller, out var flow);
            feature.OpenTutorial();
            StepByRow(feature); // шаг кивка
            StepByRow(feature); // шаг второй руки
            Assert.Equal(TutorialStep.SideArm, feature.tutorialStep);

            StaRunner.Run(() =>
            {
                var (_, button, activations) = BuildTarget(controller);
                view.PracticeButton = button;

                var other = new Button { Width = 120, Height = 48, Content = "Другая" };
                var otherActivations = new List<int>();
                controller.Activated += element =>
                {
                    if (element == other)
                    {
                        otherActivations.Add(1);
                    }
                };
                var otherTargets = new GestureTarget[] { new(other, new Rect(400, 200, 120, 48)) };

                var aim = GestureDemo.PointAt(460, 224, RootWidth, RootHeight);
                StepFrames(controller, aim, otherTargets, 10); // курсор на другом элементе
                StepFrames(controller, GestureDemo.WithSideArm(aim, 90.0), otherTargets, 20); // вторая рука нажимает другой элемент

                Assert.Equal("side-arm", controller.LastConfirmSource); // источник нажатия совпал с шагом: шаг не засчитан именно признаком вида (ревью T112s-c6i)
                Assert.Single(otherActivations); // другой элемент нажат
                Assert.Empty(activations); // учебная кнопка не нажималась
                Assert.Equal(2, flow.Events.Count); // два от сетапа: нажатие другого элемента шаг не засчитало
                Assert.Equal(TutorialStep.SideArm, feature.tutorialStep); // шаг не сменился
            });
        }

        /// <summary>Учебная цель: кнопка без команды (учебная «Нажмите жестом») со счётчиком
        /// события Activated контроллера (T111f12a, как в GestureHoldTests).</summary>
        private static (GestureTarget[] Targets, Button Button, List<int> Activations) BuildTarget(GestureController controller)
        {
            var rootGrid = new Grid { Width = RootWidth, Height = RootHeight };
            var button = new Button { Width = 220, Height = 64, Content = "Цель" };
            rootGrid.Children.Add(button);
            rootGrid.Measure(new Size(RootWidth, RootHeight));
            rootGrid.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            rootGrid.UpdateLayout();
            var bounds = button.TransformToAncestor(rootGrid).TransformBounds(new Rect(button.RenderSize));
            var activations = new List<int>();
            controller.Activated += element =>
            {
                if (element == button)
                {
                    activations.Add(1);
                }
            };
            return (new GestureTarget[] { new(button, bounds) }, button, activations);
        }

        /// <summary>Поза указывания в центр цели (по лучу руки на плоскость демо-сцены, S115).</summary>
        private static ReconstructedPose AimPose(GestureTarget target)
        {
            var bounds = target.Bounds;
            return GestureDemo.PointAt(bounds.Left + (bounds.Width / 2.0), bounds.Top + (bounds.Height / 2.0), RootWidth, RootHeight);
        }

        /// <summary>Поза наведения с головой, опущенной на dyM: кивок, не отпуская наведения (T76).</summary>
        private static ReconstructedPose AimingWithNod(GestureTarget target)
        {
            var aim = AimPose(target);
            var joints = new List<ReconstructedJoint>(aim.Joints.Count);
            foreach (var joint in aim.Joints)
            {
                joints.Add(joint.Name == "Head"
                    ? new ReconstructedJoint(joint.Name, joint.X, joint.Y - 0.10, joint.Z, joint.Origin, joint.Confidence)
                    : joint);
            }

            return new ReconstructedPose(0, joints);
        }

        private static void StepFrames(GestureController controller, ReconstructedPose pose, GestureTarget[] targets, int frames)
        {
            for (var i = 0; i < frames; i++)
            {
                controller.Step(Step, pose, targets, RootWidth, RootHeight, GestureDemo.Scene);
            }
        }

    }
}
