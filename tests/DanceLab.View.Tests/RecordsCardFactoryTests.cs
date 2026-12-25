// RecordsCardFactoryTests.cs — проверки карточки записи на «Записях» (T111f8sl9): состав
// карточки, название в две строки, прочерк длительности без Stats, длительность и сложность
// через подставленные делегаты, команда Record.Open. WPF-элементы строятся в StaRunner.

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public sealed class RecordsCardFactoryTests
    {
        private static RecordEntry Entry()
        {
            return new RecordEntry("gLO_sBM_cAll_d14", "LO", advanced: false, typeNo: "14", source: "smpl");
        }

        private static (RecordsCardFactory factory, List<double> durations, List<int?> stars) Factory()
        {
            var durations = new List<double>();
            var stars = new List<int?>();
            var factory = new RecordsCardFactory(
                seconds => { durations.Add(seconds); return "42 сек"; },
                difficulty => { stars.Add(difficulty); return new Border(); });
            return (factory, durations, stars);
        }

        [Fact]
        public void Create_returns_border_with_body_of_three_parts()
        {
            StaRunner.Run(() =>
            {
                var card = Factory().factory.Create(Entry(), "Связка 14");
                var border = Assert.IsType<Border>(card);
                var body = Assert.IsType<StackPanel>(border.Child);
                Assert.Equal(3, body.Children.Count);
                Assert.Equal(System.Windows.Input.Cursors.Hand, border.Cursor);
            });
        }

        [Fact]
        public void Title_label_wraps_in_two_lines_with_tooltip()
        {
            StaRunner.Run(() =>
            {
                var card = Factory().factory.Create(Entry(), "Связка 14");
                var body = (StackPanel)((Border)card).Child;
                var title = Assert.IsType<TextBlock>(body.Children[0]);
                Assert.Equal("Связка 14", title.Text);
                Assert.Equal(TextWrapping.Wrap, title.TextWrapping);
                Assert.Equal(TextAlignment.Center, title.TextAlignment);
                Assert.Equal("Связка 14", title.ToolTip);
            });
        }

        [Fact]
        public void Without_stats_duration_is_dash_and_formatter_unused()
        {
            StaRunner.Run(() =>
            {
                var entry = Entry();
                entry.Track = null;                         // эталон не читается: Stats останется null
                var parts = Factory();
                var body = (StackPanel)((Border)parts.factory.Create(entry, "Связка 14")).Child;
                var duration = Assert.IsType<TextBlock>(body.Children[1]);
                Assert.Equal("—", duration.Text);
                Assert.Empty(parts.durations);
            });
        }

        [Fact]
        public void With_stats_duration_comes_from_formatter()
        {
            StaRunner.Run(() =>
            {
                var entry = Entry();
                entry.Stats = new TrackStats(42.5, 0.0, 0.0, 0.0, 0.0);
                var parts = Factory();
                var body = (StackPanel)((Border)parts.factory.Create(entry, "Связка 14")).Child;
                var duration = Assert.IsType<TextBlock>(body.Children[1]);
                Assert.Equal("42 сек", duration.Text);
                Assert.Equal(new List<double> { 42.5 }, parts.durations);
            });
        }

        [Fact]
        public void Stars_receive_difficulty_of_stats()
        {
            StaRunner.Run(() =>
            {
                var entry = Entry();
                var stats = new TrackStats(30.0, 0.0, 0.0, 0.0, 0.0);
                entry.Stats = stats;
                var parts = Factory();
                var body = (StackPanel)((Border)parts.factory.Create(entry, "Связка 14")).Child;
                Assert.IsType<Border>(body.Children[2]);
                Assert.Equal(new List<int?> { stats.Difficulty(DifficultyScale.Default) }, parts.stars);
            });
        }

        [Fact]
        public void Card_carries_record_open_command()
        {
            StaRunner.Run(() =>
            {
                var entry = Entry();
                entry.Track = null;
                var card = Factory().factory.Create(entry, "Связка 14");
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(card));
                Assert.Equal(Targets.RecordOpen(entry.Seq), FlowDecl.GetTarget(card));
            });
        }
    }
}
