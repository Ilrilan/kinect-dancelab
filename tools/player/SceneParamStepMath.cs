// SceneParamStepMath.cs — чистый расчёт ступеней полосы «Параметров сцены»: следующая
// ступень высоты сенсора по сантиметру в границах 0,80-2,00 м и ступень диагонали,
// совпадающая с внесённым значением. Вынесено из PreGameChrome.SceneParams.cs без
// изменения поведения (T111f8sl22, правило о размерах файлов).

using System;

namespace DanceLab.Player
{
    /// <summary>Чистый расчёт ступеней полосы «Параметров сцены» (S117, S133): следующая
    /// ступень высоты сенсора с шагом 1 см в границах и совпадение диагонали со ступенью.
    /// Вынесено из PreGameChrome.SceneParams.cs без изменения поведения (T111f8sl22).</summary>
    internal static class SceneParamStepMath
    {
        /// <summary>Границы ступеней высоты сенсора (S133): 0,80-2,00 м, шаг 1 см.</summary>
        private const double SensorHeightMinM = 0.80;

        private const double SensorHeightMaxM = 2.00;

        /// <summary>Следующая ступень высоты сенсора по сантиметру (S133): от выбранного,
        /// иначе от внесённой, иначе от измеренной по ближайшему сантиметру, иначе 1,00 м;
        /// границы 0,80-2,00 м. Состояние окна ведёт PreGameChrome.StepSensorHeight.</summary>
        internal static double NextSensorHeight(double? chosenM, double? manualM,
            double? floorSensorHeightM, int centimetres)
        {
            double startM;
            if (chosenM is { } chosen)
            {
                startM = chosen;
            }
            else if (manualM is { } manual)
            {
                startM = manual;
            }
            else if (floorSensorHeightM is { } floor)
            {
                startM = Math.Round(floor * 100.0) / 100.0;
            }
            else
            {
                startM = 1.0;
            }

            return Math.Min(SensorHeightMaxM, Math.Max(SensorHeightMinM,
                (Math.Round(startM * 100.0) + centimetres) / 100.0));
        }

        /// <summary>Ступень диагонали, совпадающая с внесённой (S117, T109t1); не совпала —
        /// null.</summary>
        internal static double? DiagonalStepOf(double diagonalIn, double[] diagonalSteps)
        {
            foreach (var step in diagonalSteps)
            {
                if (Math.Abs(diagonalIn - step) < 0.05)
                {
                    return step;
                }
            }

            return null;
        }
    }
}
