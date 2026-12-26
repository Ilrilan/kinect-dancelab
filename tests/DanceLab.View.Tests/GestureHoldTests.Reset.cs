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
        public void Hold_ShortLeave_ResetsAccumulation()
        {
            var (controller, journal) = Setup();
            var activations = 0;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, _, _, _, _) = BuildTargets(controller);

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 40); // 1,33 с: накопление без нажатия
                Assert.Equal(0, activations);

                Stance(controller, 1); // уход на один такт: накопление обнулено, удержание взведено
                Assert.Null(controller.HoldTarget);
                Assert.Equal(0.0, controller.HoldElapsedSec);
                Assert.True(controller.HoldArmed);

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 43); // 1,43 с после возврата

                Assert.Equal(0, activations); // без сброса 40+43 такта превысили бы 2,5 с
            });
            journal.Dispose();
        }

        [Fact]
        public void Hold_TargetChange_ResetsAccumulation()
        {
            var (controller, journal) = Setup();
            var activations = 0;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, _, _, _, _) = BuildTargets(controller);

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 40); // 1,33 с на первой цели
                Assert.Equal(0, activations);

                // курсор на другую цель: накопление заново (S154)
                StepFrames(controller, AimPose(targets[1]), targets, 40);

                Assert.Equal(targets[1].Element, controller.ActiveElement);
                Assert.Equal(targets[1].Element, controller.HoldTarget);
                Assert.True(controller.HoldElapsedSec < 1.4, "смена цели обнуляет накопление");
                Assert.Equal(0, activations); // без сброса 40+40 такта превысили бы 2,5 с
            });
            journal.Dispose();
        }

        [Fact]
        public void Reset_ClearsHoldState()
        {
            var (controller, journal) = Setup();
            StaRunner.Run(() =>
            {
                var (targets, _, _, _, _) = BuildTargets(controller);

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 40);
                Assert.True(controller.HoldProgress > 0.0);

                controller.Reset();

                Assert.Null(controller.HoldTarget);
                Assert.Equal(0.0, controller.HoldElapsedSec);
                Assert.Equal(0.0, controller.HoldProgress);
                Assert.True(controller.HoldArmed);
            });
            journal.Dispose();
        }

    }
}
