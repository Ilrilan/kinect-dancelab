using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutBandSceneHelpers;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка экранов сцены и «3D сцены» в рамке «Кнопки снизу» (T110y3b,
    /// specs/player/trial-layout-gesture.md, S150, «Экраны сцены в рамке», контракт «Окно»):
    /// экран строится в корне 1320 на 780 в потоке STA без окна (StaRunner), цели собираются
    /// по правилу окна CollectGestureTargets, зоны полосы — по BuildStrip.
    ///
    /// Проверки по брифу T110y3b:
    /// - «Проверка сцена»: макет 16:9 в левых трёх слотах поля содержания, тексты задания в
    ///   правых двух, «Позже» в полосе (целей три); без экрана и выше допуска — четыре;
    /// - «Параметры сцены»: полоса из пяти, блоки таблицы от первого и четвёртого слота по
    ///   два слота и зазор (целей семь); без сцены — «Сцена не настроена» по центру поля и
    ///   одна кнопка полосы (целей три);
    /// - «Полная настройка»: полосы шагов (диагональ 7, готовность 3, повтор 3, «Точность
    ///   низка» 4), шаг показов без целей (плашки шапки вне целей); макет 0,20 площади высотой
    ///   на диагонали, колонка текста не меньше 0,34 ширины; на шаге показов тексты ниже шапки
    ///   (верх подсказки не выше 0,154 H), «Точка N из 5» и «Проход K из 4» — раздельные
    ///   подписи с промежутком не меньше 0,01 H и шрифтом не меньше 0,023 H, макет не рисуется;
    /// - «3D сцена»: рисунок в поле содержания, полосы нет, целей две (шапка);
    /// - узкий корень 1287 на 780 (площадь 1,65 к 1): Fits истинно;
    /// - повторный вход на каждый экран (пересадка элементов в поле содержания) не бросает
    ///   «Указанный элемент уже является логическим дочерним для другого элемента».
    /// </summary>
    public partial class LayoutBandSceneTests
    {
        // ------------------------------------------------------------------
        // 1. Проверка сцены: макет в левых трёх слотах, «Позже» в полосе.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneCheckScreen_Band_MockInLeftSlots_ThreeTargets()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneCheck);
                chrome.SetSceneCheck(1, 3, string.Empty);
            });

            Assert.True(layout.Chrome.IsBandFrame, "проверка сцены в новой рамке");
            Assert.Equal(4, layout.AllBounds.Count); // шапка 2 + «Позже» в полосе (S114, T110y3b)
            Assert.Single(layout.BandBounds);
            Assert.True(layout.StripFits, "полоса проверки сцены не проходит Fits по BuildStrip");

            // макет — наибольший прямоугольник 16:9 левых трёх слотов поля содержания,
            // по центру блока слотов и поля (0,154-0,733 H)
            var slots = StripMath.Row(5, layout.Width, layout.Height, false);
            var regionWidth = slots[2].Right - slots[0].X;
            var mock = layout.SceneCheckMock;
            var expectedHeight = Math.Min((0.733 - 0.154) * layout.Height, regionWidth * 9.0 / 16.0) - 4.0;
            Assert.True(!mock.IsEmpty
                && Math.Abs(mock.Height - expectedHeight) <= Px
                && Math.Abs(mock.Width / mock.Height - (16.0 / 9.0)) < 0.01,
                "макет проверки не наибольший 16:9 левых трёх слотов: " + mock.ToString()
                + ", ожидалась высота " + expectedHeight.ToString("0", CultureInfo.InvariantCulture));
            Assert.True(Math.Abs((mock.Left + mock.Right) / 2.0 - (slots[0].X + (regionWidth / 2.0))) <= Px,
                "макет проверки не по центру левых трёх слотов: " + mock.ToString());

            // «Позже» — кнопка полосы: одна кнопка не шире 0,50 H, высота 0,164 H
            var bound = layout.BandBounds[0];
            Assert.True(Math.Abs(bound.Width - Math.Min(0.50 * layout.Height, StripMath.Slots(1, layout.Width, layout.Height, false)[0].Width)) <= Px,
                "кнопка «Позже» шириной " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture) + ", ожидалось 390");
            Assert.True(Math.Abs(bound.Height - (StripMath.BandHeightFrac * layout.Height)) <= Px,
                "кнопка «Позже» высотой не 0,164 H: " + bound.Height.ToString("0.00", CultureInfo.InvariantCulture));
        }

        // ------------------------------------------------------------------
        // 2. Проверка сцены без экрана и выше допуска: четыре цели, полоса из двух.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneCheckScreen_NoScreenAndOverTolerance_FourTargets()
        {
            foreach (var noScreen in new[] { true, false })
            {
                var layout = BuildScreen(RootWidth, chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.Show(PreGameScreen.SceneCheck);
                    if (noScreen)
                    {
                        chrome.SetSceneCheckNoScreen(true);
                    }
                    else
                    {
                        chrome.SetSceneCheckOverTolerance(true);
                        chrome.SetSceneCheck(0, 3, "Средняя ошибка 16.3 см — точность ниже допуска");
                    }
                });

                Assert.Equal(5, layout.AllBounds.Count); // шапка 2 + «Настроить сцену» + «Позже» (T110y3b)
                Assert.Equal(2, layout.BandBounds.Count);
                Assert.True(layout.StripFits, "полоса из двух не проходит Fits (noScreen=" + noScreen + ")");
                Assert.True(layout.Names.Contains("Настроить сцену") && layout.Names.Contains("Позже"),
                    "кнопок «Настроить сцену» и «Позже» нет в полосе: " + string.Join(", ", layout.Names));
            }
        }
    }
}
