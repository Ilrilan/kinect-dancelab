// T111f5c: безоконная проверка фичи «история попыток, рекомендации и советчик»
// (specs/player/architecture.md, раздел «Фичи», «Шаблон выноса фичи», п. 6): фича с
// подставными поверхностями — записывающие заглушки IHistoryView и IHistoryHost; после метода
// фичи заглушки записали ожидаемые вызовы вида и окна с ожидаемыми аргументами, состояние
// фичи изменилось как в сегодняшнем коде, файл истории пишется и читается во временном
// каталоге. Методы, работающие с моделью советчика по сети и таймерами, без окна не
// проверяются: AdvisorAskAsync (запрос к модели и применение ответа), AdvisorOpenAndAsk после
// ранних возвратов (запуск процесса модели), AdvisorOnSectionShown при включённом
// авто-советчике. Окно и WPF-видео не создаются; RunOnUi заглушка выполняет переданное действие сразу.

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
        private static AttemptScore Score(double total01 = 0.9) => new AttemptScore(0.8, total01, 2, 0.7, 0);

        /// <summary>Факт: оконченная попытка пишется в файл истории профиля во временном
        /// каталоге (history, раздел 2): строка с полями каталога, оценка, покрытие,
        /// длительность; попытка в ходу гасится (specs/player/history.md, T103c).</summary>
        [Fact]
        public void AppendAttempt_Done_WritesRowToHistoryFileAndClosesAttempt()
        {
            var pid = SetCurrentProfile("Игрок один");
            attempt.AttemptOpenValue = true;
            attempt.LastScoreValue = Score(0.9);
            attempt.CoverageSumValue = 1.5;
            attempt.CoverageCountValue = 2;

            feature.AppendAttempt(done: true, sec: 60.0);

            var path = host.HistoryFile(pid);
            Assert.True(File.Exists(path), "файл истории создан");
            var rows = AttemptHistory.Load(path);
            Assert.Single(rows);
            Assert.Equal("gLO_sBM_cAll_d14_mLO5_ch02", rows[0].Seq);
            Assert.Equal(0.9, rows[0].Total01, 5);
            Assert.Equal(0.75, rows[0].Coverage01, 5); // 1.5 / 2
            Assert.Equal(60.0, rows[0].Sec, 5);
            Assert.Equal(1.0, rows[0].Speed, 5);
            Assert.True(rows[0].Done);
            Assert.False(attempt.AttemptOpenValue); // вызов означает конец попытки
            Assert.Contains("CloseAttempt", attempt.Calls); // попытка закрыта операцией фичи попытки (T112a4-a)
            Assert.Empty(view.SetHistoryArgs); // список чужого владельца не трогается (владелец ещё не читал)
        }

        /// <summary>Факт: штамп попытки берётся с часов класса (T112s-a7): на подставных часах
        /// 2025-06-15 12:00 UTC строка файла истории датирована ровно этим моментом, а не
        /// системным сегодня (формат писателя истории yyyy-MM-ddTHH:mm:ssZ).</summary>
        [Fact]
        public void AppendAttempt_FakeClock_RecordStampFromFixedMoment()
        {
            var pid = SetCurrentProfile("Игрок один");
            attempt.AttemptOpenValue = true;
            attempt.LastScoreValue = Score(0.9);
            attempt.CoverageSumValue = 1.5;
            attempt.CoverageCountValue = 2;
            feature.Clock = new FakeClock(new DateTime(2025, 6, 15, 12, 0, 0, DateTimeKind.Utc));

            feature.AppendAttempt(done: true, sec: 60.0);

            var text = File.ReadAllText(host.HistoryFile(pid));
            Assert.Contains("2025-06-15T12:00:00Z", text); // штамп ровно с подставных часов
        }

        /// <summary>Факт: попытки в ходу нет — файл не пишется и отладки нет (AppendAttemptCore).</summary>
        [Fact]
        public void AppendAttempt_NotOpen_WritesNothing()
        {
            var pid = SetCurrentProfile("Игрок один");
            attempt.AttemptOpenValue = false;
            attempt.LastScoreValue = Score();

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

            attempt.AttemptOpenValue = true;
            attempt.LastScoreValue = Score(0.4);
            feature.AppendAttempt(done: false, sec: 5.0); // раньше трети — не пишется
            Assert.False(File.Exists(host.HistoryFile(pid)));

            attempt.AttemptOpenValue = true; // попытка в ходу не гасилась: записи не было
            feature.AppendAttempt(done: false, sec: 20.0); // две трети — пишется
            var rows = AttemptHistory.Load(host.HistoryFile(pid));
            Assert.Single(rows);
            Assert.False(rows[0].Done);
            Assert.Equal(20.0, rows[0].Sec, 5);
        }

        /// <summary>Факт: попытка игрока пары пишется в его файл по его профилю и его оценке,
        /// его признак «попытка в ходу» гасится (duel, раздел 4, T107d).</summary>
        [Fact]
        public void AppendAttempt_Duo_WritesPerPlayerRun()
        {
            var run = new StubHistoryDuoRun { ProfileId = "duo-player", AttemptOpen = true, LastScore = Score(0.7), CoverageSum = 1.0, CoverageCount = 4 };

            feature.AppendAttempt(done: true, sec: 90.0, run);

            var rows = AttemptHistory.Load(host.HistoryFile("duo-player"));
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
            Assert.Single(AttemptHistory.Load(host.HistoryFile("duo-left")));
            Assert.Single(AttemptHistory.Load(host.HistoryFile("duo-right")));
            Assert.False(File.Exists(host.HistoryFile(pid))); // сольная запись не пишется

            host.DuoAttemptOnValue = false;
            attempt.AttemptOpenValue = true;
            attempt.LastScoreValue = Score(0.8);
            attempt.CoverageSumValue = 1.0;
            attempt.CoverageCountValue = 4;
            feature.AppendAttemptsForAll(done: true, sec: 45.0);
            var soloRows = AttemptHistory.Load(host.HistoryFile(pid));
            Assert.Single(soloRows);
            Assert.Equal(0.8, soloRows[0].Total01, 5);
            Assert.Equal(0.25, soloRows[0].Coverage01, 5); // 1.0 / 4
            Assert.Contains("CloseAttempt", attempt.Calls); // сольная попытка закрыта операцией (T112a4-a)
        }

        /// <summary>Факт: демо-история в состоянии снимков не пишется в файл (S12).</summary>
        [Fact]
        public void AppendAttempt_DemoHistory_DoesNotTouchFile()
        {
            var pid = SetCurrentProfile("Игрок один");
            feature.demoHistory = true;
            attempt.AttemptOpenValue = true;
            attempt.LastScoreValue = Score();

            feature.AppendAttempt(done: true, sec: 60.0);

            Assert.False(File.Exists(host.HistoryFile(pid)));
            Assert.False(attempt.AttemptOpenValue); // признак гасится до проверки демо-режима (как в коде окна)
            Assert.Contains("CloseAttempt", attempt.Calls);
        }
    }
}
