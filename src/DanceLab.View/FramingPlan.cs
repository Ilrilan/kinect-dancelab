using System;

namespace DanceLab.View
{
    /// <summary>
    /// План кадра одной камеры (S48): зум и рамка каждого кадра трека, посчитанные один раз
    /// по всему <see cref="CamTrack"/> и размерам окна и видео. Отдаление предвидит высокую
    /// позу заранее (обратный ход не быстрее ZoomOutPerSec), приближение медленное
    /// (не быстрее ZoomInPerSec) и начинается после удержания HoldSec. Правила 1-6
    /// (specs/player/player.md, «Кадрирование по плану трека»):
    /// 1) видимая рамка кадра — bbox с запасами HeadPadRows сверху и ShoePadRows снизу,
    ///    обрезанная по исходному кадру, объединённая с такими же рамками соседних
    ///    обнаружений i-1 и i+1, если они есть (с 2026-12-14, тур run3: объединение
    ///    закрывает промежутки, когда распознавание пропускает кадры на быстрых
    ///    движениях); уже MinVisiblePx — спрос зума равен MaxAutoZoom,
    ///    рамка с полями всё равно считается из объединённой рамки;
    /// 2) рамка с полями — видимая рамка плюс padY = PadFraction высоты сверху и снизу
    ///    и max(HandPadPx, padY) с боков;
    /// 3) спрос зума D_i = clamp(окно/рамка с полями, 1, MaxAutoZoom) в пикселях источника;
    /// 4) удержание R_i — минимум спроса по кадрам за последние HoldSec;
    /// 5) прямой ход F — предел приближения;
    /// 6) обратный ход Z — предел отдаления с предвидением.
    /// Z_i не больше D_i в каждом кадре, поэтому рамка с полями помещается в окно при
    /// зуме Z_i. Чистая математика без WPF-типов.
    /// </summary>
    public sealed class FramingPlan
    {
        public const double HeadPadRows = 48.0;   // строки над верхней кромкой bbox (макушка и волосы)
        public const double HandPadPx = 70.0;     // пиксели за боковыми кромками bbox (кисть дальше запястья)
        public const double PadFraction = 0.03;   // поле безопасности с каждой стороны, доля видимой высоты
        public const double HoldSec = 0.5;        // сколько зум ждёт после низкой позы перед приближением
        public const double ZoomInPerSec = 0.35;  // предел скорости приближения, доли зума в секунду
        public const double ZoomOutPerSec = 0.8;  // предел скорости отдаления
        public const double MaxAutoZoom = 4.0;    // предел авто-зума
        public const double MinVisiblePx = 10.0;  // видимая рамка меньше: спрос зума равен MaxAutoZoom

        private readonly double[] times;    // t_i, секунды (отсортированы, как пишет импортёр)
        private readonly double[] demands;  // D_i: спрос зума кадра (правило 3)
        private readonly double[] zooms;    // Z_i: зум плана (правила 5-6)
        private readonly double[] boxLeft;  // рамка с полями (правило 2), пиксели источника
        private readonly double[] boxTop;
        private readonly double[] boxRight;
        private readonly double[] boxBottom;

        /// <summary>
        /// Строит план по всем кадрам трека: правила 1-3 для каждого кадра, затем удержание,
        /// прямой и обратный ходы (правила 4-6). Пустой трек даёт Count = 0.
        /// </summary>
        public FramingPlan(CamTrack track, double windowW, double windowH, double videoW, double videoH)
        {
            if (track is null)
            {
                throw new ArgumentNullException(nameof(track));
            }

            if (!IsFinite(windowW) || windowW <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(windowW));
            }

            if (!IsFinite(windowH) || windowH <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(windowH));
            }

