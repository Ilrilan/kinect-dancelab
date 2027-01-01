// T112s-c10a (критик I второй круг, находки 2 и 3): операции владельца состояния рестарта и
// носителя вместо set-членов IRestartOwner и ICarrierDiagnostics: писатель состояния рестарта
// и счётчиков носителя — владелец (сторона окна, реализует AttemptOwnerHost — Features/AttemptOwnerHost.cs);
// IRestartClockGuardOps после T112s-c10b реализуют и AttemptOwnerHost, и окно, обе реализации
// пересылают операциям состояния RestartState — запись ClockGuardUtc одна (ревью);
// писатели RestartMedia, AttemptRestart и PrepareCountdown зовут операции. Образец операции
// владельца — MediaFeature.ResetForNewRecord (T112s-c3).

using System;

namespace DanceLab.Player
{
    /// <summary>Операции владельца над окном защиты часов (T112s-c10a): set-член
    /// RestartClockGuardUtc снят с ICarrierDiagnostics; хранилище — RestartState.ClockGuardUtc.</summary>
    internal interface IRestartClockGuardOps
    {
        /// <summary>Закрытие окна: ClockGuardUtc = DateTime.MinValue (sound.md, раздел 4).</summary>
        void ClearRestartClockGuard();

        /// <summary>Открытие окна в момент nowUtc: ClockGuardUtc = nowUtc.</summary>
        void ArmRestartClockGuard(DateTime nowUtc);
    }

    /// <summary>Операции владельца состояния рестарта и носителя (T112s-c10a): каждая пишет ровно
    /// те поля, которые писали снятые set-члены, в том же порядке и с теми же значениями.</summary>
    internal interface IRestartStateOps : IRestartClockGuardOps
    {
        /// <summary>Сброс часов: RestartState.ClockStartUtc = DateTime.MinValue, ClockFixes = 0.</summary>
        void ResetRestartClock();

        /// <summary>Сброс звука скорости при переоткрытии (T106b): SpeedSoundOpened = false,
        /// SpeedSoundAppliedUtc = nowUtc, SpeedSoundPendingSource = pendingSource.</summary>
        void ResetSpeedSoundForRestart(DateTime nowUtc, string? pendingSource);

        /// <summary>Новое поколение носителей: MediaGeneration плюс один.</summary>
        void NextMediaGeneration();

        /// <summary>MusicEnded = false: рестарт с нуля снова играет музыку с начала (S4, T98c).</summary>
        void ClearMusicEnded();

        /// <summary>Новый прогон диагностики рестарта: RestartState.DiagRun плюс один.</summary>
        void NextRestartDiagRun();
    }
}
