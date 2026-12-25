using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutBandSceneHelpers;

namespace DanceLab.View.Tests
{
    /// <summary>Группа «Полная настройка», входные шаги: диагональ, готовность и повтор,
    /// шаг места и его подсказка (файл LayoutBandSceneTests, T111f8u7).</summary>
    public partial class LayoutBandSceneTests
    {
        // ------------------------------------------------------------------
        // 5. Полная настройка, диагональ: макет 0,20 площади и колонка текста в поле.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneSetupScreen_Diagonal_MockAndTextColumn()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupHint("Выберите диагональ телевизора");
            });

            Assert.True(layout.Chrome.IsBandFrame, "полная настройка в новой рамке");
            Assert.Equal(8, layout.AllBounds.Count); // шапка 2 + четыре ступени + «Дальше ›» (T110y3b)
            Assert.Equal(5, layout.BandBounds.Count);
            Assert.True(layout.StripFits, "полоса диагонали не проходит Fits по BuildStrip");

            var height = layout.Height;
            var width = layout.Width;
            var mock = layout.SceneSetupMock;
            Assert.True(!mock.IsEmpty
                && Math.Abs(mock.Height - (0.20 * height)) <= Px
                && Math.Abs(mock.Width - ((0.20 * height) * 16.0 / 9.0)) <= Px,
                "макет полной настройки не 0,20 площади (16:9): " + mock.ToString());

            var text = layout.SceneSetupText;
            Assert.True(!text.IsEmpty && text.Width >= (0.34 * width) - Px,
                "колонка текста уже 0,34 ширины: " + text.Width.ToString("0", CultureInfo.InvariantCulture));
            Assert.True(text.Left - mock.Right >= (0.02 * width) - Px,
                "зазор между макетом и колонкой меньше 0,02 ширины");

            // пара по центру поля содержания (0,154-0,733 H), не площади (T110y3b)
            var pairTop = Math.Min(mock.Top, text.Top);
            var pairBottom = Math.Max(mock.Bottom, text.Bottom);
            Assert.True(Math.Abs((pairTop + pairBottom) / 2.0 - ((0.154 + 0.733) / 2.0 * height)) <= 2.0,
                "пара «макет + колонка» не по центру поля содержания: y-центр "
                + ((pairTop + pairBottom) / 2.0).ToString("0", CultureInfo.InvariantCulture));
        }

        // ------------------------------------------------------------------
        // 6. Полная настройка, готовность и повтор: текст без макета, одна кнопка.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneSetupScreen_ReadyAndRetry_TextOnly_OneBandButton()
        {
            foreach (var step in new[]
            {
                (PreGameChrome.SceneSetupStep.Ready, "Готов"),
                (PreGameChrome.SceneSetupStep.Retry, "Повторить показ"),
            })
            {
                var layout = BuildScreen(RootWidth, chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.Show(PreGameScreen.SceneSetup);
                    chrome.SetSceneSetupStep(step.Item1);
                    chrome.SetSceneSetupHint(step.Item1 == PreGameChrome.SceneSetupStep.Ready
                        ? "Встаньте на своё место, лицом к телевизору"
                        : "Не получилось, покажите на точки ещё раз");
                });

                Assert.Equal(4, layout.AllBounds.Count); // шапка 2 + кнопка шага (T110y3b)
                Assert.Single(layout.BandBounds);
                Assert.True(layout.StripFits, "полоса шага " + step.Item1 + " не проходит Fits");
                Assert.True(layout.BandBounds[0].Width >= (0.25 * layout.Height) - Px,
                    "кнопка шага уже 0,25 H: " + layout.BandBounds[0].Width.ToString("0", CultureInfo.InvariantCulture));

                // пустого серого прямоугольника слева нет: макет не рисуется вне диагонали
                // и шага показов (правка первого контура T110s2, T110y3b)
                var mock = layout.SceneSetupMock;
                Assert.True(mock.IsEmpty || mock.Width <= Px,
                    "на шаге " + step.Item1 + " рисуется пустой макет: " + mock.ToString());
            }
        }

        // ------------------------------------------------------------------
        // 6b. Полная настройка, шаг места (S128, T110af3a): полосы нет, заголовок
        //     и вторая строка в поле содержания, макет не рисуется, шапка — цель.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneSetupScreen_Place_NoBand_PlaceHintInField()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Place);
                chrome.SetSceneSetupPlaceHint("Сместитесь на шаг влево", "Осталось 40 см");
            });

            Assert.Equal(3, layout.AllBounds.Count); // только шапка: «‹ Главное» и плашка профиля
            Assert.Empty(layout.BandBounds); // полосы кнопок на шаге места нет
            Assert.Equal("Сместитесь на шаг влево", layout.Chrome.SceneSetupPlaceTitleText);
            Assert.Equal("Осталось 40 см", layout.Chrome.SceneSetupPlaceRemainingText);

            var height = layout.Height;
            var title = layout.TextRect("Сместитесь на шаг влево");
            var remaining = layout.TextRect("Осталось 40 см");
            Assert.True(!title.IsEmpty && !remaining.IsEmpty, "текстов шага места нет в поле содержания");
            Assert.True(remaining.Top >= title.Bottom - Px, "вторая строка шага места выше заголовка");
            Assert.True(layout.TextFont("Сместитесь на шаг влево") >= (0.03 * height) - 0.1,
                "шрифт заголовка шага места меньше 0,03 H");
            Assert.True(layout.TextFont("Осталось 40 см") >= (0.026 * height) - 0.1,
                "шрифт второй строки шага места меньше 0,026 H");

            // пары «макет + колонка» нет: макет телевизора на шаге места не рисуется
            var mock = layout.SceneSetupMock;
            Assert.True(mock.IsEmpty || mock.Width <= Px, "на шаге места рисуется макет: " + mock.ToString());
        }

        // ------------------------------------------------------------------
        // 6c. Полная настройка, строка подсказки шага места (S128, T110af3c, пункт 15):
        //     на месте — «Рука: наведите на кнопку» (кивок и покачивание ничего не делают,
        //     S121), на показах — пустая, как прежде (правка первого контура T110y3f).
        // ------------------------------------------------------------------

        [Fact]
        public void SceneSetupScreen_Place_ArmOnlyHint_PointsEmpty()
        {
            string? placeStatus = null;
            BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Place);
                chrome.SetSceneSetupPlaceHint("Сместитесь на шаг влево", "Осталось 40 см");
                chrome.SetSceneSetupStatus(string.Empty); // строку состояния ставит BeginSceneSetupPlace
                placeStatus = chrome.StatusLineText; // WPF-свойство читается внутри STA-потока
            });
            Assert.Equal("Рука: наведите на кнопку", placeStatus);

            string? pointsStatus = null;
            BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
                chrome.SetSceneSetupStatus("Точка 1 из 5"); // на показах идёт в подпись полосы, не в строку подсказки
                pointsStatus = chrome.StatusLineText;
            });
            Assert.Equal(string.Empty, pointsStatus);
        }
    }
}
