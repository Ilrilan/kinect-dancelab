using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Settings;
using Xunit;
using static DanceLab.Core.Tests.EdgePagerTestsHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Листание у края экрана (specs/player/trial-layout-gesture.md, S149 и подраздел «Ядро»;
    /// задача T110y0). Кадры шагом 1/30 секунды, рука неподвижна, обе страницы доступны, если
    /// в тесте не сказано иное.
    /// </summary>
    public partial class EdgePagerTests
    {
        [Fact]
        public void Forward_TwoSecondsStill_OneEventAtTwoSeconds()
        {
            var pager = new EdgePager(HoldSec, EdgeZone);
            var events = new List<EdgePageEvent>();
            var times = new List<double>();

            CollectEvents(pager, 0, 90, RightOut, true, true, true, events, times);

            Assert.Single(events);
            Assert.Equal(EdgePageEvent.Forward, events[0]);
            Assert.True(Math.Abs(times[0] - 2.0) <= TimeEps, "событие на 2-й секунде, кадр " + times[0]);
            Assert.True(pager.InForwardZone);
            Assert.Equal(0.0, pager.ForwardProgress, 9);
        }
        [Fact]
        public void Forward_SecondEventOnlyAfterReenterIntoWindow()
        {
            var pager = new EdgePager(HoldSec, EdgeZone);
            var events = new List<EdgePageEvent>();
            var times = new List<double>();

            // 0..3 с за правым краем: одно событие, дальше ни одного, пока рука не вернулась.
            CollectEvents(pager, 0, 90, RightOut, true, true, true, events, times);
            Assert.Single(events);

            // 3,0..3,2 с внутри окна (кадры 91-95, u = 0,97 < 1 − 0,02 = 0,98): взвод возвращается;
            // на 3,2 с рука снова за краем.
            CollectEvents(pager, 91, 95, RightIn, true, true, true, events, times);
            Assert.Single(events);

            // 3,2..5,2 с за краем: второе событие Forward на 5,2-й секунде.
            CollectEvents(pager, 96, 156, RightOut, true, true, true, events, times);
            Assert.Equal(2, events.Count);
            Assert.Equal(EdgePageEvent.Forward, events[0]);
            Assert.Equal(EdgePageEvent.Forward, events[1]);
            Assert.True(Math.Abs(times[1] - 5.2) <= TimeEps, "второе событие на 5,2-й секунде, кадр " + times[1]);
        }

        [Fact]
        public void Forward_MovementAtOneAndHalfSecond_HoldRestartsAfterStillReturns()
        {
            var pager = new EdgePager(HoldSec, EdgeZone);
            var events = new List<EdgePageEvent>();
            var times = new List<double>();

            // Рука за краем с 0-й секунды, на 1,5-й задвигалась (один кадр) и снова неподвижна:
            // событие только через 2 секунды после возврата покоя (1,533 + 2 = 3,533 с).
            for (var k = 0; k <= 120; k++)
            {
                var still = k != 45;
                var ev = Feed(pager, k * FrameSec, RightOut, still, true, true);
                if (ev != EdgePageEvent.None)
                {
                    events.Add(ev);
                    times.Add(k * FrameSec);
                }
            }

            Assert.Single(events);
            Assert.Equal(EdgePageEvent.Forward, events[0]);
            Assert.True(Math.Abs(times[0] - 106.0 * FrameSec) <= 1e-9, "событие на 3,533 с, кадр " + times[0]);
        }

        [Fact]
        public void Forward_CanForwardFalse_NoEventsAndZeroProgress()
        {
            var pager = new EdgePager(HoldSec, EdgeZone);
            var events = new List<EdgePageEvent>();
            var times = new List<double>();

            CollectEvents(pager, 0, 90, RightOut, true, canForward: false, canBackward: true, events, times);

            Assert.Empty(events);
            Assert.Equal(0.0, pager.ForwardProgress, 9);
            Assert.True(pager.InForwardZone);
        }

        [Fact]
        public void Forward_OnlyOnePointNineSeconds_NoEvent()
        {
            var pager = new EdgePager(HoldSec, EdgeZone);
            var events = new List<EdgePageEvent>();
            var times = new List<double>();

            CollectEvents(pager, 0, 57, RightOut, true, true, true, events, times);

            Assert.Empty(events);
            Assert.True(pager.ForwardProgress < 1.0);
        }
    }
}
