// T111f8sl34: безоконные проверки подвида строк зон игрового экрана (specs/player/player.md,
// trial-duel, S5-S8, T107e, T107f): строка «имя NN%» — имя цветом текста, процент цветом
// и начертанием процента шапки, одной строкой; без оценки — прочерк; подсказка «игрока
// не видно» скрыта по умолчанию и показывается SetZoneLost. Строка зоны набрана фрагментами
// Run (имя и процент разными цветами): текст читают по Inlines, TextBlock.Text не
// синхронизируется с Inlines. Поток STA (StaRunner), окно не создаётся.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид строк зон (T111f8sl34): построение, заполнение и подсказки зон.</summary>
    public class DuelZoneViewsTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<DuelZoneViews> body)
        {
            StaRunner.Run(() => body(new DuelZoneViews()));
        }

        /// <summary>Текст строки зоны по фрагментам Run: имя и процент — разные фрагменты.</summary>
        private static string LineText(DuelZoneViews views, int index)
        {
            var text = string.Empty;
            foreach (var inline in ((TextBlock)views.ZoneScoreElement(index)).Inlines)
            {
                if (inline is Run run)
                {
                    text += run.Text;
                }
            }

            return text;
        }

        /// <summary>(а) Построение: строка зоны без оценки — прочерк; элемент строки —
        /// TextBlock 20 по центру; подсказка зоны скрыта и не ловит клики.</summary>
        [Fact]
        public void Build_GivesDashLineAndHiddenHint()
        {
            Run(views =>
            {
                Assert.Equal(" —", LineText(views, 0));
                var block = (TextBlock)views.ZoneScoreElement(0);
                Assert.Equal(20, block.FontSize);
                Assert.Equal(HorizontalAlignment.Center, block.HorizontalAlignment);
                var hint = (Border)views.ZoneHintElement(0);
                Assert.Equal(Visibility.Collapsed, hint.Visibility);
                Assert.False(hint.IsHitTestVisible);
                Assert.Equal("игрока не видно", ((TextBlock)hint.Child).Text);
            });
        }

        /// <summary>(б) Строка зоны с оценкой: «имя NN%», имя и процент отдельными фрагментами.</summary>
        [Fact]
        public void SetZoneScore_ShowsNameAndPercent()
        {
            Run(views =>
            {
                views.SetZoneScore(0, "Аня", true, 0.834);
                Assert.Equal("Аня 83%", LineText(views, 0));
                Assert.Equal(2, ((TextBlock)views.ZoneScoreElement(0)).Inlines.Count);
            });
        }

        /// <summary>(в) Без оценки — прочерк после имени (T107e).</summary>
        [Fact]
        public void SetZoneScore_WithoutScore_ShowsDash()
        {
            Run(views =>
            {
                views.SetZoneScore(0, "Аня", false, 0.834);
                Assert.Equal("Аня —", LineText(views, 0));
            });
        }

        /// <summary>(г) Бегущий процент округляется до целого (0,5 → «50%»).</summary>
        [Fact]
        public void SetZoneScore_RoundsPercent()
        {
            Run(views =>
            {
                views.SetZoneScore(0, "Вера", true, 0.5);
                Assert.Equal("Вера 50%", LineText(views, 0));
            });
        }

        /// <summary>(д) Зоны независимы: заполнение первой не трогает вторую.</summary>
        [Fact]
        public void Zones_AreIndependent()
        {
            Run(views =>
            {
                views.SetZoneScore(0, "Аня", true, 0.834);
                Assert.Equal(" —", LineText(views, 1));
                views.SetZoneLost(1, true);
                Assert.Equal(Visibility.Visible, ((Border)views.ZoneHintElement(1)).Visibility);
                Assert.Equal(Visibility.Collapsed, ((Border)views.ZoneHintElement(0)).Visibility);
            });
        }

        /// <summary>(е) Подсказка зоны: SetZoneLost показывает и прячет (S8, T107f).</summary>
        [Fact]
        public void SetZoneLost_TogglesHint()
        {
            Run(views =>
            {
                views.SetZoneLost(0, true);
                Assert.Equal(Visibility.Visible, ((Border)views.ZoneHintElement(0)).Visibility);
                views.SetZoneLost(0, false);
                Assert.Equal(Visibility.Collapsed, ((Border)views.ZoneHintElement(0)).Visibility);
            });
        }
    }
}
