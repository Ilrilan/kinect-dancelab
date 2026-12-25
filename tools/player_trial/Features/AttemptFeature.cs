// Features/AttemptFeature.cs — ход танца (запуск, пауза, отсчёт, ожидание позы, поза остановки,
// итоги, экрани паузы) как фича (T111f5b, specs/player/trial-architecture.md, раздел «Фичи»,
// шаблон выноса фичи): состояние и методы области переехали из MainWindow.Play.cs и
// MainWindow.PlayGate.cs слово в слово (принцип 11). Окно и вид общаются с фичей через две
// узкие поверхности: IAttemptView — показ (реализует GameChrome, GameChrome.Attempt.cs),
// IAttemptHost — члены окна вне области (реализует MainWindow явными реализациями).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using DanceLab.View;

namespace PlayerTrial
{

    /// <summary>Фича хода танца: живой ход и HUD, пауза и продолжить, попытка и отсчёт, ожидание
    /// начальной позы, поза остановки, итоги, экрани паузы, следящий кадр и калибровка одного
    /// игрока (specs/player/trial-dance-flow.md; T111f5b). Устройства (журнал, носители,
    /// следящий кадр, пикер, трекеры позы) фича получает напрямую; личное состояние игроков —
    /// через узкие поверхности IAttemptBody/IAttemptDuoRun (T111f5b2: адаптеры окна вместо
    /// вложенных типов окна), остальные члены окна — через IAttemptHost. Контролы вида фиче
    /// не передаются (T111f5e, правило 9 шаблона): весь показ — через IAttemptView.</summary>
    internal sealed class AttemptFeature : IAttemptActions
    {
        private readonly IAttemptHost host;
        private readonly IAttemptView game; // поверхность показа; имя прежнее — тела методов не менялись
        private readonly IAttemptFlow flow; // поверхность хода попытки (T111f3b4+T111f3c1a): Emit ведёт строку таблицы, NoteProgram — программный переход
        private readonly SessionJournal? journal;
        private readonly RestartState restartState; // держатель состояния рестарта, владелец — окно (T111f8ab)
        private readonly CarrierState carrierState; // держатель состояния носителей, владелец — окно (T111f8y)
        private readonly MediaElement media;
        private readonly MediaElement media2;
        private readonly MediaElement speedMedia;
        private readonly FrameFollower follower;
        private readonly PlayerPicker playerPicker;
        private readonly IAttemptBody soloBody;
        private readonly IAttemptDuoRun[] duoPlayers;
        private readonly AttemptStopPoseOps stopPoseOps; // логика позы остановки (T111f8af1): владелец наблюдателя StopPoseWatcher (T111f8c)
        private readonly AttemptStartGateOps startGateOps; // логика ожидания начальной позы (T111f8af2): владелец наблюдателя StartGateWatcher (T111f8h)
        private readonly AttemptLiveRun liveRun; // живой тик и тело игрока (T111f8af3): владелец показа тела UserBodyDisplay (T111f8sl15)
        private readonly AttemptHudOps hudOps; // надписи экрана (T111f8af3): табло отладки и паузы, игровой экран, строка ног
        private readonly AttemptFlowCommands commands; // команды автомата (T111f8af4): явные реализации IAttemptActions — сущность
        private readonly AttemptStageOps stageOps; // входы попытки (T111f8af5): StagePlay, StartAttempt, RestartFromEnd, PauseByStopPose — сущность
        private readonly DispatcherTimer countdownTimer;
        private readonly Func<IRecordCardActions> cardFactory;  // лениво: карточка зовёт ход танца в ответ (правило 9, T111f5b3-2)
        private readonly Func<IMediaActions> mediaFactory;      // лениво: носители зовут ход танца в ответ (правило 9, T111f5b3-2)
        private readonly Func<IHistoryActions> historyFactory;  // лениво: история пишется попыткой (правило 9, T111f5b3-2)
        private readonly Func<ILoginActions> loginFactory;      // лениво: вход (правило 9, T111f5b3-2)
        private readonly Func<IViewsActions> viewsFactory;      // лениво: ракурсы (правило 9, T111f5b3-2)
        private readonly Func<ISceneActions> sceneFactory;      // лениво: сцена (правило 9, T111f5b3-2)

        // --- члены окна вне области, которые перенесённые тела зовут по именам: чтение и запись
        // через поверхность, имена сохранены — перенесённые тела не менялись (как в TutorialFeature) ---
        private bool mediaOk => carrierState.MediaOk;
        private int countdownRemaining { get => state.CountdownRemaining; set => state.CountdownRemaining = value; }
        private bool musicEnded { get => carrierState.MusicEnded; set => carrierState.MusicEnded = value; }
        private bool CoverageOk(TrialComparison comparison) => host.CoverageOk(comparison);

        // --- состояние области (перенесено из MainWindow.cs: строки полей одной области удалены
        // из главного файла окна; поле переезжает, если его пользователи — только файлы этой
        // области и инициализатор не зависит от членов окна) ---
        private readonly PlayState state = new PlayState(); // данные попытки (T111f8t): семь признаков хода с C1c выводятся из шага автомата и данных носителя (AttemptFlags)
        internal GhostLengths ghostLen { get => userDisplay.GhostLen; set => userDisplay.GhostLen = value; } // пропорции призрака; поле переехало в UserBodyDisplay (T111f8sl15): зовут Duo и Card через пересылку

