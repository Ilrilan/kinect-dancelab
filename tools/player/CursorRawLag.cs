using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Отставание выданного направления от сырого луча (T111f8sd3, дробление
    /// CursorMetrics.cs по правилу размеров файлов, правило T110h6): угол между выданным
    /// лучом и сырым лучом кадра, только по соседним кадрам направленной руки одной руки
    /// (Directed у обоих, рука не менялась и не None, разрыв не больше
    /// CursorMetrics.PairMaxGapSec), где скорость сырого луча от кадра к кадру больше
    /// CursorMetrics.RawLagSpeedDegPerSec; кадры удержания после опускания руки не входят.</summary>
    internal static class CursorRawLag
    {
        /// <summary>90-й процентиль отставания выданного луча от сырого, градусы; пар нет — 0.</summary>
        internal static double P90Deg(IReadOnlyList<CursorFrameSample> frames)
        {
            var count = frames.Count;
            var lags = new List<double>();
            for (var i = 1; i < count; i++)
            {
                var prev = frames[i - 1];
                var cur = frames[i];
                if (!prev.Directed || !cur.Directed || prev.Hand != cur.Hand
                    || prev.Hand == PointingHand.None)
                {
                    continue; // рука не направлена (в том числе кадры удержания) или сменилась
                }

                var gap = cur.Sec - prev.Sec;
                if (gap <= 0.0 || gap > CursorMetrics.PairMaxGapSec)
                {
                    continue; // разрыв по времени
                }

                var rawAzPrev = CursorRayGeometry.AzimuthDeg(prev.RawOrigin, prev.RawTip);
                var rawAzCur = CursorRayGeometry.AzimuthDeg(cur.RawOrigin, cur.RawTip);
                var rawElPrev = CursorRayGeometry.ElevationDeg(prev.RawOrigin, prev.RawTip);
                var rawElCur = CursorRayGeometry.ElevationDeg(cur.RawOrigin, cur.RawTip);
                if (double.IsNaN(rawAzPrev) || double.IsNaN(rawAzCur)
                    || double.IsNaN(rawElPrev) || double.IsNaN(rawElCur))
                {
                    continue; // сырой луч нулевой
                }

                var dAz = CursorRayGeometry.WrapDegrees(rawAzCur - rawAzPrev);
                var rawSpeed = Math.Sqrt((dAz * dAz) + ((rawElCur - rawElPrev) * (rawElCur - rawElPrev))) / gap;
                if (rawSpeed <= CursorMetrics.RawLagSpeedDegPerSec)
                {
                    continue;
                }

                var lag = CursorRayGeometry.AngleBetweenDeg(
                    cur.Origin, cur.Tip, cur.RawOrigin, cur.RawTip);
                if (!double.IsNaN(lag))
                {
                    lags.Add(lag);
                }
            }

            return CursorPercentile.Percentile(lags, 0.90);
        }
    }
}
