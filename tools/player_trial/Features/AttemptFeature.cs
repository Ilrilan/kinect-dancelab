// Features/AttemptFeature.cs — ход танца (запуск, пауза, отсчёт, ожидание позы, поза остановки,
// итоги, экрани паузы) как фича (T111f5b, specs/player/trial-architecture.md, раздел «Фичи»,
// шаблон выноса фичи): состояние и методы области переехали из MainWindow.Play.cs и
// MainWindow.PlayGate.cs слово в слово (принцип 11). Окно и вид общаются с фичей через две
// узкие поверхности: IAttemptView — показ (реализует GameChrome, GameChrome.Attempt.cs),
// IAttemptHost — члены окна вне области (реализует MainWindow явными реализациями).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
    /// <summary>Поверхность показа хода танца (принцип 5): ровно те члены вида, которые перенесённый код
    /// зовёт сегодня. Реализует GameChrome (объявление — в GameChrome.Attempt.cs; члены вида публичные).</summary>
    internal interface IAttemptView
    {
        /// <summary>Строка подсказки меню паузы: свой текст паузы, без «и назад» (S148, T110y1b).</summary>
        void SetPauseMenuHint(string text);

        /// <summary>Меню паузы: открыть или закрыть (S103).</summary>
        void SetPauseMenu(bool open);

        /// <summary>Экраны ракурсов паузы: доступные положения, выбранный ракурс, число ракурсов, второй (S146).</summary>
        void SetPauseCameraScreens(IReadOnlyList<int> positions, int currentCamera, int viewCount, int secondCamera);

        /// <summary>Открыть экран положений паузы (S146).</summary>
        void OpenPauseCamera();

        /// <summary>Закрыть экраны ракурсов паузы (S148).</summary>
        void ClosePauseCameraScreens();

        /// <summary>Экран положений паузы открыт (S148).</summary>
        bool PauseCameraOpen { get; }

        /// <summary>Экран второго ракурса открыт (S148).</summary>
        bool PauseViewsOpen { get; }

        /// <summary>Игровой экран: время трека и длительность (S53, S54).</summary>
        void SetTime(double tSec, double durationSec);

        /// <summary>Игровой экран: оценка (S53).</summary>
        void SetScore(bool hasScore, double running01, double total01, int errors);

        /// <summary>Игровой экран: признак «трек играет».</summary>
        void SetPlaying(bool playing);

        /// <summary>Игровой экран: признак паузы.</summary>
        void SetPaused(bool paused);

        /// <summary>Игровой экран: скорость.</summary>
        void SetSpeed(double speed);

        /// <summary>Игровой экран: зум.</summary>
        void SetZoom(double zoom);

        /// <summary>Отсчёт попытки: число секунд или null (S14).</summary>
        void ShowCountdown(int? seconds);

        /// <summary>Плашка «Приготовиться» или null (S102).</summary>
        void ShowPrepare(string? text);

        /// <summary>Режим показа (S106, T109o2): надпись «Показ» и кнопка «Остановить показ».
        /// Член вида носителей (IMediaView.SetPreview) ведёт в ту же операцию GameChrome.SetPreview.</summary>
        void SetPreview(bool on);

        /// <summary>Итоговый экран (T20): титул, итог, статистика, размер итога.</summary>
        void ShowFinal(string? title, string? bigText, string? stats, double bigFontSize = 88);

        /// <summary>Итог игры вдвоём: две колонки и длительность (trial-duel, T107d).</summary>
        void ShowFinalDuo(IReadOnlyList<GameChrome.DuoFinalColumn> columns, string duration);

        /// <summary>Индикатор позы остановки: видимость и число секунд до паузы (S107, T110p).</summary>
        void SetStopPoseHold(bool visible, int secondsLeft);

        /// <summary>Подсказка ожидания начальной позы (S105).</summary>
        void SetStartGateHint(string hint);

        /// <summary>Надпись и подсказка ожидания начальной позы (S104).</summary>
        void ShowStartGate(bool open);

        /// <summary>Полоса удержания начальной позы (T110v).</summary>
        void SetStartGateProgress(double fraction01);

        // --- отладочный слой окна и призрак (T111f5e): операции показа, прежде шедшие мимо
        // поверхности через поля-контролы фичи. Элементы отладочного слоя, призрак и
        // видео-трансформы окно передаёт виду один раз при создании фичи
        // (GameChrome.UseAttemptElements); тела операций — прежние обращения к контролам
        // слово в слово. Имена — в стиле соседних членов. ---

        /// <summary>HUD отладки: строка состояния (S15, T18).</summary>
        void SetHud(string text);

        /// <summary>HUD отладки на паузе (S22): строки, первая — крупная «поза: NN%».</summary>
        void SetPauseHud(string poseLine, string totalLine, string errorsLine, string timeLine,
            string floorLine, string? legLine);

        /// <summary>Отсчёт попытки в отладке: число секунд (S14).</summary>
        void SetCountdown(int seconds);

        /// <summary>Оверлей отсчёта в отладке: виден вне игрового оформления (в игре рисует игровой слой).</summary>
        void SetCountdownOverlay(bool visible);

        /// <summary>Кнопка «Плей/Пауза» отладки (S102).</summary>
        void SetPlayButton(bool paused);

        /// <summary>Отладочная карточка итога (T20): титул, итог, статистика, размер итога.</summary>
        void SetFinalCard(string title, string total, string stats, double totalFontSize);

        /// <summary>Отладочная карточка итога вдвоём (trial-duel, T107d): те же две колонки и длительность.</summary>
        void SetFinalDuoCard(IReadOnlyList<GameChrome.DuoFinalColumn> columns, string duration);

        /// <summary>Раскладка отладочного итога: вариант вдвоём или соло (T107d).</summary>
        void SetFinalLayout(bool duo);

        /// <summary>Отладочная карточка итога: видна вне игрового оформления (в игре рисует игровой слой).</summary>
        void SetFinalCardVisible(bool visible);

        /// <summary>Зум кадра видео (S21): масштаб по обеим осям.</summary>
        void SetVideoZoom(double zoom);

        /// <summary>Панорама кадра видео (S21, T12): сдвиг по осям.</summary>
        void SetVideoPan(double x, double y);

        /// <summary>Кадр сцены у призрака (S26, S44-S47): рамка танцора и текущего кадра в пикселях
        /// сцены; ширину и высоту панели призрака вид подставляет сам.</summary>
        void SetGhostFrame(bool hasBox, double topPx, double bottomPx, double leftPx, double rightPx,
            double feetYPx, double rootXpx, double curTopPx, double curBottomPx, double curFeetYPx,
            double curLeftPx, double curRightPx, double sliderZoom);

        /// <summary>Фигура пользователя у призрака: кадр и отклонения костей для краски (T14).</summary>
        void SetGhostUser(CanonicalFrame? frame, double[]? deviationRad);

        /// <summary>Пропорции призрака (S123, T110g).</summary>
        void SetGhostLengths(GhostLengths lengths);

        /// <summary>Значение слайдера зума (S21): вход следящего кадра и игрового зума.</summary>
        double ZoomValue { get; }

        /// <summary>Высота панели видео (S21): вход следящего кадра.</summary>
        double VideoPanelHeight { get; }

        /// <summary>Ширина призрака в пикселях сцены (S26): вход пересчёта рамки.</summary>
        double GhostWidth { get; }

        /// <summary>Высота призрака в пикселях сцены (S26): вход пересчёта рамки.</summary>
        double GhostHeight { get; }
    }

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
        IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals { get; set; }
        CanonicalFrame? StartGateDemoFrame { get; set; }
        bool StartGateSessionDemo { get; set; }
        string MenuHintText { get; }
    }

    /// <summary>Узкая поверхность фичи хода танца для чужих фич и окна (правило 9 шаблона выноса,
    /// T111f3-lite): команды хода вместо чужих записей флагов. Состав — ровно по букве задачи.
    /// Реализует AttemptFeature явно; RecordCardFeature и MediaFeature получают её отложенно
    /// (Func&lt;IAttemptActions&gt; в конструкторе, как Func&lt;IProfilesActions&gt;), окно зовёт
    /// из обработчика MediaOpened.</summary>
    internal interface IAttemptActions
    {
        /// <summary>Трек на паузе: читают RecordCardFeature (часы скорости, ветки media.Pause)
        /// и MediaFeature (конец показа, тик второго вида).</summary>
        bool Paused { get; }

        /// <summary>Поставить паузу (`paused = true`): предложение показа («Старт» карточки) и «К трекам»
        /// в RecordCardFeature, конец показа в MediaFeature — рядом с их media.Pause().</summary>
        void Hold();

        /// <summary>Загружена новая запись (RecordCardFeature.LoadRecord): пауза снята, меню паузы закрыто,
        /// отметка отката и отсчёт «Приготовиться» сброшены, таймер отсчёта остановлен, трекеры позы
        /// остановки сброшены.</summary>
        void ResetForNewRecord();

        /// <summary>Уход в библиотеку (RecordCardFeature.BackToLibrary): ожидание начальной позы и режим
        /// показа закрыты, меню паузы и экраны ракурсов закрыты, таймер отсчёта остановлен.</summary>
        void LeaveToPreGame();

        /// <summary>Показ начался (MediaFeature.StartPreview): финал, меню, отсчёт и трекеры позы
        /// сброшены, носитель с нуля, режим показа включён.</summary>
        void BeginPreview();

        /// <summary>Показ кончился (MediaFeature.EndPreview): режим показа выключен.</summary>
        void PreviewEnded();

        /// <summary>Носитель открылся после смены ракурса (окно, MediaOpened, ветка pendingRestore):
        /// пауза снята или поставлена по resume; media.Play()/Pause() остаются в обработчике.</summary>
        void ResumeOrHold(bool resume);

        /// <summary>Носитель открылся в ожидании (окно, MediaOpened, ветка ожидания): пауза под
        /// ожидание начальной позы или экран показа; true — носитель держится на нуле.
        /// Экран показа (stage PreGame и экран PreviewOffer/PreviewDone) считает окно.</summary>
        bool HoldAtZero(bool previewScreenOpen);

        /// <summary>Кнопка «Плей/Пауза» и игровое оформление по флагам хода (S102): носители
        /// после смены носителей и карточка после смены состояния (T111f5b3-2).</summary>
        void UpdatePlayButton();

        /// <summary>Старт попытки (S66): «Старт» карточки и «Сразу танцевать» (T111f5b3-2).</summary>
        void StartAttempt();

        /// <summary>Спрятать финальную карточку (T20): повтор и «К трекам» (T111f5b3-2).</summary>
        void HideFinalOverlay();

        /// <summary>Пересчитать интервалы позы остановки: загрузка записи и смена скорости
        /// (контракт «Замер по каталогу»; T111f5b3-2).</summary>
        void RecomputeStopPoseIntervals();

        /// <summary>Рестарт с нуля (S102): носитель, счётчики и кнопка (T111f5b3-2).</summary>
        void RestartFromZero();

        /// <summary>Закрыть экраны ракурсов паузы (S148, T109le): зовёт область ракурсов
        /// (T111f5b3-2).</summary>
        void ClosePauseCameraScreens();

        /// <summary>Сброс калибровки тела при смене профиля (S67; T111f5b3-2).</summary>
        void ResetBodyCalibration();
    }

    /// <summary>Часы трека окна (StopwatchLike — закрытый вложенный тип окна): ровно те члены,
    /// которые перенесённый код зовёт (замер T111f5b2: SetRate у musicTailClock — 3, Restart
    /// у fallbackClock — 2; образец IRecordCardClock). Окно отдаёт адаптеры над вложенным классом
    /// (MainWindow.Play.cs), тип окна фиче не виден.</summary>
    internal interface IAttemptClock
    {
        /// <summary>Сменить коэффициент скорости часов без скачка времени.</summary>
        void SetRate(double rate);

        /// <summary>Часы с нуля.</summary>
        void Restart();
    }

    /// <summary>Личное состояние человека (UserBody — закрытый вложенный тип окна): ровно те члены,
    /// которые перенесённый код читает и пишет (замер поиском T111f5b2, таблица в отчёте задачи).
    /// Окно отдаёт адаптер над вложенным классом (MainWindow.Play.cs).</summary>
    internal interface IAttemptBody
    {
        HeadingUnwrapper Heading { get; }
        bool Calibrated { get; set; }
        DateTime? CalibStart { get; set; }
        long LastCalibUs { get; set; }
        IReadOnlyDictionary<string, LimbLengths>? Bones { get; set; }
        double CalibLegM { get; set; }
        List<double> ArmLU { get; }
        List<double> ArmLL { get; }
        List<double> ArmRU { get; }
        List<double> ArmRL { get; }
        List<double> LegLU { get; }
        List<double> LegLL { get; }
        List<double> LegRU { get; }
        List<double> LegRL { get; }
        TrialScorer? Scorer { get; set; }
        TrialScore? LastScore { get; set; }
        double LastScoredT { get; set; }

        /// <summary>Попытка в ходу (trial-history, раздел 2): фича только поднимает, читают окно и карточка.</summary>
        bool AttemptOpen { set; }

        double CoverageSum { get; set; }
        int CoverageCount { get; set; }

        /// <summary>Кадр последнего тика кода игрока: его же кормится распознавание позы остановки.</summary>
        CanonicalFrame? LastFrame { get; set; }
    }

    /// <summary>Игрок пары (PlayerRun — закрытый вложенный тип окна): ровно те члены, которые
    /// перенесённый код читает (замер T111f5b2; записей нет — состав и личные поля пары ведёт окно).
    /// Окно отдаёт адаптеры над вложенным классом (MainWindow.Play.cs).</summary>
    internal interface IAttemptDuoRun
    {
        string Name { get; }
        TrialScore? LastScore { get; }
        double CoverageSum { get; }
        int CoverageCount { get; }
        CanonicalFrame? LastFrame { get; }
    }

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
        private readonly SessionJournal? journal;
        private readonly MediaElement media;
        private readonly MediaElement media2;
        private readonly MediaElement speedMedia;
        private readonly FrameFollower follower;
        private readonly PlayerPicker playerPicker;
        private readonly IAttemptBody soloBody;
        private readonly IAttemptDuoRun[] duoPlayers;
        private readonly StopPoseTracker[] stopPoseTrackers;
        private readonly StopPoseParams stopPoseParams;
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
        private bool paused; // флаги хода танца с T111f3-lite живут здесь (владелец — эта фича), не в окне
        private bool previewMode;
        private bool resumeCountdown;
        private bool stopPoseRollback;
        private bool startGate;
        private bool mediaOk => host.MediaOk;
        private bool media2Ok => host.Media2Ok;
        private bool videoOk => host.VideoOk;
        private int countdownRemaining;
        private bool finalShown;
        private bool pauseMenuOpen;
        private bool musicEnded { get => host.MusicEnded; set => host.MusicEnded = value; }
        private double speedFactor => host.SpeedFactor;
        private int mediaGeneration { get => host.MediaGeneration; set => host.MediaGeneration = value; }
        private string? currentMusicFile => host.CurrentMusicFile;
        private string? speedSoundFile => host.SpeedSoundFile;
        private bool speedSoundOpened { get => host.SpeedSoundOpened; set => host.SpeedSoundOpened = value; }
        private double speedSoundStep => host.SpeedSoundStep;
        private DateTime speedSoundAppliedUtc { set => host.SpeedSoundAppliedUtc = value; }
        private string? speedSoundPendingSource { set => host.SpeedSoundPendingSource = value; }
        private DateTime restartClockGuardUtc { get => host.RestartClockGuardUtc; set => host.RestartClockGuardUtc = value; }
        private DateTime restartClockStartUtc { get => host.RestartClockStartUtc; set => host.RestartClockStartUtc = value; }
        private int restartClockFixes { get => host.RestartClockFixes; set => host.RestartClockFixes = value; }
        private System.Diagnostics.Stopwatch restartDiagClock => host.RestartDiagClock;
        private int restartDiagRun { get => host.RestartDiagRun; set => host.RestartDiagRun = value; }
        private List<string> restartDiagLines => host.RestartDiagLines;
        private IAttemptClock musicTailClock => host.MusicTailClock;
        private IAttemptClock fallbackClock => host.FallbackClock;
        private int countdownIndex => host.CountdownIndex;
        private string? currentCamera => host.CurrentCamera;
        private int viewCount => host.ViewCount;
        private string secondViewCamera => host.SecondViewCamera;
        private double floorYm { get => host.FloorYm; set => host.FloorYm = value; }
        private object floorYSync => host.FloorYSync;
        private double? rawFloorY { get => host.RawFloorY; set => host.RawFloorY = value; }
        private List<double> floorAnkleHeights => host.FloorAnkleHeights;
        private bool ankleReady { get => host.AnkleReady; set => host.AnkleReady = value; }
        private double ankleFloorYm { get => host.AnkleFloorYm; set => host.AnkleFloorYm = value; }
        private long lastFloorSampleUs { get => host.LastFloorSampleUs; set => host.LastFloorSampleUs = value; }
        private FloorSource floorSource { get => host.FloorSource; set => host.FloorSource = value; }
        private TrialParams trialParams => host.TrialParams;
        private CanonicalFrame? stopPoseDemoFrame { get => host.StopPoseDemoFrame; set => host.StopPoseDemoFrame = value; }
        private double stopPoseStartClock { get => host.StopPoseStartClock; set => host.StopPoseStartClock = value; }
        private IReadOnlyList<(double FromSec, double ToSec)> stopPoseIntervals { get => host.StopPoseIntervals; set => host.StopPoseIntervals = value; }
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
        private List<double> calArmLU => soloBody.ArmLU;
        private List<double> calArmLL => soloBody.ArmLL;
        private List<double> calArmRU => soloBody.ArmRU;
        private List<double> calArmRL => soloBody.ArmRL;
        private List<double> calLegLU => soloBody.LegLU;
        private List<double> calLegLL => soloBody.LegLL;
        private List<double> calLegRU => soloBody.LegRU;
        private List<double> calLegRL => soloBody.LegRL;
        private DateTime? calibStart { get => soloBody.CalibStart; set => soloBody.CalibStart = value; }
        private long lastCalibUs { get => soloBody.LastCalibUs; set => soloBody.LastCalibUs = value; }
        private bool calibrated { get => soloBody.Calibrated; set => soloBody.Calibrated = value; }
        private IReadOnlyDictionary<string, LimbLengths>? userBones { get => soloBody.Bones; set => soloBody.Bones = value; }
        private double userLegM { get => soloBody.CalibLegM; set => soloBody.CalibLegM = value; }

        // --- состояние области (перенесено из MainWindow.cs: строки полей одной области удалены
        // из главного файла окна; поле переезжает, если его пользователи — только файлы этой
        // области и инициализатор не зависит от членов окна) ---
        private double finalDurationSec; // длительность трека, ClockSeconds на момент MediaEnded
        private DateTime? lastUserSeen;
        private double livePose01;   // мгновенный процент позы для HUD паузы (S22), пересчёт каждый кадр
        private bool livePoseValid;  // гейт покрытия для «поза: NN%» (T14/P0.4): ниже — «поза: —»
        private double stopPoseWallSec;             // реальное время тиков: удержание позы не зависит от скорости трека
        private DateTime stopPoseLastTickUtc = DateTime.MinValue;
        private readonly DateTime?[] startGateReadySince = { null, null }; // с какого мгновения игрок непрерывно в позе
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

        // калибровка: медианы длин костей по первым секундам живого скелета, потом фиксированы
        private const double CalibrationSeconds = 5.0;

        /// <summary>Имена конечностей для подсказки (specs/player/trial-labels.md): плечо и
        /// предплечье одной руки, бедро и голень одной ноги — одно имя; индексы — порядок
        /// CanonicalFrame.BoneNames.</summary>
        private static readonly (string Name, int[] Bones)[] StartGateLimbs =
        {
            ("Правая рука", new[] { 1, 3 }), // uArmR, lArmR
            ("Левая рука", new[] { 0, 2 }), // uArmL, lArmL
            ("Правая нога", new[] { 5, 7 }), // thighR, shinR
            ("Левая нога", new[] { 4, 6 }), // thighL, shinL
        };

        /// <summary>Надпись, когда человека нет в кадре или его костей меньше минимума (S104, словарь).</summary>
        private const string StartGateNoPersonHint = "Войдите в кадр целиком";

        /// <summary>Конструктор фичи только запоминает переданное (шаблон выноса, п. 2); контролы
        /// вида не передаются (T111f5e): показ — через IAttemptView.</summary>
        public AttemptFeature(IAttemptHost host,
            IAttemptView game,
            SessionJournal? journal,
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
            Func<ISceneActions> scene)
        {
            this.host = host;
            this.game = game;
            this.journal = journal;
            this.media = media;
            this.media2 = media2;
            this.speedMedia = speedMedia;
            this.follower = follower;
            this.playerPicker = playerPicker;
            this.soloBody = soloBody;
            this.duoPlayers = duoPlayers;
            this.stopPoseTrackers = stopPoseTrackers;
            this.stopPoseParams = stopPoseParams;
            this.countdownTimer = countdownTimer;
            this.cardFactory = card;
            this.mediaFactory = mediaActions;
            this.historyFactory = history;
            this.loginFactory = login;
            this.viewsFactory = views;
            this.sceneFactory = scene;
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
        /// null — кадра не было.
        /// </summary>
        internal TrialComparison? StepUserBody(IAttemptBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score = true)
        {
            userFrame = null;
            body.LastFrame = null; // кадра в этом тике может не быть: поза остановки не держится на застывшем кадре
            if (readyFrame != null)
            {
                // демонстрация: готовый канонический кадр напрямую в код игрока, калибровка и пол не нужны
                userFrame = readyFrame;
            }
            else
            {
                if (pose == null || lengths == null || track == null)
                {
                    return null;
                }

                CollectCalibration(body, lengths, deviceTimeUs);
                CollectFloorSample(pose, deviceTimeUs); // пол общий на кадр: дедуп по времени кадра
                var legM = body.Calibrated && body.CalibLegM > 0 ? body.CalibLegM : profileLegM; // без своей калибровки — нога профиля (S61, T72b)
                userFrame = Canonicalizer.ToCanonical(pose, body.Bones, legM, floorYm, body.Heading);
            }

            body.LastFrame = userFrame; // кадр последнего тика — распознаванию позы остановки

            // скоринг по часам видео, раз на новый момент времени (пауза не копит историю);
            // score false — показ (S106, T109o2): подсчёт отключён, попытка в ходу не поднимается
            if (score && body.Scorer != null && !paused && !(Math.Abs(t - body.LastScoredT) < 1e-9))
            {
                body.LastScore = body.Scorer.Update(t, userFrame);
                body.LastScoredT = t;
                body.AttemptOpen = true;                     // попытка в ходу (trial-history, раздел 2): первый оценённый кадр
                body.CoverageSum += body.LastScore.Coverage; // среднее покрытие за трек для финала (T20):
                body.CoverageCount++;                        // TrialScore.Coverage — покрытие последнего кадра
            }

            // краска костей: сравнение на применённом сдвиге скорера; на паузе сдвиг заморожен
            // (новый поиск не делается, S22) — эталон сэмплируется на застывший момент t - shift
            var shift = body.LastScore?.ShiftSec ?? 0;
            return TrialComparer.Compare(track!.Sample(t - shift), userFrame);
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
            calibrated = false;
            calibStart = null;
            lastCalibUs = -1;
            userBones = null;
            userLegM = 0;
            calArmLU.Clear(); calArmLL.Clear(); calArmRU.Clear(); calArmRL.Clear();
            calLegLU.Clear(); calLegLL.Clear(); calLegRU.Clear(); calLegRL.Clear();
            lock (floorYSync)
            {
                rawFloorY = null;
            }
            floorAnkleHeights.Clear();
            ankleReady = false;
            ankleFloorYm = 0;
            lastFloorSampleUs = -1;
            floorSource = FloorSource.Estimating;
            floorYm = 0;
            if (track != null)
            {
                ghostLen = GhostLengths.FromLeg(track.LegLengthM);
                game.SetGhostLengths(ghostLen);
            }
        }


        /// <summary>Пока не откалибровано: копим длины костей реконструктора (раз на кадр); после CalibrationSeconds считаем медианы и фиксируем. Личное состояние человека — body (T107d).</summary>
        internal void CollectCalibration(IAttemptBody body, IReadOnlyDictionary<string, LimbLengths> lengths, long deviceTimeUs)
        {
            if (body.Calibrated || deviceTimeUs == body.LastCalibUs)
            {
                return;
            }

            body.LastCalibUs = deviceTimeUs;
            body.CalibStart ??= DateTime.UtcNow;
            if (lengths.TryGetValue("ArmLeft", out var al))
            {
                body.ArmLU.Add(al.Upper);
                body.ArmLL.Add(al.Lower);
            }

            if (lengths.TryGetValue("ArmRight", out var ar))
            {
                body.ArmRU.Add(ar.Upper);
                body.ArmRL.Add(ar.Lower);
            }

            if (lengths.TryGetValue("LegLeft", out var ll))
            {
                body.LegLU.Add(ll.Upper);
                body.LegLL.Add(ll.Lower);
            }

            if (lengths.TryGetValue("LegRight", out var lr))
            {
                body.LegRU.Add(lr.Upper);
                body.LegRL.Add(lr.Lower);
            }

            if (body.CalibStart.HasValue && (DateTime.UtcNow - body.CalibStart.Value).TotalSeconds < CalibrationSeconds)
            {
                return;
            }

            var uArm = Median(body.ArmLU, body.ArmRU);
            var lArm = Median(body.ArmLL, body.ArmRL);
            var thigh = Median(body.LegLU, body.LegRU);
            var shin = Median(body.LegLL, body.LegRL);
            if (thigh <= 0 || shin <= 0)
            {
                // вырожденное окно (ноги не выучились): собираем заново, остаёмся на длинах эталона
                body.CalibStart = DateTime.UtcNow;
                body.LastCalibUs = -1;
                body.ArmLU.Clear(); body.ArmLL.Clear(); body.ArmRU.Clear(); body.ArmRL.Clear();
                body.LegLU.Clear(); body.LegLL.Clear(); body.LegRU.Clear(); body.LegRL.Clear();
                return;
            }

            body.Calibrated = true;

            body.CalibLegM = thigh + shin;
            var dict = new Dictionary<string, LimbLengths>();
            if (uArm > 0 && lArm > 0)
            {
                dict["ArmLeft"] = new LimbLengths(uArm, lArm);
                dict["ArmRight"] = new LimbLengths(uArm, lArm);
            }

            dict["LegLeft"] = new LimbLengths(thigh, shin);
            dict["LegRight"] = new LimbLengths(thigh, shin);
            body.Bones = dict;
            if (ReferenceEquals(body, soloBody))
            {
                // соло: длины призрака следуют за калибровкой человека, как раньше; в игре вдвоём
                // центральный призрак эталона от калибровки игроков не зависит (зоны — T107e)
                ghostLen = GhostLengths.FromLeg(body.CalibLegM);
                ghostLen.UpperArm = uArm > 0 ? uArm : ghostLen.UpperArm;
                ghostLen.LowerArm = lArm > 0 ? lArm : ghostLen.LowerArm;
                game.SetGhostLengths(ghostLen);
            }
        }


        /// <summary>Медиана объединения левой и правой конечности.</summary>
        internal static double Median(List<double> a, List<double> b)
        {
            var all = new List<double>(a.Count + b.Count);
            all.AddRange(a);
            all.AddRange(b);
            if (all.Count == 0)
            {
                return 0;
            }

            all.Sort((x, y) => x.CompareTo(y));
            return all.Count % 2 == 1 ? all[all.Count / 2] : 0.5 * (all[(all.Count / 2) - 1] + all[all.Count / 2]);
        }


        internal void UpdateHud(double t)
        {
            var inv = CultureInfo.InvariantCulture;
            var timeLine = "Время: " + TimeSpan.FromSeconds(t).ToString(@"mm\:ss", inv);
            var floorLine = FloorHudLine(inv); // S15: оценка пола или «оцениваю»
            if (opts.NoSensor || session == null)
            {
                // S30: пол здесь не оценивается — строки «пол: оцениваю» нет
                game.SetHud("без сенсора" + Environment.NewLine + timeLine);
                return;
            }

            var seen = lastUserSeen.HasValue && (DateTime.UtcNow - lastUserSeen.Value).TotalSeconds <= 1.0;
            var legLine = LegHudLine(inv, seen); // T18: статус калибровки ног, только при видимом пользователе
            var score = lastScore;
            if (!seen || score == null)
            {
                game.SetHud("не вижу" + Environment.NewLine + timeLine + Environment.NewLine + floorLine
                    + (legLine == null ? "" : Environment.NewLine + legLine));
                return;
            }

            if (paused)
            {
                // S22: пауза — режим подгонки позы. Бегущий процент заменён крупной строкой мгновенного
                // процента позы по текущему кадру (сдвиг заморожен с момента паузы); ниже гейта покрытия —
                // «поза: —». Остальные строки (итог, грубые, время, пол) остаются на замороженных значениях.
                var poseText = livePoseValid ? (livePose01 * 100).ToString("0", inv) + "%" : "—";
                var poseLine = "поза: " + poseText + Environment.NewLine;
                var totalLine = "Итог: " + (score.Total01 * 100).ToString("0", inv) + "%" + Environment.NewLine;
                var errorsLine = "Грубые: " + score.Errors.ToString(inv) + Environment.NewLine;
                game.SetPauseHud(poseLine, totalLine, errorsLine, timeLine + Environment.NewLine, floorLine, legLine);
                return;
            }

            game.SetHud("Бегущий: " + (score.Running01 * 100).ToString("0", inv) + "%   Итог: " + (score.Total01 * 100).ToString("0", inv) + "%" + Environment.NewLine
                + "Грубые: " + score.Errors.ToString(inv) + "   Покрытие: " + (score.Coverage * 100).ToString("0", inv) + "%" + Environment.NewLine
                + "Сдвиг: " + score.ShiftSec.ToString("0.00", inv) + " с   " + timeLine + Environment.NewLine
                + floorLine
                + (legLine == null ? "" : Environment.NewLine + legLine));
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

            game.SetTime(t, duration);
            var score = lastScore;
            game.SetScore(!opts.NoSensor && session != null && score != null,
                    score?.Running01 ?? 0, score?.Total01 ?? 0, score?.Errors ?? 0);
            game.SetPlaying(!paused);
            game.SetPaused(paused);
            game.SetSpeed(speedFactor);
            game.SetZoom(Math.Round(game.ZoomValue, 1));
        }


        /// <summary>Статус калибровки длин ног в HUD (T18, аудит P1.7): сенсор жив и пользователь виден —
        /// пока !calibrated строка «нога: калибрую N с» (N = прошло из CalibrationSeconds по calibStart;
        /// перезапуск вырожденного окна сбрасывает calibStart — счёт снова с нуля), после —
        /// «нога: X.XX м, готово» (userLegM, фактически откалиброванная длина ноги).
        /// Без сенсора или без видимого пользователя строки нет.</summary>
        internal string? LegHudLine(CultureInfo inv, bool seen)
        {
            if (opts.NoSensor || session == null || !seen)
            {
                return null;
            }

            if (!calibrated)
            {
                if (!calibStart.HasValue)
                {
                    return null;
                }

                var elapsed = (int)(DateTime.UtcNow - calibStart.Value).TotalSeconds;
                if (elapsed < 0)
                {
                    elapsed = 0;
                }

                if (elapsed > (int)CalibrationSeconds)
                {
                    elapsed = (int)CalibrationSeconds;
                }

                return "нога: калибрую " + elapsed.ToString(inv) + " с";
            }

            return "нога: " + userLegM.ToString("0.00", inv) + " м, готово";
        }


        /// <summary>Экраны ракурсов на паузе (S146, S148, T109le): окно отдаёт состояние
        /// ракурсов карточки (доступные положения, выбранное, число ракурсов, второй) и
        /// открывает экран положений — те же ряды, что на карточке записи. Зовут меню паузы
        /// («Ракурс») и кнопка ракурса «◉» нижней полосы. Экраны живут только на паузе
        /// (S103, T109le3): во время танца «◉» сначала ставит паузу с меню тем же путём,
        /// что клавиша паузы (без отката позы остановки), в ожидании начальной позы и во
        /// время отсчётов экран не открывается.</summary>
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
                TogglePlay(); // «◉» во время танца ставит паузу с меню, как клавиша паузы, без отката (S103, T109le3)
                if (!paused)
                {
                    return; // пауза не встала (носитель не открыт): экраны открываются только на паузе (S103, T109le3)
                }
            }

            game.SetPauseCameraScreens(CardViewCameras(), CameraNumber(currentCamera), viewCount, CameraNumber(secondViewCamera));
            game.OpenPauseCamera();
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
        /// если оно было открыто; зовут выбор положения, «нет» головой и уход из записи.</summary>
        internal void ClosePauseCameraScreens()
        {
            game.ClosePauseCameraScreens();
        }


        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Продолжение идёт одним путём с «Продолжить» меню (S102): пауза,
        /// поставленная позой остановки, — откат на момент начала позы и отсчёт «Приготовиться»
        /// (ResumeFromPause); пауза без позы — с места, без отката и без отсчёта. На финале и
        /// на конце трека прежний путь TogglePlay: Space там рестартует с нуля (T20).</summary>
        internal void PlayOrResume()
        {
            if (paused && !finalShown)
            {
                ResumeFromPause();
            }
            else
            {
                TogglePlay();
            }
        }


        /// <summary>Меню паузы (S103): открыть или закрыть. Открывается на любой паузе трека;
        /// отметка отката задаётся отдельно (только у паузы позой остановки, S102). При открытии
        /// строка подсказки получает свой текст паузы, без «и назад» (S148, T110y1b).</summary>
        internal void SetPauseMenu(bool open)
        {
            pauseMenuOpen = open;
            if (open)
            {
                game.SetPauseMenuHint(host.MenuHintText); // свой текст паузы, без «и назад» (S148, T110y1b)
            }

            game.SetPauseMenu(open);
        }


        /// <summary>
        /// «Продолжить» в меню паузы (S102, S103): с отметкой отката — носитель ставится на момент
        /// начала позы (для видео media.Position; для музыки тем же путём, что перемотка, с
        /// закрытием окна защиты часов, specs/player/trial-sound.md, раздел 4), затем короткий
        /// отсчёт 3 секунды «Приготовиться» и продолжение; отметка снимается. Без отметки —
        /// продолжение с места паузы, как раньше.
        /// </summary>
        internal void ResumeFromPause()
        {
            if (startGate)
            {
                return; // ожидание начальной позы (S104): «продолжить» не работает, трек ждёт позу
            }
            if (!paused || finalShown || countdownRemaining > 0)
            {
                return; // продолжение — только с паузы трека без отсчёта и без итога
            }

            if (!stopPoseRollback)
            {
                TogglePlay();
                return;
            }

            stopPoseRollback = false; // отметка снимается (S102)
            var target = Math.Max(0.0, stopPoseStartClock);
            if (mediaOk)
            {
                media.Position = TimeSpan.FromSeconds(target);
                if (viewCount == 2 && media2Ok)
                {
                    media2.Position = TimeSpan.FromSeconds(target); // откат действует на оба вида (S131, T109zb)
                }

                if (!videoOk)
                {
                    // пользовательская перемотка обязана закрывать окно защиты часов (trial-sound.md,
                    // раздел 4): иначе защита вернёт носитель с точки отката на линию от нуля
                    restartClockGuardUtc = DateTime.MinValue;
                }
            }

            RestartDiag("продолжить-откат", "clock=" + Pos() + "s");
            SetPauseMenu(false); // меню уходит, идёт отсчёт «Приготовиться»
            ClosePauseCameraScreens(); // экраны ракурсов паузы тоже (T109le)
            resumeCountdown = true;
            countdownRemaining = 3;
            game.SetCountdown(countdownRemaining);
            game.SetCountdownOverlay(uiMode != UiMode.Game); // в игре отсчёт рисует игровой слой
            game.ShowCountdown(countdownRemaining);
            game.ShowPrepare("Приготовиться");
            countdownTimer.Stop(); // повторное «Продолжить» во время отсчёта перезапускает отсчёт
            countdownTimer.Start();
        }


        internal void TogglePlay(bool fromStopPose = false)
        {
            if (!mediaOk)
            {
                return;
            }

            if (startGate || previewMode)
            {
                return; // ожидание начальной позы (S104) и показ (S106): пуск и пауза не работают
            }

            if (paused && resumeCountdown)
            {
                return; // отсчёт «Приготовиться» не перебивается паузой-продолжением (S102): по его конце TogglePlay сам продолжит
            }

            if (paused)
            {
                stopPoseRollback = false; // продолжение без «Продолжить» с отката: отметку снимает любой пуск
                SetPauseMenu(false);
                ClosePauseCameraScreens(); // продолжение закрывает экраны ракурсов паузы (T109le)

                // конец файла музыки (S4, T98c): продолжение пускает часы трека с места конца файла;
                // сам носитель остаётся на конце — Play() с конца сразу даёт MediaEnded и сбросил бы часы.
                // Итоговый экран не трогаем: Space на итоге ведёт в ветку IsAtEnd (рестарт с нуля)
                if (musicEnded && !finalShown)
                {
                    musicTailClock.SetRate(speedFactor);
                    paused = false;
                    UpdatePlayButton();
                    return;
                }

                // после MediaEnded Play() продолжает с конца и сразу кончается: начинаем с нуля
                // (порог и сравнение с NaturalDuration — в MediaQuirks.IsAtEnd, T23)
                if (MediaQuirks.IsAtEnd(media.Position, media.NaturalDuration))
                {
                    RestartFromZero();
                    return;
                }

                media.Play();
                paused = false;
                if (viewCount == 2 && media2Ok)
                {
                    media2.Position = media.Position; // продолжение с места паузы для обоих видов (S131)
                    media2.Play();
                }

                if (speedSoundFile != null && speedSoundOpened)
                {
                    // продолжение действует на оба (T106b): второй сразу на время трека и играется
                    var expectedResume = ClockSeconds() / speedSoundStep;
                    speedMedia.Position = TimeSpan.FromSeconds(Math.Max(0.0, expectedResume));
                    RestartDiag("продолжение", "ожидаемая=" + expectedResume.ToString("0.000", CultureInfo.InvariantCulture));
                    speedMedia.Play();
                }
            }
            else
            {
                stopPoseRollback = fromStopPose; // отметка отката только у паузы позой остановки (S102)
                media.Pause();
                paused = true;
                if (viewCount == 2 && media2Ok)
                {
                    media2.Pause(); // пауза действует на оба вида (S131, T109zb)
                }

                if (speedSoundFile != null)
                {
                    speedMedia.Pause(); // пауза действует на оба (T106b)
                }

                if (musicEnded)
                {
                    musicTailClock.SetRate(0); // пауза останавливает и часы после конца файла (S4, T98c)
                }

                SetPauseMenu(true); // меню паузы открывается на любой паузе трека (S103)
                ClosePauseCameraScreens(); // постановка паузы закрывает экраны ракурсов, если были открыты (S103, T109le3: клавиша, кнопка и поза остановки при открытом экране)
            }

            UpdatePlayButton();
        }


        /// <summary>Текст кнопки плей/пауза всегда синхронен состоянию (кнопка и Space меняют одно и то же).</summary>
        internal void UpdatePlayButton()
        {
            game.SetPlayButton(paused);
            game.SetPlaying(!paused);
            game.SetPaused(paused);
        }


        /// <summary>
        /// Конец носителя (specs/player/trial-sound.md, раздел 3, T91): пауза и итоговый экран одним
        /// путём для конца видео (MediaEnded) и конца движения у музыки (тик окна). Пауза ставится
        /// явно: у музыки тик ловит конец движения раньше естественного конца файла; постановка на
        /// паузу законченного носителя (музыка короче движения, S4) ошибкой не является. У музыки,
        /// дошедшей до конца движения после конца файла, часы трека останавливаются вместе с носителем.
        /// </summary>
        internal void FinishPlayback()
        {
            journal?.Reason("конец трека"); // пауза и итог не от ввода (T110ad2, контракт «Явные причины»)
            if (previewMode)
            {
                EndPreview(done: true, sec: ClockSeconds()); // конец носителя останавливает показ (S106, T109o2)
                return;
            }

            journal?.Note("event", "попытка окончена"); // конец попытки (T110ad2)
            if (mediaOk && !paused)
            {
                media.Pause();
            }

            if (viewCount == 2 && media2Ok)
            {
                media2.Pause(); // конец: носитель стоит — второй вид на паузе (S131, T109zb)
            }

            if (speedSoundFile != null)
            {
                speedMedia.Pause(); // конец: носитель стоит — второй на паузе (T106b)
            }

            if (musicEnded)
            {
                musicTailClock.SetRate(0); // итог: часы трека стоят, как у видео на паузе (S4, T98c)
            }

            paused = true;
            finalDurationSec = ClockSeconds(); // длительность трека на конец (T20)
            AppendAttemptsForAll(done: true, sec: finalDurationSec); // оконченная попытка в историю (trial-history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            ClosePauseCameraScreens(); // конец трека закрывает экраны ракурсов: итог не остаётся под ними (S103, T109le3)
            ShowFinalOverlay(); // с оценкой — итоги (T20), без оценки — карточка «Трек закончен» (S28)
            UpdatePlayButton();
        }


        /// <summary>Полный отсчёт попытки заново (S14, T109m5): число секунд из «Отсчёт», текст и
        /// кольцо с полного значения, таймер перезапускается — тики прежнего отсчёта не долетают.</summary>
        internal void RestartAttemptCountdown()
        {
            var idx = countdownIndex;
            countdownRemaining = idx == 0 ? 3 : idx == 1 ? 4 : 5;
            game.SetCountdown(countdownRemaining);
            game.SetCountdownOverlay(uiMode != UiMode.Game); // в игре отсчёт рисует игровой слой
            game.ShowCountdown(countdownRemaining);
            countdownTimer.Stop(); // старые тики прежнего отсчёта не долетают (T109m5)
            countdownTimer.Start();
        }


        /// <summary>Попытка (S14): пауза видео и обратный отсчёт 3-5 с поверх сцены; по нулю рестарт с нуля (скорер тоже сбрасывается).
        /// Кнопка «Старт» финального экрана (T20) идёт сюда же: оверлей прячится до отсчёта.</summary>
        internal void StartAttempt()
        {
            journal?.Note("event", "попытка: " + (track != null ? opts.Seq : "без записи")
                + ", игроки " + AttemptPlayersText()); // начало попытки (T110ad2, контракт «Явные причины»)
            HideFinalOverlay(); // T20: новый заход — финального экрана быть не должно
            SetPauseMenu(false); // старт попытки закрывает меню паузы (S103)
            ClosePauseCameraScreens(); // и экраны ракурсов паузы (T109le)
            stopPoseRollback = false; // попытка начнётся с нуля: отметка отката не нужна (S102)
            resumeCountdown = false; // старт попытки перебивает отсчёт «Приготовиться», если шёл
            game.ShowPrepare(null);
            if (mediaOk && !paused)
            {
                media.Pause();
                paused = true;
                UpdatePlayButton();
            }

            if (viewCount == 2 && media2Ok)
            {
                media2.Pause(); // старт попытки: носитель на паузе — оба вида стоят (S131)
            }

            if (speedSoundFile != null)
            {
                speedMedia.Pause(); // старт попытки: носитель на паузе — и второй (T106b)
            }

            if (StartGateWanted())
            {
                // Начало через ожидание начальной позы (S104, T109n): носитель на нуле и стоит,
                // отсчёт попытки начнётся после того, как поза track.Sample(0) удержана;
                // без сенсора ожидания нет — обычный отсчёт, как раньше (S105)
                RestartFromZero(viaStartGate: true);
                return;
            }

            RestartAttemptCountdown(); // повторный клик во время отсчёта перезапускает отсчёт
        }


        internal void CountdownTick()
        {
            countdownRemaining--;
            if (countdownRemaining > 0)
            {
                game.SetCountdown(countdownRemaining);
                game.ShowCountdown(countdownRemaining);
                return;
            }

            countdownTimer.Stop();
            journal?.Reason("часы: отсчёт"); // возобновление и рестарт по нулю отсчёта — не ввод (T110ad2, контракт «Явные причины»)
            game.SetCountdownOverlay(false); // отсчёт кончился: оверлей скрыт
            game.ShowCountdown(null);
            if (resumeCountdown)
            {
                resumeCountdown = false;
                game.ShowPrepare(null);
                TogglePlay(); // конец отсчёта «Приготовиться»: продолжение с места отката (S102)
                return;
            }

            RestartFromZero();
        }


        /// <summary>
        /// Финальный экран (T20, аудит P1.9): с оценкой — «Трек пройден», итоговый процент (Total01,
        /// крупно), грубые ошибки, среднее покрытие за трек (TrialScore.Coverage — последний кадр,
        /// поэтому среднее копится по оценённым кадрам) и длительность (ClockSeconds на момент
        /// MediaEnded). Без оценки (lastScore null: --no-sensor, сенсор не видел танцора) — карточка
        /// «Трек закончен» с подсказкой, что делать дальше (S28): в игре «Подключите сенсор, чтобы
        /// получить оценку» и пояснение про «Старт» и «К трекам» (specs/player/trial-labels.md,
        /// раздел 5), в отладке тексты прежние.
        /// </summary>
        internal void ShowFinalOverlay()
        {
            if (DuoAttemptOn())
            {
                ShowFinalOverlayDuo(); // итог вдвоём: две колонки (trial-duel, T107d)
                return;
            }

            game.SetFinalLayout(false); // вариант вдвоём не показывать (T107d)
            var score = lastScore;
            var isGame = uiMode == UiMode.Game;
            string title, total, stats;
            double totalFontSize;
            if (score == null)
            {
                title = "Трек закончен";
                if (isGame)
                {
                    total = "Подключите сенсор, чтобы получить оценку";
                    totalFontSize = 32; // длинное пояснение: размер итога 88 не влезает в экран
                    stats = "«Старт» запускает попытку с отсчётом, «К трекам» ведёт в библиотеку.";
                }
                else
                {
                    total = "без оценки";
                    totalFontSize = 40;
                    stats = "Сенсор не видел танцора, итог не накоплен." + Environment.NewLine
                        + "«Старт» или Space: попытка заново.";
                }
            }
            else
            {
                title = "Трек пройден";
                totalFontSize = 72;
                var inv = CultureInfo.InvariantCulture;
                total = (score.Total01 * 100).ToString("0", inv) + "%";
                var coverage = coverageCount > 0 ? coverageSum / coverageCount : score.Coverage;
                stats = "Грубые ошибки: " + score.Errors.ToString(inv) + Environment.NewLine
                    + "Покрытие: " + (coverage * 100).ToString("0", inv) + "%" + Environment.NewLine
                    + "Длительность: " + TimeSpan.FromSeconds(finalDurationSec).ToString(@"mm\:ss", inv);
            }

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


        /// <summary>
        /// Итог игры вдвоём (trial-duel, раздел 4 «Итог», T107d): две колонки — в каждой имя
        /// игрока, «Трек пройден» (или «Трек закончен»), итог в процентах, грубые ошибки и
        /// покрытие (среднее по накопителям игрока); у игрока без оценки «Игрока не видели»;
        /// длительность общая. Отладочная карточка показывает те же две колонки. Шрифты и
        /// отступы — те же, что у карточки итога одиночной игры.
        /// </summary>
        internal void ShowFinalOverlayDuo()
        {
            var inv = CultureInfo.InvariantCulture;
            var isGame = uiMode == UiMode.Game;
            var columns = new List<GameChrome.DuoFinalColumn>(2);
            for (var i = 0; i < 2; i++)
            {
                var run = duoPlayers[i];
                var score = run.LastScore;
                var column = new GameChrome.DuoFinalColumn { Name = run.Name };
                if (score == null)
                {
                    column.Title = "Трек закончен";
                    column.Big = "Игрока не видели";
                }
                else
                {
                    column.Title = "Трек пройден";
                    column.Big = (score.Total01 * 100).ToString("0", inv) + "%";
                    var coverage = run.CoverageCount > 0 ? run.CoverageSum / run.CoverageCount : score.Coverage;
                    column.Stats = "Грубые ошибки: " + score.Errors.ToString(inv) + Environment.NewLine
                        + "Покрытие: " + (coverage * 100).ToString("0", inv) + "%";
                }

                columns.Add(column);
            }

            var duration = "Длительность: " + TimeSpan.FromSeconds(finalDurationSec).ToString(@"mm\:ss", inv);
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
        /// у «К трекам» финала (S66, T70); голосом «к трекам» зовёт его же.</summary>
        internal void FinalToTracks()
        {
            HideFinalOverlay();
            BackToLibrary();
        }


        /// <summary>Прятать финальный экран: повтор («Старт», R, Space на конце) и «К трекам»;
        /// смена ракурса оверлей сознательно не прячет (T20, решение ПМ).</summary>
        internal void HideFinalOverlay()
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
        /// идёт без гейта: он и есть пуск после ожидания.</summary>
        internal void RestartFromZero(bool viaStartGate = false)
        {
            if (previewMode)
            {
                return; // показ (S106, T109o2): «Сначала» в режиме показа не работает
            }

            // «Сначала» во время отсчёта (T109m5): перезапускает отсчёт попытки с полного значения —
            // трек стоит на нуле, тики прежнего отсчёта не долетают, по конце отсчёта пуск с нуля
            // ровно один; до правки устаревший тик звал RestartFromZero повторно посреди танца
            var duringCountdown = countdownTimer.IsEnabled;
            // Ожидание начальной позы (S104, T109n): носитель ставится на нуль и стоит, как в ветке
            // перезапущенного отсчёта, но вместо отсчёта — ожидание позы track.Sample(0)
            var gateHere = viaStartGate && StartGateWanted();
            var stoppedAtZero = duringCountdown || gateHere;
            if (opts.Regress != null)
            {
                // T106h: старт окна диагностики «Сначала» — состояние до каких-либо изменений
                restartDiagClock.Restart();
                restartDiagRun++;
                var dinv = CultureInfo.InvariantCulture;
                restartDiagLines.Add("диаг R#" + restartDiagRun.ToString(dinv) + " нажатие clock="
                    + ClockSeconds().ToString("0.000", dinv) + " mediaOk=" + mediaOk + " videoOk=" + videoOk
                    + " paused=" + paused + " musicEnded=" + musicEnded
                    + " speedOpened=" + speedSoundOpened + " speedStep=" + speedSoundStep.ToString("0.0", dinv)
                    + " mediaRatio=" + media.SpeedRatio.ToString("0.00", dinv));
            }

            AppendAttemptsForAll(done: false, sec: ClockSeconds()); // прерванная попытка до сброса оценки (trial-history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            HideFinalOverlay(); // T20: R, Space на конце, конец отсчёта попытки — финал прячет рестарт
            SetPauseMenu(false); // рестарт закрывает меню паузы (S103): паузы больше нет
            ClosePauseCameraScreens(); // и экраны ракурсов паузы (T109le)
            stopPoseRollback = false; // отметка отката живёт до «Продолжить»: рестарт её снимает
            resumeCountdown = false; // рестарт перебивает отсчёт «Приготовиться», если шёл
            game.ShowPrepare(null);
            ResetStopPoseTrackers(); // удержание позы начинается заново на новой попытке (S101)
            musicEnded = false; // рестарт с нуля снова играет музыку с начала (S4, T98c)
            ResetStartGateHold(); // удержание позы ожидания начинается заново (S104)
            startGate = gateHere; // рестарт и пуск по концу отсчёта гейт закрывают
            if (stoppedAtZero)
            {
                paused = true; // трек стоит на нуле до конца отсчёта (T109m5) или выхода из ожидания позы (T109n)
            }
            else
            {
                paused = false;
            }

            lastScore = null;
            lastScoredT = double.NaN;
            coverageSum = 0;
            coverageCount = 0;
            if (track != null)
            {
                scorer = new TrialScorer(track, trialParams);
            }

            userHeading.Reset(); // разворот взгляда живой позы (S39) начинается заново

            if (DuoAttemptOn())
            {
                // закрепление игроков по местам на попытке и их счётчики (trial-duel,
                // раздел 4 «Ход попытки», T107d); счётчики пары созданы выше по track
                StartDuoAttempt();
            }

            if (mediaOk)
            {
                if (stoppedAtZero)
                {
                    // Отсчёт перезапущен (T109m5) или началось ожидание позы (T109n): носитель
                    // на нуле и стоит, пуск одним вызовом сделает рестарт по концу отсчёта.
                    // Stop перед сбросом позиции — тот же квирк T23, что у рестарта после
                    // MediaEnded (отсчёт попытки может идти с конца)
                    media.Stop();
                    media.Position = TimeSpan.Zero;
                    if (viewCount == 2 && media2Ok)
                    {
                        media2.Stop(); // второй вид на нуле и стоит до конца отсчёта (T109zb, как media)
                        media2.Position = TimeSpan.Zero;
                    }

                    if (!videoOk)
                    {
                        // установка позиции закрывает окно защиты часов (trial-sound.md,
                        // раздел 4) — как пользовательская перемотка в ResumeFromPause
                        restartClockGuardUtc = DateTime.MinValue;
                    }
                }
                else if (videoOk)
                {
                    // Видео: Stop+Play (квирк T23: после MediaEnded рестарт требует Stop перед
                    // сбросом позиции). Переоткрытие у видео нестабильно (прогон media 06:00:
                    // носитель замирал на 0,021 с) и пере-вызывает MediaOpened, который снимает
                    // паузу гонкой с управлением; у видео Stop+Play стабилен месяцами регрессий
                    media.Stop();
                    media.Position = TimeSpan.Zero;
                    media.Play();
                    if (viewCount == 2 && media2Ok)
                    {
                        media2.Stop(); // «Сначала» действует на оба вида: тот же путь Stop+Play (S131, T109zb)
                        media2.Position = TimeSpan.Zero;
                        media2.Play();
                    }
                }
                else
                {
                    // Музыка: Stop+Play нестабилен сам по себе (прогоны T106b 05:44-05:57: носитель
                    // иногда оставался на нуле при «Сначала» с подготовленным звуком и на ступени) —
                    // надёжный путь тот же, что у сторожа музыки (T91): закрыть и открыть заново
                    var restartSource = media.Source;
                    media.Close();
                    RestartDiag("музыка-закрыта", string.Empty);
                    media.Source = restartSource;
                    media.Play();
                    // Защита часов трека (T106h): после переоткрытия на ступени не 1 носитель в
                    // первые доли секунды уводит позицию вперёд до ~ступени секунд (скорость
                    // звукового тракта — обратная ступени, пока не применится SpeedRatio).
                    // Окно защиты 2 с: позиция не должна опережать линию от нуля больше допуска.
                    restartClockGuardUtc = DateTime.UtcNow;
                    restartClockStartUtc = DateTime.MinValue;
                    restartClockFixes = 0;
                }

                if (speedSoundFile != null && speedSoundOpened)
                {
                    // «Сначала» действует на оба (T106b): второй тоже с нуля — тем же надёжным
                    // переоткрытием (Stop+Play у играющего элемента нестабилен, прогоны T106b)
                    speedMedia.Close();
                    RestartDiag("второй-закрыт", string.Empty);
                    speedSoundOpened = false;
                    speedSoundAppliedUtc = DateTime.UtcNow;
                    speedSoundPendingSource = speedSoundFile;
                }
            }
            else
            {
                if (currentMusicFile != null)
                {
                    // сторож останавливается: повторное открытие посреди попытки отбросило бы часы трека на ноль
                    mediaGeneration++;
                    SetStatus(uiMode == UiMode.Game
                        ? "Музыка не открылась. Попытка пойдёт без звука."
                        : "Музыка не открылась: " + currentMusicFile + ". Часы трека идут без музыки.");
                }

                fallbackClock.Restart();
            }

            if (gateHere)
            {
                // Отсчёт отменён: ожидание начальной позы (S104) — отсчёт попытки начнётся,
                // когда поза будет удержана (UpdateStartGateTick), тики прежнего не долетают
                countdownTimer.Stop();
                countdownRemaining = 0;
                game.SetCountdownOverlay(false); // ожидание позы: отсчёта нет, оверлей скрыт
                game.ShowCountdown(null);
            }
            else if (duringCountdown)
            {
                // Полный отсчёт попытки заново (T109m5): по его конце CountdownTick зовёт
                // RestartFromZero ещё раз — уже вне отсчёта, тот даёт единственный пуск с нуля
                RestartAttemptCountdown();
            }

            UpdatePlayButton();
        }

        /// <summary>
        /// Тик распознавания позы остановки (S101): пока трек идёт (не пауза, не отсчёт, не итоговая
        /// карточка), каждый тик кормит StopPoseTracker кадром игрока — тем же каноническим кадром,
        /// что идёт в оценку (IAttemptBody.LastFrame из StepUserBody); реальное время тика копится здесь
        /// (удержание не зависит от скорости трека). В игре вдвоём по трекеру на игрока, срабатывание
        /// любого ставит паузу. На отрезках, где позу держит сам эталон (интервалы StopPoseSearch.Find,
        /// пересчитываются при загрузке записи и смене скорости, контракт «Замер по каталогу»), Update
        /// не зовётся: игрок, верно повторяющий эталон, не прерывает танец. Вне идущего трека
        /// распознавание стоит и трекеры сбрасываются: пауза, отсчёт и итог позу не держат.
        /// </summary>
        internal void UpdateStopPoseTick(double t)
        {
            var now = DateTime.UtcNow;
            var dt = stopPoseLastTickUtc == DateTime.MinValue ? 0.0 : (now - stopPoseLastTickUtc).TotalSeconds;
            stopPoseLastTickUtc = now;
            stopPoseWallSec += Math.Max(0.0, Math.Min(0.1, dt)); // как TutorialDt: тик не больше 0,1 с

            if (track == null || paused || countdownRemaining > 0 || finalShown)
            {
                ResetStopPoseTrackers(); // поза ничего не делает вне идущего трека (S101)
                return;
            }

            if (InReferenceStopPose(t))
            {
                ResetStopPoseTrackers(); // позу держит сам эталон: распознавание на отрезке не работает
                return;
            }

            var demo = stopPoseDemoFrame;
            var duoAttempt = DuoAttemptOn();
            if (duoAttempt)
            {
                for (var i = 0; i < stopPoseTrackers.Length && i < duoPlayers.Length; i++)
                {
                    if (stopPoseTrackers[i].Update(stopPoseWallSec, t, demo ?? duoPlayers[i].LastFrame) == StopPoseState.Fired)
                    {
                        FireStopPose(i); // срабатывание любого игрока ставит паузу (S101)
                        return;
                    }
                }
            }
            else if (stopPoseTrackers[0].Update(stopPoseWallSec, t, demo ?? soloBody.LastFrame) == StopPoseState.Fired)
            {
                FireStopPose(0);
            }

            // Индикатор позы остановки (S107, trial-dance-flow.md, T110p): хотя бы один трекер
            // в Holding — плашка с числом секунд; в игре вдвоём число — у игрока с наибольшим
            // HeldSec. Состояние и число берутся у трекера, здесь не пересчитываются.
            var leader = stopPoseTrackers[0];
            if (duoAttempt)
            {
                for (var i = 1; i < stopPoseTrackers.Length && i < duoPlayers.Length; i++)
                {
                    if (stopPoseTrackers[i].HeldSec > leader.HeldSec)
                    {
                        leader = stopPoseTrackers[i];
                    }
                }
            }

            if (leader.State == StopPoseState.Holding)
            {
                game.SetStopPoseHold(true, GameChrome.StopPoseSecondsLeft(leader.HeldSec, stopPoseParams.HoldSec));
            }
            else
            {
                game.SetStopPoseHold(false, 0);
            }
        }


        /// <summary>Срабатывание позы остановки (S101, S102): часы трека на начало позы запоминаются
        /// в отметку отката, трек ставится на паузу с меню паузы тем же путём, что клавиша и кнопка.</summary>
        internal void FireStopPose(int playerIndex)
        {
            journal?.Reason("поза остановки танца"); // пауза не от ввода (T110ad2, контракт «Явные причины»)
            if (previewMode)
            {
                EndPreview(done: false, sec: ClockSeconds()); // поза остановки останавливает показ (S106, T109o2)
                return;
            }

            var tracker = stopPoseTrackers[playerIndex];
            stopPoseStartClock = double.IsNaN(tracker.HoldStartTrackSec) ? ClockSeconds() : tracker.HoldStartTrackSec;
            stopPoseRollback = true;
            ResetStopPoseTrackers(); // Fired держится до Reset: пауза уже поставлена, удержание начинается заново
            RestartDiag("поза-остановки", "clock=" + Pos() + "s начало_позы="
                + stopPoseStartClock.ToString("0.000", CultureInfo.InvariantCulture));
            TogglePlay(fromStopPose: true);
        }


        /// <summary>Сброс всех трекеров позы остановки: удержание и срабатывание начинаются заново.
        /// Индикатор позы прячется тем же сбросом: пауза, отсчёт, итоговая карточка, ожидание
        /// начальной позы, показ, срабатывание и загрузка записи зовут этот сброс (S107, T110p).</summary>
        internal void ResetStopPoseTrackers()
        {
            for (var i = 0; i < stopPoseTrackers.Length; i++)
            {
                stopPoseTrackers[i].Reset();
            }

            game.SetStopPoseHold(false, 0);
        }


        /// <summary>Интервалы эталона, где позу остановки держит сам танцор записи: считаются при
        /// загрузке записи и при смене скорости (контракт «Замер по каталогу»); порог удержания
        /// масштабируется скоростью внутри Find.</summary>
        internal void RecomputeStopPoseIntervals()
        {
            stopPoseIntervals = track == null
                ? Array.Empty<(double FromSec, double ToSec)>()
                : StopPoseSearch.Find(track, stopPoseParams, speedFactor);
        }


        /// <summary>Часы трека внутри эталонного интервала позы: распознавание на отрезке не работает.</summary>
        internal bool InReferenceStopPose(double t)
        {
            for (var i = 0; i < stopPoseIntervals.Count; i++)
            {
                if (t >= stopPoseIntervals[i].FromSec && t <= stopPoseIntervals[i].ToSec)
                {
                    return true;
                }
            }

            return false;
        }


        /// <summary>Ожидание начальной позы включается, когда есть сенсорная сессия; синтетический
        /// кадр startGateDemoFrame — суррогат сенсора для регрессии и снимков (как
        /// stopPoseDemoFrame), startGateSessionDemo — суррогат сессии без человека в кадре
        /// (регрессия ui: ожидание открыто, подсказка «Войдите в кадр целиком», T109zg).</summary>
        internal bool StartGateWanted() => session != null || startGateSessionDemo || startGateDemoFrame != null;


        /// <summary>Удержание «встал» начинается заново у каждого игрока.</summary>
        internal void ResetStartGateHold()
        {
            for (var i = 0; i < startGateReadySince.Length; i++)
            {
                startGateReadySince[i] = null;
            }
        }


        /// <summary>Что не совпадает у кадра игрока с начальной позой (S105): конечности, у которых
        /// хоть одна кость отклоняется больше мёртвой зоны, не больше трёх имён, в порядке словаря.</summary>
        internal List<string> StartGateMismatchedLimbs(TrialComparison comparison)
        {
            var names = new List<string>();
            foreach (var (name, bones) in StartGateLimbs)
            {
                foreach (var bone in bones)
                {
                    if (comparison.BoneDeviationRad[bone] > trialParams.DeadZone)
                    {
                        names.Add(name);
                        break;
                    }
                }

                if (names.Count >= 3)
                {
                    break;
                }
            }

            return names;
        }


        /// <summary>
        /// Тик ожидания начальной позы (S104-S105): на каждом тике окно сравнивает кадр каждого
        /// игрока (IAttemptBody.LastFrame из UpdateLive; без сенсора — синтетический кадр
        /// startGateDemoFrame) с позой track.Sample(0). «Встал»: MeanDeviationRad не больше
        /// мёртвой зоны TrialParams.DeadZone и покрытие не меньше минимума (CoverageOk),
        /// непрерывно не меньше времени удержания из настроек (правило удержаний, T110v,
        /// specs/player/trial-settings.md, T110ae2), у каждого игрока; тогда ожидание
        /// закрывается и идёт обычный отсчёт попытки (по его конце RestartFromZero пускает
        /// трек с нуля). Человека нет в кадре — надпись «Войдите в кадр целиком»; иначе —
        /// имена конечностей с отклонением больше мёртвой зоны, не больше трёх. Полосу
        /// удержания ведёт SetStartGateProgress: доля — время, которое условие держится,
        /// к времени удержания из настроек. Экран ожидания рисует GameChrome (надпись,
        /// подсказка, полоса), целей жеста он не создаёт.
        /// </summary>
        internal void UpdateStartGateTick()
        {
            if (!startGate || track == null)
            {
                return;
            }

            var start = track.Sample(0);
            var now = DateTime.UtcNow;
            var demo = startGateDemoFrame;
            var hints = new List<string>();
            var allReady = true;
            if (DuoAttemptOn())
            {
                for (var i = 0; i < duoPlayers.Length; i++)
                {
                    allReady &= StartGatePlayerReady(demo ?? duoPlayers[i].LastFrame, start, now, i, duoPlayers[i].Name, hints);
                }
            }
            else
            {
                allReady = StartGatePlayerReady(demo ?? soloBody.LastFrame, start, now, 0, null, hints);
            }

            game.SetStartGateHint(string.Join(Environment.NewLine, hints));
            game.ShowStartGate(true); // надпись и подсказка живут, пока идёт ожидание
            if (!allReady)
            {
                game.SetStartGateProgress(0); // условие пропало: заполнения нет (T110v)
                return;
            }

            // условие держится у всех: отсчитываем от самого позднего начала удержания
            var heldSec = (now - startGateReadySince.Where(s => s.HasValue).Max()!.Value).TotalSeconds;
            game.SetStartGateProgress(heldSec / tuning.HoldSec); // доля удержания, предел 0..1 ставит GameChrome (T110v)
            if (heldSec >= tuning.HoldSec)
            {
                startGate = false; // условие выполнено: обычный отсчёт попытки (S104), по его конце RestartFromZero
                game.ShowStartGate(false);
                ResetStartGateHold();
                if (!mediaOk)
                {
                    fallbackClock.Restart(); // часы резерва снова с нуля: отсчёт после ожидания без скачка времени (T109zg)
                }

                RestartAttemptCountdown();
            }
        }


        /// <summary>Состояние одного игрока в ожидании (S104-S105): сравнение с Sample(0), счёт
        /// непрерывного удержания с нуля; строка подсказки игрока идёт в hints. false — ещё не встал.
        /// Условие «встал» — только среднее и покрытие (S104); несовпадение отдельной конечности
        /// подсказкой не мешает удержанию, если среднее в мёртвой зоне.</summary>
        internal bool StartGatePlayerReady(CanonicalFrame? frame, CanonicalFrame start, DateTime now,
            int index, string? name, List<string> hints)
        {
            string Prefix() => name == null ? string.Empty : name + ": ";
            if (frame == null)
            {
                startGateReadySince[index] = null;
                hints.Add(Prefix() + StartGateNoPersonHint);
                return false;
            }

            var comparison = TrialComparer.Compare(start, frame);
            if (!CoverageOk(comparison))
            {
                // валидных костей меньше минимума: игрока видно не целиком (S105)
                startGateReadySince[index] = null;
                hints.Add(Prefix() + StartGateNoPersonHint);
                return false;
            }

            var limbs = StartGateMismatchedLimbs(comparison);
            if (limbs.Count > 0)
            {
                hints.Add(Prefix() + string.Join(", ", limbs)); // подсказка костью за костью (S105)
            }

            if (comparison.MeanDeviationRad > trialParams.DeadZone)
            {
                startGateReadySince[index] = null; // условие нарушено: удержание с нуля (S104)
                return false;
            }

            startGateReadySince[index] ??= now; // непрерывное удержание: нарушение выше сбрасывает
            return true;
        }

        // --- IAttemptActions: команды хода танца чужим фичам и окну (T111f3-lite). Тела — прежние
        // строки мест записи слово в слово, в прежнем порядке; носители (media.Pause() и другие)
        // остаются у зовущих на своих местах ---
        bool IAttemptActions.Paused => paused;
        void IAttemptActions.Hold() => paused = true;
        void IAttemptActions.ResetForNewRecord()
        {
            paused = false;
            SetPauseMenu(false); // новая запись: меню паузы закрыто, отметка отката и отсчёт сброшены (S103)
            stopPoseRollback = false;
            resumeCountdown = false;
            countdownTimer.Stop(); // загрузка во время отсчёта «Приготовиться»: его конец не должен запустить трек (S102)
            ResetStopPoseTrackers();
        }

        void IAttemptActions.LeaveToPreGame()
        {
            startGate = false; // «К трекам» — выход из ожидания начальной позы (S104)
            ResetStartGateHold();
            previewMode = false; // «К трекам» закрывает и режим показа (S106, T109o2)
            game.SetPreview(false);
            SetPauseMenu(false); // уход в библиотеку закрывает меню паузы (S103)
            ClosePauseCameraScreens(); // и экраны ракурсов паузы (T109le)
            stopPoseRollback = false;
            resumeCountdown = false;
            countdownTimer.Stop();
        }

        void IAttemptActions.BeginPreview()
        {
            HideFinalOverlay();
            SetPauseMenu(false);
            stopPoseRollback = false;
            resumeCountdown = false; // показ перебивает отсчёт «Приготовиться», если шёл
            countdownTimer.Stop();
            countdownRemaining = 0;
            game.SetCountdownOverlay(false); // скрытие подписи отсчёта: тот же элемент, что был у MediaFeature
            game.ShowCountdown(null);
            game.ShowPrepare(null);
            ResetStopPoseTrackers();
            RestartFromZero(); // носитель с нуля и играет; счётчик и оценка сброшены, «Сначала» в показе не работает
            previewMode = true;
            game.SetPreview(true);
        }

        void IAttemptActions.PreviewEnded()
        {
            previewMode = false;
            game.SetPreview(false);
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

        void IAttemptActions.RestartFromZero() => RestartFromZero();

        void IAttemptActions.ClosePauseCameraScreens() => ClosePauseCameraScreens();

        void IAttemptActions.ResetBodyCalibration() => ResetBodyCalibration();
    }
}
