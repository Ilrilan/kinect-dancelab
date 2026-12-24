using System.Collections.Generic;

namespace DanceLab.Core.Reconstruction
{
    // Состояние одной конечности: выученные длины костей и память движения (прошлые положения,
    // направления, счётчики потери). Вынесено из PoseReconstructor.cs без изменений; константа
    // SampleWindow переехала вместе с единственным использованием в Learn (T111f8sa7).
    internal sealed class LimbState
    {
        private const int SampleWindow = 300;

        private readonly List<double> upper = new List<double>();
        private readonly List<double> lower = new List<double>();

        public LimbLengths? Lengths { get; set; }

        public bool Preset { get; set; }

        public V? LastPerp { get; set; }

        public V? LastForearmDir { get; set; }

        public V? LastRoot { get; set; }

        public V? LastMid { get; set; }

        public V? LastEnd { get; set; }

        public double LostBoth { get; set; }

        public double LostEnd { get; set; }

        public void ResetMotion()
        {
            LastPerp = null;
            LastForearmDir = null;
            LastRoot = null;
            LastMid = null;
            LastEnd = null;
            LostBoth = 0;
            LostEnd = 0;
        }

        public void Learn(V root, V mid, V end, int minSamples)
        {
            LastRoot = root;
            LastMid = mid;
            LastEnd = end;
            LastForearmDir = (end - mid).Normalized();
            var axis = end - root;
            var u = axis.Normalized();
            var off = (mid - root) - (u * V.Dot(mid - root, u));
            if (off.Length > 0.02)
            {
                LastPerp = off.Normalized();
            }

            if (Preset)
            {
                return;
            }

            upper.Add((mid - root).Length);
            lower.Add((end - mid).Length);
            if (upper.Count > SampleWindow)
            {
                upper.RemoveAt(0);
                lower.RemoveAt(0);
            }

            if (upper.Count >= minSamples)
            {
                Lengths = new LimbLengths(Median(upper), Median(lower));
            }
        }

        private static double Median(List<double> values)
        {
            var copy = new List<double>(values);
            copy.Sort();
            return copy[copy.Count / 2];
        }
    }
}
