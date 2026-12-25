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

        /// <summary>Клетка строки шага для задач семейств (T111f4b2): ключ (kind, target) —
        /// для Press семейство передаёт цель, для остальных видов null; варианты идут
        /// в порядке перечисления, каждый — FlowEdge(Guard, To, Action). Пустой список
        /// вариантов — ArgumentException.</summary>
        internal static KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>> StepCell(
            CommandKind kind,
            string? target,
            params (string? Guard, FlowState To, string Action)[] variants)
        {
            if (variants == null || variants.Length == 0)
            {
                throw new ArgumentException("клетка строки шага без вариантов: " + kind, nameof(variants));
            }

            var edges = new FlowEdge[variants.Length];
            for (var i = 0; i < variants.Length; i++)
            {
                edges[i] = new FlowEdge(variants[i].Guard, variants[i].To, variants[i].Action);
            }

            return new KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>>(new FlowKey(kind, target), edges);
        }

        /// <summary>Строка состояния шага для задач семейств (T111f4b2): клетки кладутся
        /// в новую строку состояния; повтор ключа в одной строке и повтор состояния —
        /// InvalidOperationException с именем состояния и ключа.</summary>
        internal static void AddStepRow(
            Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> rows,
            FlowState state,
            params KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>>[] cells)
        {
            if (rows.ContainsKey(state))
            {
                throw new InvalidOperationException("строка шага уже объявлена: " + state.Name);
            }

            var row = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>();
            foreach (var cell in cells)
            {
                if (row.ContainsKey(cell.Key))
                {
                    throw new InvalidOperationException(state.Name + ": повтор ключа строки шага: " + cell.Key);
                }

                row.Add(cell.Key, cell.Value);
            }

            rows.Add(state, row);
            PreGameSteps.DeclareStepRows(state.Screen); // T111f4b4: признак объявленной строки шагов
        }

        /// <summary>Есть ли у экрана клетка ответа «нет» (T111f4b3): так вид решает, показывать
        /// ли кнопку «Нет» шапки (NoButtonShown). Клетка (Cancel, null) ищется в строке состояния
        /// экрана и в строках его шагов: прежнее правило смотрело только строку экрана, а задачи
        /// семейств переносят клетку на шаги.</summary>
        public static bool ScreenHasCancel(PreGameScreen screen)
        {
            if (PlayerFlow.Table.TryGetValue(FlowState.PreGame(screen), out var row)
                && row.ContainsKey(new FlowKey(CommandKind.Cancel, null)))
            {
                return true;
            }

            foreach (var step in PreGameSteps.Of(screen))
            {
                if (PlayerFlow.Table.TryGetValue(FlowState.PreGame(screen, step), out var stepRow)
                    && stepRow.ContainsKey(new FlowKey(CommandKind.Cancel, null)))
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Часть PreGameSteps: признак объявленных строк шагов (T111f4b4, часть 1).
    /// Каждый вызов AddStepRow запоминает экран объявленной строки шагов; строки-копии,
    /// которые строит ExpandStepRows, признак не ставят. Тесты общего правила (есть ли у
    /// экрана строки шагов от семейств) спрашивают HasDeclaredStepRows вместо рукописного
    /// набора экранов: новый экран с строками шагов входит в правило сам.</summary>
    public static partial class PreGameSteps
    {
        private static readonly object DeclaredLock = new object();
        private static readonly HashSet<PreGameScreen> DeclaredScreens = new HashSet<PreGameScreen>();

        /// <summary>Запомнить экран объявленной строки шагов (зовёт AddStepRow при сборке).</summary>
        internal static void DeclareStepRows(PreGameScreen screen)
        {
            lock (DeclaredLock)
            {
                DeclaredScreens.Add(screen);
            }
        }

        /// <summary>Объявлены ли для экрана строки шагов семейством (T111f4b4, часть 1):
        /// истинно, если AddStepRow строил строку хотя бы одного шага экрана; копии строк
        /// экрана в шагах (ExpandStepRows) признак не ставят. Читают только тесты ядра
        /// (T111f4b4, хвост: открытая поверхность не нужна).</summary>
        internal static bool HasDeclaredStepRows(PreGameScreen screen)
        {
            lock (DeclaredLock)
            {
                return DeclaredScreens.Contains(screen);
            }
        }
    }
}
