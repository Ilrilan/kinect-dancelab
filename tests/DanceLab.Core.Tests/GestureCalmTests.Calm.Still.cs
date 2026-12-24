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
    /// Признак остановки и точка остановки выданного луча (T110i, T110i4): Still по удержанию
    /// сглаженного направления, начало луча точки остановки — текущее сглаженное значение кадра.
    /// </summary>
    public class GestureCalmStillTests
    {
        [Fact]
        public void Calm_StillFlag_FalseDuringTurnTrueAfterStop()
        // Признак остановки: во время поворота Still ложь (после разгона сглаженного направления);
        // после остановки луча Still становится истинным; луч StillOrigin → StillTip смотрит
        // туда же, куда остановленный выданный луч.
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
            }, 6.5);

            // Во время поворота Still ложь (первые кадры разгона сглаженного направления исключены).
            var firstStillFalseSec = -1.0;
            foreach (var frame in shown)
            {
                if (frame.T >= 1.0 && frame.T < 2.0 && !frame.Still && firstStillFalseSec < 0.0)
                {
                    firstStillFalseSec = frame.T;
                }

                if (frame.T >= 1.2 && frame.T < 2.0)
                {
                    Assert.False(frame.Still, "Still истинен во время поворота при t=" + frame.T.ToString("0.000"));
                }
            }

            // После остановки Still становится истинным; спека ждёт это примерно через 0,3 секунды
            // удержания (StillHoldSec), у сглаженного направления скорость гаснет дольше.
            var stillBackSec = -1.0;
            foreach (var frame in shown)
            {
                if (frame.T >= 2.0 && frame.Still)
                {
                    stillBackSec = frame.T;
                    break;
                }
            }

            Assert.True(stillBackSec > 0.0, "Still не стал истинным после остановки");
            // stillBackSec хранит абсолютное время кадра; порог спеки — задержка после
            // остановки на 2,0 с (Still истинен не позже чем через 0,50 секунды, факт 0,367).
            Assert.True(stillBackSec - 2.0 <= 0.5, "Still стал истинным только при t=" + stillBackSec.ToString("0.000"));

            // В конце луч точки остановки смотрит туда же, куда остановленный выданный луч
            // (не дальше 0,5 градуса), и на само истинное направление поворота.
            var end = shown[shown.Count - 1];
            Assert.True(end.Still, "в конце луч не остановлен");
            var anchorDistance = Math.Sqrt(((end.AnchorAz - end.Az) * (end.AnchorAz - end.Az))
                + ((end.AnchorEl - end.El) * (end.AnchorEl - end.El)));
            // Спека: Still истинен примерно через 0,3 секунды удержания после остановки; факт:
            // сглаженной скорости нужно ещё ~0,07 с, чтобы упасть ниже 12 градусов в секунду,
            // поэтому Still возвращается на 2,367 с (остановка на 2,0 с).
            Assert.True(anchorDistance <= 0.5, "точка остановки от выданного луча " + anchorDistance.ToString("0.000")
                + ", азимут точки остановки " + end.AnchorAz.ToString("0.000")
                + ", Still вернулся при t=" + stillBackSec.ToString("0.000")
                + ", Still стал ложным при t=" + firstStillFalseSec.ToString("0.000"));
            Assert.True(Math.Abs(end.AnchorAz - AzEnd) <= 0.5, "азимут точки остановки " + end.AnchorAz.ToString("0.000")
                + " при истинном " + AzEnd.ToString("0.0") + ", Still вернулся при t=" + stillBackSec.ToString("0.000")
                + ", Still стал ложным при t=" + firstStillFalseSec.ToString("0.000"));
        }

        [Fact]
        public void Calm_StillAnchor_AveragedFromStopStart()
        // Точка остановки считается по кадрам от начала остановки (T110i): рука поворачивается
        // на 30 градусов за 1 секунду и останавливается; через 0,8 секунды после остановки
        // (0,3 секунды до признака Still и 0,5 секунды удержания) луч StillOrigin → StillTip
        // смотрит на истинное направление остановки не хуже 1,0 градуса. Прежнее правило
        // (среднее за последние StillMeanSec 1,5 секунды) тащило бы в окно примерно 0,7 секунды
        // поворота: оценка по коду давало ошибку около 5 градусов.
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

            // Кадр проверки: 2,8 с — остановка на 2,0 с плюс 0,3 с до Still и 0,5 с удержания.
            var check = new ShownFrame();
            var found = false;
            foreach (var frame in shown)
            {
                if (frame.T >= 2.8 - 1e-6)
                {
                    check = frame;
                    found = true;
                    break;
                }
            }

            Assert.True(found, "кадр проверки 2,8 с не найден");
            Assert.True(check.Still, "Still не стал истинным к 2,8 с");
            var error = Math.Sqrt(((check.AnchorAz - AzEnd) * (check.AnchorAz - AzEnd))
                + ((check.AnchorEl - El0) * (check.AnchorEl - El0)));
            Assert.True(error <= 1.0, "точка остановки от истинного направления " + error.ToString("0.000")
                + " (азимут " + check.AnchorAz.ToString("0.000") + " при истинном " + AzEnd.ToString("0.0")
                + ", угол " + check.AnchorEl.ToString("0.000") + ")");
        }

        [Fact]
        public void Calm_StillAnchor_OriginIsCurrentAfterJump()
        // Начало луча и длина луча точки остановки — текущие сглаженные значения кадра (T110i4):
        // в регрессии pregame демо-поза прыгает с левого края на правый не опуская руки,
        // и фильтр начала луча (One Euro 0,3 Гц) ещё догоняет; среднее по кадрам остановки
        // держало бы переходное начало, и решатель настройки сцены не сходился
        // (журнал прогона 19.12.2026). После скачка начала луча на 1,5 метра и остановки руки
        // начало луча точки остановки отстоит от текущего сглаженного не больше чем на 0,02 метра.
        {
            var smoother = new RaySmoother(
                GestureTracker.SmoothMinCutoffHz,
                GestureTracker.SmoothBeta,
                GestureTracker.SmoothDerivativeCutoffHz);
            var detector = new StillPointDetector(
                GestureTracker.StillSpeedDegPerSec,
                GestureTracker.StillHoldSec,
                GestureTracker.StillMeanSec);
            var jumpedOrigin = new Vec3(0.3, 1.42, 2.6); // правый край зоны: на 1,5 м правее левого
            var currentOrigin = new Vec3();
            StillDetection detection = default;
            var stillSince = -1.0;
            for (var i = 0; i <= (int)Math.Round(4.0 / Step); i++)
            {
                var t = i * Step;
                // до 0,9 с рука в левом краю, затем мгновенный скачок начала луча на 1,5 м со
                // сменой направления (новый угол настройки), после скачка рука неподвижна
                var origin = t < 0.9 ? new Vec3(-1.2, 1.42, 2.7) : jumpedOrigin;
                var az = t < 0.9 ? Az0 : Az0 - 23.0;
                var el = t < 0.9 ? El0 : El0 - 1.2;
                var sample = smoother.Filter(t, az, el, origin, ArmM);
                detection = detector.Feed(
                    t, Step, sample.AzimuthDeg, sample.ElevationDeg, sample.Origin, sample.LengthM);
                currentOrigin = sample.Origin;
                if (detection.Still && stillSince < 0.0)
                {
                    stillSince = t;
                }

                if (detection.Still && (t - stillSince) >= 0.8 - 1e-9)
                {
                    break;
                }
            }

            Assert.True(detection.Still, "рука не остановилась за 4 секунды прогона");
            var fromCurrent = (detection.AnchorOrigin - currentOrigin).Length;
            Assert.True(fromCurrent <= 0.02, "начало луча точки остановки от текущего сглаженного "
                + fromCurrent.ToString("0.000") + " м (точка остановки "
                + detection.AnchorOrigin.X.ToString("0.000") + "; " + detection.AnchorOrigin.Y.ToString("0.000")
                + "; " + detection.AnchorOrigin.Z.ToString("0.000") + ", текущее "
                + currentOrigin.X.ToString("0.000") + "; " + currentOrigin.Y.ToString("0.000")
                + "; " + currentOrigin.Z.ToString("0.000") + ")");
        }
    }
}
