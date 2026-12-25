// SceneSetupDiagonalBand.cs — полоса ступеней диагонали полной настройки сцены.
// Вынесено из PreGameChrome.SceneSetup.cs (T111f8sl30, правило о размерах файлов,
// specs/player/trial-architecture.md): пункты полосы шага Diagonal и сравнение ступеней
// для подсветки, состояние остаётся в PreGameChrome.

using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>
    /// Полоса шага Diagonal (S112, T109t2): кнопка на каждую ступень и «Дальше ›»;
    /// ступени запоминаются при создании кнопок, подсветка сравнивает значения, а не
    /// подписи (T111f2c3). Чистые функции без состояния.
    /// </summary>
    internal static class SceneSetupDiagonalBand
    {
        /// <summary>Пункты полосы шага Diagonal (S112, T109t2): кнопка на каждую ступень
        /// с целью SceneSetup.DiagonalStep:&lt;ступень&gt;, затем «Дальше ›»; ступени
        /// запоминаются в rememberedSteps в порядке кнопок (T111f2c3).</summary>
        public static BandItem[] Items(double[] diagonalSteps, List<double> rememberedSteps, CultureInfo inv)
        {
            var items = new List<BandItem>();
            rememberedSteps.Clear(); // ступени запоминаются при создании кнопок (T111f2c3)
            foreach (var step in diagonalSteps)
            {
                var title = step.ToString("0", inv);
                rememberedSteps.Add(step);
                items.Add(new BandItem(title, CommandKind.Press, Targets.SceneSetupDiagonalStep(title)));
            }

            items.Add(new BandItem("Дальше ›", CommandKind.Press, Targets.SceneSetupNext));
            return items.ToArray();
        }

        /// <summary>Выбрана ли кнопка полосы по номеру: сравниваются ступени, запомненные
        /// при создании кнопок, не подписи (T111f2c3); «Дальше ›» стоит после ступеней и
        /// своей ступени не имеет.</summary>
        public static bool IsSelected(List<double> rememberedSteps, int index, double step)
        {
            return index < rememberedSteps.Count && rememberedSteps[index] == step;
        }
    }
}
