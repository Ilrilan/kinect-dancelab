using System;
using System.Globalization;
using System.Text;

namespace DanceLab.Player
{
    /// <summary>
    /// Одна строка журнала, прочитанная назад (контракт «Журнал»): неполная строка после падения
    /// читается до оборванного поля, дальше — Truncated (пометка «(строка оборвана)» в Print, S10).
    /// Вынесено из SessionJournal.cs слово в слово (T111f8sk2, дробление длинного файла).
    /// </summary>
    public sealed class JournalLine
    {
        public int Seq;
        public double T;
        public string Kind = "";
        public string What = "";
        public string From = "";
        public string To = "";
        public string Reason = "";
        public string Details = "";

        /// <summary>Строка не дочитана до конца (нет очередного ключа или значения).</summary>
        public bool Truncated;

        /// <summary>Разбор строки журнала: ключи ищутся по порядку контракта, значения терпимо к обрыву.</summary>
        public static JournalLine Parse(string json)
        {
            var line = new JournalLine();
            if (json == null)
            {
                line.Truncated = true;
                return line;
            }

            var pos = 0;
            var seq = 0.0;
            var t = 0.0;
            string kind = "", what = "", from = "", to = "", reason = "", details = "";
            var ok =
                ReadKey(json, ref pos, "seq") && ReadNumber(json, ref pos, out seq)
                && ReadKey(json, ref pos, "t") && ReadNumber(json, ref pos, out t)
                && ReadKey(json, ref pos, "kind") && ReadString(json, ref pos, out kind)
                && ReadKey(json, ref pos, "what") && ReadString(json, ref pos, out what)
                && ReadKey(json, ref pos, "from") && ReadString(json, ref pos, out from)
                && ReadKey(json, ref pos, "to") && ReadString(json, ref pos, out to)
                && ReadKey(json, ref pos, "reason") && ReadString(json, ref pos, out reason)
                && ReadKey(json, ref pos, "details") && ReadString(json, ref pos, out details);
            line.Seq = (int)seq;
            line.T = t;
            line.Kind = kind;
            line.What = what;
            line.From = from;
            line.To = to;
            line.Reason = reason;
            line.Details = details;
            line.Truncated = !ok;
            return line;
        }

        /// <summary>Поиск «"ключ"» от позиции, дальше двоеточие; ключа нет — строка оборвана.</summary>
        private static bool ReadKey(string json, ref int pos, string key)
        {
            var at = json.IndexOf("\"" + key + "\"", pos, StringComparison.Ordinal);
            if (at < 0)
            {
                return false;
            }

            pos = at + key.Length + 2;
            return SkipTo(json, ref pos, ':');
        }

        /// <summary>Пропуск пробелов до символа; символ сдвигает позицию дальше.</summary>
        private static bool SkipTo(string json, ref int pos, char expected)
        {
            while (pos < json.Length && (json[pos] == ' ' || json[pos] == '\t'))
            {
                pos++;
            }

            if (pos >= json.Length || json[pos] != expected)
            {
                return false;
            }

            pos++;
            while (pos < json.Length && (json[pos] == ' ' || json[pos] == '\t'))
            {
                pos++;
            }

            return true;
        }

        /// <summary>Число до запятой или конца объекта, инвариантная культура.</summary>
        private static bool ReadNumber(string json, ref int pos, out double value)
        {
            value = 0;
            var end = pos;
            while (end < json.Length && json[end] != ',' && json[end] != '}')
            {
                end++;
            }

            var text = json.Substring(pos, end - pos).Trim();
            pos = end;
            if (text.Length == 0)
            {
                return false;
            }

            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>Строка JSON в кавычках с расшифровкой \\- escapes; обрыв до кавычки — не читается.</summary>
        private static bool ReadString(string json, ref int pos, out string value)
        {
            value = "";
            if (pos >= json.Length || json[pos] != '"')
            {
                return false;
            }

            pos++;
            var sb = new StringBuilder();
            while (pos < json.Length)
            {
                var c = json[pos++];
                if (c == '"')
                {
                    value = sb.ToString();
                    return true;
                }

                if (c != '\\')
                {
                    sb.Append(c);
                    continue;
                }

                if (pos >= json.Length)
                {
                    return false;
                }

                var e = json[pos++];
                switch (e)
                {
                    case '"':
                        sb.Append('"');
                        break;
                    case '\\':
                        sb.Append('\\');
                        break;
                    case '/':
                        sb.Append('/');
                        break;
                    case 'b':
                        sb.Append('\b');
                        break;
                    case 'f':
                        sb.Append('\f');
                        break;
                    case 'n':
                        sb.Append('\n');
                        break;
                    case 'r':
                        sb.Append('\r');
                        break;
                    case 't':
                        sb.Append('\t');
                        break;
                    case 'u':
                        if (pos + 4 > json.Length
                            || !int.TryParse(json.Substring(pos, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var code))
                        {
                            return false;
                        }

                        sb.Append((char)code);
                        pos += 4;
                        break;
                    default:
                        return false;
                }
            }

            return false; // конец строки до закрывающей кавычки — оборвана
        }
    }
}
