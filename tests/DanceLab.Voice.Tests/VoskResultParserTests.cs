using DanceLab.Voice;
using Xunit;

namespace DanceLab.Voice.Tests
{
    /// <summary>Тесты разбора JSON итога распознавателя (T111f8sc4): микрофон и модель не нужны.</summary>
    public class VoskResultParserTests
    {
        [Fact]
        public void TryParse_ExtractsTextWithoutResultArray()
        {
            var parsed = VoskResultParser.TryParse("{\"text\":\"лей\"}");

            Assert.True(parsed.HasValue);
            Assert.Equal("лей", parsed!.Value.Text);
            Assert.Equal(0.0, parsed.Value.Confidence, 10);
        }

        [Fact]
        public void TryParse_MissingTextProperty_GivesEmptyText()
        {
            var parsed = VoskResultParser.TryParse("{}");

            Assert.True(parsed.HasValue);
            Assert.Equal("", parsed!.Value.Text);
            Assert.Equal(0.0, parsed.Value.Confidence, 10);
        }

        [Fact]
        public void TryParse_ConfidenceIsAverageOfResultConf()
        {
            var parsed = VoskResultParser.TryParse("{\"text\":\"стоп\",\"result\":[{\"conf\":0.5},{\"conf\":1.0}]}");

            Assert.True(parsed.HasValue);
            Assert.Equal("стоп", parsed!.Value.Text);
            Assert.Equal(0.75, parsed.Value.Confidence, 10);
        }

        [Fact]
        public void TryParse_EmptyResultArray_GivesZeroConfidence()
        {
            var parsed = VoskResultParser.TryParse("{\"text\":\"стоп\",\"result\":[]}");

            Assert.True(parsed.HasValue);
            Assert.Equal(0.0, parsed!.Value.Confidence, 10);
        }

        [Fact]
        public void TryParse_NonNumericConf_IgnoredInAverage()
        {
            var parsed = VoskResultParser.TryParse("{\"text\":\"а\",\"result\":[{\"conf\":\"нет\"},{\"conf\":0.25}]}");

            Assert.True(parsed.HasValue);
            Assert.Equal(0.25, parsed!.Value.Confidence, 10);
        }

        [Fact]
        public void TryParse_BrokenJson_ReturnsNull()
        {
            var parsed = VoskResultParser.TryParse("{\"text\":");

            Assert.False(parsed.HasValue);
        }

        [Fact]
        public void TryParse_NonObjectRoot_GivesEmptyText()
        {
            var parsed = VoskResultParser.TryParse("[1,2]");

            Assert.True(parsed.HasValue);
            Assert.Equal("", parsed!.Value.Text);
            Assert.Equal(0.0, parsed.Value.Confidence, 10);
        }
    }
}
