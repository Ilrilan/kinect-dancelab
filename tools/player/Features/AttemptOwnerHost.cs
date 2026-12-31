// Features/AttemptOwnerHost.cs — держатель поверхностей владельца фичи попытки: явные
// реализации IPlaybackOwner и IRestartOwner (по одной строке на член через объекты фичи)
// как тип (T111f8af5, specs/player/architecture.md, правило о выделенных сущностях):
// строки переехали из Features/AttemptFeature.cs слово в слово (принцип 11). Объекты, через
// которые фича делает эти строки (окно, держатели данных носителя, рестарта и попытки,
// личные данные игрока, ленивые поверхности чужих фич), держатель получает конструктором;
// члены, чьи тела зовут методы или сущности самой фичи (ядро рестарта с нуля, ядро меню
// паузы, скрытие вуали, ядро показа итога, сбросы и подобные), приходят делегатами, которые
// фича задаёт лямбдами со ссылками на свои поля (лямбда читает поле в момент вызова).
using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Держатель поверхностей владельца (T111f8af5): IPlaybackOwner читает
    /// AttemptPlayback (T111f8w), IRestartOwner — AttemptRestart (T111f8x2) и RestartMedia
    /// (T111f8x1). Каждый член — одна строка через переданные объекты и пересылки
    /// (правило 9 шаблона выноса). Поведение не меняется: те же строки делала фича.</summary>
    internal sealed class AttemptOwnerHost : IPlaybackOwner, IRestartOwner
    {
        private readonly IAttemptHost host;
        private readonly RestartState restartState; // держатель состояния рестарта, владелец — окно (T111f8ab)
        private readonly CarrierState carrierState; // держатель состояния носителей, владелец — окно (T111f8y)
        private readonly PlayState state; // данные попытки (T111f8t)
        private readonly IAttemptBody soloBody;
        private readonly Func<IRecordCardActions> cardFactory;  // лениво: карточка зовёт ход танца в ответ (правило 9, T111f5b3-2)
        private readonly Func<IMediaActions> mediaFactory;      // лениво: носители зовут ход танца в ответ (правило 9, T111f5b3-2)
        private readonly Func<IHistoryActions> historyFactory;  // лениво: история пишется попыткой (правило 9, T111f5b3-2)
        private readonly Func<IViewsActions> viewsFactory;      // лениво: ракурсы (правило 9, T111f5b3-2)
        private readonly Action<bool> restartFromZeroCore;       // ядро рестарта с нуля — сущность AttemptRestart (T111f8x2)
        private readonly Action<string> restartFromZeroByEffect; // пуск с нуля действием Restart задачи B2: restart.Restart(fromStep)
        private readonly Action closePauseCameraScreensCore;     // ядро закрытия экранов ракурсов паузы (T111f3c1a)
        private readonly Action showFinalOverlayByMode;          // ядро показа итога по режиму игры (T111f3c1a)
        private readonly Action hideFinalOverlayCore;            // ядро прятанья финального экрана (T111f3c1a)
        private readonly Action<bool> setPauseMenuCore;          // ядро меню паузы (T111f3c1a)
        private readonly Action updatePlayButton;                // текст кнопки плей/пауза
        private readonly Func<bool> startGateWanted;             // условие включения ожидания начальной позы (T111f8af2)
        private readonly Action togglePlay;                      // вход плей/пауза (B7d): пауза снята шагом, идёт тело
        private readonly Action resetStopPoseTrackers;           // сброс трекеров позы остановки (T111f8af1)
        private readonly Action resetStartGateHold;              // сброс удержания стартовой позы (T111f8af2)

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public AttemptOwnerHost(IAttemptHost host, RestartState restartState, CarrierState carrierState, PlayState state,
            IAttemptBody soloBody, Func<IRecordCardActions> card, Func<IMediaActions> mediaActions,
            Func<IHistoryActions> history, Func<IViewsActions> views,
            Action<bool> restartFromZeroCore, Action<string> restartFromZeroByEffect,
            Action closePauseCameraScreensCore, Action showFinalOverlayByMode, Action hideFinalOverlayCore,
            Action<bool> setPauseMenuCore, Action updatePlayButton, Func<bool> startGateWanted, Action togglePlay,
            Action resetStopPoseTrackers, Action resetStartGateHold)
        {
            this.host = host;
            this.restartState = restartState;
            this.carrierState = carrierState;
            this.state = state;
            this.soloBody = soloBody;
            this.cardFactory = card;
            this.mediaFactory = mediaActions;
            this.historyFactory = history;
            this.viewsFactory = views;
            this.restartFromZeroCore = restartFromZeroCore;
            this.restartFromZeroByEffect = restartFromZeroByEffect;
            this.closePauseCameraScreensCore = closePauseCameraScreensCore;
            this.showFinalOverlayByMode = showFinalOverlayByMode;
            this.hideFinalOverlayCore = hideFinalOverlayCore;
            this.setPauseMenuCore = setPauseMenuCore;
            this.updatePlayButton = updatePlayButton;
            this.startGateWanted = startGateWanted;
            this.togglePlay = togglePlay;
            this.resetStopPoseTrackers = resetStopPoseTrackers;
            this.resetStartGateHold = resetStartGateHold;
        }

        // --- пересылки фичи: чтение и запись через переданные поверхности, имена сохранены —
        // перенесённые строки не менялись ---
        private UiMode uiMode => host.UiMode;
        private Options opts => host.Opts;
        private CanonicalTrack? track => host.Track;
        private bool mediaOk => carrierState.MediaOk;
        private bool media2Ok => carrierState.Media2Ok;
        private bool videoOk => carrierState.VideoOk;
        private bool musicEnded { get => carrierState.MusicEnded; set => carrierState.MusicEnded = value; }
        private double speedFactor => carrierState.SpeedFactor;
        private int mediaGeneration { get => carrierState.MediaGeneration; set => carrierState.MediaGeneration = value; }
        private string? currentMusicFile => carrierState.CurrentMusicFile;
        private string? speedSoundFile => carrierState.SpeedSoundFile;
        private double speedSoundStep => carrierState.SpeedSoundStep;
        private bool speedSoundOpened { get => carrierState.SpeedSoundOpened; set => carrierState.SpeedSoundOpened = value; }
        private DateTime speedSoundAppliedUtc { set => carrierState.SpeedSoundAppliedUtc = value; }
        private string? speedSoundPendingSource { set => carrierState.SpeedSoundPendingSource = value; }
        private IAttemptClock musicTailClock => host.MusicTailClock;
        private IAttemptClock fallbackClock => host.FallbackClock;
        private int countdownIndex => host.CountdownIndex;
        private int viewCount => Views.ViewCount;
        private ScoringParams attemptParams => host.AttemptParams;
        private bool DuoAttemptOn() => host.DuoAttemptOn();
        private string Pos() => Media.Pos();
        private double ClockSeconds() => host.ClockSeconds();
        private void EndPreview(bool done, double sec) => Media.EndPreview(done, sec);
        private void AppendAttemptsForAll(bool done, double sec) => History.AppendAttemptsForAll(done, sec);
        private string AttemptPlayersText() => host.AttemptPlayersText();
        private void SetStatus(string text) => Card.SetStatus(text);
        private void StartDuoAttempt() => host.StartDuoAttempt();
        private void RestartDiag(string who, string extra) => host.RestartDiag(who, extra);
        private void RestartFromZeroCore(bool viaStartGate) => restartFromZeroCore(viaStartGate);
        private void RestartFromZeroByEffect(string fromStep) => restartFromZeroByEffect(fromStep);
        private void ClosePauseCameraScreensCore() => closePauseCameraScreensCore();
        private void ShowFinalOverlayByMode() => showFinalOverlayByMode();
        private void HideFinalOverlayCore() => hideFinalOverlayCore();
        private void SetPauseMenuCore(bool open) => setPauseMenuCore(open);
        private void UpdatePlayButton() => updatePlayButton();
        private bool StartGateWanted() => startGateWanted();
        private void TogglePlay() => togglePlay();
        private void ResetStopPoseTrackers() => resetStopPoseTrackers();
        private void ResetStartGateHold() => resetStartGateHold();

        /// <summary>Поверхности чужих фич: resolving в момент вызова, не в конструкторе,
        /// чтобы ленивые свойства окна не зацикливались (правило 9, T111f5b3-2).</summary>
        private IRecordCardActions Card => cardFactory();
        private IMediaActions Media => mediaFactory();
        private IHistoryActions History => historyFactory();
        private IViewsActions Views => viewsFactory();

        // --- IPlaybackOwner: узкая поверхность владельца для AttemptPlayback (T111f8w, правило 9
        // шаблона выноса): каждый член — одна строка через существующие пересылки фичи ---
        bool IPlaybackOwner.MediaOk => mediaOk;
        bool IPlaybackOwner.Media2Ok => media2Ok;
        bool IPlaybackOwner.VideoOk => videoOk;
        bool IPlaybackOwner.MusicEnded => musicEnded;
        double IPlaybackOwner.SpeedFactor => speedFactor;
        int IPlaybackOwner.ViewCount => viewCount;
        double IPlaybackOwner.StopPoseStartClock => state.StopPoseStartClock;
        DateTime IPlaybackOwner.RestartClockGuardUtc { set => restartState.ClockGuardUtc = value; }
        string? IPlaybackOwner.SpeedSoundFile => speedSoundFile;
        double IPlaybackOwner.SpeedSoundStep => speedSoundStep;
        bool IPlaybackOwner.SpeedSoundOpened => speedSoundOpened;
        UiMode IPlaybackOwner.UiMode => uiMode;
        string IPlaybackOwner.MenuHintText => host.MenuHintText;
        IAttemptClock IPlaybackOwner.MusicTailClock => musicTailClock;
        string IPlaybackOwner.Pos() => Pos();
        double IPlaybackOwner.ClockSeconds() => ClockSeconds();
        void IPlaybackOwner.EndPreview(bool done, double sec) => EndPreview(done, sec);
        void IPlaybackOwner.AppendAttemptsForAll(bool done, double sec) => AppendAttemptsForAll(done, sec);
        void IPlaybackOwner.RestartDiag(string who, string extra) => RestartDiag(who, extra);
        void IPlaybackOwner.RestartFromZeroCore(bool viaStartGate) => RestartFromZeroCore(viaStartGate);
        void IPlaybackOwner.RestartFromZeroByEffect(string fromStep) => RestartFromZeroByEffect(fromStep);
        void IPlaybackOwner.ClosePauseCameraScreensCore() => ClosePauseCameraScreensCore();
        void IPlaybackOwner.ShowFinalOverlayByMode() => ShowFinalOverlayByMode();

        // --- IRestartOwner: узкая поверхность владельца для RestartMedia (T111f8x1, правило 9
        // шаблона выноса): каждый член — одна строка через существующие пересылки фичи ---
        bool IRestartOwner.MediaOk => mediaOk;
        bool IRestartOwner.Media2Ok => media2Ok;
        bool IRestartOwner.VideoOk => videoOk;
        int IRestartOwner.ViewCount => viewCount;
        string? IRestartOwner.CurrentMusicFile => currentMusicFile;
        int IRestartOwner.MediaGeneration { get => mediaGeneration; set => mediaGeneration = value; }
        string? IRestartOwner.SpeedSoundFile => speedSoundFile;
        bool IRestartOwner.SpeedSoundOpened { get => speedSoundOpened; set => speedSoundOpened = value; }
        DateTime IRestartOwner.SpeedSoundAppliedUtc { set => speedSoundAppliedUtc = value; }
        string? IRestartOwner.SpeedSoundPendingSource { set => speedSoundPendingSource = value; }
        DateTime IRestartOwner.RestartClockGuardUtc { set => restartState.ClockGuardUtc = value; }
        DateTime IRestartOwner.RestartClockStartUtc { set => restartState.ClockStartUtc = value; }
        int IRestartOwner.RestartClockFixes { set => restartState.ClockFixes = value; }
        UiMode IRestartOwner.UiMode => uiMode;
        void IRestartOwner.RestartDiag(string who, string extra) => RestartDiag(who, extra);
        void IRestartOwner.SetStatus(string text) => SetStatus(text);
        IAttemptClock IRestartOwner.FallbackClock => fallbackClock;

        // --- IRestartOwner, группа «отсчёт и рестарт» (T111f8x2, правило 9 шаблона выноса):
        // члены AttemptRestart — каждая строка через существующие пересылки фичи ---
        bool IRestartOwner.MusicEnded { get => musicEnded; set => musicEnded = value; }
        void IRestartOwner.ResetScoreFields(bool closeAttempt) => ResetScoreFields(closeAttempt);
        void IRestartOwner.SetTrackScorer(CanonicalTrack? track) => SetTrackScorer(track);
        int IRestartOwner.CountdownIndex => countdownIndex;
        CanonicalTrack? IRestartOwner.Track => track;
        string IRestartOwner.Seq => opts.Seq;
        string? IRestartOwner.Regress => opts.Regress;
        ScoringParams IRestartOwner.AttemptParams => attemptParams;
        double IRestartOwner.SpeedSoundStep => speedSoundStep;
        System.Diagnostics.Stopwatch IRestartOwner.RestartDiagClock => restartState.DiagClock;
        int IRestartOwner.RestartDiagRun { get => restartState.DiagRun; set => restartState.DiagRun = value; }
        List<string> IRestartOwner.RestartDiagLines => restartState.DiagLines;
        IAttemptBody IRestartOwner.SoloBody => soloBody;
        string IRestartOwner.AttemptPlayersText() => AttemptPlayersText();
        void IRestartOwner.HideFinalOverlayCore() => HideFinalOverlayCore();
        void IRestartOwner.SetPauseMenuCore(bool open) => SetPauseMenuCore(open);
        void IRestartOwner.ClosePauseCameraScreensCore() => ClosePauseCameraScreensCore();
        void IRestartOwner.UpdatePlayButton() => UpdatePlayButton();
        bool IRestartOwner.StartGateWanted() => StartGateWanted();
        void IRestartOwner.TogglePlay() => TogglePlay();
        void IRestartOwner.AppendAttemptsForAll(bool done, double sec) => AppendAttemptsForAll(done, sec);
        void IRestartOwner.ResetStopPoseTrackers() => ResetStopPoseTrackers();
        void IRestartOwner.ResetStartGateHold() => ResetStartGateHold();
        bool IRestartOwner.DuoAttemptOn() => DuoAttemptOn();
        void IRestartOwner.StartDuoAttempt() => StartDuoAttempt();
        double IRestartOwner.ClockSeconds() => ClockSeconds();

        // --- Состояние попытки одного игрока (T112a4-a): владелец — soloBody. Единые методы
        // сброса полей оценки и создания оценщика зовут RestartCore (через IRestartOwner) и
        // явные реализации IAttemptActions фичи; чтения и закрытие — та же поверхность ---
        /// <summary>Сброс полей оценки одного игрока (T112a4-a): оценка null, время оценки NaN,
        /// накопители покрытия 0 и 0; closeAttempt закрывает попытку (смена записи). Рестарт с нуля
        /// попытку не трогает: различие вызовов — параметром.</summary>
        internal void ResetScoreFields(bool closeAttempt)
        {
            soloBody.LastScore = null;
            soloBody.LastScoredT = double.NaN;
            soloBody.CoverageSum = 0;
            soloBody.CoverageCount = 0;
            if (closeAttempt)
            {
                soloBody.AttemptOpen = false;
            }
        }

        /// <summary>Оценщик по треку и параметрам попытки (T112a4-a); трека нет — оценщика нет:
        /// рестарт с нуля при незагруженном эталоне держит прежний оценщик, поведение прежнее.</summary>
        internal void SetTrackScorer(CanonicalTrack? track)
        {
            if (track != null)
            {
                soloBody.Scorer = new AttemptScorer(track, attemptParams);
            }
        }

        /// <summary>Сброс прежней оценки при смене записи (T112a4-a): те же поля, что у рестарта,
        /// плюс оценщик null и попытка закрыта; тело IAttemptActions.ResetAttemptState.</summary>
        internal void ResetAttemptState()
        {
            ResetScoreFields(closeAttempt: true);
            soloBody.Scorer = null;
        }

        /// <summary>Чтение состояния попытки (T112a4-a): те же значения, что окно возвращало
        /// через IRecordCardHost и IHistoryHost.</summary>
        internal bool AttemptOpen => soloBody.AttemptOpen;
        internal AttemptScore? LastScore => soloBody.LastScore;
        internal double CoverageSum => soloBody.CoverageSum;
        internal int CoverageCount => soloBody.CoverageCount;

        /// <summary>Попытка закрыта (T112a4-a): только AttemptOpen = false, тело
        /// IAttemptActions.CloseAttempt.</summary>
        internal void CloseAttempt() => soloBody.AttemptOpen = false;
    }
}
