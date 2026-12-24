// События до игры (T111f4, specs/player/trial-pregame-states.md, «Механизм» п.4): фича подаёт
// их через эту поверхность, переходников ввода фича не знает (принцип 1 родительского
// контракта, К7) — виды-события до игры принимает только источник Program. Окно создаёт
// раковину рядом с AttemptFlow; фичам поверхность передают в конструкторах задачи семейств
// (T111f4c-j), сейчас получателей нет и поведение игры не меняется.

namespace PlayerTrial
{
    using System;
    using DanceLab.Core.Flow;

    /// <summary>Раковина событий до игры: Emit подаёт команду в общий вход с источником
    /// Program; маршалирование в поток интерфейса ведёт UserInput (К9).</summary>
    internal interface IPreGameFlow
    {
        /// <summary>Событие до игры в автомат: тот же вид и та же цель (данные события в
        /// TargetId), источник Program.</summary>
        void Emit(CommandKind kind, string? targetId);
    }

    /// <summary>Реализация поверхности событий до игры.</summary>
    internal sealed class PreGameFlow : IPreGameFlow
    {
        private readonly UserInput input;

        /// <summary>Часть окно отдаёт в конструкторе: вход команд.</summary>
        public PreGameFlow(UserInput input)
        {
            this.input = input ?? throw new ArgumentNullException(nameof(input));
        }

        /// <summary>Событие до игры в автомат: тот же вид и та же цель, источник Program
        /// (спека trial-pregame-states.md, «Механизм» п.4).</summary>
        public void Emit(CommandKind kind, string? targetId)
        {
            input.Submit(new FlowCommand(kind, targetId, FlowSource.Program));
        }
    }
}
