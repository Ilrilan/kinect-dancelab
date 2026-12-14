using System;

namespace DanceLab.View
{
    /// <summary>
    /// Следящий кадр 3D-сцены с призраком (S26, T24; доведение S44, S45, T49; S47, T52):
    /// единый кадр обеих половин — сцена масштабируется и позиционируется по экранной рамке
    /// танцора (ScreenBox из FrameFollower) с поправкой на фактический габарит позы призрака.
    /// Есть рамка (танцор виден): рамка берётся текущего кадра (cur*, S47 — без расширения
    /// по времени), если она валидна (все пять чисел конечные, curBottom > curTop и
    /// curRight > curLeft), иначе объединённая за 1.4 с движения (box*: верх и бока от рамки,
    /// низ — boxBottom, линия пола — feetY). Базовый масштаб = высота выбранной рамки /
    /// рост призрака (пикселей на метр); если фактический габарит позы (с капсулами, куполом
    /// и козырьком) выступает за выбранную рамку больше чем на <see cref="Tolerance"/> (S44),
    /// масштаб уменьшается ровно настолько, чтобы выступ был не больше допуска: отдельно по
    /// высоте (от линии пола до верхней кромки рамки) и по ширине рамки, берётся меньшая
    /// поправка. Позы, помещающиеся с допуском, показываются в базовом масштабе. Линия пола —
    /// линия обуви танцора выбранной рамки (feetY, S32), экранная ось корня — корень танцора
    /// текущего кадра (rootXpx, S45), не центр рамки. Масштаб и линия пола сглаживаются по
    /// времени экспоненциально с шагом gain (S47): без этого призрак растягивался бы на
    /// объединённую рамку перемещения танцора. Первый вызов после конструктора или
    /// <see cref="Reset"/> снапит масштаб и пол к целям. Нет данных о габарите танцора
    /// (нет cams.json) — прежний широкий вид: высота панели покрывает
    /// <see cref="FallbackFieldHeightM"/> метров, пол на 86% высоты панели, корень по центру
    /// панели, без сглаживания.
    /// Цель камеры (в мире, м) следует за корнем призрака с той же инерцией, что у
    /// видео-кадра (S42): шаг gain = min(0.5, 0.2 · sliderZoom) — 0.2 при x1, до 0.5 при x3;
    /// два последовательных звена — первое тянется к корню с шагом gain, второе к первому с
    /// тем же шагом (возвращается второе): та же двухзвенная инерция, что у центра и панорамы
    /// кадра. Первый вызов после конструктора или <see cref="Reset"/> снапит оба звена к
    /// корню призрака. Чистая математика без WPF-типов: панель и рамка задаются числами.
    /// </summary>
    public sealed class SceneFollower
    {
        /// <summary>Прежний базовый вид сцены: высота панели покрывает 3.2 м.</summary>
        public const double FallbackFieldHeightM = 3.2;

        /// <summary>Допуск выступа габарита позы за рамку танцора, пиксели (S44).</summary>
        public const double Tolerance = 30.0;

        private double linkAXm;
        private double linkAZm;
        private double linkBXm;
        private double linkBZm;
        private bool hasTarget;
        private double scaleSmoothed;
        private double floorSmoothed;
        private bool hasView;

        /// <summary>Сброс: следующий вызов Update снапит оба звена камеры к корню призрака (S45) и масштаб с линией пола к целям (S47).</summary>
        public void Reset()
        {
            hasTarget = false;
            hasView = false;
        }

