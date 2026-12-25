// RecordCardStart.cs — старт попытки с карточки записи и предложение показа (T111f8sl3,
// правило размеров файлов): методы группы переехали из RecordCardFeature.cs слово в слово,
// поведение не меняется. Чтение записи приходит колбэком loadRecord (чтение записи — отдельная
// сущность RecordCardLoader); состояние окна фича читает и меняет через host, команды чужих
// фич — через их поверхности, как раньше.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Старт попытки с карточки записи (specs/player/trial-pregame-states.md,
    /// «Записи и показ (старт попытки)»): «Старт» карточки ветвится предложением показа
    /// (S106, T109o2), запись грузится до тела действия, попытка выходит из окна.</summary>
    internal sealed class RecordCardStart
    {
        private readonly IRecordCardHost host;
        private readonly IRecordCardView preGame;
        private readonly Func<IAttemptActions> attemptFactory;
        private readonly Func<IHistoryActions> historyFactory;
        private readonly Func<ILoginActions> loginFactory;
        private readonly Action<string> loadRecord; // чтение записи — RecordCardLoader

        private IAttemptActions Attempt => attemptFactory();
        private IHistoryActions History => historyFactory();
        private ILoginActions Login => loginFactory();

        public RecordCardStart(IRecordCardHost host, IRecordCardView preGame,
            Func<IAttemptActions> attempt, Func<IHistoryActions> history, Func<ILoginActions> login,
            Action<string> loadRecord)
        {
            this.host = host;
            this.preGame = preGame;
            this.attemptFactory = attempt;
            this.historyFactory = history;
            this.loginFactory = login;
            this.loadRecord = loadRecord;
        }

        // --- члены окна вне области, чьи имена зовёт перенесённый код (через host) ---
        private string cardSeq { get => host.CardSeq; set => host.CardSeq = value; }
        private Options opts { get => host.Opts; set => host.Opts = value; }
        private string? previewOfferShownSeq { get => host.PreviewOfferShownSeq; set => host.PreviewOfferShownSeq = value; }
        private bool mediaOk { get => host.MediaOk; set => host.MediaOk = value; }
        private MediaElement media => host.Media;
        private int viewCount => host.ViewCount;
        private bool media2Ok { get => host.Media2Ok; set => host.Media2Ok = value; }
        private MediaElement media2 => host.Media2;
        private string? speedSoundFile => host.SpeedSoundFile;
        private MediaElement speedMedia => host.SpeedMedia;
        private IRecordCardDuoRun[] duoPlayers => host.DuoPlayers;
        private IReadOnlyList<TrialAttempt> history => host.History;
        private bool carrierHalted => Attempt.CarrierHalted; // данные носителя «стоит или идёт» у владельца — AttemptFeature (C1c-2), только чтение: охраны носителя и часы хвоста музыки

        // --- методы окна и чужих фич, чьи имена зовёт перенесённый код ---
        private void UpdatePlayButton() => Attempt.UpdatePlayButton();
        private void ShowPreGame(bool on) => Login.ShowPreGame(on);
        private void StartAttempt() => Attempt.StartAttempt();
        private bool DuoAttemptOn() => host.DuoAttemptOn();
        private string HistoryPath(string profileId) => History.HistoryPath(profileId);

        /// <summary>Запись карточки для чтения вне загрузки (T111f4h) — тот же член, что
        /// RecordCardFeature.CardSeq: условие строки «Старта» вычисляется до действия.</summary>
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
        /// (specs/player/trial-pregame-states.md, «Отличия от поведения до таблицы»).
        /// Чтение записи — колбэк loadRecord (сущность RecordCardLoader, T111f8sl3).</summary>
        private bool LoadCardRecord()
        {
            if (cardSeq.Length == 0) { return false; }
            opts = opts.WithSeq(cardSeq);
            loadRecord(opts.Seq);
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
    }
}
