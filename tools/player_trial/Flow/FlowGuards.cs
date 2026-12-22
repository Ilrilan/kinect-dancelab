// Изменение автомата состояний (specs/player/trial-architecture-change.md, Contract
// «дельта», «Правила для действий», правила 3 и 6): реестр именованных условий строк —
// фичи регистрируют условия по именам из таблицы (PlayerFlow.Guards), как действия в
// FlowActions. Повтор имени и незарегистрированное имя — InvalidOperationException:
// несоответствие таблице и реестру — ошибка сборки, молчать нельзя. Условие читает
// данные и прежний шаг, ничего не меняет.

namespace PlayerTrial
{
    using System;
    using System.Collections.Generic;
    using DanceLab.Core.Flow;

    /// <summary>Реестр «имя условия → проверка строки».</summary>
    internal sealed class FlowGuards
    {
        private readonly Dictionary<string, Func<FlowStep, bool>> conditions =
            new Dictionary<string, Func<FlowStep, bool>>(StringComparer.Ordinal);

        /// <summary>Регистрация условия по имени из таблицы (PlayerFlow.Guards); пустое имя — ArgumentException,
        /// повтор имени — InvalidOperationException.</summary>
        public void Register(string guard, Func<FlowStep, bool> condition)
        {
            if (string.IsNullOrEmpty(guard))
            {
                throw new ArgumentException("имя условия пусто", nameof(guard));
            }

            if (conditions.ContainsKey(guard))
            {
                throw new InvalidOperationException("условие уже зарегистрировано: " + guard);
            }

            conditions.Add(guard, condition ?? throw new ArgumentNullException(nameof(condition)));
        }

        /// <summary>Проверка условия шага: Guard пуст — истина (условия нет); имя не зарегистрировано —
        /// InvalidOperationException. Условие читает данные и прежний шаг, ничего не меняет.</summary>
        public bool Pass(FlowStep step)
        {
            if (step.Guard == null)
            {
                return true;
            }

            if (!conditions.TryGetValue(step.Guard, out var condition))
            {
                throw new InvalidOperationException("условие не зарегистрировано: " + step.Guard);
            }

            return condition(step);
        }

        /// <summary>Имя зарегистрировано: поверхность проверки подключения окна —
        /// после создания окна все условия таблицы зарегистрированы.</summary>
        public bool IsRegistered(string guard)
        {
            return conditions.ContainsKey(guard);
        }
    }
}
