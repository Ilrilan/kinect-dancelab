// Features/TutorialUserFrameSource.cs — кадр человека обучения (T111f8sl19, дробление
// TutorialFeature): силуэт человека в сцене обучения (S81). Демо-кадр регрессии сильнее
// сенсора (T109ze), иначе канонизация ближайшего человека сессии по жёстким целям.
using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Player
{
    /// <summary>Силуэт человека в сцене обучения (S81): кадр ближайшего человека сессии;
    /// нет человека или сессии: null.</summary>
    internal sealed class TutorialUserFrameSource
    {
        private readonly ITutorialHost host;

        internal TutorialUserFrameSource(ITutorialHost host)
        {
            this.host = host;
        }

        /// <summary>Кадр человека для показа шага: демо-кадр регрессии, иначе канонизация
        /// ближайшего человека по жёстким целям.</summary>
        internal CanonicalFrame? Get(CanonicalFrame? demoFrame)
        {
            if (demoFrame != null)
            {
                return demoFrame; // регрессия шага остановки подаёт StopPoseDemo.Pose() (T109ze)
            }

            var pose = host.NearestPoseForGestures();
            if (pose == null)
            {
                return null;
            }

            try
            {
                return Canonicalizer.ToCanonical(pose, null, 0.85, host.FloorYm);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
