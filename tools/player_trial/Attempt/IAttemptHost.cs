// T111f8p (T111f8, specs/player/trial-architecture.md): контракт IAttemptHost фичи попытки — вынесен из AttemptFeature.cs слово в слово.

using System;
using System.Collections.Generic;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>Поверхность окна на время переноса (шаблон выноса, п. 3): члены окна вне области,
    /// которые перенесённый код зовёт сегодня; сужается с каждым шагом, к T111f7 — пустая.
    /// Реализует MainWindow явными реализациями интерфейса (MainWindow.Play.cs).</summary>
    internal interface IAttemptHost
    {
        // --- поведение окна вне области, которое перенесённый код зовёт ---
        bool DuoAttemptOn();
        void UpdateLiveDuo(double t);
        bool CoverageOk(TrialComparison comparison);
        double PoseScore01(double meanDevRad);
        void RestartDiag(string who, string extra);
        double ClockSeconds();
        string AttemptPlayersText();
        void StartDuoAttempt();

        // --- общее состояние приложения (живёт в окне) ---
        Options Opts { get; }
        UiMode UiMode { get; }
        Stage Stage { get; }
        PlayerSession? Session { get; }
        TuningSettings Tuning { get; }
        CanonicalTrack? Track { get; }

        // --- состояние носителей, звука, диагностики (живёт в окне: потребители вне области) ---
        bool MediaOk { get; }
        bool Media2Ok { get; }
        bool VideoOk { get; }
        bool MusicEnded { get; set; }
        double SpeedFactor { get; }
        int MediaGeneration { get; set; }
        string? CurrentMusicFile { get; }
        string? SpeedSoundFile { get; }
        bool SpeedSoundOpened { get; set; }
        double SpeedSoundStep { get; }
        DateTime SpeedSoundAppliedUtc { set; }
        string? SpeedSoundPendingSource { set; }
        DateTime RestartClockGuardUtc { get; set; }
        DateTime RestartClockStartUtc { get; set; }
        int RestartClockFixes { get; set; }
        System.Diagnostics.Stopwatch RestartDiagClock { get; }
        int RestartDiagRun { get; set; }
        List<string> RestartDiagLines { get; }
        IAttemptClock MusicTailClock { get; }
        IAttemptClock FallbackClock { get; }

        /// <summary>Выбранная длительность отсчёта в «Отсчёт» (индекс списка, T109m5): вход фичи,
        /// контрол окну не передаётся (T111f5e).</summary>
        int CountdownIndex { get; }
        string? CurrentCamera { get; }
        int ViewCount { get; }
        string SecondViewCamera { get; }

        // --- пол сцены и калибровка пола (общие с областью сцены) ---
        double FloorYm { get; set; }
        object FloorYSync { get; }
        double? RawFloorY { get; set; }
        List<double> FloorAnkleHeights { get; }
        bool AnkleReady { get; set; }
        double AnkleFloorYm { get; set; }
        long LastFloorSampleUs { get; set; }
        FloorSource FloorSource { get; set; }

        // --- пороги оценки (общие) и состояние позы остановки и ожидания ---
        TrialParams TrialParams { get; }
        CanonicalFrame? StopPoseDemoFrame { get; set; }
        double StopPoseStartClock { get; set; }
        CanonicalFrame? StartGateDemoFrame { get; set; }
        bool StartGateSessionDemo { get; set; }
        string MenuHintText { get; }
    }
}
