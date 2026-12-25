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
        /// <summary>Факт: история читается при первом показе и показывается виду; повторный
        /// вызов с тем же владельцем не перечитывает (trial-history, раздел 6, T103d2a).</summary>
        [Fact]
        public void EnsureHistory_LoadsFileOnceAndShows()
        {
            var pid = SetCurrentProfile("Игрок один");
            AttemptHistory.Append(host.HistoryFile(pid), Attempt(30.0));
            AttemptHistory.Append(host.HistoryFile(pid), Attempt(45.0));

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
            AttemptHistory.Append(host.HistoryFile(first), Attempt());
            feature.EnsureHistory();

            var second = SetCurrentProfile("Игрок два");
            AttemptHistory.Append(host.HistoryFile(second), Attempt());
            AttemptHistory.Append(host.HistoryFile(second), Attempt());
            AttemptHistory.Append(host.HistoryFile(second), Attempt());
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
            AttemptHistory.Append(path, Attempt());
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
            AttemptHistory.Append(path, Attempt());
            using var locked = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.None); // файл держит писатель

            feature.DeleteHistoryFile("busy-profile");

            var debug = host.Calls.Where(line => line.StartsWith("SayDebug")).ToList();
            Assert.Single(debug);
            Assert.StartsWith("SayDebug История профиля не удалена.", debug[0]);
        }
    }
}