        // --- владельцы флагов хода танца (T111f3-lite): семь признаков с C1c только читаются — они выводятся
        // из шага автомата и данных носителя (AttemptFlags); данные носителя пишут команды IAttemptActions ---
        internal bool Paused => flags.Paused;
        internal bool PreviewMode => flags.PreviewMode;
        internal int CountdownRemaining { get => countdownRemaining; set => countdownRemaining = value; }
        internal bool ResumeCountdown => flags.ResumeCountdown;
        internal bool StopPoseRollback => flags.StopPoseRollback;
        internal bool StartGate => flags.StartGate;
        internal bool FinalShown => flags.FinalShown;
        internal bool PauseMenuOpen => flags.PauseMenuOpen;
        internal double StopPoseStartClock => state.StopPoseStartClock; // чтение окна и регрессий, правило 10

        // --- управление воспроизведением (T111f8w): семь методов плей/пауза, меню паузы,
        // продолжение с откатом и конец носителя — в Attempt/AttemptPlayback.cs; фича — владелец
        // связей (входы с прежними именами, узкая поверхность IPlaybackOwner) ---
        private readonly AttemptPlayback playback;
        private readonly AttemptFlags flags; // читальщик семи признаков хода: шесть — из шага автомата (C1c-1), пауза — из шага и данных носителя (C1c-2)

        // --- отсчёт и рестарт (T111f8x2): старт попытки, полный отсчёт и его тик, рестарт с нуля
        // и выход из ожидания начальной позы — в Attempt/AttemptRestart.cs; фича — владелец
        // связей (входы с прежними именами, узкая поверхность IRestartOwner) ---
        private readonly AttemptRestart restart;
        private readonly VideoFrameStep videoFrame; // шаг кадра видео (T111f8sl15)
        private readonly UserBodyDisplay userDisplay; // сброс и показ тела человека (T111f8sl15)
        private readonly PauseScreensOps pauseScreens; // экраны паузы и ракурсов (T111f8sl15)
        private readonly FinalOverlay finalOverlay; // итоговая вуаль (T111f8sl15)

        /// <summary>Конструктор фичи только запоминает переданное (шаблон выноса, п. 2); контролы
        /// вида не передаются (T111f5e): показ — через IAttemptView.</summary>
        public AttemptFeature(IAttemptHost host,
            IAttemptView game,
            SessionJournal? journal,
            RestartState restartState,
            CarrierState carrierState,
            MediaElement media,
            MediaElement media2,
            MediaElement speedMedia,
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
            IAttemptFlow flow)
        {
            this.host = host;
            this.game = game;
            this.flow = flow ?? throw new ArgumentNullException(nameof(flow));
            this.journal = journal;
            this.restartState = restartState;
            this.carrierState = carrierState;
            this.media = media;
            this.media2 = media2;
            this.speedMedia = speedMedia;
            this.follower = follower;
            this.playerPicker = playerPicker;
            this.soloBody = soloBody;
            this.duoPlayers = duoPlayers;
            this.countdownTimer = countdownTimer;
            this.cardFactory = card;
            this.mediaFactory = mediaActions;
            this.historyFactory = history;
            this.loginFactory = login;
            this.viewsFactory = views;
            this.sceneFactory = scene;
            flags = new AttemptFlags(flow, carrierState); // читальщик признаков хода над поверхностью хода и данным носителя (C1c-1, C1c-2)
            var ownerHost = new AttemptOwnerHost(host, restartState, carrierState, state, soloBody, card, mediaActions, history, views, // держатель поверхностей владельца (T111f8af5); лямбды читают поля фичи в момент вызова
                viaStartGate => RestartFromZeroCore(viaStartGate), fromStep => restart!.Restart(fromStep), // поле присвоится ниже; лямбда читает его в момент вызова
                () => ClosePauseCameraScreensCore(), () => ShowFinalOverlayByMode(), () => HideFinalOverlayCore(),
                open => SetPauseMenuCore(open), () => UpdatePlayButton(), () => StartGateWanted(), () => TogglePlay(),
                () => ResetStopPoseTrackers(), () => ResetStartGateHold());
            var opsHost = new AttemptOpsHost(host, state, flags, carrierState, host.DemoInput, duoPlayers, soloBody, journal, countdownTimer, flow, mediaActions, login, // держатель поверхностей сущностей (T111f8af5)
                () => playback!.PauseFromStopPose(), viaStartGate => RestartFromZeroCore(viaStartGate), open => SetPauseMenuCore(open), // поле присвоится ниже; лямбда читает его в момент вызова
                () => HideFinalOverlayCore(), () => ResetStopPoseTrackers(), () => ResetStartGateHold(),
                () => ClosePauseCameraScreensCore(), () => StartGateWanted(), () => StartHeld(), () => Start());
            stopPoseOps = new AttemptStopPoseOps(stopPoseTrackers, stopPoseParams, opsHost, game); // логика позы остановки (T111f8af1): владелец StopPoseWatcher (T111f8c) — сущность
            startGateOps = new AttemptStartGateOps(CoverageOk, opsHost, game); // логика ожидания начальной позы (T111f8af2): владелец StartGateWatcher (T111f8h) — сущность
            playback = new AttemptPlayback(game, state, flags, carrierState, media, media2, speedMedia, countdownTimer, journal, ownerHost); // управление воспроизведением (T111f8w)
            restart = new AttemptRestart(game, state, flags, carrierState, media, media2, speedMedia, countdownTimer, journal, ownerHost); // отсчёт и рестарт (T111f8x2)
            videoFrame = new VideoFrameStep(game, media, follower, carrierState, () => Views.CurrentCamera); // шаг кадра видео (T111f8sl15)
            userDisplay = new UserBodyDisplay(game, soloBody, state, () => host.Track, () => sceneFactory()); // сброс и показ тела человека (T111f8sl15)
            pauseScreens = new PauseScreensOps(game, viewsFactory, () => host.UiMode, () => host.Stage, carrierState, () => playback.Pause()); // экраны паузы и ракурсов (T111f8sl15)
            finalOverlay = new FinalOverlay(game, soloBody, duoPlayers, state, () => host.UiMode, () => host.DuoAttemptOn(), () => Card.BackToLibrary()); // итоговая вуаль (T111f8sl15)
            liveRun = new AttemptLiveRun(opsHost, game, state, flags, soloBody, userDisplay, playerPicker, sceneFactory); // живой тик и тело игрока (T111f8af3) — сущность
            hudOps = new AttemptHudOps(opsHost, game, state, flags, soloBody, media, sceneFactory); // надписи экрана (T111f8af3) — сущность
            commands = new AttemptFlowCommands(opsHost, game); // команды автомата (T111f8af4) — сущность
            stageOps = new AttemptStageOps(opsHost, flow, state, carrierState, playback, restart, stopPoseOps); // входы попытки (T111f8af5) — сущность
        }

