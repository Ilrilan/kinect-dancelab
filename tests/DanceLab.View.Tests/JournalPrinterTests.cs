using System.Linq;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Читаемый текст журнала (T111f8sk2): поверхность JournalPrinter.Render. Без окна:
    /// чистая функция над набором сырых строк.
    /// </summary>
    public class JournalPrinterTests
    {
        [Fact]
        public void Render_ShowsSecondsKindWhatDirectionReasonDetails()
        {
            var line = "{\"seq\":1,\"t\":12.5,\"kind\":\"state\",\"what\":\"вес\",\"from\":\"лево\"," +
                       "\"to\":\"право\",\"reason\":\"ввод\",\"details\":\"шаг\"}";
            var text = JournalPrinter.Render(new[] { line });
            Assert.Contains("12.500  state  вес  лево → право  [ввод]  шаг\n", text);
        }

        [Fact]
        public void Render_MarksTruncatedLineAndCountsItAsNothing()
        {
            var text = JournalPrinter.Render(new[] { "{\"seq\":1,\"t\":1.0,\"kind\":\"state" });
            Assert.Contains("{\"seq\":1,\"t\":1.0,\"kind\":\"state (строка оборвана)\n", text);
            Assert.EndsWith("необъяснённых смен: 0\n", text);
        }

        [Fact]
        public void Render_SkipsEmptyLines()
        {
            var line = "{\"seq\":1,\"t\":2,\"kind\":\"input\",\"what\":\"стоп\",\"from\":\"\"," +
                       "\"to\":\"\",\"reason\":\"\",\"details\":\"\"}";
            var text = JournalPrinter.Render(new[] { "", line });
            Assert.Contains("2.000  input  стоп\n", text);
            Assert.Equal(2, text.Count(c => c == '\n')); // строка данных и итог
        }

        [Fact]
        public void Render_TotalsOnlyUnexplainedStateLines()
        {
            var auto = "{\"seq\":1,\"t\":1,\"kind\":\"state\",\"what\":\"a\",\"from\":\"\",\"to\":\"b\"," +
                       "\"reason\":\"auto\",\"details\":\"\"}";
            var explained = "{\"seq\":2,\"t\":2,\"kind\":\"state\",\"what\":\"a\",\"from\":\"b\",\"to\":\"c\"," +
                            "\"reason\":\"ввод\",\"details\":\"\"}";
            var text = JournalPrinter.Render(new[] { auto, explained });
            Assert.EndsWith("необъяснённых смен: 1\n", text);
        }
    }
}
