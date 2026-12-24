using System;
using System.Collections.Generic;
using DanceLab.Core.Scene;

namespace DanceLab.Core.Gestures
{
    // Вынесено из RaySmoother.cs слово в слово (T111f8sa8, правило размеров файлов).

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
