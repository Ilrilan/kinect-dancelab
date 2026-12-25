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
using DanceLab.Player;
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
    /// <summary>Проверка сцены (S114, T110s3, T109t4): макет, полоса, шрифты.</summary>
    public class LayoutFitsSceneCheckTests
    {
        // ------------------------------------------------------------------
        // Экраны сцены в сетке жестов (S112-S118, T109t4, по снимкам
        // 19.12.2026): проверка сцены макетом на колонки 1-4, параметры
        // сцены двумя блоками по семь строк, размеры полной настройки от
        // площади, масштаб и подписи 3D сцены.
        // ------------------------------------------------------------------

        /// <summary>Проверка сцены в рамке (S114, T109t4; T110y3b): целей четыре (шапка и «Позже»
        /// в полосе), макет 16:9 — наибольший прямоугольник левых трёх слотов ряда содержания,
        /// тексты задания в правых двух слотах, подсказка 0,03 H.</summary>
        [Fact]
        public void SceneCheckScreen_InGestureGrid()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneCheck);
                chrome.SetSceneCheck(1, 3, string.Empty);
            });

            AssertFieldFits(layout, "Проверка сцены");
            AssertPlates(layout, "Проверка сцены");
            Assert.Equal(4, layout.TotalCount); // шапка: «‹ Главное», профиль; полоса: «Позже»
            Assert.Equal(1, layout.StripCount); // «Позже» в полосе (T110y3b)

            var height = layout.Height;
            // слоты ряда содержания («Считалка», T110y3b): левые три слота под макет,
            // правые два под тексты
            var slots = StripMath.Row(5, layout.Width, height, false);
            var regionWidth = slots[2].Right - slots[0].X;

            // макет — наибольший прямоугольник 16:9 левых трёх слотов поля содержания
            // (0,154-0,733 H); прямоугольник берётся по содержимому макета (холст внутри
            // акцентной рамки 2 px)
            var mock = layout.SceneCheckMock;
            var fieldHeight = (0.733 - 0.154) * height;
            var expectedMockHeight = Math.Min(fieldHeight, regionWidth * 9.0 / 16.0) - 4.0;
            Assert.True(!mock.IsEmpty
                && Math.Abs(mock.Height - expectedMockHeight) < 1.0
                && Math.Abs(mock.Width / mock.Height - (16.0 / 9.0)) < 0.01,
                "макет проверки не 16:9 левых трёх слотов поля: " + mock.ToString()
                + ", ожидалось " + expectedMockHeight.ToString("0", CultureInfo.InvariantCulture) + " высоты");
            Assert.True(Math.Abs((mock.Left + mock.Right) / 2.0 - (slots[0].X + (regionWidth / 2.0))) < 1.0
                && Math.Abs((mock.Top + mock.Bottom) / 2.0 - ((0.154 + 0.733) / 2.0 * height)) < 2.0,
                "макет проверки не по центру левых трёх слотов поля содержания: " + mock.ToString());

            // «Позже» — кнопка полосы: слот одной кнопки не шире 0,50 H, ряд по центру
            var later = layout.SceneCheckLater;
            Assert.True(!later.IsEmpty
                && Math.Abs(later.Width - Math.Min(0.50 * height, StripMath.Slots(1, layout.Width, height, false)[0].Width)) < 1.0
                && Math.Abs(later.Height - (StripMath.BandHeightFrac * height)) < 1.0
                && Math.Abs(later.Top - (StripMath.BandTopFrac * height)) < 1.0,
                "«Позже» не кнопка полосы: " + later.ToString());

            // шрифты текстов правого блока поля от высоты площади
            Assert.True(Math.Abs(layout.SceneCheckHintFontSize - (0.03 * height)) < 0.1,
                "подсказка проверки не 0,03 H: " + layout.SceneCheckHintFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(layout.SceneCheckCounterFontSize - (0.023 * height)) < 0.1,
                "счётчик проверки не 0,023 H: " + layout.SceneCheckCounterFontSize.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>Проверка сцены при ошибке выше допуска (S114, T110s3; рамка T110y3b): те же
        /// кнопки «Настроить сцену» и «Позже» в полосе; целей жеста четыре, подсказка и
        /// результат проверки остаются на экране.</summary>
        [Fact]
        public void SceneCheckScreen_OverTolerance_OffersSetup()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneCheck);
                chrome.SetSceneCheckOverTolerance(true);
                chrome.SetSceneCheck(0, 3, "Средняя ошибка 16.3 см — точность ниже допуска");
            });

            AssertFieldFits(layout, "Проверка сцены: ошибка выше допуска");
            AssertPlates(layout, "Проверка сцены: ошибка выше допуска");
            Assert.Equal(5, layout.TotalCount); // шапка: «‹ Главное», профиль; полоса: «Настроить сцену», «Позже»
            Assert.Equal(2, layout.StripCount); // обе кнопки в полосе (T110y3b)
            Assert.True(layout.FieldNames.Contains("«Настроить сцену»"),
                "кнопки «Настроить сцену» нет среди целей: " + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.Contains("«Позже»"),
                "кнопки «Позже» нет среди целей: " + string.Join(", ", layout.FieldNames));
            Assert.True(layout.SceneCheckHintFontSize > 0,
                "подсказки проверки «Покажите рукой…» нет на экране ошибки выше допуска");
            Assert.True(layout.SceneCheckResultFontSize > 0,
                "результата проверки нет на экране ошибки выше допуска");
        }
    }
}
