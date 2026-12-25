// T111f8c: безоконная проверка чистого типа StopPoseWatcher (поза остановки, S101, S102, S107):
// тики трекеров, часы реального времени удержания (шаг тика не больше 0,1 с), интервалы эталона,
// выбор лидера в игре вдвоём, подстановка демо-кадра. Без WPF и без STA: наблюдатель не
// показывает и не решает ход танца — результат тика возвращается значением (StopPoseTick);
// показ индикатора и пауза при срабатывании остаются во фиче (AttemptFeatureTests).
// Кадры позы — StopPoseDemo.Pose() (условие позы проверено тестом StopPoseTests ядра);
// кадр «человека нет» — пустой кадр без валидных костей.

using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Фича «поза остановки» без окна (T111f8c): наблюдатель с настоящими трекерами
    /// StopPoseTracker; состояние трекеров проверяется напрямую, результат тика — значением.</summary>
    public class StopPoseWatcherTests
    {
        /// <summary>Наблюдатель с двумя трекерами и коротким порогом удержания; трекеры
        /// возвращаются для прямых проверок сброса.</summary>
        private static (StopPoseWatcher Watcher, StopPoseTracker[] Trackers) MakeWatcher(double holdSec)
        {
            var parameters = new StopPoseParams { HoldSec = holdSec };
            var trackers = new[] { new StopPoseTracker(parameters), new StopPoseTracker(parameters) };
            return (new StopPoseWatcher(trackers, parameters), trackers);
        }

        /// <summary>Кадр без человека: все кости невалидны — условие позы нарушено.</summary>
        private static CanonicalFrame EmptyFrame() => new CanonicalFrame(0.0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0, 0);

        /// <summary>Тик наблюдателя: время реального тика идёт с шагом stepSec от начала.</summary>
        private static StopPoseTick Tick(StopPoseWatcher watcher, DateTime now, double trackSec, bool running,
            CanonicalFrame? demo, int players, CanonicalFrame?[] frames)
        {
            return watcher.Update(now, trackSec, running, demo, players, frames);
        }

        /// <summary>Тик 1: трек не идёт — распознавание стоит (Active = false), трекеры сброшены
        /// (S101): пауза, отсчёт и итог позу не держат.</summary>
        [Fact]
        public void Update_NotRunning_ResetsAndInactive()
        {
            var (watcher, trackers) = MakeWatcher(holdSec: 0.25);
            var frames = new CanonicalFrame?[] { StopPoseDemo.Pose(), StopPoseDemo.Pose() };
            var now = DateTime.UtcNow;

            var tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 2, frames);
            Assert.True(tick.Active);
            Assert.True(tick.Holding); // поза держится: индикатор мог бы быть показан

            now = now.AddSeconds(0.05);
            Tick(watcher, now, 0.0, running: false, demo: null, players: 2, frames);
            Assert.Equal(StopPoseState.None, trackers[0].State); // трекеры сброшены
            Assert.Equal(StopPoseState.None, trackers[1].State);

            // после сброса удержание начинается с нуля: прежние 0,05 с не приближают порог
            now = now.AddSeconds(0.05);
            Tick(watcher, now, 0.0, running: true, demo: null, players: 2, frames);
            now = now.AddSeconds(0.1);
            Tick(watcher, now, 0.0, running: true, demo: null, players: 2, frames);
            now = now.AddSeconds(0.1);
            tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 2, frames);
            Assert.False(tick.Fired); // накоплено 0,2 с после сброса, порог 0,25 не достигнут
            Assert.Equal(StopPoseState.Holding, trackers[0].State);
        }

        /// <summary>Тик 2: поза ниже порога — тик активный, не срабатывает; часы удержания копятся
        /// по переданному времени с шагом не больше 0,1 с (реальное время, не скорость трека).</summary>
        [Fact]
        public void Update_PoseBelowThreshold_ActiveNotFiredAndClockClamped()
        {
            var (watcher, _) = MakeWatcher(holdSec: 0.25);
            var frames = new CanonicalFrame?[] { StopPoseDemo.Pose(), StopPoseDemo.Pose() };
            var now = DateTime.UtcNow;

            var tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 2, frames);
            Assert.True(tick.Active);
            Assert.False(tick.Fired);
            Assert.True(tick.Holding);
            Assert.Equal(0.0, tick.LeaderHeldSec, 10); // удержание началось в этом тике

            now = now.AddMinutes(10); // пауза тика огромна: в часы удержания попадает не больше 0,1 с
            tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 2, frames);
            Assert.True(tick.Active);
            Assert.False(tick.Fired);
            Assert.Equal(0.1, tick.LeaderHeldSec, 10);

            now = now.AddSeconds(0.1);
            tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 2, frames);
            Assert.True(tick.Active);
            Assert.False(tick.Fired);
            Assert.Equal(0.2, tick.LeaderHeldSec, 10);
        }

        /// <summary>Тик 3: поза дольше порога — срабатывание ровно одним тиком и индекс игрока:
        /// в соло игрок 0, в игре вдвоём — сработавший игрок 1.</summary>
        [Fact]
        public void Update_PoseLongerThanThreshold_FiresWithPlayerIndex()
        {
            var (watcher, _) = MakeWatcher(holdSec: 0.25);
            var frame = StopPoseDemo.Pose();
            var frames = new CanonicalFrame?[] { frame, null };
            var now = DateTime.UtcNow;

            var tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 1, frames);
            now = now.AddSeconds(0.1);
            tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 1, frames);
            Assert.False(tick.Fired); // 0,1 с — ниже порога
            now = now.AddSeconds(0.1);
            tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 1, frames);
            Assert.False(tick.Fired); // 0,2 с — ниже порога
            now = now.AddSeconds(0.1);
            tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 1, frames);
            Assert.True(tick.Active);
            Assert.True(tick.Fired); // 0,3 с — порог 0,25 достигнут
            Assert.Equal(0, tick.PlayerIndex); // соло: игрок 0

            now = now.AddSeconds(0.1);
            tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 1, frames);
            Assert.False(tick.Fired); // срабатывание — ровно один тик

            // вдвоём: в позе только второй игрок — индекс сработавшего 1
            var (duoWatcher, _) = MakeWatcher(holdSec: 0.25);
            var duoFrames = new CanonicalFrame?[] { EmptyFrame(), StopPoseDemo.Pose() };
            now = DateTime.UtcNow;
            Tick(duoWatcher, now, 0.0, running: true, demo: null, players: 2, duoFrames);
            now = now.AddSeconds(0.1);
            Tick(duoWatcher, now, 0.0, running: true, demo: null, players: 2, duoFrames);
            now = now.AddSeconds(0.1);
            Tick(duoWatcher, now, 0.0, running: true, demo: null, players: 2, duoFrames);
            now = now.AddSeconds(0.1);
            tick = Tick(duoWatcher, now, 0.0, running: true, demo: null, players: 2, duoFrames);
            Assert.True(tick.Fired);
            Assert.Equal(1, tick.PlayerIndex); // сработал второй игрок
        }

        /// <summary>Тик 4: в игре вдвоём лидер — игрок с наибольшим удержанием: вступивший раньше
        /// держит дольше, число секунд у лидера, не у первого игрока (S107).</summary>
        [Fact]
        public void Update_Duo_LeaderIsLongestHolder()
        {
            var (watcher, _) = MakeWatcher(holdSec: 0.25);
            var frame = StopPoseDemo.Pose();
            var now = DateTime.UtcNow;

            // первый тик: в позе только второй игрок, но удержания у обоих нулевые — лидером
            // остаётся первый игрок (без позы): индикатора ещё нет
            var frames = new CanonicalFrame?[] { EmptyFrame(), frame };
            var tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 2, frames);
            Assert.True(tick.Active);
            Assert.False(tick.Holding);
            Assert.Equal(0.0, tick.LeaderHeldSec, 10);

            // второй тик: в позе оба — у игрока 1 удержание 0,05 с, у игрока 0 — 0 с
            now = now.AddSeconds(0.05);
            frames = new CanonicalFrame?[] { frame, frame };
            tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 2, frames);
            Assert.True(tick.Holding);
            Assert.Equal(0.05, tick.LeaderHeldSec, 10); // число секунд — у лидера (игрок 1)

            // третий тик: лидер прежний — 0,1 с против 0,05 с у игрока 0
            now = now.AddSeconds(0.05);
            tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 2, frames);
            Assert.True(tick.Holding);
            Assert.Equal(0.1, tick.LeaderHeldSec, 10);
        }

        /// <summary>Тик 5: внутри интервала эталона — сброс и Active = false: позу держит сам
        /// танцор записи, после интервала удержание начинается с нуля (S101).</summary>
        [Fact]
        public void Update_InsideReferenceInterval_ResetsAndInactive()
        {
            var (watcher, trackers) = MakeWatcher(holdSec: 0.25);
            watcher.SetIntervals(new List<(double FromSec, double ToSec)> { (0.5, 2.0) });
            var frames = new CanonicalFrame?[] { StopPoseDemo.Pose(), StopPoseDemo.Pose() };
            var now = DateTime.UtcNow;

            var tick = Tick(watcher, now, 0.0, running: true, demo: null, players: 2, frames);
            Assert.True(tick.Active); // до интервала распознавание работает

            now = now.AddSeconds(0.1);
            tick = Tick(watcher, now, 1.0, running: true, demo: null, players: 2, frames);
            Assert.False(tick.Active); // часы трека 1,0 внутри (0,5..2,0): распознавание стоит
            Assert.Equal(StopPoseState.None, trackers[0].State); // трекеры сброшены

            now = now.AddSeconds(0.1);
            tick = Tick(watcher, now, 2.5, running: true, demo: null, players: 2, frames);
            Assert.True(tick.Active); // после интервала распознавание снова работает
            Assert.Equal(0.0, tick.LeaderHeldSec, 10); // удержание началось заново
        }

        /// <summary>Интервалы эталона: RecomputeIntervals без записи даёт пустой список,
        /// SetIntervals подставляет заданный (регрессии, T111f8c).</summary>
        [Fact]
        public void Intervals_RecomputeWithoutTrackEmpty_SetIntervalsSubstitutes()
        {
            var (watcher, _) = MakeWatcher(holdSec: 0.25);

            watcher.RecomputeIntervals(null, 1.0);
            Assert.Empty(watcher.Intervals);
            Assert.False(watcher.InReferenceStopPose(1.0));

            var intervals = new List<(double FromSec, double ToSec)> { (0.5, 2.0) };
            watcher.SetIntervals(intervals);
            Assert.Equal(intervals, watcher.Intervals);
            Assert.True(watcher.InReferenceStopPose(0.5));
            Assert.True(watcher.InReferenceStopPose(2.0));
            Assert.False(watcher.InReferenceStopPose(2.1));
            Assert.False(watcher.InReferenceStopPose(0.4));
        }

        /// <summary>Тик 7: демо-кадр подменяет кадры игроков: людей нет (пустые кадры), но
        /// синтетическая поза кормит трекеры — удержание идёт и доходит до срабатывания.</summary>
        [Fact]
        public void Update_DemoFrame_ReplacesPlayerFrames()
        {
            var (watcher, _) = MakeWatcher(holdSec: 0.25);
            var emptyFrames = new CanonicalFrame?[] { EmptyFrame(), EmptyFrame() };

            // контроль: без демо-кадра людей нет — удержания нет
            var (plainWatcher, _) = MakeWatcher(holdSec: 0.25);
            var now = DateTime.UtcNow;
            Tick(plainWatcher, now, 0.0, running: true, demo: null, players: 2, emptyFrames);
            now = now.AddSeconds(0.1);
            var tick = Tick(plainWatcher, now, 0.0, running: true, demo: null, players: 2, emptyFrames);
            Assert.False(tick.Holding);

            // с демо-кадром: пустые кадры игроков заменены синтетической позой
            now = DateTime.UtcNow;
            Tick(watcher, now, 0.0, running: true, demo: StopPoseDemo.Pose(), players: 2, emptyFrames);
            now = now.AddSeconds(0.1);
            Tick(watcher, now, 0.0, running: true, demo: StopPoseDemo.Pose(), players: 2, emptyFrames);
            now = now.AddSeconds(0.1);
            Tick(watcher, now, 0.0, running: true, demo: StopPoseDemo.Pose(), players: 2, emptyFrames);
            now = now.AddSeconds(0.1);
            tick = Tick(watcher, now, 0.0, running: true, demo: StopPoseDemo.Pose(), players: 2, emptyFrames);
            Assert.True(tick.Fired); // демо-кадр дошёл до трекеров: порог достигнут
            Assert.Equal(0, tick.PlayerIndex);
        }
    }
}
