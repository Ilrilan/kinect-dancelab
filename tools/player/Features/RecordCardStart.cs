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

namespace DanceLab.Player
{
    /// <summary>Старт попытки с карточки записи (specs/player/pregame-states.md,
    /// «Записи и показ (старт попытки)»): «Старт» карточки идёт строками таблицы
    /// (T111f4h): действие Record.OfferPreview под условием предложения показа
    /// (S106, T109o2) и Record.Start без условия; запись грузится до тела действия,
    /// попытка выходит из окна.</summary>
    internal sealed class RecordCardStart
    {
        private readonly IRecordCardStartHost host;
        private readonly IRecordCardView preGame;
        private readonly Func<IAttemptActions> attemptFactory;
        private readonly Func<IHistoryActions> historyFactory;
        private readonly Func<ILoginActions> loginFactory;
        private readonly Action<string> loadRecord; // чтение записи — RecordCardLoader

        private IAttemptActions Attempt => attemptFactory();
        private IHistoryActions History => historyFactory();
        private ILoginActions Login => loginFactory();

        public RecordCardStart(IRecordCardStartHost host, IRecordCardView preGame,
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
        private string cardSeq => host.CardSeq; // старт попытки CardSeq только читает (T112a4-b)
        private Options opts { get => host.Opts; set => host.Opts = value; }
        private string? previewOfferShownSeq { get => host.PreviewOfferShownSeq; set => host.PreviewOfferShownSeq = value; }
        private bool mediaOk => host.MediaOk; // старт попытки MediaOk только читает (T112a4-b)
        private ICarrierView media => host.Media; // вид носителя окна (T112s-c6a)
        private int viewCount => host.ViewCount;
        private bool media2Ok => host.Media2Ok; // старт попытки Media2Ok только читает (T112a4-b)
        private ICarrierView media2 => host.Media2; // вид второго носителя окна (T112s-c6a)
        private string? speedSoundFile => host.SpeedSoundFile;
        private ICarrierView speedMedia => host.SpeedMedia; // вид носителя звука скорости окна (T112s-c6a)
        private IRecordCardDuoRun[] duoPlayers => host.DuoPlayers;
        private IReadOnlyList<AttemptRecord> history => host.History;
        private bool carrierHalted => Attempt.CarrierHalted; // данные носителя «стоит или идёт» у владельца — AttemptFeature (C1c-2), только чтение: охраны носителя и часы хвоста музыки

        // --- методы окна и чужих фич, чьи имена зовёт перенесённый код ---
        private void UpdatePlayButton() => Attempt.UpdatePlayButton();
        private void ShowPreGame(bool on) => Login.ShowPreGame(on);
        private void StartAttempt() => Attempt.StartAttempt();
        private bool DuoAttemptOn() => host.DuoAttemptOn();
        private string HistoryPath(string profileId) => History.HistoryPath(profileId);

        /// <summary>Общая часть старта с карточки (T111f4h): запись карточки грузится до
        /// тела действия; пустая карточка — «окно осталось»
        /// (specs/player/pregame-states.md, «Отличия от поведения до таблицы»).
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
            if (viewCount == ViewModes.Max && media2Ok) { media2.Pause(); }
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
        /// <summary>Предложение показа (S106, dance-flow.md, T109o2): в истории профиля нет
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
                        || AttemptHistory.HasRowWithSeq(AttemptHistory.Load(HistoryPath(profileId!)), seq))
                    {
                        return false; // пусто или строка с этим seq есть: предложение не нужно
                    }
                }

                return true;
            }

            return !AttemptHistory.HasRowWithSeq(history, seq);
        }
    }
}
