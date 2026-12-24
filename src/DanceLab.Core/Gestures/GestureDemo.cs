using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Синтетический человек без сенсора (specs/player/trial-gesture-menu.md, T74): скелет в
    /// пропорциях демо-человека ритуала, все суставы на расстоянии DepthM от сенсора. PointAt
    /// строит правую руку лучом указания (specs/player/trial-scene-change.md, S127) из точки
    /// глаз через кончик кисти в точку экрана демо-сцены. Публичная поверхность прежняя,
    /// реализация разнесена по сущностям (T111f8sb7): стойка — DemoStance, показ рукой —
    /// DemoPointing, кивки и покачивания — DemoHeadMotions.
    /// </summary>
    public static class GestureDemo
    {
        /// <summary>Человек стоит на таком расстоянии от сенсора, метры.</summary>
        public const double DepthM = 2.5;

        /// <summary>Диагональ экрана демо-сцены, дюймы.</summary>
        private const double SceneDiagonalIn = 65.0;

        private static readonly string[] RightLegJoints = { "KneeRight", "AnkleRight", "FootRight" };

        private static readonly string[] LeftLegJoints = { "KneeLeft", "AnkleLeft", "FootLeft" };

        /// <summary>
        /// Демо-сцена (specs/player/trial-scene.md, «Ядро: луч руки и курсор по сцене»): экран
        /// 65 дюймов 16:9, центр (0; 1,2; −2,5) — в DepthM метрах перед демо-человеком,
        /// азимут и наклон нулевые.
        /// </summary>
        public static ScreenPlane Scene { get; } = DemoScene();

        /// <summary>Поза стойки: руки вдоль тела под 8 градусов, суставы «Left» на положительном X.</summary>
        public static ReconstructedPose Stance()
        {
            return DemoStance.Stance();
        }

        /// <summary>
        /// Точка глаз демо-человека в стойке (specs/player/trial-scene-change.md, S127):
        /// PointingRay.Eye по голове, правому плечу и кончику кисти опущенной правой руки.
        /// </summary>
        public static Vec3 Eye()
        {
            return DemoPointing.Eye();
        }

        /// <summary>
        /// Правая рука демо-человека направлена лучом указания (specs/player/trial-scene-change.md,
        /// S127) из точки глаз через кончик кисти в точку экрана демо-сцены, соответствующую
        /// точке (x, y) окна шириной width и высотой height, пиксели. shiftXM сдвигает все
        /// суставы по X на это число метров: игрок стоит не в демо-точке, а луч указания всё
        /// равно проходит в ту же точку экрана.
        /// </summary>
        public static ReconstructedPose PointAt(double x, double y, double width, double height, double shiftXM = 0.0)
        {
            return DemoPointing.PointAt(x, y, width, height, shiftXM);
        }

        /// <summary>Стойка с головой, опущенной или поднятой на dyM: кивок.</summary>
        public static ReconstructedPose Nod(double dyM)
        {
            return DemoHeadMotions.Nod(dyM);
        }

        /// <summary>Стойка с головой, сдвинутой вбок на dxM: покачивание.</summary>
        public static ReconstructedPose Shake(double dxM)
        {
            return DemoHeadMotions.Shake(dxM);
        }

        /// <summary>
        /// Та же стойка, что Nod(0), с углами головы (0, pitchDeg) в позе: кивок по углам (T110m).
        /// </summary>
        public static ReconstructedPose NodByPitch(double pitchDeg)
        {
            return DemoHeadMotions.NodByPitch(pitchDeg);
        }

        /// <summary>
        /// Та же стойка, что Shake(0), с углами головы (yawDeg, 0) в позе: покачивание по углам (T110m).
        /// </summary>
        public static ReconstructedPose ShakeByYaw(double yawDeg)
        {
            return DemoHeadMotions.ShakeByYaw(yawDeg);
        }

        /// <summary>
        /// Копия позы с левой рукой, выпрямленной под углом deg от вертикали вниз вбок в
        /// сторону левого плеча (S152, T110ah1; в демо-скелете суставы «Left» на положительном
        /// X: deg 0 — рука вниз, 90 — горизонтально вбок): ShoulderLeft на прежнем месте,
        /// ElbowLeft, WristLeft, HandLeft, HandTipLeft и ThumbLeft на одном луче из плеча,
        /// длины звеньев как в стойке (UpperArmM, ForearmM, кисть). Остальные суставы без
        /// изменений.
        /// </summary>
        public static ReconstructedPose WithSideArm(ReconstructedPose pose, double deg)
        {
            return DemoPointing.WithSideArm(pose, deg);
        }

        /// <summary>
        /// Копия позы с ногой, выдвинутой вперёд по глубине (S153, T153a): колено, голеностоп и
        /// стопа ноги side сдвинуты на metres ближе к сенсору (Z уменьшается — вперёд, к экрану),
        /// выдвижение SpineBase.Z − Ankle.Z растёт ровно на metres; другая нога и остальные
        /// суставы без изменений. Образец — WithSideArm.
        /// </summary>
        public static ReconstructedPose WithFootOut(ReconstructedPose pose, FootSide side, double metres)
        {
            if (side == FootSide.None)
            {
                throw new ArgumentException("Нога не указана: FootSide.None", nameof(side));
            }

            var moved = side == FootSide.Right ? RightLegJoints : LeftLegJoints;
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                if (Array.IndexOf(moved, joint.Name) >= 0)
                {
                    joints.Add(new ReconstructedJoint(joint.Name, joint.X, joint.Y, joint.Z - metres, joint.Origin, joint.Confidence));
                }
                else
                {
                    joints.Add(joint);
                }
            }

            return new ReconstructedPose(pose.DeviceTimeUs, joints);
        }

        /// <summary>Экран демо-сцены: диагональ SceneDiagonalIn, стороны как у решателя сцены (16:9).</summary>
        private static ScreenPlane DemoScene()
        {
            var diagonalM = SceneDiagonalIn * 0.0254;
            var heightM = diagonalM / Math.Sqrt((ScreenSolver.Aspect * ScreenSolver.Aspect) + 1.0);
            var widthM = ScreenSolver.Aspect * heightM;
            return new ScreenPlane(new Vec3(0.0, 1.20, -2.5), 0.0, 0.0, widthM, heightM);
        }
    }
}
