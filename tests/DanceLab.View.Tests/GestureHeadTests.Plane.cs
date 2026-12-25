using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class GestureHeadTests
    {
        [Fact]
        public void Step_PlaneDisappears_AfterCursor_HidesCursor_ClearsSelection_FiresPointingChanged()
        {
            StaRunner.Run(() =>
            {
                var controller = new GestureController();
                var pointingChanges = 0;
                controller.PointingChanged += () => pointingChanges++;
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

                // курсор показан и цель выбрана на плоскости демо-сцены (S115)
                var aim = GestureDemo.PointAt(aimX, aimY, RootWidth, RootHeight);
                for (var i = 0; i < 10; i++)
                {
                    controller.Step(Step, aim, targets, RootWidth, RootHeight, GestureDemo.Scene);
                }

                Assert.True(controller.CursorVisible, "наведению нужен видимый курсор");
                Assert.Equal(button, controller.ActiveElement);
                var changesWithCursor = pointingChanges;

                // плоскость пропала (S115, S120, T110d): нарисованный курсор не остаётся —
                // курсор скрыт, выбор и ореолы пусты, PointingChanged ровно один раз
                for (var i = 0; i < 5; i++)
                {
                    controller.Step(Step, aim, targets, RootWidth, RootHeight, null);
                }

                Assert.False(controller.CursorVisible, "после пропажи плоскости курсора нет");
                Assert.False(controller.HasTarget, "после пропажи плоскости выбора нет");
                Assert.Null(controller.ActiveElement);
                Assert.Empty(controller.HaloBounds);
                Assert.Equal(changesWithCursor + 1, pointingChanges);
            });
        }

    }
}
