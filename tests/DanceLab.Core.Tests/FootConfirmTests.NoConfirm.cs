using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;
using static DanceLab.Core.Tests.FootConfirmHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Случаи без подтверждения: выдвижение ниже FootOutMinM, обе ноги сразу, короткий шаг и возврат с началом накопления заново, поза без суставов ног. Выделено из FootConfirmTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class FootConfirmNoConfirmTests
    {
        [Fact]
        public void BelowThreshold_NothingInThreeSeconds()
        {
            var tracker = new FootConfirmTracker();
            var pose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, 0.20);

            for (var i = 1; i <= 90; i++)
            {
                tracker.Update(Step, pose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.None, tracker.FootOut);
            Assert.Equal(0.0, tracker.FootOutM, 9);
        }

        [Fact]
        public void BothLegsOut_Nothing()
        {
            var tracker = new FootConfirmTracker();
            var stance = GestureDemo.Stance();
            var pose = GestureDemo.WithFootOut(GestureDemo.WithFootOut(stance, FootSide.Right, OutM), FootSide.Left, OutM);

            for (var i = 1; i <= 90; i++)
            {
                tracker.Update(Step, pose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.None, tracker.FootOut);
        }

        [Fact]
        public void ShortStepAndBack_Nothing_AccumulationStartsOver()
        {
            var tracker = new FootConfirmTracker();
            var outPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);
            var restPose = GestureDemo.Stance();

            // Выдвижение на 0,5 с и возврат — ничего.
            for (var i = 1; i <= 15; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);

            for (var i = 16; i <= 25; i++)
            {
                tracker.Update(Step, restPose);
            }

            Assert.Equal(FootSide.None, tracker.FootOut);

            // Новое выдвижение: накопление начинается заново — 21-й кадр второй попытки
            // (в сумме с первой было бы 36) ещё без подтверждения.
            for (var i = 26; i <= 46; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);

            // 36-й кадр второй попытки (кадр 61) — подтверждение.
            for (var i = 47; i <= 60; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            tracker.Update(Step, outPose);
            Assert.Equal(1, tracker.ConfirmCount);
        }

        [Fact]
        public void PoseWithoutLegJoints_Nothing()
        {
            var tracker = new FootConfirmTracker();
            var pose = WithoutLegs(GestureDemo.Stance());

            for (var i = 1; i <= 90; i++)
            {
                tracker.Update(Step, pose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.None, tracker.FootOut);
            Assert.Equal(0.0, tracker.FootOutM, 9);
        }

        /// <summary>Копия стойки без суставов ног: бёдра, колени, голеностопы и стопы удалены.</summary>
        private static ReconstructedPose WithoutLegs(ReconstructedPose pose)
        {
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                var legs = joint.Name.StartsWith("Hip", StringComparison.Ordinal)
                    || joint.Name.StartsWith("Knee", StringComparison.Ordinal)
                    || joint.Name.StartsWith("Ankle", StringComparison.Ordinal)
                    || joint.Name.StartsWith("Foot", StringComparison.Ordinal);
                if (!legs)
                {
                    joints.Add(joint);
                }
            }

            return new ReconstructedPose(pose.DeviceTimeUs, joints);
        }
    }
}
