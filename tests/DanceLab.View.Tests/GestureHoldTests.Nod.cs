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

        /// <summary>Поза наведения с головой, опущенной на dyM: кивок, не отпуская наведения (T76).</summary>
        private static ReconstructedPose AimingWithNod(GestureTarget target, double dyM)
        {
            var pose = AimPose(target);
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                joints.Add(joint.Name == "Head"
                    ? new ReconstructedJoint(joint.Name, joint.X, joint.Y + dyM, joint.Z, joint.Origin, joint.Confidence)
                    : joint);
            }

            return new ReconstructedPose(0, joints);
        }

        [Fact]
        public void NodDuringHold_PressesByNod_HoldReset_UntilCursorLeaves()
        {
            var (controller, journal) = Setup();
            var activations = 0;
            controller.Activated += _ => activations++;

            StaRunner.Run(() =>
            {
                var (targets, left, _, leftActivations, _) = BuildTargets(controller);

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, 40); // накопление 1,33 с
                Assert.True(controller.HoldProgress > 0.0, "накоплению нужен ненулевой прогресс");

                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, 15); // кивок при удержании

                Assert.Equal(1, activations); // нажал кивок
                Assert.Single(leftActivations);
                Assert.Equal("nod", controller.LastConfirmSource);
                Assert.Equal(0.0, controller.HoldProgress); // заполнение сброшено (S154)

                // та же поза с кивком: додержать не нажимает — сброс при нажатии кивком или
                // уход курсора (сдвиг головы ведёт луч) держит удержание без нажатия (S154)
                StepFrames(controller, AimingWithNod(targets[0], -0.10), targets, HoldFrames);
                Assert.Equal(1, activations);
                Assert.Single(leftActivations);

                // уход (стойка, один такт) и возврат: удержание снова может нажать
                Stance(controller, 1);
                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, HoldFrames);

                Assert.Equal(2, activations);
                Assert.Equal("hold", controller.LastConfirmSource);
                Assert.Equal(2, leftActivations.Count);
            });
            journal.Dispose();
        }

    }
}
