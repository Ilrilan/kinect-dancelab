using System;
using System.Collections.Generic;

namespace DanceLab.View
{
    // T111f8sc1 (дробление FrameFollower.cs): CamTrack, FrameTarget и кеш планов
    // (FramingPlanCache) вынесены в свои файлы; открытая поверхность прежняя,
    // код перенесён слово в слово.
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
        private readonly FramingPlanCache planCache = new FramingPlanCache(); // кеш планов по камере для одного набора размеров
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
            var plan = planCache.Get(camera ?? string.Empty, track, windowW, windowH, videoW, videoH);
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
    }
}
