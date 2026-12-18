using System;

namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Экран в системе координат сенсора, метры (specs/player/trial-scene.md, Contract). Плоскость
    /// проходит через Center; нормаль (смотрит на игрока) повёрнута на YawDeg вокруг вертикали
    /// (0 — навстречу оси Z сенсора, положительный азимут — к +X) и на PitchDeg от вертикали
    /// (положительный — верх экрана ближе к игроку). Оси U (вправо для зрителя) и V (вверх) лежат
    /// в плоскости, перпендикулярны, длины эффектов дают WidthM и HeightM.
    /// </summary>
    public sealed class ScreenPlane
    {
        private const double InchesToMeters = 0.0254;

        /// <summary>Единичная ось U: вправо для зрителя.</summary>
        private readonly Vec3 _u;

        /// <summary>Единичная ось V: вверх по экрану.</summary>
        private readonly Vec3 _v;

        /// <summary>Единичная нормаль плоскости, смотрит на игрока.</summary>
        private readonly Vec3 _n;

        public ScreenPlane(Vec3 center, double yawDeg, double pitchDeg, double widthM, double heightM)
        {
            if (!IsPositive(widthM))
            {
                throw new ArgumentOutOfRangeException(nameof(widthM), widthM, "Ширина экрана должна быть конечным положительным числом.");
            }

            if (!IsPositive(heightM))
            {
                throw new ArgumentOutOfRangeException(nameof(heightM), heightM, "Высота экрана должна быть конечным положительным числом.");
            }

            Center = center;
            YawDeg = yawDeg;
            PitchDeg = pitchDeg;
            WidthM = widthM;
            HeightM = heightM;
            DiagonalIn = Math.Sqrt((widthM * widthM) + (heightM * heightM)) / InchesToMeters;

            var yaw = yawDeg * Math.PI / 180.0;
            var pitch = pitchDeg * Math.PI / 180.0;
            var sinYaw = Math.Sin(yaw);
            var cosYaw = Math.Cos(yaw);
            var sinPitch = Math.Sin(pitch);
            var cosPitch = Math.Cos(pitch);
            _u = new Vec3(cosYaw, 0.0, -sinYaw);
            _v = new Vec3(sinYaw * sinPitch, cosPitch, cosYaw * sinPitch);
            _n = Vec3.Cross(_u, _v);
        }

        public Vec3 Center { get; }

        /// <summary>Куда смотрит экран (нормаль), азимут в градусах; 0: навстречу оси Z сенсора (на игрока).</summary>
        public double YawDeg { get; }

        /// <summary>Наклон экрана от вертикали в градусах; положительный: верх ближе к игроку.</summary>
        public double PitchDeg { get; }

        public double WidthM { get; }

        public double HeightM { get; }

        /// <summary>Диагональ в дюймах, считается из ширины и высоты.</summary>
        public double DiagonalIn { get; }

        /// <summary>Точка экрана: u — 0 левый край, 1 правый край (с точки зрения зрителя); v — 0 низ, 1 верх.</summary>
        public Vec3 Point(double u, double v)
        {
            return Center + (_u * ((u - 0.5) * WidthM)) + (_v * ((v - 0.5) * HeightM));
        }

        /// <summary>
        /// Точка луча на плоскости экрана в координатах (u, v); null: луч идёт от экрана или параллелен
        /// ему (произведение направления на нормаль не отрицательно).
        /// </summary>
        public (double U, double V)? Intersect(Vec3 origin, Vec3 direction)
        {
            var directionOnNormal = Vec3.Dot(direction, _n);
            if (directionOnNormal >= 0.0)
            {
                return null;
            }

            var t = Vec3.Dot(Center - origin, _n) / directionOnNormal;
            var onPlane = origin + (direction * t);
            var fromCenter = onPlane - Center;
            var u = (Vec3.Dot(fromCenter, _u) / WidthM) + 0.5;
            var v = (Vec3.Dot(fromCenter, _v) / HeightM) + 0.5;
            return (u, v);
        }

        /// <summary>Единичная нормаль плоскости, смотрит на игрока; для решателя и тестов.</summary>
        internal Vec3 Normal => _n;

        private static bool IsPositive(double value) =>
            !double.IsNaN(value) && !double.IsInfinity(value) && value > 0.0;
    }
}
