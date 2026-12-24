using System;
using System.Collections.Generic;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Минимальный разбор JSON фикстуры (объекты, массивы, числа, строки, bool, null);
    /// при дроблении T111f8u2 выделен из PointingRayTests.cs как тип верхнего уровня и разделён
    /// на два partial-файла по правилу размера (сам больше 200 строк кода).
    /// </summary>
    internal sealed partial class JsonNode
    {
        private Dictionary<string, JsonNode>? Members;
        private List<JsonNode>? Elements;
        private double Number;
        private string Text = "";

        public Dictionary<string, JsonNode> Object => Members ?? throw new InvalidOperationException("узел не объект");

        public List<JsonNode> Array => Elements ?? throw new InvalidOperationException("узел не массив");

        public double GetNum(string key) => Get(key).Number;

        public string GetStr(string key) => Get(key).Text;

        public JsonNode Get(string key) => Object[key];

        public static JsonNode Parse(string text)
        {
            var index = 0;
            var value = ParseValue(text, ref index);
            SkipWhitespace(text, ref index);
            return value;
        }

        private static void SkipWhitespace(string s, ref int i)
        {
            while (i < s.Length && (s[i] == ' ' || s[i] == '\t' || s[i] == '\r' || s[i] == '\n'))
            {
                i++;
            }
        }

        private static JsonNode ParseValue(string s, ref int i)
        {
            SkipWhitespace(s, ref i);
            if (i >= s.Length)
            {
                throw new FormatException("JSON оборван");
            }

            var c = s[i];
            switch (c)
            {
                case '{':
                    return ParseObject(s, ref i);
                case '[':
                    return ParseArray(s, ref i);
                case '"':
                    return new JsonNode { Text = ParseString(s, ref i) };
                case 't':
                    Expect(s, ref i, "true");
                    return new JsonNode();
                case 'f':
                    Expect(s, ref i, "false");
                    return new JsonNode();
                case 'n':
                    Expect(s, ref i, "null");
                    return new JsonNode();
                default:
                    return ParseNumber(s, ref i);
            }
        }

        private static void Expect(string s, ref int i, string word)
        {
            if (i + word.Length > s.Length || s.Substring(i, word.Length) != word)
            {
                throw new FormatException("ожидалось " + word);
            }

            i += word.Length;
        }
    }
}
