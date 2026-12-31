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
    /// <summary>Параметры сцены (S117, S140, T109t4): таблица двумя блоками, шрифты, пустое состояние.</summary>
    public class LayoutFitsSceneParamsTests
    {
        /// <summary>Параметры сцены со сценой (S117, T109t4; рамка T110y3b): таблица в поле
        /// содержания двумя блоками по семь строк — левый от левого края первого слота, правый
        /// от левого края четвёртого, ширина каждого два слота и зазор; шрифт 0,028 H, значение
        /// по правому краю колонки значений, пометка правее значения; полоса из шести.</summary>
        [Fact]
        public void SceneParamsScreen_TwoBlocks_Fits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(DemoScene());
                chrome.Show(PreGameScreen.SceneParams);
            });

            AssertFieldFits(layout, "Параметры сцены (со сценой)");
            AssertPlates(layout, "Параметры сцены (со сценой)");
            Assert.Equal(9, layout.TotalCount); // шапка 2 + ступени 4 + «Высота сенсора ›» + «Сохранить» (полоса, T110y3b; S133)
            Assert.Equal(6, layout.StripCount);

            var height = layout.Height;
            // блоки от слотов ряда содержания («Считалка», T110y3b): левый от первого слота,
            // правый от четвёртого
            var slots = StripMath.Row(5, layout.Width, height, false);

            var firstName = layout.SceneParamsFirstName;
            Assert.True(!firstName.IsEmpty && Math.Abs(firstName.Left - slots[0].X) < 1.0,
                "левый блок не от левого края первого слота (x=" + firstName.Left.ToString(CultureInfo.InvariantCulture)
                + ", слот " + slots[0].X.ToString(CultureInfo.InvariantCulture) + ")");
            var rightFirstName = layout.SceneParamsRightFirstName;
            Assert.True(!rightFirstName.IsEmpty && Math.Abs(rightFirstName.Left - slots[3].X) < 1.0,
                "правый блок не от левого края четвёртого слота: x=" + rightFirstName.Left.ToString(CultureInfo.InvariantCulture)
                + ", ожидалось " + slots[3].X.ToString(CultureInfo.InvariantCulture));

            // вся таблица внутри поля содержания (0,154-0,690 H)
            var fieldTop = 0.154 * height;
            var fieldBottom = 0.690 * height;
            Assert.True(firstName.Top >= fieldTop - 1.0 && firstName.Bottom <= fieldBottom + 2.0,
                "левый блок выходит из поля содержания: " + firstName.ToString());
            Assert.True(rightFirstName.Bottom <= fieldBottom + 2.0,
                "правый блок выходит из поля содержания: " + rightFirstName.ToString());

            // базовый шрифт значений по константе окна 0,028 H (S140, T109t5b; ux-scene 2,
            // T112z-e3-b; T112z-e3-b-b); подбор по ширине блока может уменьшить, но не ниже
            // прежних 0,023 H; значение по правому краю колонки значений, пометка правее;
            // значения ярче серого — цвет GameStyle.TextColor
            Assert.True(Math.Abs(layout.SceneParamsBaseFontSize - (0.028 * height)) < 0.1,
                "базовый шрифт таблицы не 0,028 H: "
                + layout.SceneParamsBaseFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(layout.SceneParamsValueFontSize >= (0.023 * height) - 0.1
                && layout.SceneParamsValueFontSize <= (0.028 * height) + 0.1,
                "шрифт значений вне полосы 0,023-0,028 высоты площади: "
                + layout.SceneParamsValueFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.Equal(GameStyle.TextColor, layout.SceneParamsValueColor);
            var value = layout.SceneParamsValueSample;
            var mark = layout.SceneParamsMarkSample;
            Assert.True(!value.IsEmpty && !mark.IsEmpty
                && mark.Left >= value.Right - 1.0
                && Math.Abs(mark.Top - value.Top) < 2.0,
                "пометка не правее значения в той же строке: значение " + value.ToString()
                + ", пометка " + mark.ToString());
        }

        /// <summary>Параметры сцены со сценой (S140, T109t5b; ux-scene 2, T112z-e3-b-b):
        /// подобранный по ширине шрифт значений на окнах 1265 и 1320 не ниже прежних
        /// 0,023 высоты площади — таблица не стала мельче прежней.</summary>
        [Fact]
        public void SceneParamsScreen_FittedFont_NotBelowOldSize()
        {
            foreach (var width in new[] { 1265.0, RootWidth })
            {
                var layout = BuildScreen(width, chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.SetScene(DemoScene());
                    chrome.Show(PreGameScreen.SceneParams);
                }, null);

                Assert.True(layout.SceneParamsValueFontSize >= (0.023 * layout.Height) - 0.1
                    && layout.SceneParamsValueFontSize <= (0.028 * layout.Height) + 0.1,
                    "подобранный шрифт значений при ширине " + width.ToString("0", CultureInfo.InvariantCulture)
                    + " вне полосы 0,023-0,028 высоты площади: "
                    + layout.SceneParamsValueFontSize.ToString("0.0", CultureInfo.InvariantCulture));
            }
        }

        /// <summary>Параметры сцены со сценой (S140, T109t5b): каждый текст таблицы помещается
        /// целиком, желаемая ширина не больше фактической с допуском 0,5 пикселя, на корне
        /// 1320 на 780 и на узком окне 990 на 780; шрифт таблицы между 0,02 и 0,028 высоты
        /// площади; имена строк по словарю (14 строк).</summary>
        [Fact]
        public void SceneParamsScreen_TableTextsFitColumns()
        {
            var names = new[]
            {
                "Диагональ", "Центр экрана", "Азимут экрана", "Наклон экрана",
                "Ширина экрана", "Высота экрана", "Высота сенсора от пола", "Наклон сенсора",
                "Дистанция до экрана", "Средняя ошибка проверки", "Направление игрока",
                "Точка игрока", "Дата калибровки", "Дата проверки",
            };
            foreach (var width in new[] { RootWidth, NarrowRootWidth })
            {
                var layout = BuildScreen(width, chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.SetScene(DemoScene());
                    chrome.Show(PreGameScreen.SceneParams);
                }, null);

                Assert.Equal(42, layout.SceneParamsTexts.Count); // два блока по 7 строк: имя, значение, пометка
                foreach (var name in names)
                {
                    Assert.True(layout.SceneParamsTexts.Count(t => t.Text == name) == 1,
                        "имя «" + name + "» не одна строка таблицы при ширине "
                        + width.ToString("0", CultureInfo.InvariantCulture));
                }

                foreach (var text in layout.SceneParamsTexts)
                {
                    Assert.True(text.DesiredWidth <= text.ActualWidth + 0.5,
                        "текст таблицы обрезан при ширине окна " + width.ToString("0", CultureInfo.InvariantCulture)
                        + ": «" + text.Text + "», желаемая "
                        + text.DesiredWidth.ToString("0.0", CultureInfo.InvariantCulture)
                        + ", фактическая " + text.ActualWidth.ToString("0.0", CultureInfo.InvariantCulture));
                    Assert.True(text.FontSize >= (0.02 * layout.Height) - 0.1
                        && text.FontSize <= (0.028 * layout.Height) + 0.1,
                        "шрифт текста «" + text.Text + "» вне полосы 0,02-0,028 высоты площади: "
                        + text.FontSize.ToString("0.0", CultureInfo.InvariantCulture));
                }
            }
        }

        /// <summary>Параметры сцены без сцены (S117, T109t4; рамка T110y3b): «Сцена не
        /// настроена» 0,028 H по центру поля содержания; целей три — шапка и «Настроить сцену»
        /// в полосе; ступеней и «Сохранить» нет.</summary>
        [Fact]
        public void SceneParamsScreen_Empty_ShowsSetupButton()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(SceneSettings.Empty);
                chrome.Show(PreGameScreen.SceneParams);
            });

            AssertFieldFits(layout, "Параметры сцены без сцены");
            AssertPlates(layout, "Параметры сцены без сцены");
            Assert.Equal(4, layout.TotalCount); // шапка 2 + «Настроить сцену» в полосе
            Assert.Equal(1, layout.StripCount); // «Настроить сцену» — единственная кнопка полосы (T110y3b)

            var height = layout.Height;
            var width = layout.Width;
            Assert.True(Math.Abs(layout.SceneParamsEmptyFontSize - (0.032 * height)) < 0.1,
                "«Сцена не настроена» не 0,032 H: " + layout.SceneParamsEmptyFontSize.ToString(CultureInfo.InvariantCulture));
            var empty = layout.SceneParamsEmptyRect;
            Assert.True(!empty.IsEmpty
                && Math.Abs((empty.Left + empty.Right) / 2.0 - (width / 2.0)) < 1.0
                && Math.Abs((empty.Top + empty.Bottom) / 2.0 - ((0.154 + 0.690) / 2.0 * height)) < 2.0,
                "«Сцена не настроена» не по центру поля содержания: " + empty.ToString());
        }
    }
}
