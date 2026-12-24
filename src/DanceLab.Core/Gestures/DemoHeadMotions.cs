using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Кивки и покачивания демо-человека (T111f8sb7, вынесено из GestureDemo): голова стойки
    /// сдвигается на заданное расстояние или по углам в позе (T110m).
    /// </summary>
    internal static class DemoHeadMotions
    {
        /// <summary>Стойка с головой, опущенной или поднятой на dyM: кивок.</summary>
        internal static ReconstructedPose Nod(double dyM)
        {
            var joints = DemoStance.StanceJoints(new Vec3(0.0, 0.0, 0.0));
            DemoStance.ReplaceHead(joints, 0.0, DemoStance.HeadYm + dyM);
            return new ReconstructedPose(0, joints);
        }

        /// <summary>Стойка с головой, сдвинутой вбок на dxM: покачивание.</summary>
        internal static ReconstructedPose Shake(double dxM)
        {
            var joints = DemoStance.StanceJoints(new Vec3(0.0, 0.0, 0.0));
            DemoStance.ReplaceHead(joints, dxM, DemoStance.HeadYm);
            return new ReconstructedPose(0, joints);
        }

        /// <summary>
        /// Та же стойка, что Nod(0), с углами головы (0, pitchDeg) в позе: кивок по углам (T110m).
        /// </summary>
        internal static ReconstructedPose NodByPitch(double pitchDeg)
        {
            return Nod(0.0).WithHeadAngles(0.0, pitchDeg);
        }

        /// <summary>
        /// Та же стойка, что Shake(0), с углами головы (yawDeg, 0) в позе: покачивание по углам (T110m).
        /// </summary>
        internal static ReconstructedPose ShakeByYaw(double yawDeg)
        {
            return Shake(0.0).WithHeadAngles(yawDeg, 0.0);
        }
    }
}
