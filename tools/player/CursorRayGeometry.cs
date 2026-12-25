using System;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Геометрия лучей для метрик курсора (T111f8sd3, дробление CursorMetrics.cs
    /// по правилу размеров файлов): азимут и угол места луча плечо → запястье так, как их
    /// считает трекер, угол между направлениями двух лучей, приведение угла к интервалу
    /// (−180, 180]. Чистые функции, формулы прежние.</summary>
    internal static class CursorRayGeometry
    {
        /// <summary>Азимут луча плечо → запястье в градусах, как его считает трекер:
        /// Atan2(vX, −vZ); нулевой луч — NaN.</summary>
        internal static double AzimuthDeg(Vec3 origin, Vec3 tip)
        {
            var v = tip - origin;
            return v.Length < 1e-9
                ? double.NaN
                : Math.Atan2(v.X, -v.Z) * 180.0 / Math.PI;
        }

        /// <summary>Угол луча плечо → запястье над горизонтом в градусах, как его считает
        /// трекер: Atan2(vY, горизонтальная длина); нулевой луч — NaN (как у азимута).</summary>
        internal static double ElevationDeg(Vec3 origin, Vec3 tip)
        {
            var v = tip - origin;
            return v.Length < 1e-9
                ? double.NaN
                : Math.Atan2(v.Y, Math.Sqrt((v.X * v.X) + (v.Z * v.Z))) * 180.0 / Math.PI;
        }

        /// <summary>Угол между направлениями двух лучей в градусах; нулевой луч — NaN.</summary>
        internal static double AngleBetweenDeg(Vec3 originA, Vec3 tipA, Vec3 originB, Vec3 tipB)
        {
            var a = (tipA - originA).Normalized();
            var b = (tipB - originB).Normalized();
            if (a.Length < 0.5 || b.Length < 0.5)
            {
                return double.NaN; // Normalized нулевого луча — нулевой вектор
            }

            var dot = Vec3.Dot(a, b);
            return Math.Acos(Math.Max(-1.0, Math.Min(1.0, dot))) * 180.0 / Math.PI;
        }

        /// <summary>Угол, приведённый к интервалу (−180, 180].</summary>
        internal static double WrapDegrees(double deg)
        {
            var wrapped = deg - (360.0 * Math.Floor((deg + 180.0) / 360.0));
            return wrapped > 180.0 ? wrapped - 360.0 : wrapped;
        }
    }
}
