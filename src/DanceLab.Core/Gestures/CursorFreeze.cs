using System;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    // Вынесено из RaySmoother.cs слово в слово (T111f8sa8, правило размеров файлов).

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
}
