using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Каноническая система торса (T111f8sb5, вынесено из Canonicalizer): корень и оси
    /// вверх/бок/вперёд из достроенной позы (canonical-pose S7) и проекция направления
    /// кости в эти оси. Имя TorsoAxes: TorsoFrame в этом namespace уже занят осями из
    /// CanonicalFrame.
    /// </summary>
    internal struct TorsoAxes
    {
        public Vec3 RootPos;
        public bool RootOk;
        public Vec3 Up;
        public bool UpOk;
        public Vec3 Side;
        public Vec3 Forward;

        /// <summary>Корень: SpineBase/Waist напрямую, иначе середина бёдер; оси торса по S7.</summary>
        public static TorsoAxes Build(ReconstructedJoint?[] limbs, ReconstructedJoint? rootJoint, ReconstructedJoint? neck, ReconstructedJoint? chest)
        {
            Vec3 rootPos = default;
            var rootOk = false;
            if (CanonicalJoints.Usable(rootJoint))
            {
                rootPos = CanonicalJoints.P(rootJoint!);
                rootOk = true;
            }
            else if (CanonicalJoints.Usable(limbs[CanonicalJoints.HipL]) && CanonicalJoints.Usable(limbs[CanonicalJoints.HipR]))
            {
                rootPos = (CanonicalJoints.P(limbs[CanonicalJoints.HipL]!) + CanonicalJoints.P(limbs[CanonicalJoints.HipR]!)) * 0.5;
                rootOk = true;
            }

            // ось вверх торса (S7): от корня к «шее». «Шея» — середина плеч (конвенция эталонного
            // импортёра canonical_export.py: neck = (lsho + rsho) / 2, в COCO-17 сустава шеи нет);
            // при потере любого плеча — сустав Neck трекера, при потере и шеи — грудь
            var up = new Vec3(0, 1, 0);
            var upOk = false;
            if (rootOk)
            {
                Vec3 source = default;
                if (CanonicalJoints.Usable(limbs[CanonicalJoints.ShoulderL]) && CanonicalJoints.Usable(limbs[CanonicalJoints.ShoulderR]))
                {
                    source = (CanonicalJoints.P(limbs[CanonicalJoints.ShoulderL]!) + CanonicalJoints.P(limbs[CanonicalJoints.ShoulderR]!)) * 0.5;
                }
                else if (CanonicalJoints.Usable(neck))
                {
                    source = CanonicalJoints.P(neck!);
                }
                else if (CanonicalJoints.Usable(chest))
                {
                    source = CanonicalJoints.P(chest!);
                }

                var d = source - rootPos;
                if (d.Length > 1e-9)
                {
                    up = d.Normalized();
                    upOk = true;
                }
            }

            // боковая ось (S7): линия бёдер в сторону левого бедра; при потере бёдер — линия плеч
            var side = new Vec3(1, 0, 0);
            if (upOk && CanonicalJoints.Usable(limbs[CanonicalJoints.HipL]) && CanonicalJoints.Usable(limbs[CanonicalJoints.HipR]))
            {
                side = Orthogonalized(CanonicalJoints.P(limbs[CanonicalJoints.HipL]!) - CanonicalJoints.P(limbs[CanonicalJoints.HipR]!), up);
            }
            else if (upOk && CanonicalJoints.Usable(limbs[CanonicalJoints.ShoulderL]) && CanonicalJoints.Usable(limbs[CanonicalJoints.ShoulderR]))
            {
                side = Orthogonalized(CanonicalJoints.P(limbs[CanonicalJoints.ShoulderL]!) - CanonicalJoints.P(limbs[CanonicalJoints.ShoulderR]!), up);
            }
            else if (upOk)
            {
                side = Orthogonalized(side, up);
            }

            var forward = upOk ? Vec3.Cross(side, up) : new Vec3(0, 0, 1);
            if (upOk && side.Length < 1e-9)
            {
                // вырожденный случай (линия бёдер вдоль оси вверх): фрейм сохраняем определённым
                side = Orthogonalized(new Vec3(0, 0, 1), up);
                forward = Vec3.Cross(side, up);
            }

            return new TorsoAxes { RootPos = rootPos, RootOk = rootOk, Up = up, UpOk = upOk, Side = side, Forward = forward };
        }

        /// <summary>Направление кости в координатах торса; невалидные суставы или разваленный фрейм дают невалидную кость.</summary>
        public void EmitBone(double[] bones, bool[] valid, int index, ReconstructedJoint? from, ReconstructedJoint? to)
        {
            if (!UpOk || !CanonicalJoints.Usable(from) || !CanonicalJoints.Usable(to))
            {
                return;
            }

            var d = CanonicalJoints.P(to!) - CanonicalJoints.P(from!);
            if (d.Length < 1e-9)
            {
                return;
            }

            var n = d.Normalized();
            bones[index * 3] = Vec3.Dot(n, Side);
            bones[(index * 3) + 1] = Vec3.Dot(n, Up);
            bones[(index * 3) + 2] = Vec3.Dot(n, Forward);
            valid[index] = true;
        }

        /// <summary>Составляющая вектора, перпендикулярная оси вверх, единичная.</summary>
        public static Vec3 Orthogonalized(Vec3 v, Vec3 up)
        {
            var w = v - (up * Vec3.Dot(v, up));
            return w.Normalized();
        }
    }
}
