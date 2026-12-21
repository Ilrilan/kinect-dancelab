// LoginRitualRule.cs — чистые правила счёта «три счёта» (T111f8k, specs/player/trial-architecture.md,
// задача T111f8, перечень сущностей Features/LoginFeature.cs). Тела перенесены из LoginFeature.cs
// слово в слово (RitualRootPosition, LegsMissing); показ, журнал и действия окна остаются
// во фиче (tools/player_trial/Features/LoginFeature.cs).
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Play
{
    /// <summary>Чистые правила счёта «три счёта» (S63, S111, T109s): корень позы в системе
    /// сенсора и признак «ног не видно» у человека, стоящего слишком близко.</summary>
    public static class LoginRitualRule
    {
        /// <summary>
        /// Корень позы в системе сенсора, м (S111, T109s): SpineBase/Waist напрямую, иначе середина
        /// бёдер — как считает корень Canonicalizer; суставов корня нет — null.
        /// </summary>
        public static DanceLab.Core.Scene.Vec3? RitualRootPosition(ReconstructedPose pose)
        {
            foreach (var name in new[] { "SpineBase", "Waist", "root" })
            {
                var joint = pose.Find(name);
                if (joint is { Origin: not JointOrigin.Invalid })
                {
                    return new DanceLab.Core.Scene.Vec3(joint.X, joint.Y, joint.Z);
                }
            }

            var hipLeft = pose.Find("HipLeft") ?? pose.Find("LeftHip");
            var hipRight = pose.Find("HipRight") ?? pose.Find("RightHip");
            if (hipLeft is { Origin: not JointOrigin.Invalid } && hipRight is { Origin: not JointOrigin.Invalid })
            {
                return new DanceLab.Core.Scene.Vec3(
                    (hipLeft.X + hipRight.X) / 2.0,
                    (hipLeft.Y + hipRight.Y) / 2.0,
                    (hipLeft.Z + hipRight.Z) / 2.0);
            }

            return null;
        }

        /// <summary>Голова на месте, а лодыжки нет: человек стоит слишком близко, ног не видно (S63).</summary>
        public static bool LegsMissing(ReconstructedPose pose)
        {
            var head = pose.Find("Head");
            var ankleLeft = pose.Find("AnkleLeft");
            var ankleRight = pose.Find("AnkleRight");
            return head != null && head.Origin != JointOrigin.Invalid
                && (ankleLeft == null || ankleRight == null
                    || ankleLeft.Origin == JointOrigin.Invalid || ankleRight.Origin == JointOrigin.Invalid);
        }
    }
}
