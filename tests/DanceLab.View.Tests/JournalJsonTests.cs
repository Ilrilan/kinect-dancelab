using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Экранирование строки JSON (T111f8sk2): поверхность JournalJson.Encode. Без окна:
    /// чистые функции над строками.
    /// </summary>
    public class JournalJsonTests
    {
        [Fact]
        public void Encode_KeepsPlainAndCyrillicText()
        {
            Assert.Equal("\"начало танца\"", JournalJson.Encode("начало танца"));
        }

        [Fact]
        public void Encode_EscapesQuotesAndBackslash()
        {
            Assert.Equal("\"a \\\"b\\\" \\\\ c\"", JournalJson.Encode("a \"b\" \\ c"));
        }

        [Fact]
        public void Encode_EscapesControlCharactersWithShortForms()
        {
            Assert.Equal("\"a\\nb\\tc\\rd\\be\\f\"", JournalJson.Encode("a\nb\tc\rd\be\f"));
        }

        [Fact]
        public void Encode_UsesUnicodeEscapeBelowSpace()
        {
            Assert.Equal("\"\\u0001\"", JournalJson.Encode("\u0001"));
        }

        [Fact]
        public void Encode_EmptyStringIsTwoQuotes()
        {
            Assert.Equal("\"\"", JournalJson.Encode(""));
        }
    }
}
