using System;

namespace DanceLab.Core.Reconstruction
{
    // Векторная математика для достройки суставов. Вынесено из PoseReconstructor.cs без изменений (T111f8sa7).
    internal readonly struct V
    {
        public V(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public double X { get; }
        public double Y { get; }
        public double Z { get; }

        public double Length => Math.Sqrt((X * X) + (Y * Y) + (Z * Z));

        public static V operator +(V a, V b) => new V(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

        public static V operator -(V a, V b) => new V(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

        public static V operator *(V a, double s) => new V(a.X * s, a.Y * s, a.Z * s);

        public static double Dot(V a, V b) => (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);

        public V Normalized()
        {
            var l = Length;
            return l < 1e-12 ? new V(0, 0, 0) : new V(X / l, Y / l, Z / l);
        }
    }
}