        /// <summary>Поверхности чужих фич: resolving в момент вызова, не в конструкторе,
        /// чтобы ленивые свойства окна не зацикливались (правило 9, T111f5b3-2).</summary>
        private IRecordCardActions Card => cardFactory();
        private IMediaActions Media => mediaFactory();
        private IHistoryActions History => historyFactory();
        private ILoginActions Login => loginFactory();
        private IViewsActions Views => viewsFactory();

        /// <summary>Шаг кадра видео (S21, T12 → T22 → S34): тело — в VideoFrameStep (T111f8sl15);
        /// возвращает итоговый зум, панораму и рамку танцора; видео не готово — зум слайдера,
        /// нули и невалидная рамка.</summary>
        internal (double Zoom, double PanX, double PanY, ScreenBox Box) StepVideoFrame(double t) => videoFrame.Step(t);


        /// <summary>Обёртка тика (поведение не изменилось): шаг следящего кадра без использования результата.</summary>
        internal void UpdateVideoFrame(double t) => _ = StepVideoFrame(t);


        /// <summary>Живой пользователь: ближайший к сенсору, калибровка, канонизация, скоринг,
        /// краска костей с гейтом покрытия, мгновенный процент позы для паузы (S22); при игре
        /// вдвоём тик уходит в UpdateLiveDuo. Тело — в AttemptLiveRun (T111f8af3).</summary>
        internal void UpdateLive(double t) => liveRun.UpdateLive(t);

        /// <summary>Код одного игрока (specs/player/trial-duel.md, раздел 4 «Ход попытки», T107d):
        /// калибровка, пол, канонизация, оценка, накопление покрытия и сравнение для краски.
        /// Тело — в AttemptLiveRun (T111f8af3).</summary>
        internal TrialComparison? StepUserBody(IAttemptBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score = true)
            => liveRun.StepUserBody(body, t, pose, lengths, readyFrame, deviceTimeUs, profileLegM, out userFrame, score);

        /// <summary>Пользователя нет: без призрака и без процента позы в HUD паузы.
        /// Тело — в AttemptLiveRun (T111f8af3).</summary>
        internal void ResetUserDisplay() => liveRun.ResetUserDisplay();

        /// <summary>Смена трекера сбрасывает калибровку ноги и оценку пола (T19): авто-рестарт
        /// сессии триала этот сброс не вызывает. Тело — в AttemptLiveRun (T111f8af3).</summary>
        internal void ResetBodyCalibration() => liveRun.ResetBodyCalibration();

        /// <summary>Табло отладки и паузы (S15, T18, S22). Тело — в AttemptHudOps (T111f8af3).</summary>
        internal void UpdateHud(double t) => hudOps.UpdateHud(t);

        /// <summary>Игровой экран (S53, S54): время трека и оценка теми же числами, что HUD
        /// отладки; только в игровом оформлении. Тело — в AttemptHudOps (T111f8af3).</summary>
        internal void UpdateGameChrome(double t) => hudOps.UpdateGameChrome(t);

        /// <summary>Статус калибровки длин ног в HUD (T18, аудит P1.7). Тело — в AttemptHudOps
        /// (T111f8af3).</summary>
        internal string? LegHudLine(CultureInfo inv, bool seen) => hudOps.LegHudLine(inv, seen);


        /// <summary>Обновить состояние экранов ракурсов паузы (T109le): подсветка, «Второй ›»,
        /// ряды после смены второго ракурса или числа ракурсов при открытом экране.</summary>
        internal void RefreshPauseCameraScreens() => pauseScreens.RefreshPauseCameraScreens();


