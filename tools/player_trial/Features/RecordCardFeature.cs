// RecordCardFeature.cs — фича «карточка записи и каталог» (T111f5b, specs/player/trial-architecture.md,
// раздел «Фичи», шаблон выноса): методы и поля области переехали из MainWindow.Card.cs и MainWindow.cs
// слово в слово, поведение не меняется (принцип 11). Зависимости — две узкие поверхности
// (IRecordCardView — PreGameChrome, IRecordCardGameView — GameChrome) и поверхность окна
// IRecordCardHost на время переноса; устройства и ядро фича получает напрямую.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{

    /// <summary>Поверхность показа фичи: экраны до игры (PreGameChrome). Ровно те члены,
    /// которые зовёт перенесённый код сегодня (принцип 5).</summary>
    internal interface IRecordCardView
    {
        void SetRecord(RecordEntry entry);
        void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current);
        void Show(PreGameScreen screen, string? remeasureProfileId = null);
        void SetSpeed(double speed);
    }

    /// <summary>Поверхность показа фичи: игровой экран (GameChrome, файл вида общий с
    /// параллельными задачами — интерфейс он объявляет в частице GameChrome.RecordCard.cs).
    /// Ровно те члены, которые зовёт перенесённый код сегодня.</summary>
    internal interface IRecordCardGameView
    {
        void SetTrack(string title);
        void SetPreview(bool on);
        void SetSpeed(double speed);
        void HideAllOverlays();
    }

    /// <summary>Узкая поверхность фичи карточки записи для чужих фич (правило 9 шаблона выноса,
    /// T111f5b3-2): строка состояния, «К трекам» и запись для заголовка трека. Реализует
    /// RecordCardFeature явно; зовут попытка, носители, профили, ракурсы, настройка и история.</summary>
    internal interface IRecordCardActions
    {
        /// <summary>Строка состояния под окном (S25).</summary>
        void SetStatus(string text);

        /// <summary>«К трекам»: уход с попытки в библиотеку (S66, S140).</summary>
        void BackToLibrary();

        /// <summary>Запись для заголовка трека (T98c).</summary>
        RecordEntry? TitleEntry(string seq);
    }

    /// <summary>Поверхность окна на время переноса (шаблон выноса фичи, T111f5b): члены окна
    /// вне области, которые зовёт перенесённый код. Реализует окно (явные реализации в
    /// MainWindow.Card.cs); сужается с каждым шагом, к T111f7 — пустая.</summary>
    internal interface IRecordCardHost
    {
        // показ
        System.Windows.Controls.TextBlock Status { get; }
        System.Windows.Controls.TextBlock SpeedValue { get; }

        // состояние окна вне области, чьё значение даёт окно (инициализатор зависит от окна)
        Options Opts { get; set; }
        List<RecordEntry> Catalog { get; set; }
        TrialScorer? Scorer { get; set; }
        TrialScore? LastScore { get; set; }
        bool AttemptOpen { get; set; }
        double CoverageSum { get; set; }
        int CoverageCount { get; set; }
        double LastScoredT { get; set; }
        GhostLengths GhostLen { get; set; }
        string CardSeq { get; set; }
        double SpeedFactor { get; set; }
        string? PreviewOfferShownSeq { get; set; }
        int SecondViewCorrections { get; set; }
        string? CurrentVideoFile2 { get; set; }
        string? CurrentVideoFile { get; set; }
        int ViewCount { get; }
        double ReferenceGroundShift { get; set; }
        IReadOnlyList<TrialAttempt> History { get; }
        CanonicalTrack? Track { get; set; }
        Dictionary<string, CamTrack> CamTracks { get; set; }
        FrameFollower Follower { get; set; }
        TrialParams TrialParams { get; }
        string? CurrentMusicFile { get; set; }
        bool MusicEnded { get; set; }
        int MediaGeneration { get; set; }
        double LastVideoSeconds { get; set; }
        Slider SpeedSlider { get; }
        MediaElement Media { get; }
        MediaElement Media2 { get; }
        MediaElement SpeedMedia { get; }
        GhostCanvas Ghost { get; }
        GhostCanvas SecondGhost { get; }
        GhostCanvas ZoneGhostLeft { get; }
        GhostCanvas ZoneGhostRight { get; }
        bool MediaOk { get; set; }
        bool VideoOk { get; set; }
        bool Media2Ok { get; set; }
        string? SpeedSoundFile { get; }
        string? CurrentCamera { get; set; }
        string? ViewCamera { get; }
        UiMode UiMode { get; }
        DateTime RestartClockGuardUtc { get; set; }

        // часы носителя и игроки пары: типы остаются членами окна (закрытые вложенные типы),
        // фича зовёт их через эти поверхности
        IRecordCardClock FallbackClock { get; }
        IRecordCardClock MusicTailClock { get; }
        IRecordCardDuoRun[] DuoPlayers { get; }

        // методы окна вне области
        double ClockSeconds();
        Dictionary<string, CamTrack> LoadCamRoot(string path);
        string RepoRoot();
        bool DuoAttemptOn();
    }

    /// <summary>Часы окна (StopwatchLike — закрытый вложенный тип окна): ровно те члены,
    /// которые зовёт перенесённый код (Restart, SetRate).</summary>
    internal interface IRecordCardClock
    {
        void Restart();
        void SetRate(double rate);
    }

    /// <summary>Игрок пары (PlayerRun — закрытый вложенный тип окна): ровно те члены, которые
    /// зовёт перенесённый код — карточка (ProfileId) и история (T111f5b2: запись попытки игрока
    /// читает его оценку и накопители и гасит «попытку в ходу»).</summary>
    internal interface IRecordCardDuoRun
    {
        string? ProfileId { get; }

        bool AttemptOpen { get; set; }

        TrialScore? LastScore { get; }

        double CoverageSum { get; }

        int CoverageCount { get; }
    }

    /// <summary>Фича карточки записи и каталога: стили, записи, скорость (specs/player/trial-pre-game.md,
    /// S65–S66; specs/player/trial-catalog.md). Владеет состоянием области; окно и вид общаются
    /// с ней через поверхности IRecordCardHost и IRecordCardView / IRecordCardGameView.</summary>
    internal sealed class RecordCardFeature : IRecordCardActions
    {
        private readonly IRecordCardHost host;
        private readonly IRecordCardView preGame;
        private readonly IRecordCardGameView game;
        private readonly Func<IAttemptActions> attemptFactory; // лениво: ход танца зовёт карточку в ответ (правило 9, T111f3-lite)
        private readonly Func<IMediaActions> mediaFactory;     // лениво: носители зовут карточку в ответ (правило 9, T111f5b3-2)
        private readonly Func<IHistoryActions> historyFactory; // лениво: история зовёт карточку в ответ (правило 9, T111f5b3-2)
        private readonly Func<IViewsActions> viewsFactory;     // лениво: ракурсы зовут карточку в ответ (правило 9, T111f5b3-2)
        private readonly Func<ILoginActions> loginFactory;     // лениво: вход зовёт карточку в ответ (правило 9, T111f5b3-2)

        /// <summary>Фича хода танца: resolving в момент вызова, не в конструкторе (как Func&lt;IProfilesActions&gt;).</summary>
        private IAttemptActions Attempt => attemptFactory();

        /// <summary>Поверхности чужих фич: resolving в момент вызова, не в конструкторе,
        /// чтобы ленивые свойства окна не зацикливались (правило 9, T111f5b3-2).</summary>
        private IMediaActions Media => mediaFactory();
        private IHistoryActions History => historyFactory();
        private IViewsActions Views => viewsFactory();
        private ILoginActions Login => loginFactory();

        /// <summary>Конструктор только запоминает переданное (шаблон выноса фичи).</summary>
        public RecordCardFeature(IRecordCardHost host, IRecordCardView preGame, IRecordCardGameView game,
            Func<IAttemptActions> attempt, Func<IMediaActions> media, Func<IHistoryActions> history,
            Func<IViewsActions> views, Func<ILoginActions> login)
        {
            this.host = host;
            this.preGame = preGame;
            this.game = game;
            this.attemptFactory = attempt;
            this.mediaFactory = media;
            this.historyFactory = history;
            this.viewsFactory = views;
            this.loginFactory = login;
            fallbackClock = host.FallbackClock;
            musicTailClock = host.MusicTailClock;
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3-2): методы
        // остаются internal, члены поверхности ведут к ним. ---
        void IRecordCardActions.SetStatus(string text) => SetStatus(text);

        void IRecordCardActions.BackToLibrary() => BackToLibrary();

        RecordEntry? IRecordCardActions.TitleEntry(string seq) => TitleEntry(seq);

        // --- члены окна вне области, чьи имена зовёт перенесённый код (через поверхности host) ---
        private TextBlock status => host.Status;
        private TextBlock speedValue => host.SpeedValue;
        private Options opts { get => host.Opts; set => host.Opts = value; }
        private List<RecordEntry> catalog { get => host.Catalog; set => host.Catalog = value; }
        private TrialScorer? scorer { get => host.Scorer; set => host.Scorer = value; }
        private TrialScore? lastScore { get => host.LastScore; set => host.LastScore = value; }
        private bool attemptOpen { get => host.AttemptOpen; set => host.AttemptOpen = value; }
        private double coverageSum { get => host.CoverageSum; set => host.CoverageSum = value; }
        private int coverageCount { get => host.CoverageCount; set => host.CoverageCount = value; }
        private double lastScoredT { get => host.LastScoredT; set => host.LastScoredT = value; }
        private GhostLengths ghostLen { get => host.GhostLen; set => host.GhostLen = value; }
        private IRecordCardClock fallbackClock;
        private IRecordCardClock musicTailClock;
        private IRecordCardDuoRun[] duoPlayers => host.DuoPlayers;

        // --- поля окна вне области, чьи имена зовёт перенесённый код (через host) ---
        private string cardSeq { get => host.CardSeq; set => host.CardSeq = value; }
        private double speedFactor { get => host.SpeedFactor; set => host.SpeedFactor = value; }
        private string? previewOfferShownSeq { get => host.PreviewOfferShownSeq; set => host.PreviewOfferShownSeq = value; }
        private int secondViewCorrections { get => host.SecondViewCorrections; set => host.SecondViewCorrections = value; }
        private string? currentVideoFile2 { get => host.CurrentVideoFile2; set => host.CurrentVideoFile2 = value; }
        private string? currentVideoFile { get => host.CurrentVideoFile; set => host.CurrentVideoFile = value; }
        private int viewCount => host.ViewCount;
        private double referenceGroundShift { get => host.ReferenceGroundShift; set => host.ReferenceGroundShift = value; }
        private IReadOnlyList<TrialAttempt> history => host.History;
        private CanonicalTrack? track { get => host.Track; set => host.Track = value; }
        private Dictionary<string, CamTrack> camTracks { get => host.CamTracks; set => host.CamTracks = value; }
        private FrameFollower follower { get => host.Follower; set => host.Follower = value; }
        private TrialParams trialParams => host.TrialParams;
        private string? currentMusicFile { get => host.CurrentMusicFile; set => host.CurrentMusicFile = value; }
        private bool musicEnded { get => host.MusicEnded; set => host.MusicEnded = value; }
        private int mediaGeneration { get => host.MediaGeneration; set => host.MediaGeneration = value; }
        private double lastVideoSeconds { get => host.LastVideoSeconds; set => host.LastVideoSeconds = value; }
        private Slider speedSlider => host.SpeedSlider;
        private MediaElement media => host.Media;
        private MediaElement media2 => host.Media2;
        private MediaElement speedMedia => host.SpeedMedia;
        private GhostCanvas ghost => host.Ghost;
        private GhostCanvas secondGhost => host.SecondGhost;
        private GhostCanvas zoneGhostLeft => host.ZoneGhostLeft;
        private GhostCanvas zoneGhostRight => host.ZoneGhostRight;
        private bool carrierHalted => Attempt.CarrierHalted; // данные носителя «стоит или идёт» у владельца — AttemptFeature (C1c-2), только чтение: охраны носителя и часы хвоста музыки
        private bool mediaOk { get => host.MediaOk; set => host.MediaOk = value; }
        private bool videoOk { get => host.VideoOk; set => host.VideoOk = value; }
        private bool media2Ok { get => host.Media2Ok; set => host.Media2Ok = value; }
        private string? speedSoundFile => host.SpeedSoundFile;
        private string? currentCamera { get => host.CurrentCamera; set => host.CurrentCamera = value; }
        private string? viewCamera => host.ViewCamera;
        private UiMode uiMode => host.UiMode;
        private DateTime restartClockGuardUtc { get => host.RestartClockGuardUtc; set => host.RestartClockGuardUtc = value; }

        // --- методы окна вне области, чьи имена зовёт перенесённый код (через host) ---
        private void EnsureHistory() => History.EnsureHistory();
        private void UpdateCardViewCamera() => Views.UpdateCardViewCamera();
        private void PopulateAngles(string? videoPath) => Views.PopulateAngles(videoPath);
        private void UpdatePlayButton() => Attempt.UpdatePlayButton();
        private void ShowPreGame(bool on) => Login.ShowPreGame(on);
        private void StartAttempt() => Attempt.StartAttempt();
        private double ClockSeconds() => host.ClockSeconds();
        private void AppendAttemptsForAll(bool done, double sec) => History.AppendAttemptsForAll(done, sec);
        private void HideFinalOverlay() => Attempt.HideFinalOverlay();
        private void RecomputeStopPoseIntervals() => Attempt.RecomputeStopPoseIntervals();
        private void ApplySecondViewSource() => Views.ApplySecondViewSource();
        private void ApplyVideoLayout() => Media.ApplyVideoLayout();
        private void RestartFromZero() => Attempt.RestartFromZero();
        private Task EnsureMusicOpenedAsync(int generation, string musicPath) => Media.EnsureMusicOpenedAsync(generation, musicPath);
        private void ApplySpeedSound() => Media.ApplySpeedSound();
        private void RemoveSpeedSound() => Media.RemoveSpeedSound();
        private string? FindVideo(string? fileName) => Media.FindVideo(fileName);
        private string? FindMusic(string seq) => Media.FindMusic(seq);
        private string? MusicFromCatalog(string seq) => Media.MusicFromCatalog(seq);
        private Dictionary<string, CamTrack> LoadCamRoot(string path) => host.LoadCamRoot(path);
        private string RepoRoot() => host.RepoRoot();
        private bool DuoAttemptOn() => host.DuoAttemptOn();
        private string HistoryPath(string profileId) => History.HistoryPath(profileId);

        // --- поля области (перенесены из MainWindow.cs слово в слово) ---
        // --- поля области карточки (перенесены из MainWindow.cs слово в слово) ---
        // --- поля области (перенесены из MainWindow.cs слово в слово) ---
        /// <summary>Запомненное исполнение связки «стиль, класс, номер → имя» на время запуска окна
        /// (specs/player/trial-catalog.md, раздел 5, T95): открытие связки из библиотеки берёт его,
        /// иначе первое.</summary>
        internal readonly Dictionary<string, string> takeSelection = new Dictionary<string, string>();
        internal List<RecordEntry>? gameCatalog; // каталог игры для заголовков записей мимо библиотеки (T98c): снимки --game-state, отладка
        // --- методы области (перенесены из MainWindow.Card.cs слово в слово) ---
        /// <summary>
        /// Строка состояния (S25): длинные сообщения обрезаются многоточием (MaxWidth 640),
        /// полный текст живёт в подсказке.
        /// </summary>
        internal void SetStatus(string text)
        {
            status.Text = text;
            status.ToolTip = text;
        }
        /// <summary>Карточка записи по Seq из каталога: полоса поз, ряд исполнений связки и экран
        /// карточки (specs/player/trial-pre-game.md, S65, T69; T95, разделы 5, 7). Связка — записи
        /// того же стиля, класса и номера; выбор запоминается на время запуска окна.</summary>
        internal void OpenRecord(string seq)
        {
            EnsureHistory(); // история читается при первом показе карточки записи (trial-history, раздел 6)
            var entry = catalog.FirstOrDefault(e => e.Seq == seq);
            if (entry == null)
            {
                return;
            }

            cardSeq = seq; // «Старт» карточки грузит эту запись (S66, T70)
            takeSelection[TakeKey(entry)] = seq;
            preGame.SetRecord(entry);
            preGame.SetTakes(TakesOf(entry), entry);
            preGame.Show(PreGameScreen.Record);
            preGame.SetSpeed(speedFactor); // подсветка ряда «Скорость» на карточке (S92, T93)
            UpdateCardViewCamera(); // строка «Ракурс» карточки по исполнению cardSeq (раздел 13, T108c)
        }
        /// <summary>Исполнения связки записи (T95, раздел 5): тот же стиль, класс и номер,
        /// порядок CompareTakes — с видео сначала, затем по номеру танцора, затем по имени.
        /// Полный танец — единственное исполнение сам, а не связки того же номера
        /// (specs/player/trial-catalog.md, раздел 12, поправка первого контура T98a).</summary>
        internal List<RecordEntry> TakesOf(RecordEntry entry)
        {
            if (entry.Full)
            {
                return new List<RecordEntry> { entry };
            }

            var takes = catalog.Where(e => !e.Full
                && e.GenreCode == entry.GenreCode
                && e.Advanced == entry.Advanced
                && e.TypeNo == entry.TypeNo).ToList();
            takes.Sort(PreGameChrome.CompareTakes);
            return takes;
        }
        /// <summary>Ключ связки в takeSelection (T95, раздел 9): стиль, класс, номер.</summary>
        private static string TakeKey(RecordEntry entry)
        {
            return entry.GenreCode + "|" + (entry.Full ? "full" : entry.Advanced ? "advanced" : "basic")
                + "|" + entry.TypeNo;
        }
        /// <summary>Открытие связки из библиотеки (T95, раздел 5): запомненное исполнение,
        /// если оно есть, иначе первое — Seq из цели команды Record.Open.</summary>
        internal string ResolveTake(string seq)
        {
            var entry = catalog.FirstOrDefault(e => e.Seq == seq);
            if (entry != null && takeSelection.TryGetValue(TakeKey(entry), out var remembered))
            {
                return remembered;
            }

            return seq;
        }
        /// <summary>Запись карточки для чтения вне загрузки (T111f4h): условие строки
        /// «Старта» вычисляется до действия, когда запись ещё не загружена.</summary>
        internal string CardSeq => cardSeq;
        /// <summary>«Старт» на карточке записи (S66): грузится запись карточки; при первом
        /// прохождении (S106, T109o2) открывается предложение показа, иначе игровой экран
        /// с отсчётом попытки. T111f4h: ветвь снята строками таблицы с условиями
        /// (specs/player/trial-pregame-states.md, «Записи и показ (старт попытки)»), строки
        /// зовут OfferPreview и StartRecord; метод остался для пути вне таблицы — голосовой
        /// «старт» карточки (MainWindow.Input.cs, VoiceAction.Start) — и прежних тестов
        /// фичи: то же решение предикатом предложения.</summary>
        internal void StartFromCard()
        {
            if (PreviewOfferWanted(CardSeq))
            {
                OfferPreview();
                return;
            }

            StartRecord();
        }
        /// <summary>Общая часть старта с карточки (T111f4h): запись карточки грузится до
        /// тела действия; пустая карточка — «окно осталось»
        /// (specs/player/trial-pregame-states.md, «Отличия от поведения до таблицы»).</summary>
        private bool LoadCardRecord()
        {
            if (cardSeq.Length == 0) { return false; }
            opts = opts.WithSeq(cardSeq);
            LoadRecord(opts.Seq);
            return true;
        }
        /// <summary>Действие Record.OfferPreview строки «Старт» под условием предложения
        /// показа (S106, T109o2, T111f4h): экран предложения вместо попытки; носитель,
        /// открывшийся за экраном, ставится на нуль и стоит (ветка MediaOpened держит и
        /// более позднее открытие). Предложение один раз на запись за запуск окна.</summary>
        internal void OfferPreview()
        {
            if (!LoadCardRecord()) { return; }
            previewOfferShownSeq = opts.Seq;
            if (mediaOk && !carrierHalted) { media.Pause(); Attempt.Hold(); } // пауза — команда хода (T111f3-lite)
            if (viewCount == 2 && media2Ok) { media2.Pause(); }
            if (speedSoundFile != null) { speedMedia.Pause(); }
            UpdatePlayButton();
            preGame.Show(PreGameScreen.PreviewOffer);
        }
        /// <summary>Действие Record.Start строк «Старта», «Сразу танцевать» и «Танцевать»
        /// после показа без условия (T111f4h): попытка из окна; шаг до тела (ожидание
        /// начальной позы или отсчёт) пишет StartAttempt, тот же, что цель строки.</summary>
        internal void StartRecord()
        {
            if (!LoadCardRecord()) { return; }
            ShowPreGame(false);
            StartAttempt();
        }
        /// <summary>Предложение показа (S106, trial-dance-flow.md, T109o2): в истории профиля нет
        /// ни строки попытки, ни показа с этой записью; предложение за запуск окна для записи
        /// показывают один раз (уход с экрана или «Сразу танцевать» его больше не открывают).
        /// Вдвоём — у обоих игроков. T111f4h: запись передаётся аргументом — условие строки
        /// вычисляется до действия, когда запись ещё не загружена (opts.Seq ещё прежний).</summary>
        internal bool PreviewOfferWanted(string seq)
        {
            if (previewOfferShownSeq == seq)
            {
                return false;
            }

            if (DuoAttemptOn())
            {
                foreach (var run in duoPlayers)
                {
                    var profileId = run.ProfileId;
                    if (string.IsNullOrEmpty(profileId)
                        || TrialHistory.HasRowWithSeq(TrialHistory.Load(HistoryPath(profileId!)), seq))
                    {
                        return false; // пусто или строка с этим seq есть: предложение не нужно
                    }
                }

                return true;
            }

            return !TrialHistory.HasRowWithSeq(history, seq);
        }
        /// <summary>«К трекам» (S66, S140): носитель на паузу и назад в главное меню (T109lb);
        /// сенсор не трогается. Уход прерывает попытку: неоконченная пишется в историю, если
        /// протанцована треть танца (trial-history, раздел 2).</summary>
        internal void BackToLibrary()
        {
            AppendAttemptsForAll(done: false, sec: ClockSeconds()); // вдвоём — по записи игроку каждому (trial-duel, T107d)
            Attempt.LeaveToPreGame(); // ход танца: ожидание позы, показ, меню паузы и отсчёт закрыты (T111f3-lite)
            if (mediaOk && !carrierHalted) { media.Pause(); Attempt.Hold(); }
            if (viewCount == 2 && media2Ok) { media2.Pause(); } // уход во время игры: оба вида стоят (S131)
            if (speedSoundFile != null) { speedMedia.Pause(); } // носитель стоит — и второй стоит (T106b)
            // сторож музыки останавливается, музыка не должна заиграть после ухода с карточки записи
            mediaGeneration++;
            game.HideAllOverlays();
            UpdatePlayButton();
            preGame.Show(PreGameScreen.Menu); // «К трекам» открывает главное меню (S140, T109lb)
            ShowPreGame(true);
        }
        /// <summary>Загрузка записи: эталон, камеры, видео (specs/player/trial-pre-game.md, S66, T70).
        /// Общий путь старта отладки и «Старта» из карточки; смена записи перезагружает эталон, видео,
        /// камеры и оценку, сенсор не трогается (S66).</summary>
        internal void LoadRecord(string seq)
        {
            // сброс состояния прежней записи (S66): часы, оценка, следящий кадр и оверлеи — с чистого листа
            media.Close();
            RemoveSpeedSound(); // запись сменилась: второй элемент останавливается и закрывается (T106b)
            media2Ok = false; // носитель второго вида: источник выбирает ApplySecondViewSource ниже (T109zb)
            currentVideoFile2 = null;
            secondViewCorrections = 0;
            media2.Stop();
            media2.Close();
            media2.Source = null;
            mediaOk = false;
            videoOk = false;
            musicEnded = false; // новая запись: часы трека от носителя, а не от конца прежней музыки (S4, T98c)
            currentMusicFile = null;
            mediaGeneration++;
            track = null;
            scorer = null;
            camTracks = new Dictionary<string, CamTrack>();
            follower = new FrameFollower(camTracks);
            lastScore = null;
            lastScoredT = double.NaN;
            attemptOpen = false; // новая запись — прежняя попытка не в ходу (trial-history, раздел 2)
            coverageSum = 0;
            coverageCount = 0;
            fallbackClock.Restart();
            lastVideoSeconds = 0;
            Attempt.ResetForNewRecord(); // новая запись: пауза снята, меню, отметка отката и отсчёт сброшены (T111f3-lite)
            ghost.SetUser(null, null);
            ghost.ResetFrame();
            HideFinalOverlay();
            game.HideAllOverlays(); // меню паузы и экраны ракурсов закрыты (S103, S148, T109le)

            game.SetTrack(GameTrackTitle(seq, uiMode == UiMode.Game, TitleEntry(seq))); // форма текущего оформления (specs/player/trial-labels.md, раздел 3)
            var canonicalPath = Path.Combine(RepoRoot(), "data", "derived", "trial", seq + ".canonical.json");
            try
            {
                track = CanonicalTrack.Load(canonicalPath);
                scorer = new TrialScorer(track, trialParams);
                ghostLen = GhostLengths.FromLeg(track.LegLengthM);
                ghost.SetLengths(ghostLen);
                secondGhost.SetLengths(ghostLen); // призрак второго вида тех же пропорций (T109zb)
                // поправка высоты корня эталона (S32): в долях длины ноги — остаётся верной при калибровке костей;
                // та же поправка зонам, чтобы бледный эталон стоял на той же высоте ног, что в центре (T107e)
                var groundShift = GhostCanvas.ComputeGroundShift(track);
                referenceGroundShift = groundShift; // демонстрационным кадрам игроков (DemoFrameOnFloor, T107f2)
                ghost.SetGroundShift(groundShift);
                secondGhost.SetGroundShift(groundShift);
                zoneGhostLeft.SetGroundShift(groundShift);
                zoneGhostRight.SetGroundShift(groundShift);
            }
            catch (Exception ex)
            {
                SetStatus("Эталон не загрузился (" + canonicalPath + "): " + ex.Message);
            }

            // следящий кадр (S21, T12): пиксели корня танцора по камерам, рядом с canonical.json;
            // словарь хранится отдельно — тур (S34) берёт из него рамки cur* и длительность
            camTracks = LoadCamRoot(Path.Combine(Path.GetDirectoryName(canonicalPath)!, seq + ".cams.json"));
            follower = new FrameFollower(camTracks);

            // Интервалы эталона, где позу остановки держит сам танцор записи (контракт «Замер
            // по каталогу», trial-dance-flow.md): на них распознавание у игрока не работает
            RecomputeStopPoseIntervals();

            var videoPath = FindVideo(track?.Video);
            var wanted = viewCamera ?? opts.Camera; // выбор игрока сильнее --camera (раздел 13, T108b)
            if (videoPath != null && wanted != null)
            {
                // стартовый ракурс (--camera cXX, S13; выбор игрока, раздел 13): сразу нужный файл,
                // кольцо и сцена стартуют согласованно
                var name = Path.GetFileName(videoPath);
                var m = Regex.Match(name, "c\\d\\d");
                if (m.Success && m.Value != wanted)
                {
                    var candidate = Path.Combine(Path.GetDirectoryName(videoPath)!, name.Remove(m.Index, m.Length).Insert(m.Index, wanted));
                    if (File.Exists(candidate))
                    {
                        videoPath = candidate;
                    }
                }
            }

            string? musicPath = null;
            if (videoPath != null)
            {
                videoOk = true;
                currentVideoFile = videoPath;
                PopulateAngles(videoPath);
                media.Source = new Uri(videoPath);
                media.Play();
            }
            else
            {
                videoOk = false;
                currentCamera = wanted ?? "c01"; // ракурс записи без видео: выбор игрока, --camera или умолчание «актёр лицом в камеру» c01 (раздел 13, T108b, T109b)
                PopulateAngles(null);
                fallbackClock.Restart();
                // музыка записи без видео (specs/player/trial-sound.md, раздел 1, T91): часть имени
                // вида mXXN даёт data/aist/audio/wav/mXXN.wav от корня репозитория; файла нет —
                // музыка из строки каталога игры (specs/player/trial-catalog.md, раздел 1, токен music=);
                // и там нет — резервные часы, как раньше
                musicPath = FindMusic(seq) ?? MusicFromCatalog(seq);
                if (musicPath != null)
                {
                    media.Source = new Uri(musicPath);
                    media.Play();
                    // в игре путь не служебный (specs/player/trial-labels.md, раздел 5), в отладке с путём к музыке
                    SetStatus(uiMode == UiMode.Game
                        ? "Видео танцора недоступно: показан только призрак, музыка идёт файлом."
                        : "Видео танцора недоступно: показан только призрак, музыка идёт файлом. " + musicPath);
                }
                else
                {
                    // в игре путь и причина не служебные (specs/player/trial-labels.md, раздел 5), в отладке с путём
                    SetStatus(uiMode == UiMode.Game
                        ? "Видео танцора недоступно: показан только призрак, без музыки."
                        : "Видео " + (track?.Video ?? "?") + " не найдено в data/aist/video: призраки идут по реальным часам, без звука.");
                }
            }

            // RestartFromZero подходит для свежей записи: носитель не ставит на паузу (mediaOk ещё false,
            // ветка fallback-часов), сенсор не трогает, скорер пересоздаёт заново
            ApplySecondViewSource(); // источник второго вида новой записи: файл камеры или призрак (S132, S133)
            ApplyVideoLayout();
            RestartFromZero();
            // путь музыки и сторож — после RestartFromZero (T91b): при загрузке currentMusicFile ещё
            // null, ветка else рестарта не считает свежую запись «музыка так и не открылась»
            currentMusicFile = musicPath;
            if (musicPath != null)
            {
                _ = EnsureMusicOpenedAsync(mediaGeneration, musicPath);
            }

            ApplySpeedSound(); // подготовленный звук новой записи: имя считает уже по её музыке (T106b)
            UpdatePlayButton();
        }
        /// <summary>Запись для заголовка трека (T98c): в текущем каталоге окна; нет — в каталоге игры
        /// (specs/player/game-catalog*.txt), читаемом один раз: полный танец открывают и мимо библиотеки
        /// (снимки --game-state, отладка --seq), а заголовок строится по записи каталога. Ни там, ни там —
        /// null: заголовок по имени, как раньше.</summary>
        internal RecordEntry? TitleEntry(string seq)
        {
            var entry = catalog.FirstOrDefault(e => e.Seq == seq);
            if (entry != null)
            {
                return entry;
            }

            if (gameCatalog == null)
            {
                gameCatalog = RecordCatalog.LoadGame(Path.Combine(RepoRoot(), "specs", "player"));
            }

            return gameCatalog.FirstOrDefault(e => e.Seq == seq);
        }
        /// <summary>
        /// Название трека для игрового экрана (specs/player/trial-labels.md, раздел 3): у полного
        /// танца из каталога игры — «Брейк · AlphaTeam» (стиль и песня), без песни «Локинг · Танец 3»
        /// (T98c, specs/player/trial-catalog.md, раздел 12); форма оформления не важна — в отладке
        /// то же. У связок в игре «Локинг · базовая связка 5» — название стиля через
        /// RecordCatalog.GenreName по коду из имени записи (gLO…), класс «базовая связка» (sBM) или
        /// «продвинутая связка» (sFM), номер связки — цифры части mXXN (mLO5 даёт 5); чужой формат
        /// имени остаётся как есть. В отладке «LO · базовый · mLO5» по имени
        /// gLO_sBM_cAll_d14_mLO5_ch02 (S52).
        /// </summary>
        internal static string GameTrackTitle(string seq, bool gameForm, RecordEntry? entry)
        {
            // полный танец, открытый из каталога: заголовок по записи, а не по имени файла (T98c)
            if (entry is { Full: true })
            {
                var dance = entry.Title.Length > 0
                    ? entry.Title
                    : "Танец " + entry.TypeNo.TrimStart('m'); // номер танца в стиле, без буквы m
                return entry.GenreName + " · " + dance;
            }

            var parts = seq.Split('_');
            if (parts.Length < 5)
            {
                return seq;
            }

            if (!gameForm)
            {
                var level = parts[1] == "sBM" ? "базовый" : "продвинутый";
                return parts[0].TrimStart('g') + " · " + level + " · " + parts[4];
            }

            // другой класс или номер без цифр — чужое имя, остаётся как есть
            if (parts[1] != "sBM" && parts[1] != "sFM")
            {
                return seq;
            }

            var number = Regex.Match(parts[4], @"\d+");
            if (!number.Success)
            {
                return seq;
            }

            return RecordCatalog.GenreName(parts[0].TrimStart('g')) + " · "
                + (parts[1] == "sBM" ? "базовая связка " : "продвинутая связка ") + number.Value;
        }
        /// <summary>Скорость (S17): SpeedRatio видео и коэффициент резервных часов, действует и во время воспроизведения.</summary>
        internal void OnSpeedChanged()
        {
            var v = Math.Round(speedSlider.Value, 1);
            if (v < 0.2)
            {
                v = 0.2;
            }

            if (v > 2.0)
            {
                v = 2.0;
            }

            speedFactor = v;
            speedValue.Text = "x" + v.ToString("0.0", CultureInfo.InvariantCulture);
            game.SetSpeed(v);
            preGame.SetSpeed(v); // подсветка ряда «Скорость» на карточке записи следует за любой сменой (S92, T93)
            if (mediaOk)
            {
                media.SpeedRatio = v;
                if (viewCount == 2 && media2Ok)
                {
                    media2.SpeedRatio = v; // скорость действует на оба вида сразу (S131, T109zb)
                }
            }

            fallbackClock.SetRate(v);
            if (musicEnded)
            {
                // часы после конца файла: скорость действует и на них (S4, T98c); на паузе часы стоят
                musicTailClock.SetRate(carrierHalted ? 0 : v);
            }

            restartClockGuardUtc = DateTime.MinValue; // T106h2: линия защиты часов считается с новой скоростью
                               // за всё время от нуля и ложно вернула бы позицию назад при уменьшении
                               // скорости; скачок переоткрытия живёт в первых долях секунды, поэтому
                               // окно после смены скорости не нужно
            RecomputeStopPoseIntervals(); // порог интервалов позы масштабируется скоростью (контракт «Замер по каталогу»)
            ApplySpeedSound(); // смена скорости: применить или снять подготовленный звук (T106b);
                               // при смене ступени файл вариантов открывается заново, его позиция
                               // ставится на время трека с новой ступенью в MediaOpened и тиком
        }
    }
}
