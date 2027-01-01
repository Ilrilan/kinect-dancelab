// T111f5c: безоконная проверка фичи «история попыток, рекомендации и советчик»
// (specs/player/architecture.md, раздел «Фичи», «Шаблон выноса фичи», п. 6): фича с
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
            feature.Advisor.AdvisorOpenAndAsk(); // модели нет
            feature.demoHistory = true;
            feature.Advisor.AdvisorOpenAndAsk(); // демо-история

            Assert.Empty(host.Calls);
            Assert.False(feature.Advisor.advisorEverOpened);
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
        /// (history, раздел 5, T103d2b): заглушка отдаёт Dispatcher текущего потока.</summary>
        [Fact]
        public void AdvisorDebug_GoesThroughDispatcherToSayDebug()
        {
            feature.Advisor.AdvisorDebug("advisor: проверка");

            Assert.Contains("SayDebug advisor: проверка", host.Calls);
        }
    }
}
