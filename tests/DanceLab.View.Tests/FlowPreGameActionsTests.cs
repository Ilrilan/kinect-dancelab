// T111f5d2a3: безоконная проверка регистраций действий строк Press целей до игры пяти
// семейств (specs/player/trial-architecture.md:341): настоящий реестр FlowActions, узел —
// заглушка. Имена регистраций совпадают с ключами целей таблицы (константы и приставки
// строителей с двоеточием), строители зовут метод узла с тем же аргументом. Окно не
// создаётся: регистрации стоят в статических методах файлов семейств.
// T111f4b4: факты каждой семьи живут в своей части частичного класса
// (FlowPreGameActionsTests.Record.cs и т.д.); здесь помощники, общие всем семьям.

using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class FlowPreGameActionsTests
    {
        // Заглушка узла NodeStub вынесена в FlowPreGameActionsStubNode.cs (T111f5d2zD).

        /// <summary>Настоящий реестр действий и заглушка узла: регистрации пяти семейств.</summary>
        private static (NodeStub Node, FlowActions Actions) RegisterAll()
        {
            var node = new NodeStub();
            var actions = new FlowActions();
            MainWindow.RegisterRecordFlowActions(actions, node);
            MainWindow.RegisterLoginFlowActions(actions, node);
            MainWindow.RegisterProfilesFlowActions(actions, node);
            MainWindow.RegisterSceneFlowActions(actions, node);
            MainWindow.RegisterMiscFlowActions(actions, node);
            return (node, actions);
        }

        /// <summary>Шаг Press полной цели; имя действия клетки — приставка с двоеточием
        /// (как в строках таблицы, T111f5d2a2).</summary>
        private static void Execute(FlowActions actions, string target)
        {
            var colon = target.IndexOf(':');
            var action = colon < 0 ? target : target.Substring(0, colon + 1);
            actions.Execute(new FlowStep(
                FlowState.PreGame(PreGameScreen.Menu),
                new FlowCommand(CommandKind.Press, target, FlowSource.Pointer),
                FlowState.PreGame(PreGameScreen.Record),
                action,
                null));
        }

        private static void AssertRegistered(FlowActions actions, params string[] names)
        {
            foreach (var name in names)
            {
                Assert.True(actions.IsRegistered(name), "не зарегистрировано: " + name);
            }
        }

        private static void AssertCalls(NodeStub node, params string[] expected)
        {
            Assert.Equal(expected, node.Calls.ToArray());
        }
    }
}
