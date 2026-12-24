using System;
using System.Collections.Generic;

namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Восстановление плоскости экрана по лучам руки (specs/player/trial-scene.md, Contract, S112):
    /// SolveByTargets — по показам на точки экрана (S112, T110s2). Дробление файла (T111f8sa3):
    /// постановка задачи — ScreenTargetProblem, приёмка решения — ScreenSolveAcceptance,
    /// метод решения — ScreenNewtonSolver с производными ScreenNewtonDerivatives.
    /// </summary>
    public static class ScreenSolver
    {
        /// <summary>Среднее расстояние точек от лучей больше: решение не принято (на глаз).</summary>
        public const double MaxResidualM = 0.25;

        public const double Aspect = 16.0 / 9.0;

        /// <summary>
        /// Восстанавливает экран по показам на точки экрана (S112): диагональ diagonalIn дюймов, стороны
        /// Aspect; неизвестные — центр (3), YawDeg и PitchDeg. Минимизируется сумма квадратов расстояний
        /// точек Point(U, V) до лучей демпфированным методом Ньютона с аналитическими производными;
        /// начальное приближение start, а если оно null — центр (0, 1,2, 0), азимут и наклон нули;
        /// PitchDeg ограничен ±10 градусами. Нужно не меньше пяти показов не меньше чем на три точки,
        /// не лежащие на одной прямой, иначе Ok false. Ok истинно, когда сошлось и MeanResidualM
        /// не больше MaxResidualM.
        /// </summary>
        public static ScreenSolveResult SolveByTargets(IReadOnlyList<ScreenAim> aims, double diagonalIn, ScreenPlane? start)
        {
            if (aims == null)
            {
                throw new ArgumentNullException(nameof(aims));
            }

            if (!(diagonalIn > 0.0) || double.IsNaN(diagonalIn) || double.IsInfinity(diagonalIn))
            {
                throw new ArgumentOutOfRangeException(nameof(diagonalIn), diagonalIn, "Диагональ должна быть конечным положительным числом.");
            }

            var points = ScreenTargetProblem.PointsFromAims(aims);
            if (!ScreenSolveAcceptance.TargetsDetermineScreen(points))
            {
                return new ScreenSolveResult(null, double.NaN, false);
            }

            var initial = start == null
                ? ScreenTargetProblem.DefaultStart()
                : new double[] { start.Center.X, start.Center.Y, start.Center.Z, start.YawDeg, start.PitchDeg };

            return ScreenNewtonSolver.Minimize(initial, points, ScreenTargetProblem.Dimensions(diagonalIn));
        }

        /// <summary>Расстояние от точки экрана Point(U, V) до луча показа, метры: направление нормализуется, нулевое даёт расстояние до начала луча.</summary>
        public static double ResidualM(ScreenPlane plane, ScreenAim aim)
        {
            if (plane == null)
            {
                throw new ArgumentNullException(nameof(plane));
            }

            var direction = aim.Ray.Direction.Normalized();
            return ScreenTargetProblem.DistanceToRay(plane.Point(aim.U, aim.V), new AimRay(aim.Ray.Origin, direction));
        }
    }
}
