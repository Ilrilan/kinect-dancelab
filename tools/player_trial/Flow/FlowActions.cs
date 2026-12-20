// T111f2b1: реестр именованных действий (specs/player/trial-architecture.md, Contract
// «Переходники: один вход команд»): фичи регистрируют обработчики по именам из таблицы
// (PlayerFlow.Actions). Повтор имени и незарегистрированное имя — InvalidOperationException:
// несоответствие таблице и реестру — ошибка сборки, молчать нельзя.

namespace PlayerTrial
{
    using System;
    using System.Collections.Generic;
    using DanceLab.Core.Flow;

    /// <summary>Реестр «имя действия → обработчик шага».</summary>
    internal sealed class FlowActions
    {
        private readonly Dictionary<string, Action<FlowStep>> handlers =
            new Dictionary<string, Action<FlowStep>>(StringComparer.Ordinal);

        /// <summary>Регистрация обработчика по имени из таблицы; повтор имени — InvalidOperationException.</summary>
        public void Register(string action, Action<FlowStep> handler)
        {
            if (string.IsNullOrEmpty(action))
            {
                throw new ArgumentException("имя действия пусто", nameof(action));
            }

            if (handlers.ContainsKey(action))
            {
                throw new InvalidOperationException("действие уже зарегистрировано: " + action);
            }

            handlers.Add(action, handler ?? throw new ArgumentNullException(nameof(handler)));
        }

        /// <summary>Исполнение действия шага; имя не зарегистрировано — InvalidOperationException.</summary>
        public void Execute(FlowStep step)
        {
            if (!handlers.TryGetValue(step.Action, out var handler))
            {
                throw new InvalidOperationException("действие не зарегистрировано: " + step.Action);
            }

            handler(step);
        }

        /// <summary>Имя зарегистрировано (T111f2b2): поверхность проверки подключения окна —
        /// после создания окна все действия таблицы для Confirm и Cancel зарегистрированы.</summary>
        public bool IsRegistered(string action)
        {
            return handlers.ContainsKey(action);
        }
    }
}
