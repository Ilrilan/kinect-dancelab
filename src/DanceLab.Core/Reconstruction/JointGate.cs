using System;
using System.Collections.Generic;
using DanceLab.Capture;

namespace DanceLab.Core.Reconstruction
{
    // Надёжность сырого сустава: потеря и вырожденные координаты (IsMissing), уверенность
    // (MeasuredConfidence), базовая проверка по признакам трекера (S4), проверка скорости и дрожания;
    // кратковременное состояние - история положений и последние измерения. Вынесено из
    // PoseReconstructor.cs без изменений; история, которую раньше обновляли Process и Reset,
    // теперь за методами Observe и Clear (T111f8sa7).
    internal sealed class JointGate
    {
        private readonly string trackerId;
        private readonly ReconstructionParameters p;
        private readonly Dictionary<string, (V P1, V P2, int N)> history = new Dictionary<string, (V, V, int)>();
        private readonly Dictionary<string, (V Pos, long TimeUs)> lastMeasured = new Dictionary<string, (V, long)>();

        internal JointGate(string trackerId, ReconstructionParameters parameters)
        {
            this.trackerId = trackerId;
            p = parameters;
        }

        /// <summary>Запомнить измеренное положение сустава в истории (вызывается для каждого измерённого сустава кадра).</summary>
        internal void Observe(RawJoint j)
        {
            history.TryGetValue(j.Name, out var h);
            history[j.Name] = (new V(j.X, j.Y, j.Z), h.N > 0 ? h.P1 : new V(j.X, j.Y, j.Z), Math.Min(h.N + 1, 3));
        }

        /// <summary>Сбросить историю положений и удержание.</summary>
        internal void Clear()
        {
            history.Clear();
            lastMeasured.Clear();
        }

        internal static bool IsMissing(RawJoint j) =>
            j.State == "not-tracked" || j.Conf == 0 || (Math.Abs(j.X) < 0.01 && Math.Abs(j.Y) < 0.01 && Math.Abs(j.Z) < 0.01);

        internal static double MeasuredConfidence(RawJoint j) => j.Conf.HasValue ? Math.Max(0, Math.Min(1, j.Conf.Value)) : 1.0;

        internal static V Pos(RawJoint j) => new V(j.X, j.Y, j.Z);

        /// <summary>Базовая надёжность по признакам трекера (S4): пометка Kinect, уверенность Nuitrack.</summary>
        internal bool BaseReliable(RawJoint j)
        {
            if (IsMissing(j))
            {
                return false;
            }

            if (trackerId == "nuitrack")
            {
                return !j.Conf.HasValue || j.Conf.Value >= p.LowConfidence;
            }

            return j.State != "inferred";
        }

        internal bool SpeedOk(RawJoint j, long timeUs)
        {
            if (!lastMeasured.TryGetValue(j.Name, out var last))
            {
                return true;
            }

            var elapsed = (timeUs - last.TimeUs) / 1e6;
            if (elapsed <= 0 || elapsed > 1.0)
            {
                return true;
            }

            return (Pos(j) - last.Pos).Length / elapsed <= p.MaxSpeedMps;
        }

        internal bool JitterOk(RawJoint j)
        {
            if (double.IsPositiveInfinity(p.JitterSecondDifferenceM) || !history.TryGetValue(j.Name, out var h) || h.N < 2)
            {
                return true;
            }

            var second = Pos(j) - (h.P1 * 2.0) + h.P2;
            return second.Length <= p.JitterSecondDifferenceM;
        }

        internal void MarkMeasured(RawJoint j, long timeUs) => lastMeasured[j.Name] = (Pos(j), timeUs);
    }
}
