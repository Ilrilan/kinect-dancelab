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

    public partial class GestureHoldTests

    {

        [Fact]
        public void Hold_WithoutTarget_DoesNothing()
        {
            var (controller, journal) = Setup();
            var activations = 0;
            controller.Activated += _ => activations++;

            // указывающая рука есть, целей нет: курсора и выбора нет — удержанию не на чём копиться
            var noTargets = Array.Empty<GestureTarget>();
            var aim = GestureDemo.PointAt(RootWidth / 2.0, RootHeight / 2.0, RootWidth, RootHeight);
            for (var i = 0; i < 10; i++)
            {
                controller.Step(Step, aim, noTargets, RootWidth, RootHeight, GestureDemo.Scene);
            }

            Assert.True(controller.CursorVisible);
            Assert.Null(controller.ActiveElement);
            for (var i = 0; i < 100; i++)
            {
                controller.Step(Step, aim, noTargets, RootWidth, RootHeight, GestureDemo.Scene);
            }

            Assert.Equal(0, activations);
            Assert.Null(controller.HoldTarget);
            Assert.Equal(0.0, controller.HoldProgress);
            Assert.DoesNotContain(ReadAll(journal.Path).Select(JournalLine.Parse), l => l.Kind == "input" && l.What == "hold");
            journal.Dispose();
        }

        [Fact]
        public void HoldProgress_GrowsFromZeroToOne_OverHoldTime()
        {
            var (controller, journal) = Setup();
            var activations = 0;
            controller.Activated += _ => activations++;
            StaRunner.Run(() =>
            {
                var (targets, _, _, _, _) = BuildTargets(controller);

                Hover(controller, targets);
                var start = controller.HoldProgress;
                Assert.True(start > 0.0, "заполнение видно с первого такта накопления (S154)");

                StepFrames(controller, AimPose(targets[0]), targets, 5);
                var early = controller.HoldProgress;
                Assert.True(early > start, "прогресс растёт");

                // накопление до 2,35 с: прогресс 0,94…, нажатия ещё нет
                var frames = 0;
                while (controller.HoldElapsedSec < 2.35 && frames < 200)
                {
                    StepFrames(controller, AimPose(targets[0]), targets, 1);
                    frames++;
                }

                Assert.True(controller.HoldElapsedSec >= 2.35, "накопление дошло до 2,35 с");
                Assert.InRange(controller.HoldProgress, 0.9, 0.999);
                Assert.Equal(0, activations);

                // додержать: нажатие на границе времени удержания, заполнение сброшено
                while (activations == 0 && frames < 300)
                {
                    StepFrames(controller, AimPose(targets[0]), targets, 1);
                    frames++;
                }

                Assert.Equal(1, activations); // нажатие одно
                Assert.Equal(0.0, controller.HoldProgress); // нажатие удержанием сбрасывает заполнение
            });
            journal.Dispose();
        }

    }
}
