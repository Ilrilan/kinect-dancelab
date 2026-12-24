using System;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Кивок и покачивание по углам лица (T110m, T110m2): пороги NodPitchDeg и ShakeYawDeg
    /// 12 градусов, гейт кивка вне наведения (NodYawMovingDeg 10, NodYawGateSec 0,3),
    /// grace без углов AngleGraceSec 0,5 с. Тик 1/30 с, как в GestureTests.cs.
    /// </summary>
    public class HeadAngleGesturesTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        private static HeadAngleGestures Tracker() => new HeadAngleGestures(
            GestureTracker.HeadQuietRangeDeg, GestureTracker.HeadQuietWindowSec, GestureTracker.NodPitchDeg,
            GestureTracker.NodYawGateSec, GestureTracker.NodYawMovingDeg, GestureTracker.NodYawOffsetDeg,
            GestureTracker.ShakeYawDeg, GestureTracker.ShakeWindowSec, GestureTracker.BaselineSec,
            GestureTracker.AngleGraceSec, new GestureCooldown(GestureTracker.CooldownSec));

        /// <summary>Позе достаточно углов: суставы пути по углам не читаются.</summary>
        private static ReconstructedPose Pose(double yawDeg, double pitchDeg) =>
            new ReconstructedPose(0, Array.Empty<ReconstructedJoint>()).WithHeadAngles(yawDeg, pitchDeg);

        [Fact]
        public void HeadAngle_Nod_ByPitchDrop()
        {
            var tracker = Tracker();
            var first = tracker.Update(0.0, Step, Pose(0.0, 0.0), PointingHand.None);
            Assert.False(first.Nod);
            Assert.False(first.Shake);

            // Наклон опустился на 15 градусов от базы: кивок.
            var drop = tracker.Update(Step, Step, Pose(0.0, -15.0), PointingHand.None);
            Assert.True(drop.Nod);
            Assert.False(drop.Shake);
        }

        [Fact]
        public void HeadAngle_NodGate_BlocksUntilYawQuiets()
        {
            var tracker = Tracker();
            tracker.Update(0.0, Step, Pose(0.0, 0.0), PointingHand.None);

            // Поворот на 20 градусов в момент провала наклона: гейт блокирует кивок,
            // взвод не тратится.
            Assert.False(tracker.Update(Step, Step, Pose(20.0, -15.0), PointingHand.None).Nod);
            for (var i = 2; i <= 10; i++)
            {
                Assert.False(tracker.Update(i * Step, Step, Pose(0.0, -15.0), PointingHand.None).Nod);
            }

            // yaw в окне гейта 0,3 с успокоился (после кадра 10): кивок засчитан.
            Assert.True(tracker.Update(11 * Step, Step, Pose(0.0, -15.0), PointingHand.None).Nod);
        }

        [Fact]
        public void HeadAngle_NodGate_SkippedWhenPointing()
        {
            var tracker = Tracker();
            tracker.Update(0.0, Step, Pose(0.0, 0.0), PointingHand.None);

            // Тот же провал с поворотом, но рука наведения показана: гейт не действует.
            Assert.True(tracker.Update(Step, Step, Pose(20.0, -15.0), PointingHand.Right).Nod);
        }

        [Fact]
        public void HeadAngle_Shake_ByYawSides()
        {
            var tracker = Tracker();
            tracker.Update(0.0, Step, Pose(0.0, 0.0), PointingHand.None);
            tracker.Update(Step, Step, Pose(15.0, 0.0), PointingHand.None);

            // Обе стороны по 15 градусов в пределах окна 1,4 с: покачивание.
            var shake = tracker.Update(2 * Step, Step, Pose(-15.0, 0.0), PointingHand.None);
            Assert.True(shake.Shake);
            Assert.False(shake.Nod);
        }

        [Fact]
        public void HeadAngle_AbsenceWithinGrace_KeepsBase()
        {
            var tracker = Tracker();
            tracker.Update(0.0, Step, Pose(0.0, 0.0), PointingHand.None);

            // 12 кадров без углов (0,4 с) меньше grace 0,5 с: база сохраняется.
            for (var i = 1; i <= 12; i++)
            {
                tracker.NoteAnglesAbsent(i * Step);
            }

            // Возврат с наклоном: кивок относительно прежней базы.
            Assert.True(tracker.Update(13 * Step, Step, Pose(0.0, -15.0), PointingHand.None).Nod);
        }

        [Fact]
        public void HeadAngle_AbsenceBeyondGrace_ResetsBase()
        {
            var tracker = Tracker();
            tracker.Update(0.0, Step, Pose(0.0, 0.0), PointingHand.None);

            // 17 кадров без углов (0,567 с) больше grace 0,5 с: база и взводы сброшены.
            for (var i = 1; i <= 17; i++)
            {
                tracker.NoteAnglesAbsent(i * Step);
            }

            // Первый кадр с углами ставит базу в текущие углы: наклон на 15 не кивок.
            var frame = tracker.Update(18 * Step, Step, Pose(0.0, -15.0), PointingHand.None);
            Assert.False(frame.Nod);
            Assert.False(frame.Shake);
        }
    }
}
