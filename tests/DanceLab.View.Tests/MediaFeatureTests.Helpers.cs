// T111f5b (+ дополнение): безоконная проверка фичи «носители» (specs/player/architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», шаг 6): фича с подставными поверхностями — записывающие
// заглушки IMediaView и IMediaHost; после вызова метода фичи заглушки записали ожидаемые вызовы
// вида и окна с ожидаемыми аргументами, состояние окна (поля области живут в окне) изменилось
// как в сегодняшнем коде. Методы, работающие с медиа, устройствами и таймерами
// (EnsureMusicOpenedAsync, ApplySpeedSound, TrackSpeedSound, Pos, Dur), без окна не проверяются.
// Фича создаётся и вызывается в одном STA-потоке StaRunner (владение WPF), окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка вида: ровно вызовы, которые фича делает сегодня.</summary>
    internal sealed class StubMediaView : IMediaView
    {
        public List<string> Calls { get; } = new List<string>();
        public void ShowCountdown(int? seconds) => Calls.Add("ShowCountdown " + (seconds?.ToString() ?? "null"));
        public void ShowPrepare(string? text) => Calls.Add("ShowPrepare " + (text ?? "null"));
        public void SetPreview(bool on) => Calls.Add("SetPreview " + on);
        public void HideAllOverlays() => Calls.Add("HideAllOverlays");
    }

    /// <summary>Записывающая заглушка окна: члены IMediaHost с их аргументами; состояние
    /// (поля области в окне) хранят простые поля и WPF-элементы из SetupWpf. Флаги хода танца
    /// с T111f3-lite живут в AttemptFeature — остался только читатель PreviewMode.</summary>
    internal sealed class StubMediaHost : IMediaHost
    {
        public List<string> Calls { get; } = new List<string>();
        public double ClockSecondsValue = 7.5;
        public bool DuoAttemptOnValue;
        public IReadOnlyList<string?> DuoProfileIdsValue = Array.Empty<string?>();
        public string TempRoot;

        // состояние окна (дополнение к T111f5b)
        public Options? OptsValue;
        public UiMode UiModeValue = UiMode.Debug;
        public ProfileStoreState ProfilesValue = ProfileStoreState.Empty;
        public List<RecordEntry> CatalogValue = new List<RecordEntry>();
        public IReadOnlyList<AttemptRecord> HistoryValue = Array.Empty<AttemptRecord>();
        public string HistoryOwnerValue = string.Empty;
        public bool DemoHistoryValue;
        public bool PreviewModeValue; // флаг читается владельцем-фичей; заглушка команд ведёт его, как AttemptFeature
        public bool MediaOkValue = false, VideoOkValue = false, MusicEndedValue = false, Media2OkValue = false;
        public int ViewCountValue = 1;
        public string? CurrentMusicFileValue;
        public int MediaGenerationValue = 0;
        public TimeSpan? PendingRestoreValue;
        public bool PendingResumeValue;
        public double SpeedFactorValue = 1.0;
        public string? SpeedSoundFileValue;
        public double SpeedSoundStepValue = 1.0;
        public bool SpeedSoundOpenedValue = false;
        public string? SpeedSoundFailedFileValue = null;
        public double SpeedSoundFailedStepValue = 0.0;
        public string? SpeedSoundFailMessageValue = null;
        public DateTime SpeedSoundAppliedUtcValue = default;
        public string? SpeedSoundPendingSourceValue = null;
        public int SpeedSoundRetriesValue = 0;

        // WPF-элементы окна: создаются в STA-потоке (SetupWpf); носитель с Manual —
        // конец показа зовёт media.Pause() (заглушка команд Hold рядом с ним)
        public MediaElement MediaValue = null!;
        public TextBlock SoundValueValue = null!;
        public MediaElement Media2Value = null!;
        public MediaElement SpeedMediaValue = null!;
        public Grid VideoPanelValue = null!;
        public Grid GhostPanelValue = null!;
        public Grid SecondViewPanelValue = null!;

        public StubMediaHost(string tempRoot) => TempRoot = tempRoot;

        public void SetupWpf()
        {
            MediaValue = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Close };
            SoundValueValue = new TextBlock();
            Media2Value = new MediaElement();
            SpeedMediaValue = new MediaElement();
            VideoPanelValue = new Grid();
            GhostPanelValue = new Grid();
            SecondViewPanelValue = new Grid();
        }

        // Поверхности чужих фич — заглушки StubMediaCard, StubMediaHistory, StubMediaLogin ниже.
        public double ClockSeconds() => ClockSecondsValue;
        public bool DuoAttemptOn() => DuoAttemptOnValue;
        public void SayDebug(string line) => Calls.Add("SayDebug " + line);
        public string RepoRoot() => TempRoot;
        public void RestartDiag(string who, string extra) => Calls.Add("RestartDiag " + who);
        public void ShowPreviewDoneScreen() => Calls.Add("ShowPreviewDoneScreen");
        public void PreviewHistoryUpdated(IReadOnlyList<AttemptRecord> attempts)
        {
            Calls.Add("PreviewHistoryUpdated " + attempts.Count);
            HistoryValue = attempts; // как preGame.SetHistory: строка видна без перечитывания файла
        }
        public void SetTailClockRate(double rate) => Calls.Add("SetTailClockRate " + rate);
        public IEnumerable<string?> DuoProfileIds() => DuoProfileIdsValue;

        public Options Opts => OptsValue!;
        public UiMode UiMode => UiModeValue;
        public ProfileStoreState Profiles => ProfilesValue;
        public IReadOnlyList<RecordEntry> Catalog => CatalogValue;
        public IReadOnlyList<AttemptRecord> History { get => HistoryValue; set => HistoryValue = value; }
        public string HistoryOwner => HistoryOwnerValue;
        public bool DemoHistory => DemoHistoryValue;
        public bool PreviewMode => PreviewModeValue; // только чтение: запись — команды IAttemptActions
        public bool MediaOk { get => MediaOkValue; set => MediaOkValue = value; }
        public bool VideoOk { get => VideoOkValue; set => VideoOkValue = value; }
        public bool MusicEnded { get => MusicEndedValue; set => MusicEndedValue = value; }
        public bool Media2Ok { get => Media2OkValue; set => Media2OkValue = value; }
        public int ViewCount => ViewCountValue;
        public string? CurrentMusicFile { get => CurrentMusicFileValue; set => CurrentMusicFileValue = value; }
        public int MediaGeneration { get => MediaGenerationValue; set => MediaGenerationValue = value; }
        public TimeSpan? PendingRestore { set => PendingRestoreValue = value; } // сброс носителей слот очищает (T112y-b2-b, T112s-c3)
        public bool PendingResume { set => PendingResumeValue = value; }
        public double SpeedFactor => SpeedFactorValue;
        public MediaElement Media2 => Media2Value;
        public MediaElement SpeedMedia => SpeedMediaValue;
        public Grid VideoPanel => VideoPanelValue;
        public Grid GhostPanel => GhostPanelValue;
        public Grid SecondViewPanel => SecondViewPanelValue;
        public string? SpeedSoundFile { get => SpeedSoundFileValue; set => SpeedSoundFileValue = value; }
        public double SpeedSoundStep { get => SpeedSoundStepValue; set => SpeedSoundStepValue = value; }
        public bool SpeedSoundOpened { get => SpeedSoundOpenedValue; set => SpeedSoundOpenedValue = value; }
        public string? SpeedSoundFailedFile { get => SpeedSoundFailedFileValue; set => SpeedSoundFailedFileValue = value; }
        public double SpeedSoundFailedStep { get => SpeedSoundFailedStepValue; set => SpeedSoundFailedStepValue = value; }
        public string? SpeedSoundFailMessage { set => SpeedSoundFailMessageValue = value; }
        public DateTime SpeedSoundAppliedUtc { get => SpeedSoundAppliedUtcValue; set => SpeedSoundAppliedUtcValue = value; }
        public string? SpeedSoundPendingSource { get => SpeedSoundPendingSourceValue; set => SpeedSoundPendingSourceValue = value; }
        public int SpeedSoundRetries { get => SpeedSoundRetriesValue; set => SpeedSoundRetriesValue = value; }
    }

    /// <summary>Записывающая заглушка команд хода танца (T111f3-lite): фича зовёт команды,
    /// заглушка пишет факт и ведёт признаки владельца (пауза, режим показа на IMediaHost).</summary>
    internal sealed class StubMediaAttempt : IAttemptActions
    {
        private readonly StubMediaHost host;

        public StubMediaAttempt(StubMediaHost host) => this.host = host;

        public List<string> Calls { get; } = new List<string>();
        public bool PausedState;

        // --- состояние попытки (T112a4-a): чтения — поля заглушки, операции пишут в журнал ---
        public bool AttemptOpenValue;
        public AttemptScore? LastScoreValue { get; set; }
        public double CoverageSumValue { get; set; }
        public int CoverageCountValue { get; set; }
        public CanonicalTrack? SetAttemptTrackValue;

        public bool AttemptOpen => AttemptOpenValue;
        public AttemptScore? LastScore => LastScoreValue;
        public double CoverageSum => CoverageSumValue;
        public int CoverageCount => CoverageCountValue;
        public void CloseAttempt() { AttemptOpenValue = false; Calls.Add("CloseAttempt"); }
        public void ResetAttemptState() => Calls.Add("ResetAttemptState");
        public GhostLengths SetAttemptTrack(CanonicalTrack track) { SetAttemptTrackValue = track; Calls.Add("SetAttemptTrack"); return GhostLengths.FromLeg(track.LegLengthM); }

        public bool CarrierHalted => PausedState;
        public void Hold() { PausedState = true; Calls.Add("Hold"); }
        public void ResetForNewRecord() { PausedState = false; Calls.Add("ResetForNewRecord"); }
        public void LeaveToPreGame() { Calls.Add("LeaveToPreGame"); }
        public void BeginPreview() { PausedState = false; host.PreviewModeValue = true; Calls.Add("BeginPreview"); }
        public void PreviewEnded() { host.PreviewModeValue = false; Calls.Add("PreviewEnded"); }
        public void ResumeOrHold(bool resume) { PausedState = !resume; Calls.Add("ResumeOrHold " + resume); }
        public bool HoldAtZero(bool previewScreenOpen) { Calls.Add("HoldAtZero " + previewScreenOpen); return true; }
        public bool ApplyStepToCarrier() { Calls.Add("ApplyStepToCarrier"); return PausedState; }
        public void UpdatePlayButton() { Calls.Add("UpdatePlayButton"); }
        public void StartAttempt() { Calls.Add("StartAttempt"); }
        public void HideFinalOverlay() { Calls.Add("HideFinalOverlay"); }
        public void RecomputeStopPoseIntervals() { Calls.Add("RecomputeStopPoseIntervals"); }
        public IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals => Array.Empty<(double FromSec, double ToSec)>(); // T111f8c
        public void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) { }
        public void RestartFromZero() { Calls.Add("RestartFromZero"); }
        public void ClosePauseCameraScreens() { Calls.Add("ClosePauseCameraScreens"); }
        public void ResetBodyCalibration() { Calls.Add("ResetBodyCalibration"); }
    }

    /// <summary>Записывающая заглушка фичи карточки записи (правило 9, T111f5b3-2): носители
    /// зовут строку состояния карточки на прежнем месте (сторож музыки).</summary>
    internal sealed class StubMediaCard : IRecordCardActions
    {
        public List<string> Calls { get; } = new List<string>();
        public void SetStatus(string text) => Calls.Add("SetStatus " + text);
        public void BackToLibrary() => Calls.Add("BackToLibrary");
        public RecordEntry? TitleEntry(string seq) => null;
    }

    /// <summary>Заглушка фичи истории (правило 9, T111f5b3-2): путь строки истории показа —
    /// тот же файл, что в окне; дозапись показа пишет в список памяти владельца (T112s-c5).</summary>
    internal sealed class StubMediaHistory : IHistoryActions
    {
        private readonly string root;
        private StubMediaHost? owner; // владелец списка в памяти, привязывается рядом с созданием окна

        public StubMediaHistory(string root) => this.root = root;

        /// <summary>Привязка владельца списка в памяти (T112s-c5): зовётся в Run рядом с созданием хоста.</summary>
        public void Own(StubMediaHost host) => owner = host;

        public void EnsureHistory() { }
        public void DeleteHistoryFile(string profileId) { }
        public void AppendAttemptsForAll(bool done, double sec) { }
        public string HistoryPath(string profileId) => Path.Combine(root, "history-" + profileId + ".txt");

        public void AppendPreviewAttempt(AttemptRecord attempt)
        {
            if (owner == null)
            {
                return;
            }

            var updated = new List<AttemptRecord>(owner.History) { attempt };
            owner.History = updated;
        }

        public void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title)
        {
            style = "style"; level = "level"; typeNo = "type"; title = "title";
        }
    }

    /// <summary>Записывающая заглушка фичи входа (правило 9, T111f5b3-2): носители зовут
    /// показ экранов до игры на прежнем месте.</summary>
    internal sealed class StubMediaLogin : ILoginActions
    {
        public List<string> Calls { get; } = new List<string>();
        public void UpdateDuoLoginPanel() { }
        public BodyMeasures? LoginMeasures() => null;
        public double ProfileLegM() => 0.9;
        public void ShowPreGame(bool on) => Calls.Add("ShowPreGame " + on);
    }
}
