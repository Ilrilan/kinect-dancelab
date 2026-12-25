// SceneSetupPointSelection.cs — подсвеченная точка и удержание шага показов полной настройки.
// Вынесено из PreGameChrome.SceneSetup.cs (T111f8sl30, правило о размерах файлов,
// specs/player/trial-architecture.md): границы значений шага показов, состояние остаётся
// в PreGameChrome.

using System;

namespace PlayerTrial
{
    /// <summary>
    /// Значения шага показов полной настройки (S112, T110s2): номер подсвеченной точки
    /// 0..count-1 с долями площади по порядку SceneSetupTargetFractions, доля заполнения
    /// кольца удержания 0..1. Чистые функции без состояния.
    /// </summary>
    internal static class SceneSetupPointSelection
    {
        /// <summary>Подсвеченная точка шага показов по номеру (S112, T110s2): номер зажат
        /// в 0..count-1, доли игровой площади берутся по порядку долей точек.</summary>
        public static (int Index, double U, double V) Select((double U, double V)[] fractions, int index)
        {
            var clamped = Math.Max(0, Math.Min(fractions.Length - 1, index));
            return (clamped, fractions[clamped].U, fractions[clamped].V);
        }

        /// <summary>Доля заполнения кольца удержания (S112, T110s2; T110ae2): зажата в 0..1.</summary>
        public static double ClampProgress(double progress)
        {
            return Math.Max(0.0, Math.Min(1.0, progress));
        }
    }
}
