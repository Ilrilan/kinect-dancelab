using System;
using System.Collections.Generic;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Где поза остановки встречается в эталоне (specs/player/trial-dance-flow.md, Contract): проход
    /// по кадрам трека с тем же условием позы и неподвижности, что у StopPoseTracker; неподвижность
    /// считается по времени эталона. Порог удержания масштабируется скоростью: на скорости speed поза
    /// должна держаться не меньше HoldSec · speed секунд трека, чтобы игрок провёл в ней не меньше
    /// HoldSec реального времени (часы трека на скорости 0,5 идут вдвое медленнее реального времени);
    /// запас GraceSec масштабируется так же — это те же реальные секунды.
    /// </summary>
    public static class StopPoseSearch
    {
        /// <summary>Интервалы секунд трека, где условие позы держится не меньше HoldSec · speed секунд.</summary>
        public static IReadOnlyList<(double FromSec, double ToSec)> Find(CanonicalTrack track, StopPoseParams p, double speed)
        {
            if (track == null)
            {
                throw new ArgumentNullException(nameof(track));
            }

            if (p == null)
            {
                throw new ArgumentNullException(nameof(p));
            }

            if (double.IsNaN(speed) || double.IsInfinity(speed) || speed <= 0)
            {
                throw new ArgumentException("Скорость должна быть конечным положительным числом.", nameof(speed));
            }

            var intervals = new List<(double FromSec, double ToSec)>();
            var frames = track.Frames;
            var thresholdSec = p.HoldSec * speed;
            var graceSec = p.GraceSec * speed;

            var hasAttempt = false;
            var fromSec = 0.0;               // секунда трека, с которой держится текущая попытка
            var lastHoldSec = 0.0;           // секунда трека последнего кадра, выполнявшего условие
            double? violationSinceSec = null; // начало текущего нарушения условия
            var anchorBones = new Vec3?[CanonicalFrame.BoneCount];
            double anchorRootForward = 0;
            double anchorRootSide = 0;

            for (var i = 0; i < frames.Count; i++)
            {
                var frame = frames[i];
                var poseOk = StopPoseCondition.PoseHolds(frame, p);

                // Затянувшееся нарушение закрывает попытку; текущий кадр ниже может начать новую.
                if (hasAttempt && violationSinceSec != null && frame.TSec - violationSinceSec.Value > graceSec)
                {
                    Close(intervals, fromSec, lastHoldSec, thresholdSec);
                    hasAttempt = false;
                    violationSinceSec = null;
                }

                if (!hasAttempt)
                {
                    if (poseOk)
                    {
                        hasAttempt = true;
                        fromSec = frame.TSec;
                        lastHoldSec = frame.TSec;
                        violationSinceSec = null;
                        StopPoseCondition.Anchor(frame, anchorBones, out anchorRootForward, out anchorRootSide);
                    }

                    continue;
                }

                if (!poseOk)
                {
                    if (violationSinceSec == null)
                    {
                        violationSinceSec = frame.TSec;
                    }

                    continue;
                }

                violationSinceSec = null;
                if (StopPoseCondition.StillnessBroken(frame, anchorBones, anchorRootForward, anchorRootSide, p))
                {
                    // Неподвижность кончилась: интервал до предыдущего кадра, новая попытка с текущего.
                    Close(intervals, fromSec, lastHoldSec, thresholdSec);
                    hasAttempt = true;
                    fromSec = frame.TSec;
                    lastHoldSec = frame.TSec;
                    StopPoseCondition.Anchor(frame, anchorBones, out anchorRootForward, out anchorRootSide);
                    continue;
                }

                lastHoldSec = frame.TSec;
            }

            if (hasAttempt)
            {
                Close(intervals, fromSec, lastHoldSec, thresholdSec);
            }

            return intervals;
        }

        /// <summary>Добавляет интервал, если условие держалось не меньше порога.</summary>
        private static void Close(List<(double FromSec, double ToSec)> intervals, double fromSec, double toSec, double thresholdSec)
        {
            if (toSec - fromSec >= thresholdSec)
            {
                intervals.Add((fromSec, toSec));
            }
        }
    }
}
