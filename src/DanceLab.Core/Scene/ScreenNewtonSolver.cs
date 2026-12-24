using System;
using System.Collections.Generic;

namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Метод решения экрана (T111f8sa3, дробление ScreenSolver.cs): демпфированный Ньютон
    /// с аналитическими производными и решение линейной системы 5 на 5.
    /// </summary>
    internal static class ScreenNewtonSolver
    {
        /// <summary>Ограничение наклона экрана при подгонке, градусы (specs/player/trial-scene.md, Contract).</summary>
        private const double PitchLimitDeg = 10.0;

        private const int MaxIterations = 200;

        /// <summary>Сколько итераций подряд без существенного улучшения считать устойчивой остановкой.</summary>
        private const int StagnationLimit = 20;

        /// <summary>Шаг параметра (метры у центра, градусы у углов) меньше этого — решение физически не двигается: собственный шум данных лучей — сантиметры, допуск спеки 0,25 м, реальные шаги оптимизации больше на порядки.</summary>
        private const double StepFloor = 1e-3;

        private const double InitialLambda = 1e-6;
        private const double LambdaFloor = 1e-12;
        private const double LambdaCeiling = 1e12;

        /// <summary>
        /// Общая процедура минимизации: демпфированный Ньютон с аналитическими производными.
        /// Сошлись — оптимизатор остановился стабильно: остаток ниже всякой физической
        /// точности или 20 итераций подряд без существенного улучшения (у численного якобиана есть пол
        /// точности, у чистых данных Гаусс-Ньютон там пинг-понгует микроулучшениями). Не сошлись —
        /// лимит итераций исчерпан на ещё улучшающихся шагах.
        /// </summary>
        internal static ScreenSolveResult Minimize(double[] initial, List<AimPoint> points, (double WidthM, double HeightM) size)
        {
            var widthM = size.WidthM;
            var heightM = size.HeightM;
            var p = (double[])initial.Clone();
            var lambda = InitialLambda;
            var best = Sse(p, points, widthM, heightM);
            var stagnant = 0;
            var converged = best < 1e-20;
            for (var iteration = 0; iteration < MaxIterations && !converged; iteration++)
            {
                var system = ScreenNewtonDerivatives.LinearSystem(p, points, widthM, heightM);
                var matrix = system.Item1;
                for (var k = 0; k < 5; k++)
                {
                    matrix[k, k] += lambda;
                }

                var step = Solve5x5(matrix, system.Item2);
                if (step == null)
                {
                    lambda *= 10.0;
                    stagnant++;
                    continue;
                }

                var candidate = new double[5];
                Array.Copy(p, candidate, 5);
                for (var k = 0; k < 5; k++)
                {
                    candidate[k] += step[k];
                }

                candidate[4] = Clamp(candidate[4], -PitchLimitDeg, PitchLimitDeg);
                var sse = Sse(candidate, points, widthM, heightM);
                var significant = false;
                if (sse < best)
                {
                    var improvement = best - sse;
                    var maxStep = 0.0;
                    for (var k = 0; k < 5; k++)
                    {
                        maxStep = Math.Max(maxStep, Math.Abs(step[k]));
                    }

                    p = candidate;
                    lambda = Math.Max(lambda / 10.0, LambdaFloor);
                    best = sse;
                    significant = (improvement > 1e-6 * Math.Max(best, 1e-30)) && (maxStep >= StepFloor);
                }
                else
                {
                    lambda *= 10.0;
                }

                if (best < 1e-20)
                {
                    converged = true;
                    break;
                }

                stagnant = significant ? 0 : stagnant + 1;
                if (stagnant >= StagnationLimit)
                {
                    converged = true;
                }
            }

            var plane = new ScreenPlane(new Vec3(p[0], p[1], p[2]), p[3], p[4], widthM, heightM);
            var meanResidual = MeanResidual(plane, points, widthM, heightM);
            return new ScreenSolveResult(plane, meanResidual, converged && meanResidual <= ScreenSolver.MaxResidualM && ScreenSolveAcceptance.FacingAccepts(plane, points));
        }

        internal static double[] Residuals(double[] p, List<AimPoint> points, double widthM, double heightM)
        {
            var plane = new ScreenPlane(new Vec3(p[0], p[1], p[2]), p[3], p[4], widthM, heightM);
            var normal = ScreenSolveAcceptance.FrontNormal(plane.YawDeg, plane.PitchDeg);
            var residuals = new double[points.Count];
            for (var i = 0; i < points.Count; i++)
            {
                residuals[i] = ScreenSolveAcceptance.FitResidual(plane.Point(points[i].U, points[i].V), points[i].Ray, normal);
            }

            return residuals;
        }

        internal static double Sse(double[] p, List<AimPoint> points, double widthM, double heightM)
        {
            var residuals = Residuals(p, points, widthM, heightM);
            var sse = 0.0;
            for (var i = 0; i < residuals.Length; i++)
            {
                sse += residuals[i] * residuals[i];
            }

            return sse;
        }

        internal static double MeanResidual(ScreenPlane plane, List<AimPoint> points, double widthM, double heightM)
        {
            var p = new double[] { plane.Center.X, plane.Center.Y, plane.Center.Z, plane.YawDeg, plane.PitchDeg };
            var residuals = Residuals(p, points, widthM, heightM);
            var sum = 0.0;
            for (var i = 0; i < residuals.Length; i++)
            {
                sum += residuals[i];
            }

            return sum / residuals.Length;
        }

        /// <summary>Решает систему 5 на 5 методом Гаусса с выбором главного элемента; null: вырождена.</summary>
        internal static double[]? Solve5x5(double[,] matrix, double[] rightHand)
        {
            const int size = 5;
            var a = (double[,])matrix.Clone();
            var b = (double[])rightHand.Clone();
            for (var col = 0; col < size; col++)
            {
                var pivot = col;
                for (var row = col + 1; row < size; row++)
                {
                    if (Math.Abs(a[row, col]) > Math.Abs(a[pivot, col]))
                    {
                        pivot = row;
                    }
                }

                if (Math.Abs(a[pivot, col]) < 1e-300)
                {
                    return null;
                }

                if (pivot != col)
                {
                    for (var j = 0; j < size; j++)
                    {
                        (a[col, j], a[pivot, j]) = (a[pivot, j], a[col, j]);
                    }

                    (b[col], b[pivot]) = (b[pivot], b[col]);
                }

                var diagonal = a[col, col];
                for (var j = col; j < size; j++)
                {
                    a[col, j] /= diagonal;
                }

                b[col] /= diagonal;
                for (var row = 0; row < size; row++)
                {
                    if (row == col)
                    {
                        continue;
                    }

                    var factor = a[row, col];
                    if (factor == 0.0)
                    {
                        continue;
                    }

                    for (var j = col; j < size; j++)
                    {
                        a[row, j] -= factor * a[col, j];
                    }

                    b[row] -= factor * b[col];
                }
            }

            return b;
        }

        private static double Clamp(double value, double min, double max) =>
            value < min ? min : value > max ? max : value;
    }
}
