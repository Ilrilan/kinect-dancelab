using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsScreen;
using static DanceLab.View.Tests.LayoutFitsCatalogData;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Строка подсказки над полной зоной полосы (T112z-e4-b, S148): на каждом экране до игры
    /// с полосой строки рамки 0,690 / 0,033 / 0,051 / 0,164 / 0,062 H, низ строки подсказки
    /// 0,723 H, верх полной жестовой зоны кнопок полосы 0,731 H (0,774 − (0,25 − 0,164)/2),
    /// зазор 0,008 H. Ожидания — числа решения T112z-e4-b, не константы продукта. Экраны —
    /// каталоги NarrowScreens и BandScreensExtra (LayoutFitsCatalogData, без копирования перечня), окна: по
    /// умолчанию 1320 на 780 и узкое 990 на 780, как в регрессии раскладки LayoutFits*.
    /// </summary>
    public class HintAboveBandZoneTests
    {
        /// <summary>Допуск сравнений: 1 пиксель (как в регрессии раскладки).</summary>
        private const double Px = 1.0;

        [Fact]
        public void HintRow_AboveBandZones_DefaultWindow1320()
        {
            Check(RootWidth, NarrowScreens().Concat(BandScreensExtra()));
        }

        [Fact]
        public void HintRow_AboveBandZones_NarrowWindow990()
        {
            Check(NarrowRootWidth, NarrowScreens().Concat(BandScreensExtra()));
        }

        /// <summary>Экраны вне каталога NarrowScreens: «Ракурсы эталона», ряд второго
        /// ракурса, обучение (T112z-e4-b, S146).</summary>
        [Fact]
        public void HintRow_AboveBandZones_ExtraScreens_DefaultWindow1320()
        {
            Check(RootWidth, BandScreensExtra());
        }

        [Fact]
        public void HintRow_AboveBandZones_ExtraScreens_NarrowWindow990()
        {
            Check(NarrowRootWidth, BandScreensExtra());
        }

        /// <summary>На каждом экране каталога с полосой низ строки подсказки (0,690 + 0,033 H)
        /// не ниже верха полной зоны полосы и стоит над ней с зазором 0,008 H.</summary>
        private static void Check(double width,
            IEnumerable<(string Label, Action<PreGameChrome> Feed, Action<PreGameChrome, Grid>? Interact)> screens)
        {
            var lines = new List<string>();
            foreach (var (label, feed, interact) in screens)
            {
                var layout = BuildScreen(width, feed, interact);
                if (layout.Chrome.BandCount == 0)
                {
                    continue; // экран без полосы: строки рамки не менялись (0,733 / 0,033 / 0,008)
                }

                var h = layout.Height;
                var problems = new List<string>();
                var rows = layout.RowHeights;
                if (rows.Length != 5)
                {
                    problems.Add("строк рамки " + rows.Length + ", ожидалось 5");
                }
                else
                {
                    Expect(problems, "строка главного поля", rows[0], 0.690 * h);
                    Expect(problems, "строка подсказки", rows[1], 0.033 * h);
                    Expect(problems, "зазор подсказка-полоса", rows[2], 0.051 * h);
                    Expect(problems, "строка полосы", rows[3], 0.164 * h);
                }

                var hintBottom = rows.Length >= 2 ? rows[0] + rows[1] : -1.0;
                Expect(problems, "низ строки подсказки", hintBottom, 0.723 * h);
                if (layout.StripZones.Count == 0)
                {
                    problems.Add("нет зон полосы");
                }
                else
                {
                    // в StripZones попадают и цели ряда над карточкой записи (Tag «band-target»,
                    // строка 2 сетки, верх около 0,3 H): полоса — зоны ниже середины площади
                    var strip = layout.StripZones.Where(z => z.Y > 0.5 * h).ToList();
                    if (strip.Count == 0)
                    {
                        problems.Add("нет зон полосы ниже середины площади");
                    }
                    else
                    {
                        var zoneTop = strip.Min(z => z.Y);
                        Expect(problems, "верх зоны полосы", zoneTop, 0.731 * h);
                        if (hintBottom > zoneTop + Px)
                        {
                            problems.Add("низ подсказки " + F(hintBottom) + " ниже верха зоны " + F(zoneTop));
                        }

                        Expect(problems, "зазор подсказка-зона", zoneTop - hintBottom, 0.008 * h);
                    }
                }

                lines.Add(label + ": " + (problems.Count == 0
                    ? "подсказка над зоной полосы"
                    : "нарушения: " + string.Join("; ", problems)));
            }

            Assert.True(lines.Count > 0, "каталог NarrowScreens не дал экранов с полосой");
            Assert.True(lines.All(line => line.Contains("подсказка над зоной полосы")),
                "Окно " + W(width) + ": низ строки подсказки 0,723 H против верха зоны полосы 0,731 H"
                + " (S148, T112z-e4-b): " + Environment.NewLine + string.Join(Environment.NewLine, lines));
        }

        /// <summary>Сравнение с допуском 1 пиксель; нарушение попадает в список проблем.</summary>
        private static void Expect(List<string> problems, string what, double actual, double expected)
        {
            if (Math.Abs(actual - expected) > Px)
            {
                problems.Add(what + " " + F(actual) + ", ожидалось " + F(expected));
            }
        }

        private static string F(double v)
        {
            return v.ToString("0.0", CultureInfo.InvariantCulture);
        }

        private static string W(double width)
        {
            return width.ToString("0", CultureInfo.InvariantCulture);
        }
    }
}
