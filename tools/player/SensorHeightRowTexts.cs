// SensorHeightRowTexts.cs — тексты строки высоты сенсора в таблице «Параметров сцены»
// («внесено руками»/«измерено») и признак подсветки ступени «по сенсору». Вынесено из
// PreGameChrome.SceneParams.cs без изменения поведения (T111f8sl28, правило о размерах файлов).

using System;

namespace DanceLab.Player
{
    /// <summary>Тексты строки высоты сенсора (S133): выбранное значение с измеренным «рядом»
    /// и пометкой «внесено руками»; «по сенсору» — измеренная величина и пометка «измерено».
    /// Вынесено из PreGameChrome.SceneParams.cs без изменения поведения (T111f8sl28).</summary>
    internal static class SensorHeightRowTexts
    {
        /// <summary>Тексты ячейки значения и пометки строки высоты сенсора (S133): выбор
        /// ступеней переписывает их до сохранения; ничего не выбрано — пустые тексты:
        /// строка не переписывается.</summary>
        internal static (string? Value, string? Mark) RowTexts(
            double? selected, bool bySensor, double measuredM, double? floorSensorM)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var measuredNote = double.IsNaN(measuredM)
                ? string.Empty
                : " (сенсор " + measuredM.ToString("0.00", inv) + " м)";
            if (selected is { } chosen)
            {
                return (chosen.ToString("0.00", inv) + " м" + measuredNote, "внесено руками");
            }

            if (bySensor)
            {
                return (!double.IsNaN(measuredM)
                    ? measuredM.ToString("0.00", inv) + " м"
                    : floorSensorM is { } floorM
                        ? floorM.ToString("0.00", inv) + " м"
                        : "—", "измерено");
            }

            return (null, null);
        }
        /// <summary>Подсветка ступени «по сенсору» (S133): горит, когда выбрана она или когда
        /// внесённой высоты нет и ничего не выбрано; кнопки «± 1 см» состояния не показывают.</summary>
        internal static bool BySensorHighlighted(bool bySensor, double? selected, double? manualM)
        {
            return bySensor || (selected == null && manualM == null);
        }
    }
}
