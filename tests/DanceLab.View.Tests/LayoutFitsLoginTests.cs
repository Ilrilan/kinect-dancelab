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
    /// <summary>Вход (S74, S76): жесты выключены, целей нет.</summary>
    public class LayoutFitsLoginTests
    {
        // ------------------------------------------------------------------
        // Вход (S74, S76): жесты выключены, целей нет.
        // ------------------------------------------------------------------

        [Fact]
        public void LoginScreen_GesturesOff_NoTargets()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                // таймаут ритуала: подсказка «Встаньте в кадр и повторите» (S111, T109s) —
                // чтобы безоконно проверить шрифты блока входа от высоты площади (T109t5)
                chrome.SetRitual(new RitualState(RitualPhase.TimedOut, 3, 1.0, null, null, true),
                    new ProfileMatch(null, 0.0), string.Empty);
                chrome.Show(PreGameScreen.Login);
            });

            Assert.Null(layout.Chrome.GestureRoot);
            Assert.Equal(0, layout.TotalCount);
            Assert.Equal(0, layout.FieldCount);
            Assert.True(layout.FieldFits);
            // блок входа от высоты площади («Размеры шрифтов», T109t5): заголовок блока
            // («Привет, …», здесь «Не получилось, повторим») 0,04 H, подсказка
            // «Встаньте в кадр и повторите» 0,028 H
            Assert.True(Math.Abs(layout.LoginHeadingFontSize - (0.04 * layout.Height)) < 0.1,
                "заголовок блока входа не 0,04 H: " + layout.LoginHeadingFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(layout.LoginNoteFontSize - (0.028 * layout.Height)) < 0.1,
                "подсказка входа не 0,028 H: " + layout.LoginNoteFontSize.ToString(CultureInfo.InvariantCulture));
        }
    }
}
