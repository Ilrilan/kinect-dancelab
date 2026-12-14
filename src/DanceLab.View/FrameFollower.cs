using System;
using System.Collections.Generic;

namespace DanceLab.View
{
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
            uMin = default;
            vMin = default;
            uMax = default;
            vMax = default;
            rootU = default;
            if (rows.Length == 0)
            {
                return false;
            }

            var i = IndexOfNearest(t);
            int prev;
            int next;
            if (rows[i][0] <= t)
            {
                prev = i;
                next = i + 1 < rows.Length ? i + 1 : -1;
            }
            else
            {
                prev = i - 1 >= 0 ? i - 1 : -1;
                next = i;
            }

            // обоих соседей нет (одно обнаружение): его bbox и корень
            if (prev < 0 && next < 0)
            {
                uMin = rows[0][3];
                vMin = rows[0][4];
                uMax = rows[0][5];
                vMax = rows[0][6];
                rootU = RootU(0);
                return true;
            }

            // один сосед есть — до первого или после последнего обнаружения: крайнее
            if (prev < 0 || next < 0)
            {
                var k = prev >= 0 ? prev : next;
                uMin = rows[k][3];
                vMin = rows[k][4];
                uMax = rows[k][5];
                vMax = rows[k][6];
                rootU = RootU(k);
                return true;
            }

            // доля между соседями по времени, зажата в 0..1 (нулевой шаг времени — рамка prev)
            var prevRow = rows[prev];
            var nextRow = rows[next];
            var f = nextRow[0] > prevRow[0]
                    ? Math.Min(1.0, Math.Max(0.0, (t - prevRow[0]) / (nextRow[0] - prevRow[0])))
                    : 0.0;
            uMin = prevRow[3] + f * (nextRow[3] - prevRow[3]);
            vMin = prevRow[4] + f * (nextRow[4] - prevRow[4]);
            uMax = prevRow[5] + f * (nextRow[5] - prevRow[5]);
            vMax = prevRow[6] + f * (nextRow[6] - prevRow[6]);

            // корень: оба конечные — интерполяция; конечен один — он; ни одного — NaN
            var prevU = RootU(prev);
            var nextU = RootU(next);
            if (!double.IsNaN(prevU) && !double.IsNaN(nextU))
            {
                rootU = prevU + f * (nextU - prevU);
            }
            else if (!double.IsNaN(prevU))
            {
                rootU = prevU;
            }
            else if (!double.IsNaN(nextU))
            {
                rootU = nextU;
            }
            else
            {
                rootU = double.NaN;
            }

            return true;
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

    /// <summary>
    /// Цель и пределы панорамы последнего тика <see cref="FrameFollower.Update"/> (S34, T34):
    /// числовой отчёт тура — zAutoTarget и maxPanX/maxPanY каждого тика записываются, чтобы
    /// тур мог дописать их в отчёт; на поведение следящего кадра значения не влияют.
    /// </summary>
    public readonly struct FrameTarget
    {
        /// <summary>Цель авто-зума тика до сглаживания: по рамке либо AutoZoomFallback в запасном виде.</summary>
        public readonly double ZAutoTarget;

        /// <summary>Предел панорамы тика по горизонтали, пиксели окна (окно не выходит за края контента).</summary>
        public readonly double MaxPanX;

        /// <summary>Предел панорамы тика по вертикали, пиксели окна.</summary>
        public readonly double MaxPanY;

        public FrameTarget(double zAutoTarget, double maxPanX, double maxPanY)
        {
            ZAutoTarget = zAutoTarget;
            MaxPanX = maxPanX;
            MaxPanY = maxPanY;
        }
    }

