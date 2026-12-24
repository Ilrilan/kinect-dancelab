using System;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Мерки из достроенной позы: шесть длин и высота, угол поднятия каждой руки (T111f8sb8).
    /// Тела методов перенесены слово в слово из BodyMeasures.FromPose и BodyMeasures.ArmElevationDeg;
    /// публичные методы BodyMeasures с прежними сигнатурами делегируют сюда.
    /// </summary>
    internal static class PoseMeasures
    {
        /// <summary>
        /// Мерки из достроенной позы. Нет хотя бы одного нужного сустава или он с происхождением Invalid:
        /// невалидный результат, все числа NaN.
        /// </summary>
        internal static BodyMeasures FromPose(ReconstructedPose pose, double floorYm)
        {
            if (pose == null)
            {
                throw new ArgumentNullException(nameof(pose));
            }

            var head = pose.Find("Head");
            var shoulderLeft = pose.Find("ShoulderLeft");
            var shoulderRight = pose.Find("ShoulderRight");
            var elbowLeft = pose.Find("ElbowLeft");
            var elbowRight = pose.Find("ElbowRight");
            var wristLeft = pose.Find("WristLeft");
            var wristRight = pose.Find("WristRight");
            var hipLeft = pose.Find("HipLeft");
            var hipRight = pose.Find("HipRight");
            var kneeLeft = pose.Find("KneeLeft");
            var kneeRight = pose.Find("KneeRight");
            var ankleLeft = pose.Find("AnkleLeft");
            var ankleRight = pose.Find("AnkleRight");

            if (head == null || shoulderLeft == null || shoulderRight == null ||
                elbowLeft == null || elbowRight == null ||
                wristLeft == null || wristRight == null ||
                hipLeft == null || hipRight == null ||
                kneeLeft == null || kneeRight == null ||
                ankleLeft == null || ankleRight == null)
            {
                return BodyMeasures.Invalid();
            }

            if (head.Origin == JointOrigin.Invalid || shoulderLeft.Origin == JointOrigin.Invalid ||
                shoulderRight.Origin == JointOrigin.Invalid || elbowLeft.Origin == JointOrigin.Invalid ||
                elbowRight.Origin == JointOrigin.Invalid || wristLeft.Origin == JointOrigin.Invalid ||
                wristRight.Origin == JointOrigin.Invalid || hipLeft.Origin == JointOrigin.Invalid ||
                hipRight.Origin == JointOrigin.Invalid || kneeLeft.Origin == JointOrigin.Invalid ||
                kneeRight.Origin == JointOrigin.Invalid || ankleLeft.Origin == JointOrigin.Invalid ||
                ankleRight.Origin == JointOrigin.Invalid)
            {
                return BodyMeasures.Invalid();
            }

            var headPoint = MeasureGeometry.Of(head);
            var shoulderLeftPoint = MeasureGeometry.Of(shoulderLeft);
            var shoulderRightPoint = MeasureGeometry.Of(shoulderRight);
            var hipLeftPoint = MeasureGeometry.Of(hipLeft);
            var hipRightPoint = MeasureGeometry.Of(hipRight);
            // рост: Y головы − пол + HeadTopM
            var heightM = head.Y - floorYm + BodyMeasures.HeadTopM;
            var shoulderM = MeasureGeometry.Dist(shoulderLeftPoint, shoulderRightPoint);
            var hipM = MeasureGeometry.Dist(hipLeftPoint, hipRightPoint);
            var armM = (MeasureGeometry.Dist(shoulderLeftPoint, MeasureGeometry.Of(elbowLeft)) + MeasureGeometry.Dist(MeasureGeometry.Of(elbowLeft), MeasureGeometry.Of(wristLeft))
                + MeasureGeometry.Dist(shoulderRightPoint, MeasureGeometry.Of(elbowRight)) + MeasureGeometry.Dist(MeasureGeometry.Of(elbowRight), MeasureGeometry.Of(wristRight))) / 2.0;
            var legM = (MeasureGeometry.Dist(hipLeftPoint, MeasureGeometry.Of(kneeLeft)) + MeasureGeometry.Dist(MeasureGeometry.Of(kneeLeft), MeasureGeometry.Of(ankleLeft))
                + MeasureGeometry.Dist(hipRightPoint, MeasureGeometry.Of(kneeRight)) + MeasureGeometry.Dist(MeasureGeometry.Of(kneeRight), MeasureGeometry.Of(ankleRight))) / 2.0;
            var torsoM = MeasureGeometry.Dist(MeasureGeometry.Mid(shoulderLeftPoint, shoulderRightPoint), MeasureGeometry.Mid(hipLeftPoint, hipRightPoint));
            var elevationDeg = (MeasureGeometry.ElevationDeg(shoulderLeftPoint, MeasureGeometry.Of(elbowLeft))
                + MeasureGeometry.ElevationDeg(shoulderRightPoint, MeasureGeometry.Of(elbowRight))) / 2.0;

            return new BodyMeasures(heightM, shoulderM, hipM, armM, legM, torsoM, elevationDeg);
        }

        /// <summary>
        /// Угол поднятия каждой руки по той же формуле, что в FromPose (specs/player/trial-pre-game.md, S59, S63, T67).
        /// Нет плеча или локтя стороны: для этой стороны NaN.
        /// </summary>
        internal static (double LeftDeg, double RightDeg) ArmElevationDeg(ReconstructedPose pose)
        {
            if (pose == null)
            {
                throw new ArgumentNullException(nameof(pose));
            }

            var shoulderLeft = pose.Find("ShoulderLeft");
            var elbowLeft = pose.Find("ElbowLeft");
            var shoulderRight = pose.Find("ShoulderRight");
            var elbowRight = pose.Find("ElbowRight");

            var leftDeg = shoulderLeft != null && elbowLeft != null
                ? MeasureGeometry.ElevationDeg(MeasureGeometry.Of(shoulderLeft), MeasureGeometry.Of(elbowLeft))
                : double.NaN;
            var rightDeg = shoulderRight != null && elbowRight != null
                ? MeasureGeometry.ElevationDeg(MeasureGeometry.Of(shoulderRight), MeasureGeometry.Of(elbowRight))
                : double.NaN;
            return (leftDeg, rightDeg);
        }
    }
}
