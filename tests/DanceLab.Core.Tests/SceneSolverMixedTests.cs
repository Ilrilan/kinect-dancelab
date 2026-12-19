using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Сценарий регрессии pregame без окна (T110s4, specs/player/trial-scene.md, S112):
    /// проход 1 — пять показов, лучы целятся на 60 пикселей правее точек (доля ширины
    /// 60/1265 = 0,0474); после прохода решатель со стартом «действующий экран» вносит
    /// поправку; проход 2 — пять точных показов; решатель по всем десяти показам со стартом
    /// «экран после прохода 1». По наименьшим квадратам десять показов дают решение
    /// посередине (ошибка центра около половины сдвига, спека: меньше 0,05 м), а не у
    /// решения сдвинутого прохода (около 0,068 м).
    /// </summary>
    public class SceneSolverMixedTests
    {
        private const double TrueDiagonalIn = 65.0;
        private const double TrueYawDeg = 10.0;
        private const double TruePitchDeg = 3.0;

        /// <summary>Сдвиг демо-лучей первого прохода: 60 пикселей окна шириной 1265 пикселей.</summary>
        private const double ShiftFraction = 60.0 / 1265.0;

        /// <summary>Допуск на сумму остатков относительно минимума (T110s4: 1 процент).</summary>
        private const double SseToleranceFraction = 0.01;

        private static readonly Vec3 AimShoulder = new Vec3(0.1, 1.35, 2.7);
        private static readonly Vec3 TrueCenter = new Vec3(-0.4, 1.1, 0.2);

        /// <summary>Пять точек калибровки, как в окне (S112).</summary>
        private static readonly (double U, double V)[] Targets =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        private readonly ITestOutputHelper _output;

        public SceneSolverMixedTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public void MixedPasses_SolveByTargets_ReachesLeastSquaresMinimum()
        {
            var truth = Truth();
            var pass1 = ShiftedAims(truth);
            var pass2 = ExactAims(truth);
            var all = new List<ScreenAim>(pass1);
            all.AddRange(pass2);

            // Как в окне: проход 1 со стартом «действующий экран», проход 2 — со стартом
            // «экран после прохода 1» по всем показам.
            var solve1 = ScreenSolver.SolveByTargets(pass1, TrueDiagonalIn, truth);
            Assert.True(solve1.Ok, $"solve1 не сошёлся: средняя ошибка {solve1.MeanResidualM}");
            Assert.NotNull(solve1.Plane);

            var solve2 = ScreenSolver.SolveByTargets(all, TrueDiagonalIn, solve1.Plane);
            Assert.True(solve2.Ok, $"solve2 не сошёлся: средняя ошибка {solve2.MeanResidualM}");
            Assert.NotNull(solve2.Plane);

            var centerError1 = (solve1.Plane!.Center - truth.Center).Length;
            var centerError2 = (solve2.Plane!.Center - truth.Center).Length;
            var solveCentersDistance = (solve2.Plane.Center - solve1.Plane.Center).Length;
            var sse1 = Sse(solve1.Plane, all);
            var sse2 = Sse(solve2.Plane, all);

            // Эталон наименьших квадратов: множество стартов (сетка ±0,2 м по трём осям,
            // ±5 градусов по углам), выбирается наименьшая сумма квадратов.
            var (minSse, minCenterError) = LeastSquaresReference(all, truth);

            _output.WriteLine($"centerError1={centerError1:F6}");
            _output.WriteLine($"centerError2={centerError2:F6}");
            _output.WriteLine($"solveCentersDistance={solveCentersDistance:F6}");
            _output.WriteLine($"meanResidual2={solve2.MeanResidualM:F6}");
            _output.WriteLine($"sse1={sse1:F8}");
            _output.WriteLine($"sse2={sse2:F8}");
            _output.WriteLine($"minSse={minSse:F8}");
            _output.WriteLine($"minCenterError={minCenterError:F6}");
            _output.WriteLine($"sse2VsMin={(sse2 / minSse - 1.0) * 100.0:F2}%");

            Assert.True(centerError2 <= 0.05,
                $"ошибка центра solve2 {centerError2:F4} больше 0,05 (минимум НК даёт {minCenterError:F4}, сумма solve2 {sse2:F6} против минимума {minSse:F6})");
            Assert.True(sse2 <= (minSse * (1.0 + SseToleranceFraction)) + 1e-15,
                $"сумма остатков solve2 {sse2:F6} больше минимума {minSse:F6} плюс 1 процент");
        }

        /// <summary>
        /// Из стартов, отличающихся от решения (минимума НК) не больше чем на 0,2 метра
        /// и 10 градусов, решатель доходит до суммы остатков в пределах 1 процента от минимума.
        /// </summary>
        [Fact]
        public void MixedPasses_StartsNearSolution_ReachWithinOnePercentOfMinimum()
        {
            var truth = Truth();
            var pass1 = ShiftedAims(truth);
            var pass2 = ExactAims(truth);
            var all = new List<ScreenAim>(pass1);
            all.AddRange(pass2);

            var (minSse, _, minPlane) = LeastSquaresReferenceWithPlane(all, truth);
            Assert.True(minPlane != null, "эталонный минимум не найден");

            var worst = 0.0;
            var worstSse = double.NaN;
            var checked_ = 0;
            foreach (var (shift, yawOffset, pitchOffset) in NearStarts())
            {
                var start = new ScreenPlane(
                    new Vec3(minPlane!.Center.X + shift.X, minPlane.Center.Y + shift.Y, minPlane.Center.Z + shift.Z),
                    minPlane.YawDeg + yawOffset, minPlane.PitchDeg + pitchOffset, minPlane.WidthM, minPlane.HeightM);
                var result = ScreenSolver.SolveByTargets(all, TrueDiagonalIn, start);
                Assert.True(result.Plane != null, "решатель не вернул плоскость из старта рядом с решением");
                var sse = Sse(result.Plane!, all);
                checked_++;
                if (sse > worstSse || double.IsNaN(worstSse))
                {
                    worstSse = sse;
                }

                worst = Math.Max(worst, sse / minSse - 1.0);
            }

            _output.WriteLine($"nearStarts={checked_} worstExcess={worst * 100.0:F4}% worstSse={worstSse:F8} minSse={minSse:F8}");

            Assert.True(worst <= SseToleranceFraction + 1e-12,
                $"худший excess {worst * 100.0:F4}% больше 1% (minSse={minSse:F8}, worstSse={worstSse:F8})");
        }

        /// <summary>Старты вокруг решения: 8 углов куба 0,2 м и сдвиг углов ±10 градусов.</summary>
        private static IEnumerable<(Vec3 Shift, double YawOffset, double PitchOffset)> NearStarts()
        {
            var offsets = new[] { -0.2, 0.2 };
            var angles = new[] { -10.0, 10.0 };
            foreach (var dx in offsets)
            {
                foreach (var dy in offsets)
                {
                    foreach (var dz in offsets)
                    {
                        yield return (new Vec3(dx, dy, dz), angles[0], angles[1]);
                        yield return (new Vec3(dx, dy, dz), angles[1], angles[0]);
                    }
                }
            }
        }

        /// <summary>Показы прохода 1: лучи из плеча в точки экрана, сдвинутые по ширине на ShiftFraction.</summary>
        private static List<ScreenAim> ShiftedAims(ScreenPlane screen)
        {
            var aims = new List<ScreenAim>();
            foreach (var target in Targets)
            {
                var ray = GestureMath.FromScreen(target.U + ShiftFraction, target.V, screen, AimShoulder);
                aims.Add(new ScreenAim(target.U, target.V, ray));
            }

            return aims;
        }

        /// <summary>Показы прохода 2: точные лучи из плеча в точки экрана.</summary>
        private static List<ScreenAim> ExactAims(ScreenPlane screen)
        {
            var aims = new List<ScreenAim>();
            foreach (var target in Targets)
            {
                var ray = GestureMath.FromScreen(target.U, target.V, screen, AimShoulder);
                aims.Add(new ScreenAim(target.U, target.V, ray));
            }

            return aims;
        }

        /// <summary>Эталонный экран 65 дюймов, центр, азимут и наклон как в SceneTests.</summary>
        private static ScreenPlane Truth()
        {
            var diagonalM = TrueDiagonalIn * 0.0254;
            var heightM = diagonalM / Math.Sqrt((ScreenSolver.Aspect * ScreenSolver.Aspect) + 1.0);
            var widthM = ScreenSolver.Aspect * heightM;
            return new ScreenPlane(TrueCenter, TrueYawDeg, TruePitchDeg, widthM, heightM);
        }

        /// <summary>Сумма квадратов ResidualM по показам.</summary>
        private static double Sse(ScreenPlane plane, List<ScreenAim> aims)
        {
            var sum = 0.0;
            foreach (var aim in aims)
            {
                var residual = ScreenSolver.ResidualM(plane, aim);
                sum += residual * residual;
            }

            return sum;
        }

        /// <summary>
        /// Минимум суммы квадратов по сетке стартов: сдвиг центра ±0,2 м по трём осям
        /// (по три значения на ось) и углы ±5 градусов; возвращает наименьшую сумму
        /// и ошибку центра в этой точке.
        /// </summary>
        private static (double Sse, double CenterError) LeastSquaresReference(List<ScreenAim> aims, ScreenPlane truth)
        {
            var (sse, centerError, _) = LeastSquaresReferenceWithPlane(aims, truth);
            return (sse, centerError);
        }

        private static (double Sse, double CenterError, ScreenPlane? Plane) LeastSquaresReferenceWithPlane(
            List<ScreenAim> aims, ScreenPlane truth)
        {
            var shifts = new[] { -0.2, 0.0, 0.2 };
            var yawOffsets = new[] { -5.0, 0.0, 5.0 };
            var pitchOffsets = new[] { -5.0, 0.0, 5.0 };
            var bestSse = double.MaxValue;
            var bestCenterError = double.NaN;
            ScreenPlane? bestPlane = null;
            foreach (var dx in shifts)
            {
                foreach (var dy in shifts)
                {
                    foreach (var dz in shifts)
                    {
                        foreach (var yawOffset in yawOffsets)
                        {
                            foreach (var pitchOffset in pitchOffsets)
                            {
                                var start = new ScreenPlane(
                                    new Vec3(truth.Center.X + dx, truth.Center.Y + dy, truth.Center.Z + dz),
                                    truth.YawDeg + yawOffset, truth.PitchDeg + pitchOffset, truth.WidthM, truth.HeightM);
                                var result = ScreenSolver.SolveByTargets(aims, TrueDiagonalIn, start);
                                if (result.Plane == null)
                                {
                                    continue;
                                }

                                var sse = Sse(result.Plane, aims);
                                if (sse < bestSse)
                                {
                                    bestSse = sse;
                                    bestCenterError = (result.Plane.Center - truth.Center).Length;
                                    bestPlane = result.Plane;
                                }
                            }
                        }
                    }
                }
            }

            return (bestSse, bestCenterError, bestPlane);
        }
    }
}
