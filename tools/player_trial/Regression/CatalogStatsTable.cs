// Regression/CatalogStatsTable.cs — читатели таблицы показателей (К16-cat2, нарезка
// водителей регрессий, specs/player/trial-architecture.md): длительность и звёзды записи
// из data/derived/trial/stats.tsv текстом. Тела из RunCatalogRegression перенесены
// слово в слово (раздел 5.3 arch-facts-regression-drivers-split.md), путь таблицы —
// параметр statsPath, его передаёт корень прогона.

using System;
using System.Globalization;
using System.IO;

namespace PlayerTrial
{
    /// <summary>Читатели таблицы показателей (T96, раздел 10): записи со строкой в
    /// таблице нет — прочерки.</summary>
    internal static class CatalogStatsTable
    {
        // длительность и звёзды записи из таблицы показателей, текстом (T96, раздел 10);
        // записи со строкой нет — прочерки
        public static string DurationFromStatsTable(string seq, string statsPath, CultureInfo inv)
        {
            foreach (var line in File.ReadAllLines(statsPath))
            {
                var parts = line.Split('\t');
                if (parts.Length > 10 && parts[0] == seq
                    && double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out var sec))
                {
                    var total = (int)Math.Round(sec);
                    return total / 60 + ":" + (total % 60).ToString("00", inv);
                }
            }

            return "—";
        }

        public static string StarsFromStatsTable(string seq, string statsPath)
        {
            foreach (var line in File.ReadAllLines(statsPath))
            {
                var parts = line.Split('\t');
                if (parts.Length > 10 && parts[0] == seq)
                {
                    return parts[10];
                }
            }

            return "—";
        }

        public static string DurationSecFromStatsTable(string seq, string statsPath)
        {
            foreach (var line in File.ReadAllLines(statsPath))
            {
                var parts = line.Split('\t');
                if (parts.Length > 10 && parts[0] == seq)
                {
                    return parts[5];
                }
            }

            return "—";
        }
    }
}
