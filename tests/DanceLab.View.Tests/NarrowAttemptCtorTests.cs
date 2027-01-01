// NarrowAttemptCtorTests.cs — тест узости конструкторов (T112s-c11a, находка 1 критика I
// второго круга, принцип разделения интерфейсов): ни у одного конструктора пяти сущностей
// попытки нет параметра типа IAttemptView и нет более широкой поверхности объединения —
// объединение живёт только у точки сборки (AttemptParts) и транзита (AttemptFeature).
// Безоконный: только рефлексия типов, элементы WPF не создаются. Конструкторы берутся все
// (публичные и непубличные, BindingFlags); пустой список конструкторов — падение теста.
using System;
using System.Reflection;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class NarrowAttemptCtorTests
    {
        private static void AssertNoUnionViewParameter(Type type)
        {
            var constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.True(constructors.Length > 0, type.Name + ": конструкторов не нашлось — проверка пустая");
            foreach (var constructor in constructors)
            {
                foreach (var parameter in constructor.GetParameters())
                {
                    Assert.True(!typeof(IAttemptView).IsAssignableFrom(parameter.ParameterType),
                        $"{type.Name}: параметр {parameter.Name} ({parameter.ParameterType.Name}) — объединение IAttemptView или более широкая его поверхность");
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
