// Кулдаун жестов головы (T110m): таймер паузы между засчитанными жестами.
// Вынесен из GestureTracker при дроблении файла (T111f8, задача T111f8sa1).
namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Кулдаун жестов (specs/player/trial-gesture-menu.md, T74, T110m): после кивка или
    /// покачивания новые жесты не распознаются CooldownSec. Таймер общий для пути по углам
    /// лица и пути по сдвигу точки: оба проверяют IsCool на кадре и сообщают Fire о
    /// засчитанном жесте.
    /// </summary>
    internal sealed class GestureCooldown
    {
        private const double Epsilon = 1e-9;

        private readonly double _cooldownSec;
        private double? _lastGestureSec;

        /// <summary>Пауза между жестами, секунды (CooldownSec).</summary>
        public GestureCooldown(double cooldownSec)
        {
            _cooldownSec = cooldownSec;
        }

        /// <summary>Жесты распознаются: после последнего жеста прошло не меньше CooldownSec.</summary>
        public bool IsCool(double tSec)
        {
            return _lastGestureSec == null || tSec - _lastGestureSec.Value >= _cooldownSec - Epsilon;
        }

        /// <summary>Жест засчитан на кадре tSec: пауза начинается заново.</summary>
        public void Fire(double tSec)
        {
            _lastGestureSec = tSec;
        }

        /// <summary>Полный сброс: следующий жест засчитывается сразу.</summary>
        public void Reset()
        {
            _lastGestureSec = null;
        }
    }
}
