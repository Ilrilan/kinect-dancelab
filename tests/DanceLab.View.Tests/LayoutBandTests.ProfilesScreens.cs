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
        /// <summary>«Кто играет» с листанием (S147, T110y2): страницы по пять, поля 88,14 и
        /// кнопка 209,4, индикатор листания показан; «Новый профиль» на последней странице.</summary>
        [Fact]
        public void ProfilesScreen_PagedBand_ByStripMath()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                PagedProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profiles);
            });

            Assert.True(layout.Chrome.IsBandFrame, "«Кто играет» в новой рамке");
            Assert.Equal(5, layout.BandBounds.Count);
            var slots = StripMath.Slots(5, layout.Width, layout.Height, true);
            Assert.True(Math.Abs(layout.BandBounds[0].X - 0.113 * layout.Height) <= Px,
                "поле листаемой полосы " + layout.BandBounds[0].X.ToString("0.00", CultureInfo.InvariantCulture)
                + ", ожидалось 88,14");
            Assert.True(Math.Abs(layout.BandBounds[0].Width - 209.4) <= Px,
                "кнопка «Кто играет» шириной " + layout.BandBounds[0].Width.ToString("0.00", CultureInfo.InvariantCulture)
                + ", ожидалось 209,4");
            for (var i = 0; i < layout.BandBounds.Count; i++)
            {
                Assert.True(Math.Abs(layout.BandBounds[i].X - slots[i].X) <= Px,
                    "кнопка " + i + " «Кто играет»: X не из StripMath.Slots(5, paged)");
            }

            Assert.True(layout.StripFits, "полоса «Кто играет» не проходит Fits по BuildStrip");
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания не показан");
            // «Новый профиль» на последней (третьей) странице
            var last = BuildScreen(RootWidth, chrome =>
            {
                PagedProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profiles);
                chrome.TurnPage(2);
            });
            // десять профилей и «Новый профиль» последней — страницы 5, 5 и «Новый профиль»
            Assert.Single(last.BandBounds);
            Assert.True(last.Names.Contains("Новый профиль"),
                "«Новый профиль» не найден на последней странице: " + string.Join(", ", last.Names));
        }

        /// <summary>«Удалить» (S147, T110y2): полоса из двух «Удалить», «Отмена» — кнопки 390
        /// по центру; текст подтверждения в поле содержания, целей четыре с шапкой.</summary>
        [Fact]
        public void ProfileDeleteScreen_TwoBandButtons_Centered390()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profile);
                chrome.OpenProfileDelete();
            });

            Assert.True(layout.Chrome.IsBandFrame, "«Удалить» в новой рамке");
            Assert.Equal(2, layout.BandBounds.Count);
            foreach (var bound in layout.BandBounds)
            {
                Assert.True(Math.Abs(bound.Width - 390.0) <= Px,
                    "кнопка «Удалить» шириной " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось 390");
            }

            var leftMargin = layout.BandBounds[0].X;
            var rightMargin = layout.Width - (layout.BandBounds[1].X + layout.BandBounds[1].Width);
            Assert.True(Math.Abs(leftMargin - rightMargin) <= Px,
                "полоса из двух не по центру: слева " + leftMargin.ToString("0.00", CultureInfo.InvariantCulture)
                + ", справа " + rightMargin.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.Equal(5, layout.AllBounds.Count); // две плашки шапки и две кнопки
            Assert.True(layout.StripFits, "полоса «Удалить» не проходит Fits по BuildStrip");
        }

        /// <summary>Хранилище из десяти профилей (S147): страницы с листанием, как в LayoutFitsTests.</summary>
        private static void PagedProfilesInto(PreGameChrome chrome)
        {
            var names = new[] { "Аня", "Борис", "Вера", "Глеб", "Даша", "Егор", "Женя", "Игорь", "Лена", "Миша" };
            var profiles = new List<UserProfile>();
            foreach (var name in names)
            {
                profiles.Add(UserProfile.Create(name, "#FFC24A",
                    new DateTime(2026, 12, 15, 10, 40, 0, DateTimeKind.Utc)));
            }

            chrome.SetProfiles(new ProfileStoreState(profiles, profiles[0].Id));
        }
    }
}
