using System.Text;

namespace VoiceProbe
{
    /// <summary>
    /// Имя файла из фразы словаря: латиница, пробел в подчёркивание, прочий символ
    /// пропускается (T81). Вынесено из Program (T111f8si1).
    /// </summary>
    internal static class PhraseTransliterator
    {
        public static string Transliterate(string phrase)
        {
            var builder = new StringBuilder();
            foreach (var ch in phrase)
            {
                if (ch == ' ')
                {
                    builder.Append('_');
                    continue;
                }
                var latin = TransliterateLetter(ch);
                if (latin != null)
                    builder.Append(latin);
            }
            return builder.ToString();
        }

        /// <summary>Таблица транслитерации T81, строчные буквы словаря; прочий символ: null.</summary>
        private static string? TransliterateLetter(char ch)
        {
            switch (ch)
            {
                case 'а': return "a";
                case 'б': return "b";
                case 'в': return "v";
                case 'г': return "g";
                case 'д': return "d";
                case 'е': return "e";
                case 'ё': return "e";
                case 'ж': return "zh";
                case 'з': return "z";
                case 'и': return "i";
                case 'й': return "y";
                case 'к': return "k";
                case 'л': return "l";
                case 'м': return "m";
                case 'н': return "n";
                case 'о': return "o";
                case 'п': return "p";
                case 'р': return "r";
                case 'с': return "s";
                case 'т': return "t";
                case 'у': return "u";
                case 'ф': return "f";
                case 'х': return "h";
                case 'ц': return "c";
                case 'ч': return "ch";
                case 'ш': return "sh";
                case 'щ': return "sch";
                case 'ъ': return "";
                case 'ы': return "y";
                case 'ь': return "";
                case 'э': return "e";
                case 'ю': return "yu";
                case 'я': return "ya";
                default: return null;
            }
        }
    }
}
