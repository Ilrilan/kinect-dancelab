// T111f3b3: безоконная проверка листания у края через переходник жестов
// (specs/player/trial-play-states.md, «Команды и события ступени Play»): TurnPage подаёт
// в единый вход PageNext (+1) или PagePrev (−1) с источником Gesture, строку ввода не
// пишет (листание — не разовое нажатие); в отладочном оформлении команд нет (К3).
// Окно не создаётся; раковина — список команд, маршалер «исполнить сразу».

using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Листание у края через GestureInput.TurnPage: вид команды, источник,
    /// молчание в отладочном оформлении.</summary>
    public class GestureInputPagingTests
    {
        /// <summary>Вход для теста: раковина-сборщик и маршалер «исполнить сразу»;
        /// журнал не нужен — строку ввода TurnPage не пишет.</summary>
        private static (GestureInput Source, List<FlowCommand> Commands) Setup(UiMode mode)
        {
            var commands = new List<FlowCommand>();
            var input = new UserInput(
                commands.Add,
                action => action(), // маршалер «исполнить сразу»: источник и раковина в одном потоке
                new InputOptions { Mode = mode, Gestures = true });
            var source = new GestureInput(new GestureController(), input, null);
            return (source, commands);
        }

        /// <summary>Листание вперёд (S148, T111f3b3): команда PageNext с источником Gesture,
        /// цели нет.</summary>
        [Fact]
        public void TurnPage_Forward_SubmitsPageNextWithGestureSource()
        {
            var (source, commands) = Setup(UiMode.Game);

            source.TurnPage(1);

            var command = Assert.Single(commands);
            Assert.Equal(CommandKind.PageNext, command.Kind);
            Assert.Null(command.TargetId);
            Assert.Equal(FlowSource.Gesture, command.Source);
        }

        /// <summary>Листание назад: команда PagePrev с источником Gesture.</summary>
        [Fact]
        public void TurnPage_Backward_SubmitsPagePrevWithGestureSource()
        {
            var (source, commands) = Setup(UiMode.Game);

            source.TurnPage(-1);

            var command = Assert.Single(commands);
            Assert.Equal(CommandKind.PagePrev, command.Kind);
            Assert.Null(command.TargetId);
            Assert.Equal(FlowSource.Gesture, command.Source);
        }

        /// <summary>В отладочном оформлении команд нет (К3): в раковину ничего не уходит.</summary>
        [Fact]
        public void TurnPage_DebugMode_SubmitsNothing()
        {
            var (source, commands) = Setup(UiMode.Debug);

            source.TurnPage(1);
            source.TurnPage(-1);

            Assert.Empty(commands);
        }
    }
}
