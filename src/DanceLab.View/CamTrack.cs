using System;

namespace DanceLab.View
{
    // T111f8sc1 (дробление FrameFollower.cs): трек камеры вынесен в свой файл,
    // код перенесён слово в слово, открытая поверхность прежняя.
    /// <summary>
    /// Кадры одной камеры из <seq>.cams.json (следящий кадр, S21/T12): строки
    /// [t, rootU, rootV, uMin, vMin, uMax, vMax] — root (u,v) и bbox танцора в пикселях
    /// кадра, t в секундах, отсортированы по t (так пишет импортёр).
    /// </summary>
    public sealed class CamTrack
    {
        private readonly double[][] rows; // [t, rootU, rootV, uMin, vMin, uMax, vMax]

        public CamTrack(double[][] rows)
        {
            this.rows = rows ?? throw new ArgumentNullException(nameof(rows));
        }

        /// <summary>Число кадров трека.</summary>
        public int Count => rows.Length;

        /// <summary>
        /// Расширенный по времени bbox танцора: объединение bbox кадров трека в окне
        /// t ± windowSec (гладкость без пампинга на махах); false, если данных нет.
        /// </summary>
        public bool TryGetBox(double t, double windowSec, out (double UMin, double VMin, double UMax, double VMax) box)
        {
            box = default;
            if (rows.Length == 0)
            {
                return false;
            }

            var lo = 0;
            var hi = rows.Length;
            while (lo < hi)
            {
                var mid = (lo + hi) / 2;
                if (rows[mid][0] < t - windowSec)
                {
                    lo = mid + 1;
                }
                else
                {
                    hi = mid;
                }
            }

            var uMin = double.MaxValue;
            var vMin = double.MaxValue;
            var uMax = double.MinValue;
            var vMax = double.MinValue;
            for (var i = lo; i < rows.Length && rows[i][0] <= t + windowSec; i++)
            {
                uMin = Math.Min(uMin, rows[i][3]);
                vMin = Math.Min(vMin, rows[i][4]);
                uMax = Math.Max(uMax, rows[i][5]);
                vMax = Math.Max(vMax, rows[i][6]);
            }

            if (uMin > uMax)
            {
                return false; // в окне не оказалось ни одного кадра (берём fallback)
            }

            box = (uMin, vMin, uMax, vMax);
            return true;
        }

        /// <summary>
        /// Root (u,v) танцора кадра с временем ровно t (отчёт тура, S34): тот же двоичный поиск,
        /// что в TryGetBox с окном 0; false, если кадра с таким t нет.
        /// </summary>
        public bool TryGetRoot(double t, out (double U, double V) root)
        {
            root = default;
            if (rows.Length == 0)
            {
                return false;
            }

            var lo = 0;
            var hi = rows.Length;
            while (lo < hi)
            {
                var mid = (lo + hi) / 2;
                if (rows[mid][0] < t)
                {
                    lo = mid + 1;
                }
                else
                {
                    hi = mid;
                }
            }

            if (lo >= rows.Length || rows[lo][0] != t)
            {
                return false;
            }

            root = (rows[lo][1], rows[lo][2]);
            return true;
        }

        /// <summary>
        /// Кадр, ближайший к t по |t′ − t| (T44/S42): округление времён в файле до четырёх
        /// знаков (31.9667) и тики по таймеру (числа вида 31.966666…) делают точное
        /// совпадение редким — TryGetBox с окном 0 промахивается. Двоичный поиск позиции
        /// вставки, сравнение двух соседних кадров; при равных расстояниях берётся более
        /// ранний. false, если трек пуст или ближайший кадр дальше maxGapSec.
        /// </summary>
        public bool TryGetNearest(
                double t, out double tFrame,
                out (double UMin, double VMin, double UMax, double VMax) box,
                double maxGapSec = 0.05)
        {
            tFrame = default;
            box = default;
            var index = IndexOfNearest(t);
            if (index < 0 || Math.Abs(rows[index][0] - t) > maxGapSec)
            {
                return false;
            }

            tFrame = rows[index][0];
            box = (rows[index][3], rows[index][4], rows[index][5], rows[index][6]);
            return true;
        }

        /// <summary>
        /// Root (u,v) танцора кадра, ближайшего к t (T44/S42): тот же поиск ближайшего кадра,
        /// что в <see cref="TryGetNearest"/>; false, если трек пуст или ближайший кадр дальше
        /// maxGapSec. Точное совпадение времени (<see cref="TryGetRoot"/>) остаётся для
        /// отчёта тура (S34).
        /// </summary>
        public bool TryGetRootNearest(double t, out (double U, double V) root, double maxGapSec = 0.05)
        {
            root = default;
            var index = IndexOfNearest(t);
            if (index < 0 || Math.Abs(rows[index][0] - t) > maxGapSec)
            {
                return false;
            }

            root = (rows[index][1], rows[index][2]);
            return true;
        }

        /// <summary>
        /// Кадр трека по индексу (план кадра, S48): t и bbox строки rows[index];
        /// false, если индекс вне 0..Count−1.
        /// </summary>
        public bool TryGetFrame(int index, out double t, out double uMin, out double vMin, out double uMax, out double vMax)
        {
            t = default;
            uMin = default;
            vMin = default;
            uMax = default;
            vMax = default;
            if (index < 0 || index >= rows.Length)
            {
                return false;
            }

            var row = rows[index];
            t = row[0];
            uMin = row[3];
            vMin = row[4];
            uMax = row[5];
            vMax = row[6];
            return true;
        }

        /// <summary>
        /// Рамка момента t (тур run3, с 2026-12-14): линейная интерполяция по времени между
        /// предыдущим и следующим обнаружениями — на прыжках ближайшее обнаружение отстаёт
        /// от кадра видео, призрак вставал выше танцора; до первого и после последнего
        /// обнаружения — крайнее. RootU: интерполяция, если конечны оба корня соседей;
        /// конечный один — он; ни одного — NaN. false, если трек пуст.
        /// </summary>
        public bool TryGetMoment(double t, out double uMin, out double vMin, out double uMax, out double vMax, out double rootU)
        {
            return TrackMoment.Get(rows, IndexOfNearest(t), t, out uMin, out vMin, out uMax, out vMax, out rootU);
        }

        /// <summary>
        /// U корня кадра по индексу (строка rows[index][1]); индекс вне 0..Count−1 —
        /// ArgumentOutOfRangeException; не конечное значение возвращается как NaN.
        /// </summary>
        public double RootU(int index)
        {
            if (index < 0 || index >= rows.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            var u = rows[index][1];
            return double.IsNaN(u) || double.IsInfinity(u) ? double.NaN : u;
        }

        /// <summary>Индекс кадра, ближайшего к t, без ограничения расстояния; −1 для пустого трека.</summary>
        public int IndexOfNearest(double t)
        {
            if (rows.Length == 0)
            {
                return -1;
            }

            var lo = 0;
            var hi = rows.Length;
            while (lo < hi)
            {
                var mid = (lo + hi) / 2;
                if (rows[mid][0] < t)
                {
                    lo = mid + 1;
                }
                else
                {
                    hi = mid;
                }
            }

            // lo — первый кадр с t′ >= t: ближайший из него и предыдущего
            if (lo >= rows.Length)
            {
                return rows.Length - 1;
            }

            if (lo == 0)
            {
                return 0;
            }

            return t - rows[lo - 1][0] <= rows[lo][0] - t ? lo - 1 : lo;
        }
    }
}
