// Тесты списка кнопок полосы «Параметров сцены» по режиму (S117, T109t1; S133). Вынесено
// вместе с типом SceneParamsBandItems (T111f8sl22).

using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneParamsBandItemsTests
    {
        private static readonly double[] DiagonalSteps = { 43, 50, 55, 65 };

        [Fact]
        public void DiagonalModeListsStepsThenHeightThenSave()
        {
            var (items, heightTitles) = SceneParamsBandItems.Build(false, DiagonalSteps);
            Assert.Equal(new[] { "43", "50", "55", "65", "Высота сенсора ›", "Сохранить" },
                items.Select(i => i.Text).ToArray());
            Assert.Equal(new[] { "Высота сенсора ›" }, heightTitles.ToArray());
        }

        [Fact]
        public void HeightModeListsControlsThenSave()
        {
            var (items, heightTitles) = SceneParamsBandItems.Build(true, DiagonalSteps);
            Assert.Equal(new[] { "− 1 см", "+ 1 см", "по сенсору", "‹ Диагональ", "Сохранить" },
                items.Select(i => i.Text).ToArray());
            Assert.Equal(new[] { "− 1 см", "+ 1 см", "по сенсору", "‹ Диагональ" },
                heightTitles.ToArray());
        }

        [Fact]
        public void DiagonalModeTargetsMatchTableCommands()
        {
            var (items, _) = SceneParamsBandItems.Build(false, DiagonalSteps);
            Assert.All(items, i => Assert.Equal(CommandKind.Press, i.Kind));
            Assert.Equal(Targets.SceneParamsDiagonalStep("50"), items[1].Target);
            Assert.Equal(Targets.SceneParamsHeight, items[4].Target);
            Assert.Equal(Targets.SceneParamsSave, items[5].Target);
        }

        [Fact]
        public void HeightModeTargetsMatchBandCommands()
        {
            var (items, _) = SceneParamsBandItems.Build(true, DiagonalSteps);
            Assert.Equal(Targets.SceneParamsHeightDown, items[0].Target);
            Assert.Equal(Targets.SceneParamsHeightUp, items[1].Target);
            Assert.Equal(Targets.SceneParamsHeightBySensor, items[2].Target);
            Assert.Equal(Targets.SceneParamsDiagonalMode, items[3].Target);
            Assert.Equal(Targets.SceneParamsSave, items[4].Target);
        }
    }
}
