// T111f4 (механизм): правило 3 контракта specs/player/trial-pregame-states.md — сверка
// исхода сравнивает экран всегда, шаг только когда оба его назвали; цель без шага или окно
// без шага расхождением не считаются (шаг определяет окно). Догон шага пишется только когда
// прежний шаг автомата непустой: пустой шаг означает «строка вела целью без шага», автомат
// принимает шаг окна молча. Настоящая таблица PlayerFlow.Table, линза и журнал через
// заглушки, окно не создаётся. Образец — FlowCoordinatorOutcomeTests и
// FlowCoordinatorBoundaryTests (помощники чтения журнала у каждого файла свои).

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Координатор, без окна: цель без шага (правило 3 механизма) и догон шага.</summary>
    public class FlowCoordinatorSteplessTargetTests : IDisposable
    {
        private readonly string root;

        public FlowCoordinatorSteplessTargetTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-coordinator-stepless-target-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Строки flow журнала (файл открыт писателем: FileShare.ReadWrite, как в FlowCoordinatorBoundaryTests).</summary>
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

        /// <summary>(a) Цель строки без шага («тот же экран» Duo.Join на входе), окно называет
        /// шаг того же экрана: окончания «окно осталось» нет — цель без шага расхождением
        /// не считается (правило 3 механизма).</summary>
        [Fact]
        public void Handle_TargetWithoutStep_WindowNamesStep_NoWindowRemained()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var login = FlowState.PreGame(PreGameScreen.Login);
            var window = login;
            var machine = new FlowMachine(PlayerFlow.Table, login);
            var actions = new FlowActions();
            actions.Register(Targets.DuoJoin, _ => window = FlowState.PreGame(PreGameScreen.Login, "Question"));
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => window);

            coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.DuoJoin, FlowSource.Gesture));

            Assert.Equal(login, machine.State);
            var flow = Assert.Single(FlowLines(journal));
            Assert.DoesNotContain("окно осталось", flow, StringComparison.Ordinal);
            journal.Dispose();
        }

        /// <summary>(b) Цель строки называет шаг (Settings.Open ведёт на Settings.Hold), окно
        /// шага не называет (пустой шаг того же экрана): окончания нет — окно без шага
        /// расхождением не считается (правило 3 механизма).</summary>
        [Fact]
        public void Handle_TargetNamesStep_WindowStepless_NoWindowRemained()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            var window = menu;
            var machine = new FlowMachine(PlayerFlow.Table, menu);
            var actions = new FlowActions();
            actions.Register(Targets.SettingsOpen, _ => window = FlowState.PreGame(PreGameScreen.Settings));
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => window);

            coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.SettingsOpen, FlowSource.Gesture));

            Assert.Equal(PreGameSteps.State(PreGameScreen.Settings, "Hold"), machine.State);
            var flow = Assert.Single(FlowLines(journal));
            Assert.DoesNotContain("окно осталось", flow, StringComparison.Ordinal);
            journal.Dispose();
        }

        /// <summary>(c) Цель и окно назвали разные шаги одного экрана: строка кончается
        /// «; окно осталось: PreGame.Settings.Methods».</summary>
        [Fact]
        public void Handle_NamedStepsDiffer_WindowRemained()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            var window = menu;
            var machine = new FlowMachine(PlayerFlow.Table, menu);
            var actions = new FlowActions();
            actions.Register(Targets.SettingsOpen, _ => window = FlowState.PreGame(PreGameScreen.Settings, "Methods"));
            var coordinator = new FlowCoordinator(machine, actions, new FlowGuards(), journal, () => window);

            coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.SettingsOpen, FlowSource.Gesture));

            var flow = Assert.Single(FlowLines(journal));
            Assert.EndsWith("; окно осталось: PreGame.Settings.Methods", flow, StringComparison.Ordinal);
            journal.Dispose();
        }

        /// <summary>(d) Цель и окно на разных экранах: окончание «; окно осталось: PreGame.Menu»
        /// есть. Клетка Cancel «Ракурсов эталона» двухвариантная: условие CameraSecondRowOpen
        /// ложно — ведёт безусловный вариант на Camera.Main.</summary>
        [Fact]
        public void Handle_ScreensDiffer_WindowRemained()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var views = FlowState.PreGame(PreGameScreen.Views);
            var window = views;
            var machine = new FlowMachine(PlayerFlow.Table, views);
            var guards = new FlowGuards();
            guards.Register(PreGameGuards.CameraSecondRowOpen, _ => false);
            var actions = new FlowActions();
            actions.Register("ShowCamera", _ => window = FlowState.PreGame(PreGameScreen.Menu));
            var coordinator = new FlowCoordinator(machine, actions, guards, journal, () => window);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(PreGameSteps.State(PreGameScreen.Camera, "Main"), machine.State);
            var flow = Assert.Single(FlowLines(journal));
            Assert.EndsWith("; окно осталось: PreGame.Menu", flow, StringComparison.Ordinal);
            journal.Dispose();
        }

        /// <summary>(e) Догон шага: автомат был на шаге Counting, окно на шаге Question того же
        /// экрана — в журнале строка «шаг догнан», за ней строка команды. Cancel шага
        /// стоит под условием DuoConfirmOffer (T111f4k2): условие зарегистрировано ложью
        /// (вопроса нет), строка отказана, состояние и действие не меняются.</summary>
        [Fact]
        public void Handle_MachineOnNamedStep_WindowOnOtherStep_CatchUpLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var from = FlowState.PreGame(PreGameScreen.Login, "Counting");
            var to = FlowState.PreGame(PreGameScreen.Login, "Question");
            var window = to; // окно уже на новом шаге: событие смены данных не подано
            var machine = new FlowMachine(PlayerFlow.Table, from);
            var guards = new FlowGuards();
            guards.Register(PreGameGuards.DuoConfirmOffer, _ => false); // вопроса нет: Cancel шага отказан по условию
            var actions = new FlowActions(); // отказанная строка действия не зовёт
            var coordinator = new FlowCoordinator(machine, actions, guards, journal, () => window);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(to, machine.State);
            var lines = FlowLines(journal);
            Assert.Equal(2, lines.Length);
            Assert.Equal("PreGame.Login.Counting → PreGame.Login.Question; Program; шаг догнан", lines[0]);
            Assert.Equal("PreGame.Login.Question → PreGame.Login.Question; Cancel; Gesture; отказано: DuoConfirmOffer", lines[1]);
            journal.Dispose();
        }

        /// <summary>(f) Пустой шаг автомата (строка вела целью без шага): автомат принимает
        /// шаг окна молча, строки «шаг догнан» нет. Команда Cancel на шаге Question отказана
        /// по условию DuoConfirmOffer (T111f4k2) одной строкой.</summary>
        [Fact]
        public void Handle_MachineStepless_WindowNamesStep_NoCatchUpLine()
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0)!;
            var login = FlowState.PreGame(PreGameScreen.Login);
            var question = FlowState.PreGame(PreGameScreen.Login, "Question");
            var window = question;
            var machine = new FlowMachine(PlayerFlow.Table, login);
            var guards = new FlowGuards();
            guards.Register(PreGameGuards.DuoConfirmOffer, _ => false); // вопроса нет: Cancel шага отказан по условию
            var actions = new FlowActions(); // отказанная строка действия не зовёт
            var coordinator = new FlowCoordinator(machine, actions, guards, journal, () => window);

            coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

            Assert.Equal(question, machine.State);
            var lines = FlowLines(journal);
            Assert.Single(lines);
            Assert.Equal("PreGame.Login.Question → PreGame.Login.Question; Cancel; Gesture; отказано: DuoConfirmOffer", lines[0]);
            Assert.DoesNotContain("шаг догнан", string.Join("\n", lines));
            journal.Dispose();
        }
    }
}
