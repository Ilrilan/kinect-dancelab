// T111f1+T111f2c1: автомат состояний игры (specs/player/trial-architecture.md, Contract «Ядро:
// автомат состояний»): чистый — без событий, ввода-вывода и времени; состояние игры
// меняет только он (принцип 8), команда без строки ничего не делает (принцип 9).

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>
    /// Машина: применяет команду к состоянию по таблице переходов. Ключи словаря — FlowState;
    /// строка одна на пару (состояние, ключ FlowKey: вид команды, для Press — цель).
    /// </summary>
    public sealed class FlowMachine
    {
        private readonly IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>> _table;

        /// <summary>Таблица переходов и начальное состояние; таблица не меняется машиной.</summary>
        public FlowMachine(
            IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>> table,
            FlowState start)
        {
            _table = table ?? throw new System.ArgumentNullException(nameof(table));
            State = start;
        }

        /// <summary>Текущее состояние игры; писатель только машина.</summary>
        public FlowState State { get; private set; }

        /// <summary>
        /// Ключ команды — (Kind, TargetId) для Press, (Kind, null) для остальных видов.
        /// Строки нет — null, состояние не меняется; есть — состояние меняется на To, возвращается шаг.
        /// </summary>
        public FlowStep? Send(FlowCommand command)
        {
            var key = new FlowKey(command.Kind, command.Kind == CommandKind.Press ? command.TargetId : null);
            if (_table.TryGetValue(State, out var row)
                && row.TryGetValue(key, out var edge))
            {
                var from = State;
                State = edge.To;
                return new FlowStep(from, command, edge.To, edge.Action);
            }

            return null;
        }

        /// <summary>Программная смена состояния без действия (старт, снимок, проверка).</summary>
        public void Jump(FlowState state)
        {
            State = state;
        }
    }
}
