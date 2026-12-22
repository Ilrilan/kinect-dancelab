// T111f8x1 (T111f8, specs/player/trial-architecture.md): контракт IPlaybackOwner — вынесен из AttemptPlayback.cs слово в слово (T111f8w).

using System;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность владельца (фичи) для AttemptPlayback (T111f8w, правило 9 шаблона
    /// выноса, образец IRecordCardClock): ровно те члены, которые зовут перенесённые тела. Реализует
    /// AttemptFeature явными реализациями (одна строка на член).</summary>
    internal interface IPlaybackOwner
    {
        bool MediaOk { get; }

        bool Media2Ok { get; }

        bool VideoOk { get; }

        bool MusicEnded { get; }

        double SpeedFactor { get; }

        int ViewCount { get; }

        double StopPoseStartClock { get; }

        DateTime RestartClockGuardUtc { set; }

        string? SpeedSoundFile { get; }

        double SpeedSoundStep { get; }

        bool SpeedSoundOpened { get; }

        UiMode UiMode { get; }

        string MenuHintText { get; }

        IAttemptClock MusicTailClock { get; }

        string Pos();

        double ClockSeconds();

        void EndPreview(bool done, double sec);

        void AppendAttemptsForAll(bool done, double sec);

        void RestartDiag(string who, string extra);

        void StepTo(string step);

        void StepByFlags(PlayFlags flags);

        string RestartFromZeroCore(bool viaStartGate = false);

        void ClosePauseCameraScreensCore();

        void ShowFinalOverlayByMode();
    }
}
