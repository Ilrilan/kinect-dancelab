// T111f11b (specs/player/commands-change.md, «Переходники», S2): безоконная проверка
// команд паузы и итогов источника голоса: «продолжить», «сначала», «старт», «к трекам»,
// «дальше» и «назад» подают в раковину одноимённые команды с источником Voice, «ракурс N» —
// Press с целью Camera:cNN, «два/один ракурс» — Press с целью PauseViewsCount:2/1. Источник
// ступень окна не читает: «старт» и листание подаются и вне ступени Play теми же видами —
// путь решает таблица переходов, команда, не подходящая к экрану, ничего не делает.
// В отладочном оформлении команд нет (К3), строка ввода есть. Контроллер голоса не нужен:
// команды подаются прямым вызовом Command (конструктор принимает VoiceController?).
// Журнал — SessionJournal.Start во временном каталоге. Окно не создаётся (WPF-элементов нет).

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DanceLab.Core.Flow;
using DanceLab.Voice;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Голосовые команды паузы и итогов (T111f3b2, T111f11b), без окна и без контроллера.</summary>
    public class VoiceInputPlayTests : IDisposable
    {
        private readonly string root;

        public VoiceInputPlayTests()
        {
            root = Path.Combine(Path.GetTempPath(), "voice-input-play-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Раковина-сборщик и журнал во временном каталоге; контроллер голоса null —
        /// проверки зовут Command напрямую. Источник строится тремя аргументами: ступень окна
        /// источнику больше не передаётся (T111f11b).</summary>
        private (VoiceInput Source, List<FlowCommand> Commands, SessionJournal Journal) Setup(UiMode mode)
        {
            var commands = new List<FlowCommand>();
            var journal = SessionJournal.Start(root, string.Empty)!;
            var input = new UserInput(
                commands.Add,
                action => action(), // маршалер «исполнить сразу»: источник и раковина в одном потоке
                new InputOptions { Mode = mode });
            var source = new VoiceInput(null, input, journal);
            return (source, commands, journal);
        }

        /// <summary>(а) Команды паузы и итогов идут в раковину с источником Voice теми же
        /// видами и целями, что раньше: «продолжить», «сначала», «старт», «к трекам»,
        /// «дальше» и «назад» экрана положений.</summary>
        [Fact]
        public void PauseAndFinalCommands_GoToSinkWithVoiceSource()
        {
            var (source, commands, journal) = Setup(UiMode.Game);
            var expected = new List<(VoiceCommand Command, CommandKind Kind, string? Target)>
            {
                (new VoiceCommand("продолжить", 1.0, 0.0, VoiceAction.Resume, null, null), CommandKind.Resume, null),
                (new VoiceCommand("сначала", 1.0, 0.0, VoiceAction.Restart, null, null), CommandKind.Restart, null),
                (new VoiceCommand("старт", 1.0, 0.0, VoiceAction.Start, null, null), CommandKind.Start, null),
                (new VoiceCommand("к трекам", 1.0, 0.0, VoiceAction.ToTracks, null, null), CommandKind.ToTracks, null),
                (new VoiceCommand("дальше", 1.0, 0.0, VoiceAction.PageNext, null, null), CommandKind.PageNext, null),
                (new VoiceCommand("назад по страницам", 1.0, 0.0, VoiceAction.PagePrev, null, null), CommandKind.PagePrev, null),
            };

            foreach (var (command, _, _) in expected)
            {
                source.Command(command);
            }

            Assert.Equal(expected.Count, commands.Count);
            for (var i = 0; i < expected.Count; i++)
            {
                Assert.Equal(expected[i].Kind, commands[i].Kind);
                Assert.Equal(expected[i].Target, commands[i].TargetId);
                Assert.Equal(FlowSource.Voice, commands[i].Source);
            }

            journal.Dispose();
        }

        /// <summary>(б) «Ракурс 3» — Press с целью Camera:c03, «два ракурса» — Press
        /// PauseViewsCount:2, «один ракурс» — Press PauseViewsCount:1; источник Voice.</summary>
        [Fact]
        public void AngleAndViewsCounts_GoToPressWithTarget()
        {
            var (source, commands, journal) = Setup(UiMode.Game);

            source.Command(new VoiceCommand("ракурс 3", 1.0, 0.0, VoiceAction.ViewAngle, null, 3));
            source.Command(new VoiceCommand("два ракурса", 1.0, 0.0, VoiceAction.ViewsTwo, null, null));
            source.Command(new VoiceCommand("один ракурс", 1.0, 0.0, VoiceAction.ViewsOne, null, null));

            Assert.Equal(
                new[] { Targets.Camera("c03"), Targets.PauseViewsCount(2), Targets.PauseViewsCount(1) },
                commands.Select(c => c.TargetId).ToArray());
            Assert.All(commands, c => Assert.Equal(CommandKind.Press, c.Kind));
            Assert.All(commands, c => Assert.Equal(FlowSource.Voice, c.Source));
            journal.Dispose();
        }

        /// <summary>(в) Ступень окна источником не читается (T111f11b): «старт» и листание
        /// подаются и вне ступени Play видами Start и PageNext/PagePrev — путь решает
        /// таблица переходов.</summary>
        [Fact]
        public void OutsidePlayStage_StartAndPaging_SubmittedWithSameKinds()
        {
            var (source, commands, journal) = Setup(UiMode.Game);

            source.Command(new VoiceCommand("старт", 1.0, 0.0, VoiceAction.Start, null, null));
            source.Command(new VoiceCommand("дальше", 1.0, 0.0, VoiceAction.PageNext, null, null));
            source.Command(new VoiceCommand("назад по страницам", 1.0, 0.0, VoiceAction.PagePrev, null, null));

            Assert.Equal(
                new[] { CommandKind.Start, CommandKind.PageNext, CommandKind.PagePrev },
                commands.Select(c => c.Kind).ToArray());
            Assert.All(commands, c => Assert.Null(c.TargetId));
            Assert.All(commands, c => Assert.Equal(FlowSource.Voice, c.Source));
            journal.Dispose();
        }

        /// <summary>(г) Отладочное оформление: команд нет (К3), строка ввода есть.</summary>
        [Fact]
        public void DebugMode_NoCommands_InputLineWritten()
        {
            var (source, commands, journal) = Setup(UiMode.Debug);

            source.Command(new VoiceCommand("продолжить", 1.0, 0.0, VoiceAction.Resume, null, null));

            Assert.Empty(commands);
            var lines = ReadAll(journal.Path).Select(JournalLine.Parse).ToArray();
            Assert.Single(lines.Where(l => l.Kind == "input" && l.What == "voice"));
            journal.Dispose();
        }

        /// <summary>Чтение строк журнала при открытом писателе: FileShare.ReadWrite (как в VoiceInputTests).</summary>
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
    }
}
