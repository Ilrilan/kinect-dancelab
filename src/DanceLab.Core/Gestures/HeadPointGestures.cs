// Кивок и покачивание по сдвигу точки головы относительно скользящей базы (T110m).
// Вынесено из GestureTracker при дроблении файла (T111f8, задача T111f8sa1).
using System;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Кивок и покачивание по сдвигу точки головы относительно скользящей базы (T110m):
    /// путь работает, когда у позы нет углов головы. Точка головы — относительно середины
    /// плеч; база — экспоненциальное среднее с постоянной времени BaselineSec, обновляется,
    /// пока сдвиг от базы не больше BaselineFreezeM. Кивок — опускание не меньше NodMinM,
    /// повторно после возврата ближе половины порога; покачивание — уход не меньше ShakeMinM
    /// в одну сторону, затем в другую в пределах ShakeWindowSec. Оба не раньше CooldownSec.
    /// </summary>
    internal sealed class HeadPointGestures
    {
        private readonly double _nodMinM;
        private readonly double _shakeMinM;
        private readonly double _shakeWindowSec;
        private readonly double _baselineSec;
        private readonly double _baselineFreezeM;
        private readonly GestureCooldown _cooldown;

        private double? _baseX;
        private double? _baseY;
        private bool _nodArmed = true;
        private bool _shakeArmed = true;
        private int _shakeSide;
        private double? _shakeSideSec;

        /// <summary>Пороги кивка и покачивания, окно и постоянная времени базы — из констант GestureTracker (T110m); кулдаун общий с путём по углам лица.</summary>
        public HeadPointGestures(
            double nodMinM, double shakeMinM, double shakeWindowSec,
            double baselineSec, double baselineFreezeM, GestureCooldown cooldown)
        {
            _nodMinM = nodMinM;
            _shakeMinM = shakeMinM;
            _shakeWindowSec = shakeWindowSec;
            _baselineSec = baselineSec;
            _baselineFreezeM = baselineFreezeM;
            _cooldown = cooldown;
        }

        /// <summary>Сброс базы и взводов пути по сдвигу точки (T110m): путь работает, когда углов нет.</summary>
        public void Reset()
        {
            _baseX = null;
            _baseY = null;
            _nodArmed = true;
            _shakeArmed = true;
            _shakeSide = 0;
            _shakeSideSec = null;
        }

        /// <summary>
        /// Один кадр без углов головы: суставы головы и плеч; возвращает кивок и покачивание
        /// этого кадра. Первый кадр ставит базу в текущий сдвиг точки головы.
        /// </summary>
        public (bool Nod, bool Shake) Update(
            double tSec, double dt, ReconstructedJoint? head,
            ReconstructedJoint? shoulderLeft, ReconstructedJoint? shoulderRight)
        {
            var cooled = _cooldown.IsCool(tSec);
            var nod = false;
            var shake = false;

            var midX = (shoulderLeft!.X + shoulderRight!.X) / 2.0;
            var midY = (shoulderLeft.Y + shoulderRight.Y) / 2.0;
            var headX = head!.X - midX;
            var headY = head.Y - midY;
            double baseX;
            double baseY;
            if (_baseX == null || _baseY == null)
            {
                baseX = headX;
                baseY = headY;
                _baseX = baseX;
                _baseY = baseY;
            }
            else
            {
                baseX = _baseX.Value;
                baseY = _baseY.Value;
            }

            var baseDx = headX - baseX;
            var baseDy = headY - baseY;
            if (Math.Sqrt((baseDx * baseDx) + (baseDy * baseDy)) <= _baselineFreezeM)
            {
                var k = 1.0 - Math.Exp(-dt / _baselineSec);
                baseX += baseDx * k;
                baseY += baseDy * k;
                _baseX = baseX;
                _baseY = baseY;
            }

            var dx = headX - baseX;
            var dy = headY - baseY;
            if (_nodArmed && dy <= -_nodMinM)
            {
                if (cooled)
                {
                    nod = true;
                    _cooldown.Fire(tSec);
                }

                _nodArmed = false;
            }
            else if (!_nodArmed && dy >= -_nodMinM / 2.0)
            {
                _nodArmed = true;
            }

            var side = dx >= _shakeMinM ? 1 : dx <= -_shakeMinM ? -1 : 0;
            if (side != 0)
            {
                if (_shakeArmed && _shakeSide != 0 && side != _shakeSide && _shakeSideSec != null
                    && tSec - _shakeSideSec.Value <= _shakeWindowSec)
                {
                    if (cooled)
                    {
                        shake = true;
                        _cooldown.Fire(tSec);
                    }

                    _shakeArmed = false;
                    _shakeSide = 0;
                    _shakeSideSec = null;
                }
                else if (_shakeSide != side)
                {
                    _shakeSide = side;
                    _shakeSideSec = tSec;
                }
            }

            if (!_shakeArmed && Math.Abs(dx) <= _shakeMinM / 2.0)
            {
                _shakeArmed = true;
                _shakeSide = 0;
                _shakeSideSec = null;
            }

            return (nod, shake);
        }
    }
}
