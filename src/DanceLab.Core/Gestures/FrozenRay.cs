using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    // Вынесено из RaySmoother.cs слово в слово (T111f8sa8, правило размеров файлов).

    /// <summary>Выданное заморозкой направление и начало луча на одном кадре.</summary>
    public readonly struct FrozenRay
    {
        public FrozenRay(double azimuthDeg, double elevationDeg, Vec3 origin)
        {
            AzimuthDeg = azimuthDeg;
            ElevationDeg = elevationDeg;
            Origin = origin;
        }

        /// <summary>Выданное направление: азимут, градусы.</summary>
        public double AzimuthDeg { get; }

        /// <summary>Выданное направление: угол над горизонтом, градусы.</summary>
        public double ElevationDeg { get; }

        /// <summary>Выданное начало луча (точка глаз), метры.</summary>
        public Vec3 Origin { get; }
    }
}
