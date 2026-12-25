// SceneParamsKnown.cs — признак того, что у сцены есть хоть одно измеренное или внесённое
// значение (S117, T109t1): пустое состояние хранилища таблицы не имеет. Вынесено из
// PreGameChrome.SceneParams.cs без изменения поведения (T111f8sl28, правило о размерах файлов).

using System;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Есть ли у сцены хоть одно измеренное или внесённое значение (S117, T109t1):
    /// пустое состояние хранилища таблицы не имеет. Вынесено из PreGameChrome.SceneParams.cs
    /// без изменения поведения (T111f8sl28).</summary>
    internal static class SceneParamsKnown
    {
        /// <summary>Данные сцены есть: экран, пол, внесённая высота сенсора, точка игрока,
        /// направление игрока, ошибка проверки или даты калибровки и проверки.</summary>
        internal static bool HasData(SceneSettings scene)
        {
            return scene.Screen != null
                || scene.Floor != null
                || scene.SensorHeightManualM != null
                || scene.PlayerStart != null
                || !double.IsNaN(scene.FacingDeg)
                || !double.IsNaN(scene.CheckErrorM)
                || scene.CalibratedUtc != null
                || scene.CheckedUtc != null;
        }
    }
}
