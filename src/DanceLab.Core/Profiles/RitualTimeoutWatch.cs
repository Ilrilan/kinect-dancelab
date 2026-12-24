namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Моменты появления и ухода человека: таймаут от первого появления и запас на пропуск кадров
    /// (вынесено из RitualTracker, specs/player/trial-pre-game.md, S59, S63, T67; задача T111f8sb2).
    /// </summary>
    internal sealed class RitualTimeoutWatch
    {
        private const double Epsilon = 1e-9;

        private double? _firstSeenSec;

        private double? _absentSinceSec;

        /// <summary>Кадр человека: уход снят, первое появление фиксирует начало таймаута.</summary>
        public void MarkPresent(double tSec)
        {
            _absentSinceSec = null;
            if (_firstSeenSec == null)
            {
                _firstSeenSec = tSec;
            }
        }

        /// <summary>Таймаут от первого появления истёк; вызывать после MarkPresent.</summary>
        public bool IsExpired(double tSec)
        {
            return tSec - _firstSeenSec!.Value >= RitualTracker.TimeoutSec - Epsilon;
        }

        /// <summary>Кадр без человека: запоминается момент начала ухода, повторные кадры момент не сдвигают.</summary>
        public void MarkAbsent(double absentFromSec)
        {
            if (_absentSinceSec == null)
            {
                _absentSinceSec = absentFromSec;
            }
        }

        /// <summary>Уход длится дольше запаса RitualTracker.GraceSec; вызывать после MarkAbsent.</summary>
        public bool IsAbsenceExceeded(double tSec)
        {
            return tSec - _absentSinceSec!.Value > RitualTracker.GraceSec;
        }

        /// <summary>Полный сброс: моменты появления и ухода очищаются.</summary>
        public void Reset()
        {
            _firstSeenSec = null;
            _absentSinceSec = null;
        }
    }
}
