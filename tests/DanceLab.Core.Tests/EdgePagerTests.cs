using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Settings;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Листание у края экрана (specs/player/trial-layout-gesture.md, S149 и подраздел «Ядро»;
    /// задача T110y0). Кадры шагом 1/30 секунды, рука неподвижна, обе страницы доступны, если
    /// в тесте не сказано иное.
    /// </summary>
    public class EdgePagerTests
    {
        /// <summary>Время удержания из спеки: 2 секунды (S149).</summary>
        private const double HoldSec = 2.0;

        /// <summary>Глубина зоны у края в долях ширины; курсор в тестах стоит на 1,05 и −0,05.</summary>
        private const double EdgeZone = 0.02;

        /// <summary>Шаг кадров: 1/30 секунды.</summary>
        private const double FrameSec = 1.0 / 30.0;

        /// <summary>Допуск времени события: полкадра.</summary>
        private const double TimeEps = 1.0 / 60.0;

        /// <summary>Позиция курсора за правым краем окна.</summary>
        private const double RightOut = 1.05;

        /// <summary>Позиция курсора за левым краем окна.</summary>
        private const double LeftOut = -0.05;

        /// <summary>Позиция курсора внутри окна у правого края (1 − 0,03 меньше 1 − ReenterFrac).</summary>
        private const double RightIn = 0.97;

        private static EdgePageEvent Feed(EdgePager pager, double tSec, double u, bool still, bool canForward, bool canBackward)
        {
            return pager.Feed(tSec, u, still, canForward, canBackward);
        }

        private static void CollectEvents(EdgePager pager, int fromFrame, int toFrame, double u, bool still, bool canForward, bool canBackward, List<EdgePageEvent> events, List<double> times)
        {
            for (var k = fromFrame; k <= toFrame; k++)
            {
                var ev = Feed(pager, k * FrameSec, u, still, canForward, canBackward);
                if (ev != EdgePageEvent.None)
                {
                    events.Add(ev);
                    times.Add(k * FrameSec);
                }
            }
        }

        [Fact]
        public void Contract_ReenterFrac()
        {
            Assert.Equal(0.02, EdgePager.ReenterFrac);
        }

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
