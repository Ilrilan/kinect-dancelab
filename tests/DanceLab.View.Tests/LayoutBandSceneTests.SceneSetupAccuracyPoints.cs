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
    /// <summary>Группа «Полная настройка», «Точность низка» и шаг показов (файл
    /// LayoutBandSceneTests, T111f8u7).</summary>
    public partial class LayoutBandSceneTests
    {
        // ------------------------------------------------------------------
        // 7. Полная настройка, «Точность низка»: полоса из двух, строка результата
        //    и три строки инструкции в поле содержания (S130, T110af3a).
        // ------------------------------------------------------------------

        [Fact]
        public void SceneSetupScreen_AccuracyLow_TwoBandButtons()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.AccuracyLow);
                chrome.SetSceneSetupResult("Точность низка (12 см)");
            });

            Assert.Equal(5, layout.AllBounds.Count); // шапка 2 + «Повторить настройку» + «Сохранить как есть»
            Assert.Equal(2, layout.BandBounds.Count);
            Assert.True(layout.StripFits, "полоса «Точность низка» не проходит Fits");

            // инструкция шага (S130, T110af3a): строка результата и три строки постоянным
            // текстом в поле содержания, по порядку сверху вниз
            var height = layout.Height;
            var result = layout.TextRect("Точность низка (12 см)");
            Assert.True(!result.IsEmpty, "строки результата «Точность низка» нет");
            var first = layout.TextRect("Кивок — повторить настройку");
            var second = layout.TextRect("Покачивание головой — сохранить как есть");
            var third = layout.TextRect("Можно голосом: „да“ или „нет“");
            Assert.True(!first.IsEmpty && !second.IsEmpty && !third.IsEmpty, "строк инструкции «Точность низка» нет");
            Assert.True(first.Top >= result.Bottom - Px, "инструкция начинается выше строки результата");
            Assert.True(second.Top >= first.Bottom - Px && third.Top >= second.Bottom - Px,
                "строки инструкции не идут по порядку сверху вниз");
            Assert.True(layout.TextFont("Кивок — повторить настройку") >= (0.026 * height) - 0.1,
                "шрифт инструкции «Точность низка» меньше 0,026 H");
        }

        [Fact]
        public void SceneSetupScreen_AccuracyLow_NoPointsCounterOrHint()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
                chrome.SetSceneSetupCounter(5, 5); // «5 из 5» — как после пяти показов места
                chrome.SetSceneSetupHint("Покажите рукой на точку и держите, пока не заполнится кольцо");
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.AccuracyLow);
                chrome.SetSceneSetupHint(string.Empty); // как на переходе в окне (SolveSceneSetup)
                chrome.SetSceneSetupResult("Точность низка (10.7 см)");
            });

            // следов шага показов нет (S130, T110af3c, снимок): счётчик «5 из 5» не
            // показывается, заголовок подсказки пуст, поле содержания — «Точность низка»
            // и три строки инструкции
            var counter = layout.TextRect("5 из 5");
            Assert.True(counter.IsEmpty || counter.Width <= Px,
                "счётчик точек «5 из 5» показывается на «Точность низка»: " + counter.ToString());
            var staleHint = layout.TextRect("Покажите рукой на точку и держите, пока не заполнится кольцо");
            Assert.True(staleHint.IsEmpty, "заголовок подсказки шага показов остался на «Точность низка»");
            Assert.Equal(string.Empty, layout.Chrome.SceneSetupHintText);
            Assert.True(!layout.TextRect("Кивок — повторить настройку").IsEmpty
                && !layout.TextRect("Покачивание головой — сохранить как есть").IsEmpty
                && !layout.TextRect("Можно голосом: „да“ или „нет“").IsEmpty,
                "строк инструкции «Точность низка» нет");
        }

        // ------------------------------------------------------------------
        // 8. Полная настройка, шаг показов: целей нет, тексты ниже шапки,
        //    «Точка N из 5» и «Проход K из 4» — раздельные подписи.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneSetupScreen_Points_NoTargets_TextsBelowHeader()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                // сообщение прежнего шага и вход на шаг показов (T110y3f): шаг готовности
                // ставит сообщение в строку подсказки, вход на шаг показов строку сбрасывает —
                // ни сообщения прежнего шага, ни подсказки жестов не остаётся
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
                chrome.SetSceneSetupStatus("Кивните или нажмите «Готов», когда встанете");
                Assert.Equal("Кивните или нажмите «Готов», когда встанете", chrome.StatusLineText);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
                Assert.Equal(string.Empty, chrome.StatusLineText);
                chrome.SetSceneSetupHint("Покажите рукой на точку и держите, пока не заполнится кольцо");
                chrome.SetSceneSetupCounter(2, 5);
                chrome.SetSceneSetupPassLine("Проход 1 из 4");
                chrome.SetSceneSetupStatus("Точка 2 из 5"); // на шаге показов идёт в верхнюю полосу
                Assert.Equal(string.Empty, chrome.StatusLineText); // и строку подсказки не занимает
            });

            Assert.True(layout.Chrome.IsBandFrame, "полная настройка в новой рамке");
            Assert.Empty(layout.AllBounds); // целей нет: полосы нет, плашки шапки вне целей (T110y3b)
            Assert.Empty(layout.BandBounds);

            var height = layout.Height;
            // верх подсказки не выше 0,154 H: полоса текстов ниже шапки, на плашки и
            // заголовок не наезжает (правка первого контура T110s2, T110y3b)
            var hint = layout.TextRect("Покажите рукой на точку и держите, пока не заполнится кольцо");
            Assert.True(!hint.IsEmpty && hint.Top >= (0.154 * height) - Px,
                "верх подсказки шага показов выше 0,154 H (наезжает на шапку): " + hint.ToString());

            // «Точка N из 5» и «Проход K из 4» — раздельные подписи с промежутком не меньше
            // 0,01 H и шрифтом не меньше 0,023 H, в колонке текста (T110y3b)
            var pointLine = layout.TextRect("Точка 2 из 5");
            var passLine = layout.TextRect("Проход 1 из 4");
            Assert.True(!pointLine.IsEmpty && !passLine.IsEmpty,
                "подписей «Точка 2 из 5» и «Проход 1 из 4» нет в верхней полосе");
            Assert.True(passLine.Top - pointLine.Bottom >= (0.01 * height) - Px,
                "промежуток между «Точка 2 из 5» и «Проход 1 из 4» меньше 0,01 H: "
                + (passLine.Top - pointLine.Bottom).ToString("0.0", CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(pointLine.Left - passLine.Left) <= 2.0,
                "подписи не в одной колонке текста: " + pointLine.ToString() + " и " + passLine.ToString());
            Assert.True(layout.TextFont("Точка 2 из 5") >= (0.023 * height) - 0.1
                && layout.TextFont("Проход 1 из 4") >= (0.023 * height) - 0.1,
                "шрифт подписей меньше 0,023 H");

            // пара «макет + колонка» скрыта: макет телевизора на шаге показов не рисуется
            var mock = layout.SceneSetupMock;
            Assert.True(mock.IsEmpty || mock.Width <= Px, "на шаге показов рисуется макет: " + mock.ToString());
        }
    }
}
