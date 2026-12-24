using System;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Поверхность вынесенного детектора точки остановки (T111f8sa8): на первом кадре остановки
    /// нет и точка равна входу, остановка признаётся после удержания holdSec, быстрый кадр
    /// сбрасывает счёт, направление точки — среднее по окну остановки (meanSec 0,5 с: кадры
    /// с t от 0,5 до 1,0, среднее 9,125 градуса), начало и длина луча точки — текущие значения
    /// кадра, сброс очищает историю. Скорость 10 градусов в секунду, кадр 1/30 с. Прежние
    /// факты (GestureCalmTests) не менялись.
    /// </summary>
    public class StillPointDetectorTests
    {
        private const double Step = 1.0 / 30.0;

        private static readonly Vec3 Origin = new Vec3(0.1, 1.4, 2.5);

        [Fact]
        public void Feed_FirstFrame_NotStill_AnchorEqualsInput()
        {
            var detector = new StillPointDetector(10.0, 0.5, 0.5);
            var detection = detector.Feed(0.0, Step, 8.0, 10.0, Origin, 0.56);
            Assert.False(detection.Still);
            Assert.Equal(8.0, detection.AnchorAzimuthDeg, 9);
            Assert.Equal(10.0, detection.AnchorElevationDeg, 9);
            Assert.Equal(Origin.X, detection.AnchorOrigin.X, 9);
            Assert.Equal(0.56, detection.AnchorLengthM, 9);
        }

        [Fact]
        public void Feed_SlowDrift_StillAfterHold_AnchorIsWindowMean()
        // Дрейф 0,05 градуса за кадр (1,5 градуса в секунду, ниже порога 10): Still входит
        // на t=0,5 с. Окно точки на t=1,0 с — кадры с t от 0,5 до 1,0 (16 кадров, азимут
        // 8 + 0,05 * 15..30): среднее 8 + 0,05 * 22,5 = 9,125.
        {
            var detector = new StillPointDetector(10.0, 0.5, 0.5);
            StillDetection detection = default!;
            for (var i = 0; i <= 30; i++)
            {
                detection = detector.Feed(i * Step, Step, 8.0 + (0.05 * i), 10.0, Origin, 0.56);
                if (i == 10)
                {
                    Assert.False(detection.Still, "Still на t=" + (i * Step).ToString("0.000"));
                }
            }

            Assert.True(detection.Still);
            Assert.True(Math.Abs(detection.AnchorAzimuthDeg - 9.125) < 1e-9,
                "азимут точки " + detection.AnchorAzimuthDeg.ToString("0.0000"));
            Assert.Equal(10.0, detection.AnchorElevationDeg, 9);
        }

        [Fact]
        public void Feed_FastFrame_ResetsHoldCounter()
        // az 8 (Still входит на 0,5 с), скачок на 20 (счёт сброшен), снова Still только
        // через 0,5 с после кадра с t=0,733, то есть с t=1,233.
        {
            var detector = new StillPointDetector(10.0, 0.5, 0.5);
            StillDetection detection = default!;
            for (var i = 0; i <= 37; i++)
            {
                var az = i <= 20 ? 8.0 : 20.0;
                detection = detector.Feed(i * Step, Step, az, 10.0, Origin, 0.56);
                if (i == 15)
                {
                    Assert.True(detection.Still, "нет Still на t=" + (i * Step).ToString("0.000"));
                }

                if (i == 21)
                {
                    Assert.False(detection.Still, "Still после скачка t=" + (i * Step).ToString("0.000"));
                }

                if (i == 30)
                {
                    Assert.False(detection.Still, "Still раньше удержания t=" + (i * Step).ToString("0.000"));
                }
            }

            Assert.True(detection.Still, "нет Still на t=1,233");
            Assert.Equal(20.0, detection.AnchorAzimuthDeg, 9);
        }

        [Fact]
        public void Feed_AnchorOriginAndLength_AreCurrentFrameValues()
        {
            var detector = new StillPointDetector(10.0, 0.5, 0.5);
            StillDetection detection = default!;
            for (var i = 0; i <= 30; i++)
            {
                detection = detector.Feed(
                    i * Step, Step, 8.0, 10.0,
                    new Vec3(0.1 + (0.001 * i), 1.4, 2.5), 0.56 + (0.001 * i));
            }

            Assert.Equal(0.13, detection.AnchorOrigin.X, 9);
            Assert.Equal(1.4, detection.AnchorOrigin.Y, 9);
            Assert.Equal(0.59, detection.AnchorLengthM, 9);
        }

        [Fact]
        public void Reset_ClearsHistoryAndHoldCounter()
        {
            var detector = new StillPointDetector(10.0, 0.5, 0.5);
            for (var i = 0; i <= 20; i++)
            {
                detector.Feed(i * Step, Step, 8.0, 10.0, Origin, 0.56);
            }

            detector.Reset();
            var detection = detector.Feed(5.0, Step, 3.0, 4.0, new Vec3(0.0, 0.0, 0.0), 1.0);
            Assert.False(detection.Still);
            Assert.Equal(3.0, detection.AnchorAzimuthDeg, 9);
            Assert.Equal(4.0, detection.AnchorElevationDeg, 9);
            Assert.Equal(1.0, detection.AnchorLengthM, 9);
        }
    }
}
