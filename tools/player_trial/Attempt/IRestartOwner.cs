// T111f8x1 (T111f8, specs/player/trial-architecture.md): контракт владельца для RestartMedia — узкая поверхность фичи для перезапуска носителей с нуля.
// T111f8x2: контракт дополнен членами группы «отсчёт и рестарт» (AttemptRestart) и сгруппирован
// тремя комментариями-заголовками (решение разбора третьей волны: «состояние узла и настроек»,
// «данные попытки», «действия фичи и узла»).

using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность владельца для RestartMedia (T111f8x1) и AttemptRestart (T111f8x2),
    /// образец IPlaybackOwner: ровно те члены, которых касаются перенесённые тела. Реализует
    /// AttemptFeature явными реализациями (одна строка на член).</summary>
    internal interface IRestartOwner
    {
        // --- состояние узла и настроек (после переносов владельцев групп полей строки явной
        // реализации во фиче пере-целиваются на поверхности владельцев) ---
        bool MediaOk { get; }
        bool Media2Ok { get; }
        bool VideoOk { get; }
        bool MusicEnded { get; set; }
        int ViewCount { get; }
        string? CurrentMusicFile { get; }
        int MediaGeneration { get; set; }
        string? SpeedSoundFile { get; }
        double SpeedSoundStep { get; }
        bool SpeedSoundOpened { get; set; }
        DateTime SpeedSoundAppliedUtc { set; }
        string? SpeedSoundPendingSource { set; }
        DateTime RestartClockGuardUtc { set; }
        DateTime RestartClockStartUtc { set; }
        int RestartClockFixes { set; }
        System.Diagnostics.Stopwatch RestartDiagClock { get; }
        int RestartDiagRun { get; set; }
        List<string> RestartDiagLines { get; }
        UiMode UiMode { get; }
        int CountdownIndex { get; }
        CanonicalTrack? Track { get; }
        string Seq { get; }               // opts.Seq: имя записи для строки журнала
        string? Regress { get; }          // opts.Regress: имя прогона проверки или null
        TrialParams TrialParams { get; }
        IAttemptClock FallbackClock { get; }

        // --- данные попытки ---
        IAttemptBody SoloBody { get; }

        // --- действия фичи и узла ---
        void RestartDiag(string who, string extra);
        void SetStatus(string text);
        string AttemptPlayersText();
        void HideFinalOverlayCore();
        void SetPauseMenuCore(bool open);
        void ClosePauseCameraScreensCore();
        void UpdatePlayButton();
        void StepTo(string step);
        void StepByFlags(PlayFlags flags);
        bool StartGateWanted();
        void ResumeAfterPrepareCountdown();
        void AppendAttemptsForAll(bool done, double sec);
        void ResetStopPoseTrackers();
        void ResetStartGateHold();
        bool DuoAttemptOn();
        void StartDuoAttempt();
        double ClockSeconds();
    }
}
