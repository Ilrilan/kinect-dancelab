// T111f8x1 (T111f8, specs/player/architecture.md): контракт владельца для RestartMedia — узкая поверхность фичи для перезапуска носителей с нуля.
// T111f8x2: контракт дополнен членами группы «отсчёт и рестарт» (AttemptRestart) и сгруппирован
// тремя комментариями-заголовками (решение разбора третьей волны: «состояние узла и настроек»,
// «данные попытки», «действия фичи и узла»).
// T112s-b9: общие get-члены носителя переехали в слои ICarrierReader и ICarrierDiagnostics
// (specs/player/architecture.md:97, :265); set-члены рестарта оставались здесь.
// T112s-c10a: восемь set-членов сняты: состояние пишут операции владельца IRestartStateOps
// (IRestartStateOps.cs); get-члены MusicEnded и SpeedSoundOpened даёт слой ICarrierReader,
// MediaGeneration и RestartDiagRun остались get-членами здесь.

using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность владельца для RestartMedia (T111f8x1) и AttemptRestart (T111f8x2),
    /// образец IPlaybackOwner: ровно те члены, которых касаются перенесённые тела. Слой носителя
    /// наследуется от ICarrierDiagnostics (T112s-b9); записи состояния — операции владельца
    /// IRestartStateOps (T112s-c10a). Реализует AttemptOwnerHost (Features/AttemptOwnerHost.cs):
    /// члены — явные реализации по строке, операции — тела операций.</summary>
    internal interface IRestartOwner : ICarrierDiagnostics, IRestartStateOps
    {
        // --- состояние узла и настроек (после переносов владельцев групп полей строки явной
        // реализации во фиче пере-целиваются на поверхности владельцев) ---
        string? CurrentMusicFile { get; }
        int MediaGeneration { get; }             // пишет операция NextMediaGeneration (T112s-c10a)
        System.Diagnostics.Stopwatch RestartDiagClock { get; }
        int RestartDiagRun { get; }              // пишет операция NextRestartDiagRun (T112s-c10a)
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
