// HistoryFeature — фича «история попыток, рекомендации и советчик» (specs/player/
// trial-architecture.md, раздел «Фичи», T111f5c): методы области переехали из
// MainWindow.Advisor.cs и MainWindow.Journal.cs слово в слово (принципы 1, 2, 4, 5, 7, 11).
// Показ — через IHistoryView (реализует PreGameChrome, файл PreGameChrome.Profiles.cs),
// члены окна вне области — через IHistoryHost (реализует MainWindow явными реализациями
// в MainWindow.Advisor.cs). Общее состояние приложения и флаги хода танца — в окне,
// доступ через IHistoryHost. Чужие фичи — через узкие поверхности, переданные
// конструктором: ISceneSetupActions и ISceneCheckActions (правило 9, T111f5b3).
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Поверхность показа фичи «история и рекомендации»: ровно те члены вида
    /// (PreGameChrome), которые переносимый код зовёт сегодня (шаблон выноса, шаг 3;</summary>
    /// принцип 5).
    internal interface IHistoryView
    {
        void SetRecommendations(IReadOnlyList<Recommendation> picks, IReadOnlyList<DanceRef> catalogRef);

        void SetAdvice(string main, string? note);

        void SetHistory(IReadOnlyList<TrialAttempt> attempts);

        void SetSceneCheckOverTolerance(bool overTolerance);

        bool RecommendVisible { get; }
    }

    /// <summary>Поверхность окна на время переноса: члены окна вне области, которые
    /// переносимый код зовёт сегодня (шаблон выноса, шаг 3); сужается с каждым шагом,
    /// к T111f7 — пустая. Реализует MainWindow явными реализациями.</summary>
    internal interface IHistoryHost
    {
        bool AdvisorAutoEnabled { get; }

        AdvisorClient? Advisor { get; }

        System.Windows.Threading.Dispatcher Dispatcher { get; }

        void SayDebug(string line);

        List<RecordEntry> Catalog { get; }

        string ProfilesPath { get; }

        ProfileStoreState Profiles { get; }

        CanonicalTrack? Track { get; }

        UiMode UiMode { get; }

        bool AttemptOpen { get; set; }

        TrialScore? LastScore { get; }

        double CoverageSum { get; }

        int CoverageCount { get; }

        bool DuoAttemptOn();

        /// <summary>Игроки пары: адаптеры над вложенным типом окна (IRecordCardDuoRun), тот же
        /// кешированный набор, что у карточки записи (T111f5b2).</summary>
        IRecordCardDuoRun[] DuoPlayers { get; }

        Options Opts { get; }

        double SpeedFactor { get; }
    }

    /// <summary>Узкая поверхность фичи истории для чужих фич (правило 9 шаблона выноса):
    /// чтение истории при первом показе и удаление истории вместе с профилем. Реализует
    /// HistoryFeature; профили зовут ProfilesFeature (T111f5b3).</summary>
    internal interface IHistoryActions
    {
        /// <summary>История читается при первом показе экрана профиля (trial-history, раздел 6, T103d2a).</summary>
        void EnsureHistory();

        /// <summary>История принадлежит профилю и удаляется вместе с ним (trial-history, S4).</summary>
        void DeleteHistoryFile(string profileId);

        /// <summary>Строка попытки каждому игроку пары или в историю текущего профиля
        /// (trial-history, раздел 2; T111f5b3-2).</summary>
        void AppendAttemptsForAll(bool done, double sec);

        /// <summary>Путь файла истории профиля (trial-history, раздел 1; T111f5b3-2).</summary>
        string HistoryPath(string profileId);

        /// <summary>Стиль, класс, номер и название записи для строки истории (T103c; T111f5b3-2).</summary>
        void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title);
    }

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

        /// <summary>Фича карточки записи: resolving в момент вызова, не в конструкторе
        /// (правило 9, T111f5b3-2).</summary>
        private IRecordCardActions Card => cardFactory();

        internal HistoryFeature(IHistoryHost host, IHistoryView view,
            ISceneSetupActions sceneSetup, ISceneCheckActions sceneCheck,
            Func<IRecordCardActions> card)
        {
            this.host = host;
            this.view = view;
            this.sceneSetup = sceneSetup;
            this.sceneCheck = sceneCheck;
            this.cardFactory = card;
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3): методы
        // остаются internal, члены поверхности ведут к ним. ---
        void IHistoryActions.EnsureHistory() => EnsureHistory();

        void IHistoryActions.DeleteHistoryFile(string profileId) => DeleteHistoryFile(profileId);

        void IHistoryActions.AppendAttemptsForAll(bool done, double sec) => AppendAttemptsForAll(done, sec);

        string IHistoryActions.HistoryPath(string profileId) => HistoryPath(profileId);

        void IHistoryActions.CatalogHistoryFields(out string style, out string level, out string typeNo, out string title)
            => CatalogHistoryFields(out style, out level, out typeNo, out title);

        // --- Поля области (переехали из MainWindow.cs слово в слово; internal — их зовут
        // пересылки окна: свойства history/historyOwner/demoHistory и пересылки проверок) ---

        /// <summary>История попыток текущего профиля в памяти окна (trial-history, раздел 6,
        /// T103d2a): читается при первом показе экрана профиля или карточки записи (не при старте
        /// окна), держится до смены профиля и пополняется после каждой записанной попытки.</summary>
        internal IReadOnlyList<TrialAttempt> history = Array.Empty<TrialAttempt>();

        /// <summary>Чей список в history: id профиля, в состояниях снимков — с префиксом демо-
        /// режима; смена профиля сбрасывает список при следующем EnsureHistory.</summary>
        internal string historyOwner = string.Empty;

        /// <summary>Признак демонстрационной истории (trial-history, раздел 7, S12): в состояниях
        /// снимков history и next-up список берётся из DemoHistory.Build(), рабочий файл истории
        /// не читается и не меняется.</summary>
        internal bool demoHistory;

        /// <summary>Танцы каталога для правил рекомендаций (DanceRef, trial-history, раздел 4,
        /// T103d2b): строится один раз на каталог окна; catalogSource — какой каталог строил.</summary>
        internal List<DanceRef>? danceRefs;

        private List<RecordEntry>? danceRefsSource;

        /// <summary>Текущие варианты «Что потренировать дальше» (trial-history, раздел 4): пересчитываются
        /// при каждой смене истории; adviseGen растёт вместе с ними.</summary>
        private IReadOnlyList<Recommendation> recommendations = Array.Empty<Recommendation>();

        private int recommendGen;

        /// <summary>Генерация вариантов, для которой запрос к модели уже ушёл: ответ применяется
        /// только если варианты с тех пор не изменились (trial-history, раздел 5).</summary>
        private int advisorAskGen = -1;

        /// <summary>Модель запускалась хотя бы раз за прогон окна: проверка снимков в регрессии (T103d2b).</summary>
        internal bool advisorEverOpened;

        /// <summary>Шаблонная фраза текущих вариантов: ею раздел отвечает на неудачу модели (S9).</summary>
        private string advisorFallback = string.Empty;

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

        // --- Методы области (переехали слово в слово; члены окна и вида — через host. и view.) ---

        /// <summary>Файл истории профиля (specs/player/trial-history.md, раздел 1, T103c):
        /// history/&lt;id профиля&gt;.jsonl в каталоге файла профилей.</summary>
        internal string HistoryPath(string profileId) =>
            Path.Combine(Path.GetDirectoryName(host.ProfilesPath) ?? string.Empty, "history", profileId + ".jsonl");

        /// <summary>История для показа (trial-history, раздел 6, T103d2a): читается при первом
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
                : profileId.Length == 0 ? Array.Empty<TrialAttempt>() : TrialHistory.Load(HistoryPath(profileId));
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
                // служебный текст исключения — только в отладке (trial-labels, раздел 5, T103d2a)
                host.SayDebug(host.UiMode == UiMode.Game
                    ? "История профиля не удалена."
                    : "История профиля не удалена. " + ex.Message);
            }
        }

        /// <summary>Запись попытки одиночной игры (specs/player/trial-history.md, раздел 2, T103c):
        /// те же поля окна, что были — оценка, профиль и накопители soloBody (T107d).</summary>
        internal void AppendAttempt(bool done, double sec)
        {
            var open = host.AttemptOpen;
            host.AttemptOpen = false; // вызов означает конец попытки (итог, уход, рестарт, закрытие)
            AppendAttemptCore(done, sec, host.Profiles.CurrentId, host.LastScore, host.CoverageSum, host.CoverageCount, open);
        }

        /// <summary>Запись попытки игрока пары (trial-duel, раздел 4 «История», T107d): его профиль,
        /// его оценка (Total01, Errors) и среднее покрытие по его накопителям, его признак
        /// «попытка в ходу» и то же правило трети танца; игрок без оценки не пишется. Файл —
        /// тот же HistoryPath по идентификатору профиля игрока, названия и стиль записи те же.</summary>
        internal void AppendAttempt(bool done, double sec, IRecordCardDuoRun run)
        {
            var open = run.AttemptOpen;
            run.AttemptOpen = false; // вызов означает конец попытки (итог, уход, рестарт, закрытие)
            AppendAttemptCore(done, sec, run.ProfileId, run.LastScore, run.CoverageSum, run.CoverageCount, open);
        }

        /// <summary>Запись попыток в историю при конце попытки (trial-duel, T107d): вдвоём — по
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

        /// <summary>Стиль, класс, номер и название записи для строки истории (trial-history,
        /// раздел 2, T103c): из каталога, название — как показывает карточка записи; записи нет
        /// ни в одном каталоге — разбор имени seq, как в GameTrackTitle. Общий путь попыток
        /// (AppendAttemptCore) и показов (WritePreviewRow, S106, T109o2).</summary>
        internal void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title)
        {
            var entry = Card.TitleEntry(host.Opts.Seq);
            if (entry != null)
            {
                style = entry.GenreCode;
                level = entry.Full ? "full" : entry.Advanced ? "advanced" : "basic";
                typeNo = entry.Full ? string.Empty : entry.TypeNo;
                // название — вторая строка правой колонки карточки записи, без заголовка уровня
                title = entry.Full
                    ? (entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo)
                    : entry.GenreName;
            }
            else
            {
                // записи нет ни в одном каталоге: стиль, класс и номер из имени, как в GameTrackTitle
                var parts = host.Opts.Seq.Split('_');
                style = parts.Length > 0 ? parts[0].TrimStart('g') : string.Empty;
                level = parts.Length > 1 && parts[1] == "sFM" ? "advanced" : "basic";
                typeNo = string.Empty;
                title = string.Empty;
                if (parts.Length > 4)
                {
                    var number = Regex.Match(parts[4], @"\d+");
                    if (number.Success)
                    {
                        typeNo = number.Value;
                    }
                }
            }
        }

        /// <summary>
        /// Ядро записи попытки в историю профиля (specs/player/trial-history.md, раздел 2, T103c).
        /// Оконченная — из FinishPlayback (sec — длительность на конец), прерванная — из
        /// BackToLibrary, RestartFromZero (до сброса оценки) и StopNow (до остановки сенсора)
        /// с часами трека в момент ухода. Пишется только попытка в ходу с оценкой при выбранном
        /// профиле; прерванная — только если протанцована треть танца и больше, более ранняя
        /// остановка не пишется. Попытка без сенсора не пишется сама: без сенсора нет оценки и
        /// признак «попытка в ходу» не поднимается (отдельной проверки флага нет, чтобы шаги
        /// регрессии могли задать оценку руками). Ошибка записи (диск, права) игру не прерывает —
        /// отладочная печать. Вдвоём (T107d) вызывается по разу на каждого игрока с его данными.
        /// </summary>
        internal void AppendAttemptCore(bool done, double sec, string? profileId, TrialScore? score,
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
                var attempt = new TrialAttempt(
                    DateTime.UtcNow, host.Opts.Seq, style, level, typeNo, title,
                    score.Total01, score.Errors, coverage, sec, host.SpeedFactor, done);
                TrialHistory.Append(historyFile, attempt);
                // попытка дописывается и в список в памяти окна (trial-history, раздел 6):
                // карточка записи и раздел «История» видят её без перечитывания файла; список
                // чужого профиля не трогается — он будет перечитан при следующем показе
                if (historyOwner == profileId)
                {
                    var updated = new List<TrialAttempt>(history) { attempt };
                    history = updated;
                    view.SetHistory(history);
                    RefreshRecommendations(); // новая попытка меняет варианты (T103d2b)
                }
            }
            catch (Exception ex)
            {
                // служебный текст исключения — только в отладке (trial-labels, раздел 5, T103d2a)
                host.SayDebug(host.UiMode == UiMode.Game
                    ? "История попытки не сохранилась."
                    : "История попытки не сохранилась. " + ex.Message);
            }
        }

        /// <summary>Пересчёт вариантов «Что потренировать дальше» (trial-history, разделы 4-5,
        /// T103d2b): правила ядра по истории окна и сегодняшней местной дате; раздел получает
        /// варианты и пояснение сразу — шаблонную фразу, строку про модель под ней; текст модели
        /// придёт позже и заменит шаблонную фразу (S9).</summary>
        internal void RefreshRecommendations()
        {
            EnsureDanceRefs();
            recommendations = Recommendations.Build(history, danceRefs!, DateTime.Now);
            recommendGen++;
            advisorFallback = recommendations.Count > 0
                ? AdvisorPrompts.FallbackText(recommendations, danceRefs!)
                : string.Empty;
            string? note = null;
            if (recommendations.Count > 0 && host.AdvisorAutoEnabled)
            {
                note = host.Advisor == null || !host.Advisor.Installed
                    ? "Модель не установлена: совет составлен по правилам."
                    : "Модель загружается…";
            }

            view.SetRecommendations(recommendations, danceRefs!);
            view.SetAdvice(advisorFallback, note);
        }

        /// <summary>Список танцев каталога для правил рекомендаций (trial-history, раздел 4, T103d2b):
        /// строится по записям каталога игры, порядок списка — порядок каталога, по нему правила
        /// перебирают танцы. Длительность — какая известна окну (показатели записи), название —
        /// какое показывает карточка записи.</summary>
        internal void EnsureDanceRefs()
        {
            if (danceRefs != null && ReferenceEquals(danceRefsSource, host.Catalog))
            {
                return;
            }

            var refs = new List<DanceRef>();
            foreach (var entry in host.Catalog)
            {
                refs.Add(new DanceRef(
                    entry.Seq,
                    entry.GenreCode,
                    entry.GenreName,
                    entry.Advanced,
                    entry.Full,
                    entry.TypeNo,
                    entry.Stats?.DurationSec ?? 0.0,
                    DanceRefCardTitle(entry)));
            }

            danceRefs = refs;
            danceRefsSource = host.Catalog;
        }

        /// <summary>Название танца, каким его показывает карточка записи (trial-history, раздел 4):
        /// у связки — название стиля, у полного танца — песня или «Танец N».</summary>
        internal static string DanceRefCardTitle(RecordEntry entry)
        {
            return entry.Full
                ? (entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo)
                : entry.GenreName;
        }

        /// <summary>Танец каталога рекомендаций с заданным seq; нет — null.</summary>
        internal DanceRef? FindDanceRef(string seq)
        {
            if (danceRefs == null)
            {
                return null;
            }

            foreach (var dance in danceRefs)
            {
                if (dance.Seq == seq)
                {
                    return dance;
                }
            }

            return null;
        }

        /// <summary>Отладка клиента модели (trial-history, раздел 5, T103d2b): AdvisorClient зовёт
        /// её и из фоновых потоков (запуск, ожидание готовности), поэтому в поток интерфейса.</summary>
        internal void AdvisorDebug(string line)
        {
            if (host.Dispatcher.CheckAccess())
            {
                host.SayDebug(line);
            }
            else
            {
                host.Dispatcher.InvokeAsync(() => host.SayDebug(line));
            }
        }

        /// <summary>Переход между экранами до трека (trial-history, раздел 5, T103d2b): при показе
        /// экрана «Что потренировать» модель запускается, при уходе с него — отложенная выгрузка
        /// через пять минут.</summary>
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

            if (screen == PreGameScreen.NextUp)
            {
                AdvisorOnSectionShown();
                return;
            }

            host.Advisor?.Close();
        }

        /// <summary>Раздел «Что потренировать дальше» показан с вариантами (trial-history, раздел 5,
        /// T103d2b): модель запускается и спрашивается — но только в обычной игре, не в снимках
        /// и не по демонстрационной истории.</summary>
        internal void AdvisorOnSectionShown()
        {
            if (!host.AdvisorAutoEnabled || !view.RecommendVisible)
            {
                return;
            }

            AdvisorOpenAndAsk();
        }

        /// <summary>Запуск модели и один запрос на текущие варианты (trial-history, раздел 5,
        /// T103d2b): повторные показы раздела не дублируют запрос — пояснение одной генерации
        /// вариантов уже посчитано или ждётся; в состояниях снимков и по демонстрационной истории
        /// модель не спрашивают (S12).</summary>
        internal void AdvisorOpenAndAsk()
        {
            if (host.Advisor == null || demoHistory || recommendations.Count == 0)
            {
                return;
            }

            advisorEverOpened = true;
            host.Advisor.Open(); // повторный вызов безвреден: процесс не дублируется
            if (!host.Advisor.Installed)
            {
                // запрос не посылается (T103d2c): строка «Модель не установлена: совет составлен
                // по правилам.» от RefreshRecommendations остаётся и не снимается ответом
                return;
            }

            if (advisorAskGen == recommendGen)
            {
                return;
            }

            advisorAskGen = recommendGen;
            var gen = recommendGen;
            var userPrompt = AdvisorPrompts.BuildUserPrompt(TrialHistory.Summary(history), history, recommendations, danceRefs!);
            var names = new List<string>();
            foreach (var pick in recommendations)
            {
                var dance = FindDanceRef(pick.Seq);
                names.Add(dance != null ? AdvisorPrompts.RecommendationName(dance) : pick.Seq);
            }

            var sw = System.Diagnostics.Stopwatch.StartNew();
            _ = AdvisorAskAsync(gen, userPrompt, names, sw);
        }

        /// <summary>Применение ответа модели (trial-history, разделы 5-6, T103d2b): годный ответ
        /// заменяет шаблонную фразу; неуспех — шаблонная фраза остаётся без дополнительной строки,
        /// причина отладочной печатью (S9). Результат применяется в потоке интерфейса (await
        /// захватывает контекст окна) и только если раздел ещё показан и варианты не сменились.</summary>
        internal async Task AdvisorAskAsync(int gen, string userPrompt, List<string> names, System.Diagnostics.Stopwatch sw)
        {
            var answer = await host.Advisor!.AskAsync(AdvisorPrompts.SystemPrompt, userPrompt);
            sw.Stop();
            if (gen != recommendGen || !view.RecommendVisible)
            {
                // варианты те же, но раздел скрыт: переспросить при следующем показе
                if (gen == recommendGen)
                {
                    advisorAskGen = -1;
                }

                advisorLast = new AdvisorAskOutcome
                {
                    Answered = false,
                    Seconds = sw.Elapsed.TotalSeconds,
                    Text = "раздел скрыт или варианты сменились",
                };
                return;
            }

            if (answer.Ok)
            {
                var check = AdvisorPrompts.ValidateAnswer(answer.Text, userPrompt, names);
                if (check.Ok)
                {
                    view.SetAdvice(answer.Text, null);
                    advisorLast = new AdvisorAskOutcome
                    {
                        Answered = true,
                        Seconds = sw.Elapsed.TotalSeconds,
                        Text = answer.Text,
                        CheckOk = true,
                    };
                    return;
                }

                host.SayDebug("Совет модели не прошёл проверку: " + check.Reason);
                view.SetAdvice(advisorFallback, null);
                advisorLast = new AdvisorAskOutcome
                {
                    Answered = true,
                    Seconds = sw.Elapsed.TotalSeconds,
                    Text = answer.Text,
                    CheckOk = false,
                    CheckReason = check.Reason,
                };
                return;
            }

            host.SayDebug("Модель не ответила: " + answer.Reason);
            view.SetAdvice(advisorFallback, AdvisorFailNote(answer.Reason));
            advisorLast = new AdvisorAskOutcome
            {
                Answered = false,
                Seconds = sw.Elapsed.TotalSeconds,
                Text = answer.Reason,
            };
        }

        /// <summary>Примечание под шаблонной фразой при отказе модели (T103d2c): причина «Модель
        /// не установлена.» — строка «Модель не установлена: совет составлен по правилам.»,
        /// любая другая причина — пустая строка (примечание снимается, причина в отладке).</summary>
        internal static string AdvisorFailNote(string reason)
        {
            return reason == "Модель не установлена."
                ? "Модель не установлена: совет составлен по правилам."
                : string.Empty;
        }

    }
}
