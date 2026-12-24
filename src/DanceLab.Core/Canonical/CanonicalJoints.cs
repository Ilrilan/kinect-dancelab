using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Имена и поиск суставов для канонического вида (T111f8sb5, вынесено из Canonicalizer):
    /// индексы костей канонического кадра, таблица имён реконструкции (Kinect, Nuitrack,
    /// канонические), поиск «любого из имён», проверка достоверности и извлечение точки.
    /// </summary>
    internal static class CanonicalJoints
    {
        public const int ShoulderL = 0;
        public const int ShoulderR = 1;
        public const int ElbowL = 2;
        public const int ElbowR = 3;
        public const int WristL = 4;
        public const int WristR = 5;
        public const int HipL = 6;
        public const int HipR = 7;
        public const int KneeL = 8;
        public const int KneeR = 9;
        public const int AnkleL = 10;
        public const int AnkleR = 11;

        /// <summary>Имена суставов у реконструкции: Kinect, Nuitrack и канонические.</summary>
        private static readonly string[][] Names =
        {
            new[] { "ShoulderLeft", "LeftShoulder", "shoulder_l" },
            new[] { "ShoulderRight", "RightShoulder", "shoulder_r" },
            new[] { "ElbowLeft", "LeftElbow", "elbow_l" },
            new[] { "ElbowRight", "RightElbow", "elbow_r" },
            new[] { "WristLeft", "LeftWrist", "wrist_l" },
            new[] { "WristRight", "RightWrist", "wrist_r" },
            new[] { "HipLeft", "LeftHip", "hip_l" },
            new[] { "HipRight", "RightHip", "hip_r" },
            new[] { "KneeLeft", "LeftKnee", "knee_l" },
            new[] { "KneeRight", "RightKnee", "knee_r" },
            new[] { "AnkleLeft", "LeftAnkle", "ankle_l" },
            new[] { "AnkleRight", "RightAnkle", "ankle_r" },
        };

        /// <summary>Все 12 костных суставов в порядке индексов, по любому из допустимых имён.</summary>
        public static ReconstructedJoint?[] ResolveLimbs(ReconstructedPose pose)
        {
            var j = new ReconstructedJoint?[12];
            for (var i = 0; i < 12; i++)
            {
                j[i] = FindAny(pose, Names[i]);
            }

            return j;
        }

        public static ReconstructedJoint? FindAny(ReconstructedPose pose, params string[] names)
        {
            foreach (var name in names)
            {
                var joint = pose.Find(name);
                if (joint != null)
                {
                    return joint;
                }
            }

            return null;
        }

        /// <summary>Сустав достоверен, если он есть и не помечен Invalid (canonical-pose S3).</summary>
        public static bool Usable(ReconstructedJoint? joint) => joint != null && joint.Origin != JointOrigin.Invalid;

        public static Vec3 P(ReconstructedJoint joint) => new Vec3(joint.X, joint.Y, joint.Z);
    }
}
