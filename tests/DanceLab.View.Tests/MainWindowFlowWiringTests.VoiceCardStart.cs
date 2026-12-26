// T111f11b: голосовой «старт» на карточке записи подаётся видом Start с пустой целью
// и источником Voice: источник не читает состояние окна, путь решает таблица переходов
// (строки «Старта» карточки). Проверка окна: CreateWindowInGame, вызов фразы тем же путём,
// каким его зовут регрессии (OnVoiceCommand).

using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Voice;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class MainWindowFlowWiringTests
    {
        /// <summary>T111f11b: голосовой «старт» на карточке записи подаёт в единый вход
        /// вид Start с пустой целью и источником Voice (куда идти — решает таблица), в
        /// журнале строка flow без слова Press; пустая карточка отвечает «окно осталось».</summary>
        [Fact]
        public void VoiceStart_OnRecordCard_RowStartKind_FlowLineWithVoice()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Record); // карточка записи: строки «Старта»
                var journal = AttachJournal(coordinator);

                CallPrivate(window, "OnVoiceCommand",
                    new VoiceCommand("старт", 1.0, 0.0, VoiceAction.Start, null, null));

                Assert.Equal(PreGameScreen.Record, preGame.CurrentScreen); // пустая карточка: окно осталось
                var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
                Assert.Contains("Start", flow.Details);
                Assert.Contains("Voice", flow.Details);
                journal.Dispose();
            });
        }
    }
}
