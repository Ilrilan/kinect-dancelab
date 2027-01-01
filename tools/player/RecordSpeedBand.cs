// RecordSpeedBand.cs — полоса скорости карточки записи: ступени скорости («0,5×», «1×»,
// «1,5×», «2×») объявляют команду таблицы Press с целью Speed:<значение> (T111f11c, S5),
// мышь и жест ведёт таблица; затем «Ракурс ›» и «Старт», подсветка выбранной ступени.
// Вынесено из PreGameChrome.Card.cs (T111f8sl26).

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Полоса карточки записи (S145, T110y2): ступени скорости — команды таблицы Press
    /// с целью Speed:<значение> (T111f11c, S5), мышь и жест ведёт таблица; «Ракурс ›» и
    /// «Старт», подсветка ступеней по запомненной скорости.
    /// </summary>
    internal static class RecordSpeedBand
    {
        /// <summary>Элементы полосы карточки записи (S145): «0,5×», «1×», «1,5×», «2×» —
        /// ступени со своей скоростью, каждая объявляет команду Press с целью
        /// Speed:<значение> (T111f11c, S5), текущая подсвечена; затем «Ракурс ›» и
        /// «Старт» — последняя, главная кнопка: акцент всегда.</summary>
        internal static BandItem[] Items((string Text, double Speed)[] steps, double? shownSpeed)
        {
            var items = new List<BandItem>();
            foreach (var (stepText, stepSpeed) in steps)
            {
                items.Add(new BandItem(stepText, CommandKind.Press, Targets.Speed(stepSpeed),
                    selected: shownSpeed != null && Math.Abs(stepSpeed - shownSpeed.Value) <= 0.01));
            }

            // «Ракурс ›» и «Старт» — команды таблицы (T111f5d2d): мышь и жест ведёт таблица
            // переходов; Show(Camera) и старт исполняют зарегистрированные действия окна
            // (MainWindow.Flow.Record.cs, Record.Camera и Record.Start)
            items.Add(new BandItem("Ракурс ›", CommandKind.Press, Targets.RecordCamera));
            items.Add(new BandItem(CommandLabels.Start, CommandKind.Press, Targets.RecordStart, selected: true));
            return items.ToArray();
        }
        /// <summary>Подсветка ступеней скорости из запомненного: выбранная на акценте,
        /// остальные второстепенные; скорость вне ступеней — не подсвечена ни одна. Ступень
        /// берётся из пары «кнопка — ступень» (T111f2c3): подпись кнопки значением не служит.</summary>
        internal static void Highlight(List<(Button Button, double Step)> buttons, double? shownSpeed)
        {
            foreach (var (button, step) in buttons)
            {
                TargetButtons.MarkTargetSelected(button, shownSpeed != null && Math.Abs(step - shownSpeed.Value) <= 0.01);
            }
        }
    }
}
