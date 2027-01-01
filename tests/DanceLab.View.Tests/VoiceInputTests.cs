// T111f11b (specs/player/commands-change.md, «Переходники», S1 и S2): безоконная проверка
// источника голоса: каждая фраза переводится одной таблицей соответствия Translate в одну
// команду с источником Voice, состояние окна источник не читает; команда, не подходящая
// к экрану, ничего не делает (куда идти — решает таблица переходов). «Да» подаёт Confirm
// с источником Voice, «нет» — Cancel (S155, T155); фраза без аргумента перевода не имеет.
// В отладочном оформлении команд нет (К3), строка ввода есть. Строку ввода «voice» с текстом
// фразы и действием пишет источник (принцип 3), тот же текст, что писало окно. Контроллер
// голоса не нужен: команды подаются прямым вызовом Command (конструктор принимает
// VoiceController? — подписка ставится только на реальный контроллер). Журнал —
// SessionJournal.Start во временном каталоге. Окно не создаётся (StaRunner не нужен:
// WPF-элементов нет).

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
    /// <summary>Источник голоса, без окна и без контроллера: таблица соответствия, команды и строки ввода.</summary>
    public class VoiceInputTests : IDisposable
    {
        private readonly string root;

        public VoiceInputTests()
        {
            root = Path.Combine(Path.GetTempPath(), "voice-input-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Раковина-сборщик и журнал во временном каталоге; контроллер голоса null —
        /// подписка необязательна, проверки зовут Command напрямую. Источник строится
        /// тремя аргументами: прежнего маршрута окна и проверок ступени больше нет (T111f11b).</summary>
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

        /// <summary>(а) Yes в игровом оформлении: в раковине одна команда Confirm с источником
        /// Voice, в журнале строка ввода voice с текстом фразы и действием.</summary>
        [Fact]
        public void Yes_GameMode_ConfirmVoiceToSink_InputLineWritten()
        {
            var (source, commands, journal) = Setup(UiMode.Game);
            var command = new VoiceCommand("да", 0.9, 0.0, VoiceAction.Yes, null, null);

            source.Command(command);

            var forwarded = Assert.Single(commands);
            Assert.Equal(CommandKind.Confirm, forwarded.Kind);
            Assert.Null(forwarded.TargetId);
            Assert.Equal(FlowSource.Voice, forwarded.Source);
            var line = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "voice"));
            Assert.Equal("«да»: Yes", line.Details);
            journal.Dispose();
        }

        /// <summary>(б) No даёт Cancel с источником Voice, Back — Back, Start — вид Start
        /// с пустой целью: путь решает таблица переходов, вид команды один на всех экранах.</summary>
        [Fact]
        public void NoBackStart_GameMode_SameKindsWithVoiceSource()
        {
            var (source, commands, journal) = Setup(UiMode.Game);

            source.Command(new VoiceCommand("нет", 0.9, 0.0, VoiceAction.No, null, null));
            source.Command(new VoiceCommand("назад", 0.9, 0.0, VoiceAction.Back, null, null));
            source.Command(new VoiceCommand("старт", 0.9, 0.0, VoiceAction.Start, null, null));

            Assert.Equal(3, commands.Count);
            Assert.Equal(CommandKind.Cancel, commands[0].Kind);
            Assert.Equal(FlowSource.Voice, commands[0].Source); // «нет» — тот же Cancel, что покачивание (S155, T155)
            Assert.Equal(CommandKind.Back, commands[1].Kind);
            Assert.Equal(FlowSource.Voice, commands[1].Source);
            Assert.Equal(CommandKind.Start, commands[2].Kind);
            Assert.Null(commands[2].TargetId); // «старт» — вид Start с пустой целью (T111f11b)
            Assert.Equal(FlowSource.Voice, commands[2].Source);
            journal.Dispose();
        }

        /// <summary>(в) Таблица соответствия (T111f11b): для каждого действия спеки Translate
        /// даёт команду вида и цель по таблице; источник у всех Voice.</summary>
        [Fact]
        public void Translate_TableOfSpec_GivesKindAndTarget()
        {
            var expected = new List<(VoiceCommand Command, CommandKind Kind, string? Target)>
            {
                (new VoiceCommand("стиль вальс", 1.0, 0.0, VoiceAction.Style, "waltz", null), CommandKind.Press, Targets.RecordGenre("waltz")),
                (new VoiceCommand("все", 1.0, 0.0, VoiceAction.FilterBasic, null, null), CommandKind.Press, Targets.RecordClassBasic),
                (new VoiceCommand("базовые", 1.0, 0.0, VoiceAction.FilterAdvanced, null, null), CommandKind.Press, Targets.RecordClassAdvanced),
                (new VoiceCommand("полные", 1.0, 0.0, VoiceAction.FilterFull, null, null), CommandKind.Press, Targets.RecordClassFull),
                (new VoiceCommand("связка 3", 1.0, 0.0, VoiceAction.OpenType, null, 3), CommandKind.Press, Targets.RecordOpenType(3)),
                (new VoiceCommand("выбрать профиль", 1.0, 0.0, VoiceAction.Profile, null, null), CommandKind.Press, Targets.ProfileOpen),
                (new VoiceCommand("медленнее", 1.0, 0.0, VoiceAction.SpeedDown, null, null), CommandKind.Press, Targets.SpeedDown),
                (new VoiceCommand("быстрее", 1.0, 0.0, VoiceAction.SpeedUp, null, null), CommandKind.Press, Targets.SpeedUp),
                (new VoiceCommand("обычная скорость", 1.0, 0.0, VoiceAction.SpeedNormal, null, null), CommandKind.Press, Targets.SpeedNormal),
                (new VoiceCommand("ракурс 3", 1.0, 0.0, VoiceAction.ViewAngle, null, 3), CommandKind.Press, Targets.Camera("c03")),
                (new VoiceCommand("два ракурса", 1.0, 0.0, VoiceAction.ViewsTwo, null, null), CommandKind.Press, Targets.PauseViewsCount(2)),
                (new VoiceCommand("один ракурс", 1.0, 0.0, VoiceAction.ViewsOne, null, null), CommandKind.Press, Targets.PauseViewsCount(1)),
                (new VoiceCommand("продолжить", 1.0, 0.0, VoiceAction.Resume, null, null), CommandKind.Resume, null),
                (new VoiceCommand("сначала", 1.0, 0.0, VoiceAction.Restart, null, null), CommandKind.Restart, null),
                (new VoiceCommand("к трекам", 1.0, 0.0, VoiceAction.ToTracks, null, null), CommandKind.ToTracks, null),
                (new VoiceCommand("дальше", 1.0, 0.0, VoiceAction.PageNext, null, null), CommandKind.PageNext, null),
                (new VoiceCommand("назад по страницам", 1.0, 0.0, VoiceAction.PagePrev, null, null), CommandKind.PagePrev, null),
            };

            foreach (var (command, kind, target) in expected)
            {
                var flowCommand = VoiceInput.Translate(command);
                Assert.True(flowCommand.HasValue, "перевод есть: " + command.Action);
                Assert.Equal(kind, flowCommand.Value.Kind);
                Assert.Equal(target, flowCommand.Value.TargetId);
                Assert.Equal(FlowSource.Voice, flowCommand.Value.Source); // источник у всех команд Voice
            }
        }

        /// <summary>(г) Без аргумента перевода нет (null): Style без кода (null и пустая
        /// строка), OpenType без номера, ViewAngle без номера, None.</summary>
        [Fact]
        public void Translate_WithoutArgument_NoTranslation()
        {
            Assert.False(VoiceInput.Translate(new VoiceCommand("стиль", 1.0, 0.0, VoiceAction.Style, null, null)).HasValue);
            Assert.False(VoiceInput.Translate(new VoiceCommand("стиль", 1.0, 0.0, VoiceAction.Style, string.Empty, null)).HasValue);
            Assert.False(VoiceInput.Translate(new VoiceCommand("связка", 1.0, 0.0, VoiceAction.OpenType, null, null)).HasValue);
            Assert.False(VoiceInput.Translate(new VoiceCommand("ракурс", 1.0, 0.0, VoiceAction.ViewAngle, null, null)).HasValue);
            Assert.False(VoiceInput.Translate(new VoiceCommand("непонятно", 1.0, 0.0, VoiceAction.None, null, null)).HasValue);
        }

        /// <summary>T112s-b4: таблица обработчиков полная. Для каждого значения VoiceAction
        /// из перечисления в VoiceInput.Handlers есть запись; исключения перечислены явно:
        /// None это заглушка «команда не задана», перевода нет (T111f11b).</summary>
        [Fact]
        public void Translate_EveryVoiceAction_HasHandlerExceptListedDefaults()
        {
            var withoutHandler = new[] { VoiceAction.None };
            foreach (VoiceAction action in Enum.GetValues(typeof(VoiceAction)))
            {
                var hasHandler = VoiceInput.Handlers.ContainsKey(action);
                Assert.Equal(!withoutHandler.Contains(action), hasHandler);
            }
        }

        /// <summary>(д) Отладочное оформление: ни одной команды (К3), строка ввода есть.</summary>
        [Fact]
        public void DebugMode_NoCommands_InputLineWritten()
        {
            var (source, commands, journal) = Setup(UiMode.Debug);

            source.Command(new VoiceCommand("да", 0.9, 0.0, VoiceAction.Yes, null, null));

            Assert.Empty(commands); // в отладочном оформлении источники команд не подают (К3)
            Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "voice"));
            journal.Dispose();
        }

        /// <summary>(е) Command подаёт в раковину ровно то, что вернул Translate:
        /// для Back и SpeedDown вид, цель и источник совпадают.</summary>
        [Fact]
        public void Command_SubmitsExactlyTranslateResult()
        {
            var (source, commands, journal) = Setup(UiMode.Game);

            source.Command(new VoiceCommand("назад", 1.0, 0.0, VoiceAction.Back, null, null));
            source.Command(new VoiceCommand("медленнее", 1.0, 0.0, VoiceAction.SpeedDown, null, null));

            Assert.Equal(2, commands.Count);
            Assert.Equal(VoiceInput.Translate(new VoiceCommand("назад", 1.0, 0.0, VoiceAction.Back, null, null))!.Value, commands[0]);
            Assert.Equal(VoiceInput.Translate(new VoiceCommand("медленнее", 1.0, 0.0, VoiceAction.SpeedDown, null, null))!.Value, commands[1]);
            journal.Dispose();
        }
    }
}
