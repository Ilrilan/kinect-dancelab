using System;
using System.Collections.Generic;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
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

    /// <summary>Отфильтрованные значения луча наведения на одном кадре.</summary>
    public readonly struct RaySample
    {
        public RaySample(double azimuthDeg, double elevationDeg, Vec3 shoulder, double lengthM)
        {
            AzimuthDeg = azimuthDeg;
            ElevationDeg = elevationDeg;
            Shoulder = shoulder;
            LengthM = lengthM;
        }

        /// <summary>Азимут луча, градусы (развёрнутый, без скачка через 180).</summary>
        public double AzimuthDeg { get; }

        /// <summary>Угол луча над горизонтом, градусы.</summary>
        public double ElevationDeg { get; }

        /// <summary>Отфильтрованное плечо, система сенсора, метры.</summary>
        public Vec3 Shoulder { get; }

        /// <summary>Отфильтрованная длина руки плечо → запястье, метры.</summary>
        public double LengthM { get; }
    }

    /// <summary>
    /// Успокоение луча наведения (specs/player/trial-gesture-menu.md, T110h): азимут (с разворотом
    /// скачков через 180) и угол над горизонтом, плечо (три координаты) и длина руки проходят
    /// фильтры One Euro; первый кадр наведения инициализирует фильтры сырыми значениями.
    /// </summary>
    public sealed class RaySmoother
    {
        private readonly OneEuroFilter _azimuth;
        private readonly OneEuroFilter _elevation;
        private readonly OneEuroFilter _shoulderX;
        private readonly OneEuroFilter _shoulderY;
        private readonly OneEuroFilter _shoulderZ;
        private readonly OneEuroFilter _length;
        private double _azimuthUnwrapped;

        public RaySmoother(double minCutoffHz, double beta, double derivativeCutoffHz)
        {
            _azimuth = new OneEuroFilter(minCutoffHz, beta, derivativeCutoffHz);
            _elevation = new OneEuroFilter(minCutoffHz, beta, derivativeCutoffHz);
            _shoulderX = new OneEuroFilter(minCutoffHz, beta, derivativeCutoffHz);
            _shoulderY = new OneEuroFilter(minCutoffHz, beta, derivativeCutoffHz);
            _shoulderZ = new OneEuroFilter(minCutoffHz, beta, derivativeCutoffHz);
            _length = new OneEuroFilter(minCutoffHz, beta, derivativeCutoffHz);
        }

        /// <summary>Фильтры ещё не инициализированы (первый кадр наведения или сброс).</summary>
        public bool Started => _azimuth.Started;

        /// <summary>Полный сброс: следующий кадр инициализируется сырым значением.</summary>
        public void Reset()
        {
            _azimuth.Reset();
            _elevation.Reset();
            _shoulderX.Reset();
            _shoulderY.Reset();
            _shoulderZ.Reset();
            _length.Reset();
        }

        /// <summary>
        /// Один кадр: сырой азимут и угол над горизонтом в градусах, плечо в метрах, длина руки
        /// в метрах; возвращает отфильтрованные значения (первый кадр — сырые).
        /// </summary>
        public RaySample Filter(double tSec, double rawAzimuthDeg, double rawElevationDeg, Vec3 shoulder, double lengthM)
        {
            if (!_azimuth.Started)
            {
                _azimuthUnwrapped = rawAzimuthDeg;
            }
            else
            {
                while (rawAzimuthDeg - _azimuthUnwrapped > 180.0)
                {
                    rawAzimuthDeg -= 360.0;
                }

                while (rawAzimuthDeg - _azimuthUnwrapped < -180.0)
                {
                    rawAzimuthDeg += 360.0;
                }

                _azimuthUnwrapped = rawAzimuthDeg;
            }

            return new RaySample(
                _azimuth.Filter(tSec, rawAzimuthDeg),
                _elevation.Filter(tSec, rawElevationDeg),
                new Vec3(
                    _shoulderX.Filter(tSec, shoulder.X),
                    _shoulderY.Filter(tSec, shoulder.Y),
                    _shoulderZ.Filter(tSec, shoulder.Z)),
                _length.Filter(tSec, lengthM));
        }
    }

    /// <summary>Выданное заморозкой направление и плечо на одном кадре.</summary>
    public readonly struct FrozenRay
    {
        public FrozenRay(double azimuthDeg, double elevationDeg, Vec3 shoulder)
        {
            AzimuthDeg = azimuthDeg;
            ElevationDeg = elevationDeg;
            Shoulder = shoulder;
        }

        /// <summary>Выданное направление: азимут, градусы.</summary>
        public double AzimuthDeg { get; }

        /// <summary>Выданное направление: угол над горизонтом, градусы.</summary>
        public double ElevationDeg { get; }

        /// <summary>Выданное плечо, метры.</summary>
        public Vec3 Shoulder { get; }
    }

    /// <summary>
    /// Заморозка курсора (specs/player/trial-gesture-menu.md, T110h3): питается сглаженным
    /// (после One Euro) направлением и плечом; пока вход не вышел из полосы deadbandDeg вокруг
    /// выданного (плечо — deadbandM), выданное не меняется; при выходе выданное сдвигается к
    /// входу так, чтобы расстояние до входа стало равно полосе (непрерывно, без скачка).
    /// Первый кадр (после создания или Reset) выдаёт вход как есть.
    /// </summary>
    public sealed class CursorFreeze
    {
        private readonly double _deadbandDeg;
        private readonly double _deadbandM;
        private double _azimuth;
        private double _elevation;
        private Vec3 _shoulder;
        private bool _valid;

        public CursorFreeze(double deadbandDeg, double deadbandM)
        {
            _deadbandDeg = deadbandDeg;
            _deadbandM = deadbandM;
        }

        /// <summary>Полный сброс: следующий кадр инициализируется входом.</summary>
        public void Reset()
        {
            _valid = false;
        }

        /// <summary>
        /// Один кадр: сглаженное направление (градусы, азимут развёрнут) и плечо; возвращает
        /// выданные направление и плечо.
        /// </summary>
        public FrozenRay Feed(double azimuthDeg, double elevationDeg, Vec3 shoulder)
        {
            if (!_valid)
            {
                _valid = true;
                _azimuth = azimuthDeg;
                _elevation = elevationDeg;
                _shoulder = shoulder;
                return new FrozenRay(_azimuth, _elevation, _shoulder);
            }

            var dAz = azimuthDeg - _azimuth;
            var dEl = elevationDeg - _elevation;
            var d = Math.Sqrt((dAz * dAz) + (dEl * dEl));
            if (d > _deadbandDeg)
            {
                var k = (d - _deadbandDeg) / d;
                _azimuth += dAz * k;
                _elevation += dEl * k;
            }

            var fromIssued = shoulder - _shoulder;
            var ds = fromIssued.Length;
            if (ds > _deadbandM)
            {
                _shoulder += fromIssued * ((ds - _deadbandM) / ds);
            }

            return new FrozenRay(_azimuth, _elevation, _shoulder);
        }
    }

    /// <summary>Признак остановки и точка остановки на одном кадре.</summary>
    public readonly struct StillDetection
    {
        public StillDetection(
            bool still, double anchorAzimuthDeg, double anchorElevationDeg, Vec3 anchorShoulder, double anchorLengthM)
        {
            Still = still;
            AnchorAzimuthDeg = anchorAzimuthDeg;
            AnchorElevationDeg = anchorElevationDeg;
            AnchorShoulder = anchorShoulder;
            AnchorLengthM = anchorLengthM;
        }

        /// <summary>Луч остановлен: скорость сглаженного направления ниже порога дольше holdSec.</summary>
        public bool Still { get; }

        /// <summary>Точка остановки: азимут (среднее по кадрам остановки), градусы.</summary>
        public double AnchorAzimuthDeg { get; }

        /// <summary>Точка остановки: угол над горизонтом (среднее по кадрам остановки), градусы.</summary>
        public double AnchorElevationDeg { get; }

        /// <summary>Точка остановки: плечо (текущее сглаженное значение кадра), метры.</summary>
        public Vec3 AnchorShoulder { get; }

        /// <summary>Точка остановки: длина руки (текущее сглаженное значение кадра), метры.</summary>
        public double AnchorLengthM { get; }
    }

    /// <summary>
    /// Признак остановки луча и точка остановки (specs/player/trial-gesture-menu.md, T110h3):
    /// питается сглаженным (после One Euro, до заморозки) направлением, плечом и длиной руки.
    /// Still истинно, когда скорость сглаженного направления ниже speedDegPerSec непрерывно
    /// не меньше holdSec; любой кадр со скоростью не ниже порога сбрасывает счёт. Направление
    /// точки остановки — среднее сглаженного направления по кадрам от начала остановки (окно
    /// не длиннее meanSec): рука, которая только что подошла к точке, не тянет среднее за
    /// собой (T110i). Плечо и длина руки точки остановки — текущие сглаженные значения кадра
    /// (T110i4): One Euro их уже сгладил, при неподвижной руке они почти не меняются, а
    /// среднее после скачка плеча (регрессия прыгает демо-позой между краями зоны) держало
    /// бы чужое плечо, и решателю настройки сцены (specs/player/trial-scene.md, S112)
    /// доставался луч с началом не в том месте. На выданный луч не влияет.
    /// </summary>
    public sealed class StillPointDetector
    {
        private readonly double _speedDegPerSec;
        private readonly double _holdSec;
        private readonly double _meanSec;
        private readonly List<HistPoint> _history = new List<HistPoint>();
        private double? _lowSpeedSince;
        private double _prevAz;
        private double _prevEl;
        private bool _hasPrev;

        public StillPointDetector(double speedDegPerSec, double holdSec, double meanSec)
        {
            _speedDegPerSec = speedDegPerSec;
            _holdSec = holdSec;
            _meanSec = meanSec;
        }

        /// <summary>Полный сброс: история и счётчик низкой скорости возвращаются в исходное.</summary>
        public void Reset()
        {
            _history.Clear();
            _lowSpeedSince = null;
            _hasPrev = false;
        }

        /// <summary>
        /// Один кадр: сглаженное направление (градусы, азимут развёрнут), плечо и длина руки;
        /// возвращает признак остановки и точку остановки: направление — среднее по кадрам
        /// остановки, плечо и длина руки — текущие значения кадра (T110i4).
        /// </summary>
        public StillDetection Feed(double tSec, double dtSec, double azimuthDeg, double elevationDeg, Vec3 shoulder, double lengthM)
        {
            var speed = 0.0;
            if (_hasPrev && dtSec > 1e-9)
            {
                var dAz = azimuthDeg - _prevAz;
                var dEl = elevationDeg - _prevEl;
                speed = Math.Sqrt((dAz * dAz) + (dEl * dEl)) / dtSec;
            }

            _prevAz = azimuthDeg;
            _prevEl = elevationDeg;
            _hasPrev = true;

            if (speed < _speedDegPerSec)
            {
                _lowSpeedSince ??= tSec;
            }
            else
            {
                _lowSpeedSince = null;
            }

            var still = _lowSpeedSince != null && tSec - _lowSpeedSince.Value >= _holdSec - 1e-9;

            _history.Add(new HistPoint(tSec, azimuthDeg, elevationDeg));
            // Направление точки остановки — среднее по кадрам от начала остановки (не раньше
            // _lowSpeedSince) и не длиннее _meanSec (T110i); пока остановки нет, окно прежнее —
            // последние _meanSec. Плечо и длина руки в историю не попадают: они идут в точку
            // остановки текущими (T110i4).
            var windowStart = _lowSpeedSince != null
                ? Math.Max(_lowSpeedSince.Value, tSec - _meanSec)
                : tSec - _meanSec;
            while (_history.Count > 0 && _history[0].T < windowStart - 1e-6)
            {
                _history.RemoveAt(0);
            }

            // Текущий кадр всегда остаётся в окне (его момент не раньше начала окна), поэтому
            // история непуста: на первом кадре остановки точка равна текущему кадру.
            var sumAz = 0.0;
            var sumEl = 0.0;
            foreach (var point in _history)
            {
                sumAz += point.Az;
                sumEl += point.El;
            }

            var count = _history.Count;
            return new StillDetection(still, sumAz / count, sumEl / count, shoulder, lengthM);
        }

        private readonly struct HistPoint
        {
            public HistPoint(double t, double az, double el)
            {
                T = t;
                Az = az;
                El = el;
            }

            public double T { get; }

            public double Az { get; }

            public double El { get; }
        }
    }
}