        /// <summary>Закрыть экраны ракурсов паузы (S148, T109le): возврат в меню паузы,
        /// если оно было открыто; зовут выбор положения, «нет» головой, уход из записи, отказ
        /// носителя и смена оформления. Шаг не пишет (B7c): на ступени Play его пишет автомат
        /// по строке (Cancel, Press PauseScreensClose, выбор ракурса) либо по событию
        /// PauseScreensClosed, когда экраны закрывает само окно; вне ступени Play записи шага нет.</summary>
        internal void ClosePauseCameraScreens() => pauseScreens.ClosePauseCameraScreens();

        /// <summary>Ядро закрытия экранов ракурсов паузы (T111f3c1a): прежнее тело без
        /// перехода; зовут вход и чужие группы (постановка и снятие паузы, рестарт,
        /// старт попытки, конец носителя, уход из записи).</summary>
        private void ClosePauseCameraScreensCore() => pauseScreens.ClosePauseCameraScreensCore();

        /// <summary>Ядро открытия экрана положений (B5): прежние строки входа слово в слово;
        /// зовут совместимый вход и действия по эффекту. Шаг не пишет: его пишет автомат.</summary>

        /// <summary>Действие строки «PauseCameraOpen» на паузе (B5): экран положений открывается
        /// на уже стоящей паузе. Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PauseCameraOpen() => pauseScreens.PauseCameraOpen();

        /// <summary>Действие строки «экран положений» на идущем треке (B5): пауза с меню и экран
        /// положений, тем же порядком, что «◉» (S103, T109le3). Шаг не пишет: его пишет автомат.</summary>
        internal void PauseAndOpenPauseCamera() => pauseScreens.PauseAndOpenPauseCamera();

        /// <summary>Действие строки «PauseCameraClose» (B5): закрыть экраны ракурсов паузы,
        /// возврат в меню паузы. Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PauseCameraClose() => pauseScreens.PauseCameraClose();

        /// <summary>Условия строк «экран положений» (B5): только читают.</summary>
        internal bool GameUi() => pauseScreens.GameUi();

        internal bool CameraScreensOnPlay() => pauseScreens.CameraScreensOnPlay();


        // --- Тонкие методы экранов паузы (T111f3b3, спека trial-play-states.md, «Действия»):
        // шаг уже решён таблицей, никаких проверок состояния — только операция вида. ---

        /// <summary>Действие PauseViewsOpen (S146, S148): экран «Ракурсы эталона» поверх экрана
        /// положений — операция вида OpenPauseViews. С задачи B5 шаг пишет автомат по строке,
        /// метод шага не пишет.</summary>
        internal void OpenPauseViewsScreen() => pauseScreens.OpenPauseViewsScreen();

        /// <summary>Действия PauseViewsClose и Cancel шага PauseViews (S146, T111f3b3):
        /// возврат с «Ракурсов эталона» на экран положений — операция вида. С задачи B5
        /// шаг пишет автомат по строке, метод шага не пишет.</summary>
        internal void ClosePauseViewsToCamera() => pauseScreens.ClosePauseViewsToCamera();

        /// <summary>Действие PauseSecondRowOpen (S146, T111f3b3): ряд второго ракурса —
        /// операция вида OpenPauseSecondRow.</summary>
        internal void OpenPauseSecondRow() => pauseScreens.OpenPauseSecondRow();

        /// <summary>Действие PauseMainRow (S146, T111f3b3): возврат в основной ряд —
        /// операция вида OpenPauseMainRow.</summary>
        internal void OpenPauseMainRow() => pauseScreens.OpenPauseMainRow();

        /// <summary>Действие PauseCameraPage (S146, T110y2, T111f3b3): листание экрана
        /// положений, шаг +1 (PageNext) или −1 (PagePrev) — операция вида.</summary>
        internal void TurnPauseCameraPage(int step) => pauseScreens.TurnPauseCameraPage(step);

        /// <summary>Состояние хода, которое ставят проверки и снимки (T111f3c1b, спека
        /// trial-play-states.md, «Этап T111f3c1»): пишет ровно то, что писали водители снятыми
        /// установщиками IGameChecks, и больше ничего — без носителей, вида и журнала. Признаки хода
        /// выводятся из шага автомата (AttemptFlags, C1c-1): метод ставит данные носителя по шагу
        /// (C1c-2: на шагах, где носитель стоит, — стоит, иначе идёт; в показе данные не меняются) и на
        /// ступени Play остаток отсчёта для шага Countdown, поэтому принимает и шаги, где носитель стоит
        /// (меню паузы, экраны паузы, ожидание позы): их ставят снимки состояний перед прямым открытием
        /// вида. Шаг автомата не пишет: его пишет окно (IGameChecks.StagePlay) тем же единственным
        /// методом записи FlowMachine.Jump (с задачи C2 изменения автомата, specs/player/
        /// trial-architecture-change.md, прямо из окна). Шаги с суффиксом .Stop и прочие имена —
        /// ArgumentException: их ставит только автомат по строке. Тело — в AttemptStageOps (T111f8af5).</summary>
        internal void StagePlay(string step) => stageOps.StagePlay(step);


        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Продолжение идёт одним путём с «Продолжить» меню (S102): пауза,
        /// поставленная позой остановки, — откат на момент начала позы и отсчёт «Приготовиться»
        /// (ResumeFromPause); пауза без позы — с места, без отката и без отсчёта. На финале и
        /// на конце трека прежний путь TogglePlay: Space там рестартует с нуля (T20).
        /// Тело — в AttemptPlayback (T111f8w).</summary>
        internal void PlayOrResume() => playback.PlayOrResume();


