// T111f8sd6: безоконные проверки состояния листания экрана положений паузы
// PauseCameraPager (вынесено из PauseCameraScreens, T111f8 «Размеры файлов»):
// счёт страниц по пяти положений и угловой странице, шаг листания в границах
// и за границей, сброс на первую страницу, флаг «полоса листаемая». Без WPF.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Состояние листания PauseCameraPager (T111f8sd6): по факту на правило —
    /// счёт страниц, листание в границах и за границей, сброс на первую, флаг полосы.</summary>
    public class PauseCameraPagerTests
    {
        /// <summary>(а) Девять положений и угловая страница — две страницы (S146, T110y2).</summary>
        [Fact]
        public void PagesCount_NinePositionsWithCorner_ReturnsTwo() =>
            Assert.Equal(2, new PauseCameraPager().PagesCount(9));

        /// <summary>(б) Четыре положения — одна страница.</summary>
        [Fact]
        public void PagesCount_FourPositions_ReturnsOne() =>
            Assert.Equal(1, new PauseCameraPager().PagesCount(4));

        /// <summary>(в) Шаг вперёд в границах — страница меняется, признак true (S146).</summary>
        [Fact]
        public void TryTurn_ForwardWithinCount_MovesPageAndReturnsTrue()
        {
            var pager = new PauseCameraPager();
            Assert.True(pager.TryTurn(1, 2));
            Assert.Equal(1, pager.Page);
        }

        /// <summary>(г) Шаг назад в границах — страница возвращается (S146).</summary>
        [Fact]
        public void TryTurn_BackwardWithinCount_MovesPageBackAndReturnsTrue()
        {
            var pager = new PauseCameraPager();
            Assert.True(pager.TryTurn(1, 2));
            Assert.True(pager.TryTurn(-1, 2));
            Assert.Equal(0, pager.Page);
        }

        /// <summary>(д) Шаг вперёд за последней страницей — ничего, страница прежняя (S146).</summary>
        [Fact]
        public void TryTurn_ForwardAtLastPage_ReturnsFalseAndKeepsPage()
        {
            var pager = new PauseCameraPager();
            Assert.True(pager.TryTurn(1, 2));
            Assert.False(pager.TryTurn(1, 2));
            Assert.Equal(1, pager.Page);
        }

        /// <summary>(е) Шаг назад на первой странице — ничего, страница нулевая (S146).</summary>
        [Fact]
        public void TryTurn_BackwardAtFirstPage_ReturnsFalse()
        {
            var pager = new PauseCameraPager();
            Assert.False(pager.TryTurn(-1, 2));
            Assert.Equal(0, pager.Page);
        }

        /// <summary>(ж) Сброс на первую страницу после листания (вход на экран, T110y2).</summary>
        [Fact]
        public void ResetToFirst_AfterTurn_PageIsZero()
        {
            var pager = new PauseCameraPager();
            pager.TryTurn(1, 2);
            pager.ResetToFirst();
            Assert.Equal(0, pager.Page);
        }

        /// <summary>(з) Флаг «листаемая»: одна страница — false, две — true (поля 0,113 H).</summary>
        [Fact]
        public void UpdatePaged_ByPagesCount_SetsFlag()
        {
            var pager = new PauseCameraPager();
            pager.UpdatePaged(1);
            Assert.False(pager.Paged);
            pager.UpdatePaged(2);
            Assert.True(pager.Paged);
        }
    }
}
