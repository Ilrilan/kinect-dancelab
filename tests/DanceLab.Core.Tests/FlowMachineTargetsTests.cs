// T111f3a: тесты ядра — подбор строки Press по префиксу составной цели
// (specs/player/trial-play-states.md, «Контракт» → «Новое публичное API»):
// строка-префикс ловит любую цель с ним, точный ключ сильнее префикса, цели
// без двоеточия и не-Press виды ищутся только точно, после null состояние прежнее.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f3a): Send подбирает строку Press по префиксу цели.</summary>
    public class FlowMachineTargetsTests
    {
        /// <summary>(1) Строка с ключом-префиксом ловит любую составную цель с этим префиксом;
        /// в FlowStep.Command остаётся прежняя команда с полным TargetId.</summary>
        [Fact]
        public void Send_PressByPrefixRow_AnyTargetWithPrefixFound()
        {
            var state = FlowState.Play(PlaySteps.PauseCamera);
            var to = FlowState.Play(PlaySteps.PauseMenu);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [state] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, Targets.PauseCameraPrefix)] = new[] { new FlowEdge(null, to, "SwitchAngle") },
                },
            };

            foreach (var target in new[]
            {
                Targets.PauseCamera("c03"),
                Targets.PauseCamera("c07"),
                Targets.PauseCamera("c12"),
            })
            {
                var machine = new FlowMachine(table, state);
                var step = Send(machine, new FlowCommand(CommandKind.Press, target, FlowSource.Voice));

                Assert.NotNull(step);
                Assert.Equal(state, step.From);
                Assert.Equal(to, step.To);
                Assert.Equal("SwitchAngle", step.Action);
                Assert.Equal(target, step.Command.TargetId);
                Assert.Equal(to, machine.State);
            }
        }

        /// <summary>(2) Точный ключ (Press, PlayPause) имеет приоритет перед строкой-префиксом.</summary>
        [Fact]
        public void Send_ExactKeyHasPriorityOverPrefix()
        {
            var state = FlowState.Play(PlaySteps.Paused);
            var prefixTo = FlowState.Play(PlaySteps.PauseMenu);
            var exactTo = FlowState.Play(PlaySteps.PauseCamera);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [state] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, Targets.PlayPause)] = new[] { new FlowEdge(null, exactTo, "AttemptPlayPause") },
                    [new FlowKey(CommandKind.Press, Targets.CameraPrefix)] = new[] { new FlowEdge(null, prefixTo, "SwitchAngle") },
                },
            };

            var exact = Send(
                new FlowMachine(table, state),
                new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Keyboard));
            Assert.NotNull(exact);
            Assert.Equal(exactTo, exact.To);
            Assert.Equal("AttemptPlayPause", exact.Action);

            var byPrefix = Send(
                new FlowMachine(table, state),
                new FlowCommand(CommandKind.Press, Targets.Camera("c01"), FlowSource.Voice));
            Assert.NotNull(byPrefix);
            Assert.Equal(prefixTo, byPrefix.To);
            Assert.Equal("SwitchAngle", byPrefix.Action);
        }

        /// <summary>(3) Цель без двоеточия без точной строки — null; после null состояние прежнее.</summary>
        [Fact]
        public void Send_TargetWithoutColon_OnlyExactRow()
        {
            var state = FlowState.Play(PlaySteps.Paused);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [state] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, Targets.PauseCameraPrefix)] = new[] { new FlowEdge(null, state, "SwitchAngle") },
                },
            };

            var machine = new FlowMachine(table, state);
            Assert.Null(Send(machine, new FlowCommand(CommandKind.Press, "PauseSecond", FlowSource.Pointer)));
            Assert.Null(Send(machine, new FlowCommand(CommandKind.Press, Targets.PlayPause, FlowSource.Pointer)));
            Assert.Equal(state, machine.State);
        }

        /// <summary>(4) Неизвестный префикс — null; ключ-префикс берётся до последнего
        /// двоеточия: у цели с двумя двоеточиями ключ не совпадает со строкой первого.</summary>
        [Fact]
        public void Send_UnknownPrefix_NullAndStateKept()
        {
            var state = FlowState.Play(PlaySteps.PauseCamera);
            var to = FlowState.Play(PlaySteps.PauseMenu);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [state] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, Targets.PauseCameraPrefix)] = new[] { new FlowEdge(null, to, "SwitchAngle") },
                },
            };

            var machine = new FlowMachine(table, state);
            Assert.Null(Send(machine, new FlowCommand(CommandKind.Press, Targets.PauseSecond(2), FlowSource.Pointer)));
            Assert.Null(Send(machine, new FlowCommand(CommandKind.Press, Targets.PauseViewsCount(1), FlowSource.Pointer)));

            // «PauseCamera:c03:x» → ключ «PauseCamera:c03:», а не строка «PauseCamera:»
            Assert.Null(Send(machine, new FlowCommand(CommandKind.Press, Targets.PauseCamera("c03") + ":x", FlowSource.Voice)));
            Assert.Equal(state, machine.State);
        }

        /// <summary>(5) Виды, не равные Press, по префиксу не ищутся.</summary>
        [Fact]
        public void Send_NonPressKind_PrefixNotSearched()
        {
            var state = FlowState.Play(PlaySteps.PauseCamera);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [state] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, Targets.PauseCameraPrefix)] = new[] { new FlowEdge(null, state, "SwitchAngle") },
                },
            };

            var machine = new FlowMachine(table, state);
            Assert.Null(Send(machine, new FlowCommand(CommandKind.Cancel, Targets.PauseCamera("c03"), FlowSource.Gesture)));
            Assert.Null(Send(machine, new FlowCommand(CommandKind.Resume, Targets.PauseCamera("c03"), FlowSource.Voice)));
            Assert.Null(Send(machine, new FlowCommand(CommandKind.CountdownTick, null, FlowSource.Program)));
            Assert.Equal(state, machine.State);
        }

        /// <summary>(6, T111f3a2) Точный ключ с двоеточием и ключ-префикс в одной строке:
        /// команда с целью PauseCamera:c03 идёт по точному ключу, PauseCamera:c07 — по
        /// префиксу; в общей таблице у шага PauseCamera есть ключ-префикс PauseCamera:,
        /// и составная цель по нему находит строку.</summary>
        [Fact]
        public void Send_ExactColonKeyAndPrefixKey_ExactFirst()
        {
            var state = FlowState.Play(PlaySteps.PauseCamera);
            var exactTo = FlowState.Play(PlaySteps.PauseMenu);
            var prefixTo = FlowState.Play(PlaySteps.Paused);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [state] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, Targets.PauseCamera("c03"))] = new[] { new FlowEdge(null, exactTo, "ExactPick") },
                    [new FlowKey(CommandKind.Press, Targets.PauseCameraPrefix)] = new[] { new FlowEdge(null, prefixTo, "PrefixPick") },
                },
            };

            var exact = Send(
                new FlowMachine(table, state),
                new FlowCommand(CommandKind.Press, Targets.PauseCamera("c03"), FlowSource.Voice));
            Assert.NotNull(exact);
            Assert.Equal("ExactPick", exact.Action);
            Assert.Equal(exactTo, exact.To);

            var byPrefix = Send(
                new FlowMachine(table, state),
                new FlowCommand(CommandKind.Press, Targets.PauseCamera("c07"), FlowSource.Voice));
            Assert.NotNull(byPrefix);
            Assert.Equal("PrefixPick", byPrefix.Action);
            Assert.Equal(prefixTo, byPrefix.To);

            // в общей таблице: ключ-префикс у шага PauseCamera есть, составная цель по нему находит строку
            Assert.Contains(
                new FlowKey(CommandKind.Press, Targets.PauseCameraPrefix),
                (IEnumerable<FlowKey>)PlayerFlow.Table[state].Keys);
            var inCommon = Send(
                new FlowMachine(PlayerFlow.Table, state),
                new FlowCommand(CommandKind.Press, Targets.PauseCamera("c03"), FlowSource.Voice));
            Assert.NotNull(inCommon);
            Assert.Equal("SwitchAngle", inCommon.Action);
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
    }
}
