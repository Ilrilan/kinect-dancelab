using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    // Вынесено из RaySmoother.cs слово в слово (T111f8sa8, правило размеров файлов).

    /// <summary>Признак остановки и точка остановки на одном кадре.</summary>
    public readonly struct StillDetection
    {
        public StillDetection(
            bool still, double anchorAzimuthDeg, double anchorElevationDeg, Vec3 anchorOrigin, double anchorLengthM)
        {
            Still = still;
            AnchorAzimuthDeg = anchorAzimuthDeg;
            AnchorElevationDeg = anchorElevationDeg;
            AnchorOrigin = anchorOrigin;
            AnchorLengthM = anchorLengthM;
        }

        /// <summary>Луч остановлен: скорость сглаженного направления ниже порога дольше holdSec.</summary>
        public bool Still { get; }

        /// <summary>Точка остановки: азимут (среднее по кадрам остановки), градусы.</summary>
        public double AnchorAzimuthDeg { get; }

        /// <summary>Точка остановки: угол над горизонтом (среднее по кадрам остановки), градусы.</summary>
        public double AnchorElevationDeg { get; }

        /// <summary>Точка остановки: начало луча (текущее сглаженное значение кадра), метры.</summary>
        public Vec3 AnchorOrigin { get; }

        /// <summary>Точка остановки: длина луча (текущее сглаженное значение кадра), метры.</summary>
        public double AnchorLengthM { get; }
    }
}
