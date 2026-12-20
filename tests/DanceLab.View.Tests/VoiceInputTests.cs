// T111f2b3: безоконная проверка источника голоса (specs/player/trial-architecture.md,
// Contract «Переходники: один вход команд», правило про VoiceInput): голосовое «да» (Yes)
// подаёт в раковину Confirm с источником Voice, маршрут-записыватель не зовётся; «нет»,
// «назад» и «старт» — прежнему маршруту окна (записыватель получает ту же команду), раковина
// пуста; в отладочном оформлении ни раковины, ни маршрута, строка ввода есть. Строку ввода
// «voice» с текстом фразы и действием пишет источник (принцип 3), тот же текст, что писало
// окно. Контроллер голоса не нужен: команды подаются прямым вызовом Command (конструктор
// принимает VoiceController? — подписка ставится только на реальный контроллер). Журнал —
// SessionJournal.Start во временном каталоге. Окно не создаётся (StaRunner не нужен:
// WPF-элементов нет).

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
    /// <summary>Источник голоса, без окна и без контроллера: команды и строки ввода.</summary>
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

        /// <summary>Раковина-сборщик, маршрут-записыватель, журнал во временном каталоге;
        /// контроллер голоса null — подписка необязательна, проверки зовут Command напрямую.</summary>
        private (VoiceInput Source, List<FlowCommand> Commands, List<VoiceCommand> Routed, SessionJournal Journal) Setup(
            UiMode mode)
        {
            var commands = new List<FlowCommand>();
            var routed = new List<VoiceCommand>();
            var journal = SessionJournal.Start(root, string.Empty)!;
            var input = new UserInput(
                commands.Add,
                action => action(), // маршалер «исполнить сразу»: источник и раковина в одном потоке
                new InputOptions { Mode = mode });
            var source = new VoiceInput(null, input, journal, routed.Add);
            return (source, commands, routed, journal);
        }

        /// <summary>(а) Yes в игровом оформлении: в раковине одна команда Confirm с источником
        /// Voice, маршрут не зван, в журнале строка ввода voice с текстом фразы и действием.</summary>
        [Fact]
        public void Yes_GameMode_ConfirmVoiceToSink_RouterNotCalled_InputLineWritten()
        {
            var (source, commands, routed, journal) = Setup(UiMode.Game);
            var command = new VoiceCommand("да", 0.9, 0.0, VoiceAction.Yes, null, null);

            source.Command(command);

            var forwarded = Assert.Single(commands);
            Assert.Equal(CommandKind.Confirm, forwarded.Kind);
            Assert.Null(forwarded.TargetId);
            Assert.Equal(FlowSource.Voice, forwarded.Source);
            Assert.Empty(routed); // «да» в прежний маршрут не идёт
            var line = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "voice"));
            Assert.Equal("«да»: Yes", line.Details);
            journal.Dispose();
        }

        /// <summary>(б) No, Back и Start: маршрут зван с той же командой, раковина пуста.</summary>
        [Fact]
        public void NoBackStart_GameMode_RouterCalledWithSameCommand_SinkEmpty()
        {
            var (source, commands, routed, journal) = Setup(UiMode.Game);

            source.Command(new VoiceCommand("нет", 0.9, 0.0, VoiceAction.No, null, null));
            source.Command(new VoiceCommand("назад", 0.9, 0.0, VoiceAction.Back, null, null));
            source.Command(new VoiceCommand("старт", 0.9, 0.0, VoiceAction.Start, null, null));

            Assert.Empty(commands);
            Assert.Equal(new[] { VoiceAction.No, VoiceAction.Back, VoiceAction.Start },
                routed.Select(c => c.Action).ToArray());
            journal.Dispose();
        }

        /// <summary>(в) Отладочное оформление: ни раковины, ни маршрута, строка ввода есть.</summary>
        [Fact]
        public void DebugMode_NoCommands_NoRouter_InputLineWritten()
        {
            var (source, commands, routed, journal) = Setup(UiMode.Debug);

            source.Command(new VoiceCommand("да", 0.9, 0.0, VoiceAction.Yes, null, null));

            Assert.Empty(commands); // в отладочном оформлении источники команд не подают (К3)
            Assert.Empty(routed);
            Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "voice"));
            journal.Dispose();
        }
    }
}
