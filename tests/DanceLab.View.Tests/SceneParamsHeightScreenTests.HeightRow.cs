// Группа «HeightRow» файла SceneParamsHeightScreenTests.cs (разборка T111f8u19):
// строка «Высота сенсора от пола» таблицы «Параметры сцены».

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Экран «Параметры сцены», строка «Высота сенсора от пола» (specs/player/trial-scene-height.md,
    /// S133, раздел Contract «Тесты»): без окна, в потоке STA (как LayoutFitsTests). Строка
    /// показывает внесённую и измеренную величины и отметку; ступени по сантиметру от 0,80 до
    /// 2,00 м в режиме полосы «Высота сенсора ›» и ступень «по сенсору»; выбор пишется только
    /// «Сохранить»: кнопка подаёт команду таблицы SceneParams.Save, без выбранной ступени
    /// действие ничего не делает (T111f5d2g).
    /// </summary>
    public partial class SceneParamsHeightScreenTests
    {
        /// <summary>Строка «Высота сенсора от пола» показывает внесённую величину, измеренную
        /// «рядом» и отметку «внесено руками» (S133).</summary>
        [Fact]
        public void HeightRow_ShowsManualWithMeasuredAsideAndManualMark()
        {
            var shot = Build(chrome =>
            {
                chrome.SetMeasuredSensorHeight(1.067);
                chrome.SetScene(MeasuredScene().WithSensorHeightManual(1.13));
                chrome.Show(PreGameScreen.SceneParams);
            });

            Assert.Equal("1.13 м (сенсор 1.07 м)", HeightRow(shot.TableTexts).Value);
            Assert.Equal("внесено руками", HeightRow(shot.TableTexts).Mark);
            Assert.Contains("Высота сенсора от пола 1.13 м (сенсор 1.07 м) внесено руками", shot.ParamsText);
        }

        /// <summary>Без внесённой высоты строка показывает измеренную величину с отметкой
        /// «измерено» (S133).</summary>
        [Fact]
        public void HeightRow_WithoutManual_ShowsMeasuredAndMeasuredMark()
        {
            var shot = Build(chrome =>
            {
                chrome.SetMeasuredSensorHeight(1.067);
                chrome.SetScene(MeasuredScene());
                chrome.Show(PreGameScreen.SceneParams);
            });

            Assert.Equal("1.07 м", HeightRow(shot.TableTexts).Value);
            Assert.Equal("измерено", HeightRow(shot.TableTexts).Mark);
            Assert.DoesNotContain("внесено руками", shot.TableTexts);
        }
    }
}
