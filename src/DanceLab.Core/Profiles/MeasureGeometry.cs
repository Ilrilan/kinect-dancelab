using System;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Вспомогательные расчёты для мерок тела: точка сустава, расстояние между точками,
    /// середина отрезка, угол направления относительно вертикали (T111f8sb8).
    /// Методы перенесены слово в слово из BodyMeasures, где были приватной частью.
    /// </summary>
    internal static class MeasureGeometry
    {
        internal static double Dist(Point3 a, Point3 b)
        {
            var dx = a.X - b.X;
            var dy = a.Y - b.Y;
            var dz = a.Z - b.Z;
            return Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
        }

        /// <summary>Угол между направлением «плечо → локоть» и вертикалью вниз, градусы.</summary>
        internal static double ElevationDeg(Point3 shoulder, Point3 elbow)
        {
            var dx = elbow.X - shoulder.X;
            var dy = elbow.Y - shoulder.Y;
            var dz = elbow.Z - shoulder.Z;
            var length = Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
            if (length == 0.0)
            {
                return double.NaN;
            }

            var cos = Math.Max(-1.0, Math.Min(1.0, -dy / length));
            return Math.Acos(cos) * (180.0 / Math.PI);
        }

        internal static Point3 Of(ReconstructedJoint joint)
        {
            return new Point3(joint.X, joint.Y, joint.Z);
        }

        internal static Point3 Mid(Point3 a, Point3 b)
        {
            return new Point3((a.X + b.X) / 2.0, (a.Y + b.Y) / 2.0, (a.Z + b.Z) / 2.0);
        }
    }
}
