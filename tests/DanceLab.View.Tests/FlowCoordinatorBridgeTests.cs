// T111f5d2a4: мост — свойство Bridge строки таблицы, не приставка имени действия.
// T111f4k2: оба факта о Bridge сняты вместе со свойством-пометкой в таблице — строк-мостов
// больше нет, координатор сверяет исход строки всегда (FlowCoordinator.Transition), что
// держат факты сверки FlowCoordinatorOutcomeTests («окно осталось» и его отсутствие).

namespace DanceLab.View.Tests
{
    /// <summary>Бывшие факты Bridge координатора (T111f5d2a4) сняты: пометки Bridge в
    /// таблице нет (T111f4k2), сверка исхода выполняется всегда.</summary>
    public class FlowCoordinatorBridgeTests
    {
    }
}
