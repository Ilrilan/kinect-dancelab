using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Тесты карточки библиотеки RecordCard (T111f8pg5a): тип перенесён из вложенного в
    /// PreGameChrome как внутренний тип верхнего уровня RecordsLibrary.cs. Окно не создаётся.
    /// </summary>
    public class RecordCardTests
    {
        [Fact]
        public void New_HasEmptyDefaults()
        {
            var card = new RecordCard();
            Assert.Equal(string.Empty, card.GenreCode);
            Assert.Equal(string.Empty, card.TypeNo);
            Assert.False(card.Full);
            Assert.False(card.Advanced);
        }

        [Fact]
        public void Takes_IsNotNullAndEmptyByDefault()
        {
            var card = new RecordCard();
            Assert.NotNull(card.Takes);
            Assert.Empty(card.Takes);
        }

        [Fact]
        public void Fields_RoundTrip()
        {
            var card = new RecordCard
            {
                GenreCode = "LO",
                Full = true,
                Advanced = false,
                TypeNo = "3",
            };
            Assert.Equal("LO", card.GenreCode);
            Assert.True(card.Full);
            Assert.False(card.Advanced);
            Assert.Equal("3", card.TypeNo);
        }
    }
}
