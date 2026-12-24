using System;

namespace DanceLab.Core.Gestures
{
    // Вынесено из RaySmoother.cs слово в слово (T111f8sa8, правило размеров файлов).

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
}
