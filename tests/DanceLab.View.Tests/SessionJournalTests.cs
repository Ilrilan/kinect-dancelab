using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка журнала сеанса (specs/player/trial-debug-journal.md, контракт «Журнал»,
    /// S11, T110ad1): строка читается назад, правило причины, наблюдатели, паузы debug и sensor,
    /// строка на диске до Dispose, хранение 30 сеансов, печать, error, Unexplained.
    /// Время задаётся тестом (контракт: часы вводятся в класс), файлы — во временном каталоге.
    /// </summary>
    public class SessionJournalTests : IDisposable
    {
        private readonly string root;

        public SessionJournalTests()
        {
            root = Path.Combine(Path.GetTempPath(), "journal-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Часы теста: Now двигает сам тест, класс видит Func-секунды.</summary>
        private sealed class FakeClock
        {
            public double Now;
            public Func<double> Seconds => () => Now;
        }

        /// <summary>Брошенное исключение со стеком (у сконструированного стека нет).</summary>
        private static Exception Thrown()
        {
            try
            {
                throw new InvalidOperationException("сенсор не отвечает");
            }
            catch (InvalidOperationException e)
            {
                return e;
            }
        }

        /// <summary>Чтение строк журнала, пока писатель держит файл открытым: FileShare.ReadWrite
        /// (File.ReadAllLines на net48 открывает с FileShare.Read и получает отказ).</summary>
        private static string[] ReadAll(string path)
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream, new UTF8Encoding(false));
            var lines = new List<string>();
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                lines.Add(line);
            }

            return lines.ToArray();
        }

        private static JournalLine[] ParseAll(string path)
        {
            return ReadAll(path).Select(JournalLine.Parse).ToArray();
        }

        [Fact]
        public void Line_ReadsBackWithSameFieldsInSameOrder()
        {
            var clock = new FakeClock();
            var journal = SessionJournal.Start(root, "аргументы запуска", clock.Seconds)!;
            clock.Now = 1.25;
            journal.Input("nod", "кивок без выбранного элемента");
            var lines = ReadAll(journal.Path);
            Assert.Equal(2, lines.Length);

            // ключи строки всегда в порядке seq, t, kind, what, from, to, reason, details
            var raw = lines[1];
            var last = -1;
            foreach (var key in new[] { "seq", "t", "kind", "what", "from", "to", "reason", "details" })
            {
                var at = raw.IndexOf("\"" + key + "\"", StringComparison.Ordinal);
                Assert.True(at > last, "ключ не по порядку: " + key);
                last = at;
            }

            var line = JournalLine.Parse(raw);
            Assert.False(line.Truncated);
            Assert.Equal(2, line.Seq);
            Assert.Equal(1.25, line.T, 3);
            Assert.Equal("input", line.Kind);
            Assert.Equal("nod", line.What);
            Assert.Equal(string.Empty, line.From);
            Assert.Equal(string.Empty, line.To);
            Assert.Equal(string.Empty, line.Reason);
            Assert.Equal("кивок без выбранного элемента", line.Details);

            var start = JournalLine.Parse(lines[0]);
            Assert.Equal(1, start.Seq);
            Assert.Equal("start", start.Kind);
            Assert.Equal(Path.GetFileName(journal.SessionDir), start.What);
            Assert.Equal("аргументы запуска", start.Details);
            journal.Dispose();
        }

        [Fact]
        public void Input_SetsReasonForNextStateLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var value = "menu";
            journal.Watch("screen", () => value);
            journal.Input("nod", "кивок"); // первое наблюдение запоминается без строки
            value = "login";
            journal.EndTick(); // смена получает причину ввода
            var lines = ParseAll(journal.Path);
            Assert.Equal(3, lines.Length);
            Assert.Equal("input", lines[1].Kind);
            Assert.Equal("state", lines[2].Kind);
            Assert.Equal("screen", lines[2].What);
            Assert.Equal("menu", lines[2].From);
            Assert.Equal("login", lines[2].To);
            Assert.Equal("nod", lines[2].Reason);
            journal.Dispose();
        }

        [Fact]
        public void StateAfterBeginTickWithoutMark_IsAuto()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var value = "menu";
            journal.Watch("screen", () => value);
            journal.BeginTick();
            value = "login";
            journal.EndTick(); // после BeginTick без пометки причина — auto
            Assert.Equal("auto", ParseAll(journal.Path)[1].Reason);
            Assert.Equal(1, journal.Unexplained);
            journal.Dispose();
        }

        [Fact]
        public void Reason_SetsReasonForNextStateLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var value = "setup";
            journal.Watch("screen", () => value);
            value = "check";
            journal.Reason("часы: быстрая проверка"); // первое наблюдение значения — без строки
            value = "done";
            journal.EndTick();
            var state = ParseAll(journal.Path)[1];
            Assert.Equal("check", state.From);
            Assert.Equal("done", state.To);
            Assert.Equal("часы: быстрая проверка", state.Reason);
            Assert.Equal(0, journal.Unexplained);
            journal.Dispose();
        }

        [Fact]
        public void WatcherWithoutInput_UsesItsReasonWithoutInput()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var value = "start";
            journal.Watch("ritual", () => value, "счёт ритуала телом игрока");
            journal.BeginTick();
            value = "hold";
            journal.EndTick();
            Assert.Equal("счёт ритуала телом игрока", ParseAll(journal.Path)[1].Reason);
            Assert.Equal(0, journal.Unexplained);
            journal.Dispose();
        }

        [Fact]
        public void Watcher_WritesOnlyOnChange()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var value = "same";
            journal.Watch("screen", () => value);
            journal.BeginTick();
            journal.EndTick();
            journal.BeginTick();
            journal.EndTick();
            Assert.DoesNotContain(ParseAll(journal.Path), l => l.Kind == "state");
            journal.Dispose();
        }

        [Fact]
        public void InputAndReason_ObserveBeforeSettingNewReason()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var value = "a";
            journal.Watch("screen", () => value);
            journal.Input("nod", "первый ввод");
            value = "b";
            journal.Input("shake", "второй ввод"); // смена a→b ещё с причиной nod
            var lines = ParseAll(journal.Path);
            Assert.Equal(4, lines.Length);
            Assert.Equal("nod", lines[2].Reason);
            Assert.Equal("shake", lines[3].What);

            value = "c";
            journal.Reason("часы: отсчёт"); // смена b→c с причиной shake, строки Reason не пишет
            value = "d";
            journal.EndTick(); // смена c→d уже с новой причиной
            lines = ParseAll(journal.Path);
            Assert.Equal(6, lines.Length);
            Assert.Equal("shake", lines[4].Reason);
            Assert.Equal("часы: отсчёт", lines[5].Reason);
            journal.Dispose();
        }

        [Fact]
        public void Debug_DoesNotRepeatSameLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            journal.Note("debug", "одно и то же");
            journal.Note("debug", "одно и то же");
            journal.Note("debug", "другое");
            journal.Note("debug", "другое");
            journal.Dispose();
            var debug = ParseAll(journal.Path).Where(l => l.Kind == "debug").ToList();
            Assert.Equal(2, debug.Count);
            Assert.Equal("одно и то же", debug[0].Details);
            Assert.Equal("другое", debug[1].Details);
        }

        [Fact]
        public void Heartbeat_WritesAtMostOncePerSecond()
        {
            var clock = new FakeClock();
            var journal = SessionJournal.Start(root, string.Empty, clock.Seconds)!;
            journal.Heartbeat("кадров/с 30"); // первый — всегда
            clock.Now = 0.5;
            journal.Heartbeat("рано");
            clock.Now = 1.0;
            journal.Heartbeat("ровно секунда"); // прошло не меньше 1,0 с — пишется
            clock.Now = 1.5;
            journal.Heartbeat("опять рано");
            journal.Dispose();
            var sensor = ParseAll(journal.Path).Where(l => l.Kind == "sensor").ToList();
            Assert.Equal(2, sensor.Count);
            Assert.Equal("кадров/с 30", sensor[0].Details);
            Assert.Equal("ровно секунда", sensor[1].Details);
        }

        /// <summary>Возврат Heartbeat (T110ai1, контракт-дельта trial-debug-journal-change.md):
        /// первый вызов пишет строку и возвращает true; вызов сразу после — false и без строки;
        /// вызов через секунду — true и строка. Время задаётся тестом (контракт «Журнал»).</summary>
        [Fact]
        public void Heartbeat_ReturnsTrueOnlyWhenLineWritten()
        {
            var clock = new FakeClock();
            var journal = SessionJournal.Start(root, string.Empty, clock.Seconds)!;
            Assert.True(journal.Heartbeat("первый такт")); // первый вызов — строка и true
            Assert.False(journal.Heartbeat("сразу после")); // секунды не прошло — false и строки нет
            clock.Now = 1.0;
            Assert.True(journal.Heartbeat("через секунду")); // не меньше 1,0 с — строка и true
            journal.Dispose();
            var sensor = ParseAll(journal.Path).Where(l => l.Kind == "sensor").ToList();
            Assert.Equal(2, sensor.Count);
            Assert.Equal("первый такт", sensor[0].Details);
            Assert.Equal("через секунду", sensor[1].Details);
        }

        [Fact]
        public void Line_IsOnDiskBeforeDispose()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            journal.Note("event", "сцена сохранена: версия 2, экран записан");
            Assert.True(File.Exists(journal.Path));
            Assert.Contains(ParseAll(journal.Path), l => l.Kind == "event" && l.Details.Contains("сцена сохранена"));
            journal.Dispose();
        }

        [Fact]
        public void Start_Keeps30SessionDirs_LeavesForeignNames()
        {
            var now = DateTime.Now;
            for (var days = 33; days >= 1; days--)
            {
                Directory.CreateDirectory(Path.Combine(root, now.AddDays(-days).ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)));
            }

            Directory.CreateDirectory(Path.Combine(root, "not-a-session"));
            File.WriteAllText(Path.Combine(root, "keep.txt"), "чужой файл");

            var journal = SessionJournal.Start(root, "чистка");
            Assert.NotNull(journal);

            var sessionDirs = Directory
                .GetDirectories(root)
                .Count(n => Regex.IsMatch(Path.GetFileName(n), @"^\d{8}-\d{6}$"));
            Assert.Equal(30, sessionDirs);
            Assert.True(Directory.Exists(Path.Combine(root, "not-a-session")), "чужое имя папки не тронуто");
            Assert.True(File.Exists(Path.Combine(root, "keep.txt")), "чужой файл не тронут");
            Assert.False(Directory.Exists(Path.Combine(root, now.AddDays(-33).ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture))), "самая старая папка удалена");
            Assert.True(Directory.Exists(Path.Combine(root, now.AddDays(-1).ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture))), "свежая старая папка осталась");
            Assert.True(Directory.Exists(journal!.SessionDir), "новая папка сеанса на месте");
            journal.Dispose();
        }

        [Fact]
        public void Print_PrintsSummaryAndMarksTruncatedLine()
        {
            var okLine = "{\"seq\":1,\"t\":1.500,\"kind\":\"state\",\"what\":\"screen\",\"from\":\"menu\",\"to\":\"login\",\"reason\":\"auto\",\"details\":\"\"}";
            var broken = "{\"seq\":2,\"t\":2.000,\"kind\":\"input\",\"what\":\"nod";
            var text = SessionJournal.Print(new[] { okLine, broken });
            Assert.Contains("1.500  state  screen  menu → login  [auto]", text);
            Assert.Contains(broken + " (строка оборвана)", text);
            Assert.Contains("необъяснённых смен: 1", text);
        }

        [Fact]
        public void Error_WritesTypeAndMessage()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            journal.Error("OnTick", Thrown());
            var line = ParseAll(journal.Path).Single(l => l.Kind == "error"); // чтение с диска — строка уже записана
            Assert.Equal("OnTick", line.What);
            Assert.Contains("InvalidOperationException", line.Details);
            Assert.Contains("сенсор не отвечает", line.Details);
            journal.Dispose();
        }

        [Fact]
        public void Unexplained_CountsOnlyStateWithAutoReason()
        {
            var journal = SessionJournal.Start(root, string.Empty, new FakeClock().Seconds)!;
            var screen = "s1";
            var people = "p1";
            journal.Watch("screen", () => screen); // причина без ввода — auto
            journal.Watch("people", () => people, "сенсор"); // своя причина без ввода
            journal.BeginTick();
            screen = "s2";
            people = "p2";
            journal.EndTick(); // две строки state: auto и «сенсор»
            Assert.Equal(1, journal.Unexplained);

            journal.Input("nod", "кивок");
            screen = "s3";
            journal.EndTick(); // state с причиной ввода не считается
            Assert.Equal(1, journal.Unexplained);
            journal.Dispose();
            Assert.Equal(3, ParseAll(journal.Path).Count(l => l.Kind == "state"));
        }
    }
}
