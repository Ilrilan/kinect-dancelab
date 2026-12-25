// Features/SceneCheckAimError.cs — метрика точки быстрой проверки (T111f8sl20): вынесена из
// SceneCheckFeature слово в слово. Residual — прицел по макету в координатах курсора и
// расстояние до луча показа по экрану курсора; Mean — средняя ошибка зафиксированных точек,
// по которой решает проверка. Запись ошибки в массив остаётся в фиче (SceneCheckFeature).
using System.Windows;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Ошибка точки быстрой проверки (S114, T110s3, S122): кружок стоит на макете в
    /// долях SceneCheckPoints; образец — положение кружка в системе координат курсора
    /// (u = x/ширина площади, v = 1 − y/высота); ошибка — ScreenSolver.ResidualM по экрану,
    /// которым играл бы курсор.</summary>
    internal static class SceneCheckAimError
    {
        /// <summary>Ошибка точки: остаток ResidualM для прицела по макету; экрана нет — NaN.</summary>
        internal static double Residual(Rect mock, double targetU, double targetV,
            double shellWidth, double shellHeight, PointingState pointing, ScreenPlane? plane)
        {
            var circleX = mock.Left + (targetU * mock.Width);
            var circleY = mock.Top + ((1.0 - targetV) * mock.Height);
            var aim = new ScreenAim(
                circleX / shellWidth,
                1.0 - (circleY / shellHeight),
                new AimRay(pointing.StillOrigin, (pointing.StillTip - pointing.StillOrigin).Normalized()));
            return plane == null
                ? double.NaN
                : ScreenSolver.ResidualM(plane, aim);
        }

        /// <summary>Средняя ошибка зафиксированных точек, м (S114): та же формула, что решала
        /// проверку раньше; условие строки шага Point3 и строка итога (T111f4, часть e).</summary>
        internal static double Mean(double[] errors)
        {
            var mean = 0.0;
            foreach (var error in errors)
            {
                mean += error;
            }

            mean /= errors.Length;
            return mean;
        }
    }
}
