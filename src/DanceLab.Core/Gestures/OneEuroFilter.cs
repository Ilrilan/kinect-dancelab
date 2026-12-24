using System;

namespace DanceLab.Core.Gestures
{
    // Вынесено из RaySmoother.cs слово в слово (T111f8sa8, правило размеров файлов).

    /// <summary>
    /// Одномерный фильтр One Euro (Casiez и др., 2012): при малой скорости сигнала сглаживание
    /// сильное, при быстрой почти нет (specs/player/trial-gesture-menu.md, T110h3: SmoothMinCutoffHz,
    /// SmoothBeta, SmoothDerivativeCutoffHz). Первый вызов инициализируется значением (без разгона).
    /// </summary>
    public sealed class OneEuroFilter
    {
        private readonly double _minCutoffHz;
        private readonly double _beta;
        private readonly double _derivativeCutoffHz;
        private double _xHat;
        private double _xPrev;
        private double _dxHat;
        private double _tPrev;
        private bool _started;

        /// <summary>
        /// Фильтр с порогом minCutoffHz, коэффициентом скорости beta и сглаживанием оценки
        /// скорости derivativeCutoffHz.
        /// </summary>
        public OneEuroFilter(double minCutoffHz, double beta, double derivativeCutoffHz)
        {
            _minCutoffHz = minCutoffHz;
            _beta = beta;
            _derivativeCutoffHz = derivativeCutoffHz;
        }

        /// <summary>Фильтр уже инициализирован первым значением.</summary>
        public bool Started => _started;

        /// <summary>Полный сброс: следующий вызов инициализируется значением заново.</summary>
        public void Reset()
        {
            _started = false;
        }

        /// <summary>Один отсчёт; возвращает отфильтрованное значение.</summary>
        public double Filter(double tSec, double x)
        {
            if (!_started)
            {
                _started = true;
                _xHat = x;
                _xPrev = x;
                _dxHat = 0.0;
                _tPrev = tSec;
                return x;
            }

            var dt = Math.Max(1e-6, tSec - _tPrev);
            _tPrev = tSec;
            var dx = (x - _xPrev) / dt;
            _xPrev = x;
            _dxHat += Alpha(dt, _derivativeCutoffHz) * (dx - _dxHat);
            var cutoff = _minCutoffHz + (_beta * Math.Abs(_dxHat));
            _xHat += Alpha(dt, cutoff) * (x - _xHat);
            return _xHat;
        }

        /// <summary>Коэффициент фильтра нижних частот с частотой среза cutoffHz на шаге dt.</summary>
        private static double Alpha(double dt, double cutoffHz)
        {
            var tau = 1.0 / (2.0 * Math.PI * Math.Max(1e-6, cutoffHz));
            return 1.0 / (1.0 + (tau / dt));
        }
    }
}
