// T112s-b12-a (по ревью): единый поиск цели перехода для вызовов без ребра. Обёртки окна
// для прямых вызовов (Regression, StartupProfileShots) и тесты берут имя шага из таблицы
// одной функцией с одним владельцем; путь «строка, клетка, вариант» нигде не дублируется.
// Вариант клетки не берётся молча: первый вариант без guard; если таких нет, явная ошибка
// с именем строки.

namespace DanceLab.Core.Flow
{
    using System;
    using System.Collections.Generic;

    /// <summary>Цель перехода для вызова без ребра (T112s-b12-a): To.Step первого варианта
    /// клетки таблицы без guard; вариант с guard первым не берётся молча, ошибки несут имя
    /// строки. Функция одна: её зовут обёртки окна и тесты, копий пути поиска нет.</summary>
    public static class FlowEdgeTarget
    {
        /// <summary>Имя шага цели: первый вариант клетки без guard; строки или клетки нет,
        /// либо без guard вариантов нет, это InvalidOperationException с именем строки.</summary>
        public static string StepOf(FlowState from, FlowKey key)
        {
            var cell = new FlowKeyDisplay(key);
            if (!PlayerFlow.Table.TryGetValue(from, out var row)
                || !row.TryGetValue(key, out var edges))
            {
                throw new InvalidOperationException("строки таблицы нет: " + from.Name + " " + cell);
            }

            foreach (var edge in edges)
            {
                if (edge.Guard == null)
                {
                    return edge.To.Step;
                }
            }

            throw new InvalidOperationException("варианта без guard в строке нет: " + from.Name + " " + cell);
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
