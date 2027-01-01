// Flow/LoginReturnStep.cs — программный переход возврата в начало (S131, T131b2, T112s-c9):
// координатора держит слой потока (specs/player/architecture.md, правило зависимостей: от
// FlowCoordinator фичи не зависят, К7), фича входа даёт лишь тело (LoginReturn.ReturnToStartBody).
// Прежде координатор держала сама фича Features/LoginReturn.cs. Поведение прежнее: одна строка
// flow «; Program; возврат в начало: причина» после тела, показы экранов внутри строк не пишут.
// В таблицу потока не переносится: переход возможен с любого экрана (Play и PreGame), строк
// таблицы «в начало» нет — программный переход с телом для этого и существует (T111f6b).

namespace DanceLab.Player
{
    using System;
    using DanceLab.Core.Flow;

    /// <summary>Шаг слоя потока: программный переход возврата в начало (T112s-c9). Ведёт
    /// координатор (Program), тело перехода исполняет фича входа.</summary>
    internal sealed class LoginReturnStep
    {
        private readonly FlowCoordinator coordinator;
        private readonly LoginReturn loginReturn;

        /// <summary>Окно отдаёт в конструкторе готовые координатор и фичу (MainWindow.Login).</summary>
        internal LoginReturnStep(FlowCoordinator coordinator, LoginReturn loginReturn)
        {
            this.coordinator = coordinator ?? throw new ArgumentNullException(nameof(coordinator));
            this.loginReturn = loginReturn ?? throw new ArgumentNullException(nameof(loginReturn));
        }

        /// <summary>Возврат в начало с причиной «возврат в начало: …»: одна строка flow
        /// (Program), автомат следует за окном после тела.</summary>
        internal void ReturnToStart(string reason) =>
            coordinator.Program("возврат в начало: " + reason, () => loginReturn.ReturnToStartBody(reason));
    }
}
