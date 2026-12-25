using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Скорость центрированного среднего азимута CursorCalmSpeed (T111f8sd3): покой даёт
    /// нулевую скорость, равномерный поворот — скорость поворота, кадр без азимута в окне —
    /// NaN. Окно не запускается.
    /// </summary>
    public class CursorCalmSpeedTests
    {
        private const double DtSec = 1.0 / 30.0;
        private const double ArmM = 0.6;
        private static readonly Vec3 Origin = new Vec3(0.0, 1.5, 0.0);

        private static Vec3 Dir(double azDeg, double elDeg)
        {
            var az = azDeg * Math.PI / 180.0;
            var el = elDeg * Math.PI / 180.0;
            return new Vec3(Math.Cos(el) * Math.Sin(az), Math.Sin(el), -Math.Cos(el) * Math.Cos(az));
        }

        private static CursorFrameSample Frame(double sec, double azDeg)
        {
            return new CursorFrameSample(sec, PointingHand.Right, true,
                Origin, Origin + (Dir(azDeg, 10.0) * ArmM),
                Origin, Origin + (Dir(azDeg, 10.0) * ArmM), 0.5, 0.5);
        }

        private static CursorFrameSample NoHandFrame(double sec)
        {
            return new CursorFrameSample(sec, PointingHand.None, false,
                default, default, default, default, double.NaN, double.NaN);
        }

        private static double[] Azimuths(List<CursorFrameSample> frames)
        {
            var az = new double[frames.Count];
            for (var i = 0; i < frames.Count; i++)
            {
                az[i] = CursorRayGeometry.AzimuthDeg(frames[i].Origin, frames[i].Tip);
            }

            return az;
        }

        [Fact]
        public void ConstantRow_AllSpeedsZero()
        {
            var frames = new List<CursorFrameSample>();
            for (var i = 0; i < 7; i++)
            {
                frames.Add(Frame(i * DtSec, 100.0));
            }

            var speeds = CursorCalmSpeed.MeanSpeedsDegPerSec(Azimuths(frames), frames);
            Assert.Equal(7, speeds.Length);
            for (var i = 0; i < speeds.Length; i++)
            {
                Assert.Equal(0.0, speeds[i], 10);
            }
        }

        [Fact]
        public void LinearTurn_InteriorSpeedEqualsRate()
        {
            // Ряд 61 кадра с азимутом 100 + 30*t град/с: у среднего кадра (30) окно
            // ±0,5 секунды заполнено целиком, скорость центрированного среднего — 30 град/с
            var frames = new List<CursorFrameSample>();
            for (var i = 0; i < 61; i++)
            {
                frames.Add(Frame(i * DtSec, 100.0 + (30.0 * i * DtSec)));
            }

            var speeds = CursorCalmSpeed.MeanSpeedsDegPerSec(Azimuths(frames), frames);
            Assert.Equal(30.0, speeds[30], 6);
        }

        [Fact]
        public void IsolatedNoHandFrame_SpeedNaN()
        {
            // Кадр без руки в 0,8 с: в его окно ±0,5 секунды азимутов нет
            // (соседние кадры наведения на 0,0 и 1,6 с) — скорость NaN
            var frames = new List<CursorFrameSample>
            {
                Frame(0.0, 100.0),
                NoHandFrame(0.8),
                Frame(1.6, 100.0),
            };

            var speeds = CursorCalmSpeed.MeanSpeedsDegPerSec(Azimuths(frames), frames);
            Assert.True(double.IsNaN(speeds[1]), "speeds[1]=" + speeds[1].ToString(
                System.Globalization.CultureInfo.InvariantCulture));
        }
    }
}
