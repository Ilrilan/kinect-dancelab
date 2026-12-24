using System.Collections.Generic;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Общие помощники тестов луча указания (выделены из PointingRayTests.cs при дроблении,
    /// T111f8u2): вектор-построитель и поза из пар «имя сустава — положение».
    /// </summary>
    internal static class PointingRayHelpers
    {
        internal static Vec3 V(double x, double y, double z)
        {
            return new Vec3(x, y, z);
        }

        /// <summary>Поза из пар «имя сустава — положение» с указанным происхождением.</summary>
        internal static ReconstructedPose Pose((string Name, Vec3 P, JointOrigin Origin)[] joints)
        {
            var list = new List<ReconstructedJoint>(joints.Length);
            foreach (var (name, p, origin) in joints)
            {
                list.Add(new ReconstructedJoint(name, p.X, p.Y, p.Z, origin, 1.0));
            }

            return new ReconstructedPose(0, list);
        }
    }
}
