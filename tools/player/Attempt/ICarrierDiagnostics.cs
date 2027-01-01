// T112s-b9 (T112s, specs/player/architecture.md:97): слой чтения хода и диагностики носителя
// поверх ICarrierReader: сигнатуры слово в слово из прежнего IPlaybackOwner.cs (до выделения
// слоёв, теперь объявления в этом файле :14-24); действий рестарта с нуля в слое нет (правило 9 шаблона выноса).
// T112s-c10a: set-член RestartClockGuardUtc снят со слоя: окно защиты пишут операции
// владельца IRestartClockGuardOps (IRestartStateOps.cs).

using System;

namespace DanceLab.Player
{
    /// <summary>Слой чтения хода и диагностики носителя (T112s-b9): члены, которые зовут
    /// потребители чтения (PrepareCountdown); наследует ICarrierReader. Реализует AttemptOwnerHost
    /// (Features/AttemptOwnerHost.cs) явными реализациями (одна строка на член).</summary>
    internal interface ICarrierDiagnostics : ICarrierReader
    {
        double StopPoseStartClock { get; }

        string Pos();

        double ClockSeconds();

        void RestartDiag(string who, string extra);

        void ClosePauseCameraScreensCore();
    }
}
