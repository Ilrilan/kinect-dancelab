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
        public void Backward_TwoSeconds_OneEventThenNoSecondWithoutReenter()
        {
            var pager = new EdgePager(HoldSec, EdgeZone);
            var events = new List<EdgePageEvent>();
            var times = new List<double>();

            // 0..3 с за левым краем, обе страницы доступны: одно событие Backward на 2-й секунде.
            CollectEvents(pager, 0, 90, LeftOut, true, true, true, events, times);
            Assert.Single(events);
            Assert.Equal(EdgePageEvent.Backward, events[0]);
            Assert.True(Math.Abs(times[0] - 2.0) <= TimeEps, "событие на 2-й секунде, кадр " + times[0]);
            Assert.True(pager.InBackwardZone);

            // Рука остаётся у края до 5 с: повторного события нет — после переворота руку
            // уводят обратно в окно (S149).
            CollectEvents(pager, 91, 150, LeftOut, true, true, true, events, times);
            Assert.Single(events);

            // Курсор вернулся в окно от левого края (u = 0,03 > ReenterFrac) на один кадр,
            // рука снова у края: второе событие через 2 секунды покоя.
            CollectEvents(pager, 151, 151, 0.03, true, true, true, events, times);
            CollectEvents(pager, 152, 212, LeftOut, true, true, true, events, times);
            Assert.Equal(2, events.Count);
            Assert.Equal(EdgePageEvent.Backward, events[1]);
            Assert.True(Math.Abs(times[1] - 212.0 * FrameSec) <= 1e-9, "второе событие на 7,067 с, кадр " + times[1]);
        }

        [Fact]
        public void Backward_CanBackwardFalse_NoEventsAndZeroProgress()
        {
            // Первая страница: назад листать нечего, прогресс не копится, зона при этом видна.
            var pager = new EdgePager(HoldSec, EdgeZone);
            var events = new List<EdgePageEvent>();
            var times = new List<double>();

            CollectEvents(pager, 0, 90, LeftOut, true, true, canBackward: false, events, times);

            Assert.Empty(events);
            Assert.Equal(0.0, pager.BackwardProgress, 9);
            Assert.True(pager.InBackwardZone);
        }
    }
}
