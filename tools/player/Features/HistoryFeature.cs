// HistoryFeature — фича «история попыток, рекомендации и советчик» (specs/player/
// architecture.md, раздел «Фичи», T111f5c): методы области переехали из
// MainWindow.Advisor.cs и MainWindow.Journal.cs слово в слово (принципы 1, 2, 4, 5, 7, 11).
// Показ — через IHistoryView (реализует PreGameChrome, файл PreGameChrome.Profiles.cs),
// члены окна вне области — через IHistoryHost (реализует MainWindow явными реализациями
// в MainWindow.Advisor.cs). Общее состояние приложения и флаги хода танца — в окне,
// доступ через IHistoryHost. Чужие фичи — через узкие поверхности, переданные
// конструктором: ISceneSetupActions и ISceneCheckActions (правило 9, T111f5b3).
// Дробление файла (T111f8sd7): поверхности IHistoryView/IHistoryHost/IHistoryActions —
// в своих файлах, отображение каталога — HistoryCatalogInfo и DanceRefCatalog, раздел
// «Что потренировать дальше» — NextUpAdvisor; тела переехали слово в слово, имена и
// сигнатуры членов фичи прежние (их читают окно, регрессии и тесты).
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Фича «история попыток, рекомендации и советчик»: чтение и запись истории
    /// профиля, пересчёт вариантов «Что потренировать дальше», запуск локальной модели
    /// советчика и ответ её применением. Поведение не менялось: методы перенесены
    /// слово в слово (T111f5c).</summary>
    internal sealed class HistoryFeature : IHistoryActions
    {
        private readonly IHistoryHost host;

        private readonly IHistoryView view;

        private readonly ISceneSetupActions sceneSetup; // фича настройки сцены: признак и выход без сохранения (T111f5b3)
        private readonly ISceneCheckActions sceneCheck; // фича быстрой проверки: признаки проверки и итога (T111f5b3)
        private readonly Func<IRecordCardActions> cardFactory; // лениво: карточка зовёт историю в ответ (правило 9, T111f5b3-2)
        private readonly Func<IAttemptActions> attemptFactory; // лениво: состояние попытки читают и закрывают операции (T112a4-a)
        private readonly DanceRefCatalog danceRefCatalog = new DanceRefCatalog(); // кеш танцев каталога (T111f8sd7)
        private readonly NextUpAdvisor advisorFlow; // раздел «Что потренировать дальше» (T111f8sd7)

        /// <summary>Фича карточки записи: resolving в момент вызова, не в конструкторе
        /// (правило 9, T111f5b3-2).</summary>
        private IRecordCardActions Card => cardFactory();

        internal IClock Clock { get; set; } = SystemClock.Instance; // часы штампа записи попытки (T112s-a7)

        internal HistoryFeature(IHistoryHost host, IHistoryView view,
            ISceneSetupActions sceneSetup, ISceneCheckActions sceneCheck,
            Func<IAttemptActions> attempt, Func<IRecordCardActions> card, INextUpAdvisorHost advisorHost)
        {
            this.host = host;
            this.view = view;
            this.sceneSetup = sceneSetup;
            this.sceneCheck = sceneCheck;
            this.attemptFactory = attempt;
            this.cardFactory = card;
            advisorFlow = new NextUpAdvisor(advisorHost, view, this); // советнику — его поверхность окна (T112a4-c)
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3): методы
        // остаются internal, члены поверхности ведут к ним. ---
        void IHistoryActions.EnsureHistory() => EnsureHistory();

        void IHistoryActions.DeleteHistoryFile(string profileId) => DeleteHistoryFile(profileId);

        void IHistoryActions.AppendAttemptsForAll(bool done, double sec) => AppendAttemptsForAll(done, sec);

        string IHistoryActions.HistoryPath(string profileId) => HistoryPath(profileId);

        void IHistoryActions.CatalogHistoryFields(out string style, out string level, out string typeNo, out string title)
            => CatalogHistoryFields(out style, out level, out typeNo, out title);

        // --- Поля области: их читают пересылки окна (history/historyOwner/demoHistory,
        // MainWindow.cs) и проверки (danceRefs/advisorEverOpened/advisorLast,
        // MainWindow.Advisor.cs); имена и доступность прежние (T111f5c, T111f8sd7). ---

        /// <summary>История попыток текущего профиля в памяти окна (history, раздел 6,
        /// T103d2a): читается при первом показе экрана профиля или карточки записи (не при старте
        /// окна), держится до смены профиля и пополняется после каждой записанной попытки.</summary>
        internal IReadOnlyList<AttemptRecord> history = Array.Empty<AttemptRecord>();

        /// <summary>Чей список в history: id профиля, в состояниях снимков — с префиксом демо-
        /// режима; смена профиля сбрасывает список при следующем EnsureHistory.</summary>
        internal string historyOwner = string.Empty;

        /// <summary>Признак демонстрационной истории (history, раздел 7, S12): в состояниях
        /// снимков history и next-up список берётся из DemoHistory.Build(), рабочий файл истории
        /// не читается и не меняется.</summary>
        internal bool demoHistory;

        /// <summary>Танцы каталога для правил рекомендаций (DanceRef, history, раздел 4,
        /// T103d2b): строится один раз на каталог окна; строит DanceRefCatalog (T111f8sd7).</summary>
        internal List<DanceRef>? danceRefs;

        /// <summary>Модель запускалась хотя бы раз за прогон окна: проверка снимков в регрессии (T103d2b).</summary>
        internal bool advisorEverOpened;

        /// <summary>Исход последнего запроса к модели; шаг --live-advisor пишет его строкой журнала (T103d2b).</summary>
        internal AdvisorAskOutcome? advisorLast;

        /// <summary>Исход запроса к модели для шага живой проверки: ответ или причина, секунды,
        /// итог проверки ответа (T103d2b).</summary>
        internal sealed class AdvisorAskOutcome
        {
            public bool Answered;

            public double Seconds;

            public string Text = string.Empty;

            public bool CheckOk;

            public string CheckReason = string.Empty;
        }

        // --- Методы области истории (тела прежние; варианты и модель — в NextUpAdvisor,
        // отображение каталога — в HistoryCatalogInfo и DanceRefCatalog, T111f8sd7) ---

        /// <summary>Файл истории профиля (specs/player/history.md, раздел 1, T103c):
        /// history/&lt;id профиля&gt;.jsonl в каталоге файла профилей.</summary>
        internal string HistoryPath(string profileId) =>
            Path.Combine(Path.GetDirectoryName(host.ProfilesPath) ?? string.Empty, "history", profileId + ".jsonl");

        /// <summary>История для показа (history, раздел 6, T103d2a): читается при первом
        /// показе экрана профиля или карточки записи (не при старте окна), из файла текущего
        /// профиля; в состояниях снимков с демонстрационной историей — DemoHistory.Build(),
        /// файл не читается. Смена профиля сбрасывает список: у нового владельца он читается
        /// заново. Повторный вызов с тем же владельцем список не перечитывает.</summary>
        internal void EnsureHistory()
        {
            var profileId = host.Profiles.CurrentId ?? string.Empty;
            var owner = (demoHistory ? "demo|" : string.Empty) + profileId;
            if (historyOwner == owner)
            {
                return;
            }

            historyOwner = owner;
            history = demoHistory
                ? DemoHistory.Build()
                : profileId.Length == 0 ? Array.Empty<AttemptRecord>() : AttemptHistory.Load(HistoryPath(profileId));
            view.SetHistory(history);
            RefreshRecommendations(); // варианты «Что потренировать дальше» по новой истории (T103d2b)
        }

        /// <summary>Длительность танца по тому, что окно знает о записи: время последнего кадра
        /// эталона (как на тике при конце записи); эталона нет — 0.</summary>
        internal double TrackDurationSec() =>
            host.Track != null && host.Track.Frames.Count > 0 ? host.Track.Frames[host.Track.Frames.Count - 1].TSec : 0.0;

        /// <summary>Удаление профиля удаляет его историю (S4); файла нет — делать нечего. Ошибка
        /// удаление профиля не ломает — отладочная печать.</summary>
        internal void DeleteHistoryFile(string profileId)
        {
            try
            {
                var path = HistoryPath(profileId);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception ex)
            {
                // служебный текст исключения — только в отладке (labels, раздел 5, T103d2a)
                host.SayDebug(host.UiMode == UiMode.Game
                    ? "История профиля не удалена."
                    : "История профиля не удалена. " + ex.Message);
            }
        }

        /// <summary>Запись попытки одиночной игры (specs/player/history.md, раздел 2, T103c):
        /// те же поля окна, что были — оценка, профиль и накопители soloBody (T107d).</summary>
        internal void AppendAttempt(bool done, double sec)
        {
            var attempt = attemptFactory(); // состояние попытки — операции фичи попытки (T112a4-a)
            var open = attempt.AttemptOpen;
            attempt.CloseAttempt(); // вызов означает конец попытки (итог, уход, рестарт, закрытие)
            AppendAttemptCore(done, sec, host.Profiles.CurrentId, attempt.LastScore, attempt.CoverageSum, attempt.CoverageCount, open);
        }

        /// <summary>Запись попытки игрока пары (duel, раздел 4 «История», T107d): его профиль,
        /// его оценка (Total01, Errors) и среднее покрытие по его накопителям, его признак
        /// «попытка в ходу» и то же правило трети танца; игрок без оценки не пишется. Файл —
        /// тот же HistoryPath по идентификатору профиля игрока, названия и стиль записи те же.</summary>
        internal void AppendAttempt(bool done, double sec, IRecordCardDuoRun run)
        {
            var open = run.AttemptOpen;
            run.AttemptOpen = false; // вызов означает конец попытки (итог, уход, рестарт, закрытие)
            AppendAttemptCore(done, sec, run.ProfileId, run.LastScore, run.CoverageSum, run.CoverageCount, open);
        }

        /// <summary>Запись попыток в историю при конце попытки (duel, T107d): вдвоём — по
        /// записи на каждого игрока, одиночная игра — одна запись, как раньше.</summary>
        internal void AppendAttemptsForAll(bool done, double sec)
        {
            if (host.DuoAttemptOn())
            {
                AppendAttempt(done, sec, host.DuoPlayers[0]);
                AppendAttempt(done, sec, host.DuoPlayers[1]);
                return;
            }

            AppendAttempt(done, sec);
        }

        /// <summary>Стиль, класс, номер и название записи для строки истории (history,
        /// раздел 2, T103c): из каталога, название — как показывает карточка записи; записи нет
        /// ни в одном каталоге — разбор имени seq, как в GameTrackTitle. Тело — в
        /// HistoryCatalogInfo.Fields (T111f8sd7).</summary>
        internal void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title)
            => HistoryCatalogInfo.Fields(host.Opts.Seq, Card.TitleEntry(host.Opts.Seq), out style, out level, out typeNo, out title);

        /// <summary>
        /// Ядро записи попытки в историю профиля (specs/player/history.md, раздел 2, T103c).
        /// Оконченная — из FinishPlayback (sec — длительность на конец), прерванная — из
        /// BackToLibrary, RestartFromZero (до сброса оценки) и StopNow (до остановки сенсора)
        /// с часами трека в момент ухода. Пишется только попытка в ходу с оценкой при выбранном
        /// профиле; прерванная — только если протанцована треть танца и больше, более ранняя
        /// остановка не пишется. Попытка без сенсора не пишется сама: без сенсора нет оценки и
        /// признак «попытка в ходу» не поднимается (отдельной проверки флага нет, чтобы шаги
        /// регрессии могли задать оценку руками). Ошибка записи (диск, права) игру не прерывает —
        /// отладочная печать. Вдвоём (T107d) вызывается по разу на каждого игрока с его данными.
        /// </summary>
        internal void AppendAttemptCore(bool done, double sec, string? profileId, AttemptScore? score,
            double covSum, int covCount, bool open)
        {
            if (!open)
            {
                return; // попытки в ходу нет — писать нечего
            }

            if (demoHistory)
            {
                return; // состояния снимков: демо-история в памяти, файл не читается и не меняется (S12)
            }

            if (!done && sec < TrackDurationSec() / 3.0)
            {
                return; // прервана раньше трети танца — в историю не попадает (раздел 2, S2)
            }

            if (score == null || string.IsNullOrEmpty(profileId))
            {
                return;
            }

            var historyFile = HistoryPath(profileId!); // не пусто: проверено выше
            try
            {
                CatalogHistoryFields(out var style, out var level, out var typeNo, out var title);
                var coverage = covCount > 0 ? covSum / covCount : 0.0;
                var attempt = new AttemptRecord(
                    Clock.UtcNow, host.Opts.Seq, style, level, typeNo, title,
                    score.Total01, score.Errors, coverage, sec, host.SpeedFactor, done);
                AttemptHistory.Append(historyFile, attempt);
                // попытка дописывается и в список в памяти окна (history, раздел 6):
                // карточка записи и раздел «История» видят её без перечитывания файла; список
                // чужого профиля не трогается — он будет перечитан при следующем показе
                if (historyOwner == profileId)
                {
                    var updated = new List<AttemptRecord>(history) { attempt };
                    history = updated;
                    view.SetHistory(history);
                    RefreshRecommendations(); // новая попытка меняет варианты (T103d2b)
                }
            }
            catch (Exception ex)
            {
                // служебный текст исключения — только в отладке (labels, раздел 5, T103d2a)
                host.SayDebug(host.UiMode == UiMode.Game
                    ? "История попытки не сохранилась."
                    : "История попытки не сохранилась. " + ex.Message);
            }
        }

        /// <summary>Пересчёт вариантов «Что потренировать дальше» (history, разделы 4-5,
        /// T103d2b): правила ядра по истории окна и сегодняшней местной дате; раздел получает
        /// варианты и пояснение сразу. Тело — в NextUpAdvisor (T111f8sd7).</summary>
        internal void RefreshRecommendations()
        {
            EnsureDanceRefs();
            advisorFlow.RefreshRecommendations(history, danceRefs!);
        }

        /// <summary>Список танцев каталога для правил рекомендаций (history, раздел 4, T103d2b):
        /// строится один раз на каталог окна; тело — в DanceRefCatalog.Ensure (T111f8sd7),
        /// поле danceRefs остаётся: его читает окно (пересылка для проверок).</summary>
        internal void EnsureDanceRefs()
        {
            danceRefs = danceRefCatalog.Ensure(host.Catalog);
        }

        /// <summary>Название танца, каким его показывает карточка записи (history, раздел 4):
        /// у связки — название стиля, у полного танца — песня или «Танец N». Тело — в
        /// HistoryCatalogInfo.CardTitle (T111f8sd7).</summary>
        internal static string DanceRefCardTitle(RecordEntry entry)
            => HistoryCatalogInfo.CardTitle(entry);

        /// <summary>Танец каталога рекомендаций с заданным seq; нет — null. Поиск — в
        /// DanceRefCatalog.Find (T111f8sd7).</summary>
        internal DanceRef? FindDanceRef(string seq)
            => danceRefCatalog.Find(seq);

        /// <summary>Переход между экранами до трека (history, раздел 5, T103d2b): уход
        /// с настройки сцены и с быстрой проверки — их фичам через переданные поверхности;
        /// маршрут советчика — в NextUpAdvisor.OnPreGameScreen (T111f8sd7).</summary>
        internal void OnPreGameScreenShown(PreGameScreen screen)
        {
            if (sceneSetup.SceneSetupActive && screen != PreGameScreen.SceneSetup)
            {
                sceneSetup.AbandonSceneSetup(); // «‹ Назад» с полной настройки — выход без сохранения (S112, T109t3); шапка ведёт сама
            }

            if (sceneCheck.SceneCheckActive && screen != PreGameScreen.SceneCheck)
            {
                sceneCheck.SceneCheckActive = false; // уход с проверки шапкой («‹ Главное») — как «Позже», без записи (T109t4)
                view.SetSceneCheckOverTolerance(false); // состояние ошибки сбрасывается (T110s3)
            }

            if (sceneCheck.SceneCheckDoneUntil > 0.0 && screen != PreGameScreen.SceneCheck)
            {
                sceneCheck.SceneCheckDoneUntil = -1.0; // уход с итога проверки шапкой: автоуход отменяется (S126, T110ac)
            }

            advisorFlow.OnPreGameScreen(screen);
        }

        /// <summary>Отладка клиента модели (history, раздел 5, T103d2b): тело — в
        /// NextUpAdvisor.AdvisorDebug (T111f8sd7).</summary>
        internal void AdvisorDebug(string line)
            => advisorFlow.AdvisorDebug(line);

        /// <summary>Раздел «Что потренировать дальше» показан с вариантами (history, раздел 5,
        /// T103d2b): тело — в NextUpAdvisor.AdvisorOnSectionShown (T111f8sd7).</summary>
        internal void AdvisorOnSectionShown()
            => advisorFlow.AdvisorOnSectionShown();

        /// <summary>Запуск модели и один запрос на текущие варианты (history, раздел 5,
        /// T103d2b): тело — в NextUpAdvisor.AdvisorOpenAndAsk (T111f8sd7).</summary>
        internal void AdvisorOpenAndAsk()
            => advisorFlow.AdvisorOpenAndAsk();

        /// <summary>Применение ответа модели (history, разделы 5-6, T103d2b): тело — в
        /// NextUpAdvisor.AdvisorAskAsync (T111f8sd7).</summary>
        internal Task AdvisorAskAsync(int gen, string userPrompt, List<string> names, System.Diagnostics.Stopwatch sw)
            => advisorFlow.AdvisorAskAsync(gen, userPrompt, names, sw);

        /// <summary>Примечание под шаблонной фразой при отказе модели (T103d2c): тело — в
        /// NextUpAdvisor.AdvisorFailNote (T111f8sd7).</summary>
        internal static string AdvisorFailNote(string reason)
            => NextUpAdvisor.AdvisorFailNote(reason);

    }
}
