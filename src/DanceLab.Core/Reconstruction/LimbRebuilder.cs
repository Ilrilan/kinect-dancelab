using System;
using System.Collections.Generic;
using DanceLab.Capture;

namespace DanceLab.Core.Reconstruction
{
    // Достройка суставов одной конечности по частям тела: решение измерен / достроен / удержан /
    // потерян для опоры, середины (локоть, колено) и конца (кисть, лодыжка). Вынесено из
    // PoseReconstructor.cs (метод ProcessLimb и его помощники Measured и Invalid, перенесены
    // слово в слово, новый метод не создаётся); проверки надёжности идут через JointGate,
    // геометрия локтя через ElbowSolver, p.MaxFlexionDeg передаётся параметром (T111f8sa7).
    internal sealed class LimbRebuilder
    {
        private readonly ReconstructionParameters p;
        private readonly JointGate gate;

        internal LimbRebuilder(ReconstructionParameters parameters, JointGate gate)
        {
            p = parameters;
            this.gate = gate;
        }

        internal void ProcessLimb(LimbState s, long timeUs, double step, RawJoint rootRaw, RawJoint midRaw, RawJoint endRaw, Dictionary<string, ReconstructedJoint> output)
        {
            var rootOk = !JointGate.IsMissing(rootRaw);
            if (!rootOk)
            {
                s.ResetMotion();
                output[rootRaw.Name] = Invalid(rootRaw);
                output[midRaw.Name] = Invalid(midRaw);
                output[endRaw.Name] = Invalid(endRaw);
                return;
            }

            var root = JointGate.Pos(rootRaw);
            var endBase = gate.BaseReliable(endRaw) && gate.SpeedOk(endRaw, timeUs);
            var midOk = gate.BaseReliable(midRaw) && gate.SpeedOk(midRaw, timeUs) && gate.JitterOk(midRaw);
            if (midOk && s.Lengths.HasValue && !double.IsPositiveInfinity(p.BoneDeviationM))
            {
                var l = s.Lengths.Value;
                var upperDev = Math.Abs((JointGate.Pos(midRaw) - root).Length - l.Upper);
                var lowerDev = endBase ? Math.Abs((JointGate.Pos(endRaw) - JointGate.Pos(midRaw)).Length - l.Lower) : 0;
                if (upperDev > p.BoneDeviationM || lowerDev > p.BoneDeviationM)
                {
                    midOk = false;
                }
            }

            var endOk = endBase;
            output[rootRaw.Name] = new ReconstructedJoint(rootRaw.Name, rootRaw.X, rootRaw.Y, rootRaw.Z, JointOrigin.Measured, JointGate.MeasuredConfidence(rootRaw));

            if (midOk && endOk)
            {
                output[midRaw.Name] = Measured(midRaw);
                output[endRaw.Name] = Measured(endRaw);
                s.Learn(root, JointGate.Pos(midRaw), JointGate.Pos(endRaw), p.MinSamplesForBones);
                s.LostBoth = 0;
                s.LostEnd = 0;
                gate.MarkMeasured(midRaw, timeUs);
                gate.MarkMeasured(endRaw, timeUs);
                gate.MarkMeasured(rootRaw, timeUs);
                return;
            }

            if (!midOk && endOk)
            {
                output[endRaw.Name] = Measured(endRaw);
                gate.MarkMeasured(endRaw, timeUs);
                s.LostEnd = 0;
                s.LostBoth = 0;
                if (!s.Lengths.HasValue)
                {
                    output[midRaw.Name] = Invalid(midRaw);
                    return;
                }

                var end = JointGate.Pos(endRaw);
                var mid = ElbowSolver.Solve(s, root, end, p.MaxFlexionDeg);
                output[midRaw.Name] = new ReconstructedJoint(midRaw.Name, mid.X, mid.Y, mid.Z, JointOrigin.Reconstructed, 0.5);
                s.LastForearmDir = (end - mid).Normalized();
                s.LastRoot = root;
                s.LastMid = mid;
                s.LastEnd = end;
                return;
            }

            if (midOk && !endOk)
            {
                output[midRaw.Name] = Measured(midRaw);
                gate.MarkMeasured(midRaw, timeUs);
                s.LostBoth = 0;
                if (s.Lengths.HasValue && s.LastForearmDir.HasValue && s.LostEnd <= p.HoldSeconds)
                {
                    var end = JointGate.Pos(midRaw) + (s.LastForearmDir.Value * s.Lengths.Value.Lower);
                    var conf = 0.4 * (1.0 - (s.LostEnd / Math.Max(p.HoldSeconds, 1e-9)));
                    output[endRaw.Name] = new ReconstructedJoint(endRaw.Name, end.X, end.Y, end.Z, JointOrigin.Extrapolated, Math.Max(0, conf));
                }
                else
                {
                    output[endRaw.Name] = Invalid(endRaw);
                }

                s.LostEnd += step;
                return;
            }

            // потеряны и локоть, и кисть: удержание относительно опоры
            s.LostEnd += step;
            if (s.LastRoot.HasValue && s.LastMid.HasValue && s.LastEnd.HasValue && s.LostBoth <= p.HoldSeconds)
            {
                var m = root + (s.LastMid.Value - s.LastRoot.Value);
                var e = root + (s.LastEnd.Value - s.LastRoot.Value);
                var conf = Math.Max(0, 0.4 * (1.0 - (s.LostBoth / Math.Max(p.HoldSeconds, 1e-9))));
                output[midRaw.Name] = new ReconstructedJoint(midRaw.Name, m.X, m.Y, m.Z, JointOrigin.Extrapolated, conf);
                output[endRaw.Name] = new ReconstructedJoint(endRaw.Name, e.X, e.Y, e.Z, JointOrigin.Extrapolated, conf);
            }
            else
            {
                output[midRaw.Name] = Invalid(midRaw);
                output[endRaw.Name] = Invalid(endRaw);
            }

            s.LostBoth += step;
        }

        private static ReconstructedJoint Measured(RawJoint j) => new ReconstructedJoint(j.Name, j.X, j.Y, j.Z, JointOrigin.Measured, JointGate.MeasuredConfidence(j));

        private static ReconstructedJoint Invalid(RawJoint j) => new ReconstructedJoint(j.Name, j.X, j.Y, j.Z, JointOrigin.Invalid, 0);
    }
}
