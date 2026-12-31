// RecordCardRowTests.cs — ряд целей над карточкой записи без окна (T111f8sl26, S145, T110y2):
// «Один»/«Вдвоём» при парном запуске, «‹»/«›» вокруг «Исполнение N из M» при нескольких
// исполнениях, отсутствие ряда целей при одном исполнении, выключение кнопок по краям списка.
// WPF-элементы требуют STA: факты через StaRunner, окно не создаётся.
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordCardRowTests
    {
        private static RecordEntry Entry(string dancer)
        {
            return new RecordEntry("gLO_sBM_cAll_d" + dancer, "LO", advanced: false, typeNo: "14", source: "smpl", dancer: dancer);
        }

        [Fact]
        public void Build_DuoRowShowsPlayersCount()
        {
            StaRunner.Run(() =>
            {
                var (items, prev, next) = RecordCardRow.Build(true, 1, new List<RecordEntry>(), null, 700.0);

                Assert.Equal(2, items.Count);
                Assert.Equal("Один", items[0].Text);
                Assert.True(items[0].Selected);
                Assert.Equal("Вдвоём", items[1].Text);
                Assert.False(items[1].Selected);
                Assert.Equal(-1, prev);
                Assert.Equal(-1, next);
            });
        }

        [Fact]
        public void Build_DuoRowMarksSecondPlayer()
        {
            StaRunner.Run(() =>
            {
                var (items, _, _) = RecordCardRow.Build(true, 2, new List<RecordEntry>(), null, 700.0);

                Assert.False(items[0].Selected);
                Assert.True(items[1].Selected);
            });
        }

        [Fact]
        public void Build_SingleTakeBuildsNoRow()
        {
            StaRunner.Run(() =>
            {
                var takes = new List<RecordEntry> { Entry("02") };

                var (items, prev, next) = RecordCardRow.Build(false, 2, takes, takes[0], 700.0);

                Assert.Empty(items); // одного исполнения: ряда целей нет, карточка внизу поля
                Assert.Equal(-1, prev);
                Assert.Equal(-1, next);
            });
        }

        [Fact]
        public void Build_TakesRowArrowsAroundLabel()
        {
            StaRunner.Run(() =>
            {
                var takes = new List<RecordEntry> { Entry("02"), Entry("10"), Entry("11") };

                var (items, prev, next) = RecordCardRow.Build(false, 2, takes, takes[1], 700.0);

                Assert.Equal(4, items.Count);
                Assert.Equal(string.Empty, items[0].Text); // слот 1 пуст: «‹» стоит в слоте 2
                Assert.Equal("‹ Предыдущее", items[1].Text);
                Assert.Equal("Следующее ›", items[3].Text);
                Assert.Equal(1, prev);
                Assert.Equal(3, next);
                var label = Assert.IsType<TextBlock>(items[2].View);
                Assert.Equal("Исполнение 2 из 3", label.Text);
            });
        }

        [Fact]
        public void ApplySteps_DisablesArrowsAtEdges()
        {
            StaRunner.Run(() =>
            {
                var takes = new List<RecordEntry> { Entry("02"), Entry("10"), Entry("11") };
                var prev = new Button();
                var next = new Button();

                RecordCardRow.ApplySteps(takes, takes[0], prev, next);
                Assert.False(prev.IsEnabled);
                Assert.Equal(0.4, prev.Opacity);
                Assert.True(next.IsEnabled);
                Assert.Equal(1.0, next.Opacity);

                RecordCardRow.ApplySteps(takes, takes[2], prev, next);
                Assert.False(next.IsEnabled);
                Assert.Equal(0.4, next.Opacity);
                Assert.True(prev.IsEnabled);
                Assert.Equal(1.0, prev.Opacity);
            });
        }
    }
}
