// T111f8sd2: метки стилей каталога вынесены из RecordCatalog.cs в свой файл (правило
// размеров файлов): фиксированный порядок стилей и русские названия по коду.

using System.Collections.Generic;

namespace PlayerTrial
{
    /// <summary>Метки стилей каталога (specs/player/trial-labels.md, раздел 2): фиксированный
    /// порядок стилей и русские названия по коду.</summary>
    internal static class GenreLabels
    {
        /// <summary>Порядок стилей в списке фиксированный, не алфавитный (LA-стиль после Крампа;
        /// девять стилей полных танцев после Хауса, specs/player/trial-labels.md, раздел 2).</summary>
        internal static readonly string[] Order =
        {
            "JB", "BR", "WA", "JS", "KR", "LH", "LO", "PO", "MH", "HO",
            "UR", "KP", "MX", "CC", "CF", "JZ", "CH", "TP", "CA",
        };

        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            ["JB"] = "Балетный джаз",
            ["BR"] = "Брейк",
            ["WA"] = "Ваак",
            ["JS"] = "Стрит-джаз",
            ["KR"] = "Крамп",
            ["LH"] = "LA-стиль",
            ["LO"] = "Локинг",
            ["PO"] = "Поп",
            ["MH"] = "Средний хип-хоп",
            ["HO"] = "Хаус",
            ["UR"] = "Урбан",
            ["KP"] = "Корейский поп",
            ["MX"] = "Микс",
            ["CC"] = "Китайский классический",
            ["CF"] = "Китайский народный",
            ["JZ"] = "Классический джаз",
            ["CH"] = "Чарльстон",
            ["TP"] = "Тэп",
            ["CA"] = "Свободный стиль",
        };

        /// <summary>Название стиля по коду; неизвестный код показывается как есть.</summary>
        internal static string Name(string genreCode)
        {
            return Names.TryGetValue(genreCode, out var name) ? name : genreCode;
        }
    }
}
