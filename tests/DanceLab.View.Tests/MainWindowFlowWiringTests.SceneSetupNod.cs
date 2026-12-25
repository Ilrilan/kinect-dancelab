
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
                var type = typeof(MainWindow);
                const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
                type.GetField("sceneSetupActive", Private)!.SetValue(window, true);
                var stageField = type.GetField("sceneSetupStage", Private)!;
                stageField.SetValue(window, Enum.Parse(stageField.FieldType, "AccuracyLow"));
                type.GetField("sceneSetupClock", Private)!.SetValue(window, 0.0);
                type.GetField("sceneSetupAccuracyLowOpenedAt", Private)!.SetValue(window, 0.0);
                var journal = AttachJournal(coordinator);

                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));
                Assert.Equal("AccuracyLow", type.GetField("sceneSetupStage", Private)!.GetValue(window)!.ToString());
                var lines = ParseAll(journal.Path);
                Assert.Contains(
                    "отказано: AccuracyLowNodAllowed",
                    lines[lines.Length - 1].Details); // новая строка отказа в журнале (T111f4d)

                type.GetField("sceneSetupClock", Private)!.SetValue(window, 2.0); // задержка истекла
                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));
                Assert.Equal("Ready", type.GetField("sceneSetupStage", Private)!.GetValue(window)!.ToString());

                stageField.SetValue(window, Enum.Parse(stageField.FieldType, "AccuracyLow")); // шаг открыт заново
                type.GetField("sceneSetupClock", Private)!.SetValue(window, 0.0);
                type.GetField("sceneSetupAccuracyLowOpenedAt", Private)!.SetValue(window, 0.0);
                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Voice));
                Assert.Equal("Ready", type.GetField("sceneSetupStage", Private)!.GetValue(window)!.ToString());
                journal.Dispose();
            });
        }
    }
}
