using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Settings;
using Xunit;
using static DanceLab.Core.Tests.EdgePagerTestsHelpers;

namespace DanceLab.Core.Tests
{
    public partial class EdgePagerTests
    {
        [Fact]
        public void Contract_ReenterFrac()
        {
            Assert.Equal(0.02, EdgePager.ReenterFrac);
        }
        [Fact]
        public void ForwardProgress_GrowsWhileStill()
        {
            var pager = new EdgePager(HoldSec, EdgeZone);

            // Через секунду покоя у края кольцо заполнено наполовину.
            for (var k = 0; k <= 30; k++)
            {
                Feed(pager, k * FrameSec, RightOut, true, true, true);
            }

            Assert.Equal(0.5, pager.ForwardProgress, 5);

            // До события (2 секунды) прогресс не доходит.
            Assert.True(pager.ForwardProgress < 1.0);
        }
        [Fact]
        public void BackwardProgress_GrowsWhileStill()
        {
            var pager = new EdgePager(HoldSec, EdgeZone);

            for (var k = 0; k <= 30; k++)
            {
                Feed(pager, k * FrameSec, LeftOut, true, true, true);
            }

            Assert.Equal(0.5, pager.BackwardProgress, 5);
        }

        [Fact]
        public void Reset_RearmsBothSidesAndZeroesProgress()
        {
            var pager = new EdgePager(HoldSec, EdgeZone);
            var events = new List<EdgePageEvent>();
            var times = new List<double>();

            // Половина удержания, затем Reset при входе на экран: прогресс обнулён, взвод стоит.
            CollectEvents(pager, 0, 30, RightOut, true, true, true, events, times);
            pager.Reset();
            Assert.Equal(0.0, pager.ForwardProgress, 9);
            Assert.Equal(0.0, pager.BackwardProgress, 9);
            Assert.False(pager.InForwardZone);
            Assert.False(pager.InBackwardZone);

            // Снова за правый край на 2 секунды: событие приходит без возврата руки в окно.
            CollectEvents(pager, 0, 60, RightOut, true, true, true, events, times);
            Assert.Single(events);
            Assert.Equal(EdgePageEvent.Forward, events[0]);
            Assert.True(Math.Abs(times[0] - 2.0) <= TimeEps, "событие на 2-й секунде, кадр " + times[0]);
        }

        [Fact]
        public void Zones_ReportCursorSide()
        {
            var pager = new EdgePager(HoldSec, EdgeZone);
            Assert.False(pager.InForwardZone);
            Assert.False(pager.InBackwardZone);

            Feed(pager, 0.0, RightOut, true, true, true);
            Assert.True(pager.InForwardZone);
            Assert.False(pager.InBackwardZone);

            Feed(pager, 1.0, RightIn, true, true, true);
            Assert.False(pager.InForwardZone);

            Feed(pager, 2.0, LeftOut, true, true, true);
            Assert.False(pager.InForwardZone);
            Assert.True(pager.InBackwardZone);

            Feed(pager, 3.0, 0.5, true, true, true);
            Assert.False(pager.InForwardZone);
            Assert.False(pager.InBackwardZone);
        }
    }
}
