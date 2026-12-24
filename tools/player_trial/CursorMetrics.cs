using System;
using System.Collections.Generic;
using System.Globalization;

namespace PlayerTrial
{
    /// <summary>Честные метрики курсора в градусах по последовательности кадров жестов (T110h5;
    /// specs/player/trial-replay.md, «Спокойный курсор по записи владельца „pointing"»).
    /// Разметка покоя и движения — прежнее правило: скорость центрированного среднего направления
    /// (азимут выданного луча, окно ±0,5 секунды) меньше 3 град/с — покой, больше 20 град/с —
    /// движение. Честная пара — соседние кадры непрерывного наведения без сброса фильтров между
    /// ними (рука не исчезала, не менялась, ни один не первый кадр наведения; разрыв ≤0,1 секунды),
    /// обе точки курсора внутри экрана (доли 0..1). Шаг за кадр — угол между направлениями
    /// выданного луча двух кадров пары, в градусах; считается по спокойным честным парам.
    /// Размах — максимум минус минимум азимута выданного луча в окне 1 секунда, в спокойных
    /// кадрах. Отставание — угол между выданным лучом и сырым лучом кадра, только по соседним
    /// кадрам направленной руки одной руки (Directed у обоих, рука не менялась и не None,
    /// разрыв не больше 0,1 секунды), где скорость сырого луча от кадра к кадру больше
    /// 20 град/с; кадры удержания после опускания руки не входят (T110h6). Класс чистый,
    /// без элементов интерфейса: окно собирает кадры и печатает LogLine в журнал регрессии
    /// --regress capture. Геометрия лучей, скорость разметки, честные пары, отставание
    /// и персентиль вынесены в соседние файлы без изменения поведения (T111f8sd3).</summary>
    internal sealed class CursorMetrics
    {
        /// <summary>Спокойный кадр: скорость центрированного среднего направления меньше 3 град/с (прежнее правило разметки).</summary>
        public const double CalmSpeedDegPerSec = 3.0;

        /// <summary>Кадр движения: скорость центрированного среднего направления больше 20 град/с (прежнее правило разметки).</summary>
        public const double MoveSpeedDegPerSec = 20.0;

        /// <summary>Полширины окна среднего направления (±0,5 секунды).</summary>
        public const double MeanWindowHalfSec = 0.5;

        /// <summary>Соседние кадры честной пары не дальше этого разрыва по времени (спека trial-replay, «pointing»).</summary>
        public const double PairMaxGapSec = 0.1;

        /// <summary>Шаг больше этого числа градусов — прыжок (0,36° = 10 пикселей на телевизоре владельца).</summary>
        public const double StepOverDeg = 0.36;

        /// <summary>Полширины окна размаха: окно 1 секунда целиком.</summary>
        public const double SpreadWindowHalfSec = 0.5;

        /// <summary>Кадр отставания: скорость сырого луча больше 20 град/с (спека trial-replay, «pointing»).</summary>
        public const double RawLagSpeedDegPerSec = 20.0;

