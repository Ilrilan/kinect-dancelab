using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Перевод достроенной позы трекера в канонический вид (canonical-pose S1, S3, S7, S9, S10; player/trial Contract).
    /// Конвенции совпадают с tools/aist_import/canonical_export.py (эталонный путь пробы) знак в знак:
    /// вверх = normalize(шея − корень), где «шея» — середина плеч (T13: конвенция эталона; при потере
    /// любого плеча — сустав Neck трекера, затем грудь), бок = линия бёдер в сторону левого бедра,
    /// ортогонализованная по вверх, вперёд = бок × вверх (правая тройка); координаты костей (бок, вверх, вперёд);
    /// heading = atan2(вперёд.x, вперёд.z). Имена суставов — как у реконструкции: Kinect (ShoulderLeft),
    /// Nuitrack (LeftShoulder) и канонические (shoulder_l); chest/neck/head приходят от трекеров напрямую
    /// (SpineMid/Torso, Neck, Head). Перемещение корня — в долях длины ноги (S9), в осях текущего heading
    /// (вперёд — по взгляду, side — влево от взгляда); в метрику пробы корень не входит.
    /// Высота корня считается над полом сцены floorYm (S15: оценка пола живой сцены по лодыжкам),
    /// не над нулём сенсора; floorYm по умолчанию 0 — прежнее поведение (высота над y=0 сенсора).
    /// Формат эталона версии 2 (S39): дополнительно заполняет боковой наклон торса TorsoRollRad
    /// и оси торса TorsoBasis (девять чисел в координатах (L, Y, F)), а направление взгляда при
    /// заданном HeadingUnwrapper разворачивается по времени (не свёрнуто в ±π, устойчиво на наклонах
    /// за вертикаль и в сбойных кадрах).
    /// Составные части (T111f8sb5): CanonicalJoints — имена и поиск суставов, TorsoAxes —
    /// корень и оси торса с проекцией костей, TorsoMeasures — производные величины.
    /// </summary>
    public static class Canonicalizer
    {
        public static CanonicalFrame ToCanonical(ReconstructedPose pose, IReadOnlyDictionary<string, LimbLengths>? boneLengths, double legLengthM, double floorYm = 0, HeadingUnwrapper? heading = null)
        {
            if (pose == null)
            {
                throw new ArgumentNullException(nameof(pose));
            }

            var leg = LegLength(legLengthM, boneLengths);
            var j = CanonicalJoints.ResolveLimbs(pose);
            var neck = CanonicalJoints.FindAny(pose, "Neck", "neck");
            var chest = CanonicalJoints.FindAny(pose, "SpineMid", "Torso", "Chest", "chest");
            var head = CanonicalJoints.FindAny(pose, "Head", "head");

            // корень: SpineBase/Waist напрямую, иначе середина бёдер
            var rootJoint = CanonicalJoints.FindAny(pose, "SpineBase", "Waist", "root");
            var frame = TorsoAxes.Build(j, rootJoint, neck, chest);

            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            frame.EmitBone(bones, valid, 0, j[CanonicalJoints.ShoulderL], j[CanonicalJoints.ElbowL]);
            frame.EmitBone(bones, valid, 1, j[CanonicalJoints.ShoulderR], j[CanonicalJoints.ElbowR]);
            frame.EmitBone(bones, valid, 2, j[CanonicalJoints.ElbowL], j[CanonicalJoints.WristL]);
            frame.EmitBone(bones, valid, 3, j[CanonicalJoints.ElbowR], j[CanonicalJoints.WristR]);
            frame.EmitBone(bones, valid, 4, j[CanonicalJoints.HipL], j[CanonicalJoints.KneeL]);
            frame.EmitBone(bones, valid, 5, j[CanonicalJoints.HipR], j[CanonicalJoints.KneeR]);
            frame.EmitBone(bones, valid, 6, j[CanonicalJoints.KneeL], j[CanonicalJoints.AnkleL]);
            frame.EmitBone(bones, valid, 7, j[CanonicalJoints.KneeR], j[CanonicalJoints.AnkleR]);

            var (h, fDir, lDir) = TorsoMeasures.HeadingFrame(frame, heading);
            var measures = TorsoMeasures.Compute(frame, j, neck, head, fDir, lDir);
            var root = TorsoMeasures.RootDeltas(frame, fDir, lDir, leg, floorYm);

            return new CanonicalFrame(pose.DeviceTimeUs / 1e6, bones, valid, measures.Lean, measures.Turn, measures.HeadTilt, root.RootForward, root.RootSide, root.RootHeight, h, torsoRollRad: measures.Roll, torsoBasis: measures.Basis);
        }

        private static double LegLength(double legLengthM, IReadOnlyDictionary<string, LimbLengths>? boneLengths)
        {
            if (legLengthM > 0 && !double.IsNaN(legLengthM) && !double.IsInfinity(legLengthM))
            {
                return legLengthM;
            }

            if (boneLengths != null && boneLengths.TryGetValue("LegLeft", out var l) && boneLengths.TryGetValue("LegRight", out var r))
            {
                var v = 0.5 * ((l.Upper + l.Lower) + (r.Upper + r.Lower));
                if (v > 0)
                {
                    return v;
                }
            }

            throw new ArgumentException("Длина ноги должна быть положительной (или должны быть заданы длины ног в boneLengths).", nameof(legLengthM));
        }
    }
}
