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

        /// <summary>Найденная плоскость; null: решатель не запускался (данные недостаточны).</summary>
        public ScreenPlane? Plane { get; }

        /// <summary>Среднее расстояний точек до своих лучей, м; NaN, если решатель не запускался.</summary>
        public double MeanResidualM { get; }

        /// <summary>Решатель сошёлся и средняя ошибка не больше MaxResidualM.</summary>
        public bool Ok { get; }
    }

    /// <summary>Точка на плоскости экрана (доли) и луч, показывавший на неё: общая форма данных обоих решателей.</summary>
    internal readonly record struct AimPoint(double U, double V, AimRay Ray);

    /// <summary>
    /// Восстановление плоскости экрана по лучам руки (specs/player/trial-scene.md, Contract, S112):
    /// SolveByTargets — по показам на точки экрана (S112, T110s2).
    /// </summary>
    public static class ScreenSolver
    {
        /// <summary>Среднее расстояние точек от лучей больше: решение не принято (на глаз).</summary>
        public const double MaxResidualM = 0.25;

        public const double Aspect = 16.0 / 9.0;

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

        private const double DegreesToRadians = Math.PI / 180.0;

        /// <summary>Минимальный косинус угла между лучом показа и нормалью экрана: луч, пробивающий лицевую сторону ближе 60 градусов к её плоскости, показом не считается (на глаз).</summary>
        private const double MinIncidenceCos = 0.5;

        /// <summary>Точки считаются различными, если расстояние между ними больше этого (доли экрана).</summary>
        private const double DistinctPointEpsilon = 1e-9;

        /// <summary>Три точки лежат на одной прямой, если площадь треугольника на них не больше этого (доли экрана в квадрате).</summary>
        private const double CollinearEpsilon = 1e-9;

        /// <summary>Минимум показов для SolveByTargets (specs/player/trial-scene.md, Contract, S112).</summary>
        private const int MinAimCount = 5;

        /// <summary>Минимум различных точек для SolveByTargets (specs/player/trial-scene.md, Contract, S112).</summary>
        private const int MinDistinctPoints = 3;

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

            // Направления нормализуются: расстояние точки до луча считается только для единичного направления.
            var points = new List<AimPoint>(aims.Count);
            for (var i = 0; i < aims.Count; i++)
            {
                points.Add(new AimPoint(aims[i].U, aims[i].V, new AimRay(aims[i].Ray.Origin, aims[i].Ray.Direction.Normalized())));
            }

            if (!TargetsDetermineScreen(points))
            {
                return new ScreenSolveResult(null, double.NaN, false);
            }

            var initial = start == null
                ? DefaultStart()
                : new double[] { start.Center.X, start.Center.Y, start.Center.Z, start.YawDeg, start.PitchDeg };

            return Minimize(initial, points, Dimensions(diagonalIn));
        }

        /// <summary>Расстояние от точки экрана Point(U, V) до луча показа, метры: направление нормализуется, нулевое даёт расстояние до начала луча.</summary>
        public static double ResidualM(ScreenPlane plane, ScreenAim aim)
        {
            if (plane == null)
            {
                throw new ArgumentNullException(nameof(plane));
            }

            var direction = aim.Ray.Direction.Normalized();
            return DistanceToRay(plane.Point(aim.U, aim.V), new AimRay(aim.Ray.Origin, direction));
        }

        /// <summary>Начальное приближение по умолчанию (specs/player/trial-scene.md, Contract): центр (0, 1,2, 0), азимут и наклон нули.</summary>
        private static double[] DefaultStart() => new double[] { 0.0, 1.2, 0.0, 0.0, 0.0 };

        /// <summary>Стороны экрана из диагонали в дюймах: прямоугольник Aspect.</summary>
        private static (double WidthM, double HeightM) Dimensions(double diagonalIn)
        {
            var diagonalM = diagonalIn * 0.0254;
            var heightM = diagonalM / Math.Sqrt((Aspect * Aspect) + 1.0);
            return (Aspect * heightM, heightM);
        }

        /// <summary>Определяют ли показы экран: не меньше пяти показов, не меньше трёх различных точек, не на одной прямой.</summary>
        private static bool TargetsDetermineScreen(List<AimPoint> points)
        {
            if (points.Count < MinAimCount)
            {
                return false;
            }

            var distinct = new List<(double U, double V)>();
            foreach (var point in points)
            {
                var known = false;
                foreach (var other in distinct)
                {
                    var du = point.U - other.U;
                    var dv = point.V - other.V;
                    if (Math.Sqrt((du * du) + (dv * dv)) > DistinctPointEpsilon)
                    {
                        continue;
                    }

                    known = true;
                    break;
                }

                if (!known)
                {
                    distinct.Add((point.U, point.V));
                }
            }

            if (distinct.Count < MinDistinctPoints)
            {
                return false;
            }

            for (var i = 0; i < distinct.Count; i++)
            {
                for (var j = i + 1; j < distinct.Count; j++)
                {
                    for (var k = j + 1; k < distinct.Count; k++)
                    {
                        var ax = distinct[j].U - distinct[i].U;
                        var ay = distinct[j].V - distinct[i].V;
                        var bx = distinct[k].U - distinct[i].U;
                        var by = distinct[k].V - distinct[i].V;
                        if (Math.Abs((ax * by) - (ay * bx)) > CollinearEpsilon)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Общая процедура минимизации: демпфированный Ньютон с аналитическими производными.
        /// Сошлись — оптимизатор остановился стабильно: остаток ниже всякой физической
        /// точности или 20 итераций подряд без существенного улучшения (у численного якобиана есть пол
        /// точности, у чистых данных Гаусс-Ньютон там пинг-понгует микроулучшениями). Не сошлись —
        /// лимит итераций исчерпан на ещё улучшающихся шагах.
        /// </summary>
        private static ScreenSolveResult Minimize(double[] initial, List<AimPoint> points, (double WidthM, double HeightM) size)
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
                var system = LinearSystem(p, points, widthM, heightM);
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
            return new ScreenSolveResult(plane, meanResidual, converged && meanResidual <= MaxResidualM && FacingAccepts(plane, points));
        }

        /// <summary>
        /// Расстояние от точки до луча (луч с единичным направлением): точка за началом луча
        /// меряется от начала луча. Без этого решатель находил зеркальную посадку экрана за плечом
        /// игрока, где перепутанный веер показов сходится так же хорошо, как правильный (T110s4).
        /// </summary>
        private static double DistanceToRay(Vec3 point, AimRay ray)
        {
            var fromOrigin = point - ray.Origin;
            var t = Vec3.Dot(fromOrigin, ray.Direction);
            if (t <= 0.0)
            {
                return fromOrigin.Length;
            }

            var perpendicularSquared = Vec3.Dot(fromOrigin, fromOrigin) - (t * t);
            return Math.Sqrt(Math.Max(perpendicularSquared, 0.0));
        }

        private static double[] Residuals(double[] p, List<AimPoint> points, double widthM, double heightM)
        {
            var plane = new ScreenPlane(new Vec3(p[0], p[1], p[2]), p[3], p[4], widthM, heightM);
            var normal = FrontNormal(plane.YawDeg, plane.PitchDeg);
            var residuals = new double[points.Count];
            for (var i = 0; i < points.Count; i++)
            {
                residuals[i] = FitResidual(plane.Point(points[i].U, points[i].V), points[i].Ray, normal);
            }

            return residuals;
        }

        /// <summary>Единичная нормаль лицевой стороны экрана (те же формулы осей, что в ScreenPlane).</summary>
        private static Vec3 FrontNormal(double yawDeg, double pitchDeg)
        {
            var yaw = yawDeg * DegreesToRadians;
            var pitch = pitchDeg * DegreesToRadians;
            var u = new Vec3(Math.Cos(yaw), 0.0, -Math.Sin(yaw));
            var v = new Vec3(Math.Sin(yaw) * Math.Sin(pitch), Math.Cos(pitch), Math.Cos(yaw) * Math.Sin(pitch));
            return Vec3.Cross(u, v);
        }

        /// <summary>
        /// Остаток подгонки: расстояние точки до луча, когда луч пробивает лицевую сторону экрана
        /// под достаточным углом (косинус к нормали не меньше MinIncidenceCos); иначе — расстояние
        /// от точки до начала луча плюс недостающий до минимума косинус. Луч, идущий от экрана,
        /// вдоль него или скользящий по касательной, показом быть не может (ScreenPlane.Intersect
        /// отвергает лучи, не пробивающие лицевую сторону); без этого перепутанные показы садились
        /// на экран, развёрнутый к игроку ребром (T110s4).
        /// </summary>
        private static double FitResidual(Vec3 point, AimRay ray, Vec3 normal)
        {
            var facing = -Vec3.Dot(ray.Direction, normal);
            if (facing >= MinIncidenceCos)
            {
                return DistanceToRay(point, ray);
            }

            return (point - ray.Origin).Length + (MinIncidenceCos - facing);
        }

        /// <summary>Посадка возможна, только если каждый луч пробивает лицевую сторону под достаточным углом.</summary>
        private static bool FacingAccepts(ScreenPlane plane, List<AimPoint> points)
        {
            var normal = FrontNormal(plane.YawDeg, plane.PitchDeg);
            foreach (var point in points)
            {
                if (-Vec3.Dot(point.Ray.Direction, normal) < MinIncidenceCos)
                {
                    return false;
                }
            }

            return true;
        }

        private static double Sse(double[] p, List<AimPoint> points, double widthM, double heightM)
        {
            var residuals = Residuals(p, points, widthM, heightM);
            var sse = 0.0;
            for (var i = 0; i < residuals.Length; i++)
            {
                sse += residuals[i] * residuals[i];
            }

            return sse;
        }

        private static double MeanResidual(ScreenPlane plane, List<AimPoint> points, double widthM, double heightM)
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

        /// <summary>
        /// Гессиан H и градиент g суммы квадратов расстояний; шаг ищется как δ из (H + λI)·δ = −g.
        /// Сумма квадратов расстояний гладкая, поэтому производные аналитические и точные при любом
        /// остатке: f = Σ|w|², где w — перпендикулярная составляющая (точка − начало луча);
        /// ∂f/2∂p_k = Σ w·G_k, ∂²f/2∂p_k∂p_l = Σ (G_k·G_l + w·W_kl), где G_k = ∂w/∂p_k, а W_kl —
        /// вторая производная w (ненулевая только по парам углов). Прежний Гаусс-Ньютон по
        /// расстояниям застревал (T110s4): у расстояния до луча излом в нуле, и когда точка лежит
        /// на луче, численная разность симметричных |±h| зануляется при любом h — показ выпадает
        /// из линеаризации, шаг решает подзадачу только остальных показов, и решатель оставался у
        /// решения подмножества показов; члены w·W_kl возвращают недостающую кривизну.
        /// </summary>
        private static (double[,], double[]) LinearSystem(double[] p, List<AimPoint> points, double widthM, double heightM)
        {
            var count = points.Count;
            var offsets = new Vec3[count];
            var first = new Vec3[count, 5];
            var secondYawYaw = new Vec3[count];
            var secondYawPitch = new Vec3[count];
            var secondPitchPitch = new Vec3[count];
            FillResidualGeometry(p, points, widthM, heightM, offsets, first, secondYawYaw, secondYawPitch, secondPitchPitch);

            var hessian = new double[5, 5];
            var gradient = new double[5];
            for (var i = 0; i < count; i++)
            {
                var w = offsets[i];
                for (var k = 0; k < 5; k++)
                {
                    gradient[k] += Vec3.Dot(w, first[i, k]);
                    for (var l = 0; l < 5; l++)
                    {
                        hessian[k, l] += Vec3.Dot(first[i, k], first[i, l]);
                    }
                }

                // Члены с второй производной по парам углов: кривизна роста |w| при уходе точки с луча.
                hessian[3, 3] += Vec3.Dot(w, secondYawYaw[i]);
                hessian[3, 4] += Vec3.Dot(w, secondYawPitch[i]);
                hessian[4, 3] += Vec3.Dot(w, secondYawPitch[i]);
                hessian[4, 4] += Vec3.Dot(w, secondPitchPitch[i]);
            }

            // Правая часть: −g (множители 2 у градиента и гессиана сокращаются).
            for (var a = 0; a < 5; a++)
            {
                gradient[a] = -gradient[a];
            }

            return (hessian, gradient);
        }

        /// <summary>
        /// Геометрия показов для производных: перпендикулярные смещения w точек от лучей, их первые
        /// производные по пяти параметрам (центр в метрах, азимут и наклон в градусах), уже
        /// спроецированные на перпендикулярную лучу плоскость, и вторые производные по парам углов.
        /// </summary>
        private static void FillResidualGeometry(double[] p, List<AimPoint> points, double widthM, double heightM,
            Vec3[] offsets, Vec3[,] first, Vec3[] secondYawYaw, Vec3[] secondYawPitch, Vec3[] secondPitchPitch)
        {
            var plane = new ScreenPlane(new Vec3(p[0], p[1], p[2]), p[3], p[4], widthM, heightM);
            var yaw = p[3] * DegreesToRadians;
            var pitch = p[4] * DegreesToRadians;
            var sinYaw = Math.Sin(yaw);
            var cosYaw = Math.Cos(yaw);
            var sinPitch = Math.Sin(pitch);
            var cosPitch = Math.Cos(pitch);
            // Первые и вторые производные осей экрана (ScreenPlane: _u, _v) по углам.
            var uYaw = new Vec3(-sinYaw, 0.0, -cosYaw);
            var vYaw = new Vec3(cosYaw * sinPitch, 0.0, -sinYaw * sinPitch);
            var vPitch = new Vec3(sinYaw * cosPitch, -sinPitch, cosYaw * cosPitch);
            var uYawYaw = new Vec3(-cosYaw, 0.0, sinYaw);
            var vYawYaw = new Vec3(-sinYaw * sinPitch, 0.0, -cosYaw * sinPitch);
            var vYawPitch = new Vec3(cosYaw * cosPitch, 0.0, -sinYaw * cosPitch);
            var vPitchPitch = new Vec3(-sinYaw * sinPitch, -cosPitch, -cosYaw * sinPitch);
            var normal = FrontNormal(p[3], p[4]);
            var rad = DegreesToRadians;
            var radSquared = rad * rad;

            for (var i = 0; i < points.Count; i++)
            {
                var point = points[i];
                var uOffset = (point.U - 0.5) * widthM;
                var vOffset = (point.V - 0.5) * heightM;
                var direction = point.Ray.Direction;
                var fromOrigin = plane.Point(point.U, point.V) - point.Ray.Origin;
                var along = Vec3.Dot(fromOrigin, direction);
                var facing = -Vec3.Dot(direction, normal);
                if (facing >= MinIncidenceCos)
                {
                    // Лицевая сторона под достаточным углом: обычное расстояние до луча и его производные.
                    offsets[i] = fromOrigin - (direction * along);

                    // Первые производные: центр — единичные векторы, углы — производные осей точки
                    // экрана; каждый вектор проецируется на перпендикулярную лучу плоскость
                    // (движение точки вдоль луча смещение w не меняет).
                    first[i, 0] = Perpendicular(direction, new Vec3(1.0, 0.0, 0.0));
                    first[i, 1] = Perpendicular(direction, new Vec3(0.0, 1.0, 0.0));
                    first[i, 2] = Perpendicular(direction, new Vec3(0.0, 0.0, 1.0));
                    first[i, 3] = Perpendicular(direction, ((uYaw * uOffset) + (vYaw * vOffset)) * rad);
                    first[i, 4] = Perpendicular(direction, (vPitch * vOffset) * rad);

                    // Вторые производные по парам углов (у центра вторых производных нет); проекция
                    // на перпендикулярную лучу плоскость не меняет w·W, но оставлена для симметрии.
                    secondYawYaw[i] = Perpendicular(direction, ((uYawYaw * uOffset) + (vYawYaw * vOffset)) * radSquared);
                    secondYawPitch[i] = Perpendicular(direction, (vYawPitch * vOffset) * radSquared);
                    secondPitchPitch[i] = Perpendicular(direction, (vPitchPitch * vOffset) * radSquared);
                }
                else
                {
                    // Луч смотрит на сторону или ребро экрана: показ невозможен, остаток считается
                    // от начала луча — производные без проекции, от полной точки экрана.
                    offsets[i] = fromOrigin;
                    first[i, 0] = new Vec3(1.0, 0.0, 0.0);
                    first[i, 1] = new Vec3(0.0, 1.0, 0.0);
                    first[i, 2] = new Vec3(0.0, 0.0, 1.0);
                    first[i, 3] = ((uYaw * uOffset) + (vYaw * vOffset)) * rad;
                    first[i, 4] = (vPitch * vOffset) * rad;
                    secondYawYaw[i] = ((uYawYaw * uOffset) + (vYawYaw * vOffset)) * radSquared;
                    secondYawPitch[i] = (vYawPitch * vOffset) * radSquared;
                    secondPitchPitch[i] = (vPitchPitch * vOffset) * radSquared;
                }
            }
        }

        /// <summary>Составляющая вектора, перпендикулярная направлению луча.</summary>
        private static Vec3 Perpendicular(Vec3 direction, Vec3 vector)
        {
            return vector - (direction * Vec3.Dot(vector, direction));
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
