// T111f5c: безоконная проверка фичи «история попыток, рекомендации и советчик»
// (specs/player/architecture.md, раздел «Фичи», «Шаблон выноса фичи», п. 6): фича с
// подставными поверхностями — записывающие заглушки IHistoryView и IHistoryHost; после метода
// фичи заглушки записали ожидаемые вызовы вида и окна с ожидаемыми аргументами, состояние
// фичи изменилось как в сегодняшнем коде, файл истории пишется и читается во временном
// каталоге. Модель советчика по сети и таймеры без окна не проверяются: AdvisorAskAsync
// (запрос к модели и применение ответа), AdvisorOpenAndAsk после ранних возвратов (запуск
// процесса модели). Маршрут авто-советчика при показе «Что потренировать» проверен до
// раннего возврата «модель не установлена»: OnPreGameScreenShown_NextUpWithAuto_OpensAdvisor
// (T112s-p1) ведёт включённое авто через OnPreGameScreenShown до AdvisorOpenAndAsk советчика
// фичи — признак запуска поднимается, запрос не уходит. Окно и WPF-видео не создаются;
// RunOnUi заглушка выполняет переданное действие сразу.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class HistoryFeatureTests : IDisposable
    {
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

            Assert.False(feature.Advisor.advisorEverOpened); // модель не запускалась
            Assert.Empty(host.Calls); // закрытие тоже не начиналось: раздел показан
        }

        /// <summary>Факт: ранние возвраты запроса совета — без модели, без демо-истории,
        /// без вариантов запроса нет (S12; T103d2c).</summary>
        [Fact]
        public void AdvisorOpenAndAsk_NoModelDemoOrPicks_ReturnsSilently()
        {
            feature.Advisor.AdvisorOpenAndAsk(feature.history, feature.danceRefs, feature.FindDanceRef); // модели нет
            feature.demoHistory = true;
            feature.Advisor.AdvisorOpenAndAsk(feature.history, feature.danceRefs, feature.FindDanceRef); // демо-история

            Assert.Empty(host.Calls);
            Assert.False(feature.Advisor.advisorEverOpened);
        }

        /// <summary>Факт: исходное состояние советчика фичи пустое, читается тем членом,
        /// которым пользуется окно (T112s-b8, ревью).</summary>
        [Fact]
        public void AdvisorInitialState_FeatureAdvisorDefaults()
        {
            Assert.False(feature.Advisor.advisorEverOpened);
            Assert.Null(feature.Advisor.advisorLast);
        }

        /// <summary>Факт: проводка «окно читает состояние советчика у советчика» доведена до
        /// истинного состояния (T112s-b8, ревью): история с попыткой даёт варианты, открытие
        /// через фичу поднимает признак у советчика, чтение тем членом, которым пользуется окно;
        /// клиент модели есть, модель не установлена (файлов модели в каталоге теста нет),
        /// поэтому Open безвреден и запрос не уходит.</summary>
        [Fact]
        public void AdvisorOpenAndAsk_WithClient_SetsEverOpenedOnFeatureAdvisor()
        {
            var pid = SetCurrentProfile("Игрок один");
            host.CatalogValue.Add(new RecordEntry("gZZ_sBM_cAll_d14", "ZZ", advanced: false, typeNo: "14", source: "smpl"));
            AttemptHistory.Append(host.HistoryFile(pid), Attempt());
            feature.EnsureHistory(); // рекомендации построены, танцы каталога готовы
            host.AdvisorValue = new AdvisorClient(root, line => { });

            feature.Advisor.AdvisorOpenAndAsk(feature.history, feature.danceRefs!, feature.FindDanceRef);

            Assert.True(feature.Advisor.advisorEverOpened); // не исходное значение: проводка работает
            Assert.Null(feature.Advisor.advisorLast); // запрос не ушёл: модель не установлена
            Assert.Empty(host.Calls);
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

        /// <summary>Факт: отладка клиента модели уходит в SayDebug через RunOnUi
        /// (history, раздел 5, T103d2b): заглушка выполняет переданное действие сразу.</summary>
        [Fact]
        public void AdvisorDebug_GoesThroughRunOnUiToSayDebug()
        {
            feature.Advisor.AdvisorDebug("advisor: проверка");

            Assert.Contains("SayDebug advisor: проверка", host.Calls);
        }

        /// <summary>Факт: собственный маршрут фичи с включённым авто-советчиком доходит до
        /// советчика (T112s-p1, ревью T112s-b8): показ «Что потренировать» через
        /// OnPreGameScreenShown открывает модель у советчика фичи; признак запуска читается тем
        /// членом, которым пользуется окно; клиент модели есть, модель не установлена, поэтому
        /// запрос не уходит.</summary>
        [Fact]
        public void OnPreGameScreenShown_NextUpWithAuto_OpensAdvisor()
        {
            var pid = SetCurrentProfile("Игрок один");
            host.CatalogValue.Add(new RecordEntry("gZZ_sBM_cAll_d14", "ZZ", advanced: false, typeNo: "14", source: "smpl"));
            AttemptHistory.Append(host.HistoryFile(pid), Attempt());
            feature.EnsureHistory(); // рекомендации построены, танцы каталога готовы
            host.AdvisorValue = new AdvisorClient(root, line => { });
            host.AdvisorAutoEnabledValue = true;
            view.RecommendVisibleValue = true;

            feature.OnPreGameScreenShown(PreGameScreen.NextUp);

            Assert.True(feature.Advisor.advisorEverOpened); // маршрут дошёл до AdvisorOpenAndAsk
            Assert.Null(feature.Advisor.advisorLast); // модель не установлена: запрос не ушёл
            Assert.Empty(host.Calls);
        }
    }
}
