using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using Xunit;
using static DanceLab.Core.Tests.GestureCalmHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Подтягивание выданного луча к сглаженному направлению и сырой луч кадра (T110h4, S127):
    /// покой курсора как состояние CursorCalm, границы отставания и шага, RawOrigin/RawTip.
    /// </summary>
    public class GestureCalmPullTests
    {
        [Fact]
        public void Pull_StopAfter30DegPerSec_ErrorSmallAfterSecond()
        // Подтягивание к центру дрожания (T110h4): рука идёт 30 градусов в секунду одну секунду
        // и останавливается; через 1 секунду после остановки выданное направление отходит от
        // истинного не дальше чем на 0,05 градуса (факт прогона 0,0000): в покое полоса
        // заморозки не действует, выданное направление идёт к сглаженному со скоростью
        // не больше PullSpeedDegPerSec.
        {
            double AzEnd = Az0 + 30.0;
            var shown = RunShowing(t =>
            {
                double az;
                if (t < 1.0)
                {
                    az = Az0;
                }
                else if (t < 2.0)
                {
                    az = Az0 + (30.0 * (t - 1.0));
                }
                else
                {
                    az = AzEnd;
                }

                return Pointing(az, El0, 0.0, 0.0, 0.0, 0.0, 0.0);
            }, 4.5);

            var error = MaxError(shown, 3.0, t => AzEnd, t => El0, out var errorAz, out var errorEl);
            Assert.True(error <= 0.05, "ошибка через 1 с после остановки " + error.ToString("0.000")
                + " (азимут " + errorAz.ToString("0.000") + ", угол " + errorEl.ToString("0.000") + ")");
        }

        [Fact]
        public void Pull_SlowCorrections_LagAndStepBounds()
        // Ровные поправки 3, 8, 12 и 15 градусов в секунду: наибольшее отставание выданного
        // направления от истинного не больше 1,0 / 1,6 / 2,4 / 2,6 градуса — медленные поправки
        // руки проходят (в покое выданное догоняет сглаженное со скоростью PullSpeedDegPerSec,
        // при выходе из покоя заморозка держит отставание на полосе StillDeadbandDeg);
        // наибольший шаг между соседними кадрами в этих рядах не больше 0,70 градуса.
        // Факты прогона: отставание 0,789 / 1,430 / 2,075 / 2,330 градуса (по азимуту, угол 0),
        // наибольший шаг 0,560 градуса (на поправке 15 градусов в секунду).
        {
            var rates = new[] { 3.0, 8.0, 12.0, 15.0 };
            var lagBounds = new[] { 1.0, 1.6, 2.4, 2.6 };
            for (var i = 0; i < rates.Length; i++)
            {
                var rate = rates[i];
                var shown = RunShowing(t =>
                {
                    double az;
                    if (t < 1.0)
                    {
                        az = Az0;
                    }
                    else
                    {
                        az = Az0 + (rate * (t - 1.0));
                    }

                    return Pointing(az, El0, 0.0, 0.0, 0.0, 0.0, 0.0);
                }, 3.0);

                var lag = MaxError(shown, 1.0, t => Az0 + (rate * (t - 1.0)), t => El0, out var lagAz, out var lagEl);
                var step = MaxStep(shown, 1.0, out var stepAz, out var stepEl);
                Assert.True(lag <= lagBounds[i], "поправка " + rate.ToString("0") + " град/с: max отставание "
                    + lag.ToString("0.000") + " (азимут " + lagAz.ToString("0.000") + ", угол " + lagEl.ToString("0.000") + ")");
                Assert.True(step <= 0.70, "поправка " + rate.ToString("0") + " град/с: max шаг "
                    + step.ToString("0.000") + " (азимут " + stepAz.ToString("0.000") + ", угол " + stepEl.ToString("0.000") + ")");
            }
        }

        [Fact]
        public void Pull_FirstFrame_NoCalmIssuedEqualsRaw()
        // Первый кадр наведения: покоя нет, выданный луч равен сырому. Покой курсора —
        // состояние типа CursorCalm (T110h4): первый кадр после сброса — движение, покой
        // включается только со следующего кадра со скоростью сглаженного направления ниже
        // PullEnterSpeedDegPerSec.
        {
            var calm = new CursorCalm(
                GestureTracker.PullEnterSpeedDegPerSec,
                GestureTracker.PullExitSpeedDegPerSec,
                GestureTracker.PullExitHoldSec,
                GestureTracker.PullExitLagDeg);
            Assert.False(calm.Feed(Az0, El0, Az0, El0, Step));
            Assert.True(calm.Feed(Az0, El0, Az0, El0, Step));
            calm.Reset();
            Assert.False(calm.Feed(Az0, El0, Az0, El0, Step));

            var tracker = new GestureTracker();
            var pose = Pointing(Az0, El0, 0.0, 0.0, 0.0, 0.0, 0.0);
            var (rawOrigin, rawTip) = RawRay(pose, PointingHand.Right);
            GestureFrame frame = default!;
            for (var i = 0; i <= 7; i++)
            {
                frame = tracker.Update(i * Step, pose);
            }

            frame = tracker.Update(8 * Step, pose);
            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            Assert.Equal(rawOrigin.X, frame.Pointing.Origin.X, 9);
            Assert.Equal(rawOrigin.Y, frame.Pointing.Origin.Y, 9);
            Assert.Equal(rawOrigin.Z, frame.Pointing.Origin.Z, 9);
            Assert.Equal(rawTip.X, frame.Pointing.Tip.X, 9);
            Assert.Equal(rawTip.Y, frame.Pointing.Tip.Y, 9);
            Assert.Equal(rawTip.Z, frame.Pointing.Tip.Z, 9);
        }

        [Fact]
        public void Pull_AfterStop_IssuedMatchesSmoothed()
        // После остановки за 2 секунды выданный луч совпадает со сглаженным (разница меньше
        // 0,01 градуса, факт прогона 0,000000): в покое полоса заморозки не действует,
        // выданное направление подтянуто к сглаженному. Сглаженное считается параллельным
        // прогоном RaySmoother с теми же константами на тех же сырых кадрах (без шума азимут
        // кадра равен истинному направлению траектории).
        {
            var tracker = new GestureTracker();
            var smoother = new RaySmoother(
                GestureTracker.SmoothMinCutoffHz,
                GestureTracker.SmoothBeta,
                GestureTracker.SmoothDerivativeCutoffHz);
            double AzEnd = Az0 + 30.0;
            double diffAz = 0.0;
            double diffEl = 0.0;
            for (var i = 0; i <= (int)Math.Round(4.5 / Step); i++)
            {
                var t = i * Step;
                double az;
                if (t < 1.0)
                {
                    az = Az0;
                }
                else if (t < 2.0)
                {
                    az = Az0 + (30.0 * (t - 1.0));
                }
                else
                {
                    az = AzEnd;
                }

                var pose = Pointing(az, El0, 0.0, 0.0, 0.0, 0.0, 0.0);
                var frame = tracker.Update(t, pose);
                // Сглаженное считается параллельным прогоном на тех же сырых величинах, что
                // подаёт трекер: сырой луч указания позы (точка глаз → кончик кисти, S127).
                var (rawOrigin, rawTip) = RawRay(pose, PointingHand.Right);
                var (rawAz, rawEl) = RayAngles(rawOrigin, rawTip);
                var sample = smoother.Filter(
                    t, rawAz, rawEl, rawOrigin, (rawTip - rawOrigin).Length);
                if (frame.Pointing.Hand == PointingHand.Right && t >= 4.0)
                {
                    var (issuedAz, issuedEl) = RayAngles(frame.Pointing.Origin, frame.Pointing.Tip);
                    diffAz = Math.Max(diffAz, Math.Abs(issuedAz - sample.AzimuthDeg));
                    diffEl = Math.Max(diffEl, Math.Abs(issuedEl - sample.ElevationDeg));
                }
            }

            var maxDiff = Math.Max(diffAz, diffEl);
            Assert.True(maxDiff < 0.01, "выданный луч от сглаженного через 2 с после остановки "
                + maxDiff.ToString("0.0000") + " (азимут " + diffAz.ToString("0.0000")
                + ", угол " + diffEl.ToString("0.0000") + ")");
        }

        [Fact]
        public void Pull_RawRay_IsPointingRayOfPoseOrZeroWithoutHand()
        // RawOrigin и RawTip (S127, T110h4) — сырой луч указания кадра в системе сенсора:
        // точка глаз (PointingRay.Eye) и кончик кисти (PointingRay.Tip по запасу) позы кадра;
        // при Hand None оба нулевые (до наведения и после HoldOffSec с опущенной рукой).
        {
            var tracker = new GestureTracker();
            var pose = Pointing(Az0, El0, 0.0, 0.0, 0.0, 0.0, 0.0);
            GestureFrame frame = default!;
            for (var i = 0; i <= 7; i++)
            {
                frame = tracker.Update(i * Step, pose);
                Assert.Equal(PointingHand.None, frame.Pointing.Hand);
                Assert.Equal(default, frame.Pointing.RawOrigin);
                Assert.Equal(default, frame.Pointing.RawTip);
            }

            frame = tracker.Update(8 * Step, pose);
            Assert.Equal(PointingHand.Right, frame.Pointing.Hand);
            var (rawOrigin, rawTip) = RawRay(pose, PointingHand.Right);
            Assert.Equal(rawOrigin.X, frame.Pointing.RawOrigin.X, 9);
            Assert.Equal(rawOrigin.Y, frame.Pointing.RawOrigin.Y, 9);
            Assert.Equal(rawOrigin.Z, frame.Pointing.RawOrigin.Z, 9);
            Assert.Equal(rawTip.X, frame.Pointing.RawTip.X, 9);
            Assert.Equal(rawTip.Y, frame.Pointing.RawTip.Y, 9);
            Assert.Equal(rawTip.Z, frame.Pointing.RawTip.Z, 9);

            // Рука опущена (стойка с руками вниз): после HoldOffSec Hand None, сырые нулевые.
            var stance = GestureDemo.Stance();
            for (var i = 9; i <= 25; i++)
            {
                frame = tracker.Update(i * Step, stance);
            }

            Assert.Equal(PointingHand.None, frame.Pointing.Hand);
            Assert.Equal(default, frame.Pointing.RawOrigin);
            Assert.Equal(default, frame.Pointing.RawTip);
        }
    }
}
