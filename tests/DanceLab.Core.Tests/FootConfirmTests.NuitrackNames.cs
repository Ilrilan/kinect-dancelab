using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;
using static DanceLab.Core.Tests.FootConfirmHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Позы с именами суставов в нейминге Nuitrack (Waist, RightAnkle, T153b) распознаются так же, как с Kinect-именами. Выделено из FootConfirmTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class FootConfirmNuitrackNamesTests
    {
        [Fact]
        public void NuitrackJointNames_ConfirmsSameAsKinectNames()
        {
            // Позы от Nuitrack приходят с именами трекера (Waist, RightAnkle, LeftAnkle —
            // T153b): жест распознаётся так же, как с Kinect-именами — подтверждение через
            // 1,2 с со стороной Right, одно до возврата ноги, второе после возврата.
            var tracker = new FootConfirmTracker();
            var outPose = WithNuitrackNames(GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM));
            var restPose = WithNuitrackNames(GestureDemo.Stance());

            for (var i = 1; i <= 35; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.FootOut);
            Assert.Equal(OutM, tracker.FootOutM, 9);

            tracker.Update(Step, outPose);
            Assert.Equal(1, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);

            for (var i = 37; i <= 90; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);

            for (var i = 91; i <= 100; i++)
            {
                tracker.Update(Step, restPose);
            }

            for (var i = 101; i <= 135; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);
            tracker.Update(Step, outPose);
            Assert.Equal(2, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);
        }

        /// <summary>Копия позы с именами суставов таза и ног в нейминге Nuitrack (Waist,
        /// RightKnee, RightAnkle, RightFoot и слева так же) — как отдаёт реконструкция Nuitrack.</summary>
        private static ReconstructedPose WithNuitrackNames(ReconstructedPose pose)
        {
            var renamed = new Dictionary<string, string>
            {
                ["SpineBase"] = "Waist",
                ["KneeLeft"] = "LeftKnee",
                ["AnkleLeft"] = "LeftAnkle",
                ["FootLeft"] = "LeftFoot",
                ["KneeRight"] = "RightKnee",
                ["AnkleRight"] = "RightAnkle",
                ["FootRight"] = "RightFoot",
            };
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                joints.Add(renamed.TryGetValue(joint.Name, out var name)
                    ? new ReconstructedJoint(name, joint.X, joint.Y, joint.Z, joint.Origin, joint.Confidence)
                    : joint);
            }

            return new ReconstructedPose(pose.DeviceTimeUs, joints);
        }
    }
}
