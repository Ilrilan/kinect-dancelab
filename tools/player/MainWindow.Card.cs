// MainWindow.Card.cs — окно: пересылки области «карточка записи и каталог» в RecordCardFeature
// (T111f5b, specs/player/architecture.md, раздел «Фичи», шаблон выноса). Методы и поля области
// переехали в Features/RecordCardFeature.cs слово в слово; здесь остались пересылки методов, которые
// зовут чужие области окна и проверки, свойство recordCard и явные реализации поверхности окна
// IRecordCardHost (члены окна вне области не менялись).
//
// Поверхности вида (IRecordCardView, IRecordCardGameView) объявлены в файле фичи; вид PreGameChrome
// объявляет IRecordCardView в строке класса PreGameChrome.Card.cs, GameChrome — в частице
// GameChrome.RecordCard.cs (файл GameChrome.cs общий с параллельными задачами).
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.View;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : IRecordCardHost, IRestartClockGuardOps // второй интерфейс: окно защиты часов пишут операции владельца (T112s-c10b)
    {
        private RecordCardFeature? _recordCard;

        /// <summary>Фича карточки записи и каталога (T111f5b): вид и окно передаются поверхностями.
        /// Поверхность хода танца — отложенно (правило 9, T111f3-lite): resolving в момент вызова,
        /// ленивые свойства окна не зацикливаются. Хранилище чтения записи строит окно и передаёт
        /// фиче параметром (T112s-c6c); колбэк заголовка тот же TitleEntry окна.</summary>
        private RecordCardFeature recordCard => _recordCard ??= MakeRecordCard();

        /// <summary>Сборка фичи карточки (T112s-c8a): строку состояния окна вид получает один раз
        /// при создании потребителя (образец UseAttemptElements), дальше показ идёт через
        /// IRecordCardView.ShowStatus.</summary>
        private RecordCardFeature MakeRecordCard()
        {
            preGame.UseCardStatus(status);
            return new RecordCardFeature(this, preGame, game, () => attemptFeature,
                () => mediaFeature, () => historyFeature, () => viewsFeature, () => login, this, this, this, // третий this — IRestartClockGuardOps (T112s-c10b)
                new RecordCardLoader(this, preGame, this, game, () => attemptFeature, () => mediaFeature, () => viewsFeature, TitleEntry)); // окно — и ISecondSceneView (T112s-c6e)
        }

        // --- пересылки (шаблон выноса, шаг 5): зовут другие области окна и проверки ---
        internal void SetStatus(string text) => recordCard.SetStatus(text);
        internal void OpenRecord(string seq) => recordCard.OpenRecord(seq); // internal: Regression/PreGameVoiceSpeedAngleRegression (К16-j)
        internal List<RecordEntry> TakesOf(RecordEntry entry) => recordCard.TakesOf(entry); // internal: StartupRecordShots (T111f8st2)
        private string ResolveTake(string seq) => recordCard.ResolveTake(seq);
        internal void BackToLibrary() => recordCard.BackToLibrary(); // internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2)
        internal void LoadRecord(string seq) => recordCard.LoadRecord(seq); // internal: Regression/UiStartGateRegression.cs, Regression/DuoPlayStartRegression, (T111f8sr)
        internal RecordEntry? TitleEntry(string seq) => recordCard.TitleEntry(seq); // internal: InputWindowHost (T111f8in4)
        internal void OnSpeedChanged(double value) => recordCard.SetSpeed(value); // вход ползка скорости отладочной панели и стартовое значение, WindowChromeSetup (T111f12d)

        // --- поверхности окна (T112a4-b): члены окна вне области, которые зовёт перенесённый
        // код фичи; реализация называется по объявившему интерфейсу, у члена в нескольких
        // поверхностях тело одно, остальные переходят к нему строкой. Строка состояния —
        // операция вида IRecordCardView.ShowStatus, реализует PreGameChrome (T112s-c8a). ---
        void IRecordCardSpeedHost.ShowSpeed(double value, string text)
        {
            debugPanel.SpeedSlider.Value = value;
            debugPanel.SpeedValue.Text = text;
        }
        Options IRecordCardStartHost.Opts { get => opts; set => opts = value; }
        Options IRecordCardLoaderHost.Opts => ((IRecordCardStartHost)this).Opts;
        List<RecordEntry> IRecordCardFeatureHost.Catalog => catalog;
        string IRecordCardFeatureHost.CardSeq { get => cardSeq; set => cardSeq = value; }
        string IRecordCardStartHost.CardSeq => ((IRecordCardFeatureHost)this).CardSeq;
        double IRecordCardSpeedHost.SpeedFactor { get => speedFactor; set => speedFactor = value; }
        double IRecordCardFeatureHost.SpeedFactor => ((IRecordCardSpeedHost)this).SpeedFactor;
        string? IRecordCardStartHost.PreviewOfferShownSeq { get => previewOfferShownSeq; set => previewOfferShownSeq = value; }
        int IRecordCardLoaderHost.SecondViewCorrections { get => secondViewCorrections; set => secondViewCorrections = value; }
        string? IRecordCardLoaderHost.CurrentVideoFile2 { get => carrierState.CurrentVideoFile2; set => carrierState.CurrentVideoFile2 = value; }
        string? IRecordCardLoaderHost.CurrentVideoFile { get => carrierState.CurrentVideoFile; set => carrierState.CurrentVideoFile = value; }
        int IRecordCardFeatureHost.ViewCount => viewsFeature.ViewCount;
        int IRecordCardSpeedHost.ViewCount => ((IRecordCardFeatureHost)this).ViewCount;
        int IRecordCardStartHost.ViewCount => ((IRecordCardFeatureHost)this).ViewCount;
        double IRecordCardLoaderHost.ReferenceGroundShift { get => referenceGroundShift; set => referenceGroundShift = value; }
        IReadOnlyList<AttemptRecord> IRecordCardStartHost.History => history;
        CanonicalTrack? IRecordCardLoaderHost.Track { get => track; set => track = value; }
        Dictionary<string, CamTrack> IRecordCardLoaderHost.CamTracks { get => camTracks; set => camTracks = value; }
        FrameFollower IRecordCardLoaderHost.Follower { get => follower; set => follower = value; }
        string? IRecordCardLoaderHost.CurrentMusicFile { get => carrierState.CurrentMusicFile; set => carrierState.CurrentMusicFile = value; }
        bool IRecordCardLoaderHost.MusicEnded => carrierState.MusicEnded;
        bool IRecordCardSpeedHost.MusicEnded => ((IRecordCardLoaderHost)this).MusicEnded;
        int IRecordCardFeatureHost.MediaGeneration { get => carrierState.MediaGeneration; set => carrierState.MediaGeneration = value; }
        int IRecordCardLoaderHost.MediaGeneration => ((IRecordCardFeatureHost)this).MediaGeneration;
        double IRecordCardLoaderHost.LastVideoSeconds { get => lastVideoSeconds; set => lastVideoSeconds = value; }
        // --- обёртки носителей для поверхностей карточки (T112s-c6a): элементы MediaElement
        // создаёт окно (MainWindow.cs), каждый один раз завёрнут в CarrierView; одна обёртка
        // на элемент, общая для всех мест, которые его отдают ---
        private ICarrierView? _carrierView;
        internal ICarrierView carrierView => _carrierView ??= new CarrierView(media); // internal: переходник CarrierWindowHost (T112s-c6d)
        private ICarrierView? _carrierView2;
        internal ICarrierView carrierView2 => _carrierView2 ??= new CarrierView(media2);
        private ICarrierView? _speedCarrierView;
        internal ICarrierView speedCarrierView => _speedCarrierView ??= new CarrierView(speedMedia);
        ICarrierView IRecordCardFeatureHost.Media => carrierView;
        ICarrierView IRecordCardLoaderHost.Media => ((IRecordCardFeatureHost)this).Media;
        ICarrierView IRecordCardSpeedHost.Media => ((IRecordCardFeatureHost)this).Media;
        ICarrierView IRecordCardStartHost.Media => ((IRecordCardFeatureHost)this).Media;
        ICarrierView IRecordCardFeatureHost.Media2 => carrierView2;
        ICarrierView IRecordCardLoaderHost.Media2 => ((IRecordCardFeatureHost)this).Media2;
        ICarrierView IRecordCardSpeedHost.Media2 => ((IRecordCardFeatureHost)this).Media2;
        ICarrierView IRecordCardStartHost.Media2 => ((IRecordCardFeatureHost)this).Media2;
        ICarrierView IRecordCardFeatureHost.SpeedMedia => speedCarrierView;
        ICarrierView IRecordCardStartHost.SpeedMedia => ((IRecordCardFeatureHost)this).SpeedMedia;
        IGhostCanvasView IRecordCardLoaderHost.Ghost => ghost;
        // SecondSceneCanvases ушла на ISecondSceneView.SecondSceneLayers (T112s-c6e)
        IGhostCanvasView IRecordCardLoaderHost.ZoneGhostLeft => duoScreen.ZoneGhostLeft;
        IGhostCanvasView IRecordCardLoaderHost.ZoneGhostRight => duoScreen.ZoneGhostRight;
        bool IRecordCardLoaderHost.MediaOk => carrierState.MediaOk;
        bool IRecordCardFeatureHost.MediaOk => ((IRecordCardLoaderHost)this).MediaOk;
        bool IRecordCardSpeedHost.MediaOk => ((IRecordCardLoaderHost)this).MediaOk;
        bool IRecordCardStartHost.MediaOk => ((IRecordCardLoaderHost)this).MediaOk;
        bool IRecordCardLoaderHost.VideoOk { get => carrierState.VideoOk; set => carrierState.VideoOk = value; }
        bool IRecordCardLoaderHost.Media2Ok => carrierState.Media2Ok;
        bool IRecordCardFeatureHost.Media2Ok => ((IRecordCardLoaderHost)this).Media2Ok;
        bool IRecordCardSpeedHost.Media2Ok => ((IRecordCardLoaderHost)this).Media2Ok;
        bool IRecordCardStartHost.Media2Ok => ((IRecordCardLoaderHost)this).Media2Ok;
        string? IRecordCardFeatureHost.SpeedSoundFile => carrierState.SpeedSoundFile;
        string? IRecordCardStartHost.SpeedSoundFile => ((IRecordCardFeatureHost)this).SpeedSoundFile;
        string? IRecordCardLoaderHost.CurrentCamera { get => viewsFeature.CurrentCamera; set => viewsFeature.CurrentCamera = value; }
        string? IRecordCardLoaderHost.ViewCamera => viewCamera;
        UiMode IRecordCardLoaderHost.UiMode => settingsState.UiMode;
        DateTime IRecordCardSpeedHost.RestartClockGuardUtc => restartState.ClockGuardUtc; // запись — операцией владельца (T112s-c10b)

        // --- операции владельца над окном защиты часов (T112s-c10b): фичи пишут его через
        // IRestartClockGuardOps, окно отдаёт себя фичам при создании; момент и порядок записи
        // прежние, запись делает состояние restartState своими операциями (ревью: единственный
        // писатель ClockGuardUtc — RestartState); Arm остаётся, потому что оба члена требует
        // интерфейс, хотя фичи зовут только Clear ---
        void IRestartClockGuardOps.ClearRestartClockGuard() => restartState.ClearClockGuard();
        void IRestartClockGuardOps.ArmRestartClockGuard(DateTime nowUtc) => restartState.ArmClockGuard(nowUtc);
        IRecordCardClock IRecordCardLoaderHost.FallbackClock => fallbackClockForward;
        IRecordCardClock IRecordCardSpeedHost.FallbackClock => ((IRecordCardLoaderHost)this).FallbackClock;
        IRecordCardClock IRecordCardSpeedHost.MusicTailClock => musicTailClockForward;
        IRecordCardDuoRun[] IRecordCardStartHost.DuoPlayers => duoPlayersForward;
        double IRecordCardFeatureHost.ClockSeconds() => ClockSeconds();
        Dictionary<string, CamTrack> IRecordCardLoaderHost.LoadCamRoot(string path) => LoadCamRoot(path);
        string IRecordCardFeatureHost.RepoRoot() => RepoRoot();
        string IRecordCardLoaderHost.RepoRoot() => ((IRecordCardFeatureHost)this).RepoRoot();
        bool IRecordCardStartHost.DuoAttemptOn() => DuoAttemptOn();

        /// <summary>Часы носителя: StopwatchLike (вынесен из окна в StopwatchLike.cs, T111f8f) под
        /// интерфейсом IMusicClock, фича зовёт Restart/SetRate через IRecordCardClock; адаптер
        /// пересылает к часам состояния окна (поведение то же).</summary>
        private IRecordCardClock? _fallbackClockForward;
        private IRecordCardClock fallbackClockForward => _fallbackClockForward ??= new ClockForward(this, fallback: true);
        private IRecordCardClock? _musicTailClockForward;
        private IRecordCardClock musicTailClockForward => _musicTailClockForward ??= new ClockForward(this, fallback: false);

        /// <summary>Игроки пары: PlayerRun — закрытый вложенный тип окна; адаптер отдаёт фиче ProfileId.
        /// Один набор адаптеров на состав пары (T111f5b2, правка критика): состав фиксирован — поле
        /// duoPlayers только для чтения и создаётся с окном, элементы не переназначаются, поэтому
        /// набор кешируется лениво и заменяется только с новым составом пары.</summary>
        private IRecordCardDuoRun[]? _duoPlayersForward;
        private IRecordCardDuoRun[] duoPlayersForward => _duoPlayersForward ??= new IRecordCardDuoRun[]
        {
            new DuoRunForward(duoPlayers[0]),
            new DuoRunForward(duoPlayers[1]),
        };

        /// <summary>Пересылка к часам окна: ровно члены, которые зовёт перенесённый код фичи.</summary>
        private sealed class ClockForward : IRecordCardClock
        {
            private readonly MainWindow window;
            private readonly bool fallback;

            public ClockForward(MainWindow window, bool fallback)
            {
                this.window = window;
                this.fallback = fallback;
            }

            public void Restart()
            {
                if (fallback) { window.restartState.FallbackClock.Restart(); } else { window.carrierState.MusicTailClock.Restart(); }
            }

            public void SetRate(double rate)
            {
                if (fallback) { window.restartState.FallbackClock.SetRate(rate); } else { window.carrierState.MusicTailClock.SetRate(rate); }
            }
        }

        /// <summary>Пересылка к игроку пары: ровно члены, которые зовут перенесённый код карточки
        /// и истории (T111f5b2: историю зовёт через тот же набор адаптеров duoPlayersForward).</summary>
        private sealed class DuoRunForward : IRecordCardDuoRun
        {
            private readonly PlayerRun run;

            public DuoRunForward(PlayerRun run) { this.run = run; }

            public string? ProfileId => run.ProfileId;

            // Состояние попытки одного игрока (T107d) живёт в soloBody; окно отдаёт его операциями
            // и чтениями IAttemptActions фичи попытки (T112a4-a); игрок пары держит те же поля в своём PlayerRun.
            public bool AttemptOpen { get => run.AttemptOpen; set => run.AttemptOpen = value; }

            public AttemptScore? LastScore => run.LastScore;

            public double CoverageSum => run.CoverageSum;

            public int CoverageCount => run.CoverageCount;
        }

        // --- T111f8mw: члены перенесены сюда из MainWindow.cs по основному месту использования, текст без изменений ---
        /// <summary>Данные cams.json записи (камера → CamTrack), как у follower; тур (S34) берёт рамки cur* отсюда.</summary>
        internal Dictionary<string, CamTrack> camTracks = new Dictionary<string, CamTrack>();
        internal string? previewOfferShownSeq;       // запись, которой предложение показа уже показывали (S106, T109o2) // internal: Regression/UiPreviewOfferRegression.cs (T111f8sr)
    }
}
