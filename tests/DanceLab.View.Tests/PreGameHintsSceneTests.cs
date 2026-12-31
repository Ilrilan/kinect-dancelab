// PreGameHintsSceneTests.cs — проверки настройки сцены из первого контура T112z-e3-b-b
// (ревью T112z-e3-b, п. 4): порядок «результат над инструкцией» на шаге низкой точности,
// скрытие точки показа и контура кольца на вопросе «настроить сцену?» без сцены.
// Выделено из PreGameHintsTests.cs (T112z-e3-b-c: предел 200 строк кода на файл).
// Без окна, как в LayoutFitsTests: BuildScreen в потоке STA, тексты
// и видимости снимаются внутри него.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsScreen;
using static DanceLab.View.Tests.LayoutFitsProfilesData;

namespace DanceLab.View.Tests
{
    /// <summary>Шаги экранов настройки сцены (ревью T112z-e3-b, п. 4).</summary>
    public class PreGameHintsSceneTests
    {
        /// <summary>Точка показа на вопросе без сцены (ux-scene, замечание 4, T112z-e3-b):
        /// подсвеченная точка и контур кольца скрыты; при настроенной сцене видны, как прежде
        /// (ревью T112z-e3-b, п. 4c).</summary>
        [Fact]
        public void SceneCheckWithoutScene_HidesPointAndRing()
        {
            var pointNoScene = Visibility.Visible;
            var ringNoScene = Visibility.Visible;
            var pointWithScene = Visibility.Hidden;
            var ringWithScene = Visibility.Hidden;
            BuildScreen(chrome =>
            {
                chrome.Show(PreGameScreen.SceneCheck);
                chrome.SetSceneCheckNoScreen(); // сцены нет: вопрос «настроить сцену?»
                pointNoScene = chrome.SceneCheckPointVisibility;
                ringNoScene = chrome.SceneCheckRingTrackVisibility;
                chrome.SetSceneCheckNoScreen(false); // экран сцены настроен
                pointWithScene = chrome.SceneCheckPointVisibility;
                ringWithScene = chrome.SceneCheckRingTrackVisibility;
            });

            Assert.Equal(Visibility.Hidden, pointNoScene);
            Assert.Equal(Visibility.Hidden, ringNoScene);
            Assert.Equal(Visibility.Visible, pointWithScene);
            Assert.Equal(Visibility.Visible, ringWithScene);
        }

        /// <summary>Порядок текстов шага низкой точности (ux-scene, замечание 1, T112z-e3-b):
        /// результат стоит над инструкцией «Точность низка» — инструкция последняя в колонке,
        /// результат прямо над ней, в том числе после возврата из шага показов
        /// (ревью T112z-e3-b, п. 4b; снимок scene-setup-low, T112z-e3-b-b).</summary>
        [Fact]
        public void SceneSetupAccuracyLow_ResultAboveInstructions()
        {
            var lowIsLast = false;
            string? resultAbove = null;
            BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupResult("Принято");
                chrome.SetSceneSetupStep(SceneSetupStep.Points); // шаг показов: тексты уходят в полосу
                chrome.SetSceneSetupStep(SceneSetupStep.AccuracyLow); // возврат: прежний порядок
                var texts = chrome.SceneSetupScreenView.Texts.Children;
                lowIsLast = ReferenceEquals(chrome.SceneSetupScreenView.LowInstructions, texts[texts.Count - 1]);
                resultAbove = (texts[texts.Count - 2] as TextBlock)?.Text;
            });

            Assert.True(lowIsLast, "инструкция «Точность низка» не последняя в колонке текстов");
            Assert.Equal("Принято", resultAbove);
        }
    }
}
