using System.Globalization;
using System.Text;

namespace DanceLab.Player
{
    /// <summary>
    /// Экранирование строки JSON (T111f8sk2, вынесено из SessionJournal слово в слово):
    /// его зовёт JournalFile при построении строки журнала.
    /// </summary>
    internal static class JournalJson
    {
        // инвариантная культура для \u-экранирования (контракт «Журнал»)
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        /// <summary>Строка JSON: кавычки, слэш и управляющие символы; кириллица остаётся как есть.</summary>
        internal static string Encode(string text)
        {
            var sb = new StringBuilder(text.Length + 2);
            sb.Append('"');
            foreach (var c in text)
            {
                switch (c)
                {
                    case '"':
                        sb.Append("\\\"");
                        break;
                    case '\\':
                        sb.Append("\\\\");
                        break;
                    case '\b':
                        sb.Append("\\b");
                        break;
                    case '\f':
                        sb.Append("\\f");
                        break;
                    case '\n':
                        sb.Append("\\n");
                        break;
                    case '\r':
                        sb.Append("\\r");
                        break;
                    case '\t':
                        sb.Append("\\t");
                        break;
                    default:
                        if (c < ' ')
                        {
                            sb.Append("\\u").Append(((int)c).ToString("x4", Inv));
                        }
                        else
                        {
                            sb.Append(c);
                        }

                        break;
                }
            }

            sb.Append('"');
            return sb.ToString();
        }
    }
}
