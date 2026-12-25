// T111f2b3 + T155: безоконная проверка источника голоса (specs/player/trial-architecture.md,
// Contract «Переходники: один вход команд», правило про VoiceInput; specs/player/
// trial-gesture-menu-confirmation.md, S155): голосовое «да» (Yes) подаёт в раковину Confirm
// с источником Voice, голосовое «нет» (No) — Cancel с источником Voice (S155, T155),
// маршрут-записыватель при них не зовётся; «назад» и «старт» вне карточки записи —
// прежнему маршруту окна (записыватель получает ту же команду), раковина пуста;
// «старт» на карточке записи — Press цели Record:Start с источником Voice в раковину
// (T111f4k3b); в отладочном оформлении ни раковины, ни маршрута, строка ввода есть.
// Строку ввода «voice» с текстом фразы
// и действием пишет источник (принцип 3), тот же текст, что писало окно. Контроллер голоса
// не нужен: команды подаются прямым вызовом Command (конструктор принимает VoiceController? —
// подписка ставится только на реальный контроллер). Журнал — SessionJournal.Start во
// временном каталоге. Окно не создаётся (StaRunner не нужен: WPF-элементов нет).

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
            return Setup(mode, () => false); // вне карточки записи: «старт» идёт прежнему маршруту окна (T111f4k3b)
        }

        /// <summary>Тот же стенд с проверкой окна «карточка записи» (T111f4k3b): факт решает
        /// делегатом, на карточке ли источник.</summary>
        private (VoiceInput Source, List<FlowCommand> Commands, List<VoiceCommand> Routed, SessionJournal Journal) Setup(
            UiMode mode, Func<bool> onRecordCard)
        {
            var commands = new List<FlowCommand>();
            var routed = new List<VoiceCommand>();
            var journal = SessionJournal.Start(root, string.Empty)!;
            var input = new UserInput(
                commands.Add,
                action => action(), // маршалер «исполнить сразу»: источник и раковина в одном потоке
                new InputOptions { Mode = mode });
            var source = new VoiceInput(null, input, journal, routed.Add, () => false, onRecordCard); // вне ступени Play (T111f3b2): прежний маршрут; карточку записи решает делегат (T111f4k3b)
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

        /// <summary>(б) No и Back, Start: «нет» — Cancel(Voice) в раковину, маршрут не зван
        /// (S155, T155); «назад» и «старт» — прежнему маршруту с той же командой.</summary>
        [Fact]
        public void NoBackStart_GameMode_NoGoesCancelVoice_BackAndStartRouted()
        {
            var (source, commands, routed, journal) = Setup(UiMode.Game);

            source.Command(new VoiceCommand("нет", 0.9, 0.0, VoiceAction.No, null, null));

            var cancelled = Assert.Single(commands);
            Assert.Equal(CommandKind.Cancel, cancelled.Kind);
            Assert.Null(cancelled.TargetId);
            Assert.Equal(FlowSource.Voice, cancelled.Source); // «нет» — тот же Cancel, что покачивание (S155, T155)
            Assert.Empty(routed); // «нет» в прежний маршрут больше не идёт

            source.Command(new VoiceCommand("назад", 0.9, 0.0, VoiceAction.Back, null, null));
            source.Command(new VoiceCommand("старт", 0.9, 0.0, VoiceAction.Start, null, null));

            Assert.Single(commands); // «назад» и «старт» раковину не трогают: в ней только Cancel от «нет»
            Assert.Equal(new[] { VoiceAction.Back, VoiceAction.Start },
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

        /// <summary>(г) T111f4k3b: «старт» на карточке записи — команда Press цели
        /// Record:Start с источником Voice в единый вход (решает таблица), маршрут
        /// не зван, в журнале строка ввода voice с текстом фразы.</summary>
        [Fact]
        public void Start_OnRecordCard_PressRecordStartVoiceToSink_RouterNotCalled()
        {
            var (source, commands, routed, journal) = Setup(UiMode.Game, () => true);

            source.Command(new VoiceCommand("старт", 0.9, 0.0, VoiceAction.Start, null, null));

            var pressed = Assert.Single(commands);
            Assert.Equal(CommandKind.Press, pressed.Kind);
            Assert.Equal(Targets.RecordStart, pressed.TargetId);
            Assert.Equal(FlowSource.Voice, pressed.Source);
            Assert.Empty(routed); // фразу решает таблица: прежний маршрут окна не зовётся
            Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "input" && l.What == "voice"));
            journal.Dispose();
        }

        /// <summary>(д) T111f4k3b: «старт» вне карточки записи (другой экран до игры) —
        /// прежний маршрут окна, раковина пуста.</summary>
        [Fact]
        public void Start_OnOtherPreGameScreen_RoutedToWindow_SinkEmpty()
        {
            var (source, commands, routed, journal) = Setup(UiMode.Game, () => false);

            source.Command(new VoiceCommand("старт", 0.9, 0.0, VoiceAction.Start, null, null));

            Assert.Empty(commands);
            Assert.Equal(new[] { VoiceAction.Start }, routed.Select(c => c.Action).ToArray());
            journal.Dispose();
        }

        /// <summary>(е) T111f4k3b: не «старт» на карточке записи («назад») — прежний
        /// маршрут окна: карточка записи переводит только «старт».</summary>
        [Fact]
        public void Back_OnRecordCard_RoutedToWindow_SinkEmpty()
        {
            var (source, commands, routed, journal) = Setup(UiMode.Game, () => true);

            source.Command(new VoiceCommand("назад", 0.9, 0.0, VoiceAction.Back, null, null));

            Assert.Empty(commands);
            Assert.Equal(new[] { VoiceAction.Back }, routed.Select(c => c.Action).ToArray());
            journal.Dispose();
        }
    }
}