    /// <summary>
    /// Следящий кадр (S21, T12; S48): авто-зум и панорама видео по плану трека текущей
    /// камеры. <see cref="FramingPlan"/> строится один раз на камеру и набор размеров окна
    /// и видео и кешируется (<see cref="Reset"/> кеш не чистит). Зум тика без сглаживания:
    /// clamp(Z_i · слайдер, 1, MaxTotalZoom). Окно центрируется на сглаженном центре:
    /// по горизонтали — корень танцора кадра i (NaN — центр видимой рамки), по вертикали —
    /// при слайдере 1 линия ног (низ рамки с полями на нижней кромке окна), при слайдере
    /// больше 1 — центр видимой рамки; на каждом тике центр зажимается в допустимый
    /// диапазон (обрезанная по исходному кадру рамка с полями кадра i целиком в окне),
    /// пустой диапазон (кадр у предела зума) заменяется целью, зажатой в границы
    /// исходного кадра. Нет кадра ближе BboxWindowSec — выход последнего удачного тика
    /// без изменений; нет камеры или трек пуст — запасной вид: AutoZoomFallback · слайдер,
    /// панорама 0, рамки нет. ScreenBox — прежняя схема: объединённая рамка за
    /// BboxWindowSec (Left/Top/Right/Bottom/FeetY), рамка кадра i (Cur*) и RootX корня
    /// кадра i (S45) тем же отображением, что окно применяет к видео. LastTarget (S34) —
    /// план без слайдера и пределы панорамы тика. Чистая математика без WPF-типов
    /// (T22, аудит P2.12).
    /// </summary>
    public sealed class FrameFollower
    {
        public const double AutoZoomFallback = 1.6; // база авто-зума без cams.json (прежнее умолчание)
        public const double BboxWindowSec = 0.7;    // окно объединённой рамки ScreenBox и допуск до ближайшего кадра
        public const double ShoePadRows = 75.0;     // обувь ниже лодыжек-ключевых точек, строк источника (худший кадр c05: выпад ~66)
        public const double FootRows = 30.0;        // стопа ниже ключевой точки лодыжки, строк источника (типичная обувь; ShoePadRows остаётся запасом кадрирования)
        public const double MaxTotalZoom = 12.0;    // 4.0 авто × 3.0 слайдер
        public const double CentreGainAtSlider1 = 0.25; // шаг сглаживания центра при слайдере 1 (до 0.5 при слайдере 3)

        /// <summary>
        /// Числовой отчёт тура (S34, T34): план последнего тика Update без слайдера
        /// и пределы панорамы этого тика; заполняется в конце каждого Update, поведение
        /// не меняет.
        /// </summary>
        public FrameTarget LastTarget { get; private set; }

        private readonly Dictionary<string, CamTrack> cameras;
        private Dictionary<string, FramingPlan>? plans;  // кеш планов по камере для одного набора размеров
        private double plansW, plansH, plansVw, plansVh; // размеры окна и видео, на которых построен кеш
        private bool hasOutput;                          // был удачный тик: lastZoom/lastPan*/lastBox валидны
        private double lastZoom, lastPanX, lastPanY;     // выход последнего удачного тика
        private ScreenBox lastBox;
        private bool hasCentre;                          // сглаженный центр уже выставлен
        private double centreU, centreV;                 // сглаженный центр окна, пиксели источника

        public FrameFollower(Dictionary<string, CamTrack> cameras)
        {
            this.cameras = cameras ?? throw new ArgumentNullException(nameof(cameras));
        }

        /// <summary>Сброс: следующий удачный тик ставит центр сразу в цель, до него окно показывает запасной вид.</summary>
        public void Reset(double sliderZoom)
        {
            hasCentre = false;
            hasOutput = false;
        }

