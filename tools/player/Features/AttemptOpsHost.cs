// Features/AttemptOpsHost.cs — держатель поверхностей сущностей фичи попытки: явные
// реализации IAttemptStopPoseHost, IAttemptStartGateHost, IAttemptLiveHost, IAttemptHudHost,
// IAttemptCommandsHost (по одной строке на член через объекты фичи) как тип (T111f8af5,
// specs/player/architecture.md, правило о выделенных сущностях): строки переехали из
// Features/AttemptFeature.cs слово в слово (принцип 11). Объекты, через которые фича делает
// эти строки (окно, данные попытки, флаги хода, данные носителя, суррогаты регрессий, игроки,
// журнал, таймер отсчёта, канал событий, ленивые носители и вход), держатель получает
// конструктором; члены, чьи тела зовут методы или сущности самой фичи (пауза по позе, ядра
// рестарта, меню паузы, вуали, сбросы, входы Start/StartHeld и условие ожидания позы),
// приходят делегатами, которые фича задаёт лямбдами со ссылками на свои поля.
using System;
using System.Globalization;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность держателя для входов попытки (T111f8af5): только члены четырёх
    /// перенесённых тел (StagePlay, StartAttempt, RestartFromEnd, PauseByStopPose), которых нет
    /// среди пяти поверхностей сущностей ниже. Тела зовут их через AttemptStageOps.</summary>
    internal interface IAttemptOpsHost
    {
        /// <summary>Ступень окна: данные попытки ставятся только на ступени Play (S66, T70).</summary>
        Stage Stage { get; }
        /// <summary>Условие включения ожидания начальной позы (T111f8af2).</summary>
        bool StartGateWanted();
        /// <summary>Действие строки «StartHeld» ступени Play (B2): начало попытки через ожидание позы.</summary>
        void StartHeld();
        /// <summary>Действие строки «Start» ступени Play (B2): начало попытки отсчётом.</summary>
        void Start();
    }

    /// <summary>Держатель поверхностей сущностей (T111f8af5): логика позы остановки читает
    /// IAttemptStopPoseHost (T111f8af1), ожидание начальной позы — IAttemptStartGateHost
    /// (T111f8af2), живой тик — IAttemptLiveHost (T111f8af3), надписи экрана — IAttemptHudHost
    /// (T111f8af3), команды автомата — IAttemptCommandsHost (T111f8af4), входы попытки —
    /// IAttemptOpsHost. Каждый член — одна строка через переданные объекты и пересылки.
    /// Поведение не меняется: те же строки делала фича.</summary>
    internal sealed class AttemptOpsHost : IAttemptStopPoseHost, IAttemptStartGateHost, IAttemptLiveHost, IAttemptHudHost, IAttemptCommandsHost, IAttemptOpsHost
    {
        private readonly IAttemptHost host;
        private readonly PlayState state; // данные попытки (T111f8t)
        private readonly AttemptFlags flags; // читальщик семи признаков хода (C1c-1, C1c-2)
        private readonly CarrierState carrierState; // держатель состояния носителей, владелец — окно (T111f8y)
        private readonly IAttemptDemoInput demoInput; // суррогаты регрессий и снимков: чтение через узкий контракт (T111f8sl37)
        private readonly IAttemptDuoRun[] duoPlayers;
        private readonly IAttemptBody soloBody;
        private readonly IAttemptDuoRun[] stopPosePlayers; // обёртки игроков для поверхности стоп-позы (T112a6-a)
        private readonly IAttemptBody stopPoseSolo;        // обёртка личных данных для поверхности стоп-позы (T112a6-a)
        private readonly SessionJournal? journal;
        private readonly DispatcherTimer countdownTimer;
        private readonly IAttemptFlow flow; // поверхность хода попытки (T111f3b4+T111f3c1a): Emit и NoteProgram
        private readonly Func<IMediaActions> mediaFactory;  // лениво: носители зовут ход танца в ответ (правило 9, T111f5b3-2)
        private readonly Func<ILoginActions> loginFactory;  // лениво: вход (правило 9, T111f5b3-2)
        private readonly Action pauseFromStopPose;           // пауза по позе остановки: playback.PauseFromStopPose (T111f8w)
        private readonly Action<bool> restartFromZeroCore;   // ядро рестарта с нуля — сущность AttemptRestart (T111f8x2)
        private readonly Action<bool> setPauseMenuCore;      // ядро меню паузы (T111f3c1a): playback.SetPauseMenuCore
        private readonly Action hideFinalOverlayCore;        // ядро прятанья финального экрана (T111f3c1a)
        private readonly Action resetStopPoseTrackers;       // сброс трекеров позы остановки (T111f8af1)
        private readonly Action resetStartGateHold;          // сброс удержания стартовой позы (T111f8af2)
        private readonly Action closePauseCameraScreensCore; // ядро закрытия экранов ракурсов паузы (T111f3c1a)
        private readonly Func<bool> startGateWanted;         // условие включения ожидания начальной позы (T111f8af2)
        private readonly Action startHeld;                   // действие строки «StartHeld» (B2): restart.StartHeld
        private readonly Action start;                       // действие строки «Start» (B2): restart.Start

        /// <summary>Конструктор запоминает переданное и один раз строит обёртки данных игроков
        /// для поверхности стоп-позы: на тике выделений памяти нет (T112a6-a).</summary>
        public AttemptOpsHost(IAttemptHost host, PlayState state, AttemptFlags flags, CarrierState carrierState,
            IAttemptDemoInput demoInput, IAttemptDuoRun[] duoPlayers, IAttemptBody soloBody,
            SessionJournal? journal, DispatcherTimer countdownTimer, IAttemptFlow flow,
            Func<IMediaActions> mediaActions, Func<ILoginActions> login,
            Action pauseFromStopPose, Action<bool> restartFromZeroCore, Action<bool> setPauseMenuCore,
            Action hideFinalOverlayCore, Action resetStopPoseTrackers, Action resetStartGateHold,
            Action closePauseCameraScreensCore, Func<bool> startGateWanted, Action startHeld, Action start)
        {
            this.host = host;
            this.state = state;
            this.flags = flags;
            this.carrierState = carrierState;
            this.demoInput = demoInput;
            this.duoPlayers = duoPlayers;
            this.soloBody = soloBody;
            this.stopPosePlayers = new IAttemptDuoRun[duoPlayers.Length]; // обёртки строятся один раз: на тике выделений памяти нет
            for (var i = 0; i < duoPlayers.Length; i++)
            {
                this.stopPosePlayers[i] = new StopPoseDuoRun(duoPlayers[i], demoInput);
            }
            this.stopPoseSolo = new StopPoseBody(soloBody, demoInput);
            this.journal = journal;
            this.countdownTimer = countdownTimer;
            this.flow = flow;
            this.mediaFactory = mediaActions;
            this.loginFactory = login;
            this.pauseFromStopPose = pauseFromStopPose;
            this.restartFromZeroCore = restartFromZeroCore;
            this.setPauseMenuCore = setPauseMenuCore;
            this.hideFinalOverlayCore = hideFinalOverlayCore;
            this.resetStopPoseTrackers = resetStopPoseTrackers;
            this.resetStartGateHold = resetStartGateHold;
            this.closePauseCameraScreensCore = closePauseCameraScreensCore;
            this.startGateWanted = startGateWanted;
            this.startHeld = startHeld;
            this.start = start;
        }

        // --- пересылки фичи: чтение и запись через переданные поверхности, имена сохранены —
        // перенесённые строки не менялись ---
        private UiMode uiMode => host.UiMode;
        private PlayerSession? session => host.Session;
        private Options opts => host.Opts;
        private CanonicalTrack? track => host.Track;
        private ScoringParams attemptParams => host.AttemptParams;
        private bool mediaOk => carrierState.MediaOk;
        private double speedFactor => carrierState.SpeedFactor;
        private int countdownRemaining => state.CountdownRemaining;
        private bool DuoAttemptOn() => host.DuoAttemptOn();
        private bool CoverageOk(AttemptComparison comparison) => host.CoverageOk(comparison);
        private void RestartDiag(string who, string extra) => host.RestartDiag(who, extra);
        private string Pos() => Media.Pos();
        private double ClockSeconds() => host.ClockSeconds();
        private void EndPreview(bool done, double sec) => Media.EndPreview(done, sec);
        private void PauseFromStopPose() => pauseFromStopPose();
        private void RestartFromZeroCore() => restartFromZeroCore(false); // прежний вызов с пустым viaStartGate (B7d-2)
        private void SetPauseMenuCore(bool open) => setPauseMenuCore(open);
        private void HideFinalOverlayCore() => hideFinalOverlayCore();
        private void ResetStopPoseTrackers() => resetStopPoseTrackers();
        private void ResetStartGateHold() => resetStartGateHold();
        private void ClosePauseCameraScreensCore() => closePauseCameraScreensCore();
        private bool StartGateWanted() => startGateWanted();
        private void StartHeld() => startHeld();
        private void Start() => start();

        /// <summary>Поверхности чужих фич: resolving в момент вызова, не в конструкторе,
        /// чтобы ленивые свойства окна не зацикливались (правило 9, T111f5b3-2).</summary>
        private IMediaActions Media => mediaFactory();
        private ILoginActions Login => loginFactory();

        // --- IAttemptStopPoseHost: узкая поверхность фичи и окна для AttemptStopPoseOps (T111f8af1,
        // правило 9 шаблона выноса). Правило подстановки кадров одно: LastFrame на этой поверхности
        // равен demoInput.StopPoseDemoFrame ?? кадр игрока, поэтому DuoPlayers и SoloBody отдают
        // обёртки, построенные в конструкторе (T112a6-a) ---
        bool IAttemptStopPoseHost.DuoAttemptOn() => DuoAttemptOn();
        IAttemptDuoRun[] IAttemptStopPoseHost.DuoPlayers => stopPosePlayers;
        IAttemptBody IAttemptStopPoseHost.SoloBody => stopPoseSolo;
        CanonicalTrack? IAttemptStopPoseHost.Track => track;
        bool IAttemptStopPoseHost.Paused => flags.Paused;
        bool IAttemptStopPoseHost.FinalShown => flags.FinalShown;
        int IAttemptStopPoseHost.CountdownRemaining => countdownRemaining;
        double IAttemptStopPoseHost.SpeedFactor => speedFactor;
        double IAttemptStopPoseHost.ClockSeconds() => ClockSeconds();
        string IAttemptStopPoseHost.Pos() => Pos();
        void IAttemptStopPoseHost.EndPreview(bool done, double sec) => EndPreview(done, sec);
        void IAttemptStopPoseHost.RestartDiag(string who, string extra) => RestartDiag(who, extra);
        void IAttemptStopPoseHost.PauseFromStopPose() => PauseFromStopPose();
        double IAttemptStopPoseHost.StopPoseStartClock { get => state.StopPoseStartClock; set => state.StopPoseStartClock = value; }
        void IAttemptStopPoseHost.EmitStopPoseFired(int playerIndex) => flow.Emit(CommandKind.StopPoseFired, playerIndex.ToString(CultureInfo.InvariantCulture));

        // --- IAttemptStartGateHost: узкая поверхность фичи и окна для AttemptStartGateOps
        // (T111f8af2, правило 9 шаблона выноса): каждый член — одна строка через существующие
        // пересылки фичи ---
        bool IAttemptStartGateHost.DuoAttemptOn() => DuoAttemptOn();
        IAttemptDuoRun[] IAttemptStartGateHost.DuoPlayers => duoPlayers;
        IAttemptBody IAttemptStartGateHost.SoloBody => soloBody;
        CanonicalTrack? IAttemptStartGateHost.Track => track;
        bool IAttemptStartGateHost.StartGate => flags.StartGate;
        ScoringParams IAttemptStartGateHost.AttemptParams => attemptParams;
        TuningSettings IAttemptStartGateHost.Tuning => host.Tuning;
        PlayerSession? IAttemptStartGateHost.Session => session;
        CanonicalFrame? IAttemptStartGateHost.StartGateDemoFrame => demoInput.StartGateDemoFrame;
        bool IAttemptStartGateHost.StartGateSessionDemo => demoInput.StartGateSessionDemo;
        void IAttemptStartGateHost.EmitStartPoseHeld() => flow.Emit(CommandKind.StartPoseHeld, null);

        // --- IAttemptLiveHost: узкая поверхность фичи и окна для AttemptLiveRun (T111f8af3,
        // правило 9 шаблона выноса): каждый член — одна строка через существующие пересылки фичи ---
        PlayerSession? IAttemptLiveHost.Session => session;
        Options IAttemptLiveHost.Opts => opts;
        CanonicalTrack? IAttemptLiveHost.Track => track;
        bool IAttemptLiveHost.DuoAttemptOn() => DuoAttemptOn();
        void IAttemptLiveHost.UpdateLiveDuo(double t) => host.UpdateLiveDuo(t);
        bool IAttemptLiveHost.CoverageOk(AttemptComparison comparison) => CoverageOk(comparison);
        double IAttemptLiveHost.PoseScore01(double meanDevRad) => host.PoseScore01(meanDevRad);
        double IAttemptLiveHost.ProfileLegM() => Login.ProfileLegM();

        // --- IAttemptHudHost: узкая поверхность фичи и окна для AttemptHudOps (T111f8af3,
        // правило 9 шаблона выноса): каждый член — одна строка через существующие пересылки фичи ---
        UiMode IAttemptHudHost.UiMode => uiMode;
        PlayerSession? IAttemptHudHost.Session => session;
        Options IAttemptHudHost.Opts => opts;
        CanonicalTrack? IAttemptHudHost.Track => track;
        bool IAttemptHudHost.MediaOk => mediaOk;
        double IAttemptHudHost.SpeedFactor => speedFactor;

        // --- IAttemptCommandsHost: узкая поверхность фичи и окна для AttemptFlowCommands (T111f8af4,
        // правило 9 шаблона выноса): каждый член — одна строка через существующие пересылки фичи ---
        void IAttemptCommandsHost.NoteProgram(string step, string reason) => flow.NoteProgram(step, reason);
        bool IAttemptCommandsHost.CarrierHalted { get => carrierState.Halted; set => carrierState.Halted = value; }
        bool IAttemptCommandsHost.StartGate => flags.StartGate;
        bool IAttemptCommandsHost.Paused => flags.Paused;
        int IAttemptCommandsHost.CountdownRemaining { set => state.CountdownRemaining = value; }
        SessionJournal? IAttemptCommandsHost.Journal => journal;
        DispatcherTimer IAttemptCommandsHost.CountdownTimer => countdownTimer;
        void IAttemptCommandsHost.RestartFromZeroCore() => RestartFromZeroCore();
        void IAttemptCommandsHost.SetPauseMenuCore(bool open) => SetPauseMenuCore(open);
        void IAttemptCommandsHost.HideFinalOverlayCore() => HideFinalOverlayCore();
        void IAttemptCommandsHost.ResetStopPoseTrackers() => ResetStopPoseTrackers();
        void IAttemptCommandsHost.ResetStartGateHold() => ResetStartGateHold();
        void IAttemptCommandsHost.ClosePauseCameraScreensCore() => ClosePauseCameraScreensCore();

        // --- IAttemptOpsHost: узкая поверхность держателя для входов попытки (T111f8af5,
        // правило 9 шаблона выноса): только члены четырёх перенесённых тел, которых нет
        // среди поверхностей выше ---
        Stage IAttemptOpsHost.Stage => host.Stage;
        bool IAttemptOpsHost.StartGateWanted() => StartGateWanted();
        void IAttemptOpsHost.StartHeld() => StartHeld();
        void IAttemptOpsHost.Start() => Start();

        // --- обёртки данных игроков для поверхности стоп-позы (T112a6-a): каждый член — одна
        // строка-пересылка внутреннему объекту, LastFrame — по правилу подстановки выше ---

        /// <summary>Обёртка игрока пары для поверхности стоп-позы (T112a6-a): члены пересылаются,
        /// LastFrame — по правилу подстановки.</summary>
        private sealed class StopPoseDuoRun : IAttemptDuoRun
        {
            private readonly IAttemptDuoRun inner;
            private readonly IAttemptDemoInput demoInput;
            public StopPoseDuoRun(IAttemptDuoRun inner, IAttemptDemoInput demoInput) { this.inner = inner; this.demoInput = demoInput; }
            public string Name => inner.Name;
            public AttemptScore? LastScore => inner.LastScore;
            public double CoverageSum => inner.CoverageSum;
            public int CoverageCount => inner.CoverageCount;
            public CanonicalFrame? LastFrame => demoInput.StopPoseDemoFrame ?? inner.LastFrame;
        }

        /// <summary>Обёртка личных данных человека для поверхности стоп-позы (T112a6-a): члены
        /// пересылаются, LastFrame — по правилу подстановки.</summary>
        private sealed class StopPoseBody : IAttemptBody
        {
            private readonly IAttemptBody inner;
            private readonly IAttemptDemoInput demoInput;
            public StopPoseBody(IAttemptBody inner, IAttemptDemoInput demoInput) { this.inner = inner; this.demoInput = demoInput; }
            public HeadingUnwrapper Heading => inner.Heading;
            public BodyCalibration Calibration => inner.Calibration;
            public AttemptScorer? Scorer { get => inner.Scorer; set => inner.Scorer = value; }
            public AttemptScore? LastScore { get => inner.LastScore; set => inner.LastScore = value; }
            public double LastScoredT { get => inner.LastScoredT; set => inner.LastScoredT = value; }
            public bool AttemptOpen { set => inner.AttemptOpen = value; }
            public double CoverageSum { get => inner.CoverageSum; set => inner.CoverageSum = value; }
            public int CoverageCount { get => inner.CoverageCount; set => inner.CoverageCount = value; }
            public CanonicalFrame? LastFrame { get => demoInput.StopPoseDemoFrame ?? inner.LastFrame; set => inner.LastFrame = value; }
        }
    }
}
