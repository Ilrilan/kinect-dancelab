// T111f3b1: безоконная проверка источника клавиш (specs/player/trial-play-states.md,
// «Контракт (проект)» → «Новое публичное API»): PlayPause(true) пишет строку ввода «key» =
// «Space» и подаёт Press с целью PlayPause и источником Keyboard; Restart(true) — строку
// «key» = «R» и команду Restart с источником Keyboard; при false строка ввода пишется,
// в раковину ничего не уходит; маршалер зван ровно один раз на команду. Журнал —
// SessionJournal.Start во временном каталоге (как в GestureInputTests). Окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Источник клавиш, без окна: команды в раковину и строки ввода в журнал.</summary>
    public class KeyboardInputTests : IDisposable
    {
        private readonly string root;

        public KeyboardInputTests()
        {
            root = Path.Combine(Path.GetTempPath(), "keyboard-input-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Чтение строк журнала при открытом писателе: FileShare.ReadWrite (как в GestureInputTests).</summary>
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

        /// <summary>Вход для теста: раковина-сборщик, маршалер «исполнить сразу» или сборщик
        /// отложенных действий, журнал во временном каталоге.</summary>
        private (KeyboardInput Source, List<FlowCommand> Commands, List<Action> Marshaled, SessionJournal Journal) Setup(
            bool defer)
        {
            var commands = new List<FlowCommand>();
            var marshaled = new List<Action>();
            var journal = SessionJournal.Start(root, string.Empty)!;
            Action<Action> marshaler = defer ? marshaled.Add : action => action();
            var input = new UserInput(commands.Add, marshaler, new InputOptions());
            var source = new KeyboardInput(input, journal);
            return (source, commands, marshaled, journal);
        }

        /// <summary>Строки ввода «key» журнала: их пишет переходник.</summary>
        private static JournalLine[] KeyLines(SessionJournal journal)
        {
            return ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "key").ToArray();
        }

        [Fact]
        public void PlayPause_True_PressPlayPauseFromKeyboardAndKeyLine()
        {
            var (source, commands, _, journal) = Setup(defer: false);

            source.PlayPause(true);

            var command = Assert.Single(commands);
            Assert.Equal(CommandKind.Press, command.Kind);
            Assert.Equal(Targets.PlayPause, command.TargetId);
            Assert.Equal(FlowSource.Keyboard, command.Source);

            var line = Assert.Single(KeyLines(journal));
            Assert.Equal("Space", line.Details);
            journal.Dispose();
        }

        [Fact]
        public void Restart_True_RestartCommandFromKeyboardAndKeyLine()
        {
            var (source, commands, _, journal) = Setup(defer: false);

            source.Restart(true);

            var command = Assert.Single(commands);
            Assert.Equal(CommandKind.Restart, command.Kind);
            Assert.Null(command.TargetId);
            Assert.Equal(FlowSource.Keyboard, command.Source);

            var line = Assert.Single(KeyLines(journal));
            Assert.Equal("R", line.Details);
            journal.Dispose();
        }

        [Fact]
        public void False_WritesKeyLines_SubmitsNothing()
        {
            var (source, commands, marshaled, journal) = Setup(defer: false);

            source.PlayPause(false);
            source.Restart(false);

            Assert.Empty(commands); // при false в раковину ничего не уходит
            Assert.Empty(marshaled);

            var lines = KeyLines(journal); // строки ввода при false пишутся
            Assert.Equal(2, lines.Length);
            Assert.Equal("Space", lines[0].Details);
            Assert.Equal("R", lines[1].Details);
            journal.Dispose();
        }

        [Fact]
        public void Submit_MarshalerCalledOncePerCommand_SinkWaitsForMarshaler()
        {
            var (source, commands, marshaled, journal) = Setup(defer: true);

            source.PlayPause(true);
            source.Restart(true);

            Assert.Equal(2, marshaled.Count); // ровно один вызов маршалера на команду
            Assert.Empty(commands); // раковина не звана до исполнения маршалером

            foreach (var action in marshaled)
            {
                action();
            }

            Assert.Equal(2, commands.Count);
            Assert.Equal(CommandKind.Press, commands[0].Kind);
            Assert.Equal(Targets.PlayPause, commands[0].TargetId);
            Assert.Equal(FlowSource.Keyboard, commands[0].Source);
            Assert.Equal(CommandKind.Restart, commands[1].Kind);
            Assert.Null(commands[1].TargetId);
            Assert.Equal(FlowSource.Keyboard, commands[1].Source);

            var lines = KeyLines(journal); // строку «key» пишет переходник, до маршалера
            Assert.Equal(2, lines.Length);
            Assert.Equal("Space", lines[0].Details);
            Assert.Equal("R", lines[1].Details);
            journal.Dispose();
        }
    }
}
