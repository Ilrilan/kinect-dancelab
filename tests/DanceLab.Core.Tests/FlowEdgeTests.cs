// B8 (изменение автомата, specs/player/trial-architecture-change.md, этап B): тесты ядра —
// строка таблицы FlowEdge по контракту (Contract «дельта»): условие, ровно одна цель, действие;
// позиционные параметры в порядке Guard, To, Action. Запасные исходы строки сняты.

using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (B8): FlowEdge — условие, одна цель и действие.</summary>
    public class FlowEdgeTests
    {
        /// <summary>(1) Порядок позиционных параметров контракта: условие, цель, действие.</summary>
        [Fact]
        public void PositionalOrder_GuardToAction()
        {
            var to = FlowState.Play(PlaySteps.PauseMenu);
            var edge = new FlowEdge(PlayGuards.CarrierOpen, to, "Pause");

            Assert.Equal(PlayGuards.CarrierOpen, edge.Guard);
            Assert.Equal(to, edge.To);
            Assert.Equal("Pause", edge.Action);
        }

        /// <summary>(2) Строка без условия: Guard равен null, цель и действие читаются.</summary>
        [Fact]
        public void WithoutGuard_GuardIsNull()
        {
            var to = FlowState.Play(PlaySteps.Playing);
            var edge = new FlowEdge(null, to, "PauseResume");

            Assert.Null(edge.Guard);
            Assert.Equal(to, edge.To);
            Assert.Equal("PauseResume", edge.Action);
        }

        /// <summary>(3) Равенство записей: строки с равными условием, целью и действием равны,
        /// строка с другим условием не равна.</summary>
        [Fact]
        public void EqualFields_AreEqual_DifferentGuardNotEqual()
        {
            var to = FlowState.Play(PlaySteps.Final);
            var a = new FlowEdge(PlayGuards.CarrierAtEnd, to, "RestartFromEnd");
            var b = new FlowEdge(PlayGuards.CarrierAtEnd, to, "RestartFromEnd");
            var c = new FlowEdge(PlayGuards.CarrierMoving, to, "RestartFromEnd");

            Assert.Equal(a, b);
            Assert.NotEqual(a, c);
        }
    }
}
