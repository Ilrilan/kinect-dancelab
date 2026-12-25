using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка ответа головой (T110b, specs/player/trial-scene.md, S115, S121):
    /// GestureController.Step с пустой плоскостью экрана (null) считает кивок и покачивание,
    /// не показывает курсор, ореолы и выбор, а кивок без выбранного элемента зовёт FreeNod
    /// ровно по переднему фронту; со сценой и наведённой целью кивок нажимает цель, и
    /// FreeNod не зовётся; пропажа плоскости с показанным курсором прячет курсор, пустит
    /// выбор и ореолы и зовёт PointingChanged один раз (T110d). PreGameChrome.HeadAnswer
    /// по экранам-вопросам: вход до ритуала без действий, после ритуала «Это я» и «Выбрать
    /// профиль», известный профиль без запасного, главное меню и стили без действий,
    /// «Параметры сцены» без сцены с одним кивком, шаги полной настройки (диагональ,
    /// готовность, повтор, низкая точность, углы и проверка), быстрая проверка обычная и
    /// без экрана сцены. Позы кивка и покачивания строит GestureDemo.Nod и
    /// GestureDemo.Shake, как в ядре (tests/DanceLab.Core.Tests/GestureTests.cs). Окно
    /// не создаётся (StaRunner).
    /// </summary>
    public partial class GestureHeadTests
    {
        [Fact]
        public void Step_WithoutScreen_NodFiresFreeNodOnFrontEdge_ShakeFires_NoCursor()
        {
            StaRunner.Run(() =>
            {
                var controller = new GestureController();
                var freeNods = 0;
                var shakes = 0;
                var activations = 0;
                controller.FreeNod += () => freeNods++;
                controller.Shake += () => shakes++;
                controller.Activated += _ => activations++;
                var noTargets = Array.Empty<GestureTarget>();

                // стойка: часы трекера идут, кивка и покачивания нет
                for (var i = 0; i < 30; i++)
                {
                    controller.Step(Step, GestureDemo.Stance(), noTargets, RootWidth, RootHeight, null);
                }

                Assert.Equal(0, freeNods);
                Assert.Equal(0, shakes);

                // кивок держится 2 секунды: ровно один FreeNod на переднем фронте (S121)
                for (var i = 0; i < 60; i++)
                {
                    controller.Step(Step, GestureDemo.Nod(-0.10), noTargets, RootWidth, RootHeight, null);
                }

                Assert.Equal(1, freeNods);
                Assert.Equal(0, activations);
                Assert.False(controller.CursorVisible, "без плоскости курсора нет");
                Assert.False(controller.HasTarget, "без плоскости выбора нет");
                Assert.Empty(controller.HaloBounds);

                // подъём головы и второй кивок после восстановления: снова ровно один
                for (var i = 0; i < 30; i++)
                {
                    controller.Step(Step, GestureDemo.Stance(), noTargets, RootWidth, RootHeight, null);
                }

                for (var i = 0; i < 60; i++)
                {
                    controller.Step(Step, GestureDemo.Nod(-0.10), noTargets, RootWidth, RootHeight, null);
                }

                Assert.Equal(2, freeNods);
                Assert.Equal(0, activations);

                // покачивание зовётся и без плоскости: две стороны в окне — один сигнал (S76)
                for (var i = 0; i < 30; i++)
                {
                    controller.Step(Step, GestureDemo.Stance(), noTargets, RootWidth, RootHeight, null);
                }

                for (var i = 0; i < 9; i++)
                {
                    controller.Step(Step, GestureDemo.Shake(0.10), noTargets, RootWidth, RootHeight, null);
                }

                for (var i = 0; i < 9; i++)
                {
                    controller.Step(Step, GestureDemo.Shake(-0.10), noTargets, RootWidth, RootHeight, null);
                }

                Assert.Equal(1, shakes);
                Assert.Equal(2, freeNods); // кивков больше не было
                Assert.False(controller.CursorVisible);
                Assert.Empty(controller.HaloBounds);
            });
        }

        [Fact]
        public void Step_WithScreen_HoveredTarget_NodActivates_FreeNodSilent()
        {
            StaRunner.Run(() =>
            {
                var controller = new GestureController();
                var freeNods = 0;
                var activations = 0;
                FrameworkElement? activated = null;
                controller.FreeNod += () => freeNods++;
                controller.Activated += element =>
                {
                    activations++;
                    activated = element;
                };

                var root = new Grid { Width = RootWidth, Height = RootHeight };
                var button = new Button { Width = 220, Height = 64, Content = "Цель" };
                root.Children.Add(button);
                root.Measure(new Size(RootWidth, RootHeight));
                root.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                root.UpdateLayout();
                var bounds = button.TransformToAncestor(root).TransformBounds(new Rect(button.RenderSize));
                var targets = new GestureTarget[] { new(button, bounds) };
                var aimX = bounds.Left + (bounds.Width / 2.0);
                var aimY = bounds.Top + (bounds.Height / 2.0);

                // наведение на цель по лучу руки на плоскость демо-сцены (S115)
                var aim = GestureDemo.PointAt(aimX, aimY, RootWidth, RootHeight);
                for (var i = 0; i < 10; i++)
                {
                    controller.Step(Step, aim, targets, RootWidth, RootHeight, GestureDemo.Scene);
                }

                Assert.True(controller.CursorVisible, "со сценой курсор показан");
                Assert.Equal(button, controller.ActiveElement);

                // кивок с выбранной целью нажимает её (S76), FreeNod не зовётся (S121)
                for (var i = 0; i < 3; i++)
                {
                    controller.Step(Step, WithHeadShift(aim, 0.0, -0.10), targets, RootWidth, RootHeight, GestureDemo.Scene);
                }

                Assert.Equal(1, activations);
                Assert.Equal(button, activated);
                Assert.Equal(0, freeNods);
            });
        }
        /// <summary>Поза с головой, сдвинутой на dxM и dyM: кивок или покачивание, не отпуская наведения.</summary>
        private static ReconstructedPose WithHeadShift(ReconstructedPose pose, double dxM, double dyM)
        {
            var joints = pose.Joints
                .Select(joint => joint.Name == "Head"
                    ? new ReconstructedJoint(joint.Name, joint.X + dxM, joint.Y + dyM, joint.Z, joint.Origin, joint.Confidence)
                    : joint)
                .ToList();
            return new ReconstructedPose(0, joints);
        }

    }
}
