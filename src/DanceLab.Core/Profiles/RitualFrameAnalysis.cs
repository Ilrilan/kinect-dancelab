using System;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Классификация одного кадра: мерки из позы, углы сторон, видимость головы и лодыжек,
    /// признак человека (вынесено из RitualTracker, specs/player/trial-pre-game.md, S59, S63, T67;
    /// задача T111f8sb2).
    /// </summary>
    internal sealed class RitualFrameAnalysis
    {
        private RitualFrameAnalysis(bool human, BodyMeasures? measures, double leftDeg, double rightDeg, bool visible)
        {
            Human = human;
            Measures = measures;
            LeftDeg = leftDeg;
            RightDeg = rightDeg;
            Visible = visible;
        }

        /// <summary>Кадр с человеком: мерки валидны, человек виден целиком, углы конечны и согласованы.</summary>
        public bool Human { get; }

        /// <summary>Мерки кадра; без позы null.</summary>
        public BodyMeasures? Measures { get; }

        /// <summary>Угол левой руки от вертикали вниз, без позы NaN.</summary>
        public double LeftDeg { get; }

        /// <summary>Угол правой руки от вертикали вниз, без позы NaN.</summary>
        public double RightDeg { get; }

        /// <summary>Голова и обе лодыжки на месте и не с происхождением Invalid.</summary>
        public bool Visible { get; }

        /// <summary>Классификация кадра: pose null означает «человека нет»; sideDiffMaxDeg — допустимая разница углов сторон.</summary>
        public static RitualFrameAnalysis Analyze(ReconstructedPose? pose, double floorYm, double sideDiffMaxDeg)
        {
            var human = false;
            var visible = false;
            BodyMeasures? measures = null;
            var left = double.NaN;
            var right = double.NaN;
            if (pose != null)
            {
                measures = BodyMeasures.FromPose(pose, floorYm);
                (left, right) = BodyMeasures.ArmElevationDeg(pose);
                var head = pose.Find("Head");
                var ankleLeft = pose.Find("AnkleLeft");
                var ankleRight = pose.Find("AnkleRight");
                visible = head != null && ankleLeft != null && ankleRight != null
                    && head.Origin != JointOrigin.Invalid
                    && ankleLeft.Origin != JointOrigin.Invalid
                    && ankleRight.Origin != JointOrigin.Invalid;
                human = measures.IsValid && visible
                    && Finite(left) && Finite(right)
                    && Math.Abs(left - right) <= sideDiffMaxDeg;
            }

            return new RitualFrameAnalysis(human, measures, left, right, visible);
        }

        private static bool Finite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
