// T111f4b4 (часть 1): имена условий таблицы без рукописного списка. Единственный
// источник имён условий — константы классов PlayGuards и PreGameGuards; множество
// собирается отражением по типам, новое условие входит в него само (объявивший
// его класс знает имя, тест общего правила набор не переписывает).

namespace DanceLab.Core.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using DanceLab.Core.Flow;

    /// <summary>Все открытые строковые константы классов условий (T111f4b4, часть 1):
    /// отражение по типам PlayGuards и PreGameGuards (частичные части того же типа
    /// отражение видит целиком).</summary>
    internal static class GuardNames
    {
        /// <summary>Множество значений открытых строковых констант условий.</summary>
        public static HashSet<string> All()
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var type in new[] { typeof(PlayGuards), typeof(PreGameGuards) })
            {
                foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
                {
                    if (field.IsLiteral && field.FieldType == typeof(string) && field.GetValue(null) is string name)
                    {
                        names.Add(name);
                    }
                }
            }

            return names;
        }
    }
}
