using System;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Player
{
    /// <summary>
    /// Смотритель головы одного места входа вдвоём (specs/player/trial-login-no-mouse-change.md,
    /// «Окно», S18): тонкая обёртка над трекером жестов ядра (GestureTracker) без целей и без
    /// плоскости экрана — кивок и покачивание считаются и без курсора (T110b), по тем же
    /// правилам, что на вопросах одиночного входа (углы головы, иначе сдвиг точки относительно
    /// середины плеч). Часы свои, шаг задаёт окно. Позы нет — трекер ядра сам держит пропуск
    /// GraceSec и делает полный сброс. Рисовать ничего не нужно: результат тика — сработавшие
    /// кивок и покачивание. Экземпляры создаются окном: по одному на место входа вдвоём.
    /// </summary>
    internal sealed class HeadAnswerTracker
    {
        private readonly GestureTracker tracker = new GestureTracker();
        private double clockSec;

        /// <summary>Сброс: база головы, взводы и часы — с чистого листа (смена режима входа, сброс входа).</summary>
        public void Reset()
        {
            tracker.Reset();
            clockSec = 0.0;
        }

        /// <summary>Один тик: поза тела места (null — тела нет). Ненулевые поля — кивок и
        /// покачивание этого места на этом тике.</summary>
        public (bool Nod, bool Shake) Step(double dtSec, ReconstructedPose? pose)
        {
            clockSec += dtSec;
            var frame = tracker.Update(clockSec, pose);
            return (frame.Nod, frame.Shake);
        }
    }
}