        /// <summary>
        /// Один тик кадра сцены (S44, S45, S47): boxTopPx/boxBottomPx/boxLeftPx/boxRightPx —
        /// объединённая экранная рамка танцора (за 1.4 с движения), feetYPx — линия обуви
        /// танцора объединённой рамки, curTopPx/curBottomPx/curFeetYPx/curLeftPx/curRightPx —
        /// рамка кадра, ближайшего к текущему моменту (без расширения по времени), rootXpx —
        /// экранная X корня танцора текущего кадра (всё из ScreenBox/FrameFollower, пиксели
        /// окна панели), poseWidthM/poseHeightM — фактический габарит позы призрака в метрах
        /// (с капсулами, куполом и козырьком; высота от пола сцены до верхней точки, ширина
        /// вдоль экранной горизонтали камеры сцены), ghostHeightM — рост призрака (м),
        /// panelWpx/panelHpx — панель сцены (пиксели), sliderZoom — множитель слайдера «Кадр»,
        /// rootXm/rootZm — корень призрака в мире (м). Возвращает сглаженные масштаб и линию
        /// пола, экранную ось корня и сглаженную цель камеры (второе звено).
        /// </summary>
        public Frame Update(bool hasBox, double boxTopPx, double boxBottomPx, double boxLeftPx,
                double boxRightPx, double feetYPx, double rootXpx,
                double curTopPx, double curBottomPx, double curFeetYPx,
                double curLeftPx, double curRightPx,
                double poseWidthM, double poseHeightM, double ghostHeightM,
                double panelWpx, double panelHpx, double sliderZoom,
                double rootXm, double rootZm)
        {
            // S42/S47: один шаг сглаживания для масштаба, линии пола и цели камеры
            var gain = Math.Min(0.5, 0.2 * Math.Max(1.0, Math.Min(3.0, sliderZoom)));

            double scalePxPerM;
            double floorScreenY;
            double centerScreenX;
            if (hasBox && ghostHeightM > 0.1 && boxBottomPx - boxTopPx > 0)
            {
                // S47: рамка текущего кадра, если валидна, иначе объединённая за 1.4 с движения
                double top, bottom, floor, left, right;
                if (IsFinite(curTopPx) && IsFinite(curBottomPx) && IsFinite(curFeetYPx)
                        && IsFinite(curLeftPx) && IsFinite(curRightPx)
                        && curBottomPx > curTopPx && curRightPx > curLeftPx)
                {
                    top = curTopPx;
                    bottom = curBottomPx;
                    floor = curFeetYPx;
                    left = curLeftPx;
                    right = curRightPx;
                }
                else
                {
                    top = boxTopPx;
                    bottom = boxBottomPx;
                    floor = feetYPx;
                    left = boxLeftPx;
                    right = boxRightPx;
                }

                // базовый масштаб — призрак растягивается на высоту выбранной рамки
                var baseScale = (bottom - top) / ghostHeightM;

                // S44: фактический габарит позы не выступает за выбранную рамку больше чем на
                // допуск — по высоте меряем от линии пола до верхней кромки, по ширине — рамку
                // целиком; берётся меньшая поправка, позы с допуском остаются в базовом масштабе
                var needH = poseHeightM * baseScale;
                var limitH = floor - top + Tolerance;
                var fitH = IsFinitePositive(poseHeightM) && needH > limitH ? limitH / needH : 1.0;

                var needW = poseWidthM * baseScale;
                var limitW = right - left + Tolerance;
                var fitW = IsFinitePositive(poseWidthM) && needW > limitW ? limitW / needW : 1.0;

                var scaleTarget = baseScale * Math.Min(fitH, fitW);
                var floorTarget = floor; // S32/S47: пол — линия обуви танцора выбранной рамки

                // S47: масштаб и пол сглаживаются по времени; первый тик после конструктора
                // или Reset снапит их к целям, без проползания из нуля
                if (!hasView)
                {
                    scaleSmoothed = scaleTarget;
                    floorSmoothed = floorTarget;
                    hasView = true;
                }
                else
                {
                    scaleSmoothed += gain * (scaleTarget - scaleSmoothed);
                    floorSmoothed += gain * (floorTarget - floorSmoothed);
                }

                scalePxPerM = scaleSmoothed;
                floorScreenY = floorSmoothed;
                centerScreenX = rootXpx; // S45: корень призрака в экранной точке корня танцора
            }
            else
            {
                // fallback: прежний широкий вид — высота панели покрывает FallbackFieldHeightM м,
                // без сглаживания масштаба и пола
                scalePxPerM = panelHpx / FallbackFieldHeightM * FrameFollower.AutoZoomFallback * sliderZoom;
                floorScreenY = 0.86 * panelHpx;
                centerScreenX = panelWpx / 2.0;
            }

            // S45: камера следует за корнем с инерцией видео-кадра (S42): два последовательных
            // звена с шагом gain
            if (!hasTarget)
            {
                linkAXm = rootXm; // первый тик: оба звена снапятся к корню, без проползания из нуля
                linkAZm = rootZm;
                linkBXm = rootXm;
                linkBZm = rootZm;
                hasTarget = true;
            }
            else
            {
                linkAXm += gain * (rootXm - linkAXm);  // первое звено тянется к корню
                linkAZm += gain * (rootZm - linkAZm);
                linkBXm += gain * (linkAXm - linkBXm); // второе — к первому с тем же шагом
                linkBZm += gain * (linkAZm - linkBZm);
            }

            return new Frame(scalePxPerM, floorScreenY, centerScreenX, linkBXm, linkBZm);
        }

        /// <summary>Конечное число (S47): NaN и бесконечность в рамке текущего кадра означают «кадра нет».</summary>
        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        /// <summary>Конечное положительное число (S44): NaN и бесконечность — габарит неизвестен, поправка не применяется.</summary>
        private static bool IsFinitePositive(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value) && value > 0;
        }

        /// <summary>Кадр сцены: числа для отрисовки и цель камеры в мире.</summary>
        public readonly struct Frame
        {
            /// <summary>Пикселей на метр сцены.</summary>
            public readonly double ScalePxPerM;

            /// <summary>Экранная линия пола под корнем эталона.</summary>
            public readonly double FloorScreenY;

            /// <summary>Экранная точка, в которую проецируется корень эталона.</summary>
            public readonly double CenterScreenX;

            /// <summary>Цель камеры в мире по X, м.</summary>
            public readonly double TargetXm;

            /// <summary>Цель камеры в мире по Z, м.</summary>
            public readonly double TargetZm;

            public Frame(double scalePxPerM, double floorScreenY, double centerScreenX,
                    double targetXm, double targetZm)
            {
                ScalePxPerM = scalePxPerM;
                FloorScreenY = floorScreenY;
                CenterScreenX = centerScreenX;
                TargetXm = targetXm;
                TargetZm = targetZm;
            }
        }
    }
}