        /// <summary>Считает метрики по кадрам протокола (T110h5). Пустой список — нули.</summary>
        public CursorMetrics(IReadOnlyList<CursorFrameSample> frames)
        {
            var count = frames.Count;
            if (count == 0)
            {
                return;
            }

            // Азимуты выданного луча кадра (градусы; вне наведения или нулевого луча — NaN)
            var issuedAz = new double[count];
            for (var i = 0; i < count; i++)
            {
                issuedAz[i] = CursorRayGeometry.AzimuthDeg(frames[i].Origin, frames[i].Tip);
            }

            // (а) прежнее правило разметки: скорость центрированного среднего направления
            var issuedSpeed = CursorCalmSpeed.MeanSpeedsDegPerSec(issuedAz, frames);
            var calm = new bool[count];
            for (var i = 0; i < count; i++)
            {
                if (!double.IsNaN(issuedSpeed[i]) && issuedSpeed[i] < CalmSpeedDegPerSec)
                {
                    calm[i] = true;
                    CalmCount++;
                }
                else if (!double.IsNaN(issuedSpeed[i]) && issuedSpeed[i] > MoveSpeedDegPerSec)
                {
                    MoveCount++;
                }
            }

            // (б) честные пары: соседние кадры непрерывного наведения без сброса фильтров
            // (рука не исчезала, не сменилась, ни один не первый кадр наведения), разрыв
            // не больше 0,1 секунды, обе точки курсора внутри экрана
            var honest = CursorHonestPairs.Mark(frames);
            var honestPairs = 0;
            for (var i = 0; i < count; i++)
            {
                if (honest[i])
                {
                    honestPairs++;
                }
            }

            HonestPairs = honestPairs;

            // (в) шаг за кадр в градусах выданного направления по спокойным честным парам
            var steps = new List<double>();
            var stepsOver = 0;
            for (var i = 1; i < count; i++)
            {
                if (!honest[i] || !calm[i - 1] || !calm[i])
                {
                    continue;
                }

                var step = CursorRayGeometry.AngleBetweenDeg(
                    frames[i - 1].Origin, frames[i - 1].Tip, frames[i].Origin, frames[i].Tip);
                if (double.IsNaN(step))
                {
                    continue;
                }

                steps.Add(step);
                if (step > StepOverDeg)
                {
                    stepsOver++;
                }
            }

            StepCount = steps.Count;
            ShareStepsOverDeg = steps.Count == 0 ? 0.0 : (double)stepsOver / steps.Count;
            StepP99Deg = CursorPercentile.Percentile(steps, 0.99);

            // (г) размах выданного направления за 1 секунду (окно 1 с, максимум минус минимум
            // азимута) в спокойных кадрах
            var spreads = new List<double>();
            for (var i = 0; i < count; i++)
            {
                if (!calm[i] || double.IsNaN(issuedAz[i]))
                {
                    continue;
                }

                var min = 0.0;
                var max = 0.0;
                var seen = 0;
                for (var j = 0; j < count; j++)
                {
                    if (double.IsNaN(issuedAz[j]) || frames[j].Sec < frames[i].Sec - SpreadWindowHalfSec
                        || frames[j].Sec > frames[i].Sec + SpreadWindowHalfSec)
                    {
                        continue;
                    }

                    var unwrapped = CursorRayGeometry.WrapDegrees(issuedAz[j] - issuedAz[i]);
                    if (seen == 0)
                    {
                        min = max = unwrapped;
                    }
                    else
                    {
                        min = Math.Min(min, unwrapped);
                        max = Math.Max(max, unwrapped);
                    }

                    seen++;
                }

                if (seen >= 2)
                {
                    spreads.Add(max - min);
                }
            }

            SpreadP90Deg = CursorPercentile.Percentile(spreads, 0.90);

            // (д) отставание выданного направления от сырого луча (T110h6): соседние
            // кадры направленной руки одной руки со скоростью сырого луча больше
            // 20 град/с; кадры удержания после опускания руки (выданный луч стоит
            // на последних значениях, задержка HoldOffSec) не входят: в первом
            // прогоне T110h5 они дали 53 градуса. Считает CursorRawLag.
            RawLagP90Deg = CursorRawLag.P90Deg(frames);
        }

        /// <summary>Спокойных кадров (скорость направления меньше 3 град/с).</summary>
        public int CalmCount { get; }

        /// <summary>Кадров движения (скорость направления больше 20 град/с).</summary>
        public int MoveCount { get; }

        /// <summary>Честных пар соседних кадров непрерывного наведения.</summary>
        public int HonestPairs { get; }

        /// <summary>Шагов между кадрами спокойных честных пар.</summary>
        public int StepCount { get; }

        /// <summary>99-й процентиль шага за кадр в градусах выданного направления (спокойные честные пары).</summary>
        public double StepP99Deg { get; }

        /// <summary>Доля шагов больше 0,36 градуса среди шагов спокойных честных пар (0..1).</summary>
        public double ShareStepsOverDeg { get; }

        /// <summary>Размах выданного направления за 1 секунду, 90-й процентиль, градусы (спокойные кадры).</summary>
        public double SpreadP90Deg { get; }

        /// <summary>Отставание выданного направления от сырого луча, 90-й процентиль, градусы
        /// (только соседние кадры направленной руки одной руки, скорость сырого луча от кадра
        /// к кадру больше 20 град/с; кадры удержания после опускания руки не входят, T110h6).</summary>
        public double RawLagP90Deg { get; }

        /// <summary>Строка журнала регрессии «cursor:» (T110h5): спокойные и двигающиеся кадры,
        /// честные пары, 99-й процентиль шага (градусы), доля шагов больше 0,36 градуса (проценты),
        /// размах за 1 секунду (градусы), отставание от сырого луча (градусы).</summary>
        public string LogLine()
        {
            var inv = CultureInfo.InvariantCulture;
            return "cursor: спокойных=" + CalmCount.ToString(inv)
                + " движений=" + MoveCount.ToString(inv)
                + " пар=" + HonestPairs.ToString(inv)
                + " шагов=" + StepCount.ToString(inv)
                + " p99ШагГрад=" + StepP99Deg.ToString("0.000", inv)
                + " доляШагов>0.36Град=" + (ShareStepsOverDeg * 100.0).ToString("0.00", inv) + "%"
                + " p90РазмахГрад=" + SpreadP90Deg.ToString("0.000", inv)
                + " p90ОтставаниеОтСырогоГрад=" + RawLagP90Deg.ToString("0.000", inv);
        }
    }
}
