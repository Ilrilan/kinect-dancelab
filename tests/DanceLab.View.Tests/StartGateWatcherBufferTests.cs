// T111f8ad: буферы тика (кадры и имена игроков) в собственности наблюдателя StartGateWatcher —
// те же экземпляры от тика к тику, длина на два игрока, начальные значения null (свойства
// только для чтения массивов; тик фичи заполняет их как прежде).

using System;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Владение буферами тика (T111f8ad): наблюдатель создаёт массивы сам и отдаёт их
    /// тику; переиспользование без выделения на тик сохраняется.</summary>
    public class StartGateWatcherBufferTests
    {
        /// <summary>Начало отсчёта тиков.</summary>
        private static readonly DateTime T0 = new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc);

        /// <summary>Мёртвая зона по умолчанию ScoringParams (0,35 рад).</summary>
        private const double DeadZone = 0.35;

        /// <summary>Ровный кадр: все кости направлены (0,-1,0) — игрок встал (как в StartGateWatcherTests).</summary>
        private static CanonicalFrame Frame()
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                bones[i * 3 + 1] = -1.0;
                valid[i] = true;
            }

            return new CanonicalFrame(0.0, bones, valid, 0, 0, 0, 0, 0, 0, 0);
        }

        /// <summary>Факт 1: наблюдатель владеет буферами — кадры и имена возвращаются теми же
        /// экземплярами от тика к тику, длина на два игрока, начальные значения null.</summary>
        [Fact]
        public void Buffers_SameInstancesAcrossTicks_TwoPlayers_NullsAtStart()
        {
            var watcher = new StartGateWatcher(_ => true);

            var frames = watcher.TickFrames;
            var names = watcher.TickNames;
            Assert.Equal(2, frames.Length); // два игрока, как у прежних полей фичи
            Assert.Equal(2, names.Length);
            Assert.Null(frames[0]);
            Assert.Null(names[0]);

            watcher.Update(T0, Frame(), DeadZone, 1, frames, names);
            Assert.Same(frames, watcher.TickFrames);
            Assert.Same(names, watcher.TickNames);
        }

        /// <summary>Факт 2: наблюдатель читает свои буферы — значения, записанные тиком в его
        /// массивы, до него доходят: кадр игрока и имя в подсказке (у вставшего игрока подсказок нет).</summary>
        [Fact]
        public void Buffers_FilledByTick_AreReadByWatcher()
        {
            var watcher = new StartGateWatcher(_ => true);
            watcher.TickFrames[0] = Frame();
            watcher.TickNames[0] = "Аня";

            var tick = watcher.Update(T0, Frame(), DeadZone, 1, watcher.TickFrames, watcher.TickNames);
            Assert.True(tick.AllReady); // кадр из буфера наблюдателя дошёл до сравнения с Sample(0)
            Assert.Empty(tick.Hints);   // имя из буфера дошло, но замечаний нет — подсказка пустая

            watcher.TickFrames[0] = null; // кадра нет: подсказка с приставкой имени из буфера имён
            tick = watcher.Update(T0.AddSeconds(1), Frame(), DeadZone, 1, watcher.TickFrames, watcher.TickNames);
            Assert.Equal(new[] { "Аня: Войдите в кадр целиком" }, tick.Hints);
        }
    }
}
