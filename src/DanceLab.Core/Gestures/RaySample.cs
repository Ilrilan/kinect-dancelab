using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    // Вынесено из RaySmoother.cs слово в слово (T111f8sa8, правило размеров файлов).

    /// <summary>Отфильтрованные значения луча наведения на одном кадре.</summary>
    public readonly struct RaySample
    {
        public RaySample(double azimuthDeg, double elevationDeg, Vec3 origin, double lengthM)
        {
            AzimuthDeg = azimuthDeg;
            ElevationDeg = elevationDeg;
            Origin = origin;
            LengthM = lengthM;
        }

        /// <summary>Азимут луча, градусы (развёрнутый, без скачка через 180).</summary>
        public double AzimuthDeg { get; }

        /// <summary>Угол луча над горизонтом, градусы.</summary>
        public double ElevationDeg { get; }

        /// <summary>Отфильтрованное начало луча (точка глаз), система сенсора, метры.</summary>
        public Vec3 Origin { get; }

        /// <summary>Отфильтрованная длина луча (начало → кончик кисти), метры.</summary>
        public double LengthM { get; }
    }
}
