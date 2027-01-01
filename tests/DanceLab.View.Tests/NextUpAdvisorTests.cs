// T111f8sd7: безоконная проверка раздела «Что потренировать дальше» и советчика
// (NextUpAdvisor; тела переехали из HistoryFeature слово в слово). Заглушки вида, окна
// и чужих фич — те же, что у HistoryFeatureTests; работа с моделью по сети и запуск
// процесса модели без окна не проверяются (как в HistoryFeatureTests). Окно и WPF-видео
// не создаются; RunOnUi заглушка выполняет переданное действие сразу.

using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Раздел «Что потренировать дальше» без окна: пересчёт вариантов, ранние
    /// возвраты запроса, отладка клиента модели.</summary>
    public class NextUpAdvisorTests : IDisposable
    {
        private readonly string root;
        private readonly StubHistoryView view;
        private readonly StubHistoryHost host;
        private readonly HistoryFeature feature;
        private readonly NextUpAdvisor advisor;

        public NextUpAdvisorTests()
        {
            root = Path.Combine(Path.GetTempPath(), "nextup-advisor-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            view = new StubHistoryView();
            host = new StubHistoryHost(root);
            feature = new HistoryFeature(host, view, new StubHistorySceneSetupActions(), new StubHistorySceneCheckActions(),
                () => new StubHistoryAttempt(), () => new StubHistoryCard(), host);
            advisor = new NextUpAdvisor(host, view, feature);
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

        private static AttemptRecord Attempt(double sec = 60.0, bool done = true)
        {
            return new AttemptRecord(DateTime.UtcNow, "gLO_sBM_cAll_d14_mLO5_ch02", "LO", "basic", string.Empty,
                string.Empty, 0.5, 1, 0.6, sec, 1.0, done);
        }

        /// <summary>История с попыткой и каталог с одной записью: правила строят варианты
        /// (та же фикстура, что у RefreshRecommendations_BuildsRefsAndShowsPicks).</summary>
        private (IReadOnlyList<AttemptRecord> History, List<DanceRef> Refs) PicksFixture()
        {
            host.CatalogValue.Add(new RecordEntry("gZZ_sBM_cAll_d14", "ZZ", advanced: false, typeNo: "14", source: "smpl"));
            return (new List<AttemptRecord> { Attempt() }, new DanceRefCatalog().Ensure(host.Catalog));
        }

        /// <summary>Факт: сегодняшняя местная дата приходит с часов класса (T112s-a7): на
        /// подставных часах 2025-06-15 попытка LO от 2025-06-14 свежая, правило «давно не
        /// танцевали» (порог 7 дней, RecommendationRules.StaleDays) не срабатывает и вариант
        /// один по непробованному ZZ; при системном времени попытка давняя на сотни дней,
        /// правило добавляет вариант LO и выбор другой.</summary>
        [Fact]
        public void RefreshRecommendations_FakeClock_TodayFromFixedMoment()
        {
            advisor.Clock = new FakeClock(new DateTime(2025, 6, 15, 12, 0, 0, DateTimeKind.Utc));
            host.CatalogValue.Add(new RecordEntry("gLO_sBM_cAll_d14", "LO", advanced: false, typeNo: "14", source: "smpl"));
            host.CatalogValue.Add(new RecordEntry("gZZ_sBM_cAll_d14", "ZZ", advanced: false, typeNo: "14", source: "smpl"));
            var refs = new DanceRefCatalog().Ensure(host.Catalog);
            var history = new List<AttemptRecord>
            {
                new AttemptRecord(new DateTime(2025, 6, 14, 12, 0, 0, DateTimeKind.Utc),
                    "gLO_sBM_cAll_d14_mLO5_ch02", "LO", "basic", "5", "Локинг", 0.5, 1, 0.6, 60.0, 1.0, true),
            };

            advisor.RefreshRecommendations(history, refs);

            Assert.Single(view.SetRecommendationsArgs);
            Assert.Single(view.SetRecommendationsArgs[0].Picks); // правило «давно» не сработало: вариант только ZZ
        }

        /// <summary>Факт: примечание при отказе модели (T103d2c): «Модель не установлена.» —
        /// строка про правила, прочая причина — примечание снимается.</summary>
        [Fact]
        public void AdvisorFailNote_OnlyKnownReason()
        {
            Assert.Equal("Модель не установлена: совет составлен по правилам.",
                NextUpAdvisor.AdvisorFailNote("Модель не установлена."));
            Assert.Equal(string.Empty, NextUpAdvisor.AdvisorFailNote("Готовность не достигнута."));
        }

        /// <summary>Факт: без истории и без каталога варианты пустые — раздел получает пустой
        /// список и шаблонную фразу без примечания (history, раздел 4).</summary>
        [Fact]
        public void RefreshRecommendations_EmptyInputs_ShowsEmptyPicks()
        {
            advisor.RefreshRecommendations(Array.Empty<AttemptRecord>(), new List<DanceRef>());

            Assert.Single(view.SetRecommendationsArgs);
            Assert.Empty(view.SetRecommendationsArgs[0].Picks);
            Assert.Single(view.SetAdviceArgs);
            Assert.Equal(string.Empty, view.SetAdviceArgs[0].Main);
            Assert.Null(view.SetAdviceArgs[0].Note);
        }

        /// <summary>Факт: пересчёт по истории и каталогу — раздел получает варианты и пояснение
        /// сразу; авто-советчик выключен — примечания нет (history, разделы 4-5, T103d2b).</summary>
        [Fact]
        public void RefreshRecommendations_ByHistoryAndCatalog_ShowsPicks()
        {
            var (history, refs) = PicksFixture();

            advisor.RefreshRecommendations(history, refs);

            var (picks, shownRefs) = view.SetRecommendationsArgs[0];
            Assert.True(picks.Count > 0, "варианты по истории построены");
            Assert.Single(shownRefs);
            Assert.Equal("gZZ_sBM_cAll_d14", shownRefs[0].Seq);
            Assert.Null(view.SetAdviceArgs[0].Note);
        }

        /// <summary>Факт: авто-советчик включён, модели нет — под вариантами строка про правила
        /// (RefreshRecommendations, history, раздел 5).</summary>
        [Fact]
        public void RefreshRecommendations_AutoEnabledWithoutModel_NotesRules()
        {
            host.AdvisorAutoEnabledValue = true;
            var (history, refs) = PicksFixture();

            advisor.RefreshRecommendations(history, refs);

            Assert.True(view.SetRecommendationsArgs[0].Picks.Count > 0);
            Assert.Equal("Модель не установлена: совет составлен по правилам.", view.SetAdviceArgs[0].Note);
        }

        /// <summary>Факт: ранние возвраты AdvisorOnSectionShown — авто-советчик выключен или
        /// раздел скрыт: модель не запускается (S12, T103d2b).</summary>
        [Fact]
        public void AdvisorOnSectionShown_Guards_DoNotAsk()
        {
            host.AdvisorAutoEnabledValue = false;
            view.RecommendVisibleValue = true;
            advisor.AdvisorOnSectionShown(Array.Empty<AttemptRecord>(), new List<DanceRef>(), seq => null);

            host.AdvisorAutoEnabledValue = true;
            view.RecommendVisibleValue = false;
            advisor.AdvisorOnSectionShown(Array.Empty<AttemptRecord>(), new List<DanceRef>(), seq => null);

            Assert.False(advisor.advisorEverOpened);
            Assert.Empty(host.Calls);
            Assert.Empty(view.Calls);
        }

        /// <summary>Факт: без клиента модели запрос не начинается и признак запуска не
        /// поднимается (AdvisorOpenAndAsk, T103d2c).</summary>
        [Fact]
        public void AdvisorOpenAndAsk_NoModel_NoStateChange()
        {
            host.AdvisorAutoEnabledValue = true;
            view.RecommendVisibleValue = true;

            advisor.AdvisorOpenAndAsk(Array.Empty<AttemptRecord>(), new List<DanceRef>(), seq => null);

            Assert.False(advisor.advisorEverOpened);
            Assert.Empty(host.Calls);
        }

        /// <summary>Факт: исходное состояние советчика пустое, читается тем членом, которым
        /// пользуется окно (T112s-b8, ревью): признак запуска false, исхода запроса нет.</summary>
        [Fact]
        public void AdvisorInitialState_NotOpened_NoOutcome()
        {
            Assert.False(advisor.advisorEverOpened);
            Assert.Null(advisor.advisorLast);
        }

        /// <summary>Факт: состояние советчика меняется открытием и читается тем членом, которым
        /// пользуется окно (T112s-b8, ревью): клиент модели есть, модель не установлена (файлов
        /// модели в каталоге теста нет), поэтому Open безвреден и запрос не уходит; исхода до
        /// ответа нет.</summary>
        [Fact]
        public void AdvisorOpenAndAsk_WithClient_SetsEverOpened()
        {
            host.AdvisorAutoEnabledValue = true;
            view.RecommendVisibleValue = true;
            host.AdvisorValue = new AdvisorClient(root, line => { });
            var (history, refs) = PicksFixture();
            advisor.RefreshRecommendations(history, refs);

            advisor.AdvisorOpenAndAsk(history, refs, seq => null);

            Assert.True(advisor.advisorEverOpened); // не исходное значение: признак пишет советчик
            Assert.Null(advisor.advisorLast); // модель не установлена: запрос не ушёл
            Assert.Empty(host.Calls);
        }

        /// <summary>Факт: отладка клиента модели идёт в SayDebug окна (RunOnUi заглушка
        /// выполняет действие сразу; history, раздел 5, T103d2b).</summary>
        [Fact]
        public void AdvisorDebug_GoesToHostSayDebug()
        {
            advisor.AdvisorDebug("advisor: проверка");

            Assert.Contains("SayDebug advisor: проверка", host.Calls);
        }
    }
}
