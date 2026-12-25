// Features/SceneRitualCalibration.cs — чистый расчёт калибровки сцены по кадру (T111f8sl20):
// вынесен из SceneCheckFeature.CalibrateSceneFromRitual слово в слово; входы — значения,
// выход — новая сцена, измеренная высота сенсора и признак изменения. Показ вида и запись
// в файл остаются в фиче (SceneCheckFeature.CalibrateSceneFromRitual).
using System;
using DanceLab.Capture;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Расчёт калибровки сцены из стойки ритуала и плоскости пола кадра (S111, T109s):
    /// направление корпуса и точка игрока из стойки, пол — из плоскости пола сенсора в кадре,
    /// если она есть; вырожденная плоскость высоту и наклоны не меняет.</summary>
    internal static class SceneRitualCalibration
    {
        /// <summary>Итог расчёта: обновлённая сцена, измеренная высота сенсора (NaN — плоскости
        /// пола не было или она вырождена) и признак изменения сцены.</summary>
        internal static (SceneSettings Scene, double MeasuredSensorHeightM, bool Changed) Apply(
            SceneSettings scene, double facingRad, DanceLab.Core.Scene.Vec3? rootPos, SceneInfo? frameScene)
        {
            var updated = scene;
            var changed = false;
            if (!double.IsNaN(facingRad) && rootPos is { } start)
            {
                updated = updated.WithFacing(facingRad * 180.0 / Math.PI, start);
                changed = true;
            }

            var plane = frameScene?.FloorPlane;
            var measured = double.NaN;
            if (plane is { Length: 4 })
            {
                try
                {
                    var measuredFloor = DanceLab.Core.Scene.FloorGeometry.FromPlane(plane[0], plane[1], plane[2], plane[3]);
                    measured = measuredFloor.SensorHeightM; // измеренная для «рядом» на параметрах (S133)
                    // внесённая высота есть — высота пола сцены равна внесённой, наклон и крен от сенсора (S133)
                    updated = updated.WithFloor(DanceLab.Core.Scene.FloorGeometry.WithManualHeight(measuredFloor, scene.SensorHeightManualM));
                    changed = true;
                }
                catch (ArgumentException)
                {
                    // вырожденная плоскость пола: высоту и наклоны не пишем
                }
            }

            return (updated, measured, changed);
        }
    }
}
