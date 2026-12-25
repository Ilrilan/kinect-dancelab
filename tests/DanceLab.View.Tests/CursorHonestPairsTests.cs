using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Честные пары CursorHonestPairs (T111f8sd3): флаги пар по кадрам — сброс на первом
    /// кадре наведения, при потере руки, смене руки, разрыве по времени и курсоре за краем.
    /// Окно не запускается.
    /// </summary>
    public class CursorHonestPairsTests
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

        private static CursorFrameSample Frame(
            double sec, PointingHand hand, double azDeg, double u, double v)
        {
            if (hand == PointingHand.None)
            {
                return new CursorFrameSample(sec, hand, false, default, default, default, default, double.NaN, double.NaN);
            }

            return new CursorFrameSample(sec, hand, true,
                Origin, Origin + (Dir(azDeg, 10.0) * ArmM),
                Origin, Origin + (Dir(azDeg, 10.0) * ArmM), u, v);
        }

        private static List<CursorFrameSample> Row(int count, double azDeg)
        {
            var frames = new List<CursorFrameSample>();
            for (var i = 0; i < count; i++)
            {
                frames.Add(Frame(i * DtSec, PointingHand.Right, azDeg, 0.5, 0.5));
            }

            return frames;
        }

        private static void AssertFlags(bool[] honest, params bool[] expected)
        {
            Assert.Equal(expected.Length, honest.Length);
            for (var i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i], honest[i]);
            }
        }

        [Fact]
        public void ContinuousRow_PairsExceptRunStart()
        {
            // Пять кадров подряд: пары (1,2), (2,3), (3,4) честные; пара (0,1) —
            // с первым кадром наведения, не честная
            AssertFlags(CursorHonestPairs.Mark(Row(5, 100.0)), false, false, true, true, true);

            // Два кадра: единственная пара — с первым кадром наведения
            AssertFlags(CursorHonestPairs.Mark(Row(2, 100.0)), false, false);
        }

        [Fact]
        public void HandChange_ResetsFilters()
        {
            var frames = new List<CursorFrameSample>
            {
                Frame(0.0, PointingHand.Right, 100.0, 0.5, 0.5),
                Frame(DtSec, PointingHand.Right, 100.0, 0.5, 0.5),
                Frame(2 * DtSec, PointingHand.Left, 100.0, 0.5, 0.5),
                Frame(3 * DtSec, PointingHand.Left, 100.0, 0.5, 0.5),
            };

            AssertFlags(CursorHonestPairs.Mark(frames), false, false, false, false);
        }

        [Fact]
        public void TimeGap_BreaksPair()
        {
            var frames = new List<CursorFrameSample>
            {
                Frame(0.0, PointingHand.Right, 100.0, 0.5, 0.5),
                Frame(DtSec, PointingHand.Right, 100.0, 0.5, 0.5),
                Frame(DtSec + 0.2, PointingHand.Right, 100.0, 0.5, 0.5),
            };

            AssertFlags(CursorHonestPairs.Mark(frames), false, false, false);
        }

        [Fact]
        public void OffscreenCursor_BreaksPairsWithThatFrame()
        {
            var off = Row(5, 100.0);
            off[2] = Frame(2 * DtSec, PointingHand.Right, 100.0, 1.05, 0.5);
            AssertFlags(CursorHonestPairs.Mark(off), false, false, false, false, true);
        }

        [Fact]
        public void EmptyRow_EmptyFlags()
        {
            Assert.Empty(CursorHonestPairs.Mark(new List<CursorFrameSample>()));
        }
    }
}
