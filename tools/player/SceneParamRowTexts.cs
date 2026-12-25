// SceneParamRowTexts.cs — тексты строк таблицы «Параметров сцены»: имя, значение и пометка
// («измерено»/«внесено») по данным сцены, формат точки в метрах. Вынесено из
// PreGameChrome.SceneParams.cs без изменения поведения (T111f8sl22, правило о размерах файлов).

using System;
using System.Collections.Generic;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Тексты строк таблицы параметров (S117): диагональ внесена, остальные величины
    /// измерены игрой; чего нет — прочерк. Вынесено из PreGameChrome.SceneParams.cs без
    /// изменения поведения (T111f8sl22).</summary>
    internal static class SceneParamRowTexts
    {
        /// <summary>Строки таблицы параметров (S117): диагональ внесена, остальные величины
        /// измерены игрой; чего нет — прочерк.</summary>
        internal static List<(string Name, string Value, string Mark)> Build(
            SceneSettings sceneData, double measuredSensorHeightM, string sensorHeightRowName)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var rows = new List<(string Name, string Value, string Mark)>();
            void Add(string name, string value, string mark)
            {
                rows.Add((name, value, mark));
            }

            Add("Диагональ", sceneData.DiagonalIn.ToString("0.#", inv) + "″", "внесено");
            if (sceneData.Screen is { } screen)
            {
                Add("Центр экрана", PointM(screen.Center), "измерено");
                Add("Азимут экрана", screen.YawDeg.ToString("0", inv) + "°", "измерено");
                Add("Наклон экрана", screen.PitchDeg.ToString("0", inv) + "°", "измерено");
                Add("Ширина экрана", screen.WidthM.ToString("0.00", inv) + " м", "измерено");
                Add("Высота экрана", screen.HeightM.ToString("0.00", inv) + " м", "измерено");
            }
            else
            {
                Add("Центр экрана", "—", "—");
                Add("Азимут экрана", "—", "—");
                Add("Наклон экрана", "—", "—");
                Add("Ширина экрана", "—", "—");
                Add("Высота экрана", "—", "—");
            }

            if (sceneData.Floor is { } floor)
            {
                // «Высота сенсора от пола» (S133): внесённая рулеткой величина с измеренной
                // сенсором «рядом» и пометкой «внесено руками»; без внесённой — измеренная
                if (sceneData.SensorHeightManualM is { } manual)
                {
                    Add(sensorHeightRowName, manual.ToString("0.00", inv) + " м"
                        + (double.IsNaN(measuredSensorHeightM)
                            ? string.Empty
                            : " (сенсор " + measuredSensorHeightM.ToString("0.00", inv) + " м)"),
                        "внесено руками");
                }
                else
                {
                    Add(sensorHeightRowName, floor.SensorHeightM.ToString("0.00", inv) + " м", "измерено");
                }

                Add("Наклон сенсора", "тангаж " + floor.PitchDeg.ToString("0", inv) + "°, крен "
                    + floor.RollDeg.ToString("0", inv) + "°", "измерено");
            }
            else if (sceneData.SensorHeightManualM is { } manualWithoutFloor)
            {
                // высота внесена, а пола сенсор не давал: внесённая величина без «рядом» (S133)
                Add(sensorHeightRowName, manualWithoutFloor.ToString("0.00", inv) + " м", "внесено руками");
                Add("Наклон сенсора", "—", "—");
            }
            else
            {
                Add(sensorHeightRowName, "—", "—");
                Add("Наклон сенсора", "—", "—");
            }

            if (sceneData.Screen is { } setupScreen && sceneData.PlayerStart is { } ritualPoint)
            {
                // расстояние от игрока до экрана из точки ритуала (S117, T109t2): перпендикуляр
                // из точки игрока на плоскость экрана; нормаль считается как в ScreenPlane
                var yaw = setupScreen.YawDeg * Math.PI / 180.0;
                var pitch = setupScreen.PitchDeg * Math.PI / 180.0;
                var axisU = new DanceLab.Core.Scene.Vec3(Math.Cos(yaw), 0.0, -Math.Sin(yaw));
                var axisV = new DanceLab.Core.Scene.Vec3(Math.Sin(yaw) * Math.Sin(pitch), Math.Cos(pitch), Math.Cos(yaw) * Math.Sin(pitch));
                var normal = DanceLab.Core.Scene.Vec3.Cross(axisU, axisV);
                var distance = Math.Abs(DanceLab.Core.Scene.Vec3.Dot(setupScreen.Center - ritualPoint, normal));
                // «Дистанция до экрана»: от игрока до экрана перпендикуляром (S117; сокращено 19.12.2026, T109t5b)
                Add("Дистанция до экрана", distance.ToString("0.00", inv) + " м", "измерено");
            }
            else
            {
                Add("Дистанция до экрана", "—", "—");
            }

            Add("Средняя ошибка проверки", double.IsNaN(sceneData.CheckErrorM)
                ? "—" : (sceneData.CheckErrorM * 100.0).ToString("0.0", inv) + " см",
                double.IsNaN(sceneData.CheckErrorM) ? "—" : "измерено");
            Add("Направление игрока", double.IsNaN(sceneData.FacingDeg)
                ? "—" : sceneData.FacingDeg.ToString("0", inv) + "°",
                double.IsNaN(sceneData.FacingDeg) ? "—" : "измерено");
            Add("Точка игрока", sceneData.PlayerStart is { } start ? PointM(start) : "—",
                sceneData.PlayerStart == null ? "—" : "измерено");
            Add("Дата калибровки", sceneData.CalibratedUtc is { } calibrated
                ? calibrated.ToLocalTime().ToString("dd.MM.yyyy HH:mm", inv) : "—",
                sceneData.CalibratedUtc == null ? "—" : "измерено");
            Add("Дата проверки", sceneData.CheckedUtc is { } checkedUtc
                ? checkedUtc.ToLocalTime().ToString("dd.MM.yyyy HH:mm", inv) : "—",
                sceneData.CheckedUtc == null ? "—" : "измерено");
            return rows;
        }
        /// <summary>Точка в метрах для таблицы параметров: «(0.00; 0.95; 0.00) м».</summary>
        internal static string PointM(DanceLab.Core.Scene.Vec3 point)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            return "(" + point.X.ToString("0.00", inv) + "; "
                + point.Y.ToString("0.00", inv) + "; "
                + point.Z.ToString("0.00", inv) + ") м";
        }
    }
}
