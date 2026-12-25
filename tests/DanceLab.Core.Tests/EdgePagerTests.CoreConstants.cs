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
        // T110y0b (замечание критика K3): новые тесты ведут EdgePager от констант ядра
        // (TuningSettings.DefaultHoldSec и GestureTracker.PageEdgeZone), а не от локальных копий.

        [Fact]
        public void CoreConstants_Forward_At_1_05_OneEventAtDefaultHoldSec()
        {
            var pager = new EdgePager(TuningSettings.DefaultHoldSec, GestureTracker.PageEdgeZone);
            var events = new List<EdgePageEvent>();
            var times = new List<double>();

            CollectEvents(pager, 0, 90, RightOut, true, true, true, events, times);

            Assert.Single(events);
            Assert.Equal(EdgePageEvent.Forward, events[0]);
            Assert.True(Math.Abs(times[0] - TuningSettings.DefaultHoldSec) <= TimeEps, "событие через HoldSec настроек (2,5 с), кадр " + times[0]);
            Assert.True(pager.InForwardZone);
            Assert.Equal(0.0, pager.ForwardProgress, 9);
        }

        [Fact]
        public void CoreConstants_CursorAt_1_02_InWindowButOutOfZone_NoEvent()
        {
            // u = 1,02 за краем окна, но не дальше зоны ядра 0,03 (зона от 1 + 0,03 = 1,03):
            // ни событий, ни признака зоны.
            var pager = new EdgePager(TuningSettings.DefaultHoldSec, GestureTracker.PageEdgeZone);
            var events = new List<EdgePageEvent>();
            var times = new List<double>();

            CollectEvents(pager, 0, 90, 1.02, true, true, true, events, times);

            Assert.Empty(events);
            Assert.Equal(0.0, pager.ForwardProgress, 9);
            Assert.False(pager.InForwardZone);
        }

        [Fact]
        public void CoreConstants_ReenterOnlyTo_0_99_NoSecondEvent()
        {
            var pager = new EdgePager(TuningSettings.DefaultHoldSec, GestureTracker.PageEdgeZone);
            var events = new List<EdgePageEvent>();
            var times = new List<double>();

            // 0..3 с за правым краем: первое событие на 2-й секунде.
            CollectEvents(pager, 0, 90, RightOut, true, true, true, events, times);
            Assert.Single(events);

            // 0,3 с внутри окна у края (u = 0,99 не меньше 1 − ReenterFrac = 0,98): взвод
            // не возвращается.
            CollectEvents(pager, 91, 99, 0.99, true, true, true, events, times);
            Assert.Single(events);

            // Снова за краем на 3 секунды: второго события нет.
            CollectEvents(pager, 100, 190, RightOut, true, true, true, events, times);
            Assert.Single(events);
        }

        [Fact]
        public void CoreConstants_ReenterToExactly_0_98_NoSecondEvent()
        {
            // Граница взвода по факту поведения кода: взвод возвращается при u < 1 − ReenterFrac,
            // то есть строго меньше 0,98 (в double 1 − 0,02 равно 0,98); возврат ровно на 0,98
            // взвод не возвращает — второго события нет.
            var pager = new EdgePager(TuningSettings.DefaultHoldSec, GestureTracker.PageEdgeZone);
            var events = new List<EdgePageEvent>();
            var times = new List<double>();

            CollectEvents(pager, 0, 90, RightOut, true, true, true, events, times);
            Assert.Single(events);

            CollectEvents(pager, 91, 99, 0.98, true, true, true, events, times);
            Assert.Single(events);

            CollectEvents(pager, 100, 190, RightOut, true, true, true, events, times);
            Assert.Single(events);
        }

        [Fact]
        public void CoreConstants_ReenterTo_0_97_SecondEvent()
        {
            // u = 0,97 строго меньше 0,98: взвод возвращается, второе событие через HoldSec
            // настроек (2,5 с) покоя у края (удержание начинается заново с кадра возврата за край, 100/30 с).
            var pager = new EdgePager(TuningSettings.DefaultHoldSec, GestureTracker.PageEdgeZone);
            var events = new List<EdgePageEvent>();
            var times = new List<double>();

            CollectEvents(pager, 0, 90, RightOut, true, true, true, events, times);
            Assert.Single(events);

            CollectEvents(pager, 91, 99, RightIn, true, true, true, events, times);
            Assert.Single(events);

            CollectEvents(pager, 100, 185, RightOut, true, true, true, events, times);
            Assert.Equal(2, events.Count);
            Assert.Equal(EdgePageEvent.Forward, events[1]);
            Assert.True(Math.Abs(times[1] - ((100.0 * FrameSec) + TuningSettings.DefaultHoldSec)) <= 1e-9, "второе событие на 5,833 с, кадр " + times[1]);
        }
    }
}
