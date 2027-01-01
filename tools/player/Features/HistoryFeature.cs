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
// сигнатуры членов фичи были прежними до T112s-b8 (их читали окно, регрессии и тесты).
// Файлы истории (T112s-b8): путь и удаление — через адаптер CarrierFiles (принцип 7),
// чтение и запись — AttemptHistory ядра. Советчик (T112s-b8): состояние (advisorEverOpened,
// advisorLast) и методы советчика — в NextUpAdvisor, окно зовёт его напрямую через свойство
// Advisor; признак демо-истории советчик читает через INextUpAdvisorHistory, историю и
// танцы каталога фича передаёт параметрами методов советчика.
using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Фича «история попыток, рекомендации и советчик»: чтение и запись истории
    /// профиля, пересчёт вариантов «Что потренировать дальше», запуск локальной модели
    /// советчика и ответ её применением. Поведение не менялось: методы перенесены
    /// слово в слово (T111f5c).</summary>
    internal sealed class HistoryFeature : IHistoryActions, INextUpAdvisorHistory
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

        /// <summary>Раздел «Что потренировать дальше» и советчик (T111f8sd7): единственный
        /// владелец советчика; окно зовёт его напрямую через это свойство (T112s-b8).</summary>
        internal NextUpAdvisor Advisor => advisorFlow;

        internal HistoryFeature(IHistoryHost host, IHistoryView view,
            ISceneSetupActions sceneSetup, ISceneCheckActions sceneCheck,
            Func<IAttemptActions> attempt, Func<IRecordCardActions> card, INextUpAdvisorHost advisorHost, IClock? clock = null)
        {
            this.host = host;
            this.view = view;
            this.sceneSetup = sceneSetup;
            this.sceneCheck = sceneCheck;
            this.attemptFactory = attempt;
            this.cardFactory = card;
            advisorFlow = new NextUpAdvisor(advisorHost, view, this); // советнику — его поверхность окна и признак демо-истории (T112a4-c, T112s-b8)
            advisorFlow.Clock = Clock = clock ?? SystemClock.Instance; // часы окна советчику и фиче (T112s-a9)
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3): методы
        // остаются internal, члены поверхности ведут к ним. ---
        void IHistoryActions.EnsureHistory() => EnsureHistory();

        void IHistoryActions.DeleteHistoryFile(string profileId) => DeleteHistoryFile(profileId);

        void IHistoryActions.AppendAttemptsForAll(bool done, double sec) => AppendAttemptsForAll(done, sec);

        string IHistoryActions.HistoryPath(string profileId) => CarrierFiles.HistoryPath(host.ProfilesPath, profileId);

        void IHistoryActions.CatalogHistoryFields(out string style, out string level, out string typeNo, out string title)
            => CatalogHistoryFields(out style, out level, out typeNo, out title);

        void IHistoryActions.AppendPreviewAttempt(AttemptRecord attempt)
        {
            // дозапись одной попытки показа в список в памяти окна (history, раздел 6;
            // T112s-c5): без показа вида и без обновления советчика, как звал PreviewFlow
            var updated = new List<AttemptRecord>(history) { attempt };
            history = updated;
        }

        // --- Явная реализация поверхности советчика (правило 9, T112s-b8): ровно члены,
        // которые зовёт NextUpAdvisor; ведут к полям области. ---
        bool INextUpAdvisorHistory.DemoHistory => demoHistory;

        // --- Поля области: history/historyOwner/demoHistory читают пересылки окна
        // (MainWindow.cs), danceRefs — окно (MainWindow.Advisor.cs); состояние советчика
        // (advisorEverOpened/advisorLast) — в NextUpAdvisor (T112s-b8). ---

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

        /// <summary>Стартовая загрузка (T112s-c5, правка по ревью): признак демо-истории
        /// ставит операция владельца; зовёт старт окна (Startup/WindowStartupGame.cs).</summary>
        internal void LoadAtStart(bool demoWanted)
        {
            demoHistory = demoWanted;
        }

        /// <summary>Танцы каталога для правил рекомендаций (DanceRef, history, раздел 4,
        /// T103d2b): строится один раз на каталог окна; строит DanceRefCatalog (T111f8sd7).</summary>
        internal List<DanceRef>? danceRefs;

        // --- Методы области истории (тела прежние; варианты и модель — в NextUpAdvisor,
        // отображение каталога — в HistoryCatalogInfo и DanceRefCatalog, T111f8sd7) ---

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
                ? DemoHistory.Build(Clock)
                : profileId.Length == 0 ? Array.Empty<AttemptRecord>() : AttemptHistory.Load(CarrierFiles.HistoryPath(host.ProfilesPath, profileId));
            view.SetHistory(history);
            EnsureDanceRefs();
            advisorFlow.RefreshRecommendations(history, danceRefs!); // варианты «Что потренировать дальше» по новой истории (T103d2b)
        }

        /// <summary>Длительность танца по тому, что окно знает о записи: время последнего кадра
        /// эталона (как на тике при конце записи); эталона нет — 0.</summary>
        internal double TrackDurationSec() =>
            host.Track != null && host.Track.Frames.Count > 0 ? host.Track.Frames[host.Track.Frames.Count - 1].TSec : 0.0;

        /// <summary>Удаление профиля удаляет его историю (S4); файла нет — делать нечего. Ошибка
        /// удаление профиля не ломает — отладочная печать. Путь и удаление файла — адаптер
        /// CarrierFiles (T112s-b8).</summary>
        internal void DeleteHistoryFile(string profileId)
        {
            try
            {
                CarrierFiles.DeleteHistoryFile(CarrierFiles.HistoryPath(host.ProfilesPath, profileId));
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

            var historyFile = CarrierFiles.HistoryPath(host.ProfilesPath, profileId!); // не пусто: проверено выше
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
                    EnsureDanceRefs();
                    advisorFlow.RefreshRecommendations(history, danceRefs!); // новая попытка меняет варианты (T103d2b)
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
        /// маршрут советчика — в NextUpAdvisor.OnPreGameScreen (T111f8sd7); историю и танцы
        /// каталога советчик получает параметрами (T112s-b8).</summary>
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

            advisorFlow.OnPreGameScreen(screen, history, danceRefs, FindDanceRef);
        }

        /// <summary>Примечание под шаблонной фразой при отказе модели (T103d2c): тело — в
        /// NextUpAdvisor.AdvisorFailNote (T111f8sd7). Пересылка остаётся: её зовёт проверка
        /// Regression/PreGameDemoHistoryRegression, сигнатуры для регрессий прежние (T112s-b8).</summary>
        internal static string AdvisorFailNote(string reason)
            => NextUpAdvisor.AdvisorFailNote(reason);
    }

    /// <summary>Поверхность чтения для советчика (правило 9, T112s-b8): ровно члены,
    /// которые зовёт NextUpAdvisor; реализует фича HistoryFeature, окно и проверки её не видят.
    /// История и танцы каталога идут советчику одним каналом, параметрами методов (T112s-b8).</summary>
    internal interface INextUpAdvisorHistory
    {
        /// <summary>Признак демонстрационной истории (history, раздел 7, S12): по ней модель
        /// не спрашивают.</summary>
        bool DemoHistory { get; }
    }
}