        /// <summary>Меню паузы (S103): открыть или закрыть. Открывается на любой паузе трека;
        /// отметка отката задаётся отдельно (только у паузы позой остановки, S102). При открытии
        /// строка подсказки получает свой текст паузы, без «и назад» (S148, T110y1b).
        /// Тело — в AttemptPlayback (T111f8w).</summary>
        internal void SetPauseMenu(bool open) => playback.SetPauseMenu(open);

        /// <summary>Ядро меню паузы (T111f3c1a): прежнее тело без перехода; зовут вход
        /// и чужие группы (продолжение, рестарт, старт попытки, показ, загрузка записи).
        /// Тело — в AttemptPlayback (T111f8w).</summary>
        internal void SetPauseMenuCore(bool open) => playback.SetPauseMenuCore(open);


        /// <summary>
        /// «Продолжить» в меню паузы (S102, S103): с отметкой отката — носитель ставится на момент
        /// начала позы (для видео media.Position; для музыки тем же путём, что перемотка, с
        /// закрытием окна защиты часов, specs/player/trial-sound.md, раздел 4), затем короткий
        /// отсчёт 3 секунды «Приготовиться» и продолжение; отметка снимается. Без отметки —
        /// продолжение с места паузы, как раньше (вход TogglePlay, переход внутри него).
        /// Шаг не пишет (B7d): охраны и действие по эффекту.
        /// Тело — в AttemptPlayback (T111f8w).
        /// </summary>
        internal void ResumeFromPause() => playback.ResumeFromPause();


        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Шаг не пишет (B7d): охраны и ядра действий по эффекту.
        /// Тело — в AttemptPlayback (T111f8w).</summary>
        internal void TogglePlay(bool fromStopPose = false) => playback.TogglePlay(fromStopPose);


        /// <summary>Действие по эффекту строки «Pause» (B1); тело в AttemptPlayback.</summary>
        internal void Pause() => playback.Pause();

        /// <summary>Действие по эффекту строки «Resume» (B1); тело в AttemptPlayback.</summary>
        internal void Resume() => playback.Resume();

        /// <summary>Действие по эффекту строки «ResumeTail» (B1); тело в AttemptPlayback.</summary>
        internal void ResumeTail() => playback.ResumeTail();

        /// <summary>Действие по эффекту строки «ResumeWithRollback» (B1); тело в AttemptPlayback.</summary>
        internal void ResumeWithRollback() => playback.ResumeWithRollback();

        /// <summary>Действие по эффекту строки «RestartFromEnd» (B1): продолжение с конца файла —
        /// подготовка продолжения и пуск с нуля действием Restart задачи B2; fromStep — прежний шаг
        /// строки для диагностики рестарта (C1c-2). Тело — в AttemptStageOps (T111f8af5).</summary>
        internal void RestartFromEnd(string fromStep = "") => stageOps.RestartFromEnd(fromStep);

        /// <summary>Действие по эффекту строки «PrepareEnd» (B1); тело в AttemptPlayback.</summary>
        internal void PrepareEnd() => playback.PrepareEnd();

        /// <summary>Действие по эффекту строки «PrepareEndTail» (B1); тело в AttemptPlayback.</summary>
        internal void PrepareEndTail() => playback.PrepareEndTail();

        /// <summary>Действие по эффекту строки «PrepareEndRestart» (B1); тело в AttemptPlayback; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void PrepareEndRestart(string fromStep = "") => playback.PrepareEndRestart(fromStep);

        /// <summary>Действие по эффекту строки «PrepareEndHalted» (B1); тело в AttemptPlayback.</summary>
        internal void PrepareEndHalted() => playback.PrepareEndHalted();

        /// <summary>Действие по эффекту строки «PauseByStopPose» (B3): отметка отката и диагностика
        /// позы остановки, пауза с меню; показа здесь нет — его на шаге Preview ведёт действие
        /// PreviewEndByPose (B4); причину «поза остановки танца» ставит координатор (C1b).
        /// Тело — в AttemptStageOps (T111f8af5).</summary>
        internal void PauseByStopPose(int playerIndex) => stageOps.PauseByStopPose(playerIndex);


        /// <summary>Текст кнопки плей/пауза всегда синхронен состоянию (кнопка и Space меняют одно и то же).
        /// Тело — в AttemptPlayback (T111f8w).</summary>
        internal void UpdatePlayButton() => playback.UpdatePlayButton();


