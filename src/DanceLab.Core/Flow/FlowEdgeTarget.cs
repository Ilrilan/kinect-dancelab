// T112s-b12-a (по ревью): единый поиск цели перехода для вызовов без ребра. Обёртки окна
// для прямых вызовов (Regression, StartupProfileShots) и тесты берут имя шага из таблицы
// одной функцией с одним владельцем; путь «строка, клетка, вариант» нигде не дублируется.
// Вариант клетки не берётся молча: перегрузка без guard берёт первый вариант без guard;
// перегрузка с guard (T112s-b12-b, по ревью) берёт вариант с названным guard. Ошибки
// различают отсутствие строки, отсутствие клетки и отсутствие нужного варианта и несут
// имя строки, клетки и guard.

namespace DanceLab.Core.Flow
{
    using System;
    using System.Collections.Generic;

    /// <summary>Цель перехода для вызова без ребра (T112s-b12-a): To.Step варианта клетки
    /// таблицы; вариант с guard первым не берётся молча, ошибки несут имя строки и клетки.
    /// Функция одна: её зовут обёртки окна и тесты, копий пути поиска нет.</summary>
    public static class FlowEdgeTarget
    {
        /// <summary>Имя шага цели: первый вариант клетки без guard; строки или клетки нет,
        /// либо без guard вариантов нет, это InvalidOperationException с именем строки
        /// и клетки.</summary>
        public static string StepOf(FlowState from, FlowKey key)
        {
            foreach (var edge in RowOf(from, key))
            {
                if (edge.Guard == null)
                {
                    return edge.To.Step;
                }
            }

            throw new InvalidOperationException("варианта без guard в строке нет: " + from.Name + " " + new FlowKeyDisplay(key));
        }

        /// <summary>Имя шага цели: To варианта клетки с guard с именем guard (T112s-b12-b,
        /// по ревью); строки или клетки нет, либо варианта с таким guard нет, это
        /// InvalidOperationException с именами строки, клетки и guard.</summary>
        public static string StepOf(FlowState from, FlowKey key, string guard)
        {
            foreach (var edge in RowOf(from, key))
            {
                if (edge.Guard == guard)
                {
                    return edge.To.Step;
                }
            }

            throw new InvalidOperationException("варианта с guard в строке нет: " + from.Name + " " + new FlowKeyDisplay(key) + " guard " + guard);
        }

        /// <summary>Варианты клетки строки таблицы: строки или клетки нет, это
        /// InvalidOperationException с именем строки и клетки.</summary>
        private static IReadOnlyList<FlowEdge> RowOf(FlowState from, FlowKey key)
        {
            if (!PlayerFlow.Table.TryGetValue(from, out var row)
                || !row.TryGetValue(key, out var edges))
            {
                throw new InvalidOperationException("строки таблицы нет: " + from.Name + " " + new FlowKeyDisplay(key));
            }

            return edges;
        }

        /// <summary>Имя клетки для текстов ошибок: вид команды и цель, если названа.</summary>
        private readonly struct FlowKeyDisplay
        {
            private readonly FlowKey key;

            internal FlowKeyDisplay(FlowKey key)
            {
                this.key = key;
            }

            public override string ToString()
            {
                return "(" + key.Kind + ", " + (key.TargetId ?? "без цели") + ")";
            }
        }
    }
}
