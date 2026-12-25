using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Отставание от сырого луча CursorRawLag (T111f8sd3): пары направленной руки со
    /// скоростью сырого луча больше 20 град/с; кадры удержания, медленный сырой луч
    /// и смена руки не входят. Окно не запускается.
    /// </summary>
    public class CursorRawLagTests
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

        /// <summary>Кадр направленной руки: выданный и сырой луч по азимуту/углу (градусы).</summary>
        private static CursorFrameSample Frame(
            double sec, PointingHand hand, double azDeg, double elDeg, double rawAzDeg, double rawElDeg)
        {
            return new CursorFrameSample(sec, hand, true,
                Origin, Origin + (Dir(azDeg, elDeg) * ArmM),
                Origin, Origin + (Dir(rawAzDeg, rawElDeg) * ArmM), 0.5, 0.5);
        }

        /// <summary>Кадр удержания (Directed ложь): выданный луч стоит, сырой луч задан.</summary>
        private static CursorFrameSample HoldFrame(
            double sec, PointingHand hand, double issuedAzDeg, double rawAzDeg, double rawElDeg)
        {
            return new CursorFrameSample(sec, hand, false,
                Origin, Origin + (Dir(issuedAzDeg, 10.0) * ArmM),
                Origin, Origin + (Dir(rawAzDeg, rawElDeg) * ArmM), 0.5, 0.5);
        }

        [Fact]
        public void FastRawTurn_LagEqualsIssuedBehind()
        {
            // Поворот сырого луча 30 град/с (больше 20), выданный ровно на 2 градуса
            // позади, угол места 0 у обоих: отставание каждой пары — 2 градуса
            var frames = new List<CursorFrameSample>();
            for (var i = 0; i < 30; i++)
            {
                var rawAz = 100.0 + (30.0 * i * DtSec);
                frames.Add(Frame(i * DtSec, PointingHand.Right, rawAz - 2.0, 0.0, rawAz, 0.0));
            }

            Assert.Equal(2.0, CursorRawLag.P90Deg(frames), 3);
        }

        [Fact]
        public void HoldFrames_Excluded()
        {
            // 12 кадров удержания после ряда наведения: сырой луч уходит по углу места
            // на 2 градуса за кадр (60 град/с), но Directed ложь — пары не входят
            var frames = new List<CursorFrameSample>();
            for (var i = 0; i < 12; i++)
            {
                frames.Add(HoldFrame(i * DtSec, PointingHand.Right, 100.0, 100.0, 10.0 - (2.0 * (i + 1))));
            }

            Assert.Equal(0.0, CursorRawLag.P90Deg(frames), 3);
        }

        [Fact]
        public void SlowRaw_Excluded()
        {
            // Сырой луч 10 град/с — меньше порога 20 град/с: пар нет, отставание 0
            var frames = new List<CursorFrameSample>();
            for (var i = 0; i < 30; i++)
            {
                var az = 100.0 + (10.0 * i * DtSec);
                frames.Add(Frame(i * DtSec, PointingHand.Right, az, 0.0, az, 0.0));
            }

            Assert.Equal(0.0, CursorRawLag.P90Deg(frames), 3);
        }

        [Fact]
        public void HandChange_Excluded()
        {
            // Руки чередуются каждый кадр: соседних кадров одной руки нет — пары не входят
            var frames = new List<CursorFrameSample>();
            for (var i = 0; i < 30; i++)
            {
                var hand = i % 2 == 0 ? PointingHand.Right : PointingHand.Left;
                var rawAz = 100.0 + (30.0 * i * DtSec);
                frames.Add(Frame(i * DtSec, hand, rawAz - 2.0, 0.0, rawAz, 0.0));
            }

            Assert.Equal(0.0, CursorRawLag.P90Deg(frames), 3);
        }

        [Fact]
        public void EmptyRow_Zero()
        {
            Assert.Equal(0.0, CursorRawLag.P90Deg(new List<CursorFrameSample>()), 3);
        }
    }
}
