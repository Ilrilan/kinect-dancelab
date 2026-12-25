using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutBandRecordsHelpers;

namespace DanceLab.View.Tests
{
    /// <summary>Группа «Экраны показа» файла LayoutBandRecordsTests (T111f8u7):
    /// предложение показа и «Показ закончен».</summary>
    public partial class LayoutBandRecordsTests
    {
        /// <summary>Предложение показа (S106, T110y3a): вопрос в поле содержания по центру,
        /// полоса из двух — «Посмотреть» (подсвечена, первая) и «Сразу танцевать».</summary>
        [Fact]
        public void PreviewOfferScreen_TwoBandButtons_QuestionInContent()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.PreviewOffer);
            });

            Assert.True(layout.Chrome.IsBandFrame, "предложение показа в новой рамке");
            Assert.Equal(2, layout.BandBounds.Count);
            Assert.Empty(layout.RowBounds);
            var slots = StripMath.Slots(2, layout.Width, layout.Height, false);
            for (var i = 0; i < layout.BandBounds.Count; i++)
            {
                Assert.True(Math.Abs(layout.BandBounds[i].X - slots[i].X) <= Px,
                    "кнопка предложения " + i + ": X не из StripMath.Slots(2)");
                Assert.True(Math.Abs(layout.BandBounds[i].Y - StripMath.BandTopFrac * layout.Height) <= Px,
                    "кнопка предложения " + i + ": верх не 0,774 H");
            }

            Assert.True(layout.StripFits, "полоса предложения показа не проходит Fits по BuildStrip");
            Assert.True(layout.ContentChildCount > 0,
                "вопрос не в поле содержания");
        }

        /// <summary>«Показ закончен» (S106, T110y3a): карточка в поле содержания, полоса из
        /// двух — «Танцевать» (первая, подсвечена) и «К трекам».</summary>
        [Fact]
        public void PreviewDoneScreen_TwoBandButtons_CardInContent()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.PreviewDone);
            });

            Assert.True(layout.Chrome.IsBandFrame, "«Показ закончен» в новой рамке");
            Assert.Equal(2, layout.BandBounds.Count);
            Assert.True(layout.Chrome.BandTitles[0] == "Танцевать"
                    && layout.Chrome.BandTitles[1] == "К трекам",
                "полоса «Показа закончен» не «Танцевать» + «К трекам»: " + string.Join(", ", layout.Chrome.BandTitles));
            Assert.True(layout.HasContentBorder, "карточка «Показ закончен» не найдена в поле содержания");
            Assert.True(layout.StripFits, "полоса «Показа закончен» не проходит Fits по BuildStrip");
        }
    }
}