        /// <summary>
        /// Конец носителя (specs/player/trial-sound.md, раздел 3, T91): пауза и итоговый экран одним
        /// путём для конца видео (MediaEnded) и конца движения у музыки (тик окна). Пауза ставится
        /// явно: у музыки тик ловит конец движения раньше естественного конца файла; постановка на
        /// паузу законченного носителя (музыка короче движения, S4) ошибкой не является. У музыки,
        /// дошедшей до конца движения после конца файла, часы трека останавливаются вместе с носителем.
        /// Тело — в AttemptPlayback (T111f8w).
        /// </summary>
        internal void FinishPlayback() => playback.FinishPlayback();
        internal void AttemptFinish() => playback.AttemptFinish(); // действие по эффекту (B4)
        internal void PreviewEndByCarrier() => playback.PreviewEndByCarrier(); // действие по эффекту (B4)



        /// <summary>Попытка по программе (S14, S66): «Старт» карточки записи, «Сразу танцевать»,
        /// «Танцевать» после показа; пауза видео и обратный отсчёт 3-5 с поверх сцены, по нулю
        /// рестарт с нуля. Тела — те же, что у действий строк Start (B2): StartHeld или Start по
        /// условию начала (S104). Шаг пишется до тела (B7a, C1c-2): программный переход в шаг ядра
        /// рестарта — WaitStartPose или Countdown — стоит первым оператором, тело читает уже новый шаг.
        /// Тело — в AttemptStageOps (T111f8af5).</summary>
        internal void StartAttempt() => stageOps.StartAttempt();

        /// <summary>Действие по эффекту строки «Start» ступени Play (B2); тело в AttemptRestart.</summary>
        internal void Start() => restart.Start();

        /// <summary>Действие по эффекту строки «StartHeld» ступени Play (B2); тело в AttemptRestart;
        /// fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void StartHeld(string fromStep = "") => restart.StartHeld(fromStep);



        internal void PreviewCountdownEnd() => restart.PreviewCountdownEnd(); // действие по эффекту (B4)

        /// <summary>Действие по эффекту строки «CountdownTickStep» (B2); тело в AttemptRestart.</summary>
        internal void CountdownTickStep() => restart.CountdownTickStep();

        /// <summary>Действие по эффекту строки «CountdownEnd» (B2); тело в AttemptRestart; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void CountdownEnd(string fromStep = "") => restart.CountdownEnd(fromStep);


        /// <summary>
        /// Финальный экран (T20, аудит P1.9): с оценкой — «Трек пройден», итоговый процент (Total01,
        /// крупно), грубые ошибки, среднее покрытие за трек (TrialScore.Coverage — последний кадр,
        /// поэтому среднее копится по оценённым кадрам) и длительность (ClockSeconds на момент
        /// MediaEnded). Без оценки (lastScore null: --no-sensor, сенсор не видел танцора) — карточка
        /// «Трек закончен» с подсказкой, что делать дальше (S28): в игре «Подключите сенсор, чтобы
        /// получить оценку» и пояснение про «Старт» и «К трекам» (specs/player/trial-labels.md,
        /// раздел 5), в отладке тексты прежние. Шаг не пишет (B7c): на ступени Play в Final автомат
        /// ведёт по концу носителя (AttemptFinish); драйверы проверок и снимки зовут метод напрямую
        /// и ставят шаг через IGameChecks.StagePlay(Final).
        /// </summary>
        internal void ShowFinalOverlay() => finalOverlay.ShowFinalOverlayByMode();

        /// <summary>Ядро показа итога по режиму игры (T111f3c1a): вдвоём — две колонки
        /// (trial-duel, T107d), иначе — одиночная карточка; перехода не пишет — зовут вход
        /// и чужая группа (конец носителя).</summary>
        private void ShowFinalOverlayByMode() => finalOverlay.ShowFinalOverlayByMode();






        /// <summary>«К трекам» итоговой карточки (S151, T110y4): тот же путь в библиотеку, что
        /// у «К трекам» финала (S66, T70); голосом «к трекам» зовёт его же. Своего перехода
        /// не пишет (T111f3c1a): ядро прятанья — чужая группа, шаг решит следующий вход.</summary>
        internal void FinalToTracks() => finalOverlay.FinalToTracks();


        /// <summary>Прятать финальный экран: повтор («Старт», R, Space на конце) и «К трекам»;
        /// смена ракурса оверлей сознательно не прячет (T20, решение ПМ). Шаг не пишет (B7c):
        /// на ступени Play в нужный шаг ведёт автомат по строке (Restart, Start, Retry, ToTracks);
        /// драйверы проверок ставят шаг после вызова через IGameChecks.StagePlay.</summary>
        internal void HideFinalOverlay() => finalOverlay.HideFinalOverlayCore();

        /// <summary>Ядро прятанья финального экрана (T111f3c1a): прежнее тело без перехода;
        /// зовут вход и чужие группы (рестарт, старт попытки, «К трекам», показ).</summary>
        private void HideFinalOverlayCore() => finalOverlay.HideFinalOverlayCore();


        /// <summary>«Сначала» (значок ⟳, клавиша R, кнопка меню паузы, голос «сначала»). Через
        /// ожидание начальной позы (S104): вызовы пользователя идут с <paramref name="viaStartGate"/>
        /// = true — при сенсорной сессии трек остаётся стоять на нуле, идёт ожидание позы
        /// track.Sample(0), отсчёт попытки начнётся после него; без сенсора ожидания нет, поведение
        /// прежнее (S105). Вход для экранов до игры, загрузки записи и регрессий: шаг не пишет (B7d-2),
        /// на ступени Play рестарт ведёт автомат по строке.
        /// Тело — в AttemptRestart (T111f8x2).</summary>
        internal void RestartFromZero(bool viaStartGate = false) => restart.RestartFromZero(viaStartGate);

