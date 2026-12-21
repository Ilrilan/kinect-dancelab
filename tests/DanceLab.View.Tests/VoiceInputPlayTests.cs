// T111f3b2: безоконная проверка голосовых команд ступени Play (specs/player/trial-play-states.md,
// «Контракт» → «Изменения существующего API», пункт VoiceInput): на ступени Play «продолжить»,
// «сначала», «старт», «к трекам» и «дальше» подают в раковину одноимённые команды с источником
// Voice, «ракурс N» — Press с целью Camera:cNN, «два/один ракурс» — Press с целью
// PauseViewsCount:2/1, прежний маршрут окна при них не зовётся. Вне ступени Play те же команды
// уходят прежнему маршруту окна, в раковину ничего не идёт; «назад» и на ступени Play уходит
// прежнему маршруту; в отладочном оформлении ни команд, ни маршрута, строка ввода есть.
// Контроллер голоса не нужен: команды подаются прямым вызовом Command (конструктор принимает
// VoiceController?). Журнал — SessionJournal.Start во временном каталоге. Окно не создаётся
// (WPF-элементов нет).

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DanceLab.Core.Flow;
using DanceLab.Voice;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Голосовые команды ступени Play (T111f3b2), без окна и без контроллера.</summary>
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

        /// <summary>Раковина-сборщик, маршрут-записыватель, проверка ступени Play — аргумент
        /// onPlay; журнал во временном каталоге, контроллер голоса null — проверки зовут
        /// Command напрямую.</summary>
        private (VoiceInput Source, List<FlowCommand> Commands, List<VoiceCommand> Routed, SessionJournal Journal) Setup(
            UiMode mode, bool onPlay)
        {
            var commands = new List<FlowCommand>();
            var routed = new List<VoiceCommand>();
            var journal = SessionJournal.Start(root, string.Empty)!;
            var input = new UserInput(
                commands.Add,
                action => action(), // маршалер «исполнить сразу»: источник и раковина в одном потоке
                new InputOptions { Mode = mode });
            var source = new VoiceInput(null, input, journal, routed.Add, () => onPlay);
            return (source, commands, routed, journal);
        }

        /// <summary>(а) На ступени Play «продолжить», «сначала», «старт», «к трекам» и
        /// «дальше» подают одноимённые команды с источником Voice; маршрут не зван.</summary>
        [Fact]
        public void PlayStage_PauseAndFinalCommands_GoToSinkWithVoiceSource()
        {
            var (source, commands, routed, journal) = Setup(UiMode.Game, onPlay: true);
            var expected = new List<(VoiceCommand Command, CommandKind Kind, string? Target)>
            {
                (new VoiceCommand("продолжить", 1.0, 0.0, VoiceAction.Resume, null, null), CommandKind.Resume, null),
                (new VoiceCommand("сначала", 1.0, 0.0, VoiceAction.Restart, null, null), CommandKind.Restart, null),
                (new VoiceCommand("старт", 1.0, 0.0, VoiceAction.Start, null, null), CommandKind.Start, null),
                (new VoiceCommand("к трекам", 1.0, 0.0, VoiceAction.ToTracks, null, null), CommandKind.ToTracks, null),
                (new VoiceCommand("дальше", 1.0, 0.0, VoiceAction.PageNext, null, null), CommandKind.PageNext, null),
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

            Assert.Empty(routed); // команды ступени Play прежний маршрут не трогают
            journal.Dispose();
        }

        /// <summary>(б) «Ракурс 3» — Press с целью Camera:c03, «два ракурса» — Press
        /// PauseViewsCount:2, «один ракурс» — Press PauseViewsCount:1; источник Voice.</summary>
        [Fact]
        public void PlayStage_AngleAndViewsCounts_GoToPressWithTarget()
        {
            var (source, commands, routed, journal) = Setup(UiMode.Game, onPlay: true);

            source.Command(new VoiceCommand("ракурс 3", 1.0, 0.0, VoiceAction.ViewAngle, null, 3));
            source.Command(new VoiceCommand("два ракурса", 1.0, 0.0, VoiceAction.ViewsTwo, null, null));
            source.Command(new VoiceCommand("один ракурс", 1.0, 0.0, VoiceAction.ViewsOne, null, null));

            Assert.Equal(
                new[] { Targets.Camera("c03"), Targets.PauseViewsCount(2), Targets.PauseViewsCount(1) },
                commands.Select(c => c.TargetId).ToArray());
            Assert.All(commands, c => Assert.Equal(CommandKind.Press, c.Kind));
            Assert.All(commands, c => Assert.Equal(FlowSource.Voice, c.Source));
            Assert.Empty(routed);
            journal.Dispose();
        }

        /// <summary>(в) Вне ступени Play те же команды уходят прежнему маршруту,
        /// в раковину ничего не идёт.</summary>
        [Fact]
        public void OutsidePlayStage_SameCommands_Routed_SinkEmpty()
        {
            var (source, commands, routed, journal) = Setup(UiMode.Game, onPlay: false);

            source.Command(new VoiceCommand("продолжить", 1.0, 0.0, VoiceAction.Resume, null, null));
            source.Command(new VoiceCommand("сначала", 1.0, 0.0, VoiceAction.Restart, null, null));
            source.Command(new VoiceCommand("старт", 1.0, 0.0, VoiceAction.Start, null, null));
            source.Command(new VoiceCommand("к трекам", 1.0, 0.0, VoiceAction.ToTracks, null, null));
            source.Command(new VoiceCommand("дальше", 1.0, 0.0, VoiceAction.PageNext, null, null));
            source.Command(new VoiceCommand("ракурс 3", 1.0, 0.0, VoiceAction.ViewAngle, null, 3));
            source.Command(new VoiceCommand("два ракурса", 1.0, 0.0, VoiceAction.ViewsTwo, null, null));
            source.Command(new VoiceCommand("один ракурс", 1.0, 0.0, VoiceAction.ViewsOne, null, null));

            Assert.Empty(commands); // вне ступени Play раковина пуста (T111f3b2)
            Assert.Equal(
                new VoiceAction[] { VoiceAction.Resume, VoiceAction.Restart, VoiceAction.Start, VoiceAction.ToTracks, VoiceAction.PageNext, VoiceAction.ViewAngle, VoiceAction.ViewsTwo, VoiceAction.ViewsOne },
                routed.Select(c => c.Action).ToArray());
            journal.Dispose();
        }

        /// <summary>(г) «Назад» и на ступени Play уходит прежнему маршруту (до решения
        /// владельца, заметка под T111f2b2); в раковину ничего не идёт.</summary>
        [Fact]
        public void PlayStage_Back_Routed()
        {
            var (source, commands, routed, journal) = Setup(UiMode.Game, onPlay: true);

            source.Command(new VoiceCommand("назад", 1.0, 0.0, VoiceAction.Back, null, null));

            Assert.Empty(commands);
            Assert.Single(routed);
            Assert.Equal(VoiceAction.Back, routed[0].Action);
            journal.Dispose();
        }

        /// <summary>(д) В отладочном оформлении команд нет (К3): ни раковины, ни маршрута,
        /// строка ввода есть.</summary>
        [Fact]
        public void DebugMode_NoCommands_NoRouter_InputLineWritten()
        {
            var (source, commands, routed, journal) = Setup(UiMode.Debug, onPlay: true);

            source.Command(new VoiceCommand("продолжить", 1.0, 0.0, VoiceAction.Resume, null, null));

            Assert.Empty(commands);
            Assert.Empty(routed);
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
