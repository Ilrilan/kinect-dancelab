using System;
using System.Collections.Generic;
using DanceLab.Capture;

namespace DanceLab.Core.Reconstruction
{
    /// <summary>
    /// Достройка потерянных и ненадёжных суставов рук и ног (specs/core/pose-reconstruction.md). Причинная обработка: состояние на одного человека, кадры подаются по порядку времени.
    /// Надёжные суставы возвращаются без изменений, потерянный локоть или колено находится по длинам костей, потерянная кисть или лодыжка продолжается по последнему направлению.
    /// Публичная поверхность прежняя; составные части вынесены без изменения поведения: V (векторная математика),
    /// LimbState (состояние конечности и длины костей), JointGate (надёжность сырого сустава),
    /// ElbowSolver (геометрия локтя), LimbRebuilder (достройка конечности) (T111f8sa7).
    /// </summary>
    public sealed class PoseReconstructor
    {
        private const double DefaultDt = 1.0 / 30.0;

        private readonly string trackerId;
        private readonly ReconstructionParameters p;
        private readonly JointGate gate;
        private readonly LimbRebuilder rebuilder;
        private readonly Dictionary<string, LimbState> limbs = new Dictionary<string, LimbState>();
        private long prevTimeUs = long.MinValue;

        public PoseReconstructor(string trackerId, ReconstructionParameters? parameters = null)
        {
            this.trackerId = trackerId;
            p = parameters ?? (trackerId == "nuitrack" ? ReconstructionParameters.ForNuitrack() : ReconstructionParameters.ForKinect());
            gate = new JointGate(trackerId, p);
            rebuilder = new LimbRebuilder(p, gate);
            foreach (var l in LimbNames.All)
            {
                limbs[l] = new LimbState();
            }
        }

        /// <summary>Выученные или заданные длины костей: ключи ArmLeft, ArmRight, LegLeft, LegRight.</summary>
        public IReadOnlyDictionary<string, LimbLengths> BoneLengths
        {
            get
            {
                var d = new Dictionary<string, LimbLengths>();
                foreach (var kv in limbs)
                {
                    if (kv.Value.Lengths.HasValue)
                    {
                        d[kv.Key] = kv.Value.Lengths.Value;
                    }
                }

                return d;
            }
        }

        /// <summary>Задать длины костей конечности из профиля (дальше они не пересчитываются).</summary>
        public void SetBoneLengths(string limb, double upper, double lower)
        {
            if (!limbs.TryGetValue(limb, out var s))
            {
                throw new ArgumentException("Неизвестная конечность: " + limb, nameof(limb));
            }

            s.Lengths = new LimbLengths(upper, lower);
            s.Preset = true;
        }

        /// <summary>Сбросить историю положений и удержание, длины костей сохраняются.</summary>
        public void Reset()
        {
            gate.Clear();
            prevTimeUs = long.MinValue;
            foreach (var s in limbs.Values)
            {
                s.ResetMotion();
            }
        }

        public ReconstructedPose Process(SkeletonFrame frame)
        {
            if (frame.Users.Count == 0)
            {
                Reset();
                return new ReconstructedPose(frame.DeviceTimeUs, new List<ReconstructedJoint>());
            }

            var user = frame.Users[0];
            var dt = prevTimeUs == long.MinValue ? 0 : (frame.DeviceTimeUs - prevTimeUs) / 1e6;
            if (dt <= 0 || dt > 0.5)
            {
                dt = 0;
            }

            var step = dt > 0 ? dt : DefaultDt;
            var raw = new Dictionary<string, RawJoint>();
            foreach (var j in user.Joints)
            {
                raw[j.Name] = j;
            }

            var output = new Dictionary<string, ReconstructedJoint>();
            var limbJoints = new HashSet<string>();
            foreach (var limbName in LimbNames.All)
            {
                var (rootName, midName, endName) = LimbNames.Joints(trackerId, limbName);
                limbJoints.Add(rootName);
                limbJoints.Add(midName);
                limbJoints.Add(endName);
                if (raw.TryGetValue(rootName, out var rootRaw) && raw.TryGetValue(midName, out var midRaw) && raw.TryGetValue(endName, out var endRaw))
                {
                    rebuilder.ProcessLimb(limbs[limbName], frame.DeviceTimeUs, step, rootRaw, midRaw, endRaw, output);
                }
            }

            var joints = new List<ReconstructedJoint>(user.Joints.Count);
            foreach (var j in user.Joints)
            {
                if (output.TryGetValue(j.Name, out var done))
                {
                    joints.Add(done);
                }
                else if (!JointGate.IsMissing(j))
                {
                    joints.Add(new ReconstructedJoint(j.Name, j.X, j.Y, j.Z, JointOrigin.Measured, JointGate.MeasuredConfidence(j)));
                }
                else
                {
                    joints.Add(new ReconstructedJoint(j.Name, j.X, j.Y, j.Z, JointOrigin.Invalid, 0));
                }

                if (!JointGate.IsMissing(j))
                {
                    gate.Observe(j);
                }
            }

            prevTimeUs = frame.DeviceTimeUs;
            return new ReconstructedPose(frame.DeviceTimeUs, joints);
        }
    }
}
