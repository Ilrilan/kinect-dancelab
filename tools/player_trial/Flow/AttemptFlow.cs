// T111f3b4: реализация поверхности хода фичи попытки (specs/player/trial-play-states.md,
// «Контракт (проект)» → «Поверхность хода фичи попытки»): источник Program и подача в общий
// вход; стиль соседей — FlowCoordinator.cs и FlowActions.cs. Фича попытки переходников ввода
// не знает (принцип 1 родительского контракта, К7): окно отдаёт ей эту поверхность
// в конструкторе, как IAttemptActions.

namespace PlayerTrial
{
    using System;
    using DanceLab.Core.Flow;

    /// <summary>Раковина событий попытки: Emit подаёт команду в общий вход с источником
    /// Program; маршалирование в поток интерфейса ведёт UserInput (К9).</summary>
    internal sealed class AttemptFlow : IAttemptFlow
    {
        private readonly UserInput input;

        public AttemptFlow(UserInput input)
        {
            this.input = input ?? throw new ArgumentNullException(nameof(input));
        }

        /// <summary>Событие попытки в автомат: тот же вид и та же цель, источник Program
        /// (спека trial-play-states.md, «Команды и события ступени Play», «Путь события»).</summary>
        public void Emit(CommandKind kind, string? targetId)
        {
            input.Submit(new FlowCommand(kind, targetId, FlowSource.Program));
        }
    }
}
