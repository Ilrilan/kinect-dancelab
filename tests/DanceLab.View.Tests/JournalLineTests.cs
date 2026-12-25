using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Разбор строки журнала назад (T111f8sk2): поверхность JournalLine.Parse. Без окна:
    /// чистая функция над строкой JSON.
    /// </summary>
    public class JournalLineTests
    {
        [Fact]
        public void Parse_ReadsAllFieldsOfFullLine()
        {
            var line = JournalLine.Parse("{\"seq\":7,\"t\":1.25,\"kind\":\"state\",\"what\":\"вес\"," +
                                         "\"from\":\"лево\",\"to\":\"право\",\"reason\":\"ввод\",\"details\":\"шаг\"}");
            Assert.Equal(7, line.Seq);
            Assert.Equal(1.25, line.T);
            Assert.Equal("state", line.Kind);
            Assert.Equal("вес", line.What);
            Assert.Equal("лево", line.From);
            Assert.Equal("право", line.To);
            Assert.Equal("ввод", line.Reason);
            Assert.Equal("шаг", line.Details);
            Assert.False(line.Truncated);
        }

        [Fact]
        public void Parse_MarksTruncatedLineAndKeepsReadFields()
        {
            var line = JournalLine.Parse("{\"seq\":1,\"t\":2.0,\"kind\":\"state\",\"what\":\"ве");
            Assert.True(line.Truncated);
            Assert.Equal(1, line.Seq);
            Assert.Equal(2.0, line.T);
            Assert.Equal("state", line.Kind);
            Assert.Equal("", line.What); // оборванное значение не читается
        }

        [Fact]
        public void Parse_NullIsTruncated()
        {
            Assert.True(JournalLine.Parse(null!).Truncated);
        }

        [Fact]
        public void Parse_DecodesEscapesIncludingUnicode()
        {
            var line = JournalLine.Parse("{\"seq\":1,\"t\":1,\"kind\":\"debug\",\"what\":\"\"," +
                                         "\"from\":\"\",\"to\":\"\",\"reason\":\"\",\"details\":\"a\\nb \\u0031\"}");
            Assert.False(line.Truncated);
            Assert.Equal("a\nb 1", line.Details);
        }
    }
}
