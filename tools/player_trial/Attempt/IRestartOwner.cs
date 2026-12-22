// T111f8x1 (T111f8, specs/player/trial-architecture.md): контракт владельца для RestartMedia — узкая поверхность фичи для перезапуска носителей с нуля.

using System;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность владельца для рестарта и перезапуска носителей с нуля (T111f8x1,
    /// образец IPlaybackOwner): ровно те члены, которых касается перенесённый блок. Реализует
    /// AttemptFeature явными реализациями (одна строка на член).</summary>
    internal interface IRestartOwner
    {
        bool MediaOk { get; }

        bool Media2Ok { get; }

        bool VideoOk { get; }

        int ViewCount { get; }

        string? CurrentMusicFile { get; }

        int MediaGeneration { get; set; }

        string? SpeedSoundFile { get; }

        bool SpeedSoundOpened { get; set; }

        DateTime SpeedSoundAppliedUtc { set; }

        string? SpeedSoundPendingSource { set; }

        DateTime RestartClockGuardUtc { set; }

        DateTime RestartClockStartUtc { set; }

        int RestartClockFixes { set; }

        UiMode UiMode { get; }

        void RestartDiag(string who, string extra);

        void SetStatus(string text);

        IAttemptClock FallbackClock { get; }
    }
}
