using System;
using DanceLab.Core.Gestures;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Поверхность вынесенного фильтра One Euro (T111f8sa8): инициализация первым значением,
    /// сильное сглаживание медленного сигнала и пропуск быстрого (медленный и быстрый шаг
    /// считаются по формуле фильтра при шаге 1/30 с: 0,066 против 0,691 за первый кадр),
    /// торможение разгона низким DerivativeCutoffHz, полный сброс. Прежние факты
    /// (GestureCalmTests через GestureTracker) не менялись.
    /// </summary>
    public class OneEuroFilterTests
    {
        private const double Step = 1.0 / 30.0;

        [Fact]
        public void Filter_FirstCall_ReturnsValueAndStarts()
        {
            var filter = new OneEuroFilter(0.3, 0.007, 1.0);
            Assert.False(filter.Started);
            Assert.Equal(0.5, filter.Filter(0.0, 0.5), 12);
            Assert.True(filter.Started);
        }

        [Fact]
        public void Filter_ConstantInput_ReturnsConstant()
        {
            var filter = new OneEuroFilter(0.3, 0.007, 1.0);
            Assert.Equal(2.0, filter.Filter(0.0, 2.0), 12);
            Assert.Equal(2.0, filter.Filter(Step, 2.0), 12);
            Assert.Equal(2.0, filter.Filter(2.0 * Step, 2.0), 12);
        }

        [Fact]
        public void Filter_SlowStep_SmoothsStrongly()
        // Скачок 1 градус за кадр при малом beta (0,007): за первый кадр выход сдвигается
        // только на 0,066 (cutoff держится около minCutoff 0,3 Гц), за пять кадров дойдёт
        // лишь до 0,28 — медленный сигнал сглаживается сильно.
        {
            var filter = new OneEuroFilter(0.3, 0.007, 1.0);
            Assert.Equal(0.0, filter.Filter(0.0, 0.0), 12);
            var first = filter.Filter(Step, 1.0);
            Assert.True(first > 0.0 && first < 0.2, "первый кадр " + first.ToString("0.000"));
            var y = first;
            for (var i = 2; i <= 6; i++)
            {
                y = filter.Filter(i * Step, 1.0);
            }

            Assert.True(y > first && y < 0.5, "после 5 кадров " + y.ToString("0.000"));
        }

        [Fact]
        public void Filter_FastStep_PassesThrough()
        // Тот же скачок при большом beta (2,0): оценка скорости 5,2 поднимает cutoff до
        // 10,7 Гц, за первый кадр выход доходит до 0,69, за второй до 0,89 — быстрый сигнал
        // проходит почти без сглаживания.
        {
            var filter = new OneEuroFilter(0.3, 2.0, 1.0);
            Assert.Equal(0.0, filter.Filter(0.0, 0.0), 12);
            var first = filter.Filter(Step, 1.0);
            Assert.True(first > 0.5, "первый кадр " + first.ToString("0.000"));
            var second = filter.Filter(2.0 * Step, 1.0);
            Assert.True(second > 0.85 && second < 1.0, "второй кадр " + second.ToString("0.000"));
        }

        [Fact]
        public void Filter_DerivativeCutoff_SlowsSpeedResponse()
        // Низкий DerivativeCutoffHz (0,01 против 10) тормозит разгон оценки скорости при
        // beta 1,0: ответ на первый кадр скачка 0,071 против 0,812.
        {
            var slow = new OneEuroFilter(0.3, 1.0, 0.01);
            Assert.Equal(0.0, slow.Filter(0.0, 0.0), 12);
            var ySlow = slow.Filter(Step, 1.0);
            var fast = new OneEuroFilter(0.3, 1.0, 10.0);
            Assert.Equal(0.0, fast.Filter(0.0, 0.0), 12);
            var yFast = fast.Filter(Step, 1.0);
            Assert.True(ySlow < 0.2, "низкий cutoff " + ySlow.ToString("0.000"));
            Assert.True(yFast > 0.6, "высокий cutoff " + yFast.ToString("0.000"));
        }

        [Fact]
        public void Reset_NextCall_Reinitializes()
        {
            var filter = new OneEuroFilter(0.3, 0.007, 1.0);
            Assert.Equal(0.0, filter.Filter(0.0, 0.0), 12);
            var y = filter.Filter(Step, 1.0);
            Assert.True(y < 1.0, "y=" + y.ToString("0.000"));
            filter.Reset();
            Assert.False(filter.Started);
            Assert.Equal(7.0, filter.Filter(2.0 * Step, 7.0), 12);
            Assert.True(filter.Started);
        }
    }
}
