using System;

namespace DanceLab.Core.Scene
{
    /// <summary>Расчёт пола из плоскости Kinect (specs/player/trial-scene.md, Contract).</summary>
    public static class FloorGeometry
    {
        /// <summary>
        /// Плоскость пола Kinect a·x + b·y + c·z + d = 0 в системе координат сенсора.
        /// Высота сенсора над полом |d| / √(a² + b² + c²); нормаль (a, b, c) с неположительной b
        /// переворачивается знаками; тангаж — угол нормали вокруг X, крен — вокруг Z (правило правой
        /// руки), в градусах.
        /// </summary>
        public static FloorInfo FromPlane(double a, double b, double c, double d)
        {
            var norm = Math.Sqrt((a * a) + (b * b) + (c * c));
            if (norm < 1e-12)
            {
                throw new ArgumentException("Плоскость пола вырождена: нулевая нормаль.", nameof(a));
            }

            var height = Math.Abs(d) / norm;
            var nx = b > 0 ? a : -a;
            var ny = b > 0 ? b : -b;
            var nz = b > 0 ? c : -c;
            var pitchDeg = ToDeg(Math.Atan2(nz, ny));
            var rollDeg = ToDeg(Math.Atan2(-nx, ny));
            return new FloorInfo(height, pitchDeg, rollDeg);
        }

        private static double ToDeg(double radians) => radians * 180.0 / Math.PI;
    }
}