        /// <summary>Действие по эффекту строки «Restart» ступени Play (B2); тело в AttemptRestart; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void Restart(string fromStep = "") => restart.Restart(fromStep);

        /// <summary>Действие по эффекту строки «RestartHeld» ступени Play (B2); тело в AttemptRestart; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void RestartHeld(string fromStep = "") => restart.RestartHeld(fromStep);

        /// <summary>Действие по эффекту строки «RestartCountdown» ступени Play (B2); тело в AttemptRestart; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void RestartCountdown(string fromStep = "") => restart.RestartCountdown(fromStep);

        /// <summary>Обёртка ядра рестарта по прежним условиям (B2, B7d-2): без шага и без возврата
        /// имени шага; зовут явная реализация IPlaybackOwner (TogglePlay на конце трека) и
        /// IAttemptActions.BeginPreview; на ступени Play шаг ведёт автомат по строке.
        /// Тело — в AttemptRestart (T111f8x2).</summary>
        private void RestartFromZeroCore(bool viaStartGate = false) => restart.RestartFromZeroCore(viaStartGate);

        /// <summary>
        /// Тик позы остановки фичи (S101, S107): собирает кадры игроков в буфер наблюдателя
        /// StopPoseWatcher (тот же экземпляр от тика к тику, T111f8c, T111f8ad) —
        /// тем же каноническим кадром, что идёт в оценку (IAttemptBody.LastFrame из StepUserBody).
        /// По результату тика: вне идущего трека (не пауза, не отсчёт, не итоговая карточка) и на
        /// отрезках эталона — сброс трекеров, при срабатывании — событие StopPoseFired в автомат (B3), иначе —
        /// показ индикатора (S107, T110p): плашка с числом секунд до паузы ведёт видом
        /// (IAttemptView.SetStopPoseHold). Тело — в AttemptStopPoseOps (T111f8af1).
        /// </summary>
        internal void UpdateStopPoseTick(double t) => stopPoseOps.UpdateStopPoseTick(t);


        /// <summary>Действие строки «PreviewEndByPose» (B4): поза остановки останавливает показ
        /// (S106, T109o2): конец показа без итога; причину «поза остановки танца» ставит
        /// координатор (C1b). Шаг не пишет: его пишет автомат по строке.
        /// Тело — в AttemptStopPoseOps (T111f8af1).</summary>
        internal void PreviewEndByPose() => stopPoseOps.PreviewEndByPose();



        /// <summary>Сброс всех трекеров позы остановки: удержание и срабатывание начинаются заново.
        /// Индикатор позы прячется тем же сбросом: пауза, отсчёт, итоговая карточка, ожидание
        /// начальной позы, показ, срабатывание и загрузка записи зовут этот сброс (S107, T110p).
        /// Тело — в AttemptStopPoseOps (T111f8af1).</summary>
        internal void ResetStopPoseTrackers() => stopPoseOps.ResetStopPoseTrackers();


        /// <summary>Интервалы эталона, где позу остановки держит сам танцор записи: считаются при
        /// загрузке записи и при смене скорости (контракт «Замер по каталогу»); порог удержания
        /// масштабируется скоростью внутри Find. Владелец интервалов — StopPoseWatcher (T111f8c).
        /// Тело — в AttemptStopPoseOps (T111f8af1).</summary>
        internal void RecomputeStopPoseIntervals() => stopPoseOps.RecomputeStopPoseIntervals();


        /// <summary>Часы трека внутри эталонного интервала позы: распознавание на отрезке не работает.
        /// Тело — в AttemptStopPoseOps (T111f8af1).</summary>
        internal bool InReferenceStopPose(double t) => stopPoseOps.InReferenceStopPose(t);


        /// <summary>Ожидание начальной позы включается, когда есть сенсорная сессия; синтетический
        /// кадр StartGateDemoFrame — суррогат сенсора для регрессии и снимков (как
        /// StopPoseDemoFrame), StartGateSessionDemo — суррогат сессии без человека в кадре
        /// (регрессия ui: ожидание открыто, подсказка «Войдите в кадр целиком», T109zg).
        /// Тело — в AttemptStartGateOps (T111f8af2).</summary>
        internal bool StartGateWanted() => startGateOps.StartGateWanted();

        /// <summary>Условие строки «CountdownRunning» спеки изменения (этап B, задача B2):
        /// таймер отсчёта попытки идёт; только читает.</summary>
        internal bool CountdownRunning() => countdownTimer.IsEnabled;

        /// <summary>Условие строки «CountdownNotLastTick» спеки изменения (этап B, задача B2):
        /// после тика отсчёт ещё не нулевой (остаток больше 1); только читает.</summary>
        internal bool CountdownNotLastTick() => countdownRemaining > 1;

        /// <summary>Условие строки «CarrierOpen» (B1): носитель открыт; только читает.</summary>
        internal bool CarrierOpen() => mediaOk;

        /// <summary>Условие строки «CarrierClosed» (B1): носитель не открыт; только читает.</summary>
        internal bool CarrierClosed() => !mediaOk;

