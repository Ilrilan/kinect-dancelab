// T111f8sa3 (дробление ScreenSolver.cs): результат решения экрана — свой тип в своём файле.

namespace DanceLab.Core.Scene
{
    /// <summary>Результат ScreenSolver.Solve: найденная плоскость экрана, средняя ошибка и признак годности.</summary>
    public sealed class ScreenSolveResult
    {
        public ScreenSolveResult(ScreenPlane? plane, double meanResidualM, bool ok)
        {
            Plane = plane;
            MeanResidualM = meanResidualM;
            Ok = ok;
        }

        /// <summary>Найденная плоскость; null: решатель не запускался (данные недостаточны).</summary>
        public ScreenPlane? Plane { get; }

        /// <summary>Среднее расстояний точек до своих лучей, м; NaN, если решатель не запускался.</summary>
        public double MeanResidualM { get; }

        /// <summary>Решатель сошёлся и средняя ошибка не больше MaxResidualM.</summary>
        public bool Ok { get; }
    }
}
