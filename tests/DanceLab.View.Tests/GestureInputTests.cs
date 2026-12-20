// T111f2b2: безоконная проверка источника жестов (specs/player/trial-architecture.md,
// Contract «Переходники: один вход команд»): реальный GestureController с демо-позами
// (GestureDemo, как в GestureHeadTests) подаёт Shake и FreeNod в GestureInput; источник
// пишет строку ввода «shake»/«nod» (принцип 3), в игровом оформлении отдаёт в UserInput
// ровно одну команду — Cancel(Gesture) на покачивание, Confirm(Gesture) на кивок; в
// отладочном оформлении команд нет, строки ввода есть; Dispose снимает подписки.
// Журнал — SessionJournal.Start во временном каталоге. Окно не создаётся (StaRunner).

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Источник жестов, без окна: команды в раковину и строки ввода в журнал.</summary>
    public class GestureInputTests : IDisposable
    {
        /// <summary>Размер окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Тик жестов окна: 1/30 секунды.</summary>
        private const double Step = 1.0 / 30.0;

        private readonly string root;

        public GestureInputTests()
        {
            root = Path.Combine(Path.GetTempPath(), "gesture-input-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Чтение строк журнала при открытом писателе: FileShare.ReadWrite (как в SessionJournalTests).</summary>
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

        /// <summary>Вход для теста: раковина-сборщик, маршалер «исполнить сразу», журнал
        /// во временном каталоге; источник подписан на Shake и FreeNod контроллера.</summary>
        private (GestureInput Source, GestureController Controller, List<FlowCommand> Commands, SessionJournal Journal) Setup(
            UiMode mode)
        {
            var commands = new List<FlowCommand>();
            var journal = SessionJournal.Start(root, string.Empty)!;
            var input = new UserInput(
                commands.Add,
                action => action(), // маршалер «исполнить сразу»: источник и раковина в одном потоке
                new InputOptions { Mode = mode, Gestures = true });
            var controller = new GestureController();
            var source = new GestureInput(controller, input, journal);
            return (source, controller, commands, journal);
        }

        /// <summary>Тик стойки: часы трекера идут, кивка и покачивания нет.</summary>
        private static void Stance(GestureController controller)
        {
            var noTargets = Array.Empty<GestureTarget>();
            for (var i = 0; i < 30; i++)
            {
                controller.Step(Step, GestureDemo.Stance(), noTargets, RootWidth, RootHeight, null);
            }
        }

        private static void Shake(GestureController controller)
        {
            var noTargets = Array.Empty<GestureTarget>();
            for (var i = 0; i < 9; i++)
            {
                controller.Step(Step, GestureDemo.Shake(0.10), noTargets, RootWidth, RootHeight, null);
            }

            for (var i = 0; i < 9; i++)
            {
                controller.Step(Step, GestureDemo.Shake(-0.10), noTargets, RootWidth, RootHeight, null);
            }
        }

        private static void Nod(GestureController controller)
        {
            var noTargets = Array.Empty<GestureTarget>();
            for (var i = 0; i < 60; i++) // кивок держится 2 секунды: ровно один FreeNod на переднем фронте (S121)
            {
                controller.Step(Step, GestureDemo.Nod(-0.10), noTargets, RootWidth, RootHeight, null);
            }
        }

        [Fact]
        public void Shake_GameMode_OneCancelGestureCommandAndInputLine()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller); // стойка: переднего фронта нет
            Shake(controller);

            var command = Assert.Single(commands);
            Assert.Equal(CommandKind.Cancel, command.Kind);
            Assert.Null(command.TargetId);
            Assert.Equal(FlowSource.Gesture, command.Source);

            var line = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "shake"));
            Assert.StartsWith("покачивание головой; ", line.Details);
            journal.Dispose();
        }

        [Fact]
        public void Nod_GameMode_OneConfirmGestureCommandAndInputLine()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            Nod(controller);

            var command = Assert.Single(commands);
            Assert.Equal(CommandKind.Confirm, command.Kind);
            Assert.Null(command.TargetId);
            Assert.Equal(FlowSource.Gesture, command.Source);

            var line = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "nod"));
            Assert.StartsWith("кивок без выбранного элемента; ", line.Details);
            journal.Dispose();
        }

        [Fact]
        public void DebugMode_NoCommands_InputLinesWritten()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Debug);

            Stance(controller);
            Nod(controller);
            Stance(controller); // вернуть голову: передний фронт покачивания с чистого листа
            Shake(controller);

            Assert.Empty(commands); // в отладочном оформлении источники команд не подают (К3)

            var whats = ParseAll(journal.Path).Where(l => l.Kind == "input").Select(l => l.What).ToArray();
            Assert.Contains("nod", whats);
            Assert.Contains("shake", whats);
            journal.Dispose();
        }

        [Fact]
        public void Dispose_Unsubscribes_NoCommandsAndNoInputLines()
        {
            var (source, controller, commands, journal) = Setup(UiMode.Game);

            Stance(controller);
            Shake(controller); // до Dispose: одна команда и одна строка ввода
            var command = Assert.Single(commands);
            Assert.Equal(CommandKind.Cancel, command.Kind);

            source.Dispose(); // подписки сняты
            commands.Clear();
            Stance(controller);
            Shake(controller);
            Nod(controller);

            Assert.Empty(commands); // после Dispose ни команды, ни строки ввода нет
            Assert.DoesNotContain(ParseAll(journal.Path), l => l.Kind == "input" && l.What == "nod");
            journal.Dispose();
        }
    }
}
