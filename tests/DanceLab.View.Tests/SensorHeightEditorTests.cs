// T111f8pgs1: безоконные проверки SensorHeightEditor (высота сенсора «Параметров сцены»,
// specs/player/trial-pre-game.md, S133): выбор ступени вручную и «по сенсору», границы
// ступеней, тексты строки высоты при измеренной величине, флаг полосы высоты и условие
// «Сохранить». Поток STA (StaRunner) там, где создаются TextBlock, окно не создаётся.

using System;
using System.Windows.Controls;
using DanceLab.Core.Scene;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>SensorHeightEditor (T111f8pgs1): выбор высоты, границы, строка высоты,
    /// флаг полосы и условие выбора ступени.</summary>
    public class SensorHeightEditorTests
    {
        /// <summary>Редактор на пустой сцене (нет ни внесённой, ни измеренной высоты);
        /// перестройку полосы держателя считает счётчиком.</summary>
        private static (SensorHeightEditor Editor, Func<int> Builds) NewEditor(Func<double?>? diagonal = null)
        {
            var builds = 0;
            var editor = new SensorHeightEditor(
                () => SceneSettings.Empty,
                diagonal ?? (() => null),
                () => builds++,
                title => null);
            return (editor, () => builds);
        }

        /// <summary>(а) Ручной выбор: «+ 1 см» от пустого состояния даёт 1,01 м, режим «по
        /// сенсору» снят, «Сохранить» есть что писать.</summary>
        [Fact]
        public void StepUp_FromEmpty_ChoosesManualStep()
        {
            var (editor, _) = NewEditor();
            editor.StepSensorHeightUp();
            Assert.Equal(1.01, editor.SelectedSensorHeightStep);
            Assert.False(editor.SelectedSensorHeightBySensor);
            Assert.True(editor.HasSceneParamsChoice);
        }

        /// <summary>(б) «По сенсору»: снимает внесённую ступень; ручной шаг возвращает
        /// ручной режим.</summary>
        [Fact]
        public void SelectBySensor_OverridesManualChoice()
        {
            var (editor, _) = NewEditor();
            editor.StepSensorHeightUp();
            editor.SelectHeightBySensor();
            Assert.Null(editor.SelectedSensorHeightStep);
            Assert.True(editor.SelectedSensorHeightBySensor);
            editor.StepSensorHeightDown();
            Assert.False(editor.SelectedSensorHeightBySensor);
            Assert.NotNull(editor.SelectedSensorHeightStep);
        }

        /// <summary>(в) Границы: многократные «+ 1 см» упираются в 2,00 м, «− 1 см» —
        /// в 0,80 м (S133).</summary>
        [Fact]
        public void Steps_NeverLeaveBounds()
        {
            var (editor, _) = NewEditor();
            for (var i = 0; i < 150; i++)
            {
                editor.StepSensorHeightUp();
            }

            Assert.Equal(2.00, editor.SelectedSensorHeightStep);
            for (var i = 0; i < 150; i++)
            {
                editor.StepSensorHeightDown();
            }

            Assert.Equal(0.80, editor.SelectedSensorHeightStep);
        }

        /// <summary>(г) Измеренная высота меняет строку: «по сенсору» пишет измеренную
        /// величину с пометкой «измерено»; без измерения — прочерк.</summary>
        [Fact]
        public void MeasuredHeight_RewritesSensorRowTexts()
        {
            StaRunner.Run(() =>
            {
                var (editor, _) = NewEditor();
                editor.sensorHeightValueText = new TextBlock();
                editor.sensorHeightMarkText = new TextBlock();
                editor.SetMeasuredSensorHeight(1.05);
                editor.SelectHeightBySensor();
                Assert.Equal("1.05 м", editor.sensorHeightValueText.Text);
                Assert.Equal("измерено", editor.sensorHeightMarkText.Text);

                var (empty, _) = NewEditor();
                empty.sensorHeightValueText = new TextBlock();
                empty.sensorHeightMarkText = new TextBlock();
                empty.SelectHeightBySensor();
                Assert.Equal("—", empty.sensorHeightValueText.Text);
            });
        }

        /// <summary>(д) Открытие и закрытие полосы высоты ставят и снимают флаг и каждый
        /// раз перестраивают полосу держателя.</summary>
        [Fact]
        public void OpenAndCloseBand_TogglesFlagAndRebuilds()
        {
            var (editor, builds) = NewEditor();
            editor.OpenHeightBand();
            Assert.True(editor.HeightBandOpen);
            Assert.Equal(1, builds());
            editor.ShowDiagonalBand();
            Assert.False(editor.HeightBandOpen);
            Assert.Equal(2, builds());
        }

        /// <summary>(е) «Сохранить» нечего писать, пока не выбраны диагональ или высота:
        /// без выбора условия ложно, ступень диагонали делает его истинным.</summary>
        [Fact]
        public void HasChoice_FalseUntilDiagonalOrHeightChosen()
        {
            var (editor, _) = NewEditor();
            Assert.False(editor.HasSceneParamsChoice);
            editor.StepSensorHeightUp();
            Assert.True(editor.HasSceneParamsChoice);

            var (withDiagonal, _) = NewEditor(diagonal: () => 0.50);
            Assert.True(withDiagonal.HasSceneParamsChoice);
            Assert.False(withDiagonal.SelectedSensorHeightBySensor);
        }
    }
}
