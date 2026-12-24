using System;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Спокойный луч указания (T110h, T110h3, T110h4): первый кадр наведения выдаёт сырой луч,
    /// удержание кадрами памяти не меняет выданный луч, остановка поднимает Still через
    /// StillHoldSec 0,3 с, потеря руки (DropHand) сбрасывает ступени успокоения, быстрый
    /// поворот выданный луч догоняет без перелёта. Тик 1/30 с, как в GestureTests.cs.
    /// </summary>
    public class CalmRayTrackerTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        private static CalmRayTracker Tracker() => new CalmRayTracker(
            GestureTracker.SmoothMinCutoffHz, GestureTracker.SmoothBeta, GestureTracker.SmoothDerivativeCutoffHz,
            GestureTracker.StillDeadbandDeg, GestureTracker.StillDeadbandM,
            GestureTracker.StillSpeedDegPerSec, GestureTracker.StillHoldSec, GestureTracker.StillMeanSec,
            GestureTracker.PullSpeedDegPerSec, GestureTracker.PullEnterSpeedDegPerSec,
            GestureTracker.PullExitSpeedDegPerSec, GestureTracker.PullExitHoldSec, GestureTracker.PullExitLagDeg);

        private static ReconstructedJoint Joint(string name, double x, double y, double z) =>
            new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1.0);

        private static readonly ReconstructedJoint ShoulderLeft = Joint("ShoulderLeft", -0.2, 1.2, 0.5);

        private static readonly ReconstructedJoint ShoulderRight = Joint("ShoulderRight", 0.2, 1.2, 0.5);

        private static readonly Vec3 RawOrigin = new Vec3(0.0, 1.5, 0.7);

        /// <summary>Кончик кисти: направление под азимутом azimuthDeg, над горизонтом 9,46 градуса, длина 0,608 м.</summary>
        private static Vec3 TipFor(double azimuthDeg)
        {
            var len = Math.Sqrt((0.1 * 0.1) + (0.6 * 0.6));
            var az = azimuthDeg * Math.PI / 180.0;
            return new Vec3(
                RawOrigin.X + (len * Math.Sin(az)),
                RawOrigin.Y + 0.1,
                RawOrigin.Z - (len * Math.Cos(az)));
        }

        private static void Feed(CalmRayTracker tracker, double tSec, Vec3 origin, Vec3 tip) =>
            tracker.Update(tSec, Step, PointingHand.Right, true, origin, tip, ShoulderLeft, ShoulderRight);

        /// <summary>Азимут выданного луча (кончик минус начало), градусы.</summary>
        private static double IssuedAzimuth(CalmRayTracker tracker)
        {
            var v = tracker.Tip - tracker.Origin;
            return Math.Atan2(v.X, -v.Z) * 180.0 / Math.PI;
        }

        [Fact]
        public void CalmRay_FirstFrame_PassesRawRay()
        {
            var tracker = Tracker();
            Feed(tracker, 0.0, RawOrigin, TipFor(0.0));

            Assert.Equal(RawOrigin, tracker.Origin);
            Assert.Equal(TipFor(0.0), tracker.Tip);
            Assert.False(tracker.Still);
            Assert.Equal(default, tracker.StillOrigin);
        }

        [Fact]
        public void CalmRay_StillAfterHold_WithAnchorPoint()
        {
            var tracker = Tracker();

            // 9 кадров неподвижной руки: 8/30 = 0,267 меньше StillHoldSec 0,3 — остановки нет.
            for (var i = 0; i <= 8; i++)
            {
                Feed(tracker, i * Step, RawOrigin, TipFor(0.0));
            }

            Assert.False(tracker.Still);

            // Кадр 9 (0,3 с): остановка, точка остановки — начало и луч сырого кадра.
            Feed(tracker, 9 * Step, RawOrigin, TipFor(0.0));
            Assert.True(tracker.Still);
            Assert.Equal(RawOrigin, tracker.StillOrigin);
            var anchorError = (tracker.StillTip - TipFor(0.0)).Length;
            Assert.True(anchorError < 1e-9);
        }

        [Fact]
        public void CalmRay_HoldFrames_LeaveIssuedRayUnchanged()
        {
            var tracker = Tracker();
            Feed(tracker, 0.0, RawOrigin, TipFor(0.0));
            Feed(tracker, Step, RawOrigin, TipFor(0.0));
            var origin = tracker.Origin;
            var tip = tracker.Tip;

            // Кадры памяти (рука ещё Hand, но не направлена): выданный луч стоит.
            for (var i = 2; i <= 4; i++)
            {
                tracker.Update(i * Step, Step, PointingHand.Right, false, RawOrigin, TipFor(0.0), ShoulderLeft, ShoulderRight);
                Assert.Equal(origin, tracker.Origin);
                Assert.Equal(tip, tracker.Tip);
            }
        }

        [Fact]
        public void CalmRay_DropHand_NextFrameIsFresh()
        {
            var tracker = Tracker();
            for (var i = 0; i <= 2; i++)
            {
                Feed(tracker, i * Step, RawOrigin, TipFor(0.0));
            }

            tracker.DropHand(PointingHand.None);

            // Новый сырой луч с другой точкой глаз: свежий кадр выдаёт его без фильтра.
            var origin2 = new Vec3(0.05, 1.5, 0.7);
            var tip2 = new Vec3(0.05, 1.6, 0.1);
            Feed(tracker, 4 * Step, origin2, tip2);
            Assert.Equal(origin2, tracker.Origin);
            Assert.Equal(tip2, tracker.Tip);
        }

        [Fact]
        public void CalmRay_FastTurn_IssuedFollowsWithoutOvershoot()
        {
            var tracker = Tracker();
            Feed(tracker, 0.0, RawOrigin, TipFor(0.0));

            // Поворот на 10 градусов: выданный луч догоняет кадр за кадром снизу, без перелёта.
            Feed(tracker, Step, RawOrigin, TipFor(10.0));
            var az1 = IssuedAzimuth(tracker);
            Assert.True(az1 > 0.0);
            Assert.True(az1 < 10.0);

            Feed(tracker, 2 * Step, RawOrigin, TipFor(10.0));
            var az2 = IssuedAzimuth(tracker);
            Assert.True(az2 > az1);

            Feed(tracker, 3 * Step, RawOrigin, TipFor(10.0));
            var az3 = IssuedAzimuth(tracker);
            Assert.True(az3 > az2);
            Assert.True(az3 < 10.0);
        }
    }
}
