using System;
using System.Collections.Generic;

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

        /// <summary>Найденная плоскость; null: решатель не запускался (лучей недостаточно).</summary>
        public ScreenPlane? Plane { get; }

        /// <summary>Среднее расстояний углов до своих лучей, м; NaN, если решатель не запускался.</summary>
        public double MeanResidualM { get; }

        /// <summary>Решатель сошёлся и средняя ошибка не больше MaxResidualM.</summary>
        public bool Ok { get; }
    }

    /// <summary>
    /// Восстановление плоскости экрана из лучей руки на четыре угла с двух позиций
    /// (specs/player/trial-scene.md, Contract, S112).
    /// </summary>
    public static class ScreenSolver
    {
        /// <summary>Среднее расстояние углов от лучей больше: решение не принято (на глаз).</summary>
        public const double MaxResidualM = 0.25;

        public const double Aspect = 16.0 / 9.0;

        /// <summary>Ограничение наклона экрана при подгонке, градусы (specs/player/trial-scene.md, Contract).</summary>
        private const double PitchLimitDeg = 10.0;

        private const int MaxIterations = 200;

        /// <summary>Сколько итераций подряд без существенного улучшения считать устойчивой остановкой.</summary>
        private const int StagnationLimit = 20;

        /// <summary>Шаг параметра (метры у центра, градусы у углов) меньше этого — решение физически не двигается: собственный шум данных лучей — сантиметры, допуск спеки 0,25 м, реальные шаги оптимизации больше на порядки.</summary>
        private const double StepFloor = 1e-3;

        private const double CenterStepM = 1e-4;
        private const double AngleStepDeg = 1e-3;
        private const double InitialLambda = 1e-6;
        private const double LambdaFloor = 1e-12;
        private const double LambdaCeiling = 1e12;

        /// <summary>(u, v) каждого угла на плоскости экрана в порядке значений ScreenCorner (точка зрения зрителя).</summary>
        private static readonly (double U, double V)[] CornerUv =
        {
            (0.0, 1.0),   // TopLeft
            (1.0, 1.0),   // TopRight
            (1.0, 0.0),   // BottomRight
            (0.0, 0.0)    // BottomLeft
        };

        /// <summary>
        /// Восстанавливает экран: диагональ diagonalIn дюймов, стороны Aspect; неизвестные — центр (3),
        /// YawDeg и PitchDeg. Минимизируется сумма квадратов расстояний углов до лучей методом
        /// Гаусса-Ньютона с численными производными и демпфированием; начальное приближение — центр
        /// (0, 1,2, 0), азимут и наклон нули; PitchDeg ограничен ±10 градусами. Нужно не меньше двух
        /// лучей на каждый из четырёх углов, иначе Ok false. Ok истинно, когда сошлось и
        /// MeanResidualM не больше MaxResidualM.
        /// </summary>
        public static ScreenSolveResult Solve(IReadOnlyList<(ScreenCorner Corner, AimRay Ray)> aims, double diagonalIn)
        {
            if (aims == null)
            {
                throw new ArgumentNullException(nameof(aims));
            }

            if (!(diagonalIn > 0.0) || double.IsNaN(diagonalIn) || double.IsInfinity(diagonalIn))
            {
                throw new ArgumentOutOfRangeException(nameof(diagonalIn), diagonalIn, "Диагональ должна быть конечным положительным числом.");
            }

            // Лучи по углам; направления нормализуются: расстояние точки до луча считается только для единичного направления.
            var raysByCorner = new List<AimRay>[4];
            for (var corner = 0; corner < 4; corner++)
            {
                raysByCorner[corner] = new List<AimRay>();
            }

            for (var i = 0; i < aims.Count; i++)
            {
                var corner = (int)aims[i].Corner;
                if (corner < 0 || corner > 3)
                {
                    throw new ArgumentOutOfRangeException(nameof(aims), aims[i].Corner, "Неизвестный угол экрана.");
                }

                raysByCorner[corner].Add(new AimRay(aims[i].Ray.Origin, aims[i].Ray.Direction.Normalized()));
            }

            for (var corner = 0; corner < 4; corner++)
            {
                if (raysByCorner[corner].Count < 2)
                {
                    return new ScreenSolveResult(null, double.NaN, false);
                }
            }

            var diagonalM = diagonalIn * 0.0254;
            var heightM = diagonalM / Math.Sqrt((Aspect * Aspect) + 1.0);
            var widthM = Aspect * heightM;

            // Неизвестные: cx, cy, cz, yawDeg, pitchDeg. Сошлись — оптимизатор остановился стабильно:
            // остаток ниже всякой физической точности или 20 итераций подряд без существенного улучшения
            // (у численного якобиана есть пол точности, у чистых данных Гаусс-Ньютон там пинг-понгует
            // микроулучшениями). Не сошлись — лимит итераций исчерпан на ещё улучшающихся шагах.
            var p = new double[] { 0.0, 1.2, 0.0, 0.0, 0.0 };
            var lambda = InitialLambda;
            var best = Sse(p, raysByCorner, widthM, heightM);
            var stagnant = 0;
            var converged = best < 1e-20;
            for (var iteration = 0; iteration < MaxIterations && !converged; iteration++)
            {
                var system = LinearSystem(p, raysByCorner, widthM, heightM);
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
                var sse = Sse(candidate, raysByCorner, widthM, heightM);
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
            var meanResidual = MeanResidual(plane, raysByCorner, widthM, heightM);
            return new ScreenSolveResult(plane, meanResidual, converged && meanResidual <= MaxResidualM);
        }

        /// <summary>Расстояние от точки до луча (луч с единичным направлением).</summary>
        private static double DistanceToRay(Vec3 point, AimRay ray)
        {
            var fromOrigin = point - ray.Origin;
            var t = Vec3.Dot(fromOrigin, ray.Direction);
            var perpendicularSquared = Vec3.Dot(fromOrigin, fromOrigin) - (t * t);
            return Math.Sqrt(Math.Max(perpendicularSquared, 0.0));
        }

        private static double[] Residuals(double[] p, List<AimRay>[] raysByCorner, double widthM, double heightM)
        {
            var plane = new ScreenPlane(new Vec3(p[0], p[1], p[2]), p[3], p[4], widthM, heightM);
            var residuals = new List<double>(8);
            for (var corner = 0; corner < 4; corner++)
            {
                var cornerPoint = plane.Point(CornerUv[corner].U, CornerUv[corner].V);
                foreach (var ray in raysByCorner[corner])
                {
                    residuals.Add(DistanceToRay(cornerPoint, ray));
                }
            }

            return residuals.ToArray();
        }

        private static double Sse(double[] p, List<AimRay>[] raysByCorner, double widthM, double heightM)
        {
            var residuals = Residuals(p, raysByCorner, widthM, heightM);
            var sse = 0.0;
            for (var i = 0; i < residuals.Length; i++)
            {
                sse += residuals[i] * residuals[i];
            }

            return sse;
        }

        private static double MeanResidual(ScreenPlane plane, List<AimRay>[] raysByCorner, double widthM, double heightM)
        {
            var p = new double[] { plane.Center.X, plane.Center.Y, plane.Center.Z, plane.YawDeg, plane.PitchDeg };
            var residuals = Residuals(p, raysByCorner, widthM, heightM);
            var sum = 0.0;
            for (var i = 0; i < residuals.Length; i++)
            {
                sum += residuals[i];
            }

            return sum / residuals.Length;
        }

        /// <summary>Матрица Гаусса-Ньютона JᵀJ и вектор Jᵀr; производные численные, центральные разности.</summary>
        private static (double[,], double[]) LinearSystem(double[] p, List<AimRay>[] raysByCorner, double widthM, double heightM)
        {
            var baseResiduals = Residuals(p, raysByCorner, widthM, heightM);
            var jacobian = new double[baseResiduals.Length, 5];
            for (var k = 0; k < 5; k++)
            {
                var h = k < 3 ? CenterStepM : AngleStepDeg;
                var plus = (double[])p.Clone();
                var minus = (double[])p.Clone();
                plus[k] += h;
                minus[k] -= h;
                var plusResiduals = Residuals(plus, raysByCorner, widthM, heightM);
                var minusResiduals = Residuals(minus, raysByCorner, widthM, heightM);
                for (var i = 0; i < baseResiduals.Length; i++)
                {
                    jacobian[i, k] = (plusResiduals[i] - minusResiduals[i]) / (2.0 * h);
                }
            }

            var jtj = new double[5, 5];
            var jtr = new double[5];
            for (var i = 0; i < baseResiduals.Length; i++)
            {
                for (var a = 0; a < 5; a++)
                {
                    jtr[a] += jacobian[i, a] * baseResiduals[i];
                    for (var b = 0; b < 5; b++)
                    {
                        jtj[a, b] += jacobian[i, a] * jacobian[i, b];
                    }
                }
            }

            // Правая часть: −Jᵀr (шаг ищется как δ из (JᵀJ + λI)·δ = −Jᵀr).
            for (var a = 0; a < 5; a++)
            {
                jtr[a] = -jtr[a];
            }

            return (jtj, jtr);
        }

        /// <summary>Решает систему 5 на 5 методом Гаусса с выбором главного элемента; null: вырождена.</summary>
        private static double[]? Solve5x5(double[,] matrix, double[] rightHand)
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
