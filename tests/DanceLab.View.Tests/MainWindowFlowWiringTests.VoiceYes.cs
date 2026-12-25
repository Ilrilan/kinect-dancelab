
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Voice;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class MainWindowFlowWiringTests
    {
        /// <summary>(з) T111f2b3: голосовое «да» на входе с вопросом «Играем вдвоём?» —
        /// прямой вызов OnVoiceCommand (тем же, каким зовут регрессии) исполняет действие
        /// «да» (вход в режим вдвоём), в журнале строка flow с источником Voice.</summary>
        [Fact]
        public void VoiceYes_OnLoginWithHeadAnswer_InvokesYesAction_FlowLineWithVoice()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Login);
                preGame.SetDuoConfirmOffer(true); // вопрос «Играем вдвоём?»: HeadAnswer = (Confirm, Decline)
                Assert.True(preGame.HasHeadAnswer, "вопрос входа поставил ответ головой");
                var journal = AttachJournal(coordinator);

                CallPrivate(window, "OnVoiceCommand",
                    new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));

                Assert.True(preGame.LoginDuoMode, "голосовое «да» зовёт действие «да» вопроса");
                var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
                Assert.Contains("Voice", flow.Details);
                journal.Dispose();
            });
        }

        /// <summary>T111f4b3: голосовое «да» на входе идёт настоящей строкой таблицы
        /// (Login, Confirm, LegacyHeadYes) без вопроса «Играем вдвоём?»: окно на экране
        /// Login в состоянии соло, ритуал Done, совпадение профиля «Это я» (S121);
        /// Confirm с источником Voice исполняет «да» — LoginAccepted и вход как текущий
        /// профиль (после входа открывается главное меню, S140).</summary>
        [Fact]
        public void VoiceYes_OnLoginProfileMatch_RowLegacyHeadYes_EntersAsCurrentProfile()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Login);
                // соло, ритуал завершён, узнанный профиль: вопрос «Это я» с одним «да» (S121)
                var profile = UserProfile.Create("Аня", "#7FD3FF", DateTime.UtcNow);
                preGame.SetRitual(new RitualState(RitualPhase.Done, 3, 1.0, null, null, true),
                    new ProfileMatch(profile, 0.99), string.Empty);
                // совпадение знает и окно: иначе вход ушёл бы в меню без профиля (S60, S61)
                typeof(MainWindow).GetField("ritualMatch", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .SetValue(window, new ProfileMatch(profile, 0.99));
                Assert.True(preGame.HasHeadAnswer, "вопрос входа поставил ответ головой");

                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Voice));

                // T111f4 (шаг второй): вопрос «Это я» ведёт строкой шага узнанного профиля
                // (действие Login.ThisIsMe, вход как текущий профиль), событие LoginAccepted
                // поднимает кнопка «Это я» вида; исход голосового «да» — главное меню (S140).
                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
            });
        }
    }
}
