
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Controls;
using DanceLab.Core.Flow;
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
    }
}
