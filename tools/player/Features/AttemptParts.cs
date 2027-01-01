// Features/AttemptParts.cs — корень композиции фичи попытки: строит флаги хода, два держателя
// поверхностей (AttemptOwnerHost, AttemptOpsHost) и тринадцать сущностей хода танца как тип
// (T111f8af6, specs/player/architecture.md, правило о выделенных сущностях): строки
// сборки переехали из конструктора Features/AttemptFeature.cs слово в слово (принцип 11).
// Фича создаёт AttemptParts одной строкой и остаётся фасадом: переходники с прежними именами
// читают сущности свойствами AttemptParts. Методы самой фичи, которые держатели прежде
// получали лямбдами со ссылками на закрытые методы фичи, приходят узкой поверхностью
// IAttemptCoreActions: держатели зовут core.X — одна лямбда на член, тело переходника одно.
using System;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>Ядро хода танца (T111f8af6): методы фичи попытки, которые держатели поверхностей
    /// (AttemptOwnerHost, AttemptOpsHost) прежде получали лямбдами со ссылками на закрытые методы
    /// фичи. Фича реализует интерфейс явными реализациями — по одной строке на член; закрытые
    /// методы фичи остаются закрытыми.</summary>
    internal interface IAttemptCoreActions
    {
        /// <summary>Ядро рестарта с нуля (T111f8x2).</summary>
        void RestartFromZeroCore(bool viaStartGate);
        /// <summary>Ядро закрытия экранов ракурсов паузы (T111f3c1a).</summary>
        void ClosePauseCameraScreensCore();
        /// <summary>Ядро показа итога по режиму игры (T111f3c1a).</summary>
        void ShowFinalOverlayByMode();
        /// <summary>Ядро прятанья финального экрана (T111f3c1a).</summary>
        void HideFinalOverlayCore();
        /// <summary>Ядро меню паузы (T111f3c1a).</summary>
        void SetPauseMenuCore(bool open);
        /// <summary>Текст кнопки плей/пауза всегда синхронен состоянию (T111f8w).</summary>
        void UpdatePlayButton();
        /// <summary>Условие включения ожидания начальной позы (T111f8af2).</summary>
        bool StartGateWanted();
        /// <summary>Вход плей/пауза (B7d): пауза снята шагом, идёт тело.</summary>
        void TogglePlay();
        /// <summary>Сброс трекеров позы остановки (T111f8af1).</summary>
        void ResetStopPoseTrackers();
        /// <summary>Сброс удержания стартовой позы (T111f8af2).</summary>
        void ResetStartGateHold();
        /// <summary>Действие строки «StartHeld» ступени Play (B2).</summary>
        void StartHeld();
        /// <summary>Действие строки «Start» ступени Play (B2).</summary>
        void Start();
    }

    /// <summary>Корень композиции фичи попытки (T111f8af6): строит в конструкторе флаги хода,
    /// два держателя поверхностей и тринадцать сущностей хода танца — AttemptFlags,
    /// AttemptStopPoseOps, AttemptStartGateOps, AttemptPlayback, AttemptRestart, VideoFrameStep,
    /// UserBodyDisplay, PauseScreensOps, FinalOverlay, AttemptLiveRun, AttemptHudOps,
    /// AttemptFlowCommands, AttemptStageOps — и держит их свойствами только для чтения.
    /// Строки сборки — прежние строки конструктора AttemptFeature слово в слово; лямбды, звавшие
    /// методы фичи, зовут core (IAttemptCoreActions); лямбды, читавшие поверхности фичи
    /// (Card, Views), разрешают переданные фабрики в момент вызова. Поведение не меняется.</summary>
    internal sealed class AttemptParts
    {
        private readonly PlayState state = new PlayState(); // данные попытки (T111f8t): семь признаков хода с C1c выводятся из шага автомата и данных носителя (AttemptFlags)
        private readonly IAttemptFlow flow; // поверхность хода попытки (T111f3b4+T111f3c1a): Emit ведёт строку таблицы, NoteProgram — программный переход
        private readonly AttemptFlags flags; // читальщик семи признаков хода: шесть — из шага автомата (C1c-1), пауза — из шага и данных носителя (C1c-2)
        private readonly AttemptStopPoseOps stopPoseOps; // логика позы остановки (T111f8af1): владелец наблюдателя StopPoseWatcher (T111f8c)
        private readonly AttemptStartGateOps startGateOps; // логика ожидания начальной позы (T111f8af2): владелец наблюдателя StartGateWatcher (T111f8h)
        private readonly AttemptPlayback playback; // управление воспроизведением (T111f8w)
        private readonly AttemptRestart restart; // отсчёт и рестарт (T111f8x2)
        private readonly VideoFrameStep videoFrame; // шаг кадра видео (T111f8sl15)
        private readonly UserBodyDisplay userDisplay; // сброс и показ тела человека (T111f8sl15)
        private readonly PauseScreensOps pauseScreens; // экраны паузы и ракурсов (T111f8sl15)
        private readonly FinalOverlay finalOverlay; // итоговая вуаль (T111f8sl15)
        private readonly AttemptLiveRun liveRun; // живой тик и тело игрока (T111f8af3): владелец показа тела UserBodyDisplay (T111f8sl15)
        private readonly AttemptHudOps hudOps; // надписи экрана (T111f8af3): табло отладки и паузы, игровой экран, строка ног
        private readonly AttemptFlowCommands commands; // команды автомата (T111f8af4): явные реализации IAttemptActions — сущность
        private readonly AttemptStageOps stageOps; // входы попытки (T111f8af5): StagePlay, StartAttempt, RestartFromEnd, PauseByStopPose — сущность
        private readonly AttemptOwnerHost ownerHost; // держатель поверхностей владельца (T111f8af5): состояние попытки (T112a4-a)

        /// <summary>Данные попытки и сущности хода танца: фича читает их свойствами (T111f8af6).</summary>
        internal PlayState State => state;
        internal AttemptFlags Flags => flags;
        internal AttemptStopPoseOps StopPoseOps => stopPoseOps;
        internal AttemptStartGateOps StartGateOps => startGateOps;
        internal AttemptPlayback Playback => playback;
        internal AttemptRestart Restart => restart;
        internal VideoFrameStep VideoFrame => videoFrame;
        internal UserBodyDisplay UserDisplay => userDisplay;
        internal PauseScreensOps PauseScreens => pauseScreens;
        internal FinalOverlay FinalOverlay => finalOverlay;
        internal AttemptLiveRun LiveRun => liveRun;
        internal AttemptHudOps HudOps => hudOps;
        internal AttemptFlowCommands Commands => commands;
        internal AttemptStageOps StageOps => stageOps;
        internal AttemptOwnerHost Owner => ownerHost;

        /// <summary>Конструктор строит граф объектов — прежние строки конструктора AttemptFeature
        /// слово в слово (T111f8af6); принимает те же объекты, что фича, плюс core.</summary>
        public AttemptParts(IAttemptHost host,
            IAttemptView game,
            SessionJournal? journal,
            RestartState restartState,
            CarrierState carrierState,
            ICarrierView media,
            ICarrierView media2,
            ICarrierView speedMedia,
            FrameFollower follower,
            PlayerPicker playerPicker,
            IAttemptBody soloBody,
            IAttemptDuoRun[] duoPlayers,
            StopPoseTracker[] stopPoseTrackers,
            StopPoseParams stopPoseParams,
            DispatcherTimer countdownTimer,
            Func<IRecordCardActions> card,
            Func<IMediaActions> mediaActions,
            Func<IHistoryActions> history,
            Func<ILoginActions> login,
            Func<IViewsActions> views,
            Func<ISceneActions> scene,
            IAttemptFlow flow,
            IAttemptCoreActions core, IClock? clock = null)
        {
            this.flow = flow ?? throw new ArgumentNullException(nameof(flow));
            flags = new AttemptFlags(flow, carrierState); // читальщик признаков хода над поверхностью хода и данным носителя (C1c-1, C1c-2)
            ownerHost = new AttemptOwnerHost(host, restartState, carrierState, state, soloBody, mediaActions, views, // держатель поверхностей владельца (T111f8af5); лямбды зовут ядро фичи core в момент вызова
                viaStartGate => core.RestartFromZeroCore(viaStartGate), fromStep => restart!.Restart(fromStep), // поле присвоится ниже; лямбда читает его в момент вызова
                () => core.ClosePauseCameraScreensCore(), () => core.ShowFinalOverlayByMode(), () => core.HideFinalOverlayCore(),
                open => core.SetPauseMenuCore(open), () => core.UpdatePlayButton(), () => core.StartGateWanted(),
                () => core.ResetStopPoseTrackers(), () => core.ResetStartGateHold());
            var opsHost = new AttemptOpsHost(host, state, flags, carrierState, host.DemoInput, duoPlayers, soloBody, journal, countdownTimer, flow, mediaActions, login, // держатель поверхностей сущностей (T111f8af5)
                () => playback!.PauseFromStopPose(), viaStartGate => core.RestartFromZeroCore(viaStartGate), open => core.SetPauseMenuCore(open), // поле присвоится ниже; лямбда читает его в момент вызова
                () => core.HideFinalOverlayCore(), () => core.ResetStopPoseTrackers(), () => core.ResetStartGateHold(),
                () => core.ClosePauseCameraScreensCore(), () => core.StartGateWanted(), () => core.StartHeld(), () => core.Start());
            stopPoseOps = new AttemptStopPoseOps(stopPoseTrackers, stopPoseParams, opsHost, game); // логика позы остановки (T111f8af1): владелец StopPoseWatcher (T111f8c) — сущность
            startGateOps = new AttemptStartGateOps(comparison => host.CoverageOk(comparison), opsHost, game); // логика ожидания начальной позы (T111f8af2): CoverageOk фичи — тот же host.CoverageOk — сущность
            playback = new AttemptPlayback(game, game, game, state, flags, carrierState, media, media2, speedMedia, countdownTimer, journal, ownerHost, history); // управление воспроизведением (T111f8w): историю пишет IHistoryActions (T112s-b11)
            restart = new AttemptRestart(game, game, state, flags, carrierState, media, media2, speedMedia, countdownTimer, journal, ownerHost, history, card); // отсчёт и рестарт (T111f8x2): история и статус карточки — напрямую (T112s-b11)
            videoFrame = new VideoFrameStep(game, media, follower, carrierState, () => views().CurrentCamera, () => views().ZoomValue); // шаг кадра видео (T111f8sl15): Views фичи — resolving в момент вызова
            userDisplay = new UserBodyDisplay(game, soloBody, state, () => host.Track, () => scene()); // сброс и показ тела человека (T111f8sl15)
            pauseScreens = new PauseScreensOps(game, views, () => host.UiMode, () => host.Stage, carrierState, () => playback.Pause()); // экраны паузы и ракурсов (T111f8sl15); лямбда читает поле playback в момент вызова
            finalOverlay = new FinalOverlay(game, soloBody, duoPlayers, state, () => host.UiMode, () => host.DuoAttemptOn(), () => card().BackToLibrary()); // итоговая вуаль (T111f8sl15): Card фичи — resolving в момент вызова
            liveRun = new AttemptLiveRun(opsHost, game, state, flags, soloBody, userDisplay, playerPicker, scene); // живой тик и тело игрока (T111f8af3) — сущность
            hudOps = new AttemptHudOps(opsHost, game, state, flags, soloBody, media, scene); // надписи экрана (T111f8af3) — сущность
            var opsClock = clock ?? SystemClock.Instance; // часы окна идут всем сущностям попытки (T112s-a9)
            stopPoseOps.Clock = opsClock;
            startGateOps.Clock = opsClock;
            restart.Clock = opsClock; // у рестарта свои часы, полученные от окна (T112s-a9)
            liveRun.Clock = opsClock;
            hudOps.Clock = opsClock;
            commands = new AttemptFlowCommands(opsHost, game); // команды автомата (T111f8af4) — сущность
            stageOps = new AttemptStageOps(opsHost, flow, state, carrierState, playback, restart, stopPoseOps); // входы попытки (T111f8af5) — сущность
        }
    }
}
