// Изменение автомата состояний (specs/player/trial-architecture-change.md, Contract
// «дельта»): безоконная проверка реестра условий строк FlowGuards — по образцу
// FlowActionsTests: пустое имя — ArgumentException, повтор имени — InvalidOperationException,
// Guard пуст — условие прошло (условий в реестре нет), незарегистрированное имя —
// InvalidOperationException, зарегистрированное — результат предиката, и предикат получает
// шаг с прежним шагом, командой, целью, действием и именем условия. Окно не создаётся.

using System;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Реестр условий, без окна: FlowGuards (Register, Pass, повтор, незарегистрированное).</summary>
    public class FlowGuardsTests
    {
        /// <summary>Пустое имя (null и «») — ArgumentException.</summary>
        [Fact]
        public void Register_EmptyName_Throws()
        {
            var guards = new FlowGuards();

            Assert.Throws<ArgumentException>(() => guards.Register(null!, _ => true));
            Assert.Throws<ArgumentException>(() => guards.Register(string.Empty, _ => true));
        }

        /// <summary>Повтор имени — InvalidOperationException, прежнее условие не заменено.</summary>
        [Fact]
        public void Register_DuplicateName_Throws()
        {
            var guards = new FlowGuards();
            guards.Register("Ready", _ => true);

            Assert.Throws<InvalidOperationException>(() => guards.Register("Ready", _ => false));

            Assert.True(guards.Pass(Step("Ready"))); // осталось прежнее условие
        }

        /// <summary>Pass с пустым Guard — истина: условия нет, реестр не спрашивается.</summary>
        [Fact]
        public void Pass_EmptyGuard_TrueWithoutRegistry()
        {
            var guards = new FlowGuards();

            Assert.True(guards.Pass(Step(null)));
        }

        /// <summary>Незарегистрированное имя — InvalidOperationException.</summary>
        [Fact]
        public void Pass_UnregisteredName_Throws()
        {
            var guards = new FlowGuards();

            Assert.Throws<InvalidOperationException>(() => guards.Pass(Step("Чужое")));
        }

        /// <summary>Зарегистрированное условие: Pass даёт результат предиката (ложь) и предикат
        /// получает ровно тот шаг, что передан, — прежний шаг, команда, цель, действие, Guard.</summary>
        [Fact]
        public void Pass_RegisteredFalse_ReturnsPredicateResult_SameStep()
        {
            var guards = new FlowGuards();
            FlowStep? received = null;
            guards.Register("Ready", step =>
            {
                received = step;
                return false;
            });

            var step = Step("Ready");

            Assert.False(guards.Pass(step));
            Assert.NotNull(received);
            Assert.Equal(step, received);
        }

        /// <summary>Зарегистрированное условие пропускает строку: Pass — истина.</summary>
        [Fact]
        public void Pass_RegisteredTrue_True()
        {
            var guards = new FlowGuards();
            guards.Register("Ready", _ => true);

            Assert.True(guards.Pass(Step("Ready")));
        }

        /// <summary>IsRegistered отражает регистрацию: до регистрации false, после true;
        /// Pass с незарегистрированным именем бросает InvalidOperationException, как прежде.</summary>
        [Fact]
        public void IsRegistered_ReflectsRegister()
        {
            var guards = new FlowGuards();

            Assert.False(guards.IsRegistered("Ready"));
            guards.Register("Ready", _ => true);
            Assert.True(guards.IsRegistered("Ready"));

            Assert.Throws<InvalidOperationException>(() => guards.Pass(Step("Чужое"))); // незарегистрированное — как прежде
        }

        /// <summary>Шаг: прежний шаг Styles, команда Press «Start» (цель в команде), цель строки
        /// Menu, действие ShowMenu, имя условия — как строит переходник в FlowCoordinator.</summary>
        private static FlowStep Step(string? guard)
        {
            var from = FlowState.PreGame(PreGameScreen.Styles);
            var to = FlowState.PreGame(PreGameScreen.Menu);
            var command = new FlowCommand(CommandKind.Press, "Start", FlowSource.Gesture);

            return new FlowStep(from, command, to, "ShowMenu", new[] { FlowState.PreGame(PreGameScreen.Login) }, guard);
        }
    }
}
