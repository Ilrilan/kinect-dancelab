using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class LayoutBandTests
    {
        // ------------------------------------------------------------------
        // 1. Главное меню: полоса из шести по счёту «Считалки» — заполнена
        // до предела шести полосных целей кнопкой «Настройки» (T110y1, T110ae3).
        // ------------------------------------------------------------------

        [Fact]
        public void MenuScreen_BandButtons_ByStripMath()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Menu);
            });

            Assert.True(layout.Chrome.IsBandFrame, "главное меню в новой рамке");
            Assert.Equal(6, layout.BandBounds.Count);
            var slots = StripMath.Slots(6, layout.Width, layout.Height, false);
            var expectedX = new[] { 35.88, 246.39, 456.90, 667.41, 877.92, 1088.43 };
            for (var i = 0; i < layout.BandBounds.Count; i++)
            {
                var bound = layout.BandBounds[i];
                Assert.True(Math.Abs(bound.X - expectedX[i]) <= Px,
                    "кнопка " + i + " меню: X " + bound.X.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось " + expectedX[i].ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(bound.X - slots[i].X) <= Px,
                    "кнопка " + i + " меню: X не из StripMath.Slots");
                Assert.True(Math.Abs(bound.Width - slots[i].Width) <= Px,
                    "кнопка " + i + " меню: ширина " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось " + slots[i].Width.ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(bound.Y - StripMath.BandTopFrac * layout.Height) <= Px,
                    "кнопка " + i + " меню: верх " + bound.Y.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидался 0,774 H");
                Assert.True(Math.Abs(bound.Height - StripMath.BandHeightFrac * layout.Height) <= Px,
                    "кнопка " + i + " меню: высота " + bound.Height.ToString("0.00", CultureInfo.InvariantCulture));
            }

            // полоса не ниже 0,774 H: верх всех кнопок полосы
            Assert.True(layout.BandBounds.All(b => b.Y >= StripMath.BandTopFrac * layout.Height - Px),
                "кнопки полосы выше 0,774 H");

            // Fits по зонам полосы (BuildStrip)
            Assert.True(layout.StripFits, "полоса главного меню не проходит Fits по BuildStrip");

            // целей на меню: 7 — плашка профиля в шапке и шесть кнопок полосы («‹ Назад»
            // в шапке меню нет, S142); полоса заполнена до предела шести (T110ae3)
            Assert.Equal(7, layout.AllBounds.Count);
        }
    }
}
