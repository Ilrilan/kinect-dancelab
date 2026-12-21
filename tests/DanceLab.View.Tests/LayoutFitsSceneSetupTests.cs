using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsScreen;
using static DanceLab.View.Tests.LayoutFitsTargets;
using static DanceLab.View.Tests.LayoutFitsAsserts;
using static DanceLab.View.Tests.LayoutFitsProfilesData;
using static DanceLab.View.Tests.LayoutFitsCatalogData;
using static DanceLab.View.Tests.LayoutFitsPages;

namespace DanceLab.View.Tests
{
    /// <summary>Полная настройка сцены (S112, S113, T109t4): шаги полосы и размеры от площади.</summary>
    public class LayoutFitsSceneSetupTests
    {
        // ------------------------------------------------------------------
        // Экраны сцены (T109t2, specs/player/trial-scene.md S112-S118):
        // «Полная настройка» — кнопки шагов в ряду 2 по правилу сетки, макет
        // и подсказки в ряду 1; «3D сцена» — аксонометрия без целей, кроме шапки.
        // ------------------------------------------------------------------

        /// <summary>Полная настройка, шаг диагонали (S112; рамка T110y3b): полоса из пяти —
        /// четыре ступени и «Дальше ›», шапка — «‹ Главное» и плашка профиля.</summary>
        [Fact]
        public void SceneSetupScreen_Diagonal_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
            });

            AssertFieldFits(layout, "Полная настройка: диагональ");
            Assert.Equal(5, layout.StripCount); // четыре ступени и «Дальше ›» в полосе (T110y3b)
            Assert.Equal(8, layout.TotalCount); // шапка: «‹ Главное», плашка профиля
            AssertPlates(layout, "Полная настройка: диагональ");
        }

        /// <summary>Полная настройка, шаг готовности (S112; рамка T110y3b): одна кнопка «Готов»
        /// в полосе, макет экрана и подсказки поля содержания целей жеста не дают.</summary>
        [Fact]
        public void SceneSetupScreen_Ready_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
            });

            AssertFieldFits(layout, "Полная настройка: готовность");
            Assert.Equal(1, layout.StripCount);
            Assert.Equal(4, layout.TotalCount);
            AssertPlates(layout, "Полная настройка: готовность");
        }

        /// <summary>Полная настройка, точность низка (S113; рамка T110y3b): «Повторить
        /// настройку» и «Сохранить как есть» в полосе.</summary>
        [Fact]
        public void SceneSetupScreen_AccuracyLow_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.AccuracyLow);
            });

            AssertFieldFits(layout, "Полная настройка: точность низка");
            Assert.Equal(2, layout.StripCount);
            Assert.Equal(5, layout.TotalCount);
            AssertPlates(layout, "Полная настройка: точность низка");
        }

        /// <summary>Полная настройка от игровой площади (S112, T109t4): макет высотой 0,20 H
        /// (16:9), подсказка 0,03 H полужирным, счётчик 0,023 H, результат 0,026 H, колонка
        /// текста не меньше 0,34 ширины, зазор не меньше 0,02 ширины; пара «макет + колонка»
        /// по центру площади.</summary>
        [Fact]
        public void SceneSetupScreen_SizesFromPlayArea()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupHint("Выберите диагональ телевизора");
                chrome.SetSceneSetupCounter(1, 5);
                chrome.SetSceneSetupResult("Принято");
            });

            AssertFieldFits(layout, "Полная настройка: диагональ");
            AssertPlates(layout, "Полная настройка: диагональ");
            Assert.Equal(5, layout.StripCount);

            var height = layout.Height;
            var width = layout.Width;
            var mock = layout.SceneSetupMock;
            Assert.True(!mock.IsEmpty
                && Math.Abs(mock.Height - (0.20 * height)) < 1.0
                && Math.Abs(mock.Width - ((0.20 * height) * 16.0 / 9.0)) < 1.0,
                "макет полной настройки не 0,20 H (16:9): " + mock.ToString()
                + ", ожидалось " + (0.20 * height).ToString("0", CultureInfo.InvariantCulture) + " высоты");

            var text = layout.SceneSetupText;
            Assert.True(!text.IsEmpty && text.Width >= (0.34 * width) - 1.0,
                "колонка текста уже 0,34 ширины: " + text.Width.ToString("0", CultureInfo.InvariantCulture)
                + ", ожидалось не меньше " + (0.34 * width).ToString("0", CultureInfo.InvariantCulture));
            Assert.True(text.Left - mock.Right >= (0.02 * width) - 1.0,
                "зазор между макетом и колонкой текста меньше 0,02 ширины: "
                + (text.Left - mock.Right).ToString("0", CultureInfo.InvariantCulture));

            // пара «макет + колонка» по центру поля содержания (0,154-0,733 H) по горизонтали
            // и по вертикали (рамка T110y3b)
            var pairLeft = Math.Min(mock.Left, text.Left);
            var pairRight = Math.Max(mock.Right, text.Right);
            var pairTop = Math.Min(mock.Top, text.Top);
            var pairBottom = Math.Max(mock.Bottom, text.Bottom);
            Assert.True(Math.Abs((pairLeft + pairRight) / 2.0 - (width / 2.0)) < 2.0
                && Math.Abs((pairTop + pairBottom) / 2.0 - ((0.154 + 0.733) / 2.0 * height)) < 2.0,
                "пара «макет + колонка» не по центру поля содержания: x="
                + ((pairLeft + pairRight) / 2.0).ToString("0", CultureInfo.InvariantCulture)
                + " из " + (width / 2.0).ToString("0", CultureInfo.InvariantCulture)
                + ", y=" + ((pairTop + pairBottom) / 2.0).ToString("0", CultureInfo.InvariantCulture)
                + " из " + ((0.154 + 0.733) / 2.0 * height).ToString("0", CultureInfo.InvariantCulture));

            Assert.True(Math.Abs(layout.SceneSetupHintFontSize - (0.03 * height)) < 0.1,
                "подсказка полной настройки не 0,03 H: " + layout.SceneSetupHintFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(layout.SceneSetupCounterFontSize - (0.023 * height)) < 0.1,
                "счётчик полной настройки не 0,023 H: " + layout.SceneSetupCounterFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(layout.SceneSetupResultFontSize - (0.026 * height)) < 0.1,
                "результат полной настройки не 0,026 H: " + layout.SceneSetupResultFontSize.ToString(CultureInfo.InvariantCulture));
        }
    }
}
