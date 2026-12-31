// T111f8sl34: безоконные проверки подвида показа итоговой карточки и полосы итогов
// (specs/player/player.md, S55, S151, T110y4): построение даёт скрытые карточку и полосу;
// Show и ShowDuo показывают их и зовут три действия вида (скрыть индикатор позы остановки,
// обновить таблетку «Пауза», правило нижней полосы HUD); title null прячет. Поток STA
// (StaRunner), окно не создаётся — как в PausePillViewTests.

using System;
using System.Collections.Generic;
using System.Windows;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид показа итогов (T111f8sl34): показ, скрытие и флаг итогов.</summary>
    public class FinalResultsViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<FinalResultsView> body)
        {
            StaRunner.Run(() =>
            {
                var view = new FinalResultsView(
                    hideStopPose: () => { },
                    updatePausePill: () => { },
                    updateBottomVisibility: () => { });
                body(view);
            });
        }

        /// <summary>(а) Построение: карточка и полоса скрыты, флаг итогов снят (S55, S151).</summary>
        [Fact]
        public void Build_GivesCollapsedCardAndBand()
        {
            Run(view =>
            {
                Assert.Equal(Visibility.Collapsed, view.Card.Visibility);
                Assert.Equal(Visibility.Collapsed, view.BandRoot.Visibility);
                Assert.False(view.Shown);
            });
        }

        /// <summary>(б) Показ итога: карточка и полоса видны, флаг поднят, все три действия
        /// вида выполнены по одному разу (S55, S151, T110y4).</summary>
        [Fact]
        public void Show_ShowsCardAndBand_AndFiresActions()
        {
            RunWithCounters((view, stopHides, pillUpdates, bottomUpdates) =>
            {
                view.Show("Трек пройден", "88%", "ошибки 2");
                Assert.Equal(Visibility.Visible, view.Card.Visibility);
                Assert.Equal(Visibility.Visible, view.BandRoot.Visibility);
                Assert.True(view.Shown);
                Assert.Equal(1, stopHides[0]);
                Assert.Equal(1, pillUpdates[0]);
                Assert.Equal(1, bottomUpdates[0]);
            });
        }

        /// <summary>(в) Title null прячет карточку и полосу, флаг снят (S55).</summary>
        [Fact]
        public void Show_NullTitle_HidesCardAndBand()
        {
            RunWithCounters((view, stopHides, pillUpdates, bottomUpdates) =>
            {
                view.Show("Трек пройден", "88%", "ошибки 2");
                view.Show(null, null, null);
                Assert.Equal(Visibility.Collapsed, view.Card.Visibility);
                Assert.Equal(Visibility.Collapsed, view.BandRoot.Visibility);
                Assert.False(view.Shown);
                Assert.Equal(2, pillUpdates[0]);
                Assert.Equal(2, bottomUpdates[0]);
            });
        }

        /// <summary>(г) Итог вдвоём: колонки заполнены, полоса видна (duel, раздел 4, T107d).</summary>
        [Fact]
        public void ShowDuo_ShowsColumnsAndBand()
        {
            Run(view =>
            {
                view.ShowDuo(new List<GameChrome.DuoFinalColumn>
                {
                    new GameChrome.DuoFinalColumn { Name = "Аня", Title = "Трек пройден", Big = "88%", Stats = "ошибки 2" },
                    new GameChrome.DuoFinalColumn { Name = "Борис", Title = "Трек закончен", Big = "75%", Stats = "ошибки 5" },
                }, "3:20");
                Assert.Equal(Visibility.Visible, view.Card.Visibility);
                Assert.Equal(Visibility.Visible, view.BandRoot.Visibility);
                Assert.True(view.Shown);
                Assert.Equal("Аня", view.ColumnName(0));
                Assert.Equal("75%", view.ColumnBig(1));
            });
        }

        /// <summary>(д) Раскладка полосы от игровой площади: высота (0,033 + зазор
        /// StripMath.BandGapFrac + 0,164 + 0,062) H (S151; ревью T112z-e5-c) — нулевой
        /// размер игнорируется, положительный задаёт высоту.</summary>
        [Fact]
        public void Layout_SizesBandFromArea()
        {
            Run(view =>
            {
                view.Layout(0, 0);
                Assert.Equal(Visibility.Collapsed, view.BandRoot.Visibility);
                view.Layout(800, 780);
                Assert.Equal((0.033 + StripMath.BandGapFrac + StripMath.BandHeightFrac + 0.062) * 780, view.BandRoot.Height, 2);
            });
        }

        /// <summary>Вариант Run с доступом к счётчикам действий вида внутри проверки.</summary>
        private static void RunWithCounters(Action<FinalResultsView, int[], int[], int[]> body)
        {
            StaRunner.Run(() =>
            {
                var stopHides = new[] { 0 };
                var pillUpdates = new[] { 0 };
                var bottomUpdates = new[] { 0 };
                var view = new FinalResultsView(
                    hideStopPose: () => stopHides[0]++,
                    updatePausePill: () => pillUpdates[0]++,
                    updateBottomVisibility: () => bottomUpdates[0]++);
                body(view, stopHides, pillUpdates, bottomUpdates);
            });
        }
    }
}
