using System;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Производные величины канонического кадра (T111f8sb5, вынесено из Canonicalizer):
    /// направление взгляда с разворотом по времени (S39) и оси взгляда, наклон торса
    /// вперёд/вбок и оси торса (S39), скрутка торса, наклон головы, перемещение корня
    /// в долях длины ноги (S9, S15).
    /// </summary>
    internal static class TorsoMeasures
    {
        /// <summary>Heading и оси взгляда (F — вперёд по взгляду, L — влево от взгляда).</summary>
        public static (double Heading, Vec3 ForwardDir, Vec3 LeftDir) HeadingFrame(TorsoAxes frame, HeadingUnwrapper? heading)
        {
            // направление взгляда (S39): сырой азимут горизонтальной проекции переда торса,
            // развёрнутый по времени через HeadingUnwrapper, если он задан; в развалившемся
            // кадре (upOk == false) unwrapper не подкармливается — держим прежнее направление
            double h;
            if (!frame.UpOk)
            {
                h = heading?.Current ?? 0.0;
            }
            else
            {
                var fh = new Vec3(frame.Forward.X, 0, frame.Forward.Z);
                var w = fh.Length; // forward единичный: надёжность 0..1
                var raw = w > 1e-9 ? Math.Atan2(fh.X, fh.Z) : (heading?.LastRaw ?? 0.0);
                h = heading != null ? heading.Update(raw, w) : raw;
            }

            var yAxis = new Vec3(0, 1, 0);
            var fDir = new Vec3(Math.Sin(h), 0, Math.Cos(h)); // F — вперёд по взгляду
            var lDir = Vec3.Cross(yAxis, fDir);               // L = Y × F — влево от взгляда
            return (h, fDir, lDir);
        }

        /// <summary>Наклон торса вперёд/вбок, оси торса (S39), скрутка и наклон головы.</summary>
        public static (double Lean, double Roll, double[]? Basis, double Turn, double HeadTilt) Compute(TorsoAxes frame, ReconstructedJoint?[] limbs, ReconstructedJoint? neck, ReconstructedJoint? head, Vec3 forwardDir, Vec3 leftDir)
        {
            var yAxis = new Vec3(0, 1, 0);

            // наклон торса от вертикали, вперёд — плюс (canonical_export.py:150-151);
            // боковой наклон roll = atan2(−up·L, up·U1), U1 = Y·cos(lean) + F·sin(lean) (S39);
            // оси торса basis — построчно left, up, fwd в координатах (L, Y, F) (S39)
            var lean = 0.0;
            var roll = 0.0;
            double[]? basis = null;
            if (frame.UpOk)
            {
                lean = Math.Atan2(Vec3.Dot(frame.Up, forwardDir), Vec3.Dot(frame.Up, yAxis));
                var u1 = (yAxis * Math.Cos(lean)) + (forwardDir * Math.Sin(lean));
                roll = Math.Atan2(-Vec3.Dot(frame.Up, leftDir), Vec3.Dot(frame.Up, u1));
                basis = new[]
                {
                    Vec3.Dot(frame.Side, leftDir), Vec3.Dot(frame.Side, yAxis), Vec3.Dot(frame.Side, forwardDir),
                    Vec3.Dot(frame.Up, leftDir), Vec3.Dot(frame.Up, yAxis), Vec3.Dot(frame.Up, forwardDir),
                    Vec3.Dot(frame.Forward, leftDir), Vec3.Dot(frame.Forward, yAxis), Vec3.Dot(frame.Forward, forwardDir),
                };
            }

            // скрутка торса: линия плеч относительно бёдерно-заданной системы (canonical_export.py:143-146)
            var turn = 0.0;
            if (frame.UpOk && CanonicalJoints.Usable(limbs[CanonicalJoints.ShoulderL]) && CanonicalJoints.Usable(limbs[CanonicalJoints.ShoulderR]))
            {
                var sl = TorsoAxes.Orthogonalized(CanonicalJoints.P(limbs[CanonicalJoints.ShoulderL]!) - CanonicalJoints.P(limbs[CanonicalJoints.ShoulderR]!), frame.Up);
                turn = Math.Atan2(Vec3.Dot(sl, frame.Forward), Vec3.Dot(sl, frame.Side));
            }

            var headTilt = 0.0;
            if (frame.UpOk && CanonicalJoints.Usable(neck) && CanonicalJoints.Usable(head))
            {
                var headDir = CanonicalJoints.P(head!) - CanonicalJoints.P(neck!);
                if (headDir.Length > 1e-9)
                {
                    headTilt = Vec3.Angle(headDir, frame.Up);
                }
            }

            return (lean, roll, basis, turn, headTilt);
        }

        /// <summary>Перемещение корня в долях длины ноги (S9); высота над полом сцены (S15).</summary>
        public static (double RootForward, double RootSide, double RootHeight) RootDeltas(TorsoAxes frame, Vec3 forwardDir, Vec3 leftDir, double legLength, double floorYm)
        {
            double rootForward = 0, rootSide = 0, rootHeight = 0;
            if (frame.RootOk)
            {
                rootForward = Vec3.Dot(frame.RootPos, forwardDir) / legLength;
                rootSide = Vec3.Dot(frame.RootPos, leftDir) / legLength;
                rootHeight = (frame.RootPos.Y - floorYm) / legLength; // S15: над полом сцены, не над нулём сенсора
            }

            return (rootForward, rootSide, rootHeight);
        }
    }
}
