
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
        /// <summary>(б, T111f4d, часть a) Строка с условием настройки сцены: ранний кивок
        /// на шаге «Точность низка» (первые полторы секунды) даёт строку отказа, окно
        /// остаётся на шаге; после задержки кивок ведёт на готовность; голосовое «да»
        /// задержки не имеет (S130, T110af3b). Отличие от прежнего поведения: раньше
        /// ранний кивок проходил молча (specs/player/trial-pregame-states.md,
        /// «Отличия от поведения»). Прежний факт о мосте LegacyHeadYes на входе снят
        /// вместе с мостом настройки: различие голоса и раннего кивка живёт в условии.</summary>
        [Fact]
        public void AccuracyLowNodAllowed_GestureWithinDelayDenied_VoiceConfirms()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.SceneSetup);
                window.sceneSetupState.SceneSetupActive = true;
                window.sceneSetupState.Stage = (SceneSetupStage)Enum.Parse(typeof(SceneSetupStage), "AccuracyLow");
                window.sceneSetupState.SceneSetupClock = 0.0;
                window.sceneSetupState.SceneSetupAccuracyLowOpenedAt = 0.0;
                var journal = AttachJournal(coordinator);

                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));
                Assert.Equal("AccuracyLow", window.sceneSetupState.Stage!.ToString());
                var lines = ParseAll(journal.Path);
                Assert.Contains(
                    "отказано: AccuracyLowNodAllowed",
                    lines[lines.Length - 1].Details); // новая строка отказа в журнале (T111f4d)

                window.sceneSetupState.SceneSetupClock = 2.0; // задержка истекла
                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));
                Assert.Equal("Ready", window.sceneSetupState.Stage!.ToString());

                window.sceneSetupState.Stage = (SceneSetupStage)Enum.Parse(typeof(SceneSetupStage), "AccuracyLow"); // шаг открыт заново
                window.sceneSetupState.SceneSetupClock = 0.0;
                window.sceneSetupState.SceneSetupAccuracyLowOpenedAt = 0.0;
                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Voice));
                Assert.Equal("Ready", window.sceneSetupState.Stage!.ToString());
                journal.Dispose();
            });
        }
    }
}
