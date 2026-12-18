using System;

namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Трёхмерный вектор в системе координат сенсора, метры (specs/player/trial-scene.md, Contract):
    /// ось Y вверх, ось Z растёт от сенсора к игроку, ось X вправо от сенсора.
    /// </summary>
    public readonly record struct Vec3(double X, double Y, double Z)
    {
        /// <summary>Длина вектора.</summary>
        public double Length => Math.Sqrt((X * X) + (Y * Y) + (Z * Z));

        public static Vec3 operator +(Vec3 a, Vec3 b) => new Vec3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

        public static Vec3 operator -(Vec3 a, Vec3 b) => new Vec3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

        public static Vec3 operator -(Vec3 a) => new Vec3(-a.X, -a.Y, -a.Z);

        public static Vec3 operator *(Vec3 a, double s) => new Vec3(a.X * s, a.Y * s, a.Z * s);

        public static Vec3 operator *(double s, Vec3 a) => a * s;

        /// <summary>Скалярное произведение.</summary>
        public static double Dot(Vec3 a, Vec3 b) => (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);

        /// <summary>Векторное произведение.</summary>
        public static Vec3 Cross(Vec3 a, Vec3 b) =>
            new Vec3((a.Y * b.Z) - (a.Z * b.Y), (a.Z * b.X) - (a.X * b.Z), (a.X * b.Y) - (a.Y * b.X));

        /// <summary>Единичный вектор того же направления; нулевой (короче 1e-12) даёт нулевой.</summary>
        public Vec3 Normalized()
        {
            var length = Length;
            return length < 1e-12 ? new Vec3(0, 0, 0) : new Vec3(X / length, Y / length, Z / length);
        }
    }
}
