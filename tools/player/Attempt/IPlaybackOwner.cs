// T111f8x1 (T111f8, specs/player/architecture.md): контракт IPlaybackOwner — вынесен из AttemptPlayback.cs слово в слово (T111f8w).
// T112s-b9: общие члены носителя переехали в слои ICarrierReader и ICarrierDiagnostics
// (specs/player/architecture.md:97, :265), владелец наследует их; остаются только члены,
// которых касается AttemptPlayback.
// T112s-c10a: владелец наследует IRestartClockGuardOps: сброс окна защиты часов PrepareCountdown
// получает параметром конструктора — AttemptPlayback передаёт ему своего owner.

using System;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность владельца (фичи) для AttemptPlayback (T111f8w, правило 9 шаблона
    /// выноса, образец IRecordCardClock): ровно те члены, которые зовут перенесённые тела. Слои
    /// носителя наследуются от ICarrierPlaybackReader (T112s-b9); операции окна защиты часов —
    /// IRestartClockGuardOps (T112s-c10a). Реализует AttemptOwnerHost (Features/AttemptOwnerHost.cs)
    /// явными реализациями (одна строка на член).</summary>
    internal interface IPlaybackOwner : ICarrierPlaybackReader, IRestartClockGuardOps
    {
        string MenuHintText { get; }

        void EndPreview(bool done, double sec);

        void RestartFromZeroCore(bool viaStartGate = false);

        /// <summary>Пуск с нуля действием Restart задачи B2, без возврата шага (B1):
        /// зовут действия PrepareEndRestart и RestartFromEnd; fromStep — прежний шаг строки для
        /// диагностики рестарта (C1c-2).</summary>
        void RestartFromZeroByEffect(string fromStep);

        void ShowFinalOverlayByMode();
    }
}
