// T111f8sl16: безоконные проверки подвида карточки результатов FinalCard
// (specs/player/trial-architecture.md, задача T111f8 «Размеры файлов»): построение
// даёт скрытый планшет; SetSingle заполняет одиночный вариант и прячет вариант вдвоём;
// SetDuo заполняет колонки и длительность, колонок меньше двух — пустые строки.
// Поток STA (StaRunner), окно не создаётся — как в ProgressTrackTests.

using System;
using System.Windows;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид карточки результатов (T111f8sl16): построение, SetSingle, SetDuo.</summary>
    public class FinalCardTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<FinalCard> body)
        {
            StaRunner.Run(() =>
            {
                var card = new FinalCard();
                card.Build();
                body(card);
            });
        }

        /// <summary>(а) Построение даёт скрытый планшет (S55): одиночный вариант в нём;
        /// карточку показывает только вид, переключение вариантов ведут SetSingle и SetDuo.</summary>
        [Fact]
        public void Build_GivesCollapsedPlate()
        {
            Run((card) =>
            {
                Assert.Equal(Visibility.Collapsed, card.Plate.Visibility);
                Assert.Equal(Visibility.Visible, card.SingleStack.Visibility);
            });
        }

        /// <summary>(б) SetSingle заполняет заголовок, число, статистику и размер числа;
        /// вариант вдвоём убирается (T107d).</summary>
        [Fact]
        public void SetSingle_FillsTexts_AndHidesDuo()
        {
            Run((card) =>
            {
                card.SetDuo(new[]
                {
                    new GameChrome.DuoFinalColumn { Name = "Аня", Big = "81%" },
                    new GameChrome.DuoFinalColumn { Name = "Оля", Big = "64%" },
                }, "3:21");

                card.SetSingle("Попытка пройдена", "88", "итог 88% · ошибки 1", 72);
                Assert.Equal("Попытка пройдена", card.SingleTitle.Text);
                Assert.Equal("88", card.SingleBig.Text);
                Assert.Equal(72, card.SingleBig.FontSize, 5);
                Assert.Equal("итог 88% · ошибки 1", card.SingleStats.Text);
                Assert.Equal(Visibility.Visible, card.SingleStack.Visibility);
                Assert.Equal(Visibility.Collapsed, card.DuoRoot.Visibility);
            });
        }

        /// <summary>(в) SetDuo заполняет две колонки и общую длительность; одиночный
        /// вариант скрыт (trial-duel, раздел 4 «Итог», T107d).</summary>
        [Fact]
        public void SetDuo_FillsColumns_AndDuration()
        {
            Run((card) =>
            {
                card.SetDuo(new[]
                {
                    new GameChrome.DuoFinalColumn { Name = "Аня", Big = "81%" },
                    new GameChrome.DuoFinalColumn { Name = "Оля", Big = "64%" },
                }, "3:21");

                Assert.Equal("Аня", card.ColumnName(0));
                Assert.Equal("81%", card.ColumnBig(0));
                Assert.Equal("Оля", card.ColumnName(1));
                Assert.Equal("64%", card.ColumnBig(1));
                Assert.Equal("3:21", card.DuoDurationText.Text);
                Assert.Equal(Visibility.Visible, card.DuoRoot.Visibility);
                Assert.Equal(Visibility.Collapsed, card.SingleStack.Visibility);
            });
        }

        /// <summary>(г) SetDuo с одной колонкой: вторая колонка — пустые строки (T107d).</summary>
        [Fact]
        public void SetDuo_MissingColumn_GivesEmpty()
        {
            Run((card) =>
            {
                card.SetDuo(new[]
                {
                    new GameChrome.DuoFinalColumn { Name = "Аня", Big = "81%" },
                }, "0:00");

                Assert.Equal("Аня", card.ColumnName(0));
                Assert.Equal(string.Empty, card.ColumnName(1));
                Assert.Equal(string.Empty, card.ColumnBig(1));
                Assert.Equal("0:00", card.DuoDurationText.Text);
            });
        }
    }
}
