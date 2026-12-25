using System;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Поверхность разбора строки истории AttemptHistoryLineParser (T111f8sa6): полное чтение
    /// полей, битые строки дают null, отсутствующие поля дают значения по умолчанию.
    /// </summary>
    public class AttemptHistoryLineParserTests
    {
        [Fact]
        public void ParseLine_FullRow_AllFieldsRead()
        {
            var attempt = AttemptHistoryLineParser.ParseLine(Line("2026-12-15T10:00:00Z", "0.5", preview: true));

            Assert.NotNull(attempt);
            Assert.Equal(new DateTime(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc), attempt!.T);
            Assert.Equal("fd052", attempt.Seq);
            Assert.Equal("lock", attempt.Style);
            Assert.Equal("basic", attempt.Level);
            Assert.Equal("3", attempt.TypeNo);
            Assert.Equal("Metallic Funk", attempt.Title);
            Assert.Equal(0.5, attempt.Total01);
            Assert.Equal(2, attempt.Errors);
            Assert.Equal(0.8, attempt.Coverage01);
            Assert.Equal(120.5, attempt.Sec);
            Assert.Equal(1.0, attempt.Speed);
            Assert.True(attempt.Done);
            Assert.True(attempt.Preview);
        }

        [Fact]
        public void ParseLine_NotJson_ReturnsNull()
        {
            Assert.Null(AttemptHistoryLineParser.ParseLine("{ это не json"));
        }

        /// <summary>JSON не с того типа (массив вместо объекта) — строка пропускается.</summary>
        [Fact]
        public void ParseLine_ArrayIsNotObject_ReturnsNull()
        {
            Assert.Null(AttemptHistoryLineParser.ParseLine("[1,2]"));
        }

        /// <summary>Поле не того типа (total строкой) — строка пропускается целиком.</summary>
        [Fact]
        public void ParseLine_WrongFieldType_ReturnsNull()
        {
            Assert.Null(AttemptHistoryLineParser.ParseLine("{\"t\":\"2026-12-15T10:00:00Z\",\"total\":\"0.5\"}"));
        }

        /// <summary>Время — единственное обязательное поле; остальные отсутствуют — значения по умолчанию.</summary>
        [Fact]
        public void ParseLine_OnlyTime_OtherFieldsDefault()
        {
            var attempt = AttemptHistoryLineParser.ParseLine("{\"t\":\"2026-12-15T10:00:00Z\"}");

            Assert.NotNull(attempt);
            Assert.Equal("", attempt!.Seq);
            Assert.Equal("", attempt.Style);
            Assert.Equal("", attempt.Level);
            Assert.Equal("", attempt.TypeNo);
            Assert.Equal("", attempt.Title);
            Assert.Equal(0.0, attempt.Total01);
            Assert.Equal(0, attempt.Errors);
            Assert.Equal(0.0, attempt.Coverage01);
            Assert.Equal(0.0, attempt.Sec);
            Assert.Equal(0.0, attempt.Speed);
            Assert.False(attempt.Done);
            Assert.False(attempt.Preview);
        }

        /// <summary>Строка истории вручную: время, итог и признак окончания переменные.</summary>
        private static string Line(string t, string total, bool done = true, bool preview = false)
        {
            return "{\"t\":\"" + t + "\",\"seq\":\"fd052\",\"style\":\"lock\",\"level\":\"basic\",\"typeNo\":\"3\","
                + "\"title\":\"Metallic Funk\",\"total\":" + total + ",\"errors\":2,\"coverage\":0.8,"
                + "\"sec\":120.5,\"speed\":1.0,\"done\":" + (done ? "true" : "false")
                + (preview ? ",\"preview\":true" : "") + "}";
        }
    }
}
