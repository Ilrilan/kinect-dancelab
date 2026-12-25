// T111f8p (T111f8, specs/player/architecture.md): контракт IAttemptHost фичи попытки — вынесен из AttemptFeature.cs слово в слово.

using System;
using System.Collections.Generic;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна на время переноса (шаблон выноса, п. 3): члены окна вне области,
    /// которые перенесённый код зовёт сегодня; сужается с каждым шагом, к T111f7 — пустая.
    /// Реализует MainWindow явными реализациями интерфейса (MainWindow.Play.cs).</summary>
    internal interface IAttemptHost
    {
        // --- поведение окна вне области, которое перенесённый код зовёт ---
        bool DuoAttemptOn();
        void UpdateLiveDuo(double t);
        bool CoverageOk(AttemptComparison comparison);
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

        // --- часы носителей (живут в окне: адаптеры над секундомерами окна) ---
        IAttemptClock MusicTailClock { get; }
        IAttemptClock FallbackClock { get; }

        /// <summary>Выбранная длительность отсчёта в «Отсчёт» (индекс списка, T109m5): вход фичи,
        /// контрол окну не передаётся (T111f5e).</summary>
        int CountdownIndex { get; }

        // --- пороги оценки (общие); суррогаты регрессий и снимков фича читает через узкий
        // контракт IAttemptDemoInput (T111f8sl37): состояние проверок живёт в Regression/,
        // пишут водители регрессий и снимки через окно (образец — IAttemptClock выше) ---
        ScoringParams AttemptParams { get; }
        IAttemptDemoInput DemoInput { get; }
        string MenuHintText { get; }
    }
}
