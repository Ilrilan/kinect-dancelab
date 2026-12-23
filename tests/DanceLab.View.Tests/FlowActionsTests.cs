// T111f2b1: безоконная проверка реестра именованных действий (specs/player/trial-architecture.md,
// Contract «Переходники: один вход команд»): Register и Execute зовут обработчик с тем же шагом;
// повтор имени и незарегистрированное имя — InvalidOperationException (ошибка сборки, молчать
// нельзя). С задачи C1b изменения автомата (specs/player/trial-architecture-change.md) регистрация
// может нести причину журнала: ReasonOf возвращает её или null. Окно не создаётся.

using System;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Реестр действий, без окна: FlowActions (Register, Execute, ReasonOf, повтор, незарегистрированное).</summary>
    public class FlowActionsTests
    {
        /// <summary>Execute зовёт зарегистрированный обработчик ровно с тем шагом, что передан.</summary>
        [Fact]
        public void Execute_CallsHandlerWithSameStep()
        {
            var actions = new FlowActions();
            FlowStep? received = null;
            var calls = 0;
            actions.Register("ShowMenu", step =>
            {
                calls++;
                received = step;
            });

            var from = FlowState.PreGame(PreGameScreen.Styles);
            var to = FlowState.PreGame(PreGameScreen.Menu);
            var command = new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture);
            var step = new FlowStep(from, command, to, "ShowMenu", null);

            actions.Execute(step);

            Assert.Equal(1, calls);
            Assert.NotNull(received);
            Assert.Equal(step, received);
        }

        /// <summary>Повтор имени — InvalidOperationException, прежний обработчик не заменён.</summary>
        [Fact]
        public void Register_DuplicateName_Throws()
        {
            var actions = new FlowActions();
            var first = 0;
            actions.Register("ShowMenu", _ => first++);

            Assert.Throws<InvalidOperationException>(
                () => actions.Register("ShowMenu", _ => { }));
            Assert.Throws<InvalidOperationException>(
                () => actions.Register("ShowMenu", _ => { }));

            actions.Execute(new FlowStep(
                FlowState.PreGame(PreGameScreen.Styles),
                new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture),
                FlowState.PreGame(PreGameScreen.Menu),
                "ShowMenu",
                null));
            Assert.Equal(1, first); // выполнился прежний обработчик
        }

        /// <summary>Незарегистрированное имя — InvalidOperationException.</summary>
        [Fact]
        public void Execute_UnregisteredName_Throws()
        {
            var actions = new FlowActions();
            actions.Register("ShowMenu", _ => { });

            Assert.Throws<InvalidOperationException>(
                () => actions.Execute(new FlowStep(
                    FlowState.PreGame(PreGameScreen.Styles),
                    new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture),
                    FlowState.PreGame(PreGameScreen.Menu),
                    "NotRegistered",
                    null)));
        }

        /// <summary>Причина у регистрации (C1b): передана — ReasonOf возвращает её; не передана или
        /// имя не зарегистрировано — null; повтор имени с иной причиной бросает, причина прежней
        /// регистрации не меняется; причина исполнению обработчика не мешает.</summary>
        [Fact]
        public void ReasonOf_RegisteredReasonOrNull()
        {
            var actions = new FlowActions();
            var calls = 0;
            actions.Register("AttemptFinish", _ => calls++, "конец трека");
            actions.Register("Pause", _ => { });

            Assert.Equal("конец трека", actions.ReasonOf("AttemptFinish"));
            Assert.Null(actions.ReasonOf("Pause"));
            Assert.Null(actions.ReasonOf("NotRegistered"));

            actions.Execute(new FlowStep(
                FlowState.Play(PlaySteps.Playing),
                new FlowCommand(CommandKind.PlaybackEnded, null, FlowSource.Program),
                FlowState.Play(PlaySteps.Final),
                "AttemptFinish",
                null));
            Assert.Equal(1, calls); // причина исполнению не мешает

            Assert.Throws<InvalidOperationException>(() => actions.Register("AttemptFinish", _ => { }, "иная"));
            Assert.Equal("конец трека", actions.ReasonOf("AttemptFinish")); // прежняя причина на месте
        }
    }
}
