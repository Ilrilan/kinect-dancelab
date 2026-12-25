// SensorHeightEditor.cs — полоса высоты сенсора экрана «Параметры сцены»: выбор ступени
// вручную по сантиметру или «по сенсору», измеренная высота, подсветка ступени и тексты
// строки высоты таблицы. Вынесено из PreGameChrome.SceneParams.cs (T111f8pgs1,
// specs/player/trial-architecture.md): тела перенесены слово в слово, данные сцены,
// перестройка полосы и поиск кнопки полосы приходят от держателя замыканиями.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>
    /// Редактор высоты сенсора экрана «Параметры сцены» (S133; specs/player/trial-pre-game.md):
    /// выбор ступени высоты по сантиметру или «по сенсору», измеренная высота, подсветка
    /// ступени и тексты строки высоты. Тела перенесены из PreGameChrome.SceneParams.cs
    /// без изменений; данные сцены и операции полосы держателя приходят замыканиями.
    /// </summary>
    internal sealed class SensorHeightEditor
    {
        private readonly Func<SceneSettings> sceneData;
        private readonly Func<double?> selectedDiagonal;
        private readonly Action buildSceneParamsBand;
        private readonly Func<string, Button?> findBandButton;

        /// <summary>Выбранная ступень высоты сенсора, м (S133); null — не выбрана или «по сенсору».</summary>
        internal double? selectedSensorHeight;

        /// <summary>Выбрана ступень «по сенсору» (S133): внесённая высота снимается.</summary>
        internal bool selectedHeightBySensor;

        /// <summary>Полоса показывает ступени высоты сенсора, а не диагонали (S133).</summary>
        internal bool sceneParamsHeightBand;

        /// <summary>Измеренная сенсором высота пола под камерой, м (S133); NaN — неизвестна.
        /// Пишет окно при калибровке ритуалом и при сохранении параметров.</summary>
        internal double measuredSensorHeightM = double.NaN;

        /// <summary>Подписи кнопок режима высоты сенсора (S133) — для проверок регрессии.</summary>
        internal readonly List<string> heightButtonTitles = new List<string>();

        /// <summary>Ячейка значения и пометки строки высоты сенсора (S133): выбор ступеней
        /// переписывает их текст до сохранения.</summary>
        internal TextBlock? sensorHeightValueText;

        internal TextBlock? sensorHeightMarkText;

        public SensorHeightEditor(Func<SceneSettings> sceneData,
            Func<double?> selectedDiagonal, Action buildSceneParamsBand,
            Func<string, Button?> findBandButton)
        {
            this.sceneData = sceneData;
            this.selectedDiagonal = selectedDiagonal;
            this.buildSceneParamsBand = buildSceneParamsBand;
            this.findBandButton = findBandButton;
        }
        /// <summary>Выбранная ступень высоты сенсора, м (S133); не выбрана — null.</summary>
        internal double? SelectedSensorHeightStep => selectedSensorHeight;
        /// <summary>Выбрана ступень «по сенсору» (S133): внесённая высота снимается.</summary>
        internal bool SelectedSensorHeightBySensor => selectedHeightBySensor;
        /// <summary>Подписи кнопок режима высоты сенсора в полосе (S133); в режиме диагонали —
        /// пусто. Для проверок регрессии.</summary>
        internal IReadOnlyList<string> HeightButtonTitles => heightButtonTitles;
        /// <summary>Полоса показывает ступени высоты сенсора (T111f4c): данные читателя
        /// шага «Параметров сцены» (Height против Diagonal).</summary>
        internal bool HeightBandOpen => sceneParamsHeightBand;
        /// <summary>Ступень высоты сенсора по сантиметру (S133): от выбранного, иначе от внесённой,
        /// иначе от измеренной по ближайшему сантиметру, иначе 1,00 м; границы 0,80-2,00 м. Выбор
        /// пишется только кнопкой «Сохранить».</summary>
        private void StepSensorHeight(int centimetres)
        {
            selectedHeightBySensor = false;
            selectedSensorHeight = SceneParamStepMath.NextSensorHeight(
                selectedSensorHeight, sceneData().SensorHeightManualM, sceneData().Floor?.SensorHeightM,
                centimetres);
            RenderSensorHeightRow();
        }
        /// <summary>Измеренная сенсором высота пола под камерой, м (S133): пишет окно
        /// (MainWindow.SceneCheck.cs) при калибровке ритуалом и при сохранении параметров;
        /// неизвестна — NaN.</summary>
        internal void SetMeasuredSensorHeight(double measuredM)
        {
            measuredSensorHeightM = measuredM;
        }
        /// <summary>Подсветка ступени «по сенсору» (S133): горит, когда выбрана она или когда
        /// внесённой высоты нет и ничего не выбрано; кнопки «± 1 см» состояния не показывают.
        /// Условие даёт SensorHeightRowTexts (T111f8sl28).</summary>
        internal void ApplyHeightHighlight()
        {
            var bySensor = findBandButton("по сенсору");
            if (bySensor != null)
            {
                TargetButtons.MarkTargetSelected(bySensor, SensorHeightRowTexts.BySensorHighlighted(
                    selectedHeightBySensor, selectedSensorHeight, sceneData().SensorHeightManualM));
            }
        }
        /// <summary>Строка высоты сенсора переписывается выбором ступеней до сохранения (S133):
        /// выбранное значение с измеренным «рядом» и пометкой «внесено руками»; «по сенсору» —
        /// измеренная величина и пометка «измерено». Тексты даёт SensorHeightRowTexts
        /// (T111f8sl28).</summary>
        private void RenderSensorHeightRow()
        {
            if (sensorHeightValueText == null || sensorHeightMarkText == null)
            {
                return;
            }

            var (value, mark) = SensorHeightRowTexts.RowTexts(selectedSensorHeight, selectedHeightBySensor,
                measuredSensorHeightM, sceneData().Floor?.SensorHeightM);
            if (value != null)
            {
                sensorHeightValueText.Text = value;
            }

            if (mark != null)
            {
                sensorHeightMarkText.Text = mark;
            }
        }
        /// <summary>Открытие полосы высоты сенсора (S133): тело бывшей локальной функции
        /// кнопки «Высота сенсора ›»; зовётся действием таблицы по цели SceneParams.Height
        /// (T111f5d2g).</summary>
        internal void OpenHeightBand()
        {
            sceneParamsHeightBand = true;
            buildSceneParamsBand();
        }
        /// <summary>Кнопка «− 1 см» полосы высоты (S133): тело бывшей локальной функции
        /// Decrease; зовётся действием таблицы по цели SceneParams.HeightDown (T111f5d2ze).</summary>
        internal void StepSensorHeightDown()
        {
            StepSensorHeight(-1);
        }
        /// <summary>Кнопка «+ 1 см» полосы высоты (S133): тело бывшей локальной функции
        /// Increase; зовётся действием таблицы по цели SceneParams.HeightUp (T111f5d2ze).</summary>
        internal void StepSensorHeightUp()
        {
            StepSensorHeight(1);
        }
        /// <summary>Кнопка «по сенсору» полосы высоты (S133): тело бывшей локальной функции
        /// BySensor; зовётся действием таблицы по цели SceneParams.HeightBySensor (T111f5d2ze).</summary>
        internal void SelectHeightBySensor()
        {
            selectedSensorHeight = null;
            selectedHeightBySensor = true;
            RenderSensorHeightRow();
            ApplyHeightHighlight();
        }
        /// <summary>Кнопка «‹ Диагональ» полосы высоты (S133): тело бывшей локальной функции
        /// BackToDiagonal; зовётся действием таблицы по цели SceneParams.DiagonalMode (T111f5d2ze).</summary>
        internal void ShowDiagonalBand()
        {
            sceneParamsHeightBand = false;
            buildSceneParamsBand();
        }
        /// <summary>Выбрана ли ступень (диагональ или высота, S117, S133): прежнее условие
        /// кнопки «Сохранить», теперь его читает узел окна перед действием таблицы:
        /// без выбора сохранять нечего (T111f5d2g).</summary>
        internal bool HasSceneParamsChoice => selectedDiagonal() != null
            || selectedSensorHeight != null || selectedHeightBySensor;
    }
}
