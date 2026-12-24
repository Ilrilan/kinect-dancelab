// T111f4a: копирование клеток экрана в шаги при сборке таблицы (specs/player/trial-pregame-states.md,
// «Механизм», пункт 2): строка, объявленная для экрана (пустой шаг), действует на каждом шаге
// экрана; строка, объявленная для шага, заменяет на этом шаге клетку экрана с тем же ключом.
// Копию делает сборщик таблицы один раз при первом обращении (ExpandStepRows, зовёт
// статический конструктор PlayerFlow.cs после слияния семейств); машина и координатор
// не меняются. Сегодня семейства состояний с шагами не объявляют, поэтому на каждом шаге
// лежит точная копия строки экрана.

namespace DanceLab.Core.Flow
{
    using System;
    using System.Collections.Generic;

    /// <summary>Часть таблицы: разлив строк экранов в шаги (T111f4a).</summary>
    public static partial class PlayerFlow
    {
        /// <summary>Копирование строки каждого экрана с шагами (PreGameSteps.All) в каждый его
        /// шаг: копия строки экрана (ключи те же, списки вариантов те же, цели не меняются),
        /// поверх которой кладутся клетки состояния шага, объявленные семействами (тот же
        /// FlowKey заменяется целиком, новый ключ добавляется); результат — строка состояния
        /// шага. Строка экрана остаётся как была; ступень Play не трогается. Ошибки сборки
        /// (InvalidOperationException с именем состояния): состояние с непустым шагом у экрана
        /// без шагов; шаг, которого нет в PreGameSteps.Of(экрана); у экрана с шагами нет строки.</summary>
        internal static void ExpandStepRows(
            IDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> table)
        {
            foreach (var state in table.Keys)
            {
                if (state.Stage == Stage.PreGame && !string.IsNullOrEmpty(state.Step)
                    && !PreGameSteps.Has(state.Screen, state.Step))
                {
                    throw new InvalidOperationException(state.Name + ": шаг экрана неизвестен");
                }
            }

            foreach (var pair in PreGameSteps.All)
            {
                var screen = FlowState.PreGame(pair.Key);
                if (!table.TryGetValue(screen, out var screenRow))
                {
                    throw new InvalidOperationException(screen.Name + ": у экрана с шагами нет строки");
                }

                foreach (var step in pair.Value)
                {
                    var state = FlowState.PreGame(pair.Key, step);
                    var row = CopyRow(screenRow);
                    if (table.TryGetValue(state, out var stepRow))
                    {
                        foreach (var cell in stepRow)
                        {
                            row[cell.Key] = cell.Value;
                        }
                    }

                    table[state] = row;
                }
            }
        }
    }
}