        /// <summary>Условие строки «CarrierAtEnd» (B1): носитель на конце файла (T23); только читает.</summary>
        internal bool CarrierAtEnd() => MediaQuirks.IsAtEnd(media.Position, media.NaturalDuration);

        /// <summary>Условие строки «MusicEnded» (B1): музыка кончилась, идёт хвост (S4, T98c); только читает.</summary>
        internal bool MusicEnded() => musicEnded;

        /// <summary>Условие строки «CarrierMoving» (B1): носитель идёт, не на паузе; только читает.</summary>
        internal bool CarrierMoving() => !flags.Paused;


        /// <summary>Удержание «встал» начинается заново у каждого игрока.
        /// Тело — в AttemptStartGateOps (T111f8af2).</summary>
        internal void ResetStartGateHold() => startGateOps.ResetStartGateHold();


        /// <summary>
        /// Тик ожидания начальной позы (S104-S105): сравнение кадров игроков с позой
        /// track.Sample(0), непрерывное удержание каждого игрока и строки подсказки ведёт
        /// StartGateWatcher (T111f8h) — результат тика значением; без сенсора кадр игрока —
        /// синтетический startGateDemoFrame. Здесь — решения о ходе танца: надпись и подсказка
        /// живут, пока идёт ожидание; полосу удержания ведёт SetStartGateProgress (доля —
        /// время, которое условие держится, к времени удержания из настроек, правило
        /// удержаний, T110v, specs/player/trial-settings.md, T110ae2); когда условие
        /// удержано у каждого игрока, ожидание закрывается и идёт обычный отсчёт попытки
        /// (по его конце RestartFromZero пускает трек с нуля). Экран ожидания рисует
        /// GameChrome (надпись, подсказка, полоса), целей жеста он не создаёт.
        /// Тело — в AttemptStartGateOps (T111f8af2).
        /// </summary>
        internal void UpdateStartGateTick() => startGateOps.UpdateStartGateTick();


        /// <summary>Выход из ожидания начальной позы и полный отсчёт попытки — действие
        /// CountdownRestart строки WaitStartPose | StartPoseHeld (S104, T111f3b4): тело —
        /// прежние строки места удержания слово в слово, в прежнем порядке; зовёт регистрация
        /// действия в окне и двойник поверхности в проверках, внутри фичи вызовов нет.
        /// Шаг не пишет: цель Countdown ставит автомат по строке (B2).
        /// Тело — в AttemptRestart (T111f8x2).</summary>
        internal void CountdownRestart() => restart.CountdownRestart();

        // --- IAttemptActions: команды хода танца чужим фичам и окну (T111f3-lite). С T111f8af4
        // тела команд — в сущности AttemptFlowCommands, явные реализации — однострочные переходники;
        // носители (media.Pause() и другие) остаются у зовущих на своих местах. С C1c-2 команды
        // пишут данные носителя «стоит или идёт» (CarrierState.Halted): признак паузы хода из шага
        // автомата и этих данных выводит AttemptFlags ---
        bool IAttemptActions.CarrierHalted => carrierState.Halted;
        void IAttemptActions.Hold() => carrierState.Halted = true;
        void IAttemptActions.ResetForNewRecord() => commands.ResetForNewRecord();

        void IAttemptActions.LeaveToPreGame() => commands.LeaveToPreGame();

        void IAttemptActions.BeginPreview() => commands.BeginPreview();

        void IAttemptActions.PreviewEnded() => commands.PreviewEnded();

        void IAttemptActions.ResumeOrHold(bool resume) => commands.ResumeOrHold(resume);

        bool IAttemptActions.HoldAtZero(bool previewScreenOpen) => commands.HoldAtZero(previewScreenOpen);

        bool IAttemptActions.ApplyStepToCarrier() => commands.ApplyStepToCarrier();

        // --- Дополнение поверхности (T111f5b3-2): методы, которые чужие фичи зовут у хода
        // танца через проходные члены своих хостов. ---
        void IAttemptActions.UpdatePlayButton() => UpdatePlayButton();

        void IAttemptActions.StartAttempt() => StartAttempt();

        void IAttemptActions.HideFinalOverlay() => HideFinalOverlay();

        void IAttemptActions.RecomputeStopPoseIntervals() => RecomputeStopPoseIntervals();

        // --- Интервалы эталона позы остановки: владелец — наблюдатель StopPoseWatcher (T111f8c)
        // в сущности AttemptStopPoseOps (T111f8af1). Зовёт окно — пересылка для регрессий
        // (Regression/UiRegression.cs, Regression/DuoRegression.cs). ---
        internal IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals => stopPoseOps.StopPoseIntervals;

        internal void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) => stopPoseOps.SetStopPoseIntervals(intervals);

        IReadOnlyList<(double FromSec, double ToSec)> IAttemptActions.StopPoseIntervals => stopPoseOps.StopPoseIntervals;

        void IAttemptActions.SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) => stopPoseOps.SetStopPoseIntervals(intervals);

        void IAttemptActions.RestartFromZero() => RestartFromZero();

        void IAttemptActions.ClosePauseCameraScreens() => ClosePauseCameraScreens();

        void IAttemptActions.ResetBodyCalibration() => ResetBodyCalibration();
    }
}
