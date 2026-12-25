// SceneParamsBandItems.cs — список кнопок полосы «Параметров сцены» по режиму: режим
// диагонали — ступени «43», «50», «55», «65», «Высота сенсора ›» и «Сохранить»; режим
// высоты — «− 1 см», «+ 1 см», «по сенсору», «‹ Диагональ» и «Сохранить». Вынесено из
// PreGameChrome.SceneParams.cs без изменения поведения (T111f8sl22, правило о размерах файлов).

using System.Collections.Generic;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Список кнопок полосы «Параметров сцены» по режиму (S117, T109t1; S133):
    /// полоса вмещает максимум шесть кнопок (StripMath.Slots), поэтому ступени высоты по
    /// сантиметру идут в отдельном режиме той же полосы. Вынесено из
    /// PreGameChrome.SceneParams.cs без изменения поведения (T111f8sl22).</summary>
    internal static class SceneParamsBandItems
    {
        /// <summary>Кнопки полосы и подписи кнопок режима высоты (S133): режим диагонали —
        /// ступени «43», «50», «55», «65», «Высота сенсора ›» и «Сохранить»; режим высоты —
        /// «− 1 см», «+ 1 см», «по сенсору», «‹ Диагональ» и «Сохранить»; выбор пишется только
        /// кнопкой «Сохранить».</summary>
        internal static (List<BandItem> Items, List<string> HeightTitles) Build(
            bool heightBand, double[] diagonalSteps)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var items = new List<BandItem>();
            var heightTitles = new List<string>();
            if (heightBand)
            {
                // кнопки полосы высоты подают команды таблицы (T111f5d2ze); их тела — методы
                // PreGameChrome: StepSensorHeightDown, StepSensorHeightUp, SelectHeightBySensor,
                // ShowDiagonalBand
                items.Add(new BandItem("− 1 см", CommandKind.Press, Targets.SceneParamsHeightDown));
                items.Add(new BandItem("+ 1 см", CommandKind.Press, Targets.SceneParamsHeightUp));
                items.Add(new BandItem("по сенсору", CommandKind.Press, Targets.SceneParamsHeightBySensor));
                items.Add(new BandItem("‹ Диагональ", CommandKind.Press, Targets.SceneParamsDiagonalMode));
                heightTitles.AddRange(new[] { "− 1 см", "+ 1 см", "по сенсору", "‹ Диагональ" });
            }
            else
            {
                for (var i = 0; i < diagonalSteps.Length; i++)
                {
                    var title = diagonalSteps[i].ToString("0", inv);
                    items.Add(new BandItem(title, CommandKind.Press, Targets.SceneParamsDiagonalStep(title)));
                }

                // «Высота сенсора ›» подаёт команду таблицы; то же тело зовёт действие
                // таблицы (OpenHeightBand, T111f5d2g)
                items.Add(new BandItem("Высота сенсора ›", CommandKind.Press, Targets.SceneParamsHeight));
                heightTitles.Add("Высота сенсора ›");
            }

            items.Add(new BandItem("Сохранить", CommandKind.Press, Targets.SceneParamsSave));
            return (items, heightTitles);
        }
    }
}
