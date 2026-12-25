// Features/SceneSetupPoseMath.cs — геометрия положения игрока для настройки сцены:
// позиция по плечам кадра и смещение от центра настройки (T111f8sl2). Тела переехали
// из SceneSetupFeature (SceneSetupPlayerPosition, SceneSetupPlayerOffset) слово в слово,
// обращения к приватным членам фичи заменены параметрами.
using System;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Player
{
    /// <summary>Геометрия положения игрока для шагов места и показов настройки сцены
    /// (S128, T110af3b): чистые функции над кадром позы и центром настройки.</summary>
    internal static class SceneSetupPoseMath
    {
        /// <summary>Положение игрока на кадре (S128, T110af3b): X и Z середины плеч и
        /// горизонтальный единичный вектор «влево» (от правого плеча к левому); человека нет
        /// или плечи не читаются — null.</summary>
        internal static (double X, double Z, double LeftX, double LeftZ)? PlayerPosition(ReconstructedPose? pose)
        {
            var left = pose?.Find("ShoulderLeft");
            var right = pose?.Find("ShoulderRight");
            if (left == null || right == null
                || left.Origin == JointOrigin.Invalid || right.Origin == JointOrigin.Invalid)
            {
                return null;
            }

            var dx = left.X - right.X;
            var dz = left.Z - right.Z;
            var len = Math.Sqrt((dx * dx) + (dz * dz));
            if (len < 1e-6)
            {
                return null; // плечи слились — направления нет
            }

            return (((left.X + right.X) / 2.0, (left.Z + right.Z) / 2.0, dx / len, dz / len));
        }

        /// <summary>Смещение игрока от центра настройки (S128, T110af3b): скалярное
        /// произведение (положение − центр) на вектор «влево»; плюс — в сторону левой руки
        /// игрока. Человека нет или центр ещё не определён — null.</summary>
        internal static double? PlayerOffset(ReconstructedPose? pose, double centerX, double centerZ)
        {
            if (double.IsNaN(centerX) || double.IsNaN(centerZ))
            {
                return null;
            }

            if (PlayerPosition(pose) is not { } player)
            {
                return null;
            }

            return ((player.X - centerX) * player.LeftX)
                + ((player.Z - centerZ) * player.LeftZ);
        }
    }
}