            if (!IsFinite(videoW) || videoW <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(videoW));
            }

            if (!IsFinite(videoH) || videoH <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(videoH));
            }

            var n = track.Count;
            times = new double[n];
            demands = new double[n];
            zooms = new double[n];
            boxLeft = new double[n];
            boxTop = new double[n];
            boxRight = new double[n];
            boxBottom = new double[n];
            if (n == 0)
            {
                return;
            }

            var s = Math.Min(windowW / videoW, windowH / videoH); // контент в пикселях элемента
            var winW = windowW / s; // окно панели в пикселях источника
            var winH = windowH / s;

            // правило 1: видимая рамка каждого кадра (запасы головы и обуви, обрезка
            // по исходному кадру)
            var visLeft = new double[n];
            var visTop = new double[n];
            var visRight = new double[n];
            var visBottom = new double[n];
            for (var i = 0; i < n; i++)
            {
                track.TryGetFrame(i, out var t, out var uMin, out var vMin, out var uMax, out var vMax);
                times[i] = t;
                visLeft[i] = Math.Max(0.0, Math.Min(videoW, uMin));
                visTop[i] = Math.Max(0.0, Math.Min(videoH, vMin - HeadPadRows));
                visRight[i] = Math.Max(0.0, Math.Min(videoW, uMax));
                visBottom[i] = Math.Max(0.0, Math.Min(videoH, vMax + FrameFollower.ShoePadRows));
            }

            // правило 1 (с 2026-12-14, тур run3): объединение видимыми рамками соседних
            // обнаружений i-1 и i+1 закрывает промежутки, когда распознавание пропускает
            // кадры на быстрых движениях; правила 2-3: рамка с полями и спрос зума
            // по объединённой рамке
            for (var i = 0; i < n; i++)
            {
                var left = visLeft[i];
                var top = visTop[i];
                var right = visRight[i];
                var bottom = visBottom[i];
                if (i > 0)
                {
                    left = Math.Min(left, visLeft[i - 1]);
                    top = Math.Min(top, visTop[i - 1]);
                    right = Math.Max(right, visRight[i - 1]);
                    bottom = Math.Max(bottom, visBottom[i - 1]);
                }

                if (i < n - 1)
                {
                    left = Math.Min(left, visLeft[i + 1]);
                    top = Math.Min(top, visTop[i + 1]);
                    right = Math.Max(right, visRight[i + 1]);
                    bottom = Math.Max(bottom, visBottom[i + 1]);
                }

                var padY = PadFraction * (bottom - top);
                var padX = Math.Max(HandPadPx, padY);
                boxLeft[i] = left - padX;
                boxTop[i] = top - padY;
                boxRight[i] = right + padX;
                boxBottom[i] = bottom + padY;
                if (right - left < MinVisiblePx || bottom - top < MinVisiblePx)
                {
                    demands[i] = MaxAutoZoom; // вырожденная видимая рамка: спрос упёрся в предел
                }
                else
                {
                    demands[i] = Math.Max(1.0, Math.Min(MaxAutoZoom,
                            Math.Min(winW / (boxRight[i] - boxLeft[i]), winH / (boxBottom[i] - boxTop[i]))));
                }
            }

            // правило 4: удержание — минимум спроса по кадрам за последние HoldSec
            var held = new double[n];
            for (var i = 0; i < n; i++)
            {
                var min = demands[i];
                for (var j = i - 1; j >= 0 && times[i] - times[j] <= HoldSec + 1e-9; j--)
                {
                    min = Math.Min(min, demands[j]);
                }

                held[i] = min;
            }

            // правило 5: прямой ход — приближение не быстрее ZoomInPerSec
            zooms[0] = held[0];
            for (var i = 1; i < n; i++)
            {
                zooms[i] = Math.Min(held[i], zooms[i - 1] + ZoomInPerSec * (times[i] - times[i - 1]));
            }

            // правило 6: обратный ход — отдаление не быстрее ZoomOutPerSec, заранее
            for (var i = n - 2; i >= 0; i--)
            {
                zooms[i] = Math.Min(zooms[i], zooms[i + 1] + ZoomOutPerSec * (times[i + 1] - times[i]));
            }
        }

        /// <summary>Число кадров трека.</summary>
        public int Count => times.Length;

        /// <summary>Зум кадра Z_i (правило 6).</summary>
        public double Zoom(int index)
        {
            CheckIndex(index);
            return zooms[index];
        }

        /// <summary>Спрос зума кадра D_i упёрся в <see cref="MaxAutoZoom"/>.</summary>
        public bool IsCapped(int index)
        {
            CheckIndex(index);
            return demands[index] == MaxAutoZoom;
        }

        /// <summary>
        /// Рамка с полями кадра (правило 2, не обрезанная по исходному кадру),
        /// пиксели источника.
        /// </summary>
        public void Box(int index, out double left, out double top, out double right, out double bottom)
        {
            CheckIndex(index);
            left = boxLeft[index];
            top = boxTop[index];
            right = boxRight[index];
            bottom = boxBottom[index];
        }

        private void CheckIndex(int index)
        {
            if (index < 0 || index >= times.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
        }

        /// <summary>Конечное число (не NaN и не бесконечность); net48 — без double.IsFinite.</summary>
        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
