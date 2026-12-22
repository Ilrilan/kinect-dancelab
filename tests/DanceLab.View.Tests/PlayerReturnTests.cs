// T131b2+T111f3c1b: безоконная проверка программного перехода (specs/player/trial-debug-journal.md,
// строка flow, NoteProgram; specs/player/trial-scene-players.md, «Возврат в начало»):
// строка «<откуда>.Name → <куда>.Name; Program; <причина>» через Note("flow", …), без
// окончания «окно осталось»; таблицу не спрашивает, а переход пишет в автомат тем же
// Jump (T111f3c1b); журнала нет (null) — исключений нет. ReturnToStart без окна не зовётся
// (окно) — его видимое поведение покрывает шаг --regress pregame (PreGameRegression.cs, T131b2).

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
    /// <summary>Возврат в начало, без окна: NoteProgram координатора (журнал — SessionJournal.Start
    /// во временном каталоге, как в FlowCoordinatorTests). Окно не создаётся.</summary>
    public class PlayerReturnTests : IDisposable
    {
        private readonly string root;

        public PlayerReturnTests()
        {
            root = Path.Combine(Path.GetTempPath(), "player-return-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Программный переход из игры в начало: точный текст строки, машина пишет
        /// переход тем же Jump (T111f3c1b).</summary>
        [Fact]
        public void NoteProgram_WritesProgramFlowLine_MachineFollows()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.Play(string.Empty));
            var actions = new FlowActions();
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => machine.State);

            coordinator.NoteProgram(FlowState.Play(string.Empty), FlowState.PreGame(PreGameScreen.Login),
                "новичок в центре, человек 401");

            var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
            Assert.Equal("Play → PreGame.Login; Program; новичок в центре, человек 401", flow.Details);
            Assert.DoesNotContain("окно осталось", flow.Details, StringComparison.Ordinal);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Login), machine.State); // переход записан автомату
            journal.Dispose();
        }

        /// <summary>Переход между экранами до игры: «<откуда>.Name → <куда>.Name; Program; <причина>».</summary>
        [Fact]
        public void NoteProgram_BetweenPreGameScreens_ExactLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Styles));
            var actions = new FlowActions();
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => machine.State);

            coordinator.NoteProgram(FlowState.PreGame(PreGameScreen.Styles), FlowState.PreGame(PreGameScreen.Login),
                "новичок в центре, человек 402");

            var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
            Assert.Equal("PreGame.Styles → PreGame.Login; Program; новичок в центре, человек 402", flow.Details);
            journal.Dispose();
        }

        /// <summary>Журнала нет (null): исключений нет, переход в автомат пишется и без журнала.</summary>
        [Fact]
        public void NoteProgram_NullJournal_NoExceptions()
        {
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Styles));
            var actions = new FlowActions();
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), null, () => machine.State);

            coordinator.NoteProgram(FlowState.PreGame(PreGameScreen.Styles), FlowState.PreGame(PreGameScreen.Login),
                "новичок в центре, человек 401");

            Assert.Equal(FlowState.PreGame(PreGameScreen.Login), machine.State);
        }
    }
}
