// T111f8tf1: выделено из PlayerFlowPreGameLoginStepRowsTests.cs (файл перерос норму 200 строк
// кода после T111f4k2): факт о Confirm и Cancel строк шагов входа без вдвоём
// (specs/player/trial-pregame-states.md, таблица «Вход (экран Login)»); тело перенесено
// слово в слово, помощник Step продублирован закрытой копией (в исходном файле им пользуются
// другие факты).

namespace DanceLab.Core.Tests
{
    using System.Linq;
    using DanceLab.Core.Flow;
    using Xunit;

    /// <summary>Ядро, Flow (T111f8tf1): Confirm и Cancel строк шагов Counting и Question
    /// на экране входа.</summary>
    public class PlayerFlowPreGameLoginConfirmRowsTests
    {
        private static FlowState Step(string step)
        {
            return PreGameSteps.State(PreGameScreen.Login, step);
        }

        /// <summary>(11) Кивок и покачивание на вопросе «Играем вдвоём?» идут строками шагов
        /// (T111f4k2): на Counting и Question клетка Confirm ведёт на шаг Duo с действием
        /// Duo.Confirm при условии DuoConfirmOffer, клетка Cancel — на шаг Counting с
        /// действием Duo.Decline при том же условии; обе клетки объявлены раньше клетки
        /// события (ключ события добавлен сборщиком последним).</summary>
        [Fact]
        public void CountingAndQuestion_HeadRows_DuoConfirmOfferBeforeOutcome()
        {
            foreach (var step in new[] { "Counting", "Question" })
            {
                var row = PlayerFlow.Table[Step(step)];
                var confirm = Assert.Single(row[new FlowKey(CommandKind.Confirm, null)]);
                Assert.Equal(PreGameGuards.DuoConfirmOffer, confirm.Guard);
                Assert.Equal(Step("Duo"), confirm.To);
                Assert.Equal(Targets.DuoConfirm, confirm.Action);
                var cancel = Assert.Single(row[new FlowKey(CommandKind.Cancel, null)]);
                Assert.Equal(PreGameGuards.DuoConfirmOffer, cancel.Guard);
                Assert.Equal(Step("Counting"), cancel.To);
                Assert.Equal(Targets.DuoDecline, cancel.Action);
                Assert.Equal(new FlowKey(CommandKind.LoginOutcome, null), row.Keys.Last());
            }
        }
    }
}
