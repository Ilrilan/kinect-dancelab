// T111f4k3b: голосовой «старт» на карточке записи идёт строкой таблицы переходов:
// переходник VoiceInput подаёт в единый вход Press цели Record:Start с источником Voice,
// окно больше не ловит фразу старым маршрутом (LegacyVoiceCommand). Проверка окна:
// CreateWindowInGame, вызов фразы тем же путём, каким его зовут регрессии (OnVoiceCommand).

using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Voice;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class MainWindowFlowWiringTests
    {
        /// <summary>T111f4k3b: голосовой «старт» на карточке записи подаёт в единый вход
        /// Press цели Record:Start с источником Voice (куда идти — решает таблица), в
        /// журнале строка flow; пустая карточка отвечает «окно осталось», фразу прежний
        /// маршрут окна не ловит.</summary>
        [Fact]
        public void VoiceStart_OnRecordCard_RowPressRecordStart_FlowLineWithVoice()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Record); // карточка записи: строка Press цели Record:Start
                var journal = AttachJournal(coordinator);

                CallPrivate(window, "OnVoiceCommand",
                    new VoiceCommand("старт", 1.0, 0.0, VoiceAction.Start, null, null));

                Assert.Equal(PreGameScreen.Record, preGame.CurrentScreen); // пустая карточка: окно осталось
                var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
                Assert.Contains("Press", flow.Details);
                Assert.Contains("Record.Start", flow.Details);
                Assert.Contains("Voice", flow.Details);
                journal.Dispose();
            });
        }
    }
}
