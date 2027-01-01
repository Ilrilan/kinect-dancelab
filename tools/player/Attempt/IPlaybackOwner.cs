// T111f8x1 (T111f8, specs/player/architecture.md): контракт IPlaybackOwner — вынесен из AttemptPlayback.cs слово в слово (T111f8w).
// T112s-b9: общие члены носителя переехали в слои ICarrierReader и ICarrierDiagnostics
// (specs/player/architecture.md:97, :265), владелец наследует их; остаются только члены,
// которых касается AttemptPlayback.

using System;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность владельца (фичи) для AttemptPlayback (T111f8w, правило 9 шаблона
    /// выноса, образец IRecordCardClock): ровно те члены, которые зовут перенесённые тела. Слой
    /// носителя наследуется от ICarrierDiagnostics (T112s-b9). Реализует AttemptFeature явными
    /// реализациями (одна строка на член).</summary>
    internal interface IPlaybackOwner : ICarrierDiagnostics
    {
        double SpeedFactor { get; }

        string MenuHintText { get; }

        IAttemptClock MusicTailClock { get; }

        void EndPreview(bool done, double sec);

        void AppendAttemptsForAll(bool done, double sec);

        void RestartFromZeroCore(bool viaStartGate = false);

        /// <summary>Пуск с нуля действием Restart задачи B2, без возврата шага (B1):
        /// зовут действия PrepareEndRestart и RestartFromEnd; fromStep — прежний шаг строки для
        /// диагностики рестарта (C1c-2).</summary>
        void RestartFromZeroByEffect(string fromStep);

        void ShowFinalOverlayByMode();
    }
}
