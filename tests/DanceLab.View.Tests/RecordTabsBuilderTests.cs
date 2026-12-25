// RecordTabsBuilderTests.cs — проверки вкладок класса записей (T111f8sl9): видимость по числу
// карточек, порядок базовые-продвинутые-полные, подсветка выбранной вкладки, команды вкладок.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public sealed class RecordTabsBuilderTests
    {
        [Fact]
        public void Without_cards_no_tabs_are_built()
        {
            Assert.Empty(RecordTabsBuilder.Build(0, 0, 0, classAdvanced: false, classFull: false));
        }

        [Fact]
        public void Basic_tab_shows_count_and_is_selected_for_basic_class()
        {
            var tabs = RecordTabsBuilder.Build(12, 0, 0, classAdvanced: false, classFull: false);
            var tab = Assert.Single(tabs);
            Assert.Equal("Базовые 12", tab.Text);
            Assert.True(tab.Selected);
            Assert.Equal(CommandKind.Press, tab.Kind);
            Assert.Equal(Targets.RecordClassBasic, tab.Target);
        }

        [Fact]
        public void Selected_tab_highlight_follows_class()
        {
            var tabs = RecordTabsBuilder.Build(12, 3, 2, classAdvanced: true, classFull: false);
            Assert.Equal(3, tabs.Count);
            Assert.False(tabs[0].Selected);
            Assert.Equal("Продвинутые 3", tabs[1].Text);
            Assert.True(tabs[1].Selected);
            Assert.False(tabs[2].Selected);
        }

        [Fact]
        public void Full_tab_only_when_full_cards_exist()
        {
            Assert.Empty(RecordTabsBuilder.Build(0, 0, 0, classAdvanced: false, classFull: true));
            var tabs = RecordTabsBuilder.Build(1, 0, 4, classAdvanced: false, classFull: true);
            Assert.Equal(2, tabs.Count);
            Assert.False(tabs[0].Selected);                 // «Базовые» не выбрана при полной вкладке
            Assert.Equal("Полные 4", tabs[1].Text);
            Assert.True(tabs[1].Selected);
        }

        [Fact]
        public void Tabs_are_ordered_basic_advanced_full()
        {
            var tabs = RecordTabsBuilder.Build(2, 3, 4, classAdvanced: false, classFull: false);
            var texts = new List<string>();
            foreach (var tab in tabs)
            {
                texts.Add(tab.Text);
            }

            Assert.Equal(new[] { "Базовые 2", "Продвинутые 3", "Полные 4" }, texts);
        }
    }
}
