// T111f8ad: буфер кадров тика в собственности наблюдателя StopPoseWatcher — тот же экземпляр
// от тика к тику, длина равна числу трекеров, начальные значения null (свойство только для
// чтения массива; тик фичи заполняет его как прежде). Отдельный файл: StopPoseWatcherTests.cs
// уже у верхней границы правила размеров (178 строк кода).

using System;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Владение буфером тика (T111f8ad): наблюдатель создаёт массив сам и отдаёт его
    /// тику; переиспользование без выделения на тик сохраняется.</summary>
    public class StopPoseWatcherBufferTests
    {
        /// <summary>Наблюдатель с двумя трекерами (как в игре вдвоём).</summary>
        private static StopPoseWatcher MakeWatcher()
        {
            var parameters = new StopPoseParams();
            return new StopPoseWatcher(new[] { new StopPoseTracker(parameters), new StopPoseTracker(parameters) }, parameters);
        }

        /// <summary>Факт 1: наблюдатель владеет буфером — свойство возвращает один и тот же
        /// экземпляр от тика к тику, длина равна числу трекеров, начальные значения null
        /// (как у прежнего поля фичи).</summary>
        [Fact]
        public void TickFrames_SameInstanceAcrossTicks_LengthOfTrackers_NullsAtStart()
        {
            var watcher = MakeWatcher();

            var frames = watcher.TickFrames;
            Assert.Equal(2, frames.Length); // два трекера — два места, как прежде
            Assert.Null(frames[0]);
            Assert.Null(frames[1]);

            watcher.Update(DateTime.UtcNow, 0.0, running: true, demo: null, players: 2, frames);
            Assert.Same(frames, watcher.TickFrames); // тот же экземпляр от тика к тику
        }

        /// <summary>Факт 2: буфер переиспользуется без выделения на тик — тик заполняет его
        /// на месте, значения остаются между тиками, экземпляр не меняется.</summary>
        [Fact]
        public void TickFrames_ReusedInPlace_AcrossRunningAndPausedTicks()
        {
            var watcher = MakeWatcher();
            var frames = watcher.TickFrames;
            frames[0] = StopPoseDemo.Pose();
            frames[1] = StopPoseDemo.Pose();

            watcher.Update(DateTime.UtcNow, 0.0, running: true, demo: null, players: 2, frames);
            Assert.Same(frames, watcher.TickFrames);
            Assert.NotNull(frames[0]); // буфер заполняет только тик: наблюдатель записи в него не делает

            watcher.Update(DateTime.UtcNow.AddSeconds(0.1), 0.0, running: false, demo: null, players: 2, frames);
            Assert.Same(frames, watcher.TickFrames); // и на паузе массив тот же (сброс трекеров, не буфера)
        }
    }
}