        /// <summary>
        /// Один тик следящего кадра: t — текущий момент (с), camera — ключ камеры cams.json,
        /// windowW/windowH — окно панели (ширина контента и высота панели, пиксели элемента),
        /// videoW/videoH — размер источника, sliderZoom — множитель слайдера (округлён и зажат
        /// 1..3 вызывающим). Зум тика — clamp(Z_i · sliderZoom, 1, MaxTotalZoom) по плану
        /// трека, без сглаживания. Возвращает итоговый зум (единый по X/Y), панораму
        /// в пикселях окна и рамку танцора ScreenBox в пикселях окна тем же отображением,
        /// которое окно применяет к видео (масштаб z от центра элемента, затем панорама):
        /// Bottom — низ объединённой рамки за BboxWindowSec с запасом ShoePadRows,
        /// FeetY — линия обуви танцора (S32), Bottom − (ShoePadRows − FootRows)·s·z,
        /// RootX — экранная X корня кадра i (S45; NaN проходит сквозь арифметику),
        /// CurTop/CurBottom/CurFeetY/CurLeft/CurRight — рамка кадра i (S47, без расширения
        /// по времени); без объединённой рамки — default. Нет кадра ближе BboxWindowSec —
        /// выход последнего удачного тика без изменений (до него — запасной вид);
        /// нет камеры или трек пуст — запасной вид.
        /// </summary>
        public (double Zoom, double PanX, double PanY, ScreenBox Box) Update(
                double t, string? camera, double windowW, double windowH,
                double videoW, double videoH, double sliderZoom)
        {
            var s = Math.Min(windowW / videoW, windowH / videoH); // контент в пикселях элемента

            // шаг 1: камеры нет или трек пуст — запасной вид
            if (!cameras.TryGetValue(camera ?? string.Empty, out var track) || track.Count == 0)
            {
                return FallbackView(sliderZoom, s, windowW, windowH, videoW, videoH);
            }

            // шаг 2: ближайший кадр; нет кадра рядом — держим выход последнего удачного тика
            var i = track.IndexOfNearest(t);
            var hasFrame = track.TryGetFrame(i, out var tFrame, out var uMin, out var vMin, out var uMax, out var vMax);
            if (i < 0 || !hasFrame || Math.Abs(tFrame - t) > BboxWindowSec)
            {
                if (hasOutput)
                {
                    return (lastZoom, lastPanX, lastPanY, lastBox); // LastTarget не трогаем
                }

                return FallbackView(sliderZoom, s, windowW, windowH, videoW, videoH);
            }

            // значения момента t: рамка и корень, интерполированные между обнаружениями
            // (тур run3, с 2026-12-14); трек непуст — true гарантировано
            track.TryGetMoment(t, out var mUMin, out var mVMin, out var mUMax, out var mVMax, out var momentRootU);

            // шаг 3: зум по плану трека, без сглаживания
            var plan = GetPlan(camera ?? string.Empty, track, windowW, windowH, videoW, videoH);
            var z = Math.Max(1.0, Math.Min(MaxTotalZoom, plan.Zoom(i) * sliderZoom));

            // шаг 4: окно панели в пикселях источника
            var winW = windowW / (s * z);
            var winH = windowH / (s * z);

            // шаг 5: рамка с полями кадра i, обрезанная по исходному кадру, и допустимый
            // диапазон центра окна (рамка с полями целиком в окне)
            plan.Box(i, out var pl, out var pt, out var pr, out var pb);
            var cpl = Math.Max(pl, 0.0);
            var cpr = Math.Min(pr, videoW);
            var cpt = Math.Max(pt, 0.0);
            var cpb = Math.Min(pb, videoH);
            var loU = Math.Max(cpr - winW / 2.0, winW / 2.0);
            var hiU = Math.Min(cpl + winW / 2.0, videoW - winW / 2.0);
            var loV = Math.Max(cpb - winH / 2.0, winH / 2.0);
            var hiV = Math.Min(cpt + winH / 2.0, videoH - winH / 2.0);

            // шаг 6: цель центра — корень танцора по горизонтали (NaN — центр видимой рамки);
            // по вертикали при слайдере 1 — линия ног (низ рамки с полями на нижней кромке
            // окна), при слайдере больше 1 — центр видимой рамки. Видимая рамка — значения
            // момента t, интерполированные между обнаружениями (тур run3, с 2026-12-14)
            var visLeft = Math.Max(mUMin, 0.0);
            var visRight = Math.Min(mUMax, videoW);
            var visTop = Math.Max(mVMin - FramingPlan.HeadPadRows, 0.0);
            var visBottom = Math.Min(mVMax + ShoePadRows, videoH);
            var rootU = momentRootU;
            var tu = double.IsNaN(rootU) ? (visLeft + visRight) / 2.0 : rootU;
            var tv = sliderZoom > 1.0 ? (visTop + visBottom) / 2.0 : cpb - winH / 2.0;

            // шаг 7: пустой диапазон (рамка с полями не помещается, кадр у предела зума) —
            // центр равен цели, зажатой в границы исходного кадра
            if (loU > hiU)
            {
                loU = hiU = Math.Max(winW / 2.0, Math.Min(videoW - winW / 2.0, tu));
            }

            if (loV > hiV)
            {
                loV = hiV = Math.Max(winH / 2.0, Math.Min(videoH - winH / 2.0, tv));
            }

            // шаг 8: сглаживание центра; первый удачный тик после конструктора или Reset
            // ставит центр сразу в цель; зажим в допустимый диапазон держит рамку с полями
            // внутри окна независимо от отставания сглаживания
            var gain = Math.Min(0.5, CentreGainAtSlider1 * Math.Max(1.0, Math.Min(3.0, sliderZoom)));
            if (!hasCentre)
            {
                centreU = Math.Max(loU, Math.Min(hiU, tu));
                centreV = Math.Max(loV, Math.Min(hiV, tv));
                hasCentre = true;
            }
            else
            {
                centreU = Math.Max(loU, Math.Min(hiU, centreU + gain * (tu - centreU)));
                centreV = Math.Max(loV, Math.Min(hiV, centreV + gain * (tv - centreV)));
            }

            // шаг 9: панорама — окно центрируется на сглаженном центре
            var panX = -(centreU - videoW / 2.0) * s * z;
            var panY = -(centreV - videoH / 2.0) * s * z;

            // шаг 10: рамка танцора в пикселях окна — прежняя схема; Cur-рамка и RootX —
            // значения момента t, интерполированные между обнаружениями (тур run3,
            // с 2026-12-14), объединённая рамка box, bottom и feetY — как раньше
            var hasBox = TryGetAutoFrame(t, camera, BboxWindowSec, out var box);
            ScreenBox screenBox;
            if (hasBox)
            {
                var bottom = windowH / 2.0 + (box.VMax + ShoePadRows - videoH / 2.0) * s * z + panY;
                // линия обуви танцора (S32): из того же s и z, низ рамки минус запас кадрирования сверх обуви
                var feetY = bottom - ((ShoePadRows - FootRows) * s * z);
                // S45: корень танцора кадра i тем же отображением, что Left/Right;
                // NaN (корень не конечный) проходит сквозь арифметику как NaN
                var rootX = windowW / 2.0 + (rootU - videoW / 2.0) * s * z + panX;
                // S47: рамка момента t (интерполяция между обнаружениями) тем же
                // отображением, низ с тем же запасом ShoePadRows, что у объединённой рамки
                var curBottom = windowH / 2.0 + (mVMax + ShoePadRows - videoH / 2.0) * s * z + panY;
                var curTop = windowH / 2.0 + (mVMin - videoH / 2.0) * s * z + panY;
                var curFeetY = curBottom - ((ShoePadRows - FootRows) * s * z);
                var curLeft = windowW / 2.0 + (mUMin - videoW / 2.0) * s * z + panX;
                var curRight = windowW / 2.0 + (mUMax - videoW / 2.0) * s * z + panX;
                screenBox = new ScreenBox(
                        windowW / 2.0 + (box.UMin - videoW / 2.0) * s * z + panX,
                        windowH / 2.0 + (box.VMin - videoH / 2.0) * s * z + panY,
                        windowW / 2.0 + (box.UMax - videoW / 2.0) * s * z + panX,
                        bottom,
                        feetY,
                        rootX,
                        curTop,
                        curBottom,
                        curFeetY,
                        curLeft,
                        curRight);
            }
            else
            {
                screenBox = default; // объединённой рамки нет — рамки нет
            }

            // шаг 11: числовой отчёт тура (S34) — план без слайдера и пределы панорамы тика
            var maxPanX = Math.Max(0.0, (z * s * videoW - windowW) / 2.0);
            var maxPanY = Math.Max(0.0, (z * s * videoH - windowH) / 2.0);
            LastTarget = new FrameTarget(plan.Zoom(i), maxPanX, maxPanY);

            // шаг 12: запомнить выход удачного тика
            lastZoom = z;
            lastPanX = panX;
            lastPanY = panY;
            lastBox = screenBox;
            hasOutput = true;

            return (z, panX, panY, screenBox);
        }

