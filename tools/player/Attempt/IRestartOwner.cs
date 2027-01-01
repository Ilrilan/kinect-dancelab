// T111f8x1 (T111f8, specs/player/architecture.md): контракт владельца для RestartMedia — узкая поверхность фичи для перезапуска носителей с нуля.
// T111f8x2: контракт дополнен членами группы «отсчёт и рестарт» (AttemptRestart) и сгруппирован
// тремя комментариями-заголовками (решение разбора третьей волны: «состояние узла и настроек»,
// «данные попытки», «действия фичи и узла»).
// T112s-b9: общие get-члены носителя переехали в слои ICarrierReader и ICarrierDiagnostics
// (specs/player/architecture.md:97, :265); установщики MusicEnded и SpeedSoundOpened остаются
// у владельца (пере-объявлены с set), set-члены рестарта остаются здесь.
// T112s-b11: проходные члены SetStatus, AttemptParams, TogglePlay и AppendAttemptsForAll
// убраны: AttemptParams и TogglePlay потребителей не имели, историю и статус попытка зовёт
// IHistoryActions и IRecordCardActions напрямую.

using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность владельца для RestartMedia (T111f8x1) и AttemptRestart (T111f8x2),
    /// образец IPlaybackOwner: ровно те члены, которых касаются перенесённые тела. Слой носителя
    /// наследуется от ICarrierDiagnostics (T112s-b9). Реализует AttemptFeature явными реализациями
    /// (одна строка на член).</summary>
    internal interface IRestartOwner : ICarrierDiagnostics
    {
        // --- состояние узла и настроек (после переносов владельцев групп полей строки явной
        // реализации во фиче пере-целиваются на поверхности владельцев) ---
        new bool MusicEnded { get; set; }        // слой даёт только get: установщик остаётся у владельца (T112s-b9)
        string? CurrentMusicFile { get; }
        int MediaGeneration { get; set; }
        new bool SpeedSoundOpened { get; set; }  // слой даёт только get: установщик остаётся у владельца (T112s-b9)
        DateTime SpeedSoundAppliedUtc { set; }
        string? SpeedSoundPendingSource { set; }
        DateTime RestartClockStartUtc { set; }
        int RestartClockFixes { set; }
        System.Diagnostics.Stopwatch RestartDiagClock { get; }
        int RestartDiagRun { get; set; }
        List<string> RestartDiagLines { get; }
        int CountdownIndex { get; }
        CanonicalTrack? Track { get; }
        string Seq { get; }               // opts.Seq: имя записи для строки журнала
        string? Regress { get; }          // opts.Regress: имя прогона проверки или null
        IAttemptClock FallbackClock { get; }

        // --- данные попытки ---
        IAttemptBody SoloBody { get; }

        // --- состояние попытки (T112a4-a): единые методы сброса полей оценки и создания
        // оценщика; их же зовут операции IAttemptActions фичи (ResetAttemptState, SetAttemptTrack) ---
        void ResetScoreFields(bool closeAttempt);
        void SetTrackScorer(CanonicalTrack? track);

        // --- действия фичи и узла ---
        string AttemptPlayersText();
        void HideFinalOverlayCore();
        void SetPauseMenuCore(bool open);
        void UpdatePlayButton();
        bool StartGateWanted();
        void ResetStopPoseTrackers();
        void ResetStartGateHold();
        bool DuoAttemptOn();
        void StartDuoAttempt();
    }
}
