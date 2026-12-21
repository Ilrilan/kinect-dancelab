// T111f5c: безоконная проверка фичи «история попыток, рекомендации и советчик»
// (specs/player/trial-architecture.md, раздел «Фичи», «Шаблон выноса фичи», п. 6): фича с
// подставными поверхностями — записывающие заглушки IHistoryView и IHistoryHost; после метода
// фичи заглушки записали ожидаемые вызовы вида и окна с ожидаемыми аргументами, состояние
// фичи изменилось как в сегодняшнем коде, файл истории пишется и читается во временном
// каталоге. Методы, работающие с моделью советчика по сети и таймерами, без окна не
// проверяются: AdvisorAskAsync (запрос к модели и применение ответа), AdvisorOpenAndAsk после
// ранних возвратов (запуск процесса модели), AdvisorOnSectionShown при включённом
// авто-советчике. Окно и WPF-видео не создаются; Dispatcher подставляется заглушкой.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка вида: ровно вызовы, которые фича делает сегодня.</summary>
    internal sealed class StubHistoryView : IHistoryView
    {
        public List<string> Calls { get; } = new List<string>();

        public List<IReadOnlyList<TrialAttempt>> SetHistoryArgs { get; } = new List<IReadOnlyList<TrialAttempt>>();

        public List<(IReadOnlyList<Recommendation> Picks, IReadOnlyList<DanceRef> Refs)> SetRecommendationsArgs { get; }
            = new List<(IReadOnlyList<Recommendation>, IReadOnlyList<DanceRef>)>();

        public List<(string Main, string? Note)> SetAdviceArgs { get; } = new List<(string, string?)>();

        public bool RecommendVisibleValue;

        public void SetHistory(IReadOnlyList<TrialAttempt> attempts)
        {
            SetHistoryArgs.Add(attempts);
            Calls.Add("SetHistory " + attempts.Count);
        }

        public void SetRecommendations(IReadOnlyList<Recommendation> picks, IReadOnlyList<DanceRef> catalogRef)
        {
            SetRecommendationsArgs.Add((picks, catalogRef));
            Calls.Add("SetRecommendations " + picks.Count);
        }

        public void SetAdvice(string main, string? note)
        {
            SetAdviceArgs.Add((main, note));
            Calls.Add("SetAdvice " + main);
        }

        public void SetSceneCheckOverTolerance(bool overTolerance) => Calls.Add("SetSceneCheckOverTolerance " + overTolerance);

        public bool RecommendVisible => RecommendVisibleValue;
    }

    /// <summary>Записывающая заглушка окна: члены IHistoryHost с их аргументами; общее
    /// состояние приложения — простые поля, файл истории — во временном каталоге.</summary>
    internal sealed class StubHistoryHost : IHistoryHost
    {
        public List<string> Calls { get; } = new List<string>();

        // общее состояние приложения
        public Options OptsValue = new Options(); // Seq по умолчанию: gLO_sBM_cAll_d14_mLO5_ch02
        public UiMode UiModeValue = UiMode.Debug;
        public ProfileStoreState ProfilesValue = ProfileStoreState.Empty;
        public List<RecordEntry> CatalogValue = new List<RecordEntry>();
        public string ProfilesPathValue;
        public CanonicalTrack? TrackValue;
        public double SpeedFactorValue = 1.0;
        public bool AdvisorAutoEnabledValue;
        public AdvisorClient? AdvisorValue = null;
        public bool DuoAttemptOnValue;
        public StubHistoryDuoRun[] DuoPlayersValue = { new StubHistoryDuoRun(), new StubHistoryDuoRun() };
        public Dispatcher DispatcherValue = Dispatcher.CurrentDispatcher;

        public StubHistoryHost(string tempRoot) => ProfilesPathValue = Path.Combine(tempRoot, "profiles.json");

        public string TempHistoryDir => Path.Combine(Path.GetDirectoryName(ProfilesPathValue)!, "history");

        public string HistoryFile(string profileId) => Path.Combine(TempHistoryDir, profileId + ".jsonl");

        public void SayDebug(string line) => Calls.Add("SayDebug " + line);

        public bool DuoAttemptOn() => DuoAttemptOnValue;
        // Поверхность карточки записи — заглушка StubHistoryCard ниже.

        // --- Общее состояние приложения (живёт в окне) ---
        public Options Opts => OptsValue;
        public UiMode UiMode => UiModeValue;
        public ProfileStoreState Profiles => ProfilesValue;
        public List<RecordEntry> Catalog => CatalogValue;
        public string ProfilesPath => ProfilesPathValue;
        public CanonicalTrack? Track => TrackValue;
        public double SpeedFactor => SpeedFactorValue;
        public bool AdvisorAutoEnabled => AdvisorAutoEnabledValue;
        public AdvisorClient? Advisor => AdvisorValue;
        public bool AttemptOpen { get; set; }
        public TrialScore? LastScore { get; set; }
        public double CoverageSum { get; set; }
        public int CoverageCount { get; set; }
        public IRecordCardDuoRun[] DuoPlayers => DuoPlayersValue;
        public Dispatcher Dispatcher => DispatcherValue;
    }

    /// <summary>Заглушка фичи настройки сцены (правило 9, T111f5b3): признак «настройка идёт»
    /// и запись вызова выхода без сохранения.</summary>
    internal sealed class StubHistorySceneSetupActions : ISceneSetupActions
    {
        public List<string> Calls { get; } = new List<string>();

        public bool SceneSetupActiveValue;

        public bool SceneSetupActive => SceneSetupActiveValue;

        public void AbandonSceneSetup() => Calls.Add("AbandonSceneSetup");
    }

    /// <summary>Заглушка фичи быстрой проверки сцены (правило 9, T111f5b3): признаки проверки
    /// и итога — простые поля.</summary>
    internal sealed class StubHistorySceneCheckActions : ISceneCheckActions
    {
        public bool SceneCheckActive { get; set; }

        public double SceneCheckDoneUntil { get; set; }

        public void SaveScene()
        {
        }

        public void OpenSceneCheckAfterLogin()
        {
        }

        public void CalibrateSceneFromRitual(DanceLab.Capture.SceneInfo? frameScene)
        {
        }
    }

    /// <summary>Заглушка игрока пары (T111f5b2): поверхность IRecordCardDuoRun вместо вложенного
    /// типа окна MainWindow.PlayerRun.</summary>
    internal sealed class StubHistoryDuoRun : IRecordCardDuoRun
    {
        public string? ProfileId { get; set; }

        public bool AttemptOpen { get; set; }

        public TrialScore? LastScore { get; set; }

        public double CoverageSum { get; set; }

        public int CoverageCount { get; set; }
    }

    /// <summary>Заглушка фичи карточки записи (правило 9, T111f5b3-2): запись для заголовка
    /// строки истории.</summary>
    internal sealed class StubHistoryCard : IRecordCardActions
    {
        public RecordEntry? TitleEntryValue;

        public void SetStatus(string text) { }

        public void BackToLibrary() { }

        public RecordEntry? TitleEntry(string seq) => TitleEntryValue;
    }

    /// <summary>Фича «история попыток, рекомендации и советчик» без окна (T111f5c): запись и
    /// чтение истории профиля, пересчёт вариантов, названия карточки танца.</summary>
    public class HistoryFeatureTests : IDisposable
    {
        private readonly string root;
        private readonly StubHistoryView view;
        private readonly StubHistoryHost host;
        private readonly StubHistorySceneSetupActions sceneSetup;
        private readonly StubHistorySceneCheckActions sceneCheck;
        private readonly StubHistoryCard card;
        private readonly HistoryFeature feature;

        public HistoryFeatureTests()
        {
            root = Path.Combine(Path.GetTempPath(), "history-feature-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            view = new StubHistoryView();
            host = new StubHistoryHost(root);
            sceneSetup = new StubHistorySceneSetupActions();
            sceneCheck = new StubHistorySceneCheckActions();
            card = new StubHistoryCard();
            feature = new HistoryFeature(host, view, sceneSetup, sceneCheck, () => card); // правило 9, T111f5b3 (+ T111f5b3-2)
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        private static TrialScore Score(double total01 = 0.9) => new TrialScore(0.8, total01, 2, 0.7, 0);

        private static TrialAttempt Attempt(double sec = 60.0, bool done = true)
        {
            return new TrialAttempt(DateTime.UtcNow, "gLO_sBM_cAll_d14_mLO5_ch02", "LO", "basic", string.Empty,
                string.Empty, 0.5, 1, 0.6, sec, 1.0, done);
        }

        /// <summary>Профиль делается текущим; возвращает его идентификатор — им назван файл
        /// истории (HistoryPath по id профиля, specs/player/trial-history.md, раздел 1).</summary>
        private string SetCurrentProfile(string name)
        {
            var profile = UserProfile.Create(name, "#7FD3FF", DateTime.UtcNow);
            host.ProfilesValue = new ProfileStoreState(new[] { profile }, profile.Id);
            return profile.Id;
        }

        /// <summary>Факт: оконченная попытка пишется в файл истории профиля во временном
        /// каталоге (trial-history, раздел 2): строка с полями каталога, оценка, покрытие,
        /// длительность; попытка в ходу гасится (specs/player/trial-history.md, T103c).</summary>
        [Fact]
        public void AppendAttempt_Done_WritesRowToHistoryFileAndClosesAttempt()
        {
            var pid = SetCurrentProfile("Игрок один");
            host.AttemptOpen = true;
            host.LastScore = Score(0.9);
            host.CoverageSum = 1.5;
            host.CoverageCount = 2;

            feature.AppendAttempt(done: true, sec: 60.0);

            var path = host.HistoryFile(pid);
            Assert.True(File.Exists(path), "файл истории создан");
            var rows = TrialHistory.Load(path);
            Assert.Single(rows);
            Assert.Equal("gLO_sBM_cAll_d14_mLO5_ch02", rows[0].Seq);
            Assert.Equal(0.9, rows[0].Total01, 5);
            Assert.Equal(0.75, rows[0].Coverage01, 5); // 1.5 / 2
            Assert.Equal(60.0, rows[0].Sec, 5);
            Assert.Equal(1.0, rows[0].Speed, 5);
            Assert.True(rows[0].Done);
            Assert.False(host.AttemptOpen); // вызов означает конец попытки
            Assert.Empty(view.SetHistoryArgs); // список чужого владельца не трогается (владелец ещё не читал)
        }

        /// <summary>Факт: попытки в ходу нет — файл не пишется и отладки нет (AppendAttemptCore).</summary>
        [Fact]
        public void AppendAttempt_NotOpen_WritesNothing()
        {
            var pid = SetCurrentProfile("Игрок один");
            host.AttemptOpen = false;
            host.LastScore = Score();

            feature.AppendAttempt(done: true, sec: 60.0);

            Assert.False(File.Exists(host.HistoryFile(pid)));
            Assert.DoesNotContain(host.Calls, line => line.StartsWith("SayDebug"));
            Assert.Empty(view.SetHistoryArgs);
        }

        /// <summary>Факт: прерванная попытка раньше трети танца не пишется, после трети —
        /// пишется (раздел 2, S2); длительность — по времени последнего кадра эталона.</summary>
        [Fact]
        public void AppendAttempt_Interrupted_OnlyFromThirdOfTrackIsWritten()
        {
            var pid = SetCurrentProfile("Игрок один");
            var frame = new CanonicalFrame(30.0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0, 0);
            host.TrackValue = new CanonicalTrack(30.0, 0.9, new[] { frame }); // треть танца: 10 с

            host.AttemptOpen = true;
            host.LastScore = Score(0.4);
            feature.AppendAttempt(done: false, sec: 5.0); // раньше трети — не пишется
            Assert.False(File.Exists(host.HistoryFile(pid)));

            host.AttemptOpen = true; // попытка в ходу не гасилась: записи не было
            feature.AppendAttempt(done: false, sec: 20.0); // две трети — пишется
            var rows = TrialHistory.Load(host.HistoryFile(pid));
            Assert.Single(rows);
            Assert.False(rows[0].Done);
            Assert.Equal(20.0, rows[0].Sec, 5);
        }

        /// <summary>Факт: попытка игрока пары пишется в его файл по его профилю и его оценке,
        /// его признак «попытка в ходу» гасится (trial-duel, раздел 4, T107d).</summary>
        [Fact]
        public void AppendAttempt_Duo_WritesPerPlayerRun()
        {
            var run = new StubHistoryDuoRun { ProfileId = "duo-player", AttemptOpen = true, LastScore = Score(0.7), CoverageSum = 1.0, CoverageCount = 4 };

            feature.AppendAttempt(done: true, sec: 90.0, run);

            var rows = TrialHistory.Load(host.HistoryFile("duo-player"));
            Assert.Single(rows);
            Assert.Equal(0.7, rows[0].Total01, 5);
            Assert.Equal(0.25, rows[0].Coverage01, 5); // 1.0 / 4
            Assert.False(run.AttemptOpen);
        }

        /// <summary>Факт: запись попыток при конце попытки — вдвоём по записи на каждого,
        /// одиночная игра — одна запись (AppendAttemptsForAll).</summary>
        [Fact]
        public void AppendAttemptsForAll_Duo_WritesBothPlayersSoloWritesOne()
        {
            var pid = SetCurrentProfile("Игрок один");
            var run1 = new StubHistoryDuoRun { ProfileId = "duo-left", AttemptOpen = true, LastScore = Score(0.6) };
            var run2 = new StubHistoryDuoRun { ProfileId = "duo-right", AttemptOpen = true, LastScore = Score(0.5) };
            host.DuoAttemptOnValue = true;
            host.DuoPlayersValue = new[] { run1, run2 };

            feature.AppendAttemptsForAll(done: true, sec: 45.0);
            Assert.Single(TrialHistory.Load(host.HistoryFile("duo-left")));
            Assert.Single(TrialHistory.Load(host.HistoryFile("duo-right")));
            Assert.False(File.Exists(host.HistoryFile(pid))); // сольная запись не пишется

            host.DuoAttemptOnValue = false;
            host.AttemptOpen = true;
            host.LastScore = Score(0.8);
            feature.AppendAttemptsForAll(done: true, sec: 45.0);
            Assert.Single(TrialHistory.Load(host.HistoryFile(pid)));
        }

        /// <summary>Факт: демо-история в состоянии снимков не пишется в файл (S12).</summary>
        [Fact]
        public void AppendAttempt_DemoHistory_DoesNotTouchFile()
        {
            var pid = SetCurrentProfile("Игрок один");
            feature.demoHistory = true;
            host.AttemptOpen = true;
            host.LastScore = Score();

            feature.AppendAttempt(done: true, sec: 60.0);

            Assert.False(File.Exists(host.HistoryFile(pid)));
            Assert.False(host.AttemptOpen); // признак гасится до проверки демо-режима (как в коде окна)
        }

        /// <summary>Факт: история читается при первом показе и показывается виду; повторный
        /// вызов с тем же владельцем не перечитывает (trial-history, раздел 6, T103d2a).</summary>
        [Fact]
        public void EnsureHistory_LoadsFileOnceAndShows()
        {
            var pid = SetCurrentProfile("Игрок один");
            TrialHistory.Append(host.HistoryFile(pid), Attempt(30.0));
            TrialHistory.Append(host.HistoryFile(pid), Attempt(45.0));

            feature.EnsureHistory();

            Assert.Single(view.SetHistoryArgs);
            Assert.Equal(2, view.SetHistoryArgs[0].Count);
            Assert.Equal(pid, feature.historyOwner);
            Assert.Equal(2, feature.history.Count);

            feature.EnsureHistory();

            Assert.Single(view.SetHistoryArgs); // владелец тот же — список не перечитывается
        }

        /// <summary>Факт: смена владельца перечитывает историю нового профиля.</summary>
        [Fact]
        public void EnsureHistory_NewOwner_Reloads()
        {
            var first = SetCurrentProfile("Игрок один");
            TrialHistory.Append(host.HistoryFile(first), Attempt());
            feature.EnsureHistory();

            var second = SetCurrentProfile("Игрок два");
            TrialHistory.Append(host.HistoryFile(second), Attempt());
            TrialHistory.Append(host.HistoryFile(second), Attempt());
            TrialHistory.Append(host.HistoryFile(second), Attempt());
            feature.EnsureHistory();

            Assert.Equal(2, view.SetHistoryArgs.Count);
            Assert.Equal(3, view.SetHistoryArgs[1].Count);
            Assert.Equal(second, feature.historyOwner);
        }

        /// <summary>Факт: в состояниях снимков история строится DemoHistory.Build(), файл не
        /// читается (trial-history, раздел 7, S12).</summary>
        [Fact]
        public void EnsureHistory_DemoHistory_BuildsDemoListWithoutFile()
        {
            var pid = SetCurrentProfile("Игрок один");

            feature.demoHistory = true;
            feature.EnsureHistory();

            Assert.Single(view.SetHistoryArgs);
            Assert.True(view.SetHistoryArgs[0].Count >= 20, "демонстрационная история построена");
            Assert.False(File.Exists(host.HistoryFile(pid))); // файл по демо-истории не создаётся
            Assert.Equal("demo|" + pid, feature.historyOwner);
        }

        /// <summary>Факт: удаление профиля удаляет его историю (S4); файла нет — делать нечего,
        /// без отладки.</summary>
        [Fact]
        public void DeleteHistoryFile_RemovesFileAndIgnoresMissing()
        {
            var path = host.HistoryFile("gone-profile");
            TrialHistory.Append(path, Attempt());
            Assert.True(File.Exists(path));

            feature.DeleteHistoryFile("gone-profile");
            Assert.False(File.Exists(path));

            feature.DeleteHistoryFile("gone-profile"); // файла нет — делать нечего
            Assert.DoesNotContain(host.Calls, line => line.StartsWith("SayDebug"));
        }

        /// <summary>Факт: ошибка удаления игру не прерывает — отладочная печать (trial-labels,
        /// раздел 5, T103d2a).</summary>
        [Fact]
        public void DeleteHistoryFile_Error_ReportsDebug()
        {
            var path = host.HistoryFile("busy-profile");
            TrialHistory.Append(path, Attempt());
            using var locked = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.None); // файл держит писатель

            feature.DeleteHistoryFile("busy-profile");

            var debug = host.Calls.Where(line => line.StartsWith("SayDebug")).ToList();
            Assert.Single(debug);
            Assert.StartsWith("SayDebug История профиля не удалена.", debug[0]);
        }

        /// <summary>Факт: пересчёт вариантов по истории и каталогу — раздел получает варианты
        /// и пояснение сразу (trial-history, разделы 4-5, T103d2b); танцы каталога строятся
        /// по записям, название — как показывает карточка записи.</summary>
        [Fact]
        public void RefreshRecommendations_BuildsRefsAndShowsPicks()
        {
            host.CatalogValue.Add(new RecordEntry("gZZ_sBM_cAll_d14", "ZZ", advanced: false, typeNo: "14", source: "smpl"));
            var pid = SetCurrentProfile("Игрок один");
            TrialHistory.Append(host.HistoryFile(pid), Attempt());

            feature.EnsureHistory(); // читает историю и пересчитывает варианты

            Assert.Single(view.SetRecommendationsArgs);
            var (picks, refs) = view.SetRecommendationsArgs[0];
            Assert.True(picks.Count > 0, "варианты по истории построены");
            Assert.Single(refs);
            Assert.Equal("gZZ_sBM_cAll_d14", refs[0].Seq);
            Assert.Equal("ZZ", refs[0].GenreName); // название — как показывает карточка записи
            Assert.Single(view.SetAdviceArgs);
            Assert.Null(view.SetAdviceArgs[0].Note); // авто-советчик выключен — примечания нет
        }

        /// <summary>Факт: название танца карточкой записи — у связки название стиля, у полного
        /// танца песня или «Танец N» (trial-history, раздел 4).</summary>
        [Fact]
        public void DanceRefCardTitle_FormatsByEntryKind()
        {
            var fullWithTitle = new RecordEntry("gLO_fd052", "LO", advanced: false, typeNo: "fd052", source: "smpl", full: true, title: "GoodTimes");
            var fullNoTitle = new RecordEntry("gLO_fd053", "LO", advanced: false, typeNo: "fd053", source: "smpl", full: true);
            var basic = new RecordEntry("gLO_sBM_cAll_d14", "ZZ", advanced: false, typeNo: "14", source: "smpl");

            Assert.Equal("GoodTimes", HistoryFeature.DanceRefCardTitle(fullWithTitle));
            Assert.Equal("Танец fd053", HistoryFeature.DanceRefCardTitle(fullNoTitle));
            Assert.Equal("ZZ", HistoryFeature.DanceRefCardTitle(basic)); // неизвестный код — сам код
        }

        /// <summary>Факт: поля строки истории из каталога (trial-history, раздел 2, T103c):
        /// стиль, класс, номер и название — как показывает карточка записи.</summary>
        [Fact]
        public void CatalogHistoryFields_FromCatalogEntry()
        {
            var advanced = new RecordEntry("gLO_sFM_c01_r01", "LO", advanced: true, typeNo: "01", source: "smpl", dancer: "01");
            card.TitleEntryValue = advanced; // запись — поверхность карточки (T111f5b3-2)

            feature.CatalogHistoryFields(out var style, out var level, out var typeNo, out var title);

            Assert.Equal("LO", style);
            Assert.Equal("advanced", level);
            Assert.Equal("01", typeNo);
            Assert.Equal("Локинг", title); // у связки — название стиля (LO — известный код)
        }

        /// <summary>Факт: записи нет ни в одном каталоге — разбор имени seq, как в
        /// GameTrackTitle (CatalogHistoryFields).</summary>
        [Fact]
        public void CatalogHistoryFields_FromSeqNameWhenNoEntry()
        {
            card.TitleEntryValue = null; // opts.Seq по умолчанию: gLO_sBM_cAll_d14_mLO5_ch02

            feature.CatalogHistoryFields(out var style, out var level, out var typeNo, out var title);

            Assert.Equal("LO", style); // "gLO" без ведущей g
            Assert.Equal("basic", level); // sBM — не sFM
            Assert.Equal("5", typeNo); // цифры пятой части имени seq (mLO5)
            Assert.Equal(string.Empty, title);
        }

        /// <summary>Факт: выход с проверки шапкой гасит её состояние и ошибку допуска
        /// (T110s3, S126, T110ac); полная настройка сцены — выход без сохранения (S112).
        /// Чужие фичи зовутся через переданные поверхности (правило 9, T111f5b3).</summary>
        [Fact]
        public void OnPreGameScreenShown_LeavingChecks_ResetsTheirState()
        {
            sceneSetup.SceneSetupActiveValue = true;
            sceneCheck.SceneCheckActive = true;
            sceneCheck.SceneCheckDoneUntil = 42.0;

            feature.OnPreGameScreenShown(PreGameScreen.Records);

            Assert.Contains("AbandonSceneSetup", sceneSetup.Calls);
            Assert.False(sceneCheck.SceneCheckActive);
            Assert.Equal(-1.0, sceneCheck.SceneCheckDoneUntil);
            Assert.Contains("SetSceneCheckOverTolerance False", view.Calls);
        }

        /// <summary>Факт: показ «Что потренировать» при выключенном авто-советчике модель не
        /// спрашивает — раздел показан, но запуск и запрос не начинались (S12, T103d2b).</summary>
        [Fact]
        public void OnPreGameScreenShown_NextUpWithoutAuto_DoesNotAsk()
        {
            host.AdvisorAutoEnabledValue = false;
            view.RecommendVisibleValue = true;

            feature.OnPreGameScreenShown(PreGameScreen.NextUp);

            Assert.False(feature.advisorEverOpened); // модель не запускалась
            Assert.Empty(host.Calls); // закрытие тоже не начиналось: раздел показан
        }

        /// <summary>Факт: ранние возвраты запроса совета — без модели, без демо-истории,
        /// без вариантов запроса нет (S12; T103d2c).</summary>
        [Fact]
        public void AdvisorOpenAndAsk_NoModelDemoOrPicks_ReturnsSilently()
        {
            feature.AdvisorOpenAndAsk(); // модели нет
            feature.demoHistory = true;
            feature.AdvisorOpenAndAsk(); // демо-история

            Assert.Empty(host.Calls);
            Assert.False(feature.advisorEverOpened);
        }

        /// <summary>Факт: примечание при отказе модели (T103d2c): «Модель не установлена.» —
        /// строка про правила, прочая причина — примечание снимается.</summary>
        [Fact]
        public void AdvisorFailNote_KnownReasonOnly()
        {
            Assert.Equal("Модель не установлена: совет составлен по правилам.",
                HistoryFeature.AdvisorFailNote("Модель не установлена."));
            Assert.Equal(string.Empty, HistoryFeature.AdvisorFailNote("Готовность не достигнута."));
        }

        /// <summary>Факт: отладка клиента модели из фонового потока уходит в поток интерфейса
        /// (trial-history, раздел 5, T103d2b): заглушка отдаёт Dispatcher текущего потока.</summary>
        [Fact]
        public void AdvisorDebug_GoesThroughDispatcherToSayDebug()
        {
            feature.AdvisorDebug("advisor: проверка");

            Assert.Contains("SayDebug advisor: проверка", host.Calls);
        }
    }
}
