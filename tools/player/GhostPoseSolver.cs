using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Суставы фигуры призрака в метрах (S20, S32): мировой фрейм и вся цепочка от корня до стоп.</summary>
    internal readonly struct GhostJoints
    {
        public GhostJoints(GhostVec fwdH, GhostVec leftH, GhostVec up, GhostVec side, GhostVec fwdT, GhostVec root,
                GhostVec hipL, GhostVec hipR, GhostVec neck, GhostVec shL, GhostVec shR,
                GhostVec elbowL, GhostVec elbowR, GhostVec wristL, GhostVec wristR,
                GhostVec kneeL, GhostVec kneeR, GhostVec ankleL, GhostVec ankleR, GhostVec headC)
        {
            FwdH = fwdH;
            LeftH = leftH;
            Up = up;
            Side = side;
            FwdT = fwdT;
            Root = root;
            HipL = hipL;
            HipR = hipR;
            Neck = neck;
            ShL = shL;
            ShR = shR;
            ElbowL = elbowL;
            ElbowR = elbowR;
            WristL = wristL;
            WristR = wristR;
            KneeL = kneeL;
            KneeR = kneeR;
            AnkleL = ankleL;
            AnkleR = ankleR;
            HeadC = headC;
        }

        public readonly GhostVec FwdH, LeftH, Up, Side, FwdT, Root, HipL, HipR, Neck, ShL, ShR,
            ElbowL, ElbowR, WristL, WristR, KneeL, KneeR, AnkleL, AnkleR, HeadC;
    }

    /// <summary>
    /// Прямая кинематика и метрика позы призрака (S20, S32, S44): Solve строит суставы позы, RootOf —
    /// горизонтальный корень по heading, PoseSize — габарит позы в метрах, ComputeGroundShift — поправку
    /// высоты корня по треку. Без WPF; вынесено из GhostCanvas (задача T111f8ea1), тела перенесены слово в слово.
    /// </summary>
    internal static class GhostPoseSolver
    {
        /// <summary>
        /// Азимут фронта сцены в мировых осях: мир призрака = оси датасета (heading абсолютный), а фронт,
        /// откуда смотрит фронтальная камера c05, — азимут ~180° (позиция c05 из setting7_1). Смещение
        /// подобрано сравнением проекции скелета с keypoints2d: без него все ракурсы перевёрнуты спереди/сзади.
        /// </summary>
        internal const double StageFrontOffsetRad = Math.PI;

        /// <summary>Вынос козырька бейсболки вперёд: HeadR * 1.6 (S20).</summary>
        internal const double CapBrimForwardFrac = 1.6;

        /// <summary>Горизонтальный корень позы в мире: heading-фрейм на RootForward/RootSide (высота добавляется отдельно в Solve).
        /// internal: окно зовёт для зон игрового экрана вдвоём (trial-duel, T107f) — прежняя копия GhostRootOf удалена.</summary>
        internal static GhostVec RootOf(CanonicalFrame f, GhostLengths len)
        {
            var leg = Math.Max(len.LegLength, 0.1);
            var fwdH = new GhostVec(Math.Sin(f.HeadingRad), 0, Math.Cos(f.HeadingRad));
            var leftH = new GhostVec(fwdH.Z, 0, -fwdH.X);
            return (fwdH * (f.RootForward * leg)) + (leftH * (f.RootSide * leg));
        }

        /// <summary>
        /// Прямая кинематика позы: оси торса берутся из CanonicalFrame.TorsoFrame() (формат версии 2, S39),
        /// кости восстанавливаются в системе таза leftT·x + up·y + fwdPelvis·z, в которой они записаны;
        /// бёдра откладываются по оси таза leftT, плечи по линии плеч side. rootShiftU — поправка высоты
        /// корня в долях длины ноги (0 у пользователя).
        /// </summary>
        internal static GhostJoints Solve(CanonicalFrame f, GhostLengths len, double rootShiftU, double headShiftXM = 0.0, double headShiftYM = 0.0)
        {
            var leg = Math.Max(len.LegLength, 0.1);

            // мировой фрейм: heading — азимут взгляда; горизонтальные оси — для бейсболки и стрелки (E7)
            var fwdH = new GhostVec(Math.Sin(f.HeadingRad), 0, Math.Cos(f.HeadingRad));
            var leftH = new GhostVec(fwdH.Z, 0, -fwdH.X);

            // оси торса из CanonicalFrame.TorsoFrame() (S39): leftT — тазовая ось (линия бёдер),
            // fwdPelvis — передняя ось системы таза, в которой записаны кости
            var tf = f.TorsoFrame();
            var up = new GhostVec(tf.Up.X, tf.Up.Y, tf.Up.Z);
            var leftT = new GhostVec(tf.Left.X, tf.Left.Y, tf.Left.Z);
            var fwdPelvis = new GhostVec(tf.Forward.X, tf.Forward.Y, tf.Forward.Z);

            // линия плеч: скрутка turn вокруг оси вверх торса от тазовой оси; fwdT — передняя ось груди,
            // остаётся для разметки переда/зада капсул, панелей торса и бейсболки
            var turn = f.TorsoTurnRad;
            var sideRaw = (leftT * Math.Cos(turn)) + (fwdPelvis * Math.Sin(turn));
            var side = sideRaw.Orthogonalized(up);
            var fwdT = GhostVec.Cross(side, up);

            GhostVec Bone(int i)
            {
                var v = new GhostVec(f.Bones[i * 3], f.Bones[(i * 3) + 1], f.Bones[(i * 3) + 2]);
                return (v.X * leftT) + (v.Y * up) + (v.Z * fwdPelvis);
            }

            var root = RootOf(f, len) + (new GhostVec(0, (f.RootHeight + rootShiftU) * leg, 0));

            var hipL = root + (leftT * len.HalfHip);
            var hipR = root - (leftT * len.HalfHip);
            var neck = root + (up * len.TorsoLen);
            var shL = neck + (side * len.HalfShoulder);
            var shR = neck - (side * len.HalfShoulder);
            var elbowL = shL + (Bone(0) * len.UpperArm);
            var elbowR = shR + (Bone(1) * len.UpperArm);
            var wristL = elbowL + (Bone(2) * len.LowerArm);
            var wristR = elbowR + (Bone(3) * len.LowerArm);
            var kneeL = hipL + (Bone(4) * len.Thigh);
            var kneeR = hipR + (Bone(5) * len.Thigh);
            var ankleL = kneeL + (Bone(6) * len.Shin);
            var ankleR = kneeR + (Bone(7) * len.Shin);
            // сдвиг головы (S81, T78): вбок по тазовой оси и вверх; у пользователя и миниатюр нули
            var headC = neck + (up * len.NeckToHead) + (leftT * headShiftXM) + (up * headShiftYM);

            return new GhostJoints(fwdH, leftH, up, side, fwdT, root, hipL, hipR, neck, shL, shR,
                    elbowL, elbowR, wristL, wristR, kneeL, kneeR, ankleL, ankleR, headC);
        }

        /// <summary>
        /// Габарит позы эталона в метрах (S44): по суставам решённой позы
        /// Solve(reference, lengths, −groundShiftU) с радиусами капсул, куполом бейсболки и козырьком.
        /// Высота — от пола сцены (y = 0) до верхней точки; меньше 0.3 — рост призрака. Ширина — вдоль
        /// экранной горизонтали камеры сцены H = (cos θ, 0, −sin θ), θ = yaw + фронт сцены; меньше
        /// 0.05 — 0.05. Эталона нет — 0 и 0.
        /// </summary>
        internal static void PoseSize(CanonicalFrame? reference, GhostLengths lengths, double groundShiftU, double headShiftXM, double headShiftYM, double cameraYawRad, out double widthM, out double heightM)
        {
            widthM = 0;
            heightM = 0;
            if (reference == null)
            {
                return;
            }

            var rf = reference;
            var l = lengths;
            var j = Solve(rf, l, -groundShiftU, headShiftXM, headShiftYM);

            // радиусы конусов в суставах — те же, что в ReferenceBounds и Capsule (S43)
            var rHip = 0.17 * l.Thigh;
            var rKnee = 0.5 * ((0.17 * l.Thigh) + (0.12 * l.Shin));
            var rAnkle = 0.12 * l.Shin;
            var rSh = 0.17 * l.UpperArm;
            var rElbow = 0.5 * ((0.17 * l.UpperArm) + (0.14 * l.LowerArm));
            var rWrist = 0.14 * l.LowerArm;

            // экранная горизонталь камеры сцены в мире (как линия пола, S40)
            var th = cameraYawRad + StageFrontOffsetRad;
            var hx = Math.Cos(th);
            var hz = -Math.Sin(th);

            var maxTop = double.NegativeInfinity;
            var minW = double.PositiveInfinity;
            var maxW = double.NegativeInfinity;
            void Take(GhostVec p, double r)
            {
                maxTop = Math.Max(maxTop, p.Y + r);
                var wv = (p.X * hx) + (p.Z * hz);
                minW = Math.Min(minW, wv - r);
                maxW = Math.Max(maxW, wv + r);
            }

            Take(j.HipL, rHip);
            Take(j.HipR, rHip);
            Take(j.KneeL, rKnee);
            Take(j.KneeR, rKnee);
            Take(j.AnkleL, rAnkle);
            Take(j.AnkleR, rAnkle);
            Take(j.ShL, rSh);
            Take(j.ShR, rSh);
            Take(j.ElbowL, rElbow);
            Take(j.ElbowR, rElbow);
            Take(j.WristL, rWrist);
            Take(j.WristR, rWrist);

            // голова: центр с куполом бейсболки (вертикальный радиус купола, как в ReferenceBounds)
            Take(j.HeadC, l.HeadR * 1.15 * 1.06);

            // козырёк: те же точки, что в ReferenceBounds (радиус 0)
            var tilt = 22 * Math.PI / 180;
            var fv = (j.FwdH * Math.Cos(tilt)) - (new GhostVec(0, 1, 0) * Math.Sin(tilt));
            var brimBaseL = j.HeadC - (j.LeftH * (0.85 * l.HeadR)) + (new GhostVec(0, 1, 0) * (0.2 * l.HeadR));
            var brimBaseR = j.HeadC + (j.LeftH * (0.85 * l.HeadR)) + (new GhostVec(0, 1, 0) * (0.2 * l.HeadR));
            var brimTipL = brimBaseL + (fv * (CapBrimForwardFrac * l.HeadR)) + (j.LeftH * (0.55 * l.HeadR));
            var brimTipR = brimBaseR + (fv * (CapBrimForwardFrac * l.HeadR)) - (j.LeftH * (0.55 * l.HeadR));
            Take(brimBaseL, 0);
            Take(brimBaseR, 0);
            Take(brimTipL, 0);
            Take(brimTipR, 0);

            heightM = maxTop - 0; // от пола сцены (y = 0)
            if (heightM < 0.3)
            {
                heightM = l.HeightM;
            }

            widthM = maxW - minW;
            if (widthM < 0.05)
            {
                widthM = 0.05;
            }
        }

        /// <summary>
        /// Насколько стопы прямой кинематики эталона висят над полом (S32), доли длины ноги: для каждого кадра трека
        /// берётся низ нижней стопы (лодыжка минус радиус капсулы голени 0.12 * Shin) при единичной длине ноги,
        /// результат — 10-й перцентиль по треку (самые нижние кадры: танцор стоит на полу). Отрицательное значение
        /// означает, что стопы уходят под пол. 0, если в треке нет кадров с валидными ногами.
        /// </summary>
        internal static double ComputeGroundShift(CanonicalTrack track)
        {
            if (track == null)
            {
                return 0;
            }

            var unit = GhostLengths.FromLeg(1.0);
            var lows = new List<double>();
            foreach (var f in track.Frames)
            {
                var legL = f.BoneValid[4] && f.BoneValid[6];
                var legR = f.BoneValid[5] && f.BoneValid[7];
                if (!legL && !legR)
                {
                    continue;
                }

                var j = Solve(f, unit, 0.0);
                var low = legL && legR ? Math.Min(j.AnkleL.Y, j.AnkleR.Y) : legL ? j.AnkleL.Y : j.AnkleR.Y;
                lows.Add(low - (0.12 * unit.Shin));
            }

            if (lows.Count == 0)
            {
                return 0;
            }

            lows.Sort();
            return lows[(int)Math.Floor(0.10 * (lows.Count - 1))];
        }
    }
}