        /// <summary>Запасной вид: зум AutoZoomFallback·слайдер, панорама 0, рамки нет; центр сброшен — первый удачный тик ставит его сразу в цель; пределы панорамы по тому же зуму.</summary>
        private (double Zoom, double PanX, double PanY, ScreenBox Box) FallbackView(
                double sliderZoom, double s, double windowW, double windowH, double videoW, double videoH)
        {
            var zoom = AutoZoomFallback * sliderZoom;
            LastTarget = new FrameTarget(
                    AutoZoomFallback,
                    Math.Max(0.0, (zoom * s * videoW - windowW) / 2.0),
                    Math.Max(0.0, (zoom * s * videoH - windowH) / 2.0));
            hasCentre = false;
            hasOutput = false;
            return (zoom, 0.0, 0.0, default);
        }

        /// <summary>Расширенный по времени bbox танцора текущей камеры (окно windowSec вокруг t); false, если камеры/данных нет.</summary>
        private bool TryGetAutoFrame(double t, string? camera, double windowSec, out (double UMin, double VMin, double UMax, double VMax) box)
        {
            box = default;
            return cameras.TryGetValue(camera ?? string.Empty, out var track)
                    && track.TryGetBox(t, windowSec, out box);
        }

        /// <summary>
        /// План камеры (S48): строится один раз на набор размеров окна и видео и
        /// переиспользуется; смена любого размера перестраивает кеш целиком.
        /// </summary>
        private FramingPlan GetPlan(string camera, CamTrack track, double windowW, double windowH, double videoW, double videoH)
        {
            if (plans == null || plansW != windowW || plansH != windowH || plansVw != videoW || plansVh != videoH)
            {
                plans = new Dictionary<string, FramingPlan>();
                plansW = windowW;
                plansH = windowH;
                plansVw = videoW;
                plansVh = videoH;
            }

            if (!plans.TryGetValue(camera, out var plan))
            {
                plan = new FramingPlan(track, windowW, windowH, videoW, videoH);
                plans.Add(camera, plan);
            }

            return plan;
        }
    }
}
