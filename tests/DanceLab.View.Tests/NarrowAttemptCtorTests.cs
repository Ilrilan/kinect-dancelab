// NarrowAttemptCtorTests.cs — тест узости конструкторов (T112s-c11a, находка 1 критика I
// второго круга, принцип разделения интерфейсов): у конструкторов пяти сущностей попытки
// нет параметра типа IAttemptView — объединение живёт только у точки сборки (AttemptParts)
// и транзита (AttemptFeature). Безоконный: только рефлексия типов, элементы WPF не создаются.
using System;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class NarrowAttemptCtorTests
    {
        private static void AssertNoUnionViewParameter(Type type)
        {
            foreach (var constructor in type.GetConstructors())
            {
                foreach (var parameter in constructor.GetParameters())
                {
                    Assert.True(typeof(IAttemptView) != parameter.ParameterType,
                        $"{type.Name}: параметр {parameter.Name} — объединение IAttemptView вместо узкой поверхности");
                }
            }
        }

        [Fact]
        public void AttemptRestartCtorTakesNarrowViews() => AssertNoUnionViewParameter(typeof(AttemptRestart));

        [Fact]
        public void AttemptPlaybackCtorTakesNarrowViews() => AssertNoUnionViewParameter(typeof(AttemptPlayback));

        [Fact]
        public void AttemptHudOpsCtorTakesNarrowViews() => AssertNoUnionViewParameter(typeof(AttemptHudOps));

        [Fact]
        public void AttemptLiveRunCtorTakesNarrowViews() => AssertNoUnionViewParameter(typeof(AttemptLiveRun));

        [Fact]
        public void AttemptFlowCommandsCtorTakesNarrowViews() => AssertNoUnionViewParameter(typeof(AttemptFlowCommands));
    }
}
