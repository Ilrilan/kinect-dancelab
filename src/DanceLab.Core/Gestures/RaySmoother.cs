using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    // Остаток дробления RaySmoother.cs (T111f8sa8, правило размеров файлов): OneEuroFilter,
    // RaySample, FrozenRay, CursorFreeze, CursorCalm, StillDetection и StillPointDetector
    // вынесены в свои файлы, код не менялся.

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
}
