using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Честные метрики курсора в градусах (T110h5, specs/player/trial-replay.md, раздел
    /// «Спокойный курсор по записи владельца „pointing"»): чистый расчёт CursorMetrics
    /// по синтетической последовательности кадров жестов. Окно не запускается.
    /// </summary>
    public class CursorMetricsTests
    {
        private const double DtSec = 1.0 / 30.0; // шаг кадров записи, 30 кадров в секунду
        private const double ArmM = 0.6;         // длина луча от плеча, метры (произвольно)
        private static readonly Vec3 Shoulder = new Vec3(0.0, 1.5, 0.0);

        /// <summary>Единичное направление луча по азимуту и углу над горизонтом (градусы),
        /// согласованно с формулой трекера Atan2(vX, −vZ).</summary>
        private static Vec3 Dir(double azDeg, double elDeg)
        {
            var az = azDeg * Math.PI / 180.0;
            var el = elDeg * Math.PI / 180.0;
            return new Vec3(Math.Cos(el) * Math.Sin(az), Math.Sin(el), -Math.Cos(el) * Math.Cos(az));
        }

        /// <summary>Кадр жестов: рука, выданный и сырой луч (азимут/угол в градусах),
        /// курсор в долях окна; кадр направленной руки (Directed истина). Рука None —
        /// лучи нулевые, доли NaN, Directed ложь.</summary>
        private static CursorFrameSample Frame(
            double sec, PointingHand hand, double azDeg, double elDeg, double u, double v,
            double rawAzDeg, double rawElDeg)
        {
            if (hand == PointingHand.None)
            {
                return new CursorFrameSample(sec, hand, false, default, default, default, default, double.NaN, double.NaN);
            }

            return new CursorFrameSample(sec, hand, true,
                Shoulder, Shoulder + (Dir(azDeg, elDeg) * ArmM),
                Shoulder, Shoulder + (Dir(rawAzDeg, rawElDeg) * ArmM), u, v);
        }

        /// <summary>Кадр удержания (T110h6): рука ещё показана, но опущена — Directed ложь,
        /// выданный луч стоит на последних значениях, сырой луч задан азимутом и углом.</summary>
        private static CursorFrameSample HoldFrame(
            double sec, PointingHand hand, double issuedAzDeg, double rawAzDeg, double rawElDeg, double u, double v)
        {
            return new CursorFrameSample(sec, hand, false,
                Shoulder, Shoulder + (Dir(issuedAzDeg, 10.0) * ArmM),
                Shoulder, Shoulder + (Dir(rawAzDeg, rawElDeg) * ArmM), u, v);
        }

        /// <summary>Кадр наведения без сырого отставания (выданный луч равен сырому).</summary>
        private static CursorFrameSample Frame(double sec, PointingHand hand, double azDeg, double u, double v)
        {
            return Frame(sec, hand, azDeg, 10.0, u, v, azDeg, 10.0);
        }

        /// <summary>Ряд из count кадров наведения правой рукой с постоянным азимутом,
        /// курсор внутри экрана, кадры через DtSec.</summary>
        private static List<CursorFrameSample> Row(int count, double azDeg)
        {
            var frames = new List<CursorFrameSample>();
            for (var i = 0; i < count; i++)
            {
                frames.Add(Frame(i * DtSec, PointingHand.Right, azDeg, 0.5, 0.5));
            }

            return frames;
        }

        [Fact]
        public void HonestPairs_ExcludeRunStartGapHandLossOffscreenAndChange()
        {
            // Пять подряд кадров наведения: пары (1,2), (2,3), (3,4) честные —
            // пара с первым кадром наведения (0,1) не честная
            Assert.Equal(3, new CursorMetrics(Row(5, 100.0)).HonestPairs);

            // Два кадра: единственная пара — с первым кадром наведения, честных пар нет
            Assert.Equal(0, new CursorMetrics(Row(2, 100.0)).HonestPairs);

            // Пропуск кадра 0,2 с: пара через разрыв (0,2 больше 0,1) не честная
            var gap = new List<CursorFrameSample>
            {
                Frame(0.0, PointingHand.Right, 100.0, 0.5, 0.5),
                Frame(DtSec, PointingHand.Right, 100.0, 0.5, 0.5),
                Frame(DtSec + 0.2, PointingHand.Right, 100.0, 0.5, 0.5),
            };
            Assert.Equal(0, new CursorMetrics(gap).HonestPairs);

            // Потеря руки на кадр: пары до и после пропажи не честные,
            // единственная честная пара — (4,5) внутри нового ряда
            var handLoss = new List<CursorFrameSample>
            {
                Frame(0.0, PointingHand.Right, 100.0, 0.5, 0.5),
                Frame(DtSec, PointingHand.Right, 100.0, 0.5, 0.5),
                Frame(2 * DtSec, PointingHand.None, 100.0, double.NaN, double.NaN),
                Frame(3 * DtSec, PointingHand.Right, 100.0, 0.5, 0.5),
                Frame(4 * DtSec, PointingHand.Right, 100.0, 0.5, 0.5),
                Frame(5 * DtSec, PointingHand.Right, 100.0, 0.5, 0.5),
            };
            Assert.Equal(1, new CursorMetrics(handLoss).HonestPairs);

            // Смена руки: сброс фильтров — после смены честных пар нет (до смены пара (0,1) — с первым кадром)
            var change = new List<CursorFrameSample>
            {
                Frame(0.0, PointingHand.Right, 100.0, 0.5, 0.5),
                Frame(DtSec, PointingHand.Right, 100.0, 0.5, 0.5),
                Frame(2 * DtSec, PointingHand.Left, 100.0, 0.5, 0.5),
                Frame(3 * DtSec, PointingHand.Left, 100.0, 0.5, 0.5),
            };
            Assert.Equal(0, new CursorMetrics(change).HonestPairs);

            // Курсор за краем экрана: пары с кадром за краем не честные,
            // честная пара — (3,4) между кадрами внутри экрана
            var off = Row(5, 100.0);
            off[2] = Frame(2 * DtSec, PointingHand.Right, 100.0, 1.05, 0.5);
            Assert.Equal(1, new CursorMetrics(off).HonestPairs);
        }

        [Fact]
        public void SyntheticSequence_PairsAndDegreesMatchConstruction()
        {
            // Синтетическая последовательность (T110h5): неподвижная рука с белым шумом 0,2 градуса
            // (60 кадров), затем плавный поворот 30 град/с с отставанием выданного луча на 2 градуса
            // (30 кадров), 5 кадров без руки, новый ряд наведения (10 кадров). Посреди первого ряда —
            // кадр с курсором за краем (кадр 25) и разрыв 0,2 с после кадра 39.
            var noise = new Random(42);
            var frames = new List<CursorFrameSample>();
            var t = 0.0;
            for (var i = 0; i < 60; i++)
            {
                var az = 100.0 + ((noise.NextDouble() * 0.4) - 0.2); // белый шум ±0,2 градуса
                frames.Add(Frame(t, PointingHand.Right, az, i == 25 ? 1.05 : 0.5, 0.5));
                t += i == 39 ? 0.2 + DtSec : DtSec; // после кадра 39 пропуск кадра 0,2 с
            }

            for (var i = 0; i < 30; i++)
            {
                var rawAz = 100.0 + (30.0 * i * DtSec); // сырой луч 30 град/с
                // угол возвышения 0: угол между направлениями равен разности азимутов,
                // отставание выданного луча ровно 2 градуса
                frames.Add(Frame(t, PointingHand.Right, rawAz - 2.0, 0.0, 0.5, 0.5, rawAz, 0.0));
                t += DtSec;
            }

            for (var i = 0; i < 5; i++)
            {
                frames.Add(Frame(t, PointingHand.None, 100.0, double.NaN, double.NaN));
                t += DtSec;
            }

            for (var i = 0; i < 10; i++)
            {
                var az = 130.0 + ((noise.NextDouble() * 0.4) - 0.2);
                frames.Add(Frame(t, PointingHand.Right, az, 0.5, 0.5));
                t += DtSec;
            }

            var metrics = new CursorMetrics(frames);

            // Честные пары по построению: первый ряд 59 пар минус пара с первым кадром, две пары
            // с кадром за краем и пара через разрыв = 55; стык рядов +1; поворот 29; новый ряд
            // после пропажи руки 8 (пара с первым кадром ряда не честная)
            Assert.Equal(93, metrics.HonestPairs);

            // Разметка: покой — оба неподвижных ряда, движение — внутренние кадры поворота.
            // Хвост первого ряда в окно ±0,5 секунды ловит начало поворота (до ~5 кадров теряют
            // покой), у краёв поворота окно размазано — границы широкие, суть: и покой, и движение
            // в разметке есть
            Assert.True(metrics.CalmCount >= 50 && metrics.CalmCount <= 70,
                "CalmCount=" + metrics.CalmCount.ToString(System.Globalization.CultureInfo.InvariantCulture));
            Assert.True(metrics.MoveCount >= 10 && metrics.MoveCount <= 30,
                "MoveCount=" + metrics.MoveCount.ToString(System.Globalization.CultureInfo.InvariantCulture));

            // Шаг в градусах: в покое шаги только от шума ±0,2 градуса, то есть не больше 0,4
            // градуса; если бы шаг считался не в градусах (радианы, доли окна), вышло бы за границы
            Assert.True(metrics.StepP99Deg > 0.1,
                "StepP99Deg=" + metrics.StepP99Deg.ToString(System.Globalization.CultureInfo.InvariantCulture));
            Assert.True(metrics.StepP99Deg <= 0.41,
                "StepP99Deg=" + metrics.StepP99Deg.ToString(System.Globalization.CultureInfo.InvariantCulture));
            Assert.True(metrics.ShareStepsOverDeg >= 0.0 && metrics.ShareStepsOverDeg <= 0.05,
                "ShareStepsOverDeg=" + metrics.ShareStepsOverDeg.ToString(System.Globalization.CultureInfo.InvariantCulture));

            // Размах за 1 секунду: у коротких синтетических рядов окно 1 с честно ловит хвост
            // соседнего поворота (у спокойных кадров у стыка рядов размах до ~8 градусов от хода
            // 30 град/с), поэтому здесь только граница конструкции; ожидание спеки «не больше
            // 2,5 градуса по 90-му процентилю» проверяет регрессия --regress capture на записи
            Assert.True(metrics.SpreadP90Deg >= 0.0 && metrics.SpreadP90Deg <= 8.5,
                "SpreadP90Deg=" + metrics.SpreadP90Deg.ToString(System.Globalization.CultureInfo.InvariantCulture));

            // Отставание в градусах: на кадрах поворота (сырой луч 30 град/с больше 20) выданный
            // луч построен ровно на 2 градуса позади сырого
            Assert.Equal(2.0, metrics.RawLagP90Deg, 3);
        }

        [Fact]
        public void RawLag_ExcludesHoldFramesAfterArmDrop()
        {
            // Кадры удержания не входят в отставание (T110h6): ряд из 60 кадров направленной
            // правой руки с постоянным азимутом, затем 12 кадров удержания (Directed ложь) —
            // выданный луч стоит на 100 градусах, сырой уходит по углу места вниз на 2 градуса
            // за кадр (60 град/с при 30 кадрах в секунду). Отставание равно 0.
            var frames = Row(60, 100.0);
            var t = 60 * DtSec;
            for (var i = 0; i < 12; i++)
            {
                frames.Add(HoldFrame(t, PointingHand.Right, 100.0, 100.0, 10.0 - (2.0 * (i + 1)), 0.5, 0.5));
                t += DtSec;
            }

            Assert.Equal(0.0, new CursorMetrics(frames).RawLagP90Deg, 3);
        }

        [Fact]
        public void RawLag_CountsOnlyDirectedFrames()
        {
            // Отставание считается только по направленным кадрам (T110h6): как в тесте
            // отставания — покой (60 кадров), затем поворот 30 град/с с выданным лучом на
            // 2 градуса позади сырого (30 кадров, угол места 0 у обоих лучей); после поворота
            // 12 кадров удержания с опускающимся вниз сырым лучом. Кадры удержания число
            // не портят: RawLagP90Deg остаётся 2,0, как без них.
            var frames = Row(60, 100.0);
            var t = 60 * DtSec;
            for (var i = 0; i < 30; i++)
            {
                var rawAz = 100.0 + (30.0 * i * DtSec);
                frames.Add(Frame(t, PointingHand.Right, rawAz - 2.0, 0.0, 0.5, 0.5, rawAz, 0.0));
                t += DtSec;
            }

            for (var i = 0; i < 12; i++)
            {
                frames.Add(HoldFrame(t, PointingHand.Right, 127.0, 129.0, -2.0 * (i + 1), 0.5, 0.5));
                t += DtSec;
            }

            Assert.Equal(2.0, new CursorMetrics(frames).RawLagP90Deg, 3);
        }

        [Fact]
        public void LogLine_ContainsAllFields()
        {
            var metrics = new CursorMetrics(Row(5, 100.0));
            var line = metrics.LogLine();
            Assert.StartsWith("cursor: спокойных=", line);
            Assert.Contains(" движений=", line);
            Assert.Contains(" пар=", line);
            Assert.Contains(" шагов=", line);
            Assert.Contains(" p99ШагГрад=", line);
            Assert.Contains(" доляШагов>0.36Град=", line);
            Assert.Contains("%", line);
            Assert.Contains(" p90РазмахГрад=", line);
            Assert.Contains(" p90ОтставаниеОтСырогоГрад=", line);
        }

        [Fact]
        public void EmptySequence_GivesZeros()
        {
            var metrics = new CursorMetrics(new List<CursorFrameSample>());
            Assert.Equal(0, metrics.CalmCount);
            Assert.Equal(0, metrics.MoveCount);
            Assert.Equal(0, metrics.HonestPairs);
            Assert.Equal(0.0, metrics.StepP99Deg, 10);
            Assert.Equal(0.0, metrics.RawLagP90Deg, 10);
        }
    }
}
