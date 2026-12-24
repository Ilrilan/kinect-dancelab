using System.Collections.Generic;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Линейная интерполяция кадров эталона на произвольный момент: бинарный поиск пары соседних
    /// кадров, копирование кадра со сменой времени и смешивание двух кадров (направления костей
    /// с перенормировкой, углы и корень линейно, оси торса S39). Вне диапазона — зажим на крайний
    /// кадр. Вынесено из CanonicalTrack.cs (T111f8sb4); CanonicalTrack.Sample делегирует сюда,
    /// поведение прежнее.
    /// </summary>
    internal static class CanonicalFrameSampler
    {
        internal static CanonicalFrame Sample(IReadOnlyList<CanonicalFrame> frames, double tSec)
        {
            if (frames.Count == 1 || tSec <= frames[0].TSec)
            {
                return Copy(frames[0], tSec);
            }

            if (tSec >= frames[frames.Count - 1].TSec)
            {
                return Copy(frames[frames.Count - 1], tSec);
            }

            var lo = 0;
            var hi = frames.Count - 1;
            while (hi - lo > 1)
            {
                var mid = (lo + hi) / 2;
                if (frames[mid].TSec <= tSec)
                {
                    lo = mid;
                }
                else
                {
                    hi = mid;
                }
            }

            var a = frames[lo];
            var b = frames[hi];
            var span = b.TSec - a.TSec;
            var alpha = span > 0 ? (tSec - a.TSec) / span : 0;
            return Lerp(a, b, alpha, tSec);
        }

        private static CanonicalFrame Copy(CanonicalFrame f, double tSec) =>
            new CanonicalFrame(tSec, f.Bones, f.BoneValid, f.TorsoLeanRad, f.TorsoTurnRad, f.HeadTiltRad, f.RootForward, f.RootSide, f.RootHeight, f.HeadingRad, f.TorsoRollRad, f.TorsoBasis);

        private static CanonicalFrame Lerp(CanonicalFrame a, CanonicalFrame b, double alpha, double tSec)
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                valid[i] = a.BoneValid[i] && b.BoneValid[i];
                if (!valid[i])
                {
                    continue;
                }

                var x = a.Bones[i * 3] + ((b.Bones[i * 3] - a.Bones[i * 3]) * alpha);
                var y = a.Bones[(i * 3) + 1] + ((b.Bones[(i * 3) + 1] - a.Bones[(i * 3) + 1]) * alpha);
                var z = a.Bones[(i * 3) + 2] + ((b.Bones[(i * 3) + 2] - a.Bones[(i * 3) + 2]) * alpha);
                var v = new Vec3(x, y, z);
                if (v.Length > 1e-9)
                {
                    var n = v.Normalized();
                    bones[i * 3] = n.X;
                    bones[(i * 3) + 1] = n.Y;
                    bones[(i * 3) + 2] = n.Z;
                }
                else
                {
                    valid[i] = false;
                }
            }

            double L(double x, double y) => x + ((y - x) * alpha);

            // Оси торса (S39): у обоих кадров — покомпонентная линейная интерполяция,
            // только у одного — берётся имеющийся, ни у одного — null.
            double[]? basis = null;
            if (a.TorsoBasis != null && b.TorsoBasis != null)
            {
                basis = new double[9];
                for (var i = 0; i < 9; i++)
                {
                    basis[i] = L(a.TorsoBasis[i], b.TorsoBasis[i]);
                }
            }
            else if (a.TorsoBasis != null)
            {
                basis = a.TorsoBasis;
            }
            else if (b.TorsoBasis != null)
            {
                basis = b.TorsoBasis;
            }

            return new CanonicalFrame(
                tSec,
                bones,
                valid,
                L(a.TorsoLeanRad, b.TorsoLeanRad),
                L(a.TorsoTurnRad, b.TorsoTurnRad),
                L(a.HeadTiltRad, b.HeadTiltRad),
                L(a.RootForward, b.RootForward),
                L(a.RootSide, b.RootSide),
                L(a.RootHeight, b.RootHeight),
                L(a.HeadingRad, b.HeadingRad),
                L(a.TorsoRollRad, b.TorsoRollRad),
                basis);
        }
    }
}
