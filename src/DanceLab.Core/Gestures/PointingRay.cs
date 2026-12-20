using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Луч указания (specs/player/trial-scene-change.md, S127): от точки глаз игрока до кончика
    /// кисти показывающей руки. Один и тот же для настройки сцены, быстрой проверки и курсора
    /// жеста: игрок целится глазом, поэтому луч указывает на ту точку экрана, которую игрок
    /// видит под пальцем, независимо от руки, поворота корпуса и того, где игрок стоит.
    /// </summary>
    public static class PointingRay
    {
        /// <summary>На глаз: глаза впереди центра головы, метры.</summary>
        public const double EyeForwardM = 0.10;

        /// <summary>На глаз: в сторону показывающей руки (полрасстояния между глазами), метры.</summary>
        public const double EyeSideM = 0.033;

        private const double DegenerateM = 1e-6;

        /// <summary>
        /// Точка глаз. fwd — единичный горизонтальный вектор от головы к кончику кисти
        /// (горизонтальная длина меньше 1e-6: fwd равен (0, 0, −1)). side — горизонтальная
        /// составляющая вектора «голова → плечо показывающей руки», из которой вычтена её
        /// проекция на fwd; длина меньше 1e-6: сдвиг в сторону не делается.
        /// </summary>
        public static Vec3 Eye(Vec3 head, Vec3 shoulder, Vec3 tip)
        {
            var fwdRaw = new Vec3(tip.X - head.X, 0.0, tip.Z - head.Z);
            var fwd = fwdRaw.Length < DegenerateM ? new Vec3(0.0, 0.0, -1.0) : fwdRaw.Normalized();

            var sideRaw = new Vec3(shoulder.X - head.X, 0.0, shoulder.Z - head.Z);
            var sideVec = sideRaw - (fwd * Vec3.Dot(sideRaw, fwd));
            var sideShift = sideVec.Length < DegenerateM
                ? new Vec3(0.0, 0.0, 0.0)
                : sideVec.Normalized() * EyeSideM;
            return head + (fwd * EyeForwardM) + sideShift;
        }

        /// <summary>
        /// Кончик кисти показывающей руки кадра по запасу (S127): HandTip, иначе Hand,
        /// иначе Wrist — первый из названных, который в позе есть и чьё происхождение не
        /// Invalid; рука не указана или суставов нет — null.
        /// </summary>
        public static Vec3? Tip(ReconstructedPose pose, PointingHand hand)
        {
            if (pose == null || hand == PointingHand.None)
            {
                return null;
            }

            var side = hand == PointingHand.Left ? "Left" : "Right";
            foreach (var name in new[] { "HandTip" + side, "Hand" + side, "Wrist" + side })
            {
                var joint = pose.Find(name);
                if (joint != null && joint.Origin != JointOrigin.Invalid)
                {
                    return new Vec3(joint.X, joint.Y, joint.Z);
                }
            }

            return null;
        }
    }
}
