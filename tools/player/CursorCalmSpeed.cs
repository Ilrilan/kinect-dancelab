using System;
using System.Collections.Generic;

namespace DanceLab.Player
{
    /// <summary>Скорость центрированного среднего азимута выданного луча на кадре
    /// (T111f8sd3, дробление CursorMetrics.cs по правилу размеров файлов): прежнее
    /// правило разметки покоя и движения (T111c) — среднее азимутов половины окна после
    /// кадра против половины до кадра; ширина окна CursorMetrics.MeanWindowHalfSec.</summary>
    internal static class CursorCalmSpeed
    {
        /// <summary>Скорость центрированного среднего азимута на каждом кадре, град/с: среднее
        /// азимутов половины окна после кадра против половины до кадра. В одной из половин кадров
        /// с азимутом нет — NaN (прежнее правило разметки, T111c).</summary>
        internal static double[] MeanSpeedsDegPerSec(double[] azimuthDeg, IReadOnlyList<CursorFrameSample> frames)
        {
            var result = new double[frames.Count];
            for (var i = 0; i < frames.Count; i++)
            {
                var t = frames[i].Sec;
                var before = CenteredMeanAzimuthDeg(azimuthDeg, frames, t - CursorMetrics.MeanWindowHalfSec, t, azimuthDeg[i]);
                var after = CenteredMeanAzimuthDeg(azimuthDeg, frames, t, t + CursorMetrics.MeanWindowHalfSec, azimuthDeg[i]);
                result[i] = double.IsNaN(before) || double.IsNaN(after)
                    ? double.NaN
                    : Math.Abs(after - before) / CursorMetrics.MeanWindowHalfSec;
            }

            return result;
        }

        /// <summary>Центрированное среднее азимутов кадров окна [fromSec, toSec]: углы разворачиваются
        /// вокруг refAzDeg, чтобы 179 и −179 не дали 0. Кадров с азимутом в окне нет — NaN.</summary>
        private static double CenteredMeanAzimuthDeg(
            double[] azimuthDeg, IReadOnlyList<CursorFrameSample> frames, double fromSec, double toSec, double refAzDeg)
        {
            var sum = 0.0;
            var count = 0;
            for (var i = 0; i < frames.Count; i++)
            {
                if (double.IsNaN(azimuthDeg[i]) || frames[i].Sec < fromSec || frames[i].Sec > toSec)
                {
                    continue;
                }

                sum += CursorRayGeometry.WrapDegrees(azimuthDeg[i] - refAzDeg);
                count++;
            }

            return count == 0 ? double.NaN : refAzDeg + (sum / count);
        }
    }
}
