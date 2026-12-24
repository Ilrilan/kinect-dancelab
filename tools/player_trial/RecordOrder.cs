// T111f8sd2: порядок каталога записей вынесен из RecordCatalog.cs в свой файл (правило
// размеров файлов): сравнение по стилю, классу, номеру типа, танцору и имени.

using System;
using System.Globalization;

namespace PlayerTrial
{
    /// <summary>Порядок каталога записей (specs/player/trial-catalog.md, раздел 1): по GenreOrder,
    /// внутри стиля класс (basic, потом advanced, потом full), по номеру типа как число, по номеру
    /// танцора как число, при равенстве по имени.</summary>
    internal static class RecordOrder
    {
        internal static int Compare(RecordEntry a, RecordEntry b)
        {
            var ga = Array.IndexOf(GenreLabels.Order, a.GenreCode);
            var gb = Array.IndexOf(GenreLabels.Order, b.GenreCode);
            if (ga != gb)
            {
                return ga.CompareTo(gb);
            }

            var ca = a.Full ? 2 : a.Advanced ? 1 : 0;   // класс: сначала basic, потом advanced, потом full
            var cb = b.Full ? 2 : b.Advanced ? 1 : 0;
            if (ca != cb)
            {
                return ca.CompareTo(cb);
            }

            // Номер типа как число; непарсящиеся — по строке.
            var na = int.TryParse(a.TypeNo, NumberStyles.Integer, CultureInfo.InvariantCulture, out var va);
            var nb = int.TryParse(b.TypeNo, NumberStyles.Integer, CultureInfo.InvariantCulture, out var vb);
            if (na && nb && va != vb)
            {
                return va.CompareTo(vb);
            }

            var byType = string.CompareOrdinal(a.TypeNo, b.TypeNo);
            if (byType != 0)
            {
                return byType;
            }

            // Номер танцора как число; непарсящиеся — по строке.
            var da = int.TryParse(a.Dancer, NumberStyles.Integer, CultureInfo.InvariantCulture, out var va2);
            var db = int.TryParse(b.Dancer, NumberStyles.Integer, CultureInfo.InvariantCulture, out var vb2);
            if (da && db && va2 != vb2)
            {
                return va2.CompareTo(vb2);
            }

            var byDancer = string.CompareOrdinal(a.Dancer, b.Dancer);
            if (byDancer != 0)
            {
                return byDancer;
            }

            return string.CompareOrdinal(a.Seq, b.Seq);
        }
    }
}
