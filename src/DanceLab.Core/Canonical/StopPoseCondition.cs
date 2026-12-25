using System;
using DanceLab.Core.Settings;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Условие позы и неподвижность на одном кадре; общее для StopPoseTracker и StopPoseSearch.
    /// Кости единичные в системе торса; вертикаль мира в системе торса — транспонированная матрица
    /// torso.basis (оси торса — её столбцы) на (0, 1, 0), то есть Y-компоненты осей left, up, fwd;
    /// ось «право» тела — минус x торса (x ведёт в сторону левого бедра), «перед» — плюс z, те же
    /// соглашения, что у AttemptComparer. Оси торса берутся из TorsoFrame(): по torso.basis, при его
    /// отсутствии — по lean/roll/heading. Угол кости с вертикалью считается с вертикальной прямой
    /// (acos |dot|): рука, висящая вдоль тела, даёт угол у нуля.
    /// Файл выделен из StopPoseTracker.cs при дроблении без изменений текста и видимости (T111f8cs1).
    /// </summary>
    internal static class StopPoseCondition
    {
        /// <summary>Половина длины кости: составляющие правого плеча вперёд и назад меньше неё.</summary>
        private const double HalfLength = 0.5;

        /// <summary>Индексы обязательных костей: uArmR, uArmL, thighL, thighR, shinL, shinR.</summary>
        private static readonly int[] RequiredBones = { 1, 0, 4, 5, 6, 7 };

        /// <summary>Кадр выполняет условие позы; кадр без человека или без нужных костей — нарушает.</summary>
        internal static bool PoseHolds(CanonicalFrame? frame, StopPoseParams p)
        {
            if (frame == null)
            {
                return false;
            }

            foreach (var index in RequiredBones)
            {
                if (!frame.BoneValid[index])
                {
                    return false;
                }
            }

            var torso = frame.TorsoFrame();
            var vertical = new Vec3(torso.Left.Y, torso.Up.Y, torso.Forward.Y); // вертикаль мира в системе торса
            var deg = Math.PI / 180.0;

            // Наклон торса от вертикали мира: угол оси вверх торса.
            if (Math.Acos(Clamp01(torso.Up.Y)) > p.TorsoLeanMaxDeg * deg)
            {
                return false;
            }

            // Правое плечо: окно от вертикали, вбок от тела (в сторону правой руки — минус x),
            // не вперёд и не назад (плюс и минус z меньше половины длины).
            var right = Bone(frame, 1);
            var rightAngle = LineAngle(right, vertical);
            if (rightAngle < p.ArmMinDeg * deg || rightAngle > p.ArmMaxDeg * deg)
            {
                return false;
            }

            if (-right.X < p.ArmSidewaysMin || Math.Abs(right.Z) >= HalfLength)
            {
                return false;
            }

            // Левое плечо у тела; бедро и голень каждой ноги почти вертикальны.
            if (LineAngle(Bone(frame, 0), vertical) > p.OtherArmMaxDeg * deg)
            {
                return false;
            }

            for (var i = 4; i <= 7; i++)
            {
                if (LineAngle(Bone(frame, i), vertical) > p.LegsMaxDeg * deg)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Запоминает первое значение каждой кости и корня: точка отсчёта неподвижности.</summary>
        internal static void Anchor(CanonicalFrame frame, Vec3?[] anchorBones, out double rootForward, out double rootSide)
        {
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                anchorBones[i] = frame.BoneValid[i]
                    ? new Vec3(frame.Bones[i * 3], frame.Bones[(i * 3) + 1], frame.Bones[(i * 3) + 2])
                    : (Vec3?)null;
            }

            rootForward = frame.RootForward;
            rootSide = frame.RootSide;
        }

        /// <summary>
        /// Неподвижность нарушена: какая-то кость ушла от своего первого значения больше StillDeg
        /// или корень (root.forward, root.side) — дальше StillRootM. Сравниваются только кости,
        /// валидные и в точке отсчёта, и сейчас; невалидная кость условие позы нарушает отдельно.
        /// </summary>
        internal static bool StillnessBroken(CanonicalFrame frame, Vec3?[] anchorBones, double anchorRootForward, double anchorRootSide, StopPoseParams p)
        {
            var stillDeg = p.StillDeg * Math.PI / 180.0;
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                if (anchorBones[i] == null || !frame.BoneValid[i])
                {
                    continue;
                }

                var current = new Vec3(frame.Bones[i * 3], frame.Bones[(i * 3) + 1], frame.Bones[(i * 3) + 2]);
                if (Vec3.Angle(anchorBones[i]!.Value, current) > stillDeg)
                {
                    return true;
                }
            }

            var forward = frame.RootForward - anchorRootForward;
            var side = frame.RootSide - anchorRootSide;
            return Math.Sqrt((forward * forward) + (side * side)) > p.StillRootM;
        }

        private static Vec3 Bone(CanonicalFrame frame, int index)
        {
            return new Vec3(frame.Bones[index * 3], frame.Bones[(index * 3) + 1], frame.Bones[(index * 3) + 2]);
        }

        /// <summary>Угол с вертикальной прямой, радианы: вектор, висящий вниз, даёт угол у нуля.</summary>
        private static double LineAngle(Vec3 bone, Vec3 vertical)
        {
            return Math.Atan2(Vec3.Cross(bone, vertical).Length, Math.Abs(Vec3.Dot(bone, vertical)));
        }

        private static double Clamp01(double value)
        {
            return Math.Max(0.0, Math.Min(1.0, value));
        }
    }
}
