// StylesGridModelTests.cs — проверки страницы экрана «Стиль» (T111f8sl9): число страниц,
// срез страницы в порядке GenreOrder, подсветка выбранного стиля, команды Record.Genre,
// последняя страница и страница за границей.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public sealed class StylesGridModelTests
    {
        [Fact]
        public void Nineteen_styles_make_four_pages_of_five()
        {
            Assert.Equal(19, RecordCatalog.GenreOrder.Length);
            Assert.Equal(4, StylesGridModel.PageCount(5));
        }

        [Fact]
        public void Page_count_rounds_up()
        {
            Assert.Equal(4, StylesGridModel.PageCount(6));  // 19 стилей по 6 на страницу
            Assert.Equal(1, StylesGridModel.PageCount(25));
        }

        [Fact]
        public void Items_show_page_slice_with_selected_style()
        {
            var page = StylesGridModel.Items(1, 5, "MH");
            Assert.Equal(new[] { "LA-стиль", "Локинг", "Поп", "Средний хип-хоп", "Хаус" }, page.Titles);
            Assert.Equal("Средний хип-хоп", page.SelectedTitle);
            Assert.False(page.Items[0].Selected);
            Assert.True(page.Items[3].Selected);            // «MH» четвёртая на странице: LH, LO, PO, MH
        }

        [Fact]
        public void Items_carry_record_genre_command()
        {
            var page = StylesGridModel.Items(0, 5, "JB");
            Assert.All(page.Items, item => Assert.Equal(DanceLab.Core.Flow.CommandKind.Press, item.Kind));
            Assert.Equal(DanceLab.Core.Flow.Targets.RecordGenre("JB"), page.Items[0].Target);
            Assert.True(page.Items[0].Selected);            // выбранный стиль первой на странице
            Assert.Equal("Балетный джаз", page.SelectedTitle);
        }

        [Fact]
        public void Last_page_has_remaining_styles_without_selection()
        {
            var page = StylesGridModel.Items(3, 5, "LO");
            Assert.Equal(4, page.Titles.Count);             // 19: страницы 5, 5, 5, 4
            Assert.Equal(new[] { "Классический джаз", "Чарльстон", "Тэп", "Свободный стиль" }, page.Titles);
            Assert.Null(page.SelectedTitle);                // «LO» на последней странице нет
        }

        [Fact]
        public void Page_beyond_the_last_is_empty()
        {
            var page = StylesGridModel.Items(9, 5, "LO");
            Assert.Empty(page.Titles);
            Assert.Empty(page.Items);
            Assert.Null(page.SelectedTitle);
        }
    }
}
