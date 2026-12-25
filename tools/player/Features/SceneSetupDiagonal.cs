// Features/SceneSetupDiagonal.cs — ступень диагонали для настройки сцены (T111f8sl2).
// Тело переехало из SceneSetupFeature (StepOfCurrentSceneDiagonal) слово в слово,
// обращение к приватному члену фичи (scene) заменено параметром.
using System;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Ступень диагонали, совпадающая с внесённой диагональю сцены (S112, T109t2):
    /// не совпала ни одна — ступень по умолчанию (65).</summary>
    internal static class SceneSetupDiagonal
    {
        /// <summary>Ступень, совпадающая с внесённой диагональю сцены; не совпала — 65 (S112).</summary>
        internal static double StepOf(double diagonalIn)
        {
            foreach (var step in new[] { 43.0, 50.0, 55.0, 65.0 })
            {
                if (Math.Abs(diagonalIn - step) < 0.05)
                {
                    return step;
                }
            }

            return SceneSettings.DefaultDiagonalIn;
        }
    }
}
