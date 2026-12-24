using System.Collections.Generic;
using Microsoft.Kinect;

namespace DanceLab.Capture.Kinect
{
    /// <summary>
    /// Чистое отображение данных кадра Kinect в структуры DanceLab (T111f8sc3, вынесено из
    /// KinectPoseSource): имя состояния сустава, плоскость пола кадра, внутренние параметры
    /// глубинной камеры. FloorPlane и IntrinsicsToDictionary принимают компоненты числами,
    /// поэтому проверяются тестом без живого сенсора (Kinect-сборки в тесты не транзитивны).
    /// </summary>
    internal static class KinectFrameMapping
    {
        internal static string StateName(TrackingState s)
        {
            switch (s)
            {
                case TrackingState.Tracked:
                    return "tracked";
                case TrackingState.Inferred:
                    return "inferred";
                default:
                    return "not-tracked";
            }
        }

        /// <summary>Плоскость пола кадра: нулевой вектор означает, что пола нет (null).</summary>
        internal static double[]? FloorPlane(double x, double y, double z, double w)
        {
            return (x == 0 && y == 0 && z == 0 && w == 0) ? null : new double[] { x, y, z, w };
        }

        /// <summary>Внутренние параметры глубинной камеры — словарь Other кадра сцены (пишется один раз, первый кадр тела).</summary>
        internal static Dictionary<string, object> IntrinsicsToDictionary(double focalLengthX, double focalLengthY, double principalPointX, double principalPointY, double radialDistortionK2, double radialDistortionK4, double radialDistortionK6)
        {
            return new Dictionary<string, object>
            {
                { "depthFx", focalLengthX },
                { "depthFy", focalLengthY },
                { "depthCx", principalPointX },
                { "depthCy", principalPointY },
                { "depthRadialK2", radialDistortionK2 },
                { "depthRadialK4", radialDistortionK4 },
                { "depthRadialK6", radialDistortionK6 },
            };
        }
    }
}
