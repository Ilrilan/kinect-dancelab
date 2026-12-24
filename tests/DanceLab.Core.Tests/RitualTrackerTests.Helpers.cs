// <summary>Отслеживатель ритуала (specs/player/trial-pre-game.md, S59, S63, T67): фазы, счёты, пропуски с запасом, таймаут, терминальные состояния и заморозка.</summary>

using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Общие помощники тестов ритуала (выделены из RitualTrackerTests.cs при дроблении, T111f8u5): константы кадров и рук, HoldSec и шаги удержания и таймаута, суставы и построитель позы, прогон кадров.
    /// </summary>
    internal static class RitualTrackerHelpers
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        internal const double Step = 1.0 / 30.0;

        internal const double HeadY = 1.70;

        internal const double FloorYm = 0.0;

        internal const double UpperArmM = 0.28;

        internal const double ForearmM = 0.26;

        /// <summary>Удержание, передаваемое трекеру: умолчание настроек (specs/player/trial-settings.md); числа шагов считаются от него.</summary>
        internal const double HoldSec = TuningSettings.DefaultHoldSec;

        /// <summary>HoldSec в шагах 1/30 с (первый кадр начинает удержание, счёт на кадре через HoldSec).</summary>
        internal static int HoldSteps()
        {
            return (int)Math.Round(HoldSec / Step);
        }

        /// <summary>TimeoutSec в шагах 1/30 с от первого кадра с человеком.</summary>
        internal static int TimeoutSteps()
        {
            return (int)Math.Round(RitualTracker.TimeoutSec / Step);
        }

        internal static ReconstructedJoint J(string name, double x, double y, double z)
        {
            return new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1);
        }

        /// <summary>Поза с заданными углами обеих рук (от вертикали вниз) и всеми нужными суставами; лодыжкам можно задать происхождение.</summary>
        internal static ReconstructedPose Pose(double leftDeg, double rightDeg, JointOrigin ankleOrigin = JointOrigin.Measured)
        {
            var leftRad = leftDeg * Math.PI / 180.0;
            var rightRad = rightDeg * Math.PI / 180.0;
            var leftElbowX = -0.20 - (UpperArmM * Math.Sin(leftRad));
            var leftElbowY = 1.40 - (UpperArmM * Math.Cos(leftRad));
            var rightElbowX = 0.20 + (UpperArmM * Math.Sin(rightRad));
            var rightElbowY = 1.40 - (UpperArmM * Math.Cos(rightRad));
            var ankleConfidence = ankleOrigin == JointOrigin.Invalid ? 0.0 : 1.0;

            return new ReconstructedPose(0, new List<ReconstructedJoint>
            {
                J("Head", 0, HeadY, 0),
                J("ShoulderLeft", -0.20, 1.40, 0),
                J("ShoulderRight", 0.20, 1.40, 0),
                J("ElbowLeft", leftElbowX, leftElbowY, 0),
                J("ElbowRight", rightElbowX, rightElbowY, 0),
                J("WristLeft", leftElbowX - (ForearmM * Math.Sin(leftRad)), leftElbowY - (ForearmM * Math.Cos(leftRad)), 0),
                J("WristRight", rightElbowX + (ForearmM * Math.Sin(rightRad)), rightElbowY - (ForearmM * Math.Cos(rightRad)), 0),
                J("HipLeft", -0.10, 0.90, 0),
                J("HipRight", 0.10, 0.90, 0),
                J("KneeLeft", -0.10, 0.50, 0),
                J("KneeRight", 0.10, 0.50, 0),
                new ReconstructedJoint("AnkleLeft", -0.10, 0.10, 0, ankleOrigin, ankleConfidence),
                new ReconstructedJoint("AnkleRight", 0.10, 0.10, 0, ankleOrigin, ankleConfidence),
            });
        }

        /// <summary>Подаёт frames кадров подряд с шагом 1/30 с начиная с fromSec, возвращает состояние последнего.</summary>
        internal static RitualState Run(RitualTracker tracker, double fromSec, int frames, double leftDeg, double rightDeg)
        {
            var state = tracker.Update(fromSec, Pose(leftDeg, rightDeg), FloorYm);
            for (var i = 1; i < frames; i++)
            {
                state = tracker.Update(fromSec + (i * Step), Pose(leftDeg, rightDeg), FloorYm);
            }

            return state;
        }
    }
}
// <summary>Отслеживатель ритуала (specs/player/trial-pre-game.md, S59, S63, T67): фазы, счёты, пропуски с запасом, таймаут, терминальные состояния и заморозка.</summary>

