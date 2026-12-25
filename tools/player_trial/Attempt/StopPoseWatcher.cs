// Attempt/StopPoseWatcher.cs — сущность «поза остановки» (S101, S102, S107): тики трекеров,
// интервалы эталона, лидер (T111f8c, specs/player/trial-architecture.md, раздел «Размеры и
// размещение», правило о выделенных сущностях). Чистый тип: без WPF, без видов и окна —
// получает кадр данных на тике и возвращает результат значением (StopPoseTick). Показ
// индикатора и срабатывание (пауза с откатом) — решения о ходе танца, они остаются во фиче
// (Features/AttemptFeature.cs): та же последовательность вызовов, что до выноса.
using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    /// <summary>Результат одного тика наблюдателя: распознавание работало или стояло,
    /// сработал ли игрок, кто лидер удержания (S107).</summary>
    internal readonly struct StopPoseTick
    {
        /// <summary>Тик возвращает значение с полями; конструктор вместо инициализатора —
        /// поля readonly-структуры только для записи в конструкторе.</summary>
        public StopPoseTick(bool active, bool fired, int playerIndex, bool holding, double leaderHeldSec)
        {
            Active = active;
            Fired = fired;
            PlayerIndex = playerIndex;
            Holding = holding;
            LeaderHeldSec = leaderHeldSec;
        }

        public readonly bool Active;          // распознавание работало (трек идёт, вне интервала эталона)
        public readonly bool Fired;           // сработал игрок PlayerIndex
        public readonly int PlayerIndex;
        public readonly bool Holding;         // лидер держит позу — показать индикатор
        public readonly double LeaderHeldSec; // удержание лидера, секунды
    }

    /// <summary>Сущность «поза остановки» (S101, S102, S107): тики трекеров, интервалы эталона,
    /// где позу держит сам танцор записи, выбор лидера. Чистый тип: не показывает и не решает
    /// ход танца — результат тика возвращает значением; часы реального времени удержания
    /// (wallSec) копятся здесь.</summary>
    internal sealed class StopPoseWatcher
    {
        private readonly StopPoseTracker[] trackers;
        private readonly StopPoseParams stopPoseParams;
        private double wallSec;                            // реальное время тиков: удержание позы не зависит от скорости трека
        private DateTime lastTickUtc = DateTime.MinValue;

        /// <summary>Буфер кадров тика в собственности наблюдателя (T111f8ad): по игроку, тот же
        /// экземпляр от тика к тику — без выделения памяти на тик. Свойство только для чтения
        /// массива: тик фичи заполняет его как прежде, наблюдатель читает.</summary>
        internal CanonicalFrame?[] TickFrames { get; }

        internal StopPoseWatcher(StopPoseTracker[] trackers, StopPoseParams stopPoseParams)
        {
            this.trackers = trackers;
            this.stopPoseParams = stopPoseParams;
            TickFrames = new CanonicalFrame?[trackers.Length]; // те же размеры и начальные значения (null), что у прежнего поля фичи
        }

        /// <summary>Интервалы эталона, где позу остановки держит сам танцор записи
        /// (StopPoseSearch.Find); владелец интервалов — наблюдатель.</summary>
        internal IReadOnlyList<(double FromSec, double ToSec)> Intervals { get; private set; }
            = Array.Empty<(double FromSec, double ToSec)>();

        /// <summary>Сброс всех трекеров: удержание и срабатывание начинаются заново.</summary>
        internal void Reset()
        {
            for (var i = 0; i < trackers.Length; i++)
            {
                trackers[i].Reset();
            }
        }

        /// <summary>Подстановка интервалов эталона (регрессии Regression/UiRegression.cs,
        /// Regression/DuoRegression.cs подставляют список через пересылку окна).</summary>
        internal void SetIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals)
        {
            Intervals = intervals;
        }

        /// <summary>Интервалы эталона, где позу остановки держит сам танцор записи: считаются при
        /// загрузке записи и при смене скорости (контракт «Замер по каталогу»); порог удержания
        /// масштабируется скоростью внутри Find.</summary>
        internal void RecomputeIntervals(CanonicalTrack? track, double speedFactor)
        {
            Intervals = track == null
                ? Array.Empty<(double FromSec, double ToSec)>()
                : StopPoseSearch.Find(track, stopPoseParams, speedFactor);
        }

        /// <summary>Часы трека внутри эталонного интервала позы: распознавание на отрезке не работает.</summary>
        internal bool InReferenceStopPose(double t)
        {
            for (var i = 0; i < Intervals.Count; i++)
            {
                if (t >= Intervals[i].FromSec && t <= Intervals[i].ToSec)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Часы трека на начало позы игрока (сработавший трекер — отметка отката).</summary>
        internal double HoldStartTrackSec(int player)
        {
            return trackers[player].HoldStartTrackSec;
        }

        /// <summary>
        /// Тик распознавания позы остановки (S101): пока распознавание работает (running: трек идёт —
        /// не пауза, не отсчёт, не итоговая карточка), каждый тик кормит StopPoseTracker кадром игрока —
        /// тем же каноническим кадром, что идёт в оценку (IAttemptBody.LastFrame из StepUserBody);
        /// реальное время тика копится здесь (удержание не зависит от скорости трека). В игре вдвоём
        /// по трекеру на игрока, сработавшего игрока тик возвращает сразу. На отрезках, где позу
        /// держит сам эталон (интервалы StopPoseSearch.Find, пересчитываются при загрузке записи
        /// и смене скорости, контракт «Замер по каталогу»), распознавание стоит и трекеры
        /// сбрасываются: игрок, верно повторяющий эталон, не прерывает танец. Вне идущего трека
        /// (running == false) распознавание стоит и трекеры сбрасываются: пауза, отсчёт и итог
        /// позу не держат.
        /// </summary>
        internal StopPoseTick Update(DateTime nowUtc, double t, bool running, CanonicalFrame? demo,
            int players, IReadOnlyList<CanonicalFrame?> lastFrames)
        {
            var dt = lastTickUtc == DateTime.MinValue ? 0.0 : (nowUtc - lastTickUtc).TotalSeconds;
            lastTickUtc = nowUtc;
            wallSec += Math.Max(0.0, Math.Min(0.1, dt)); // как TutorialDt: тик не больше 0,1 с

            if (!running)
            {
                Reset(); // поза ничего не делает вне идущего трека (S101)
                return default;
            }

            if (InReferenceStopPose(t))
            {
                Reset(); // позу держит сам эталон: распознавание на отрезке не работает
                return default;
            }

            for (var i = 0; i < trackers.Length && i < players; i++)
            {
                if (trackers[i].Update(wallSec, t, demo ?? lastFrames[i]) == StopPoseState.Fired)
                {
                    return new StopPoseTick(active: true, fired: true, playerIndex: i, holding: false, leaderHeldSec: 0.0);
                }
            }

            // Индикатор позы остановки (S107, trial-dance-flow.md, T110p): хотя бы один трекер
            // в Holding — плашка с числом секунд; в игре вдвоём число — у игрока с наибольшим
            // HeldSec. Состояние и число берутся у трекера, здесь не пересчитываются.
            var leader = trackers[0];
            for (var i = 1; i < trackers.Length && i < players; i++)
            {
                if (trackers[i].HeldSec > leader.HeldSec)
                {
                    leader = trackers[i];
                }
            }

            return new StopPoseTick(active: true, fired: false, playerIndex: 0,
                holding: leader.State == StopPoseState.Holding, leaderHeldSec: leader.HeldSec);
        }
    }
}
