// Изменение specs/player/trial-architecture-change.md, этап B, задача B2 (рестарт и
// старт): имена условий строк ступени Play для PlayerFlow.Guards. Единый источник имён
// условий — принцип 7 родительского контракта (specs/player/trial-architecture.md);
// по образцу Targets.cs.

namespace DanceLab.Core.Flow
{
    /// <summary>
    /// Единый источник имён условий строк ступени Play (изменение
    /// specs/player/trial-architecture-change.md, «Contract (дельта)», этап B, задача B2):
    /// таблица называет условия этими именами, окно регистрирует проверки по тем же
    /// именам в FlowGuards; условие читает данные и прежний шаг, ничего не меняет.
    /// </summary>
    public static class PlayGuards
    {
        /// <summary>Нужна начальная поза: ожидание включено, когда есть сенсорная сессия
        /// или её суррогат (S104, T109n).</summary>
        public const string GateWanted = "GateWanted";

        /// <summary>Таймер отсчёта попытки идёт (T109m5).</summary>
        public const string CountdownRunning = "CountdownRunning";

        /// <summary>После тика отсчёт ещё не нулевой: остаток больше 1 (S14).</summary>
        public const string CountdownNotLastTick = "CountdownNotLastTick";
    }
}
