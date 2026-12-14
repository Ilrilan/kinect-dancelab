using System;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Тесты плана кадра (S48, T54a): FramingPlan строится один раз по всему треку —
    /// зум каждого кадра это спрос рамки с полями (правила 1-3), с пределами скорости
    /// отдаления (предвидение высокой позы) и приближения (удержание после низкой позы).
    /// Окно 617.667 на 548.707, видео 1920 на 1080; ожидаемый спрос считается независимой
    /// формулой Demand прямо по правилам 1-3, не вызывая код плана.
    /// </summary>
    public class FramingPlanTests
    {
        private const double WinW = 617.667;
        private const double WinH = 548.707;
        private const double VideoW = 1920.0;
        private const double VideoH = 1080.0;

        /// <summary>План по кадрам [t, uMin, vMin, uMax, vMax]; root = центр bbox.</summary>
        private static FramingPlan Plan(params double[][] frames)
        {
            return PlanWindow(WinW, WinH, frames);
        }

        /// <summary>План с произвольным окном (для теста объединения рамки с соседями).</summary>
        private static FramingPlan PlanWindow(double winW, double winH, params double[][] frames)
        {
            var rows = new double[frames.Length][];
            for (var i = 0; i < frames.Length; i++)
            {
                var f = frames[i];
                rows[i] = new[] { f[0], (f[1] + f[3]) / 2, (f[2] + f[4]) / 2, f[1], f[2], f[3], f[4] };
            }

            return new FramingPlan(new CamTrack(rows), winW, winH, VideoW, VideoH);
        }

        /// <summary>
        /// Ожидаемый спрос зума по правилам 1-3 независимой формулой: видимая рамка
        /// (запасы головы и обуви, обрезка по исходному кадру), рамка с полями,
        /// окно/рамка в пикселях источника с клампом 1..MaxAutoZoom.
        /// </summary>
        private static double Demand(double uMin, double vMin, double uMax, double vMax)
        {
            var s = Math.Min(WinW / VideoW, WinH / VideoH);
            var visLeft = Math.Max(0.0, Math.Min(VideoW, uMin));
            var visTop = Math.Max(0.0, Math.Min(VideoH, vMin - FramingPlan.HeadPadRows));
            var visRight = Math.Max(0.0, Math.Min(VideoW, uMax));
            var visBottom = Math.Max(0.0, Math.Min(VideoH, vMax + FrameFollower.ShoePadRows));
            if (visRight - visLeft < FramingPlan.MinVisiblePx || visBottom - visTop < FramingPlan.MinVisiblePx)
            {
                return FramingPlan.MaxAutoZoom;
            }

            var padY = FramingPlan.PadFraction * (visBottom - visTop);
            var padX = Math.Max(FramingPlan.HandPadPx, padY);
            var w = visRight - visLeft + 2 * padX;
            var h = visBottom - visTop + 2 * padY;
            return Math.Max(1.0, Math.Min(FramingPlan.MaxAutoZoom, Math.Min(WinW / s / w, WinH / s / h)));
        }

        [Fact]
        public void PaddedBox_ByContract()
        {
            // один кадр t = 0, bbox [800, 400, 1120, 1000]: видимая высота = 1075 - 352 = 723,
            // padY = 0.03 * 723; бока расширяет HandPadPx (больше padY), верх/низ — padY
            var plan = Plan(new[] { 0.0, 800.0, 400.0, 1120.0, 1000.0 });
            var padY = FramingPlan.PadFraction
                    * ((1000.0 + FrameFollower.ShoePadRows) - (400.0 - FramingPlan.HeadPadRows));

            plan.Box(0, out var left, out var top, out var right, out var bottom);

            Assert.Equal(800.0 - FramingPlan.HandPadPx, left, 9);
            Assert.Equal(400.0 - FramingPlan.HeadPadRows - padY, top, 9);
            Assert.Equal(1120.0 + FramingPlan.HandPadPx, right, 9);
            Assert.Equal(1000.0 + FrameFollower.ShoePadRows + padY, bottom, 9);
        }

        [Fact]
        public void Zoom_IsDemandOfPaddedBox()
        {
            // тот же кадр: зум плана (без соседей и пределов скорости) равен спросу рамки
            var plan = Plan(new[] { 0.0, 800.0, 400.0, 1120.0, 1000.0 });

            Assert.Equal(Demand(800, 400, 1120, 1000), plan.Zoom(0), 9);
            Assert.False(plan.IsCapped(0));
        }

        [Fact]
        public void Zoom_CappedAtMax()
        {
            // узкий кадр [900, 500, 1020, 700]: спрос выше предела — зум упёрся в MaxAutoZoom
            var plan = Plan(new[] { 0.0, 900.0, 500.0, 1020.0, 700.0 });

            Assert.Equal(FramingPlan.MaxAutoZoom, plan.Zoom(0), 9);
            Assert.True(plan.IsCapped(0));
        }

        [Fact]
        public void DegenerateBox_Capped()
        {
            // кадр высотой 5 строк [900, 500, 1020, 505]: зум упёрся в MaxAutoZoom
            var plan = Plan(new[] { 0.0, 900.0, 500.0, 1020.0, 505.0 });

            Assert.Equal(FramingPlan.MaxAutoZoom, plan.Zoom(0), 9);
            Assert.True(plan.IsCapped(0));
        }

        [Fact]
        public void DegenerateBox_OutsideSource()
        {
            // рамка целиком за исходным кадром [2000, 1200, 2010, 1205]: после обрезки
            // видимая рамка пустая — зум упёрся в MaxAutoZoom, значит ветка MinVisiblePx работает
            var plan = Plan(new[] { 0.0, 2000.0, 1200.0, 2010.0, 1205.0 });

            Assert.Equal(FramingPlan.MaxAutoZoom, plan.Zoom(0), 9);
            Assert.True(plan.IsCapped(0));
        }

        [Fact]
        public void VisibleBox_ClippedToSource()
        {
            // bbox [800, 400, 1120, 1060]: 1060 + ShoePadRows > 1080 — видимая рамка обрезана
            // снизу до 1080; высота = 1080 - 352 = 728, padY = 0.03 * 728; рамка с полями
            // считается из обрезанной рамки (низ выступает за исходный кадр)
            var plan = Plan(new[] { 0.0, 800.0, 400.0, 1120.0, 1060.0 });
            var visTop = 400.0 - FramingPlan.HeadPadRows;
            var padY = FramingPlan.PadFraction * (VideoH - visTop);

            plan.Box(0, out var left, out var top, out var right, out var bottom);

            Assert.Equal(800.0 - FramingPlan.HandPadPx, left, 9);
            Assert.Equal(visTop - padY, top, 9);
            Assert.Equal(1120.0 + FramingPlan.HandPadPx, right, 9);
            Assert.Equal(VideoH + padY, bottom, 9);
            Assert.Equal(Demand(800, 400, 1120, 1060), plan.Zoom(0), 9);
        }

        [Fact]
        public void ZoomOut_AnticipatesTallPose()
        {
            // 300 кадров по 1/60 с: 0-118 обычные (спрос Dn), 120-179 высокие (Dt < Dn),
            // 181-299 обычные; кадры 119 и 180 объединяются с соседним высоким обнаружением
            // (правило 1, с 2026-12-14), их спрос тоже Dt. Отдаление предвидит высокую позу:
            // линейно назад с ZoomOutPerSec от кадра 119, пока не упрётся в Dn (до кадра 99);
            // удержание держит Dt полсекунды после высокого спроса (до кадра 210);
            // приближение поднимается с ZoomInPerSec и упирается в Dn.
            var frames = new double[300][];
            for (var i = 0; i < 300; i++)
            {
                frames[i] = i >= 120 && i < 180
                        ? new[] { i / 60.0, 800.0, 300.0, 1120.0, 1000.0 }
                        : new[] { i / 60.0, 800.0, 400.0, 1120.0, 1000.0 };
            }

            var plan = Plan(frames);
            var dn = Demand(800, 400, 1120, 1000);
            var dt = Demand(800, 300, 1120, 1000);
            var rateIn = FramingPlan.ZoomInPerSec / 60.0;
            var rateOut = FramingPlan.ZoomOutPerSec / 60.0;

            Assert.True(dt < dn);
            Assert.Equal(dn, plan.Zoom(98), 9); // предвидение доходит только до кадра 99
            Assert.True(plan.Zoom(100) < dn);
            for (var i = 99; i <= 118; i++)
            {
                Assert.Equal(dt + (119 - i) * rateOut, plan.Zoom(i), 9);
            }

            Assert.Equal(dt, plan.Zoom(119), 9); // объединение с высоким соседом
            Assert.Equal(dt, plan.Zoom(150), 9);
            Assert.Equal(dt, plan.Zoom(180), 9); // объединение с высоким соседом
            Assert.Equal(dt, plan.Zoom(205), 9); // удержание 0.5 с после высокого спроса
            Assert.Equal(10 * rateIn, plan.Zoom(250) - plan.Zoom(240), 9);
            Assert.Equal(dn, plan.Zoom(270), 9);
            for (var i = 0; i < 300; i++)
            {
                var demand = i >= 119 && i <= 180
                        ? Demand(800, 300, 1120, 1000)
                        : Demand(800, 400, 1120, 1000);
                Assert.True(plan.Zoom(i) <= demand + 1e-12);
            }
        }

        [Fact]
        public void VisibleBox_UnionWithNeighbourDetections()
        {
            // три кадра: танцор прыгает вправо и обратно; рамка каждого кадра объединяется
            // с соседними обнаружениями (правило 1, с 2026-12-14) — по горизонтали 100..700
            // у всех трёх: среднего (соседи с двух сторон) и крайних (сосед с одной стороны)
            var plan = PlanWindow(600.0, 500.0,
                    new[] { 0.0, 100.0, 100.0, 200.0, 400.0 },
                    new[] { 0.1, 600.0, 100.0, 700.0, 400.0 },
                    new[] { 0.2, 100.0, 100.0, 200.0, 400.0 });

            var visTop = 100.0 - FramingPlan.HeadPadRows;
            var visBottom = 400.0 + FrameFollower.ShoePadRows;
            var padY = FramingPlan.PadFraction * (visBottom - visTop);
            Assert.True(padY < FramingPlan.HandPadPx); // бока расширяет HandPadPx, не padY

            for (var i = 0; i < 3; i++)
            {
                plan.Box(i, out var left, out var top, out var right, out var bottom);
                Assert.Equal(100.0 - FramingPlan.HandPadPx, left, 9);
                Assert.Equal(700.0 + FramingPlan.HandPadPx, right, 9);
                Assert.Equal(visTop - padY, top, 9);
                Assert.Equal(visBottom + padY, bottom, 9);
            }
        }

        [Fact]
        public void EmptyTrack_CountZero()
        {
            var plan = Plan();

            Assert.Equal(0, plan.Count);
            Assert.Throws<ArgumentOutOfRangeException>(() => plan.Zoom(0));
        }

        [Fact]
        public void Index_OutOfRange()
        {
            var plan = Plan(new[] { 0.0, 800.0, 400.0, 1120.0, 1000.0 });

            Assert.Throws<ArgumentOutOfRangeException>(() => plan.Zoom(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => plan.Zoom(1));
            Assert.Throws<ArgumentOutOfRangeException>(() => plan.IsCapped(1));
            Assert.Throws<ArgumentOutOfRangeException>(() => plan.Box(1, out _, out _, out _, out _));
            Assert.Throws<ArgumentOutOfRangeException>(
                    () => new FramingPlan(new CamTrack(new double[0][]), 0.0, WinH, VideoW, VideoH));
            Assert.Throws<ArgumentOutOfRangeException>(
                    () => new FramingPlan(new CamTrack(new double[0][]), double.NaN, WinH, VideoW, VideoH));
            Assert.Throws<ArgumentNullException>(() => new FramingPlan(null!, WinW, WinH, VideoW, VideoH));
        }
    }
}
