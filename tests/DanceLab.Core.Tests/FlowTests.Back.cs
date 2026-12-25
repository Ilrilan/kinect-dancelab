using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class FlowTests
    {
        /// <summary>Цели строк Back с безусловным выходом — буквально по переключателю GoBack()
        /// (arch-facts-press.md, раздел C); условные выходы (Camera, Profiles, ProfileEdit) в
        /// списке нет — они мосты (T111f2c1).</summary>
        private static readonly IReadOnlyDictionary<PreGameScreen, FlowState> BackTargets =
            new Dictionary<PreGameScreen, FlowState>
        {
            [PreGameScreen.Styles] = FlowState.PreGame(PreGameScreen.Menu),
            [PreGameScreen.SceneCheck] = FlowState.PreGame(PreGameScreen.Menu),
            [PreGameScreen.SceneParams] = FlowState.PreGame(PreGameScreen.Menu),
            [PreGameScreen.Settings] = FlowState.PreGame(PreGameScreen.Menu),
            [PreGameScreen.SceneSetup] = FlowState.PreGame(PreGameScreen.Menu),
            [PreGameScreen.Scene3d] = FlowState.PreGame(PreGameScreen.Menu),
            [PreGameScreen.Stub] = FlowState.PreGame(PreGameScreen.Menu),
            [PreGameScreen.Tutorial] = FlowState.PreGame(PreGameScreen.Menu),
            [PreGameScreen.Records] = FlowState.PreGame(PreGameScreen.Styles),
            [PreGameScreen.Record] = FlowState.PreGame(PreGameScreen.Records),
            // T111f4: Back «Ракурсов эталона» ведёт на шаг основного ряда (specs/player/
            // trial-pregame-states.md, «Настройки, ряд ракурса»)
            [PreGameScreen.Views] = PreGameSteps.State(PreGameScreen.Camera, "Main"),
            [PreGameScreen.Profile] = FlowState.PreGame(PreGameScreen.Profiles),
            [PreGameScreen.ProfileColours] = FlowState.PreGame(PreGameScreen.ProfileEdit),
            [PreGameScreen.ProfileDelete] = FlowState.PreGame(PreGameScreen.Profile),
            [PreGameScreen.History] = FlowState.PreGame(PreGameScreen.Profile),
            [PreGameScreen.NextUp] = FlowState.PreGame(PreGameScreen.Profile),
            [PreGameScreen.Measures] = FlowState.PreGame(PreGameScreen.Profile),
            [PreGameScreen.PreviewOffer] = FlowState.PreGame(PreGameScreen.Record),
            [PreGameScreen.PreviewDone] = FlowState.PreGame(PreGameScreen.Record),
        };

        /// <summary>(14, в T111f2c1) Строки Back — по переключателю GoBack() шапки: у
        /// экранов из BackTargets безусловный выход HeaderBack на цель переключателя; у
        /// остальных экранов со строкой Back выход условный — мост Legacy с целью «то же
        /// состояние»; набор экранов условных выходов равен «Back:»-строкам старых мостов
        /// файла-снимка (T111f4b4); строка Back экрана Camera объявлена на шагах (T111f4c),
        /// у строки экрана её нет.</summary>
        [Fact]
        public void BackRows_UnconditionalHeaderBackByGoBack_ConditionalAreLegacyBridges()
        {
            var backScreens = new HashSet<PreGameScreen>();
            var legacyBackScreens = new HashSet<PreGameScreen>();
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (stateRow.Key.Stage != Stage.PreGame
                    || !string.IsNullOrEmpty(stateRow.Key.Step) // шаги — копии строк экрана (T111f4a)
                    || !stateRow.Value.TryGetValue(new FlowKey(CommandKind.Back, null), out var edges))
                {
                    continue;
                }

                backScreens.Add(stateRow.Key.Screen);
                foreach (var edge in edges)
                {
                    if (BackTargets.TryGetValue(stateRow.Key.Screen, out var target))
                    {
                        Assert.Equal("HeaderBack", edge.Action);
                        Assert.Equal(target, edge.To);
                    }
                    else
                    {
                        legacyBackScreens.Add(stateRow.Key.Screen);
                        Assert.True(
                            edge.Action.StartsWith("Legacy", StringComparison.Ordinal),
                            "условный Back без моста: " + stateRow.Key.Name + ", " + edge.Action);
                        Assert.Equal(stateRow.Key, edge.To);
                    }
                }
            }

            var snapshotBackScreens = new HashSet<PreGameScreen>();
            foreach (var row in PlayerFlowTableSnapshot.LegacyRows())
            {
                if (row.Kind == CommandKind.Back)
                {
                    snapshotBackScreens.Add(row.Screen);
                }
            }

            Assert.True(
                snapshotBackScreens.SetEquals(legacyBackScreens),
                "условные выходы Back разошлись со старыми мостами снимка");

            var expectedBackScreens = new HashSet<PreGameScreen>(BackTargets.Keys);
            foreach (var screen in legacyBackScreens)
            {
                expectedBackScreens.Add(screen);
            }

            Assert.True(
                expectedBackScreens.SetEquals(backScreens),
                "экраны со строкой Back разошлись с раскладкой шапки и старыми мостами");
        }

        /// <summary>(15) ProfileBack остался только строками Cancel (экран Profile и четыре
        /// его подвэкрана — клеточный пин семьи Profile, T111f4b4: часть 1), CardBack —
        /// строками Cancel экранов показа (строки Cancel не менялись); перечень снятых
        /// прежних имён удалён, история живёт в git.</summary>
        [Fact]
        public void OldBackActionNames_GoneFromTable_ProfileBackOnlyOnCancelRows()
        {
            var profileBackRows = 0;
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (!string.IsNullOrEmpty(stateRow.Key.Step))
                {
                    continue; // шаги — копии строк экрана (T111f4a)
                }

                foreach (var pair in stateRow.Value)
                {
                    if (pair.Value[0].Action != "ProfileBack")
                    {
                        continue;
                    }

                    profileBackRows++;
                    Assert.Equal(CommandKind.Cancel, pair.Key.Kind);
                }
            }

            Assert.Equal(5, profileBackRows); // Cancel: Profile, ProfileDelete, History, NextUp, Measures
            Assert.Equal(
                "ProfileBack",
                PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Profile)][new FlowKey(CommandKind.Cancel, null)][0].Action);
            Assert.Equal(
                "CardBack",
                PlayerFlow.Table[FlowState.PreGame(PreGameScreen.PreviewOffer)][new FlowKey(CommandKind.Cancel, null)][0].Action);
        }
    }
}
