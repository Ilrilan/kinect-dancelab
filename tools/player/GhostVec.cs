using System;

namespace DanceLab.Player
{
    /// <summary>Точка скелета призрака в мировых метрах (x — бок, y — вверх, z — вперёд).</summary>
    internal readonly struct GhostVec
    {
        public GhostVec(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public double X { get; }

        public double Y { get; }

        public double Z { get; }

        public double Length => Math.Sqrt((X * X) + (Y * Y) + (Z * Z));

        public static GhostVec operator +(GhostVec a, GhostVec b) => new GhostVec(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

        public static GhostVec operator -(GhostVec a, GhostVec b) => new GhostVec(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

        public static GhostVec operator -(GhostVec a) => new GhostVec(-a.X, -a.Y, -a.Z);

        public static GhostVec operator *(GhostVec a, double s) => new GhostVec(a.X * s, a.Y * s, a.Z * s);

        public static GhostVec operator *(double s, GhostVec a) => new GhostVec(a.X * s, a.Y * s, a.Z * s);

        public static double Dot(GhostVec a, GhostVec b) => (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);

        public static GhostVec Cross(GhostVec a, GhostVec b) =>
            new GhostVec((a.Y * b.Z) - (a.Z * b.Y), (a.Z * b.X) - (a.X * b.Z), (a.X * b.Y) - (a.Y * b.X));

        public GhostVec Normalized()
        {
            var l = Length;
            return l < 1e-12 ? new GhostVec(0, 0, 0) : new GhostVec(X / l, Y / l, Z / l);
        }

        /// <summary>Составляющая, перпендикулярная оси, единичная.</summary>
        public GhostVec Orthogonalized(GhostVec axis)
        {
            var w = this - (axis * Dot(this, axis));
            return w.Normalized();
        }

        /// <summary>Поворот горизонтального вектора вокруг вертикали (коски стрелки на полу).</summary>
        internal static GhostVec RotateY(GhostVec v, double angleRad)
        {
            var c = Math.Cos(angleRad);
            var s = Math.Sin(angleRad);
            return new GhostVec((v.X * c) + (v.Z * s), 0, (-(v.X * s)) + (v.Z * c));
        }
    }
}
