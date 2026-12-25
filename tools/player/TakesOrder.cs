// TakesOrder.cs — порядок исполнений связки: сортировка с видео сначала и номер текущего.
// Вынесено из PreGameChrome.Card.cs (T111f8sl6, T95): код перенесён слово в слово; поля
// takes и takeCurrent метода TakeIndex стали параметрами IndexOf; сравнение доступно снаружи
// класса через прежнюю обёртку PreGameChrome.CompareTakes.

using System.Collections.Generic;

namespace DanceLab.Player
{
    /// <summary>
    /// Порядок исполнений связки (T95, разделы 5 и 7): сравнение записей каталога и поиск
    /// текущего исполнения в списке. Код перенесён из PreGameChrome.Card.cs без изменений (T111f8sl6).
    /// </summary>
    internal static class TakesOrder
    {
        /// <summary>Порядок исполнений связки (T95, раздел 5): с видео сначала, затем по номеру
        /// танцора как число, затем по имени.</summary>
        internal static int Compare(RecordEntry a, RecordEntry b)
        {
            if (a.HasVideo != b.HasVideo)
            {
                return a.HasVideo ? -1 : 1;
            }

            var da = int.TryParse(a.Dancer, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var va);
            var db = int.TryParse(b.Dancer, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var vb);
            if (da && db && va != vb)
            {
                return va.CompareTo(vb);
            }

            return string.CompareOrdinal(a.Seq, b.Seq);
        }
        /// <summary>Номер исполнения в списке; нет — −1. Тело PreGameChrome.TakeIndex перенесено
        /// без изменений: поля takes и takeCurrent стали параметрами (T111f8sl6).</summary>
        internal static int IndexOf(IReadOnlyList<RecordEntry> takes, RecordEntry? current)
        {
            if (current == null)
            {
                return -1;
            }

            for (var i = 0; i < takes.Count; i++)
            {
                if (ReferenceEquals(takes[i], current) || takes[i].Seq == current.Seq)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
