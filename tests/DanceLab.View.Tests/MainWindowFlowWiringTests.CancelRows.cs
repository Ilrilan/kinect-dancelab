
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Voice;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class MainWindowFlowWiringTests
    {
        /// <summary>(в) Настоящая строка: на «Стилях» Cancel с источником Gesture ведёт в меню.</summary>
        [Fact]
        public void CancelRow_OnStyles_GestureLeadsToMenu()
        {
            StaRunner.Run(() =>
            {
                CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Styles);

                coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
            });
        }

        /// <summary>(г) Строка flow появляется в журнале после перехода: точный текст строки
        /// от координатора окна (PreGame.Styles → PreGame.Menu; Cancel; Gesture).</summary>
        [Fact]
        public void CancelRow_WritesFlowLineToJournal()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Styles);
                var journal = AttachJournal(coordinator);

                coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
                var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
                Assert.Equal("PreGame.Styles → PreGame.Menu; Cancel; Gesture", flow.Details);
                journal.Dispose();
            });
        }
    }
}
