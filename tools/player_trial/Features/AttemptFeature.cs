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
    internal sealed class AttemptFeature : IAttemptActions, IPlaybackOwner, IRestartOwner
    {
        private readonly IAttemptHost host;
        private readonly IAttemptView game; // поверхность показа; имя прежнее — тела методов не менялись
        private readonly IAttemptFlow flow; // поверхность хода попытки (T111f3b4+T111f3c1a): Emit ведёт строку таблицы, StepTo пишет шаг автомата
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
        private readonly StopPoseTracker[] stopPoseTrackers;
        private readonly StopPoseParams stopPoseParams;
        private readonly StopPoseWatcher stopPose;  // сущность «поза остановки» (T111f8c): тики, интервалы, лидер
        private readonly CanonicalFrame?[] stopPoseFrames; // переиспользуемый массив кадров тика: без выделения памяти на тик
        private readonly StartGateWatcher startGateWatcher; // сущность «ожидание начальной позы» (T111f8h): удержание, подсказки, время удержания
        private readonly CanonicalFrame?[] startGateFrames; // переиспользуемый массив кадров тика: без выделения памяти на тик
        private readonly string?[] startGateNames; // переиспользуемый массив имён тика: без выделения памяти на тик
        private readonly DispatcherTimer countdownTimer;
        private readonly Func<IRecordCardActions> cardFactory;  // лениво: карточка зовёт ход танца в ответ (правило 9, T111f5b3-2)
        private readonly Func<IMediaActions> mediaFactory;      // лениво: носители зовут ход танца в ответ (правило 9, T111f5b3-2)
        private readonly Func<IHistoryActions> historyFactory;  // лениво: история пишется попыткой (правило 9, T111f5b3-2)
        private readonly Func<ILoginActions> loginFactory;      // лениво: вход (правило 9, T111f5b3-2)
        private readonly Func<IViewsActions> viewsFactory;      // лениво: ракурсы (правило 9, T111f5b3-2)
        private readonly Func<ISceneActions> sceneFactory;      // лениво: сцена (правило 9, T111f5b3-2)

        // --- члены окна вне области, которые перенесённые тела зовут по именам: чтение и запись
        // через поверхность, имена сохранены — перенесённые тела не менялись (как в TutorialFeature) ---
        private UiMode uiMode => host.UiMode;
        private Stage stage => host.Stage;
        private PlayerSession? session => host.Session;
        private Options opts => host.Opts;
        private TuningSettings tuning => host.Tuning;
        private CanonicalTrack? track => host.Track;
        private bool paused { get => state.Paused; set => state.Paused = value; } // флаги хода танца с T111f3-lite живут здесь (владелец — эта фича), не в окне
        private bool previewMode { get => state.PreviewMode; set => state.PreviewMode = value; }
        private bool resumeCountdown { get => state.ResumeCountdown; set => state.ResumeCountdown = value; }
        private bool stopPoseRollback { get => state.StopPoseRollback; set => state.StopPoseRollback = value; }
        private bool startGate { get => state.StartGate; set => state.StartGate = value; }
        private bool mediaOk => carrierState.MediaOk;
        private bool media2Ok => carrierState.Media2Ok;
        private bool videoOk => carrierState.VideoOk;
        private int countdownRemaining { get => state.CountdownRemaining; set => state.CountdownRemaining = value; }
        private bool finalShown { get => state.FinalShown; set => state.FinalShown = value; }
        private bool pauseMenuOpen { get => state.PauseMenuOpen; set => state.PauseMenuOpen = value; }
        private bool musicEnded { get => carrierState.MusicEnded; set => carrierState.MusicEnded = value; }
        private double speedFactor => carrierState.SpeedFactor;
        private int mediaGeneration { get => carrierState.MediaGeneration; set => carrierState.MediaGeneration = value; }
        private string? currentMusicFile => carrierState.CurrentMusicFile;
        private string? speedSoundFile => carrierState.SpeedSoundFile;
        private bool speedSoundOpened { get => carrierState.SpeedSoundOpened; set => carrierState.SpeedSoundOpened = value; }
        private double speedSoundStep => carrierState.SpeedSoundStep;
        private DateTime speedSoundAppliedUtc { set => carrierState.SpeedSoundAppliedUtc = value; }
        private string? speedSoundPendingSource { set => carrierState.SpeedSoundPendingSource = value; }
        private IAttemptClock musicTailClock => host.MusicTailClock;
        private IAttemptClock fallbackClock => host.FallbackClock;
        private int countdownIndex => host.CountdownIndex;
        private string? currentCamera => Views.CurrentCamera;
        private int viewCount => Views.ViewCount;
        private string secondViewCamera => Views.SecondViewCamera;
        private TrialParams trialParams => host.TrialParams;
        private CanonicalFrame? stopPoseDemoFrame { get => host.StopPoseDemoFrame; set => host.StopPoseDemoFrame = value; }
        private CanonicalFrame? startGateDemoFrame { get => host.StartGateDemoFrame; set => host.StartGateDemoFrame = value; }
        private bool startGateSessionDemo { get => host.StartGateSessionDemo; set => host.StartGateSessionDemo = value; }
        private bool DuoAttemptOn() => host.DuoAttemptOn();
        private void UpdateLiveDuo(double t) => host.UpdateLiveDuo(t);
        private void CollectFloorSample(ReconstructedPose pose, long deviceTimeUs) => Scene.CollectFloorSample(pose, deviceTimeUs);
        private string FloorHudLine(CultureInfo inv) => Scene.FloorHudLine(inv);
        private bool CoverageOk(TrialComparison comparison) => host.CoverageOk(comparison);
        private double PoseScore01(double meanDevRad) => host.PoseScore01(meanDevRad);
        private double ProfileLegM() => Login.ProfileLegM();
        private List<int> CardViewCameras() => Views.CardViewCameras();
        private int CameraNumber(string? camera) => Views.CameraNumber(camera);
        private void RestartDiag(string who, string extra) => host.RestartDiag(who, extra);
        private string Pos() => Media.Pos();
        private double ClockSeconds() => host.ClockSeconds();
        private void EndPreview(bool done, double sec) => Media.EndPreview(done, sec);
        private void AppendAttemptsForAll(bool done, double sec) => History.AppendAttemptsForAll(done, sec);
        private string AttemptPlayersText() => host.AttemptPlayersText();
        private void BackToLibrary() => Card.BackToLibrary();
        private void SetStatus(string text) => Card.SetStatus(text);
        private void StartDuoAttempt() => host.StartDuoAttempt();

        // --- личное состояние одиночной игры (soloBody передан окном): прежние имена полей окна ---
        private TrialScorer? scorer { get => soloBody.Scorer; set => soloBody.Scorer = value; }
        private TrialScore? lastScore { get => soloBody.LastScore; set => soloBody.LastScore = value; }
        private double lastScoredT { get => soloBody.LastScoredT; set => soloBody.LastScoredT = value; }
        private double coverageSum { get => soloBody.CoverageSum; set => soloBody.CoverageSum = value; }
        private int coverageCount { get => soloBody.CoverageCount; set => soloBody.CoverageCount = value; }
        private HeadingUnwrapper userHeading => soloBody.Heading;

        // --- состояние области (перенесено из MainWindow.cs: строки полей одной области удалены
        // из главного файла окна; поле переезжает, если его пользователи — только файлы этой
        // области и инициализатор не зависит от членов окна) ---
        private readonly PlayState state = new PlayState(); // держатель состояния хода (T111f8t): восемь флагов хода и четыре поля показа
        private double finalDurationSec { get => state.FinalDurationSec; set => state.FinalDurationSec = value; } // длительность трека, ClockSeconds на момент MediaEnded
        private DateTime? lastUserSeen { get => state.LastUserSeen; set => state.LastUserSeen = value; }
        private double livePose01 { get => state.LivePose01; set => state.LivePose01 = value; }   // мгновенный процент позы для HUD паузы (S22), пересчёт каждый кадр
        private bool livePoseValid { get => state.LivePoseValid; set => state.LivePoseValid = value; }  // гейт покрытия для «поза: NN%» (T14/P0.4): ниже — «поза: —»
        internal GhostLengths ghostLen = GhostLengths.FromLeg(0.8); // пропорции призрака; поле переехало из окна (T111f5b): зовут Duo и Card через пересылку

        // --- владельцы флагов хода танца (T111f3-lite): снаружи флаги пишут только команды
        // IAttemptActions и реализация IGameChecks в окне (через три свойства с записью ниже).
        // Запись в ResumeCountdown/StopPoseRollback осталась фактам тестов фичи ---
        internal bool Paused { get => paused; set => paused = value; }
        internal bool PreviewMode { get => previewMode; set => previewMode = value; }
        internal int CountdownRemaining { get => countdownRemaining; set => countdownRemaining = value; }
        internal bool ResumeCountdown { get => resumeCountdown; set => resumeCountdown = value; }
        internal bool StopPoseRollback { get => stopPoseRollback; set => stopPoseRollback = value; }
        internal bool StartGate => startGate;
        internal bool FinalShown => finalShown;
        internal bool PauseMenuOpen => pauseMenuOpen;
        internal double StopPoseStartClock => state.StopPoseStartClock; // чтение окна и регрессий, правило 10

        // --- управление воспроизведением (T111f8w): семь методов плей/пауза, меню паузы,
        // продолжение с откатом и конец носителя — в Attempt/AttemptPlayback.cs; фича — владелец
        // связей (входы с прежними именами, узкая поверхность IPlaybackOwner) ---
        private readonly AttemptPlayback playback;

        // --- отсчёт и рестарт (T111f8x2): старт попытки, полный отсчёт и его тик, рестарт с нуля
        // и выход из ожидания начальной позы — в Attempt/AttemptRestart.cs; фича — владелец
        // связей (входы с прежними именами, узкая поверхность IRestartOwner) ---
        private readonly AttemptRestart restart;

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
            this.stopPoseTrackers = stopPoseTrackers;
            this.stopPoseParams = stopPoseParams;
            stopPose = new StopPoseWatcher(stopPoseTrackers, stopPoseParams); // T111f8c: из уже переданных трекеров и параметров
            stopPoseFrames = new CanonicalFrame?[stopPoseTrackers.Length];
            startGateWatcher = new StartGateWatcher(CoverageOk); // T111f8h: правило покрытия — от фичи (CoverageOk)
            startGateFrames = new CanonicalFrame?[2]; // переиспользуемые массивы тика ожидания: два игрока
            startGateNames = new string?[2];
            this.countdownTimer = countdownTimer;
            this.cardFactory = card;
            this.mediaFactory = mediaActions;
            this.historyFactory = history;
            this.loginFactory = login;
            this.viewsFactory = views;
            this.sceneFactory = scene;
            playback = new AttemptPlayback(game, state, media, media2, speedMedia, countdownTimer, journal, this); // управление воспроизведением (T111f8w)
            restart = new AttemptRestart(game, state, media, media2, speedMedia, countdownTimer, journal, this); // отсчёт и рестарт (T111f8x2)
        }

        /// <summary>Поверхности чужих фич: resolving в момент вызова, не в конструкторе,
        /// чтобы ленивые свойства окна не зацикливались (правило 9, T111f5b3-2).</summary>
        private IRecordCardActions Card => cardFactory();
        private IMediaActions Media => mediaFactory();
        private IHistoryActions History => historyFactory();
        private ILoginActions Login => loginFactory();
        private IViewsActions Views => viewsFactory();
        private ISceneActions Scene => sceneFactory();

        /// <summary>
        /// Один тик следящего кадра с результатом (S21, T12 → T22 → S34): авто-зум и панорама видео
        /// по bbox танцора из cams.json текущей камеры. Математика (формулы zAuto/Tx/Ty, клампы,
        /// сглаживание 0.2, окно ±0.7 с, fallback 1.6) — в DanceLab.View.FrameFollower; окно только
        /// проверяет готовность видео, кормит числами и применяет итог к трансформам. Возвращает
        /// итоговый зум, панораму и рамку танцора (тур S34 пишет их в tour.tsv); видео не готово —
        /// зум слайдера, нули и невалидная рамка.
        /// </summary>
        internal (double Zoom, double PanX, double PanY, ScreenBox Box) StepVideoFrame(double t)
        {
            var sliderZoom = Math.Max(1.0, Math.Min(3.0, Math.Round(game.ZoomValue, 1)));
            var winH = game.VideoPanelHeight;
            if (!videoOk || !mediaOk || media.NaturalVideoWidth <= 0 ||
                    media.ActualWidth < 10 || media.ActualHeight < 10 || winH < 10)
            {
                follower.Reset(sliderZoom);
                game.SetVideoPan(0, 0);
                game.SetGhostFrame(false, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, sliderZoom);
                return (sliderZoom, 0, 0, default(ScreenBox));
            }

            var frame = follower.Update(t, currentCamera,
                media.ActualWidth, winH,
                media.NaturalVideoWidth, media.NaturalVideoHeight, sliderZoom);
            game.SetVideoZoom(frame.Zoom);
            game.SetVideoPan(frame.PanX, frame.PanY);

            // кадр сцены (S26, S44, S45): рамка танцора (верх, низ, бока), линия обуви (S32), экранная
            // X корня танцора текущего кадра (S45; ближайшего кадра нет — центр рамки) и рамка текущего
            // кадра (cur*, S47) пересчитываются из пикселей панели видео в систему панели сцены,
            // дальше сцену ведёт SceneFollower целиком
            var vw = media.ActualWidth;
            var vh = winH;
            var gw = game.GhostWidth;
            var gh = game.GhostHeight;
            var kx = vw > 0 ? gw / vw : 1.0;
            var ky = vh > 0 ? gh / vh : 1.0;
            var rootX = double.IsNaN(frame.Box.RootX) ? frame.Box.CenterX * kx : frame.Box.RootX * kx;
            game.SetGhostFrame(frame.Box.IsValid, frame.Box.Top * ky, frame.Box.Bottom * ky,
                    frame.Box.Left * kx, frame.Box.Right * kx, frame.Box.FeetY * ky, rootX,
                    frame.Box.CurTop * ky, frame.Box.CurBottom * ky, frame.Box.CurFeetY * ky,
                    frame.Box.CurLeft * kx, frame.Box.CurRight * kx, sliderZoom);
            return frame;
        }


        /// <summary>Обёртка тика (поведение не изменилось): шаг следящего кадра без использования результата.</summary>
        internal void UpdateVideoFrame(double t) => _ = StepVideoFrame(t);


        /// <summary>Живой пользователь: ближайший к сенсору (минимум |z| корня), калибровка, канонизация, скоринг,
        /// краска костей с гейтом покрытия, мгновенный процент позы для паузы (S22). Сам код одного
        /// игрока — StepUserBody (T107d), общий с попыткой вдвоём; при игре вдвоём тик уходит в
        /// UpdateLiveDuo.</summary>
        internal void UpdateLive(double t)
        {
            if (DuoAttemptOn())
            {
                UpdateLiveDuo(t); // ход попытки вдвоём (trial-duel, T107d)
                return;
            }

            var s = session;
            if (opts.NoSensor || s == null)
            {
                ResetUserDisplay();
                return;
            }

            if (track == null || scorer == null) { ResetUserDisplay(); return; } // ступень PreGame: записи нет (S66, T70)

            var frame = s.Latest;
            if (frame == null || frame.Users.Count == 0)
            {
                ResetUserDisplay();
                return;
            }

            var userId = playerPicker.PlayerId; // игрок — выход пикера (S131, T131b1), не «ближайший к сенсору»
            if (userId == null || !s.TryGetUser(userId.Value, out var pose, out var lengths))
            {
                ResetUserDisplay();
                return;
            }

            // поза человека: калибровка, пол, канонизация, оценка, покрытие, сравнение — код одного
            // игрока (T107d); соло подаёт личное состояние окна soloBody и ногу профиля; в показе
            // (S106, T109o2) оценка не ведётся — кадр нужен только позе остановки
            var comparison = StepUserBody(soloBody, t, pose, lengths, null, frame.DeviceTimeUs, ProfileLegM(),
                out var userFrame, score: !previewMode);
            if (previewMode)
            {
                game.SetGhostUser(null, null); // призрак игрока в показе отключён (S106)
                return;
            }

            if (comparison == null || userFrame == null)
            {
                ResetUserDisplay();
                return;
            }

            // гейт подсветки (T14/P0.4, хвост E12): валидных костей меньше MinCoverageBones — кадр
            // без краски, призрак пользователя остаётся нейтральным
            var covered = CoverageOk(comparison);
            game.SetGhostUser(userFrame, covered ? comparison.BoneDeviationRad : null);

            // мгновенный процент позы (S22): та же кривая мёртвой зоны/насыщения, что у скорера,
            // но по текущему кадру без окна истории; живёт только для отображения в HUD паузы
            livePose01 = PoseScore01(comparison.MeanDeviationRad);
            livePoseValid = covered;

            if (comparison.Coverage > 0)
            {
                lastUserSeen = DateTime.UtcNow;
            }
        }


        /// <summary>
        /// Код одного игрока (specs/player/trial-duel.md, раздел 4 «Ход попытки», T107d): калибровка
        /// длин костей, пол, канонизация, оценка, накопление покрытия и сравнение для краски. Личное
        /// для человека — в body (калибровка, буферы, разворот взгляда, счётчик, последняя оценка,
        /// накопители, «попытка в ходу»), общее на кадр — на окне (пол floorYm и его калибровка).
        /// На вход: поза человека и его длины костей, а для демонстрации без сенсора — готовый
        /// канонический кадр readyFrame вместо них; длина ноги из профиля игрока и время трека.
        /// Оценка обновляется на новый момент времени трека и не на паузе, как у одиночной игры.
        /// Возвращает сравнение последнего кадра для краски и канонический кадр для призрака;
        /// null — кадра не было. Тело шага — в UserBodyStep.Step (T111f8u).
        /// </summary>
        internal TrialComparison? StepUserBody(IAttemptBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score = true)
        {
            return UserBodyStep.Step(() => track, body, t, pose, lengths, readyFrame, deviceTimeUs, profileLegM, paused, score,
                CollectFloorSample, () => Scene.FloorYm, ReferenceEquals(body, soloBody) ? FollowSoloCalibration : null, out userFrame);
        }

        /// <summary>Применение закрытой калибровки соло (T111f8u): три прежние строки блока
        /// StepUserBody слово в слово. Проверка ReferenceEquals(body, soloBody) вычисляется при
        /// вызове пересылки, а не после Collect: обе чистые, порядок наблюдаемых действий не меняется.</summary>
        private void FollowSoloCalibration(CalibrationResult done)
        {
            // соло: длины призрака следуют за калибровкой человека, как раньше; в игре вдвоём
            // центральный призрак эталона от калибровки игроков не зависит (зоны — T107e)
            ghostLen = GhostLengths.FromLeg(done.LegM);
            ghostLen.UpperArm = done.UpperArm > 0 ? done.UpperArm : ghostLen.UpperArm;
            ghostLen.LowerArm = done.LowerArm > 0 ? done.LowerArm : ghostLen.LowerArm;
            game.SetGhostLengths(ghostLen);
        }


        /// <summary>Пользователя нет: без призрака и без процента позы в HUD паузы; разворот
        /// направления взгляда сбрасывается — при новом появлении направление начинается заново;
        /// кадр игрока сбрасывается, чтобы поза остановки не держалась на застывшем кадре.</summary>
        internal void ResetUserDisplay()
        {
            game.SetGhostUser(null, null);
            soloBody.LastFrame = null;
            livePose01 = 0;
            livePoseValid = false;
            userHeading.Reset();
        }


        /// <summary>Смена трекера сбрасывает калибровку ноги и оценку пола (T19): длины костей и лодыжки
        /// переживают перезапуск сессии, но конвенции суставов и координат у трекеров разные. Авто-рестарт
        /// сессии триала этот сброс НЕ вызывает.</summary>
        internal void ResetBodyCalibration()
        {
            soloBody.Calibration.Reset();
            Scene.ResetFloor();
            if (track != null)
            {
                ghostLen = GhostLengths.FromLeg(track.LegLengthM);
                game.SetGhostLengths(ghostLen);
            }
        }


        internal void UpdateHud(double t)
        {
            var inv = CultureInfo.InvariantCulture;
            var seen = lastUserSeen.HasValue && (DateTime.UtcNow - lastUserSeen.Value).TotalSeconds <= 1.0;
            HudTexts.ShowHud(game, t, opts.NoSensor || session == null, seen, FloorHudLine(inv), LegHudLine(inv, seen),
                lastScore, paused, livePoseValid, livePose01);
        }


        /// <summary>
        /// Игровой экран (S53, S54): время трека и оценка теми же числами, что HUD отладки; только в игровом оформлении.
        /// Длительность: NaturalDuration видео, без него последний кадр эталона. Оценка показывается, когда сенсор
        /// работает и скорер дал результат (без «не вижу», чтобы число не мигало).
        /// </summary>
        internal void UpdateGameChrome(double t)
        {
            if (uiMode != UiMode.Game)
            {
                return;
            }

            double duration = 0;
            if (mediaOk && media.NaturalDuration.HasTimeSpan)
            {
                duration = media.NaturalDuration.TimeSpan.TotalSeconds;
            }
            else if (track != null && track.Frames.Count > 0)
            {
                duration = track.Frames[track.Frames.Count - 1].TSec;
            }

            var score = lastScore;
            HudTexts.ShowChrome(game, t, duration, score, !opts.NoSensor && session != null && score != null,
                paused, speedFactor);
        }


        internal string? LegHudLine(CultureInfo inv, bool seen) =>
            HudTexts.LegLine(inv, opts.NoSensor || session == null, seen, soloBody.Calibration);


        /// <summary>Экраны ракурсов на паузе (S146, S148, T109le): окно отдаёт состояние
        /// ракурсов карточки (доступные положения, выбранное, число ракурсов, второй) и
        /// открывает экран положений — те же ряды, что на карточке записи. Зовут меню паузы
        /// («Ракурс») и кнопка ракурса «◉» нижней полосы. Экраны живут только на паузе
        /// (S103, T109le3): во время танца «◉» сначала ставит паузу с меню тем же путём,
        /// что клавиша паузы (без отката позы остановки), в ожидании начальной позы и во
        /// время отсчётов экран не открывается. Вход (T111f3c1a): охраны и «пауза не встала» —
        /// без перехода (постановку паузы пишет TogglePlay); иначе в конце — PauseCamera.
        /// Вход совместимый, до B7: по автомату идут действия по эффекту PauseCameraOpen
        /// и PauseAndOpenPauseCamera.</summary>
        internal void OpenPauseCameraScreens()
        {
            if (uiMode != UiMode.Game || stage != Stage.Play)
            {
                return; // экраны ракурсов паузы существуют только в игре (S148)
            }

            if (startGate || countdownRemaining > 0)
            {
                return; // ожидание начальной позы (S104) и отсчёты: экраны только на паузе (S103, T109le3)
            }

            if (!paused)
            {
                TogglePlay(); // «◉» во время танца ставит паузу с меню, как клавиша паузы, без отката (S103, T109le3); переход — внутри него (T111f3c1a)
                if (!paused)
                {
                    return; // пауза не встала (носитель не открыт): экраны открываются только на паузе (S103, T109le3)
                }
            }

            OpenPauseCameraCore();
            StepTo(PlaySteps.PauseCamera); // экран положений открыт на паузе (S146)
        }


        /// <summary>Обновить состояние экранов ракурсов паузы (T109le): подсветка, «Второй ›»,
        /// ряды после смены второго ракурса или числа ракурсов при открытом экране.</summary>
        internal void RefreshPauseCameraScreens()
        {
            if (game.PauseCameraOpen || game.PauseViewsOpen)
            {
                game.SetPauseCameraScreens(CardViewCameras(), CameraNumber(currentCamera), viewCount, CameraNumber(secondViewCamera));
            }
        }


        /// <summary>Закрыть экраны ракурсов паузы (S148, T109le): возврат в меню паузы,
        /// если оно было открыто; зовут выбор положения, «нет» головой и уход из записи.
        /// Вход (T111f3c1a): в конце группы — шаг по полям (меню → PauseMenu, иначе Paused).
        /// Вход совместимый, до B7: по автомату идёт действие по эффекту PauseCameraClose.</summary>
        internal void ClosePauseCameraScreens()
        {
            ClosePauseCameraScreensCore();
            StepByFlags();
        }

        /// <summary>Ядро закрытия экранов ракурсов паузы (T111f3c1a): прежнее тело без
        /// перехода; зовут вход и чужие группы (постановка и снятие паузы, рестарт,
        /// старт попытки, конец носителя, уход из записи).</summary>
        private void ClosePauseCameraScreensCore()
        {
            game.ClosePauseCameraScreens();
        }

        /// <summary>Ядро открытия экрана положений (B5): прежние строки входа слово в слово;
        /// зовут совместимый вход и действия по эффекту. Шаг не пишет: его пишет автомат.</summary>
        private void OpenPauseCameraCore()
        {
            game.SetPauseCameraScreens(CardViewCameras(), CameraNumber(currentCamera), viewCount, CameraNumber(secondViewCamera));
            game.OpenPauseCamera();
        }

        /// <summary>Действие строки «PauseCameraOpen» на паузе (B5): экран положений открывается
        /// на уже стоящей паузе. Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PauseCameraOpen()
        {
            OpenPauseCameraCore();
        }

        /// <summary>Действие строки «экран положений» на идущем треке (B5): пауза с меню и экран
        /// положений, тем же порядком, что «◉» (S103, T109le3). Шаг не пишет: его пишет автомат.</summary>
        internal void PauseAndOpenPauseCamera()
        {
            playback.Pause();
            OpenPauseCameraCore();
        }

        /// <summary>Действие строки «PauseCameraClose» (B5): закрыть экраны ракурсов паузы,
        /// возврат в меню паузы. Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PauseCameraClose()
        {
            ClosePauseCameraScreensCore();
        }

        /// <summary>Условия строк «экран положений» (B5): только читают.</summary>
        internal bool GameUi() => uiMode == UiMode.Game;

        internal bool CameraScreensOnPlay() => uiMode == UiMode.Game && stage == Stage.Play && mediaOk;


        // --- Тонкие методы экранов паузы (T111f3b3, спека trial-play-states.md, «Действия»):
        // шаг уже решён таблицей, никаких проверок состояния — только операция вида. ---

        /// <summary>Действие PauseViewsOpen (S146, S148): экран «Ракурсы эталона» поверх экрана
        /// положений — операция вида OpenPauseViews. С задачи B5 шаг пишет автомат по строке,
        /// метод шага не пишет.</summary>
        internal void OpenPauseViewsScreen()
        {
            game.OpenPauseViews();
        }

        /// <summary>Действия PauseViewsClose и Cancel шага PauseViews (S146, T111f3b3):
        /// возврат с «Ракурсов эталона» на экран положений — операция вида. С задачи B5
        /// шаг пишет автомат по строке, метод шага не пишет.</summary>
        internal void ClosePauseViewsToCamera()
        {
            game.ClosePauseViewsToCamera();
        }

        /// <summary>Действие PauseSecondRowOpen (S146, T111f3b3): ряд второго ракурса —
        /// операция вида OpenPauseSecondRow.</summary>
        internal void OpenPauseSecondRow() => game.OpenPauseSecondRow();

        /// <summary>Действие PauseMainRow (S146, T111f3b3): возврат в основной ряд —
        /// операция вида OpenPauseMainRow.</summary>
        internal void OpenPauseMainRow() => game.OpenPauseMainRow();

        /// <summary>Действие PauseCameraPage (S146, T110y2, T111f3b3): листание экрана
        /// положений, шаг +1 (PageNext) или −1 (PagePrev) — операция вида.</summary>
        internal void TurnPauseCameraPage(int step) => game.TurnPauseCameraPage(step);


        // --- Шаг автомата (T111f3c1a, спека trial-play-states.md, «Этап T111f3c1»): группа
        // записей флагов одного метода схлопывается в один переход в конце группы — вход
        // метода зовёт StepTo; внутри чужой группы зовётся только ядро <Имя>Core. ---

        /// <summary>Итог шага по условиям метода с приоритетами хода: показ (S106, T109o2)
        /// и итог (T20, S28) сильнее заданного шага; у шагов паузы отметка отката (S102)
        /// даёт суффикс .Stop — то же правило, что у линзы для строк паузы.</summary>
        private string Outcome(string step)
        {
            if (previewMode) { return PlaySteps.Preview; }
            if (finalShown) { return PlaySteps.Final; }
            return stopPoseRollback && PlaySteps.IsPauseStep(step) ? PlaySteps.WithStop(step) : step;
        }

        /// <summary>Запись шага автомата (граница контракта T111f3c1): шаг пишется, только
        /// пока автомат на ступени Play (flow.Step не пуст); вне её StepTo ничего не делает —
        /// вход на ступень и выход из неё ведут программные переходы окна (NoteProgram).</summary>
        private void StepTo(string step)
        {
            if (flow.Step.Length == 0) { return; }
            flow.Jump(Outcome(step));
        }

        /// <summary>Шаг по остальным полям после записи (T111f3c1a): линза PlayLens.StepOf
        /// по полям фичи и открытости экранов вида — входы линзы к этому моменту записаны.</summary>
        private void StepByFlags()
        {
            StepTo(PlayLens.StepOf(new PlayFlags(
                PreviewMode: previewMode, FinalShown: finalShown,
                StartGate: startGate, CountdownRemaining: countdownRemaining,
                ResumeCountdown: resumeCountdown, Paused: paused,
                PauseViewsOpen: game.PauseViewsOpen, PauseCameraOpen: game.PauseCameraOpen,
                PauseMenuOpen: pauseMenuOpen, StopPoseRollback: stopPoseRollback)));
        }

        /// <summary>Состояние хода, которое ставят проверки и снимки (T111f3c1b, спека
        /// trial-play-states.md, «Этап T111f3c1»): пишет ровно то, что писали водители снятыми
        /// установщиками IGameChecks, и больше ничего — без носителей, вида и журнала. Шаг
        /// автомата не пишет: его пишет окно (IGameChecks.StagePlay) тем же единственным
        /// методом записи AttemptFlow.Jump. Шаги без постановки водителем (в том числе с
        /// суффиксом .Stop) — ArgumentException: их водители ставят настоящими методами
        /// (SetPauseMenu, ShowFinalOverlay, OpenPauseCameraScreens), которые и пишут шаг.</summary>
        internal void StagePlay(string step)
        {
            switch (step)
            {
                case PlaySteps.Playing: paused = false; break;
                case PlaySteps.Paused: paused = true; break;
                case PlaySteps.Countdown: countdownRemaining = 3; break;
                case PlaySteps.Preview: previewMode = true; break;
                default: throw new ArgumentException("шаг без постановки водителем: " + step, nameof(step));
            }
        }


        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Продолжение идёт одним путём с «Продолжить» меню (S102): пауза,
        /// поставленная позой остановки, — откат на момент начала позы и отсчёт «Приготовиться»
        /// (ResumeFromPause); пауза без позы — с места, без отката и без отсчёта. На финале и
        /// на конце трека прежний путь TogglePlay: Space там рестартует с нуля (T20).
        /// Тело — в AttemptPlayback (T111f8w).</summary>
        internal void PlayOrResume() => playback.PlayOrResume();


        /// <summary>Меню паузы (S103): открыть или закрыть. Открывается на любой паузе трека;
        /// отметка отката задаётся отдельно (только у паузы позой остановки, S102). При открытии
        /// строка подсказки получает свой текст паузы, без «и назад» (S148, T110y1b). Вход
        /// (T111f3c1a): в конце группы — переход, открытие → PauseMenu, закрытие → шаг по полям.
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
        /// Вход (T111f3c1a): охраны — без перехода; откат в конце группы → Prepare.
        /// Тело — в AttemptPlayback (T111f8w).
        /// </summary>
        internal void ResumeFromPause() => playback.ResumeFromPause();


        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Вход (T111f3c1a): охраны — без перехода; продолжение → Playing
        /// (ветка конца трека — шаг ядра RestartFromZeroCore), пауза → PauseMenu.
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
        /// подготовка продолжения и пуск с нуля действием Restart задачи B2.</summary>
        internal void RestartFromEnd()
        {
            playback.ResumePrep();
            restart.Restart();
        }

        /// <summary>Действие по эффекту строки «PrepareEnd» (B1); тело в AttemptPlayback.</summary>
        internal void PrepareEnd() => playback.PrepareEnd();

        /// <summary>Действие по эффекту строки «PrepareEndTail» (B1); тело в AttemptPlayback.</summary>
        internal void PrepareEndTail() => playback.PrepareEndTail();

        /// <summary>Действие по эффекту строки «PrepareEndRestart» (B1); тело в AttemptPlayback.</summary>
        internal void PrepareEndRestart() => playback.PrepareEndRestart();

        /// <summary>Действие по эффекту строки «PrepareEndHalted» (B1); тело в AttemptPlayback.</summary>
        internal void PrepareEndHalted() => playback.PrepareEndHalted();

        /// <summary>Действие по эффекту строки «PauseByStopPose» (B3): отметка отката и диагностика
        /// позы остановки, пауза с меню; показа здесь нет — его ведёт строка Preview через
        /// FireStopPose.</summary>
        internal void PauseByStopPose(int playerIndex)
        {
            journal?.Reason("поза остановки танца"); // пауза не от ввода (T110ad2, контракт «Явные причины»)
            state.StopPoseStartClock = double.IsNaN(stopPose.HoldStartTrackSec(playerIndex)) ? ClockSeconds() : stopPose.HoldStartTrackSec(playerIndex);
            stopPoseRollback = true;
            ResetStopPoseTrackers(); // Fired держится до Reset: пауза уже поставлена, удержание начинается заново
            RestartDiag("поза-остановки", "clock=" + Pos() + "s начало_позы="
                + state.StopPoseStartClock.ToString("0.000", CultureInfo.InvariantCulture));
            playback.PauseFromStopPose();
        }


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


        /// <summary>Полный отсчёт попытки заново (S14, T109m5): число секунд из «Отсчёт», текст и
        /// кольцо с полного значения, таймер перезапускается — тики прежнего отсчёта не долетают.
        /// Вход (T111f3c1a): в конце группы — переход Countdown.
        /// Тело — в AttemptRestart (T111f8x2).</summary>
        internal void RestartAttemptCountdown() => restart.RestartAttemptCountdown();


        /// <summary>Попытка (S14): пауза видео и обратный отсчёт 3-5 с поверх сцены; по нулю рестарт с нуля (скорер тоже сбрасывается).
        /// Кнопка «Старт» финального экрана (T20) идёт сюда же: оверлей прячится до отсчёта.
        /// Вход совместимый, до B7 (B2): по автомату идут действия Start и StartHeld;
        /// промежуточный переход Paused после постановки на паузу (носитель стоит до
        /// отсчёта), затем шаг ядра рестарта — WaitStartPose — или Countdown.
        /// Тело — в AttemptRestart (T111f8x2).</summary>
        internal void StartAttempt() => restart.StartAttempt();

        /// <summary>Действие по эффекту строки «Start» ступени Play (B2); тело в AttemptRestart.</summary>
        internal void Start() => restart.Start();

        /// <summary>Действие по эффекту строки «StartHeld» ступени Play (B2); тело в AttemptRestart.</summary>
        internal void StartHeld() => restart.StartHeld();


        /// <summary>Тик отсчёта: до нуля — рестарт с нуля (или продолжение с отката по отсчёту
        /// «Приготовиться»). Тело — в AttemptRestart (T111f8x2). Вход совместимый, до B7: по
        /// автомату его не ведёт ни одна строка (с B2 и B4 тики шагов Countdown, Prepare и Preview
        /// идут действиями CountdownTickStep, CountdownEnd, PrepareEnd и PreviewCountdownEnd).</summary>
        internal void CountdownTick() => restart.CountdownTick();
        internal void PreviewCountdownEnd() => restart.PreviewCountdownEnd(); // действие по эффекту (B4)

        /// <summary>Действие по эффекту строки «CountdownTickStep» (B2); тело в AttemptRestart.</summary>
        internal void CountdownTickStep() => restart.CountdownTickStep();

        /// <summary>Действие по эффекту строки «CountdownEnd» (B2); тело в AttemptRestart.</summary>
        internal void CountdownEnd() => restart.CountdownEnd();


        /// <summary>
        /// Финальный экран (T20, аудит P1.9): с оценкой — «Трек пройден», итоговый процент (Total01,
        /// крупно), грубые ошибки, среднее покрытие за трек (TrialScore.Coverage — последний кадр,
        /// поэтому среднее копится по оценённым кадрам) и длительность (ClockSeconds на момент
        /// MediaEnded). Без оценки (lastScore null: --no-sensor, сенсор не видел танцора) — карточка
        /// «Трек закончен» с подсказкой, что делать дальше (S28): в игре «Подключите сенсор, чтобы
        /// получить оценку» и пояснение про «Старт» и «К трекам» (specs/player/trial-labels.md,
        /// раздел 5), в отладке тексты прежние. Вход (T111f3c1a): в конце группы — переход Final.
        /// </summary>
        internal void ShowFinalOverlay()
        {
            ShowFinalOverlayByMode();
            StepTo(PlaySteps.Final); // итоги показаны (T20, S28)
        }

        /// <summary>Ядро показа итога по режиму игры (T111f3c1a): вдвоём — две колонки
        /// (trial-duel, T107d), иначе — одиночная карточка; перехода не пишет — зовут вход
        /// и чужая группа (конец носителя).</summary>
        private void ShowFinalOverlayByMode()
        {
            if (DuoAttemptOn()) { ShowFinalOverlayDuoCore(); } else { ShowFinalOverlayCore(); }
        }

        /// <summary>Ядро итога одиночной игры (T111f3c1a): прежнее тело без перехода; тексты
        /// карточки строит FinalCardTexts.Solo (T111f8r); зовут вход и чужая группа
        /// (конец носителя).</summary>
        private void ShowFinalOverlayCore()
        {
            game.SetFinalLayout(false); // вариант вдвоём не показывать (T107d)
            var score = lastScore;
            var isGame = uiMode == UiMode.Game;
            var (title, total, stats, totalFontSize) = FinalCardTexts.Solo(isGame, score, coverageSum, coverageCount, finalDurationSec);

            game.SetFinalCard(title, total, stats, totalFontSize);
            game.SetFinalCardVisible(!isGame); // в игре карточку рисует игровой слой
            if (isGame && score == null)
            {
                game.ShowFinal(title, total, stats, totalFontSize);
            }
            else
            {
                game.ShowFinal(title, total, stats);
            }

            finalShown = true;
        }


        /// <summary>Вход итога вдвоём (trial-duel, T107d): в конце группы — переход Final
        /// (T111f3c1a).</summary>
        internal void ShowFinalOverlayDuo()
        {
            ShowFinalOverlayDuoCore();
            StepTo(PlaySteps.Final); // итоги показаны (T20, S28)
        }

        /// <summary>
        /// Ядро итога игры вдвоём (trial-duel, раздел 4 «Итог», T107d): две колонки — в каждой имя
        /// игрока, «Трек пройден» (или «Трек закончен»), итог в процентах, грубые ошибки и
        /// покрытие (среднее по накопителям игрока); у игрока без оценки «Игрока не видели»;
        /// длительность общая. Отладочная карточка показывает те же две колонки. Шрифты и
        /// отступы — те же, что у карточки итога одиночной игры. Перехода нет (T111f3c1a).
        /// Тексты колонок строит FinalCardTexts.Duo (T111f8r).
        /// </summary>
        private void ShowFinalOverlayDuoCore()
        {
            var isGame = uiMode == UiMode.Game;
            var (columns, duration) = FinalCardTexts.Duo(duoPlayers, finalDurationSec);
            game.SetFinalDuoCard(columns, duration); // отладочная карточка — те же две колонки
            game.SetFinalLayout(true);
            game.SetFinalCardVisible(!isGame); // в игре карточку рисует игровой слой
            game.ShowFinalDuo(columns, duration);
            finalShown = true;
        }


        /// <summary>«Старт» итоговой карточки (S151, T110y4): повторить попытку — то же, что
        /// кнопка «Старт» полосы итогов; голосом «старт» зовёт его же. Прежний путь T20.</summary>
        internal void FinalRetry()
        {
            StartAttempt();
        }


        /// <summary>«К трекам» итоговой карточки (S151, T110y4): тот же путь в библиотеку, что
        /// у «К трекам» финала (S66, T70); голосом «к трекам» зовёт его же. Своего перехода
        /// не пишет (T111f3c1a): ядро прятанья — чужая группа, шаг решит следующий вход.</summary>
        internal void FinalToTracks()
        {
            HideFinalOverlayCore(); // своя группа записей — ядро без перехода (T111f3c1a)
            BackToLibrary();
        }


        /// <summary>Прятать финальный экран: повтор («Старт», R, Space на конце) и «К трекам»;
        /// смена ракурса оверлей сознательно не прячет (T20, решение ПМ). Вход (T111f3c1a):
        /// в конце группы — шаг по полям (пауза → Paused, идущий трек → Playing).</summary>
        internal void HideFinalOverlay()
        {
            HideFinalOverlayCore();
            StepByFlags();
        }

        /// <summary>Ядро прятанья финального экрана (T111f3c1a): прежнее тело без перехода;
        /// зовут вход и чужие группы (рестарт, старт попытки, «К трекам», показ).</summary>
        private void HideFinalOverlayCore()
        {
            game.SetFinalCardVisible(false); // итог спрятан: отладочная карточка скрыта
            game.ShowFinal(null, null, null);
            finalShown = false;
        }


        /// <summary>«Сначала» (значок ⟳, клавиша R, кнопка меню паузы, голос «сначала») и путь пуска
        /// по концу отсчёта попытки. Через ожидание начальной позы (S104): вызовы пользователя идут
        /// с <paramref name="viaStartGate"/> = true — при сенсорной сессии трек остаётся стоять на
        /// нуле, идёт ожидание позы track.Sample(0), отсчёт попытки начнётся после него; без сенсора
        /// ожидания нет, поведение прежнее (S105). Внутренний вызов по концу отсчёта (CountdownTick)
        /// идёт без гейта: он и есть пуск после ожидания.
        /// Тело — в AttemptRestart (T111f8x2).</summary>
        internal void RestartFromZero(bool viaStartGate = false) => restart.RestartFromZero(viaStartGate);

        /// <summary>Действие по эффекту строки «Restart» ступени Play (B2); тело в AttemptRestart.</summary>
        internal void Restart() => restart.Restart();

        /// <summary>Действие по эффекту строки «RestartHeld» ступени Play (B2); тело в AttemptRestart.</summary>
        internal void RestartHeld() => restart.RestartHeld();

        /// <summary>Действие по эффекту строки «RestartCountdown» ступени Play (B2); тело в AttemptRestart.</summary>
        internal void RestartCountdown() => restart.RestartCountdown();

        /// <summary>Ядро рестарта с нуля (T111f3c1a): совместимая обёртка до B7 (B2) — возвращает
        /// шаг по прежним условиям ядра — WaitStartPose (через ожидание позы), Countdown (отсчёт
        /// перезапущен) или Playing (пуск с нуля); шаг пишут вызывающие; зовут явная реализация
        /// IPlaybackOwner и IAttemptActions.BeginPreview.
        /// Тело — в AttemptRestart (T111f8x2).</summary>
        private string RestartFromZeroCore(bool viaStartGate = false) => restart.RestartFromZeroCore(viaStartGate);

        /// <summary>
        /// Тик позы остановки фичи (S101, S107): собирает кадры игроков в переиспользуемый массив
        /// (без выделения памяти на тик) и передаёт их наблюдателю StopPoseWatcher (T111f8c) —
        /// тем же каноническим кадром, что идёт в оценку (IAttemptBody.LastFrame из StepUserBody).
        /// По результату тика: вне идущего трека (не пауза, не отсчёт, не итоговая карточка) и на
        /// отрезках эталона — сброс трекеров, при срабатывании — пауза (FireStopPose), иначе —
        /// показ индикатора (S107, T110p): плашка с числом секунд до паузы ведёт видом
        /// (IAttemptView.SetStopPoseHold).
        /// </summary>
        internal void UpdateStopPoseTick(double t)
        {
            var duoAttempt = DuoAttemptOn();
            if (duoAttempt)
            {
                for (var i = 0; i < stopPoseFrames.Length && i < duoPlayers.Length; i++)
                {
                    stopPoseFrames[i] = duoPlayers[i].LastFrame;
                }
            }
            else
            {
                stopPoseFrames[0] = soloBody.LastFrame;
            }

            var running = !(track == null || paused || countdownRemaining > 0 || finalShown);
            var players = duoAttempt ? Math.Min(stopPoseTrackers.Length, duoPlayers.Length) : 1;
            var tick = stopPose.Update(DateTime.UtcNow, t, running, stopPoseDemoFrame, players, stopPoseFrames);
            if (!tick.Active)
            {
                ResetStopPoseTrackers(); // поза ничего не делает вне идущего трека или на отрезке эталона (S101)
                return;
            }

            if (tick.Fired)
            {
                // Событие попытки (T111f3b4): сработал игрок — команда в автомат с номером
                // игрока в цели, строка Playing/Preview | StopPoseFired; паузу ставит действие
                // StopPosePause (FireStopPose с номером игрока из цели)
                flow.Emit(CommandKind.StopPoseFired, tick.PlayerIndex.ToString(CultureInfo.InvariantCulture));
                return;
            }

            game.SetStopPoseHold(tick.Holding, tick.Holding ? GameChrome.StopPoseSecondsLeft(tick.LeaderHeldSec, stopPoseParams.HoldSec) : 0);
        }


        /// <summary>Действие строки «PreviewEndByPose» (B4): поза остановки останавливает показ
        /// (S106, T109o2): причина в журнале и конец показа без итога. Шаг не пишет: его пишет
        /// автомат по строке.</summary>
        internal void PreviewEndByPose()
        {
            journal?.Reason("поза остановки танца"); // пауза не от ввода (T110ad2, контракт «Явные причины»)
            EndPreview(done: false, sec: ClockSeconds()); // поза остановки останавливает показ (S106, T109o2)
        }

        /// <summary>Срабатывание позы остановки (S101, S102): часы трека на начало позы запоминаются
        /// в отметку отката, трек ставится на паузу с меню паузы тем же путём, что клавиша и кнопка.
        /// Вход совместимый, до B7 (прямые вызовы проверок): на шаге Playing его ведёт действие
        /// PauseByStopPose, на шаге Preview — PreviewEndByPose.</summary>
        internal void FireStopPose(int playerIndex)
        {
            journal?.Reason("поза остановки танца"); // пауза не от ввода (T110ad2, контракт «Явные причины»)
            if (previewMode)
            {
                EndPreview(done: false, sec: ClockSeconds()); // поза остановки останавливает показ (S106, T109o2)
                return;
            }

            state.StopPoseStartClock = double.IsNaN(stopPose.HoldStartTrackSec(playerIndex)) ? ClockSeconds() : stopPose.HoldStartTrackSec(playerIndex);
            stopPoseRollback = true;
            ResetStopPoseTrackers(); // Fired держится до Reset: пауза уже поставлена, удержание начинается заново
            RestartDiag("поза-остановки", "clock=" + Pos() + "s начало_позы="
                + state.StopPoseStartClock.ToString("0.000", CultureInfo.InvariantCulture));
            TogglePlay(fromStopPose: true);
        }


        /// <summary>Сброс всех трекеров позы остановки: удержание и срабатывание начинаются заново.
        /// Индикатор позы прячется тем же сбросом: пауза, отсчёт, итоговая карточка, ожидание
        /// начальной позы, показ, срабатывание и загрузка записи зовут этот сброс (S107, T110p).</summary>
        internal void ResetStopPoseTrackers()
        {
            stopPose.Reset(); // трекеры живут в наблюдателе (T111f8c)

            game.SetStopPoseHold(false, 0);
        }


        /// <summary>Интервалы эталона, где позу остановки держит сам танцор записи: считаются при
        /// загрузке записи и при смене скорости (контракт «Замер по каталогу»); порог удержания
        /// масштабируется скоростью внутри Find. Владелец интервалов — StopPoseWatcher (T111f8c).</summary>
        internal void RecomputeStopPoseIntervals()
        {
            stopPose.RecomputeIntervals(track, speedFactor);
        }


        /// <summary>Часы трека внутри эталонного интервала позы: распознавание на отрезке не работает.</summary>
        internal bool InReferenceStopPose(double t) => stopPose.InReferenceStopPose(t);


        /// <summary>Ожидание начальной позы включается, когда есть сенсорная сессия; синтетический
        /// кадр startGateDemoFrame — суррогат сенсора для регрессии и снимков (как
        /// stopPoseDemoFrame), startGateSessionDemo — суррогат сессии без человека в кадре
        /// (регрессия ui: ожидание открыто, подсказка «Войдите в кадр целиком», T109zg).</summary>
        internal bool StartGateWanted() => session != null || startGateSessionDemo || startGateDemoFrame != null;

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
        internal bool CarrierMoving() => !paused;


        /// <summary>Удержание «встал» начинается заново у каждого игрока.</summary>
        internal void ResetStartGateHold()
        {
            startGateWatcher.Reset(); // состояние удержания — у наблюдателя StartGateWatcher (T111f8h)
        }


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
        /// </summary>
        internal void UpdateStartGateTick()
        {
            if (!startGate || track == null)
            {
                return;
            }

            var start = track.Sample(0);
            var demo = startGateDemoFrame;
            var players = 1;
            if (DuoAttemptOn())
            {
                players = duoPlayers.Length;
                for (var i = 0; i < players; i++)
                {
                    startGateFrames[i] = demo ?? duoPlayers[i].LastFrame;
                    startGateNames[i] = duoPlayers[i].Name;
                }
            }
            else
            {
                startGateFrames[0] = demo ?? soloBody.LastFrame;
                startGateNames[0] = null;
            }

            var tick = startGateWatcher.Update(DateTime.UtcNow, start, trialParams.DeadZone, players, startGateFrames, startGateNames);
            game.SetStartGateHint(string.Join(Environment.NewLine, tick.Hints));
            game.ShowStartGate(true); // надпись и подсказка живут, пока идёт ожидание
            if (!tick.AllReady)
            {
                game.SetStartGateProgress(0); // условие пропало: заполнения нет (T110v)
                return;
            }

            game.SetStartGateProgress(tick.HeldSec / tuning.HoldSec); // доля удержания, предел 0..1 ставит GameChrome (T110v)
            if (tick.HeldSec >= tuning.HoldSec)
            {
                // Событие попытки (T111f3b4): условие удержано — команда в автомат, строка
                // WaitStartPose | StartPoseHeld; выход из ожидания и отсчёт ведёт действие
                // CountdownRestart (ниже), когда автомат прочитал шаг WaitStartPose
                flow.Emit(CommandKind.StartPoseHeld, null);
            }
        }


        /// <summary>Выход из ожидания начальной позы и полный отсчёт попытки — действие
        /// CountdownRestart строки WaitStartPose | StartPoseHeld (S104, T111f3b4): тело —
        /// прежние строки места удержания слово в слово, в прежнем порядке; зовёт регистрация
        /// действия в окне и двойник поверхности в проверках, внутри фичи вызовов нет.
        /// Шаг не пишет: цель Countdown ставит автомат по строке (B2).
        /// Тело — в AttemptRestart (T111f8x2).</summary>
        internal void CountdownRestart() => restart.CountdownRestart();

        // --- IAttemptActions: команды хода танца чужим фичам и окну (T111f3-lite). Тела — прежние
        // строки мест записи слово в слово, в прежнем порядке; носители (media.Pause() и другие)
        // остаются у зовущих на своих местах ---
        bool IAttemptActions.Paused => paused;
        void IAttemptActions.Hold() => paused = true;
        void IAttemptActions.ResetForNewRecord()
        {
            paused = false;
            SetPauseMenuCore(false); // новая запись: меню паузы закрыто, отметка отката и отсчёт сброшены (S103); ядро — перехода не пишет (T111f3c1a)
            stopPoseRollback = false;
            resumeCountdown = false;
            countdownTimer.Stop(); // загрузка во время отсчёта «Приготовиться»: его конец не должен запустить трек (S102)
            ResetStopPoseTrackers();
            StepByFlags(); // T111f3c1b: на ступени группа записей кончается шагом по полям; вне её StepTo молчит — данные о носителе
        }

        void IAttemptActions.LeaveToPreGame()
        {
            startGate = false; // «К трекам» — выход из ожидания начальной позы (S104)
            ResetStartGateHold();
            previewMode = false; // «К трекам» закрывает и режим показа (S106, T109o2)
            game.SetPreview(false);
            SetPauseMenuCore(false); // уход в библиотеку закрывает меню паузы (S103); ядро — перехода не пишет (T111f3c1a)
            ClosePauseCameraScreensCore(); // и экраны ракурсов паузы (T109le)
            stopPoseRollback = false;
            resumeCountdown = false;
            countdownTimer.Stop();
        }

        void IAttemptActions.BeginPreview()
        {
            HideFinalOverlayCore(); // ядра — перехода не пишут (T111f3c1a): вне ступени это данные о носителе
            SetPauseMenuCore(false);
            stopPoseRollback = false;
            resumeCountdown = false; // показ перебивает отсчёт «Приготовиться», если шёл
            countdownTimer.Stop();
            countdownRemaining = 0;
            game.SetCountdownOverlay(false); // скрытие подписи отсчёта: тот же элемент, что был у MediaFeature
            game.ShowCountdown(null);
            game.ShowPrepare(null);
            ResetStopPoseTrackers();
            RestartFromZeroCore(); // носитель с нуля и играет; счётчик и оценка сброшены, «Сначала» в показе не работает
            previewMode = true;
            game.SetPreview(true);
            StepTo(PlaySteps.Preview); // T111f3c1b: шаг входа в показ; из библиотеки StepTo молчит — автомат ещё вне ступени, его ведёт правило границы координатора
        }

        void IAttemptActions.PreviewEnded()
        {
            previewMode = false;
            game.SetPreview(false);
            StepByFlags(); // T111f3c1b: на ступени группа записей кончается шагом по полям; вне её StepTo молчит — данные о носителе
        }

        void IAttemptActions.ResumeOrHold(bool resume) => paused = !resume;

        bool IAttemptActions.HoldAtZero(bool previewScreenOpen)
        {
            var hold = startGate || previewScreenOpen;
            paused = hold;
            return hold;
        }

        // --- Дополнение поверхности (T111f5b3-2): методы, которые чужие фичи зовут у хода
        // танца через проходные члены своих хостов. ---
        void IAttemptActions.UpdatePlayButton() => UpdatePlayButton();

        void IAttemptActions.StartAttempt() => StartAttempt();

        void IAttemptActions.HideFinalOverlay() => HideFinalOverlay();

        void IAttemptActions.RecomputeStopPoseIntervals() => RecomputeStopPoseIntervals();

        // --- Интервалы эталона позы остановки: владелец — наблюдатель StopPoseWatcher (T111f8c).
        // Зовёт окно — пересылка для регрессий (Regression/UiRegression.cs, Regression/DuoRegression.cs). ---
        internal IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals => stopPose.Intervals;

        internal void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) => stopPose.SetIntervals(intervals);

        IReadOnlyList<(double FromSec, double ToSec)> IAttemptActions.StopPoseIntervals => stopPose.Intervals;

        void IAttemptActions.SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) => stopPose.SetIntervals(intervals);

        void IAttemptActions.RestartFromZero() => RestartFromZero();

        void IAttemptActions.ClosePauseCameraScreens() => ClosePauseCameraScreens();

        void IAttemptActions.ResetBodyCalibration() => ResetBodyCalibration();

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
        void IPlaybackOwner.StepTo(string step) => StepTo(step);
        void IPlaybackOwner.StepByFlags() => StepByFlags();
        string IPlaybackOwner.RestartFromZeroCore(bool viaStartGate) => RestartFromZeroCore(viaStartGate);
        void IPlaybackOwner.RestartFromZeroByEffect() => restart.Restart();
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
        int IRestartOwner.CountdownIndex => countdownIndex;
        CanonicalTrack? IRestartOwner.Track => track;
        string IRestartOwner.Seq => opts.Seq;
        string? IRestartOwner.Regress => opts.Regress;
        TrialParams IRestartOwner.TrialParams => trialParams;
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
        void IRestartOwner.StepTo(string step) => StepTo(step);
        void IRestartOwner.StepByFlags() => StepByFlags();
        bool IRestartOwner.StartGateWanted() => StartGateWanted();
        void IRestartOwner.TogglePlay() => TogglePlay();
        void IRestartOwner.AppendAttemptsForAll(bool done, double sec) => AppendAttemptsForAll(done, sec);
        void IRestartOwner.ResetStopPoseTrackers() => ResetStopPoseTrackers();
        void IRestartOwner.ResetStartGateHold() => ResetStartGateHold();
        bool IRestartOwner.DuoAttemptOn() => DuoAttemptOn();
        void IRestartOwner.StartDuoAttempt() => StartDuoAttempt();
        double IRestartOwner.ClockSeconds() => ClockSeconds();
    }
}
