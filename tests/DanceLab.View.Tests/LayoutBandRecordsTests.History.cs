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
    /// <summary>Группа «История» и «Что потренировать» файла LayoutBandRecordsTests
    /// (T111f8u7): полоса свёрнута, страницы по пять.</summary>
    public partial class LayoutBandRecordsTests
    {
        // ------------------------------------------------------------------
        // 2. «История» и «Что потренировать»: полоса свёрнута, страницы по пять.
        // ------------------------------------------------------------------

        /// <summary>«История» (S147, T110y3a): полосы нет (поле содержания растянуто, верх
        /// 0), пять карточек страницы по StripMath.Row(5, W, H, paged), кольца индикатора —
        /// по центру вертикали ряда.</summary>
        [Fact]
        public void HistoryScreen_BandCollapsed_RowByFive_IndicatorAtRow()
        {
            var layout = BuildScreen(RootWidth, chrome => DemoHistoryInto(chrome));

            Assert.True(layout.Chrome.IsBandFrame, "«История» в новой рамке");
            Assert.Equal(0, layout.Chrome.BandCount); // полоса свёрнута (T110y3a)
            Assert.Equal(5, layout.RowBounds.Count);
            var slots = StripMath.Row(5, layout.Width, layout.Height, paged: true);
            for (var i = 0; i < layout.RowBounds.Count; i++)
            {
                Assert.True(Math.Abs(layout.RowBounds[i].X - slots[i].X) <= Px,
                    "карточка истории " + i + ": X не из StripMath.Row(5, paged)");
            }

            // поле растянуто: верх поля содержания — 0 (полосы нет)
            Assert.True(Math.Abs(layout.ContentRect.Top) <= Px,
                "поле содержания не растянуто: верх " + layout.ContentRect.Top.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания не показан");
            Assert.True(layout.RowFits, "ряд «Истории» не проходит Fits по BuildStrip");
            Assert.Single(layout.RingRects); // страница 1: кольцо «›»
            var ring = layout.RingRects[0];
            var rowCenterY = (StripMath.RowTopFrac + StripMath.RowHeightFrac / 2.0) * layout.Height;
            Assert.True(Math.Abs((ring.Top + ring.Bottom) / 2.0 - rowCenterY) <= Px,
                "кольцо «Истории» не по центру ряда карточек");
        }

        /// <summary>Листание «Истории» (S147, T110y3a): страница 2 несёт следующие пять
        /// попыток, возврат — на первую со свежими сверху (S5).</summary>
        [Fact]
        public void HistoryScreen_TurnPage_SecondPage_AndBack()
        {
            var page2 = BuildScreen(RootWidth, chrome =>
            {
                DemoHistoryInto(chrome);
                chrome.TurnPage(1);
            });

            Assert.Equal(1, page2.Chrome.HistoryPage);
            Assert.Equal(5, page2.Chrome.HistoryRowTexts.Count);
            var page1 = BuildScreen(RootWidth, chrome =>
            {
                DemoHistoryInto(chrome);
                chrome.TurnPage(1);
                chrome.TurnPage(-1);
            });
            Assert.Equal(0, page1.Chrome.HistoryPage);
            Assert.Equal(5, page1.Chrome.HistoryRowTexts.Count);
            // новые сверху (S5): первая строка первой страницы — самая свежая попытка
            Assert.True(page1.Chrome.HistoryRowTexts[0].IndexOf("Локинг · базовая связка 5", StringComparison.Ordinal) >= 0,
                "первая строка истории не самая свежая: " + page1.Chrome.HistoryRowTexts[0]);
        }

        /// <summary>«Что потренировать» (S147, T110y3a): полоса свёрнута, страница 1 — пять
        /// карточек из десяти, индикатор листания показан.</summary>
        [Fact]
        public void NextUpScreen_BandCollapsed_RowByFive()
        {
            var layout = BuildScreen(RootWidth, chrome => ManyRecommendationsInto(chrome));

            Assert.True(layout.Chrome.IsBandFrame, "«Что потренировать» в новой рамке");
            Assert.Equal(0, layout.Chrome.BandCount);
            Assert.Equal(5, layout.RowBounds.Count);
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания не показан");
            Assert.True(layout.RowFits, "ряд «Что потренировать» не проходит Fits по BuildStrip");
        }

        /// <summary>«История» с демо-историей 22 попыток (S68, S147): пять страниц по пять.</summary>
        private static void DemoHistoryInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            chrome.SetHistory(DemoHistory.Build());
            chrome.Show(PreGameScreen.History);
        }

        /// <summary>«Что потренировать» с десятью вариантами (SetRecommendations, как окно;
        /// правилами ядра столько не даётся — состояние проверяет раскладку полной страницы).</summary>
        private static void ManyRecommendationsInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                Path.Combine(Path.GetTempPath(), "dancelab-tests-no-data"));
            var refs = new List<DanceRef>();
            foreach (var entry in catalog)
            {
                refs.Add(new DanceRef(entry.Seq, entry.GenreCode, entry.GenreName, entry.Advanced,
                    entry.Full, entry.TypeNo, entry.Stats?.DurationSec ?? 0.0,
                    entry.Full ? (entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo) : entry.GenreName));
            }

            chrome.SetHistory(DemoHistory.Build());
            var picks = new List<Recommendation>();
            for (var i = 0; i < 10; i++)
            {
                picks.Add(new Recommendation(refs[i % refs.Count].Seq,
                    RecommendationReason.Progress, 0.6 + 0.02 * i, 3));
            }

            chrome.SetRecommendations(picks, refs);
            chrome.SetAdvice("Совет по правилам: станцуйте первый вариант", null);
            chrome.Show(PreGameScreen.NextUp);
        }
    }
}
