// T111f3c1b: безоконная проверка правила границы ступени Play (specs/player/trial-play-states.md,
// этап T111f3c1, часть 2): автомат или линза вне ступени Play — автомат следует за окном
// (вход на ступень, выход из неё, экраны до игры); оба на ступени Play — записи нет (сверка
// шага с полями окна снята с задачей C2 изменения автомата), переход NoteProgram — в PlayerReturnTests.
// Журнал — SessionJournal.Start во временном каталоге, как там. Окно не создаётся.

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
    /// <summary>Координатор: правило границы — вне ступени Play автомат следует за окном.</summary>
    public class FlowCoordinatorBoundaryTests : IDisposable
    {
        private readonly string root;

        public FlowCoordinatorBoundaryTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-coordinator-boundary-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Строки flow журнала (файл открыт писателем: FileShare.ReadWrite, как в FlowCoordinatorTests).</summary>
        private static string[] FlowLines(SessionJournal journal)
        {
            using var stream = new FileStream(journal.Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream, new UTF8Encoding(false));
            var lines = new List<string>();
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                var parsed = JournalLine.Parse(line);
                if (parsed.Kind == "flow")
                {
                    lines.Add(parsed.Details);
                }
            }

            return lines.ToArray();
        }

        /// <summary>Таблица из одной строки: from | kind → to, действие.</summary>
        private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> Row(
            FlowState from, CommandKind kind, FlowState to, string action)
        {
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [from] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>> { [new FlowKey(kind, null)] = new[] { new FlowEdge(null, to, action) } },
            };
        }

        /// <summary>Вход на ступень (T111f3c1b): автомат вне Play, линза на Play.Playing —
        /// автомат следует за окном, команда входит по строке входа, окончания о флагах нет.</summary>
        [Fact]
        public void Handle_MachineOutside_LensOnPlay_MachineFollows()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var playing = FlowState.Play(PlaySteps.Playing);
            var paused = FlowState.Play(PlaySteps.Paused);
            var window = playing; // окно уже на ступени Play: флаги фичи записаны
            var machine = new FlowMachine(Row(playing, CommandKind.Cancel, paused, "EnterPause"), FlowState.PreGame(PreGameScreen.Login));
            var actions = new FlowActions();
            actions.Register("EnterPause", step => window = step.To); // окно пришло: сверка исхода сходится
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => window);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(paused, machine.State); // вошёл по линзе, строка найдена
            Assert.Equal("Play.Playing → Play.Paused; Cancel; Gesture", Assert.Single(FlowLines(journal)));
            journal.Dispose();
        }

        /// <summary>Выход из ступени (T111f3c1b): автомат на Play.Playing, линза вне Play —
        /// автомат следует за окном (PreGame.Menu), команда входит по строке экрана.</summary>
        [Fact]
        public void Handle_MachineOnPlay_LensOutside_MachineFollows()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            var login = FlowState.PreGame(PreGameScreen.Login);
            var window = menu; // окно уже вне ступени: программный переход написан
            var machine = new FlowMachine(Row(menu, CommandKind.Cancel, login, "ShowMenu"), FlowState.Play(PlaySteps.Playing));
            var actions = new FlowActions();
            actions.Register("ShowMenu", step => window = step.To);
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => window);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(login, machine.State); // следует за окном
            Assert.Equal("PreGame.Menu → PreGame.Login; Cancel; Gesture", Assert.Single(FlowLines(journal)));
            journal.Dispose();
        }

        /// <summary>Экраны до игры (T111f3c1b): автомат и линза оба вне Play и разные —
        /// автомат следует за окном, как до части 2.</summary>
        [Fact]
        public void Handle_BothOutsidePlay_MachineFollows()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            var login = FlowState.PreGame(PreGameScreen.Login);
            var window = menu;
            var machine = new FlowMachine(Row(menu, CommandKind.Cancel, login, "ShowMenu"), FlowState.PreGame(PreGameScreen.Login));
            var actions = new FlowActions();
            actions.Register("ShowMenu", step => window = step.To);
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => window);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(login, machine.State); // следует за окном
            Assert.Equal("PreGame.Menu → PreGame.Login; Cancel; Gesture", Assert.Single(FlowLines(journal)));
            journal.Dispose();
        }

        /// <summary>Догон шага (T111f4b): автомат и линза на ступени PreGame, экран тот же,
        /// шаг различается — первой идёт строка «шаг догнан» (Program), за ней строка команды,
        /// и прежнее состояние строки команды уже новый шаг.</summary>
        [Fact]
        public void Handle_BothPreGame_SameScreen_StepDiffers_CatchUpLineFirst()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var from = FlowState.PreGame(PreGameScreen.Login, "Counting");
            var to = FlowState.PreGame(PreGameScreen.Login, "Question");
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            var window = to; // окно уже на новом шаге: событие смены данных не подано
            var machine = new FlowMachine(Row(to, CommandKind.Cancel, menu, "ShowMenu"), from);
            var actions = new FlowActions();
            actions.Register("ShowMenu", step => window = step.To);
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => window);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(menu, machine.State); // вошёл по строке от нового шага
            var lines = FlowLines(journal);
            Assert.Equal(2, lines.Length);
            Assert.Equal("PreGame.Login.Counting → PreGame.Login.Question; Program; шаг догнан", lines[0]);
            Assert.Equal("PreGame.Login.Question → PreGame.Menu; Cancel; Gesture", lines[1]); // прежнее состояние уже новый шаг
            journal.Dispose();
        }

        /// <summary>Догона нет (T111f4b): экран различается, либо обе стороны на ступени Play —
        /// строки «шаг догнан» в журнале нет.</summary>
        [Fact]
        public void Handle_ScreenDiffers_OrBothOnPlay_NoCatchUpLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var login = FlowState.PreGame(PreGameScreen.Login, "Counting");
            var menu = FlowState.PreGame(PreGameScreen.Menu);

            // экран различается: автомат Login.Counting, линза Menu
            var window = menu;
            var machine = new FlowMachine(Row(menu, CommandKind.Cancel, FlowState.PreGame(PreGameScreen.Login), "ShowMenu"), login);
            var actions = new FlowActions();
            actions.Register("ShowMenu", step => window = step.To);
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => window);
            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));
            Assert.Equal(FlowState.PreGame(PreGameScreen.Login), machine.State);
            Assert.Single(FlowLines(journal)); // только строка команды

            // обе стороны на ступени Play (шаги различаются): правила догона нет
            var playing = FlowState.Play(PlaySteps.Playing);
            var paused = FlowState.Play(PlaySteps.Paused);
            window = paused;
            var machine2 = new FlowMachine(Row(playing, CommandKind.Cancel, paused, "EnterPause"), playing);
            var actions2 = new FlowActions();
            actions2.Register("EnterPause", step => window = step.To);
            var coordinator2 = new FlowCoordinator(machine2, actions2, new FlowGuards(), journal, () => window);
            coordinator2.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));
            Assert.Equal(paused, machine2.State);

            var lines = FlowLines(journal);
            Assert.Equal(2, lines.Length); // обе строки — строки команд
            Assert.DoesNotContain("шаг догнан", string.Join("\n", lines));
            journal.Dispose();
        }
    }
}
