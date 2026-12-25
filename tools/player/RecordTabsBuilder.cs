// RecordTabsBuilder.cs — вкладки класса записей (T111f8sl9, правило размеров файлов): полоса
// «Базовые N», «Продвинутые N», «Полные N». Вынесено из PreGameChrome.Styles.cs (блок
// RebuildRecords); числа карточек вкладок подставляются параметрами вместо списков.

using System.Collections.Generic;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Вкладки класса записей в полосе (S144; T95, разделы 4, 6): «Базовые N», «Продвинутые N»
    /// и «Полные N», вкладка видна при N больше нуля, выбранная подсвечена; порядок всюду
    /// базовые, продвинутые, полные.
    /// </summary>
    internal static class RecordTabsBuilder
    {
        /// <summary>Элементы полосы вкладок класса (S144): по одной вкладке на класс с числом
        /// карточек больше нуля; выбранная вкладка подсвечена.</summary>
        public static List<BandItem> Build(int basicCount, int advancedCount, int fullCount,
            bool classAdvanced, bool classFull)
        {
            var tabs = new List<BandItem>();
            if (basicCount > 0)
            {
                tabs.Add(new BandItem("Базовые " + basicCount, CommandKind.Press, Targets.RecordClassBasic, !classAdvanced && !classFull));
            }

            if (advancedCount > 0)
            {
                tabs.Add(new BandItem("Продвинутые " + advancedCount, CommandKind.Press, Targets.RecordClassAdvanced, classAdvanced && !classFull));
            }

            if (fullCount > 0)
            {
                tabs.Add(new BandItem("Полные " + fullCount, CommandKind.Press, Targets.RecordClassFull, classFull));
            }

            return tabs;
        }
    }
}
