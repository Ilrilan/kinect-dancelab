// Список чисел через запятую для ключей тура (--tour-times, --tour-zooms).
// Вынесено из tools/player_trial/Options.cs слово в слово (T111f8sg6, шаг дробления
// Options.cs; приватный ParseDoubleList стал внутренним DoubleList.Parse).
using System;
using System.Collections.Generic;
using System.Globalization;

namespace PlayerTrial
{
    /// <summary>Разбор списка чисел для ключей тура (S34).</summary>
    internal static class DoubleList
    {
        /// <summary>
        /// Список чисел через запятую для тура (S34) в InvariantCulture: непарсящиеся и не конечные
        /// (NaN, бесконечность) значения отбрасываются; порядок и повторы сохраняются.
        /// </summary>
        internal static List<double> Parse(string? raw)
        {
            var values = new List<double>();
            if (raw == null)
            {
                return values;
            }

            foreach (var token in raw.Split(','))
            {
                if (double.TryParse(token.Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v)
                    && !double.IsNaN(v) && !double.IsInfinity(v))
                {
                    values.Add(v);
                }
            }

            return values;
        }
    }
}
