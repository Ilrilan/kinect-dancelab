using System;
using System.Collections.Generic;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class FrameFollowerTests
    {
        [Fact]
        public void CamTrack_BoxUnionInsideWindow()
        {
            // CamTrack напрямую: объединение bbox кадров в окне, пустое окно -> false
            var track = new CamTrack(new[]
            {
                new[] { 0.0, 320.0, 180.0, 100.0, 50.0, 200.0, 150.0 },
                new[] { 1.0, 320.0, 180.0, 300.0, 100.0, 500.0, 250.0 },
                new[] { 2.0, 320.0, 180.0, 20.0, 30.0, 600.0, 400.0 },
            });

            Assert.Equal(3, track.Count);

            // окно 1.0 с на t=1.0: [0.0 .. 2.0] включительно (условие <=) — все три кадра,
            // объединение (20, 30, 600, 400)
            Assert.True(track.TryGetBox(1.0, 1.0, out var box));
            Assert.Equal(20.0, box.UMin, 12);  // от кадра t=2 (на верхней границе окна)
            Assert.Equal(30.0, box.VMin, 12);  // от кадра t=2
            Assert.Equal(600.0, box.UMax, 12);
            Assert.Equal(400.0, box.VMax, 12);

            // узкое окно 0.1 с на t=1.0 содержит один кадр t=1.0: его bbox без соседей
            Assert.True(track.TryGetBox(1.0, 0.1, out var one));
            Assert.Equal(300.0, one.UMin, 12);
            Assert.Equal(100.0, one.VMin, 12);
            Assert.Equal(500.0, one.UMax, 12);
            Assert.Equal(250.0, one.VMax, 12);

            // окно между кадрами пусто
            Assert.False(track.TryGetBox(1.5, 0.2, out var none));
            Assert.False(new CamTrack(Array.Empty<double[]>()).TryGetBox(0.0, 0.7, out _));
        }

        [Fact]
        public void NearestFrameFoundWithRoundedTimes()
        {
            // (T44/E56) времена кадров округлены до 4 знаков (1.6667), тики таймера дают
            // числа вида 1.666666…: TryGetBox с окном 0 промахивается, TryGetNearest
            // находит ближайший кадр. С кадра 100 bbox сдвинут вправо на 200 px — по
            // рамке видно, какой кадр нашёлся.
            var track = RoundedTimesTrack();

            // воспроизводим проблему: точного кадра 1.6733 нет
            Assert.False(track.TryGetBox(1.6733, 0.0, out _));

            // t = 1.6733 = 1.6667 + 0.0066: ближайший — кадр 100, bbox уже сдвинут
            Assert.True(track.TryGetNearest(1.6733, out var tFrame, out var box));
            Assert.Equal(1.6667, tFrame, 12);
            Assert.Equal(450.0, box.UMin, 12);
            Assert.Equal(140.0, box.VMin, 12);
            Assert.Equal(590.0, box.UMax, 12);
            Assert.Equal(200.0, box.VMax, 12);

            // t = 1.6597 = 1.6667 − 0.007: сосед 1.65 дальше (0.0097 > 0.007) — снова кадр 100
            Assert.True(track.TryGetNearest(1.6597, out tFrame, out box));
            Assert.Equal(1.6667, tFrame, 12);

            // t = 1.68: |1.68−1.6833| = 0.0033 < |1.68−1.6667| = 0.0133 — ближайший кадр 101
            Assert.True(track.TryGetNearest(1.68, out tFrame, out box));
            Assert.Equal(1.6833, tFrame, 12);

            // t = 1.72 между кадрами 1.7167 и 1.7333: ближе 1.7167 (0.0033 против 0.0133)
            Assert.True(track.TryGetNearest(1.72, out tFrame, out box));
            Assert.Equal(1.7167, tFrame, 12);

            // за пределами трека дальше maxGapSec: последний кадр 3.3167, 5.0 дальше 0.05
            Assert.False(track.TryGetNearest(5.0, out _, out _));

            // пустой трек — false
            Assert.False(new CamTrack(Array.Empty<double[]>()).TryGetNearest(1.0, out _, out _));
        }

        [Fact]
        public void NearestRootMatchesFrame()
        {
            // (T44/E56) TryGetRootNearest для t = 1.6733 возвращает root кадра 1.6667
            // (root = центр bbox, сдвинутого с кадра 100: (320+200, 170) = (520, 170))
            var track = RoundedTimesTrack();

            Assert.True(track.TryGetRootNearest(1.6733, out var root));
            Assert.Equal(520.0, root.U, 12);
            Assert.Equal(170.0, root.V, 12);

            // вне трека дальше 0.05 — false
            Assert.False(track.TryGetRootNearest(5.0, out _));

            // TryGetRoot (точное совпадение, отчёт тура) не тронут: 1.6733 промах,
            // 2.0 = 120/60 находит кадр 120 как раньше
            Assert.False(track.TryGetRoot(1.6733, out _));
            Assert.True(track.TryGetRoot(2.0, out var exact));
            Assert.Equal(520.0, exact.U, 12);
        }

        [Fact]
        public void Moment_InterpolatedBetweenDetections()
        {
            // (тур run3, с 2026-12-14) TryGetMoment: рамка и корень момента линейно
            // интерполируются между обнаружениями; до первого и после последнего — крайнее
            var track = Cam(
                    new[] { 0.0, 150.0, 250.0, 100.0, 100.0, 200.0, 400.0 },
                    new[] { 0.1, 650.0, 250.0, 600.0, 100.0, 700.0, 400.0 })["c01"];

            // середина: f = 0.5 — все края и корень между соседями
            Assert.True(track.TryGetMoment(0.05, out var uMin, out var vMin, out var uMax, out var vMax, out var rootU));
            Assert.Equal(350.0, uMin, 12);
            Assert.Equal(100.0, vMin, 12);
            Assert.Equal(450.0, uMax, 12);
            Assert.Equal(400.0, vMax, 12);
            Assert.Equal(400.0, rootU, 12);

            // после последнего обнаружения — рамка и корень крайнего
            Assert.True(track.TryGetMoment(0.2, out uMin, out vMin, out uMax, out vMax, out rootU));
            Assert.Equal(600.0, uMin, 12);
            Assert.Equal(100.0, vMin, 12);
            Assert.Equal(700.0, uMax, 12);
            Assert.Equal(400.0, vMax, 12);
            Assert.Equal(650.0, rootU, 12);

            // до первого обнаружения — рамка и корень крайнего
            Assert.True(track.TryGetMoment(-1.0, out uMin, out vMin, out uMax, out vMax, out rootU));
            Assert.Equal(100.0, uMin, 12);
            Assert.Equal(100.0, vMin, 12);
            Assert.Equal(200.0, uMax, 12);
            Assert.Equal(400.0, vMax, 12);
            Assert.Equal(150.0, rootU, 12);

            // пустой трек — false
            Assert.False(new CamTrack(Array.Empty<double[]>()).TryGetMoment(0.0, out _, out _, out _, out _, out _));
        }
    }
}
