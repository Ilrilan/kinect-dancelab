using System;
using DanceLab.Core.Gestures;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Поверхность вынесенного покоя курсора (T111f8sa8): на первом кадре после сброса покоя
    /// нет, покой входит при скорости сглаженного ниже порога входа, выходит только после
    /// выдержки fast-кадров (короткий всплеск покой не рвёт) или при отставании выданного
    /// больше порога. Пороги 5 / 30 градусов в секунду, выдержка 0,5 с, отставание 10 градусов,
    /// кадр 1/30 с. Прежние факты (GestureCalmTests) не менялись.
    /// </summary>
    public class CursorCalmTests
    {
        private const double Step = 1.0 / 30.0;

        private static CursorCalm CalmAfterEnter()
        // Первый кадр (сброс) — движения; второй со скоростью 1,5 градуса в секунду — покой.
        {
            var calm = new CursorCalm(5.0, 30.0, 0.5, 10.0);
            Assert.False(calm.Feed(8.0, 10.0, 8.0, 10.0, Step));
            Assert.True(calm.Feed(8.05, 10.0, 8.0, 10.0, Step));
            return calm;
        }

        [Fact]
        public void Feed_FirstFrame_NoCalmThenEntersOnSlow()
        {
            var calm = new CursorCalm(5.0, 30.0, 0.5, 10.0);
            Assert.False(calm.Calm);
            Assert.False(calm.Feed(8.0, 10.0, 8.0, 10.0, Step));
            Assert.True(calm.Feed(8.05, 10.0, 8.0, 10.0, Step));
            Assert.True(calm.Calm);
        }

        [Fact]
        public void Reset_NextFrame_NoCalm()
        {
            var calm = CalmAfterEnter();
            calm.Reset();
            Assert.False(calm.Calm);
            Assert.False(calm.Feed(8.0, 10.0, 8.0, 10.0, Step));
        }

        [Fact]
        public void Feed_FastBelowHold_KeepsCalm_ExitsAfterHold()
        // Скорость сглаженного 30 градусов в секунду: 14 кадров дают 0,467 с — меньше
        // выдержки 0,5 с, покой держится; 15-й кадр набирает выдержку и покой снимает.
        {
            var calm = CalmAfterEnter();
            var az = 8.05;
            for (var i = 1; i <= 14; i++)
            {
                az += 1.0;
                Assert.True(calm.Feed(az, 10.0, az, 10.0, Step), "кадр " + i);
            }

            az += 1.0;
            Assert.False(calm.Feed(az, 10.0, az, 10.0, Step));
        }

        [Fact]
        public void Feed_ShortBurst_KeepsCalm()
        // Всплеск в 3 fast-кадра (0,1 с) не набирает выдержку: следующий медленный кадр
        // обнуляет счёт, покой остаётся.
        {
            var calm = CalmAfterEnter();
            var az = 8.05;
            for (var i = 1; i <= 3; i++)
            {
                az += 1.0;
                Assert.True(calm.Feed(az, 10.0, az, 10.0, Step), "burst кадр " + i);
            }

            Assert.True(calm.Feed(az + 0.05, 10.0, az + 0.05, 10.0, Step));
            Assert.True(calm.Feed(az + 0.1, 10.0, az + 0.1, 10.0, Step));
        }

        [Fact]
        public void Feed_LagBeyondExitLag_ExitsCalm()
        // Скорость сглаженного мала, но выданное отстало на 22 градуса (больше 10):
        // покой снимается сразу.
        {
            var calm = CalmAfterEnter();
            Assert.False(calm.Feed(8.05, 10.0, 30.0, 10.0, Step));
            Assert.False(calm.Calm);
        }
    }
}
