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

        /// <summary>
        /// Параллельный сдвиг пола кадра по внесённой рулеткой высоте сенсора (S133): координата Y
        /// пола (м; пол ниже камеры, поэтому отрицательна) меняется на разницу измеренной и
        /// внесённой высот, наклон не меняется; выше и ниже сенсора пол считается как теперь.
        /// measuredHeightM — высота пола сенсора прямо под камерой (положительная);
        /// manualHeightM — внесённая рулеткой; внесённой нет — пол без изменений.
        /// </summary>
        public static double ShiftForManualHeight(double floorYm, double measuredHeightM, double? manualHeightM)
        {
            return manualHeightM.HasValue ? floorYm + (measuredHeightM - manualHeightM.Value) : floorYm;
        }

        /// <summary>
        /// Пол сцены по внесённой высоте (S133): высота — внесённая, тангаж и крен — от
        /// измеренного пола; внесённой нет — пол без изменений.
        /// </summary>
        public static FloorInfo WithManualHeight(FloorInfo measuredFloor, double? manualHeightM)
        {
            if (measuredFloor == null)
            {
                throw new ArgumentNullException(nameof(measuredFloor));
            }

            return manualHeightM.HasValue
                ? new FloorInfo(manualHeightM.Value, measuredFloor.PitchDeg, measuredFloor.RollDeg)
                : measuredFloor;
        }
    }
}
