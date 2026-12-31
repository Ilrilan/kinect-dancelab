// RecordCardRow.cs — ряд целей над карточкой записи: «Один»/«Вдвоём» при парном запуске,
// иначе «‹» и «›» вокруг подписи «Исполнение N из M», и состояние кнопок исполнений.
// Вынесено из PreGameChrome.Card.cs (T111f8sl26): код перенесён слово в слово; состояние
// класса (число игроков, исполнения связки, текущее) пришло параметрами метода.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Ряд целей над карточкой записи (S145, T110y2) и подсветка кнопок исполнений
    /// (S145, T109lc). Код перенесён из PreGameChrome.Card.cs без изменений (T111f8sl26).
    /// </summary>
    internal static class RecordCardRow
    {
        /// <summary>Элементы ряда целей над карточкой (S145, T110y2): «Один»/«Вдвоём» — только
        /// парный запуск, слоты 1-2; «‹»/«›» исполнений вокруг подписи «Исполнение N из M» —
        /// слоты 3-5 (duo) или 2-4 (одиночный). Индексы слотов «‹»/«›» — ссылки берутся у
        /// созданных кнопок (T111f2c3); одного исполнения — только подпись.</summary>
        internal static (List<BandItem> Items, int PrevIndex, int NextIndex) Build(
            bool duoCardOn, int playersCountShown, IReadOnlyList<RecordEntry> takes, RecordEntry? current, double layoutHeight)
        {
            var rowItems = new List<BandItem>();
            var prevItemIndex = -1; // слоты «‹»/«›» в ряду: ссылки берутся у созданных кнопок (T111f2c3)
            var nextItemIndex = -1;
            if (duoCardOn)
            {
                // число игроков — команды таблицы (T111f5d2z1): выбор исполняет зарегистрированное
                // действие окна (Players.Count, MainWindow.Flow.Login.cs)
                rowItems.Add(new BandItem("Один", CommandKind.Press, Targets.PlayersCount(1), playersCountShown == 1));
                rowItems.Add(new BandItem("Вдвоём", CommandKind.Press, Targets.PlayersCount(2), playersCountShown == 2));
            }
            else if (takes.Count > 1)
            {
                rowItems.Add(new BandItem(string.Empty)); // слот 1 пуст: «‹» стоит в слоте 2
            }

            if (takes.Count > 1)
            {
                // «‹»/«›» — команды таблицы (T111f5d2d): цель — соседнее исполнение на момент
                // сборки ряда (ряд перестраивается при каждой смене исполнения, SetTakes и
                // SetRecord); соседа нет — кнопка выключается (ApplyTakeSteps) без команды
                // и без действия (T111f5d2z1)
                var index = TakesOrder.IndexOf(takes, current);
                var prevSeq = index > 0 ? takes[index - 1].Seq : null;
                var nextSeq = index >= 0 && index < takes.Count - 1 ? takes[index + 1].Seq : null;
                prevItemIndex = rowItems.Count;
                // текст вместо одного знака (ux-menu, замечание 3, T112z-e3-b): «‹» высотой
                // около 7 px с двух-трёх метров не виден; слова читаются, команды прежние
                rowItems.Add(prevSeq != null ? new BandItem("‹ Предыдущее", CommandKind.Press, Targets.RecordTake(prevSeq)) : new BandItem("‹ Предыдущее"));
                rowItems.Add(new BandItem(string.Empty, TakeLabel(takes, current, layoutHeight))); // подпись «Исполнение N из M» — не цель
                nextItemIndex = rowItems.Count;
                rowItems.Add(nextSeq != null ? new BandItem("Следующее ›", CommandKind.Press, Targets.RecordTake(nextSeq)) : new BandItem("Следующее ›"));
            }

            return (rowItems, prevItemIndex, nextItemIndex);
        }
        /// <summary>Подсветка кнопок исполнений «‹»/«›» (S145, T109lc): на первом исполнении
        /// «‹» выключена, на последнем «›»; выбор соседнего исполнения подаёт команда таблицы
        /// (T111f5d2d), как у прежних кнопок ряда исполнений (T95, раздел 7).</summary>
        internal static void ApplySteps(IReadOnlyList<RecordEntry> takes, RecordEntry? current, Button? prev, Button? next)
        {
            var index = TakesOrder.IndexOf(takes, current);
            if (prev != null)
            {
                prev.IsEnabled = index > 0;
                prev.Opacity = index > 0 ? 1.0 : 0.4;
            }

            if (next != null)
            {
                next.IsEnabled = index >= 0 && index < takes.Count - 1;
                next.Opacity = next.IsEnabled ? 1.0 : 0.4;
            }
        }
        /// <summary>Подпись «Исполнение N из M» ряда карточки записи (S145, T110y2): не цель
        /// жеста; одно исполнение — подпись без счёта («Танцор 2»).</summary>
        private static TextBlock TakeLabel(IReadOnlyList<RecordEntry> takes, RecordEntry? current, double layoutHeight)
        {
            var index = TakesOrder.IndexOf(takes, current);
            var text = takes.Count > 1
                ? "Исполнение " + Math.Max(0, index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " из " + takes.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : RecordCardTexts.TakeTitle(current!, Math.Max(0, index));
            return GameStyle.MakeText(text, 0.028 * layoutHeight, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
        }
    }
}
