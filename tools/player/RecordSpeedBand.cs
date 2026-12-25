// RecordSpeedBand.cs — полоса скорости карточки записи: элементы полосы по ступеням
// («0,5×», «1×», «1,5×», «2×») с командами «Ракурс ›» и «Старт», подсветка выбранной
// ступени. Вынесено из PreGameChrome.Card.cs (T111f8sl26): код перенесён слово в слово;
// состояние класса (ступени, скорость, событие скорости) пришло параметрами метода.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Полоса карточки записи (S145, T110y2): ступени скорости, «Ракурс ›» и «Старт»,
    /// подсветка ступеней по запомненной скорости. Код перенесён из PreGameChrome.Card.cs
    /// без изменений (T111f8sl26).
    /// </summary>
    internal static class RecordSpeedBand
    {
        /// <summary>Элементы полосы карточки записи (S145): «0,5×», «1×», «1,5×», «2×» —
        /// ступени со своей скоростью (текущая подсвечена, выбор подаёт speedSelected),
        /// затем «Ракурс ›» и «Старт» — последняя, главная кнопка: акцент всегда.</summary>
        internal static BandItem[] Items((string Text, double Speed)[] steps, double? shownSpeed, Action<double>? speedSelected)
        {
            var items = new List<BandItem>();
            foreach (var (stepText, stepSpeed) in steps)
            {
                double speed = stepSpeed;
                void Pick()
                {
                    speedSelected?.Invoke(speed);
                }

                items.Add(new BandItem(stepText, (Action)Pick,
                    shownSpeed != null && Math.Abs(stepSpeed - shownSpeed.Value) <= 0.01));
            }

            // «Ракурс ›» и «Старт» — команды таблицы (T111f5d2d): мышь и жест ведёт таблица
            // переходов; Show(Camera) и старт исполняют зарегистрированные действия окна
            // (MainWindow.Flow.Record.cs, Record.Camera и Record.Start)
            items.Add(new BandItem("Ракурс ›", CommandKind.Press, Targets.RecordCamera));
            items.Add(new BandItem("Старт", CommandKind.Press, Targets.RecordStart, selected: true));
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
