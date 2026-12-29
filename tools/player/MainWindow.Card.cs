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
    internal sealed partial class MainWindow : IRecordCardHost
    {
        private RecordCardFeature? _recordCard;

        /// <summary>Фича карточки записи и каталога (T111f5b): вид и окно передаются поверхностями.
        /// Поверхность хода танца — отложенно (правило 9, T111f3-lite): resolving в момент вызова,
        /// ленивые свойства окна не зацикливаются.</summary>
        private RecordCardFeature recordCard => _recordCard ??= new RecordCardFeature(this, preGame, game, () => attemptFeature,
            () => mediaFeature, () => historyFeature, () => viewsFeature, () => login);

        // --- пересылки (шаблон выноса, шаг 5): зовут другие области окна и проверки ---
        internal void SetStatus(string text) => recordCard.SetStatus(text);
        internal void OpenRecord(string seq) => recordCard.OpenRecord(seq); // internal: Regression/PreGameVoiceSpeedAngleRegression (К16-j)
        internal List<RecordEntry> TakesOf(RecordEntry entry) => recordCard.TakesOf(entry); // internal: StartupRecordShots (T111f8st2)
        private string ResolveTake(string seq) => recordCard.ResolveTake(seq);
        internal void BackToLibrary() => recordCard.BackToLibrary(); // internal: Regression/CatalogRingCardsRegression, CatalogRunsRegression, CatalogUi (К16-cat2)
        internal void LoadRecord(string seq) => recordCard.LoadRecord(seq); // internal: Regression/UiStartGateRegression.cs, Regression/DuoPlayStartRegression, (T111f8sr)
        internal RecordEntry? TitleEntry(string seq) => recordCard.TitleEntry(seq); // internal: InputWindowHost (T111f8in4)
        internal void OnSpeedChanged(double value) => recordCard.SetSpeed(value); // вход ползка скорости отладочной панели и стартовое значение, WindowChromeSetup (T111f12d)

        // --- IRecordCardHost: члены окна вне области, которые зовёт перенесённый код фичи ---
        TextBlock IRecordCardHost.Status => status;
        void IRecordCardHost.ShowSpeed(double value, string text)
        {
            debugPanel.SpeedSlider.Value = value;
            debugPanel.SpeedValue.Text = text;
        }
        Options IRecordCardHost.Opts { get => opts; set => opts = value; }
        List<RecordEntry> IRecordCardHost.Catalog { get => catalog; set => catalog = value; }
        AttemptScorer? IRecordCardHost.Scorer { get => scorer; set => scorer = value; }
        AttemptScore? IRecordCardHost.LastScore { get => lastScore; set => lastScore = value; }
        bool IRecordCardHost.AttemptOpen { get => attemptOpen; set => attemptOpen = value; }
        double IRecordCardHost.CoverageSum { get => soloBody.CoverageSum; set => soloBody.CoverageSum = value; }
        int IRecordCardHost.CoverageCount { get => soloBody.CoverageCount; set => soloBody.CoverageCount = value; }
        double IRecordCardHost.LastScoredT { get => lastScoredT; set => lastScoredT = value; }
        GhostLengths IRecordCardHost.GhostLen { get => ghostLen; set => ghostLen = value; }
        string IRecordCardHost.CardSeq { get => cardSeq; set => cardSeq = value; }
        double IRecordCardHost.SpeedFactor { get => speedFactor; set => speedFactor = value; }
        string? IRecordCardHost.PreviewOfferShownSeq { get => previewOfferShownSeq; set => previewOfferShownSeq = value; }
        int IRecordCardHost.SecondViewCorrections { get => secondViewCorrections; set => secondViewCorrections = value; }
        string? IRecordCardHost.CurrentVideoFile2 { get => carrierState.CurrentVideoFile2; set => carrierState.CurrentVideoFile2 = value; }
        string? IRecordCardHost.CurrentVideoFile { get => carrierState.CurrentVideoFile; set => carrierState.CurrentVideoFile = value; }
        int IRecordCardHost.ViewCount => viewsFeature.ViewCount;
        double IRecordCardHost.ReferenceGroundShift { get => referenceGroundShift; set => referenceGroundShift = value; }
        IReadOnlyList<AttemptRecord> IRecordCardHost.History => history;
        CanonicalTrack? IRecordCardHost.Track { get => track; set => track = value; }
        Dictionary<string, CamTrack> IRecordCardHost.CamTracks { get => camTracks; set => camTracks = value; }
        FrameFollower IRecordCardHost.Follower { get => follower; set => follower = value; }
        ScoringParams IRecordCardHost.AttemptParams => settingsState.AttemptParams;
        string? IRecordCardHost.CurrentMusicFile { get => carrierState.CurrentMusicFile; set => carrierState.CurrentMusicFile = value; }
        bool IRecordCardHost.MusicEnded { get => carrierState.MusicEnded; set => carrierState.MusicEnded = value; }
        int IRecordCardHost.MediaGeneration { get => carrierState.MediaGeneration; set => carrierState.MediaGeneration = value; }
        double IRecordCardHost.LastVideoSeconds { get => lastVideoSeconds; set => lastVideoSeconds = value; }
        MediaElement IRecordCardHost.Media => media;
        MediaElement IRecordCardHost.Media2 => media2;
        MediaElement IRecordCardHost.SpeedMedia => speedMedia;
        GhostCanvas IRecordCardHost.Ghost => ghost;
        GhostCanvas IRecordCardHost.SecondGhost => secondGhost;
        GhostCanvas IRecordCardHost.SecondUserLeft => secondUserLeft;   // слои игроков второй сцены (S6, T109ze-b)
        GhostCanvas IRecordCardHost.SecondUserRight => secondUserRight;
        GhostCanvas IRecordCardHost.ZoneGhostLeft => duoScreen.ZoneGhostLeft;
        GhostCanvas IRecordCardHost.ZoneGhostRight => duoScreen.ZoneGhostRight;
        bool IRecordCardHost.MediaOk { get => carrierState.MediaOk; set => carrierState.MediaOk = value; }
        bool IRecordCardHost.VideoOk { get => carrierState.VideoOk; set => carrierState.VideoOk = value; }
        bool IRecordCardHost.Media2Ok { get => carrierState.Media2Ok; set => carrierState.Media2Ok = value; }
        string? IRecordCardHost.SpeedSoundFile => carrierState.SpeedSoundFile;
        string? IRecordCardHost.CurrentCamera { get => viewsFeature.CurrentCamera; set => viewsFeature.CurrentCamera = value; }
        string? IRecordCardHost.ViewCamera => viewCamera;
        UiMode IRecordCardHost.UiMode => settingsState.UiMode;
        DateTime IRecordCardHost.RestartClockGuardUtc { get => restartState.ClockGuardUtc; set => restartState.ClockGuardUtc = value; }
        IRecordCardClock IRecordCardHost.FallbackClock => fallbackClockForward;
        IRecordCardClock IRecordCardHost.MusicTailClock => musicTailClockForward;
        IRecordCardDuoRun[] IRecordCardHost.DuoPlayers => duoPlayersForward;
        double IRecordCardHost.ClockSeconds() => ClockSeconds();
        Dictionary<string, CamTrack> IRecordCardHost.LoadCamRoot(string path) => LoadCamRoot(path);
        string IRecordCardHost.RepoRoot() => RepoRoot();
        bool IRecordCardHost.DuoAttemptOn() => DuoAttemptOn();

        /// <summary>Часы носителя: StopwatchLike — закрытый вложенный тип окна, фича зовёт Restart/SetRate
        /// через IRecordCardClock; адаптер пересылает к полю окна (поведение то же).</summary>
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

            public bool AttemptOpen { get => run.AttemptOpen; set => run.AttemptOpen = value; }

            public AttemptScore? LastScore => run.LastScore;

            public double CoverageSum => run.CoverageSum;

            public int CoverageCount => run.CoverageCount;
        }

        // --- T111f8mw: члены перенесены сюда из MainWindow.cs по основному месту использования, текст без изменений ---
        /// <summary>Данные cams.json записи (камера → CamTrack), как у follower; тур (S34) берёт рамки cur* отсюда.</summary>
        internal Dictionary<string, CamTrack> camTracks = new Dictionary<string, CamTrack>();
        // Счётчик оценки и последняя оценка одного игрока (T107d): состояние живёт в soloBody,
        // у окна прежние имена полей; игрок пары держит те же поля в своём PlayerRun.
        private AttemptScorer? scorer { get => soloBody.Scorer; set => soloBody.Scorer = value; }
        // время трека последней оценки одного игрока (пауза и повторный кадр оценку не повторяют, T107d):
        // соло — из soloBody, игрок пары держит своё
        private double lastScoredT { get => soloBody.LastScoredT; set => soloBody.LastScoredT = value; }
                                                    // открывается, подсказка «Войдите в кадр целиком» (регрессия ui, T109zg)
        internal string? previewOfferShownSeq;       // запись, которой предложение показа уже показывали (S106, T109o2) // internal: Regression/UiPreviewOfferRegression.cs (T111f8sr)
    }
}
