using System;
using System.Collections.Generic;

namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Аналитические производные решателя экрана (T111f8sa3, дробление ScreenSolver.cs):
    /// гессиан и градиент суммы квадратов расстояний и геометрия показов для них.
    /// </summary>
    internal static class ScreenNewtonDerivatives
    {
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
        internal static (double[,], double[]) LinearSystem(double[] p, List<AimPoint> points, double widthM, double heightM)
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
        internal static void FillResidualGeometry(double[] p, List<AimPoint> points, double widthM, double heightM,
            Vec3[] offsets, Vec3[,] first, Vec3[] secondYawYaw, Vec3[] secondYawPitch, Vec3[] secondPitchPitch)
        {
            var plane = new ScreenPlane(new Vec3(p[0], p[1], p[2]), p[3], p[4], widthM, heightM);
            var yaw = p[3] * ScreenSolveAcceptance.DegreesToRadians;
            var pitch = p[4] * ScreenSolveAcceptance.DegreesToRadians;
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
            var normal = ScreenSolveAcceptance.FrontNormal(p[3], p[4]);
            var rad = ScreenSolveAcceptance.DegreesToRadians;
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
                if (facing >= ScreenSolveAcceptance.MinIncidenceCos)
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
        internal static Vec3 Perpendicular(Vec3 direction, Vec3 vector)
        {
            return vector - (direction * Vec3.Dot(vector, direction));
        }
    }
}
