// Features/SceneParamsCalc.cs — чистые расчёты параметров сцены (T111f8sl20): вынесены из
// SceneCheckFeature слово в слово. DemoSceneParams — известная сцена для снимка экрана;
// Apply — применение выбранных ступеней диагонали и высоты сенсора. Запись сцены идёт
// пошагово через обратный вызов write: число записей host.Scene остаётся прежним, его
// закрепляют тесты (SceneCheckFeatureTests.ApplyParams, факты 9 и 10).
using System;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Расчёты «Параметров сцены» (S117, T109t1; S133): демо-образец сцены для снимка
    /// и применение выбранного к сцене; ничего не выбрано — сцена не меняется.</summary>
    internal static class SceneParamsCalc
    {
        /// <summary>Известная сцена для снимка «Параметров сцены» (scene S119, T109t1):
        /// демо-экран 65 дюймов из GestureDemo.Scene, пол 1,2 метра, ритуал дал направление 0 и
        /// точку (0; 0,95; −1,25), проверка 0,05 метра. Точка игрока между сенсором (0,0,0)
        /// и экраном (0; 1,2; −2,5), а не в вершине сенсора (ux-scene, замечание 6, T112z-e3-b:
        /// маркер и подпись «Сенсор» читаются у своего маркера, не в ногах фигуры).</summary>
        internal static SceneSettings Demo(IClock? clock = null)
        {
            var utc = (clock ?? SystemClock.Instance).UtcNow;
            return SceneSettings.Empty
                .WithScreen(GestureDemo.Scene, utc)
                .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
                .WithFacing(0.0, new DanceLab.Core.Scene.Vec3(0.0, 0.95, -1.25))
                .WithCheck(0.05, utc);
        }

        /// <summary>Применение «Сохранить» на параметрах сцены (S117, T109t1; S133): выбранная
        /// ступень диагонали и/или выбранная высота сенсора пишутся в сцену пошагово (write);
        /// ничего не выбрано — записи нет. Внесённая высота становится высотой пола сцены
        /// (наклон и крен от сенсора); «по сенсору» возвращает полу измеренную высоту под
        /// камерой. Возвращает измеренную высоту для показа «рядом»: null — ветка высоты
        /// не шла и показа нет; иначе значение подаётся виду даже если измерения нет (NaN).</summary>
        internal static (double? ShownMeasuredHeightM, bool Changed) Apply(SceneSettings scene,
            double? diagonalStep, double? sensorHeightStep, bool sensorHeightBySensor,
            double measuredFloorHeightM, Action<SceneSettings> write)
        {
            var updated = scene;
            var changed = false;
            double? shown = null;
            if (diagonalStep is { } diagonal)
            {
                write(updated = updated.WithDiagonal(diagonal));
                changed = true;
            }

            if (sensorHeightStep.HasValue || sensorHeightBySensor)
            {
                var manual = sensorHeightStep;
                var measuredFloor = updated.Floor;
                write(updated = updated.WithSensorHeightManual(manual));
                if (measuredFloor is { } floor)
                {
                    write(updated = updated.WithFloor(DanceLab.Core.Scene.FloorGeometry.WithManualHeight(floor, manual)));
                    if (!manual.HasValue && !double.IsNaN(measuredFloorHeightM))
                    {
                        // «по сенсору»: полу возвращается измеренная высота, наклон и крен прежние
                        write(updated = updated.WithFloor(new FloorInfo(measuredFloorHeightM, floor.PitchDeg, floor.RollDeg)));
                    }
                }

                shown = measuredFloorHeightM;
                changed = true;
            }

            return (shown, changed);
        }
    }
}
