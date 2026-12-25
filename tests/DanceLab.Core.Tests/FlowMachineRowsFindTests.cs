// Изменение specs/player/trial-architecture-change.md, этап A (задача A1) и этап B
// (задача B2): FlowMachine.Rows и FlowMachine.Find — упорядоченные варианты строки на
// ключе таблицы и подбор первого варианта с истинным условием; состояние меняет только
// Jump. Инварианты этапа B по настоящей таблице: варианты и ключи с несколькими
// вариантами семейства рестарта и старта, всякое непустое Guard — одно из трёх имён
// PlayGuards (факт 7 переписан с этапа A).

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (изменение trial-architecture-change.md, этап A): Rows, Find, Jump, Send.</summary>
    public class FlowMachineRowsFindTests
    {
        /// <summary>Таблица из одной клетки: state | Press target → to, действие.</summary>
        private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> OneRow(
            FlowState state, string target, FlowState to, string action)
        {
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [state] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, target)] = new[] { new FlowEdge(null, to, action) },
                },
            };
        }

        /// <summary>Таблица с двумя вариантами на одном ключе: первый с условием «menu-open»,
        /// второй без условия.</summary>
        private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> TwoVariants(
            FlowState state, FlowState toA, FlowState toB)
        {
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [state] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Cancel, null)] = new[]
                    {
                        new FlowEdge("menu-open", toA, "StayMenu"),
                        new FlowEdge(null, toB, "EnterPause"),
                    },
                },
            };
        }

        /// <summary>(1) Rows отдаёт список точного ключа: Press PlayPause на Playing.</summary>
        [Fact]
        public void Rows_ExactKey_ReturnsItsList()
        {
            var state = FlowState.Play(PlaySteps.Playing);
            var to = FlowState.Play(PlaySteps.PauseMenu);
            var machine = new FlowMachine(OneRow(state, Targets.PlayPause, to, "AttemptPlayPause"), state);

            var rows = machine.Rows(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Keyboard));

            var edge = Assert.Single(rows);
            Assert.Equal(to, edge.To);
            Assert.Equal("AttemptPlayPause", edge.Action);
            Assert.Null(edge.Guard);
        }

        /// <summary>(2) Составная цель (PauseCamera:c03): Rows отдаёт список ключа-префикса
        /// PauseCamera: (правило прежнего FindByPrefix).</summary>
        [Fact]
        public void Rows_CompositeTarget_ReturnsPrefixKeyList()
        {
            var state = FlowState.Play(PlaySteps.PauseCamera);
            var to = FlowState.Play(PlaySteps.PauseMenu);
            var machine = new FlowMachine(OneRow(state, Targets.PauseCameraPrefix, to, "SwitchAngle"), state);

            var rows = machine.Rows(new FlowCommand(CommandKind.Press, Targets.PauseCamera("c03"), FlowSource.Voice));

            var edge = Assert.Single(rows);
            Assert.Equal(to, edge.To);
            Assert.Equal("SwitchAngle", edge.Action);
        }

        /// <summary>(3) Команда без строки: Rows — пустой список, состояние прежнее.</summary>
        [Fact]
        public void Rows_MissingRow_EmptyList()
        {
            var state = FlowState.Play(PlaySteps.PauseCamera);
            var to = FlowState.Play(PlaySteps.PauseMenu);
            var machine = new FlowMachine(OneRow(state, Targets.PauseCameraPrefix, to, "SwitchAngle"), state);

            Assert.Empty(machine.Rows(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture)));
            Assert.Empty(machine.Rows(new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Pointer)));
            Assert.Empty(machine.Rows(new FlowCommand(CommandKind.Press, Targets.PauseSecond(2), FlowSource.Pointer)));
            Assert.Equal(state, machine.State);
        }

        /// <summary>(4) Find возвращает первый вариант с истинным условием, предыдущие пропускает;
        /// состояние не меняет.</summary>
        [Fact]
        public void Find_FirstPassingVariant_PreviousSkipped_StateKept()
        {
            var state = FlowState.Play(PlaySteps.Playing);
            var toA = FlowState.Play(PlaySteps.PauseMenu);
            var toB = FlowState.Play(PlaySteps.PauseCamera);
            var machine = new FlowMachine(TwoVariants(state, toA, toB), state);
            var command = new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture);

            var withoutMenu = machine.Find(command, edge => edge.Guard == null);
            Assert.NotNull(withoutMenu);
            Assert.Equal(toB, withoutMenu.To);
            Assert.Equal("EnterPause", withoutMenu.Action);

            var withMenu = machine.Find(command, edge => edge.Guard == "menu-open");
            Assert.NotNull(withMenu);
            Assert.Equal(toA, withMenu.To);
            Assert.Equal("StayMenu", withMenu.Action);

            Assert.Equal(state, machine.State);
        }

        /// <summary>(5) Ни один вариант не прошёл — null, состояние прежнее.</summary>
        [Fact]
        public void Find_NoVariantPasses_NullAndStateKept()
        {
            var state = FlowState.Play(PlaySteps.Playing);
            var machine = new FlowMachine(TwoVariants(state, FlowState.Play(PlaySteps.PauseMenu), FlowState.Play(PlaySteps.PauseCamera)), state);

            Assert.Null(machine.Find(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture), _ => false));
            Assert.Equal(state, machine.State);
        }

        /// <summary>(6) Смена состояния только через Jump: шаг, собранный из найденного варианта
        /// после Jump(edge.To), равен шагу, который строил Send той же команды (с задачи A2
        /// Send снят — прежний шаг строит помощница на Find и Jump).</summary>
        [Fact]
        public void Send_Step_EqualsFindAndJump()
        {
            var state = FlowState.Play(PlaySteps.Playing);
            var to = FlowState.Play(PlaySteps.PauseMenu);
            var command = new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Keyboard);
            var byFind = new FlowMachine(OneRow(state, Targets.PlayPause, to, "AttemptPlayPause"), state);

            var edge = byFind.Find(command, _ => true);
            Assert.NotNull(edge);
            byFind.Jump(edge.To);
            var rebuilt = new FlowStep(state, command, edge.To, edge.Action, edge.Guard);

            var bySend = new FlowMachine(OneRow(state, Targets.PlayPause, to, "AttemptPlayPause"), state);
            var sent = Send(bySend, command);

            Assert.NotNull(sent);
            Assert.Equal(rebuilt, sent);
            Assert.Equal(bySend.State, byFind.State);
        }

        /// <summary>Прежний Send (снят в задаче A2, specs/player/trial-architecture-change.md):
        /// подбор строки через Find по условию «истина» и Jump — проверяемые факты те же.</summary>
        private static FlowStep? Send(FlowMachine machine, FlowCommand command)
        {
            var from = machine.State;
            var edge = machine.Find(command, _ => true);
            if (edge == null)
            {
                return null;
            }

            machine.Jump(edge.To);
            return new FlowStep(from, command, edge.To, edge.Action, edge.Guard);
        }

        /// <summary>(7, B2+B1+B5+B4+B7c) Инварианты этапа B по настоящей таблице: 797
        /// строка-вариант: 841 минус 8 (настройки: четыре клетки страниц ушли со строки
        /// экрана на два шага), минус 2 (ряд ракурса: сняты две строки-моста Cancel и Back,
        /// на шагах объявлены свои), T111f4c, минус 59 (настройка сцены, T111f4d, часть a),
        /// плюс 3 (строки часов Elapsed, T111f4d, часть b1), плюс 13 (шаги обучения,
        /// T111f4f), плюс 4 (старт попытки строками с условиями, T111f4h) и плюс 5 (исходы
        /// решателя SceneSolved, T111f4d, часть b2); 69 ключей с несколькими вариантами,
        /// всякое непустое Guard равно одному из двенадцати имён
        /// PlayGuards или имени условия до игры: AccuracyLowNodAllowed,
        /// SceneSetupPauseOver и пять условий SceneSolved (T111f4d), PreviewOfferWanted
        /// (T111f4h) и условия шагов обучения TutorialDue, SceneCheckNoScreen,
        /// SceneCheckWanted (T111f4f).</summary>
        [Fact]
        public void StageB_RealTable_VariantAndGuardCounts()
        {
            var guardNames = new HashSet<string>
            {
                PlayGuards.GateWanted,
                PlayGuards.CountdownRunning,
                PlayGuards.CountdownNotLastTick,
                PlayGuards.CarrierOpen,
                PlayGuards.CarrierClosed,
                PlayGuards.CarrierAtEnd,
                PlayGuards.MusicEnded,
                PlayGuards.CarrierMoving,
                PlayGuards.Rollback,
                PlayGuards.GameUi,
                PlayGuards.CameraScreensOnPlay,
                PlayGuards.AngleAvailable,
                PreGameGuards.AccuracyLowNodAllowed,
                PreGameGuards.TutorialDue,
                PreGameGuards.SceneCheckNoScreen,
                PreGameGuards.SceneCheckWanted,
                PreGameGuards.SceneSetupPauseOver,
                PreGameGuards.SceneSolvedRetry,
                PreGameGuards.SceneSolvedPlace,
                PreGameGuards.SceneSolvedSaved,
                PreGameGuards.SceneSolvedSecondRound,
                PreGameGuards.SceneSolvedAccuracyLow,
                PreGameGuards.PreviewOfferWanted,
            };

            var variants = 0;
            var multiVariantKeys = 0;
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var edges in row.Values)
                {
                    Assert.NotEmpty(edges);
                    if (edges.Count > 1)
                    {
                        multiVariantKeys++;
                    }

                    foreach (var edge in edges)
                    {
                        if (edge.Guard != null)
                        {
                            Assert.Contains(edge.Guard, guardNames);
                        }

                        variants++;
                    }
                }
            }

            Assert.Equal(797, variants); // 841 − 8 (настройки, T111f4c) − 2 (ряд ракурса, T111f4c) − 59 (настройка сцены, T111f4d, часть a) + 3 (строки часов Elapsed, T111f4d, часть b1) + 13 (T111f4f: шаги обучения) + 4 (T111f4h: старт попытки строками) + 5 (T111f4d, часть b2: исходы SceneSolved); история: 288 → +89 Press (T111f5d2a2) → +8 zA (T111f5d2a5, T111f5d2z1) → +5 ze (T111f5d2ze) → 841 (T111f4a: +451 копия в шагах) → 772 (T111f4d, часть a) → 775 (T111f4d, часть b1) → 788 (T111f4f, объединение) → 792 (T111f4h) → 797 (T111f4d, часть b2)
            Assert.Equal(69, multiVariantKeys); // на шагах копии тех же списков вариантов и строки шагов по ключу; T111f4f: клетка Tutorial.Skip на семи шагах обучения стала четырёхвариантной; строки часов Elapsed одновариантны; T111f4h: три клетки старта попытки стали многовариантными; T111f4d, часть b2: клетка SceneSolved шага Points стала пятивариантной
        }

        /// <summary>(7а, B2) Find на настоящей таблице выбирает первый вариант с истинным
        /// условием: на шаге Playing команда Restart с источником Gesture — «истина» даёт
        /// первый вариант RestartHeld, фильтр по условию CountdownRunning даёт RestartCountdown
        /// с целью Countdown, «ложь» даёт null; состояние машины не меняется.</summary>
        [Fact]
        public void Find_PicksFirstVariantWhoseGuardPasses()
        {
            var playing = FlowState.Play(PlaySteps.Playing);
            var machine = new FlowMachine(PlayerFlow.Table, playing);
            var command = new FlowCommand(CommandKind.Restart, null, FlowSource.Gesture);

            var first = machine.Find(command, _ => true);
            Assert.NotNull(first);
            Assert.Equal("RestartHeld", first.Action);
            Assert.Equal(PlayGuards.GateWanted, first.Guard);

            var byGuard = machine.Find(command, e => e.Guard == PlayGuards.CountdownRunning);
            Assert.NotNull(byGuard);
            Assert.Equal("RestartCountdown", byGuard.Action);
            Assert.Equal(FlowState.Play(PlaySteps.Countdown), byGuard.To);

            Assert.Null(machine.Find(command, _ => false));
            Assert.Equal(playing, machine.State);
        }

        /// <summary>(8) Rows на состоянии без строк таблицы — пустой список.</summary>
        [Fact]
        public void Rows_StateWithoutRows_EmptyList()
        {
            var machine = new FlowMachine(
                OneRow(FlowState.Play(PlaySteps.Playing), Targets.PlayPause, FlowState.Play(PlaySteps.PauseMenu), "AttemptPlayPause"),
                FlowState.PreGame(PreGameScreen.Menu));

            Assert.Empty(machine.Rows(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture)));
        }
    }
}
