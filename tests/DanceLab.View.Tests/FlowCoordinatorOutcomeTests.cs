// T111f3b0: безоконная проверка сверки фактического состояния окна с допустимыми исходами
// строки (specs/player/trial-play-states.md, «Таблица переходов ступени Play»; Contract
// «Переходники: один вход команд» в specs/player/trial-architecture.md): состояние окна
// равно To строки — окончания «окно осталось» нет; равно одному из AlsoTo — окончания нет;
// не равно ни To, ни AlsoTo — строка кончается «; окно осталось: <имя>»; у строки-моста
// (действие на Legacy) сверка не делается. Журнал — SessionJournal.Start во временном
// каталоге. Окно не создаётся. Факты перенесены из FlowCoordinatorTests (правило владельца
// о размерах файлов); помощники чтения журнала у каждого файла свои.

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
    /// <summary>Координатор, без окна: сверка фактического состояния окна с допустимыми исходами строки.</summary>
    public class FlowCoordinatorOutcomeTests : IDisposable
    {
        private readonly string root;

        public FlowCoordinatorOutcomeTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-coordinator-outcome-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Реестр условий строки Restart семейства B2: все три имени таблицы,
        /// значение — замыкание на локальные переменные двойника.</summary>
        private static FlowGuards RestartGuards(bool gateWanted, bool timerRunning)
        {
            var guards = new FlowGuards();
            guards.Register(PlayGuards.GateWanted, _ => gateWanted);
            guards.Register(PlayGuards.CountdownRunning, _ => timerRunning);
            guards.Register(PlayGuards.CountdownNotLastTick, _ => false);
            return guards;
        }

        /// <summary>(а, T111f3b0+B2) Сверка с допустимыми исходами: фактическое состояние окна
        /// равно To строки — окончания «окно осталось» нет. Строка Play.Playing | Restart —
        /// с B2 варианты с условиями: условия ложны, исполняется безусловный Restart,
        /// действие окно не трогает: шаг остаётся Playing.</summary>
        [Fact]
        public void Handle_WindowStateEqualsTo_NoWindowRemainedText()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.Play(PlaySteps.Playing));
            var windowState = FlowState.Play(PlaySteps.Playing);
            var actions = new FlowActions();
            actions.Register("Restart", _ => { }); // действие окно не трогает: шаг остаётся Playing
            var coordinator = new FlowCoordinator(machine, actions, RestartGuards(gateWanted: false, timerRunning: false), journal, () => windowState);

            coordinator.Handle(new FlowCommand(CommandKind.Restart, null, FlowSource.Gesture));

            Assert.Equal(FlowState.Play(PlaySteps.Playing), windowState);
            var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
            Assert.DoesNotContain("окно осталось", flow.Details, StringComparison.Ordinal);
            journal.Dispose();
        }

        /// <summary>(б, T111f3b0+B5) Фактическое состояние окна равно одному из AlsoTo строки —
        /// окончания нет. В настоящей таблице с задачи B5 строк со списком исходов не осталось,
        /// поэтому факт держит маленькая собственная таблица: одна строка
        /// Playing | Press PlayPause → PauseMenu с AlsoTo = [Playing], действие ставит окно
        /// в Playing (сверка живёт до задачи B8).</summary>
        [Fact]
        public void Handle_WindowStateInAlsoTo_NoWindowRemainedText()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var from = FlowState.Play(PlaySteps.Playing);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [from] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, Targets.PlayPause)] = new[]
                    {
                        new FlowEdge(FlowState.Play(PlaySteps.PauseMenu), "Pause", new[] { from }),
                    },
                },
            };
            var machine = new FlowMachine(table, from);
            var windowState = from;
            var actions = new FlowActions();
            actions.Register("Pause", _ => windowState = from);
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => windowState);

            coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Gesture));

            Assert.Equal(from, windowState);
            var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
            Assert.DoesNotContain("окно осталось", flow.Details, StringComparison.Ordinal);
            journal.Dispose();
        }

        /// <summary>(в, T111f3b0+B2) Фактическое состояние окна не равно ни To, ни AlsoTo —
        /// строка кончается «; окно осталось: Play.Final»: условия строки Restart ложны,
        /// безусловный Restart ставит окно в Final.</summary>
        [Fact]
        public void Handle_WindowStateOutsideOutcomes_FlowLineEndsWithWindowRemained()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.Play(PlaySteps.Playing));
            var windowState = FlowState.Play(PlaySteps.Playing);
            var actions = new FlowActions();
            actions.Register("Restart", _ => windowState = FlowState.Play(PlaySteps.Final));
            var coordinator = new FlowCoordinator(machine, actions, RestartGuards(gateWanted: false, timerRunning: false), journal, () => windowState);

            coordinator.Handle(new FlowCommand(CommandKind.Restart, null, FlowSource.Gesture));

            var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
            Assert.EndsWith("; окно осталось: Play.Final", flow.Details, StringComparison.Ordinal);
            journal.Dispose();
        }

        /// <summary>(д, B2) Условие GateWanted истинно — исполняется первый вариант строки
        /// Restart: действие RestartHeld, окно в WaitStartPose; строка журнала равна
        /// «Play.Playing → Play.WaitStartPose; Restart; Gesture», окончания нет.</summary>
        [Fact]
        public void Handle_GateWantedTrue_RestartHeld_WaitsStartPose()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.Play(PlaySteps.Playing));
            var windowState = FlowState.Play(PlaySteps.Playing);
            var actions = new FlowActions();
            actions.Register("RestartHeld", _ => windowState = FlowState.Play(PlaySteps.WaitStartPose));
            var coordinator = new FlowCoordinator(machine, actions, RestartGuards(gateWanted: true, timerRunning: false), journal, () => windowState);

            coordinator.Handle(new FlowCommand(CommandKind.Restart, null, FlowSource.Gesture));

            Assert.Equal(FlowState.Play(PlaySteps.WaitStartPose), windowState);
            Assert.Equal(FlowState.Play(PlaySteps.WaitStartPose), machine.State);
            var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
            Assert.Equal("Play.Playing → Play.WaitStartPose; Restart; Gesture", flow.Details);
            Assert.DoesNotContain("окно осталось", flow.Details, StringComparison.Ordinal);
            journal.Dispose();
        }

        /// <summary>(г, T111f3b0) Строка-мост (действие на Legacy): сверка с исходами не
        /// делается — окно осталось не в To (Login), а «окно осталось» в строке нет.</summary>
        [Fact]
        public void Handle_Bridge_WindowStateDiffersFromTo_NoCheck()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login));
            var windowState = FlowState.PreGame(PreGameScreen.Login);
            var actions = new FlowActions();
            actions.Register("LegacyHeadYes", _ => windowState = FlowState.PreGame(PreGameScreen.Styles));
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => windowState);

            coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));

            Assert.Equal(FlowState.PreGame(PreGameScreen.Styles), windowState);
            var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
            Assert.DoesNotContain("окно осталось", flow.Details, StringComparison.Ordinal);
            journal.Dispose();
        }
    }
}
