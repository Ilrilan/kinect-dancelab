// T111f11b: голосовое «назад» и листание до игры идут через общий вход: VoiceInput переводит
// фразу таблицей соответствия (Back, PageNext/PagePrev, источник Voice), жест листает командой
// через gestureInput.TurnPage (источник Gesture); путь решает таблица переходов, где строки
// нет — строки flow нет. Регистрации действий новых строк таблицы («связка N», скорость,
// ракурс, число ракурсов, листание) и условия RecordTypeAvailable стоят в окне.
// Проверка окна: CreateWindowInGame, AttachJournal, CallPrivate, ParseAll.

using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Player;
using DanceLab.Voice;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class MainWindowFlowWiringTests
    {
        /// <summary>(а) Экран «Записи»: голосовое «назад» даёт строку flow с Back и Voice
        /// и ведёт на «Стиль», как кнопка «‹ Назад» шапки (S1).</summary>
        [Fact]
        public void VoiceBack_OnRecords_RowBackToStyles_FlowLineWithVoice()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Records);
                var journal = AttachJournal(coordinator);

                CallPrivate(window, "OnVoiceCommand",
                    new VoiceCommand("назад", 1.0, 0.0, VoiceAction.Back, null, null));

                Assert.Equal(PreGameScreen.Styles, preGame.CurrentScreen); // «назад» ведёт к записям стиля (S145)
                var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
                Assert.Contains("Back", flow.Details);
                Assert.Contains("Voice", flow.Details);
                journal.Dispose();
            });
        }

        /// <summary>(б) Экран «Настройки»: голосовое «назад» ведёт на Menu, как «‹ Назад» шапки.</summary>
        [Fact]
        public void VoiceBack_OnSettings_LeadsToMenu()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Settings);
                var journal = AttachJournal(coordinator);

                CallPrivate(window, "OnVoiceCommand",
                    new VoiceCommand("назад", 1.0, 0.0, VoiceAction.Back, null, null));

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen); // выход из настроек в меню
                Assert.Contains("Back", Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow")).Details);
                journal.Dispose();
            });
        }

        /// <summary>(в) Экран Menu: строки Back нет, голосовое «назад» строки flow не даёт
        /// и окно не двигает (S1).</summary>
        [Fact]
        public void VoiceBack_OnMenu_NoFlowLine_WindowStays()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Menu);
                var journal = AttachJournal(coordinator);

                CallPrivate(window, "OnVoiceCommand",
                    new VoiceCommand("назад", 1.0, 0.0, VoiceAction.Back, null, null));

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen); // на входе и в меню «назад» ничего не делает
                Assert.Empty(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
                journal.Dispose();
            });
        }

        /// <summary>(г) Листание командой (S4): gestureInput.TurnPage на «Стиле» даёт строку
        /// flow с PageNext и источником Gesture; при одной странице сверки нет, строка
        /// всё равно пишется.</summary>
        [Fact]
        public void GestureTurnPage_OnStyles_FlowLinePageNextWithGesture()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Styles);
                var journal = AttachJournal(coordinator);

                window.gestureInput.TurnPage(1); // листание командой через общий вход (T111f11b)

                Assert.Equal(PreGameScreen.Styles, preGame.CurrentScreen); // одна страница: экран тот же
                var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
                Assert.Contains("PageNext", flow.Details);
                Assert.Contains("Gesture", flow.Details);
                journal.Dispose();
            });
        }

        /// <summary>(д) Регистрации действий новых строк таблицы (T111f11a, T111f11b)
        /// и условия «связки N» стоят в реестрах окна.</summary>
        [Fact]
        public void NewRowActions_AndRecordTypeAvailable_AreRegistered()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out _, out _, out _);

                Assert.True(window.actions.IsRegistered(Targets.SpeedDown));
                Assert.True(window.actions.IsRegistered(Targets.SpeedUp));
                Assert.True(window.actions.IsRegistered(Targets.SpeedNormal));
                Assert.True(window.actions.IsRegistered(Targets.SpeedPrefix));
                Assert.True(window.actions.IsRegistered(Targets.RecordOpenTypePrefix));
                Assert.True(window.actions.IsRegistered(Targets.RecordViewAngle));
                Assert.True(window.actions.IsRegistered(Targets.RecordViewsCount));
                Assert.True(window.actions.IsRegistered(Targets.PreGamePage));
                Assert.True(window.guards.IsRegistered(PreGameGuards.RecordTypeAvailable));
            });
        }
    }
}
