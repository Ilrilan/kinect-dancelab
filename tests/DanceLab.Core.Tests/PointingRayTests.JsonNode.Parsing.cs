using System;
using System.Collections.Generic;
using System.Globalization;

namespace DanceLab.Core.Tests
{
    /// <summary>Вторая часть парсера JsonNode: объекты, массивы, строки и числа.</summary>
    internal sealed partial class JsonNode
    {
        private static JsonNode ParseObject(string s, ref int i)
        {
            var members = new Dictionary<string, JsonNode>();
            var node = new JsonNode { Members = members };
            i++;
            SkipWhitespace(s, ref i);
            if (i < s.Length && s[i] == '}')
            {
                i++;
                return node;
            }

            while (true)
            {
                SkipWhitespace(s, ref i);
                var key = ParseString(s, ref i);
                SkipWhitespace(s, ref i);
                if (i >= s.Length || s[i] != ':')
                {
                    throw new FormatException("ожидалось двоеточие");
                }

                i++;
                members[key] = ParseValue(s, ref i);
                SkipWhitespace(s, ref i);
                if (i >= s.Length)
                {
                    throw new FormatException("JSON оборван в объекте");
                }

                if (s[i] == ',')
                {
                    i++;
                    continue;
                }

                if (s[i] == '}')
                {
                    i++;
                    return node;
                }

                throw new FormatException("ожидалась запятая или конец объекта");
            }
        }

        private static JsonNode ParseArray(string s, ref int i)
        {
            var elements = new List<JsonNode>();
            var node = new JsonNode { Elements = elements };
            i++;
            SkipWhitespace(s, ref i);
            if (i < s.Length && s[i] == ']')
            {
                i++;
                return node;
            }

            while (true)
            {
                elements.Add(ParseValue(s, ref i));
                SkipWhitespace(s, ref i);
                if (i >= s.Length)
                {
                    throw new FormatException("JSON оборван в массиве");
                }

                if (s[i] == ',')
                {
                    i++;
                    continue;
                }

                if (s[i] == ']')
                {
                    i++;
                    return node;
                }

                throw new FormatException("ожидалась запятая или конец массива");
            }
        }

        private static string ParseString(string s, ref int i)
        {
            if (s[i] != '"')
            {
                throw new FormatException("ожидалась кавычка");
            }

            i++;
            var builder = new System.Text.StringBuilder();
            while (i < s.Length && s[i] != '"')
            {
                var c = s[i];
                if (c == '\\')
                {
                    i++;
                    if (i >= s.Length)
                    {
                        throw new FormatException("JSON оборван в строке");
                    }

                    var e = s[i];
                    switch (e)
                    {
                        case '"': builder.Append('"'); break;
                        case '\\': builder.Append('\\'); break;
                        case '/': builder.Append('/'); break;
                        case 'b': builder.Append('\b'); break;
                        case 'f': builder.Append('\f'); break;
                        case 'n': builder.Append('\n'); break;
                        case 'r': builder.Append('\r'); break;
                        case 't': builder.Append('\t'); break;
                        case 'u':
                            if (i + 4 >= s.Length)
                            {
                                throw new FormatException("JSON оборван в \\u");
                            }

                            builder.Append((char)int.Parse(s.Substring(i + 1, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                            i += 4;
                            break;
                        default:
                            throw new FormatException("неизвестный escape \\" + e);
                    }

                    i++;
                    continue;
                }

                builder.Append(c);
                i++;
            }

            if (i >= s.Length)
            {
                throw new FormatException("JSON оборван в строке");
            }

            i++;
            return builder.ToString();
        }

        private static JsonNode ParseNumber(string s, ref int i)
        {
            var start = i;
            while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0)
            {
                i++;
            }

            var text = s.Substring(start, i - start);
            var value = double.Parse(text, CultureInfo.InvariantCulture);
            return new JsonNode { Number = value };
        }
    }
}
