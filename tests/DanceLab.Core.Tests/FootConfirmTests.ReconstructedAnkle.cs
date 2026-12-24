using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;
using static DanceLab.Core.Tests.FootConfirmHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// «Предполагаемый» голеностоп (контракт): кадры с реконструированным суставом накопление не растят; в каждом третьем кадре подтверждение приходит с добором до 1,2 с (кадр 53), в каждом втором в том же окне 60 кадров подтверждения нет. Выделено из FootConfirmTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class FootConfirmReconstructedAnkleTests
    {
        [Fact]
        public void EveryThirdFrameReconstructedAnkle_ConfirmsOnTime()
        {
            var tracker = new FootConfirmTracker();
            var trackedPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);
            var untrackedPose = WithAnkleOrigin(trackedPose, "AnkleRight", JointOrigin.Reconstructed);

            // Голеностоп «предполагаемый» в каждом третьем кадре: серия короче трети
            // удержания, накопление замораживается на таких кадрах и растёт на отслеженных.
            for (var i = 1; i <= 52; i++)
            {
                tracker.Update(Step, i % 3 == 0 ? untrackedPose : trackedPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);

            // Кадр 53 — 36-й отслеженный кадр: накопление добрало до 1,2 с, подтверждение.
            tracker.Update(Step, trackedPose);
            Assert.Equal(1, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);

            // Дальше новых подтверждений нет, серии «предполагаемых» кадров накопление не обнуляют.
            for (var i = 54; i <= 60; i++)
            {
                tracker.Update(Step, i % 3 == 0 ? untrackedPose : trackedPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);
        }

        [Fact]
        public void EverySecondFrameReconstructedAnkle_DoesNotConfirmInSameWindow()
        {
            var tracker = new FootConfirmTracker();
            var trackedPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);
            var untrackedPose = WithAnkleOrigin(trackedPose, "AnkleRight", JointOrigin.Reconstructed);

            // Голеностоп «предполагаемый» в каждом втором кадре: накопление растёт только на
            // отслеженных кадрах и добрало бы до 1,2 с лишь на 72-м кадре (2,4 с). В том же
            // окне 60 кадров (2,0 с), в котором «каждый третий» подтверждается на 53-м,
            // подтверждения нет.
            for (var i = 1; i <= 60; i++)
            {
                tracker.Update(Step, i % 2 == 0 ? untrackedPose : trackedPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.FootOut);
        }

        /// <summary>Копия позы с заменой происхождения одного сустава (для «предполагаемого» голеностопа).</summary>
        private static ReconstructedPose WithAnkleOrigin(ReconstructedPose pose, string name, JointOrigin origin)
        {
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                if (joint.Name == name)
                {
                    joints.Add(new ReconstructedJoint(joint.Name, joint.X, joint.Y, joint.Z, origin, joint.Confidence));
                }
                else
                {
                    joints.Add(joint);
                }
            }

            return new ReconstructedPose(pose.DeviceTimeUs, joints);
        }
    }
}
