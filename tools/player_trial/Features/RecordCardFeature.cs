// RecordCardFeature.cs — фича «карточка записи и каталог» (T111f5b, specs/player/trial-architecture.md,
// раздел «Фичи», шаблон выноса): методы и поля области переехали из MainWindow.Card.cs и MainWindow.cs
// слово в слово, поведение не меняется (принцип 11). Зависимости — две узкие поверхности
// (IRecordCardView — PreGameChrome, IRecordCardGameView — GameChrome) и поверхность окна
// IRecordCardHost на время переноса; устройства и ядро фича получает напрямую.
// T111f8sl3 (правило размеров файлов): изолированные части вынесены в свои типы —
// RecordCardTakes (ряд исполнений), RecordCardStart (старт попытки и предложение показа),
// RecordCardLoader (чтение записи), RecordCardTitles (заголовок трека); здесь прежние имена
// и сигнатуры — обёртки над сущностями, поведение не меняется.
// T111f8sl23 (правило размеров файлов): интерфейсы фичи переехали в свои файлы
// (IRecordCardView, IRecordCardGameView, IRecordCardActions, IRecordCardHost,
// IRecordCardClock, IRecordCardDuoRun), смену скорости ведёт RecordCardSpeed, запись для
// заголовка трека — RecordCardTitleLookup; здесь прежние имена и сигнатуры — обёртки.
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
        private readonly RecordCardTakes takes;   // ряд исполнений связки (T111f8sl3)
        private readonly RecordCardStart start;   // старт попытки и предложение показа (T111f8sl3)
        private readonly RecordCardLoader loader; // чтение записи (T111f8sl3)
        private readonly RecordCardSpeed speed;   // смена скорости (T111f8sl23)
        private readonly RecordCardTitleLookup titleLookup; // запись для заголовка трека (T111f8sl23)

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
            takes = new RecordCardTakes(() => host.Catalog);
            loader = new RecordCardLoader(host, game, attempt, media, views, TitleEntry);
            start = new RecordCardStart(host, preGame, attempt, history, login, LoadRecord);
            speed = new RecordCardSpeed(host, preGame, game, attempt, media);
            titleLookup = new RecordCardTitleLookup(() => host.Catalog, host.RepoRoot);
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3-2): методы
        // остаются internal, члены поверхности ведут к ним. ---
        void IRecordCardActions.SetStatus(string text) => SetStatus(text);

        void IRecordCardActions.BackToLibrary() => BackToLibrary();

        RecordEntry? IRecordCardActions.TitleEntry(string seq) => TitleEntry(seq);

        // --- члены окна вне области, чьи имена зовёт перенесённый код (через поверхности host);
        // члены для сущностей «ряд исполнений», «старт попытки», «чтение записи», «смена
        // скорости» переехали в свои типы (T111f8sl3, T111f8sl23) ---
        private TextBlock status => host.Status;
        private List<RecordEntry> catalog { get => host.Catalog; set => host.Catalog = value; }

        // --- поля окна вне области, чьи имена зовёт перенесённый код (через host) ---
        private string cardSeq { get => host.CardSeq; set => host.CardSeq = value; }
        private double speedFactor { get => host.SpeedFactor; set => host.SpeedFactor = value; }
        private int viewCount => host.ViewCount;
        private int mediaGeneration { get => host.MediaGeneration; set => host.MediaGeneration = value; }
        private MediaElement media => host.Media;
        private MediaElement media2 => host.Media2;
        private MediaElement speedMedia => host.SpeedMedia;
        private bool carrierHalted => Attempt.CarrierHalted; // данные носителя «стоит или идёт» у владельца — AttemptFeature (C1c-2), только чтение: охраны носителя и часы хвоста музыки
        private bool mediaOk { get => host.MediaOk; set => host.MediaOk = value; }
        private bool media2Ok { get => host.Media2Ok; set => host.Media2Ok = value; }
        private string? speedSoundFile => host.SpeedSoundFile;

        // --- методы окна вне области, чьи имена зовёт перенесённый код (через host) ---
        private void EnsureHistory() => History.EnsureHistory();
        private void UpdateCardViewCamera() => Views.UpdateCardViewCamera();
        private void UpdatePlayButton() => Attempt.UpdatePlayButton();
        private void ShowPreGame(bool on) => Login.ShowPreGame(on);
        private double ClockSeconds() => host.ClockSeconds();
        private void AppendAttemptsForAll(bool done, double sec) => History.AppendAttemptsForAll(done, sec);
        private void RecomputeStopPoseIntervals() => Attempt.RecomputeStopPoseIntervals();
        private void ApplySpeedSound() => Media.ApplySpeedSound();
        private string RepoRoot() => host.RepoRoot();

        // --- методы области (перенесены из MainWindow.Card.cs слово в слово); выбор исполнений
        // переехал в RecordCardTakes (T111f8sl3), запись для заголовка — в RecordCardTitleLookup,
        // смена скорости — в RecordCardSpeed (T111f8sl23) ---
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
            takes.Remember(entry, seq); // выбор исполнений запоминается в ряде исполнений (T95, T111f8sl3)
            preGame.SetRecord(entry);
            preGame.SetTakes(TakesOf(entry), entry);
            preGame.Show(PreGameScreen.Record);
            preGame.SetSpeed(speedFactor); // подсветка ряда «Скорость» на карточке (S92, T93)
            UpdateCardViewCamera(); // строка «Ракурс» карточки по исполнению cardSeq (раздел 13, T108c)
        }
        /// <summary>Исполнения связки записи (T95, раздел 5) — сущность RecordCardTakes
        /// (T111f8sl3): имя и сигнатура прежние, тело в ряде исполнений.</summary>
        internal List<RecordEntry> TakesOf(RecordEntry entry) => takes.TakesOf(entry);
        /// <summary>Открытие связки из библиотеки (T95, раздел 5) — сущность RecordCardTakes
        /// (T111f8sl3): имя и сигнатура прежние, тело в ряде исполнений.</summary>
        internal string ResolveTake(string seq) => takes.ResolveTake(seq);
        /// <summary>Запись карточки для чтения вне загрузки (T111f4h): условие строки
        /// «Старта» вычисляется до действия, когда запись ещё не загружена.</summary>
        internal string CardSeq => cardSeq;
        /// <summary>«Старт» на карточке записи (S66) — сущность RecordCardStart (T111f8sl3):
        /// имя и сигнатура прежние, тело в старте попытки.</summary>
        internal void StartFromCard() => start.StartFromCard();
        /// <summary>Действие Record.OfferPreview строки «Старт» под условием предложения
        /// показа (S106, T109o2, T111f4h) — сущность RecordCardStart (T111f8sl3).</summary>
        internal void OfferPreview() => start.OfferPreview();
        /// <summary>Действие Record.Start строк «Старта», «Сразу танцевать» и «Танцевать»
        /// после показа без условия (T111f4h) — сущность RecordCardStart (T111f8sl3).</summary>
        internal void StartRecord() => start.StartRecord();
        /// <summary>Предложение показа (S106, trial-dance-flow.md, T109o2) — сущность
        /// RecordCardStart (T111f8sl3): имя и сигнатура прежние, тело в старте попытки.</summary>
        internal bool PreviewOfferWanted(string seq) => start.PreviewOfferWanted(seq);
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
        /// <summary>Загрузка записи: эталон, камеры, видео (specs/player/trial-pre-game.md,
        /// S66, T70) — сущность RecordCardLoader (T111f8sl3): имя и сигнатура прежние,
        /// тело в чтении записи.</summary>
        internal void LoadRecord(string seq) => loader.LoadRecord(seq);
        /// <summary>Запись для заголовка трека (T98c) — сущность RecordCardTitleLookup
        /// (T111f8sl23): имя и сигнатура прежние, тело в поиске записи для заголовка.</summary>
        internal RecordEntry? TitleEntry(string seq) => titleLookup.TitleEntry(seq);
        /// <summary>Название трека для игрового экрана (specs/player/trial-labels.md, раздел 3) —
        /// сущность RecordCardTitles (T111f8sl3): имя и сигнатура прежние, тело в заголовке трека
        /// (зовут MainWindow.Card.cs и прежние тесты).</summary>
        internal static string GameTrackTitle(string seq, bool gameForm, RecordEntry? entry)
            => RecordCardTitles.GameTrackTitle(seq, gameForm, entry);
        /// <summary>Скорость (S17) — сущность RecordCardSpeed (T111f8sl23): имя и сигнатура
        /// прежние, тело в смене скорости.</summary>
        internal void OnSpeedChanged() => speed.OnSpeedChanged();
    }
}
