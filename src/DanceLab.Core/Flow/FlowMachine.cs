// T111f1+T111f2c1: автомат состояний игры (specs/player/trial-architecture.md, Contract «Ядро:
// автомат состояний»): чистый — без событий, ввода-вывода и времени; состояние игры
// меняет только он (принцип 8), команда без строки ничего не делает (принцип 9).
// Изменение trial-architecture-change.md, этап A (задача A1): на каждый ключ таблицы —
// упорядоченный список вариантов строк (применяемая строка идёт первой), машина отдаёт
// варианты через Rows и подбирает первый подходящий через Find; Send остаётся обёрткой
// над ними и снимается в задаче A2 этапа A. Поведение не меняется: на этапе A каждый
// ключ держит ровно один вариант с пустым условием.

namespace DanceLab.Core.Flow
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Машина: подбирает строку команды по таблице вариантов. Ключи словаря — FlowState;
    /// значение — варианты строки: ключ FlowKey (вид команды, для Press — цель) →
    /// упорядоченный список строк, применяемая строка идёт первой (изменение
    /// trial-architecture-change.md; на этапе A в списке ровно одна строка).
    /// </summary>
    public sealed class FlowMachine
    {
        private static readonly IReadOnlyList<FlowEdge> NoRows = Array.Empty<FlowEdge>();

        private readonly IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> _table;

        /// <summary>Таблица вариантов переходов и начальное состояние; таблица не меняется машиной.</summary>
        public FlowMachine(
            IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> table,
            FlowState start)
        {
            _table = table ?? throw new ArgumentNullException(nameof(table));
            State = start;
        }

        /// <summary>Текущее состояние игры; писатель только машина.</summary>
        public FlowState State { get; private set; }

        /// <summary>
        /// Варианты строки для команды в текущем состоянии (изменение
        /// trial-architecture-change.md): точный ключ (Kind, TargetId для Press, иначе null);
        /// точного ключа нет, вид — Press и в цели есть двоеточие — список ключа-префикса
        /// «часть цели до последнего двоеточия включительно» (T111f3a, составные цели вида
        /// «имя:аргумент»); строк нет — пустой список. Состояние не меняет.
        /// </summary>
        public IReadOnlyList<FlowEdge> Rows(FlowCommand command)
        {
            if (_table.TryGetValue(State, out var row))
            {
                var key = new FlowKey(command.Kind, command.Kind == CommandKind.Press ? command.TargetId : null);
                if (row.TryGetValue(key, out var edges))
                {
                    return edges;
                }

                var byPrefix = RowsByPrefix(command, row);
                if (byPrefix != null)
                {
                    return byPrefix;
                }
            }

            return NoRows;
        }

        /// <summary>
        /// Первый вариант строки для команды, чьё условие прошёл pass (изменение
        /// trial-architecture-change.md): перебор Rows по порядку, первый истинный —
        /// результат; ни один не прошёл — null. Состояние не меняет: смена состояния по
        /// выбранной строке — отдельный Jump(edge.To) тем же единственным входом записи.
        /// </summary>
        public FlowEdge? Find(FlowCommand command, Func<FlowEdge, bool> pass)
        {
            foreach (var edge in Rows(command))
            {
                if (pass(edge))
                {
                    return edge;
                }
            }

            return null;
        }

        /// <summary>
        /// Применение строки: Find по условию «истина», состояние меняется на To,
        /// возвращается шаг. Снимается в задаче A2 этапа A (изменение
        /// trial-architecture-change.md): переходник переходит на Find и Jump.
        /// </summary>
        public FlowStep? Send(FlowCommand command)
        {
            var edge = Find(command, _ => true);
            if (edge == null)
            {
                return null;
            }

            var from = State;
            Jump(edge.To);
            return new FlowStep(from, command, edge.To, edge.Action, edge.AlsoTo, edge.Guard);
        }

        /// <summary>
        /// Подбор вариантов Press по префиксу составной цели (T111f3a): вид — Press и в цели
        /// есть двоеточие — варианты ищутся по ключу «часть цели до последнего двоеточия
        /// включительно» (PauseCamera:c03 → PauseCamera:). Точный ключ имеет приоритет
        /// (Rows ищет им раньше); цели без двоеточия и виды, не равные Press, префиксом
        /// не ищутся; строк нет — null.
        /// </summary>
        private static IReadOnlyList<FlowEdge>? RowsByPrefix(
            FlowCommand command,
            IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> row)
        {
            if (command.Kind != CommandKind.Press || command.TargetId == null)
            {
                return null;
            }

            var colon = command.TargetId.LastIndexOf(':');
            if (colon < 0)
            {
                return null;
            }

            var prefix = new FlowKey(CommandKind.Press, command.TargetId.Substring(0, colon + 1));
            return row.TryGetValue(prefix, out var edges) ? edges : null;
        }

        /// <summary>Программная смена состояния без действия (старт, снимок, проверка).</summary>
        public void Jump(FlowState state)
        {
            State = state;
        }
    }
}
