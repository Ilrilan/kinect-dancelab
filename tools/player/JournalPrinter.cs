using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DanceLab.Player
{
    /// <summary>
    /// Читаемый текст журнала (S10, T111f8sk2, вынесено из SessionJournal.Print слово в слово):
    /// «секунды, вид строки, что, откуда → куда, [причина], подробности», пустые части опущены;
    /// непрочитанная строка — как есть с пометкой «(строка оборвана)»; последняя строка — итог
    /// необъяснённых смен (правила как Unexplained). Публичная поверхность SessionJournal.Print
    /// остаётся прежней и зовёт Render.
    /// </summary>
    internal static class JournalPrinter
    {
        // инвариантная культура для чисел читаемого текста (контракт «Журнал»)
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        /// <summary>Читаемый текст журнала по набору сырых строк файла.</summary>
        internal static string Render(IEnumerable<string> lines)
        {
            var text = new StringBuilder();
            var unexplainedCount = 0;
            foreach (var raw in lines)
            {
                if (string.IsNullOrEmpty(raw))
                {
                    continue;
                }

                var line = JournalLine.Parse(raw);
                if (line.Truncated)
                {
                    text.Append(raw).Append(" (строка оборвана)\n");
                    continue;
                }

                text.Append(line.T.ToString("0.000", Inv)).Append("  ").Append(line.Kind);
                if (line.What.Length > 0)
                {
                    text.Append("  ").Append(line.What);
                }

                if (line.From.Length > 0 || line.To.Length > 0)
                {
                    text.Append("  ").Append(line.From).Append(" → ").Append(line.To);
                }

                if (line.Reason.Length > 0)
                {
                    text.Append("  [").Append(line.Reason).Append(']');
                }

                if (line.Details.Length > 0)
                {
                    text.Append("  ").Append(line.Details);
                }

                text.Append('\n');
                if (line.Kind == "state" && line.Reason == "auto")
                {
                    unexplainedCount++;
                }
            }

            text.Append("необъяснённых смен: ").Append(unexplainedCount.ToString(Inv)).Append('\n');
            return text.ToString();
        }
    }
}
