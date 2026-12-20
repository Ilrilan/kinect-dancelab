using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка помощника журнала регрессии (specs/player/trial-debug-journal.md,
    /// S12, контракт «Регрессии (S12)», T110ad5): строка на диске сразу после Say, дописывание
    /// вторым экземпляром, 1000 строк из 4 потоков под одним замком, срабатывание и отмена
    /// предела времени, отсутствующий каталог не бросает исключение.
    /// Файлы — во временном каталоге, уникальном на тест.
    /// </summary>
    public class RegressionLogTests : IDisposable
    {
        private static readonly Regex Stamp = new Regex(@"^\[\d{2}:\d{2}:\d{2}\.\d{3}\] ", RegexOptions.Compiled);

        private readonly string root;

        public RegressionLogTests()
        {
            root = Path.Combine(Path.GetTempPath(), "regress-log-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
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

        private string PathOf(string name) => Path.Combine(root, name);

        private static string[] ReadAllLinesSafe(string path)
        {
            if (!File.Exists(path))
            {
                return Array.Empty<string>();
            }

            return File.ReadAllLines(path);
        }

        [Fact]
        public void Say_AppendsToDiskImmediately()
        {
            var path = PathOf("immediate.log");
            using (var log = new RegressionLog(path))
            {
                log.Say("regress media: старт");
                var lines = ReadAllLinesSafe(path); // без отдельного сброса
                Assert.Single(lines);
                Assert.True(Stamp.IsMatch(lines[0]), "нет отметки времени: " + lines[0]);
                Assert.EndsWith("] regress media: старт", lines[0]);
            }
        }

        [Fact]
        public void SecondInstance_AppendsAndKeepsFirstLines()
        {
            var path = PathOf("append.log");
            using (var first = new RegressionLog(path))
            {
                first.Say("первого прогона строка");
            }

            using (var second = new RegressionLog(path))
            {
                second.Say("второго прогона строка");
            }

            var lines = ReadAllLinesSafe(path);
            Assert.Equal(2, lines.Length);
            Assert.Contains("первого прогона строка", lines[0]);
            Assert.Contains("второго прогона строка", lines[1]);
        }

        [Fact]
        public void Say_FromFourThreads_ProducesExactLineCount()
        {
            var path = PathOf("threads.log");
            using (var log = new RegressionLog(path))
            {
                var threads = new Thread[4];
                for (var t = 0; t < threads.Length; t++)
                {
                    var id = t;
                    threads[t] = new Thread(() =>
                    {
                        for (var i = 0; i < 250; i++)
                        {
                            log.Say("поток " + id + " строка " + i);
                        }
                    });
                    threads[t].Start();
                }

                foreach (var thread in threads)
                {
                    thread.Join();
                }
            }

            var lines = ReadAllLinesSafe(path);
            Assert.Equal(1000, lines.Length);
            foreach (var line in lines)
            {
                Assert.Matches(Stamp, line);
            }
        }

        [Fact]
        public void Limit_Exceeded_WritesFailLineAndCallsExitOnce()
        {
            var path = PathOf("limit-fired.log");
            var exits = 0;
            var exited = new ManualResetEventSlim(false);
            using (var log = new RegressionLog(path, TimeSpan.FromMilliseconds(200), () =>
            {
                Interlocked.Increment(ref exits);
                exited.Set();
            }))
            {
                log.StepName = "загрузка трека";
                Assert.True(exited.Wait(TimeSpan.FromSeconds(2)), "действие выхода не вызвано за 2 с");
                Assert.Equal(1, exits);
            }

            var lines = ReadAllLinesSafe(path);
            Assert.NotEmpty(lines);
            var last = lines[lines.Length - 1];
            Assert.Contains("RESULT: FAIL: время прогона вышло, последний шаг ", last);
            Assert.Contains("загрузка трека", last);
            Assert.True(Stamp.IsMatch(last), "нет отметки времени: " + last);
        }

        [Fact]
        public void Limit_DisposedBeforeExpiry_DoesNotFire()
        {
            var path = PathOf("limit-cancelled.log");
            var exits = 0;
            using (var log = new RegressionLog(path, TimeSpan.FromMilliseconds(200), () => Interlocked.Increment(ref exits)))
            {
                log.StepName = "сцена";
                log.Say("до отмены предела");
                log.Dispose();
                Thread.Sleep(400);
                Assert.Equal(0, exits);
            }

            Assert.All(ReadAllLinesSafe(path), line => Assert.DoesNotContain("RESULT: FAIL", line));
        }

        [Fact]
        public void Say_ToMissingDirectory_DoesNotThrow()
        {
            var path = Path.Combine(root, "нет-такого-каталога", "journal.log");
            using (var log = new RegressionLog(path))
            {
                log.Say("строка в несуществующий каталог"); // ошибка записи не бросается наружу
            }
        }
    }
}
