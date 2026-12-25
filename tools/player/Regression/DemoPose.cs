// Regression/DemoPose.cs — правки демо-позы для проверок (T111f8sd9, выделено из
// Regression/Drivers.cs): сдвиг головы для кивка и покачивания, не отпуская наведения.
// Окна не читает.
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Player
{
    /// <summary>Правки демо-позы для проверок (T76).</summary>
    internal static class DemoPose
    {
        /// <summary>Демо-поза с головой, сдвинутой на dxM и dyM: кивок или покачивание, не отпуская наведения (T76).</summary>
        internal static ReconstructedPose WithHeadShift(ReconstructedPose pose, double dxM, double dyM)
        {
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                joints.Add(joint.Name == "Head"
                    ? new ReconstructedJoint(joint.Name, joint.X + dxM, joint.Y + dyM, joint.Z, joint.Origin, joint.Confidence)
                    : joint);
            }

            return new ReconstructedPose(0, joints);
        }
    }
}
