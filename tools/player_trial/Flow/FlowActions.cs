// T111f2b1: реестр именованных действий (specs/player/trial-architecture.md, Contract
// «Переходники: один вход команд»): фичи регистрируют обработчики по именам из таблицы
// (PlayerFlow.Actions). Повтор имени и незарегистрированное имя — InvalidOperationException:
// несоответствие таблице и реестру — ошибка сборки, молчать нельзя.
// С задачи C1b изменения автомата (specs/player/trial-architecture-change.md) регистрация может
// нести причину журнала: координатор ставит её до смены шага, тело действия причин не пишет.

namespace PlayerTrial
{
    using System;
    using System.Collections.Generic;
    using DanceLab.Core.Flow;

    /// <summary>Реестр «имя действия → обработчик шага и его причина журнала».</summary>
    internal sealed class FlowActions
    {
        private readonly Dictionary<string, (Action<FlowStep> Handler, string? Reason)> handlers =
            new Dictionary<string, (Action<FlowStep>, string?)>(StringComparer.Ordinal);

        /// <summary>Регистрация обработчика по имени из таблицы; повтор имени — InvalidOperationException.
        /// Причина (необязательный третий аргумент, C1b): явная причина журнала для смен не от ввода
        /// (часы, поза остановки, конец носителя); её ставит координатор до смены шага.</summary>
        public void Register(string action, Action<FlowStep> handler, string? reason = null)
        {
            if (string.IsNullOrEmpty(action))
            {
                throw new ArgumentException("имя действия пусто", nameof(action));
            }

            if (handlers.ContainsKey(action))
            {
                throw new InvalidOperationException("действие уже зарегистрировано: " + action);
            }

            handlers.Add(action, (handler ?? throw new ArgumentNullException(nameof(handler)), reason));
        }

        /// <summary>Причина журнала действия по имени из таблицы (C1b); причины нет или имя не
        /// зарегистрировано — null.</summary>
        public string? ReasonOf(string action)
        {
            return handlers.TryGetValue(action, out var entry) ? entry.Reason : null;
        }

        /// <summary>Исполнение действия шага; имя не зарегистрировано — InvalidOperationException.</summary>
        public void Execute(FlowStep step)
        {
            if (!handlers.TryGetValue(step.Action, out var entry))
            {
                throw new InvalidOperationException("действие не зарегистрировано: " + step.Action);
            }

            entry.Handler(step);
        }

        /// <summary>Имя зарегистрировано (T111f2b2): поверхность проверки подключения окна —
        /// после создания окна все действия таблицы для Confirm и Cancel зарегистрированы.</summary>
        public bool IsRegistered(string action)
        {
            return handlers.ContainsKey(action);
        }
    }
}
