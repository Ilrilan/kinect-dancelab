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
        public RaySample(double azimuthDeg, double elevationDeg, Vec3 origin, double lengthM)
        {
            AzimuthDeg = azimuthDeg;
            ElevationDeg = elevationDeg;
            Origin = origin;
            LengthM = lengthM;
        }

        /// <summary>Азимут луча, градусы (развёрнутый, без скачка через 180).</summary>
        public double AzimuthDeg { get; }

        /// <summary>Угол луча над горизонтом, градусы.</summary>
        public double ElevationDeg { get; }

        /// <summary>Отфильтрованное начало луча (точка глаз), система сенсора, метры.</summary>
        public Vec3 Origin { get; }

        /// <summary>Отфильтрованная длина луча (начало → кончик кисти), метры.</summary>
        public double LengthM { get; }
    }

    /// <summary>
    /// Успокоение луча наведения (specs/player/trial-gesture-menu.md, T110h; начало луча — точка
    /// глаз, specs/player/trial-scene-change.md, S127): азимут (с разворотом скачков через 180)
    /// и угол над горизонтом, начало луча (три координаты) и длина луча проходят фильтры
    /// One Euro; первый кадр наведения инициализирует фильтры сырыми значениями.
    /// </summary>
    public sealed class RaySmoother
    {
        private readonly OneEuroFilter _azimuth;
        private readonly OneEuroFilter _elevation;
        private readonly OneEuroFilter _originX;
        private readonly OneEuroFilter _originY;
        private readonly OneEuroFilter _originZ;
        private readonly OneEuroFilter _length;
        private double _azimuthUnwrapped;

        public RaySmoother(double minCutoffHz, double beta, double derivativeCutoffHz)
        {
            _azimuth = new OneEuroFilter(minCutoffHz, beta, derivativeCutoffHz);
            _elevation = new OneEuroFilter(minCutoffHz, beta, derivativeCutoffHz);
            _originX = new OneEuroFilter(minCutoffHz, beta, derivativeCutoffHz);
            _originY = new OneEuroFilter(minCutoffHz, beta, derivativeCutoffHz);
            _originZ = new OneEuroFilter(minCutoffHz, beta, derivativeCutoffHz);
            _length = new OneEuroFilter(minCutoffHz, beta, derivativeCutoffHz);
        }

        /// <summary>Фильтры ещё не инициализированы (первый кадр наведения или сброс).</summary>
        public bool Started => _azimuth.Started;

        /// <summary>Полный сброс: следующий кадр инициализируется сырым значением.</summary>
        public void Reset()
        {
            _azimuth.Reset();
            _elevation.Reset();
            _originX.Reset();
            _originY.Reset();
            _originZ.Reset();
            _length.Reset();
        }

        /// <summary>
        /// Один кадр: сырой азимут и угол над горизонтом в градусах, начало луча (точка глаз)
        /// в метрах, длина луча в метрах; возвращает отфильтрованные значения (первый кадр — сырые).
        /// </summary>
        public RaySample Filter(double tSec, double rawAzimuthDeg, double rawElevationDeg, Vec3 origin, double lengthM)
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
                    _originX.Filter(tSec, origin.X),
                    _originY.Filter(tSec, origin.Y),
                    _originZ.Filter(tSec, origin.Z)),
                _length.Filter(tSec, lengthM));
        }
    }

    /// <summary>Выданное заморозкой направление и начало луча на одном кадре.</summary>
    public readonly struct FrozenRay
    {
        public FrozenRay(double azimuthDeg, double elevationDeg, Vec3 origin)
        {
            AzimuthDeg = azimuthDeg;
            ElevationDeg = elevationDeg;
            Origin = origin;
        }

        /// <summary>Выданное направление: азимут, градусы.</summary>
        public double AzimuthDeg { get; }

        /// <summary>Выданное направление: угол над горизонтом, градусы.</summary>
        public double ElevationDeg { get; }

        /// <summary>Выданное начало луча (точка глаз), метры.</summary>
        public Vec3 Origin { get; }
    }

    /// <summary>
    /// Заморозка курсора (specs/player/trial-gesture-menu.md, T110h3): питается сглаженным
    /// (после One Euro) направлением и началом луча; пока вход не вышел из полосы deadbandDeg
    /// вокруг выданного (начало луча — deadbandM), выданное не меняется; при выходе выданное
    /// сдвигается к входу так, чтобы расстояние до входа стало равно полосе (непрерывно, без
    /// скачка). Первый кадр (после создания или Reset) выдаёт вход как есть.
    /// </summary>
    public sealed class CursorFreeze
    {
        private readonly double _deadbandDeg;
        private readonly double _deadbandM;
        private double _azimuth;
        private double _elevation;
        private Vec3 _origin;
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
        /// Один кадр: сглаженное направление (градусы, азимут развёрнут) и начало луча; возвращает
        /// выданные направление и начало луча. Заморозка с полосой, без покоя курсора.
        /// </summary>
        public FrozenRay Feed(double azimuthDeg, double elevationDeg, Vec3 origin)
        {
            return Feed(azimuthDeg, elevationDeg, origin, calm: false, pullStepDeg: 0.0);
        }

        /// <summary>
        /// Один кадр с признаком покоя курсора (specs/player/trial-gesture-menu.md, T110h4):
        /// calm истинно — полоса заморозки на направление не действует, выданное направление
        /// идёт к сглаженному по кратчайшей дуге со шагом за кадр не больше pullStepDeg
        /// (и не больше угла до сглаженного); ложно — заморозка с полосой deadbandDeg, как
        /// раньше. Начало луча в обоих режимах идёт по полосе deadbandM.
        /// </summary>
        public FrozenRay Feed(double azimuthDeg, double elevationDeg, Vec3 origin, bool calm, double pullStepDeg)
        {
            if (!_valid)
            {
                _valid = true;
                _azimuth = azimuthDeg;
                _elevation = elevationDeg;
                _origin = origin;
                return new FrozenRay(_azimuth, _elevation, _origin);
            }

            var dAz = azimuthDeg - _azimuth;
            var dEl = elevationDeg - _elevation;
            var d = Math.Sqrt((dAz * dAz) + (dEl * dEl));
            if (calm)
            {
                // В покое выданное идёт к сглаженному со скоростью не больше pullStepDeg за кадр:
                // шаг равен pullStepDeg, а если сглаженный ближе — ровно углу до него (дуга
                // кратчайшая: азимут развёрнут, движение линейно по азимуту и углу).
                if (d > pullStepDeg)
                {
                    var kPull = pullStepDeg / d;
                    _azimuth += dAz * kPull;
                    _elevation += dEl * kPull;
                }
                else
                {
                    _azimuth = azimuthDeg;
                    _elevation = elevationDeg;
                }
            }
            else if (d > _deadbandDeg)
            {
                var k = (d - _deadbandDeg) / d;
                _azimuth += dAz * k;
                _elevation += dEl * k;
            }

            var fromIssued = origin - _origin;
            var ds = fromIssued.Length;
            if (ds > _deadbandM)
            {
                _origin += fromIssued * ((ds - _deadbandM) / ds);
            }

            return new FrozenRay(_azimuth, _elevation, _origin);
        }
    }

    /// <summary>
    /// Покой курсора (specs/player/trial-gesture-menu.md, T110h4): состояние «покой» или
    /// «движение» по скорости сглаженного направления (по соседним кадрам) и отставанию
    /// выданного направления от сглаженного. Покой включается, когда скорость сглаженного
    /// направления ниже enterSpeedDegPerSec; на первом кадре после сброса покоя нет. Покой
    /// выключается, когда скорость сглаженного направления не ниже exitSpeedDegPerSec
    /// непрерывно exitHoldSec (всплеск в 1–3 кадра покой не рвёт) или когда выданное
    /// направление отстоит от сглаженного больше чем на exitLagDeg (медленно уходящая рука
    /// не остаётся с отставшим курсором).
    /// </summary>
    public sealed class CursorCalm
    {
        private readonly double _enterSpeedDegPerSec;
        private readonly double _exitSpeedDegPerSec;
        private readonly double _exitHoldSec;
        private readonly double _exitLagDeg;
        private bool _calm;
        private double _highSpeedSec;
        private double _prevAzimuthDeg;
        private double _prevElevationDeg;
        private bool _hasPrev;

        /// <summary>
        /// Порог входа enterSpeedDegPerSec, порог выхода exitSpeedDegPerSec, выдержка выхода
        /// exitHoldSec и порог отставания exitLagDeg — все из констант блока T110h4.
        /// </summary>
        public CursorCalm(double enterSpeedDegPerSec, double exitSpeedDegPerSec, double exitHoldSec, double exitLagDeg)
        {
            _enterSpeedDegPerSec = enterSpeedDegPerSec;
            _exitSpeedDegPerSec = exitSpeedDegPerSec;
            _exitHoldSec = exitHoldSec;
            _exitLagDeg = exitLagDeg;
        }

        /// <summary>Курсор в покое на последнем кадре Feed.</summary>
        public bool Calm => _calm;

        /// <summary>Полный сброс: покоя нет, скорость считается заново (первый кадр — движение).</summary>
        public void Reset()
        {
            _calm = false;
            _highSpeedSec = 0.0;
            _hasPrev = false;
        }

        /// <summary>
        /// Один кадр: сглаженное и выданное направления (градусы, азимут развёрнут) и шаг
        /// времени кадра; возвращает покой этого кадра. Выданное — направление прошлого кадра,
        /// до шага выданного к сглаженному: отставание считается до подтягивания.
        /// </summary>
        public bool Feed(double smoothedAzimuthDeg, double smoothedElevationDeg, double issuedAzimuthDeg, double issuedElevationDeg, double dtSec)
        {
            if (_hasPrev && dtSec > 1e-9)
            {
                var dAz = smoothedAzimuthDeg - _prevAzimuthDeg;
                var dEl = smoothedElevationDeg - _prevElevationDeg;
                var speed = Math.Sqrt((dAz * dAz) + (dEl * dEl)) / dtSec;
                if (!_calm)
                {
                    if (speed < _enterSpeedDegPerSec)
                    {
                        _calm = true;
                    }
                }
                else
                {
                    if (speed >= _exitSpeedDegPerSec)
                    {
                        _highSpeedSec += dtSec;
                    }
                    else
                    {
                        _highSpeedSec = 0.0;
                    }

                    var lagAz = issuedAzimuthDeg - smoothedAzimuthDeg;
                    var lagEl = issuedElevationDeg - smoothedElevationDeg;
                    var lag = Math.Sqrt((lagAz * lagAz) + (lagEl * lagEl));
                    if (_highSpeedSec >= _exitHoldSec - 1e-9 || lag > _exitLagDeg)
                    {
                        _calm = false;
                        _highSpeedSec = 0.0;
                    }
                }
            }

            _prevAzimuthDeg = smoothedAzimuthDeg;
            _prevElevationDeg = smoothedElevationDeg;
            _hasPrev = true;
            return _calm;
        }
    }

    /// <summary>Признак остановки и точка остановки на одном кадре.</summary>
    public readonly struct StillDetection
    {
        public StillDetection(
            bool still, double anchorAzimuthDeg, double anchorElevationDeg, Vec3 anchorOrigin, double anchorLengthM)
        {
            Still = still;
            AnchorAzimuthDeg = anchorAzimuthDeg;
            AnchorElevationDeg = anchorElevationDeg;
            AnchorOrigin = anchorOrigin;
            AnchorLengthM = anchorLengthM;
        }

        /// <summary>Луч остановлен: скорость сглаженного направления ниже порога дольше holdSec.</summary>
        public bool Still { get; }

        /// <summary>Точка остановки: азимут (среднее по кадрам остановки), градусы.</summary>
        public double AnchorAzimuthDeg { get; }

        /// <summary>Точка остановки: угол над горизонтом (среднее по кадрам остановки), градусы.</summary>
        public double AnchorElevationDeg { get; }

        /// <summary>Точка остановки: начало луча (текущее сглаженное значение кадра), метры.</summary>
        public Vec3 AnchorOrigin { get; }

        /// <summary>Точка остановки: длина луча (текущее сглаженное значение кадра), метры.</summary>
        public double AnchorLengthM { get; }
    }

    /// <summary>
    /// Признак остановки луча и точка остановки (specs/player/trial-gesture-menu.md, T110h3):
    /// питается сглаженным (после One Euro, до заморозки) направлением, началом луча и длиной
    /// луча. Still истинно, когда скорость сглаженного направления ниже speedDegPerSec непрерывно
    /// не меньше holdSec; любой кадр со скоростью не ниже порога сбрасывает счёт. Направление
    /// точки остановки — среднее сглаженного направления по кадрам от начала остановки (окно
    /// не длиннее meanSec): рука, которая только что подошла к точке, не тянет среднее за
    /// собой (T110i). Начало луча и длина луча точки остановки — текущие сглаженные значения
    /// кадра (T110i4): One Euro их уже сгладил, при неподвижной руке они почти не меняются, а
    /// среднее после скачка начала луча (регрессия прыгает демо-позой между краями зоны)
    /// держало бы чужое начало, и решателю настройки сцены (specs/player/trial-scene.md, S112)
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
        /// Один кадр: сглаженное направление (градусы, азимут развёрнут), начало луча и длина
        /// луча; возвращает признак остановки и точку остановки: направление — среднее по кадрам
        /// остановки, начало и длина луча — текущие значения кадра (T110i4).
        /// </summary>
        public StillDetection Feed(double tSec, double dtSec, double azimuthDeg, double elevationDeg, Vec3 origin, double lengthM)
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
            // последние _meanSec. Начало и длина луча в историю не попадают: они идут в точку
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
            return new StillDetection(still, sumAz / count, sumEl / count, origin, lengthM);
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
