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
    /// <summary>Группа «Параметры сцены» файла LayoutBandSceneTests (T111f8u7).</summary>
    public partial class LayoutBandSceneTests
    {
        // ------------------------------------------------------------------
        // 3. Параметры сцены: полоса из шести, блоки таблицы от слотов.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneParamsScreen_BandFiveButtons_BlocksFromSlots()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(DemoScene());
                chrome.Show(PreGameScreen.SceneParams);
            });

            Assert.True(layout.Chrome.IsBandFrame, "параметры сцены в новой рамке");
            Assert.Equal(9, layout.AllBounds.Count); // шапка 2 + четыре ступени + «Высота сенсора ›» + «Сохранить» (T110y3b; S133)
            Assert.Equal(6, layout.BandBounds.Count);
            Assert.True(layout.StripFits, "полоса параметров сцены не проходит Fits по BuildStrip");
            foreach (var title in new[] { "43", "50", "55", "65", "Высота сенсора ›", "Сохранить" })
            {
                Assert.True(layout.Names.Contains(title),
                    "кнопки «" + title + "» нет в полосе: " + string.Join(", ", layout.Names));
            }

            // левый блок от левого края первого слота, правый от левого края четвёртого
            var slots = StripMath.Row(5, layout.Width, layout.Height, false);
            var firstName = layout.TextRect("Диагональ");
            Assert.True(!firstName.IsEmpty && Math.Abs(firstName.Left - slots[0].X) <= Px,
                "левый блок не от первого слота: x=" + firstName.Left.ToString("0.00", CultureInfo.InvariantCulture)
                + ", слот " + slots[0].X.ToString("0.00", CultureInfo.InvariantCulture));
            var rightFirstName = layout.TextRect("Наклон сенсора");
            Assert.True(!rightFirstName.IsEmpty && Math.Abs(rightFirstName.Left - slots[3].X) <= Px,
                "правый блок не от четвёртого слота: x=" + rightFirstName.Left.ToString("0.00", CultureInfo.InvariantCulture)
                + ", слот " + slots[3].X.ToString("0.00", CultureInfo.InvariantCulture));

            // таблица внутри поля содержания
            var fieldBottom = 0.733 * layout.Height;
            Assert.True(firstName.Top >= (0.154 * layout.Height) - Px && firstName.Bottom <= fieldBottom + 2.0,
                "левый блок выходит из поля содержания: " + firstName.ToString());
        }

        // ------------------------------------------------------------------
        // 4. Параметры сцены без сцены: текст по центру поля, одна кнопка полосы.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneParamsScreen_Empty_CenteredText_OneBandButton()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(SceneSettings.Empty);
                chrome.Show(PreGameScreen.SceneParams);
            });

            Assert.Equal(4, layout.AllBounds.Count); // шапка 2 + «Настроить сцену» (T110y3b)
            Assert.Single(layout.BandBounds);
            Assert.True(layout.StripFits, "полоса из одной кнопки не проходит Fits");

            var height = layout.Height;
            var empty = layout.TextRect("Сцена не настроена");
            Assert.True(!empty.IsEmpty
                && Math.Abs((empty.Left + empty.Right) / 2.0 - (layout.Width / 2.0)) <= Px
                && Math.Abs((empty.Top + empty.Bottom) / 2.0 - ((0.154 + 0.733) / 2.0 * height)) <= 2.0,
                "«Сцена не настроена» не по центру поля содержания: " + empty.ToString());
            Assert.True(Math.Abs(layout.TextRect("Сцена не настроена").Width) > 0
                && layout.TextFont("Сцена не настроена") >= (0.028 * height) - 0.1,
                "«Сцена не настроена» не шрифтом 0,028 H");
        }
    }
}
