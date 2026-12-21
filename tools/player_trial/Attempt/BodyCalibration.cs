// Attempt/BodyCalibration.cs — сущность «калибровка тела» (S61, T111f8i,
// specs/player/trial-architecture.md, раздел «Размеры и размещение», правило о выделенных
// сущностях). Чистый тип: владеет своим состоянием (восемь буферов длин костей, начало
// сбора, время последнего кадра, готовность, длина ноги, словарь длин), без WPF, без видов
// и окна. Применение результата (пропорции призрака в соло) и сброс пола остаются во фиче
// (Features/AttemptFeature.cs): та же последовательность вызовов, что до выноса.
using System;
using System.Collections.Generic;
using DanceLab.Core.Reconstruction;

namespace PlayerTrial
{
    /// <summary>Результат сбора калибровки: возвращается только в тике, когда калибровка зафиксирована.</summary>
    internal readonly struct CalibrationResult
    {
        /// <summary>Collect возвращает значение с полями; конструктор вместо инициализатора —
        /// поля readonly-структуры только для записи в конструкторе (как StartGateTick).</summary>
        public CalibrationResult(double legM, double upperArm, double lowerArm,
            IReadOnlyDictionary<string, LimbLengths> bones)
        {
            LegM = legM;
            UpperArm = upperArm;
            LowerArm = lowerArm;
            Bones = bones;
        }

        public readonly double LegM;   // бедро + голень
        public readonly double UpperArm; // 0, если руки не выучились
        public readonly double LowerArm;
        public readonly IReadOnlyDictionary<string, LimbLengths> Bones;
    }

    /// <summary>Сущность «калибровка тела»: медианы длин костей по первым секундам живого
    /// скелета, потом фиксированы. Чистый тип: владеет своим состоянием, никого не показывает
    /// и ходом танца не распоряжается — результат Collect возвращает значением только в момент
    /// фиксации (применение результата — во фиче).</summary>
    internal sealed class BodyCalibration
    {
        /// <summary>Длительность окна сбора, секунды (T18): HUD фичи показывает, сколько из окна прошло.</summary>
        internal const double CalibrationSeconds = 5.0;

        /// <summary>Калибровка зафиксирована: Collect больше не копит и ничего не меняет.</summary>
        internal bool Calibrated { get; private set; }

        /// <summary>Начало сбора: HUD фичи считает прошедшие секунды (T18); перезапуск вырожденного окна сбрасывает.</summary>
        internal DateTime? CalibStart { get; private set; }

        /// <summary>Медианы длин костей; null — калибровка ещё не собрана.</summary>
        internal IReadOnlyDictionary<string, LimbLengths>? Bones { get; private set; }

        /// <summary>Калиброванная длина ноги, метры.</summary>
        internal double LegM { get; private set; }

        private long lastCalibUs = -1;                            // время последнего кадра, старт −1 (раз на кадр)
        private readonly List<double> armLU = new List<double>(); // плечо слева
        private readonly List<double> armLL = new List<double>(); // предплечье слева
        private readonly List<double> armRU = new List<double>(); // плечо справа
        private readonly List<double> armRL = new List<double>(); // предплечье справа
        private readonly List<double> legLU = new List<double>(); // бедро слева
        private readonly List<double> legLL = new List<double>(); // голень слева
        private readonly List<double> legRU = new List<double>(); // бедро справа
        private readonly List<double> legRL = new List<double>(); // голень справа

        /// <summary>Сброс при смене трекера или профиля (T19): длины костей и лодыжки переживают
        /// перезапуск сессии, но конвенции суставов и координат у трекеров разные; сбор начинается заново.</summary>
        internal void Reset()
        {
            Calibrated = false;
            CalibStart = null;
            lastCalibUs = -1;
            Bones = null;
            LegM = 0;
            armLU.Clear(); armLL.Clear(); armRU.Clear(); armRL.Clear();
            legLU.Clear(); legLL.Clear(); legRU.Clear(); legRL.Clear();
        }

        /// <summary>Пока не откалибровано: копим длины костей реконструктора (раз на кадр);
        /// после CalibrationSeconds считаем медианы и фиксируем. Результат — только в момент
        /// фиксации; null — кадр не скопился или окно ещё идёт.</summary>
        internal CalibrationResult? Collect(IReadOnlyDictionary<string, LimbLengths> lengths, long deviceTimeUs, DateTime nowUtc)
        {
            if (Calibrated || deviceTimeUs == lastCalibUs)
            {
                return null;
            }

            lastCalibUs = deviceTimeUs;
            CalibStart ??= nowUtc;
            if (lengths.TryGetValue("ArmLeft", out var al))
            {
                armLU.Add(al.Upper);
                armLL.Add(al.Lower);
            }

            if (lengths.TryGetValue("ArmRight", out var ar))
            {
                armRU.Add(ar.Upper);
                armRL.Add(ar.Lower);
            }

            if (lengths.TryGetValue("LegLeft", out var ll))
            {
                legLU.Add(ll.Upper);
                legLL.Add(ll.Lower);
            }

            if (lengths.TryGetValue("LegRight", out var lr))
            {
                legRU.Add(lr.Upper);
                legRL.Add(lr.Lower);
            }

            if (CalibStart.HasValue && (nowUtc - CalibStart.Value).TotalSeconds < CalibrationSeconds)
            {
                return null;
            }

            var uArm = Median(armLU, armRU);
            var lArm = Median(armLL, armRL);
            var thigh = Median(legLU, legRU);
            var shin = Median(legLL, legRL);
            if (thigh <= 0 || shin <= 0)
            {
                // вырожденное окно (ноги не выучились): собираем заново, остаёмся на длинах эталона
                CalibStart = nowUtc;
                lastCalibUs = -1;
                armLU.Clear(); armLL.Clear(); armRU.Clear(); armRL.Clear();
                legLU.Clear(); legLL.Clear(); legRU.Clear(); legRL.Clear();
                return null;
            }

            Calibrated = true;

            LegM = thigh + shin;
            var dict = new Dictionary<string, LimbLengths>();
            if (uArm > 0 && lArm > 0)
            {
                dict["ArmLeft"] = new LimbLengths(uArm, lArm);
                dict["ArmRight"] = new LimbLengths(uArm, lArm);
            }

            dict["LegLeft"] = new LimbLengths(thigh, shin);
            dict["LegRight"] = new LimbLengths(thigh, shin);
            Bones = dict;
            return new CalibrationResult(thigh + shin, uArm, lArm, dict);
        }

        /// <summary>Медиана объединения левой и правой конечности.</summary>
        internal static double Median(List<double> a, List<double> b)
        {
            var all = new List<double>(a.Count + b.Count);
            all.AddRange(a);
            all.AddRange(b);
            if (all.Count == 0)
            {
                return 0;
            }

            all.Sort((x, y) => x.CompareTo(y));
            return all.Count % 2 == 1 ? all[all.Count / 2] : 0.5 * (all[(all.Count / 2) - 1] + all[all.Count / 2]);
        }
    }
}
