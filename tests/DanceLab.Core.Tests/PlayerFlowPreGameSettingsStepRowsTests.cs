// T111f4c: тесты ядра — строки шагов экрана настроек (specs/player/trial-pregame-states.md,
// «Настройки, ряд ракурса», строки Settings): таблица построчно; в строке экрана Settings
// есть Cancel (Menu, ShowMenu) и Back (Menu, HeaderBack) и нет клеток страниц; других
// шагов у экрана нет. Образец обращения к таблице — PlayerFlowPreGameMiscRowsTests.cs.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4c): строки шагов экрана настроек в таблице.</summary>
    public class PlayerFlowPreGameSettingsStepRowsTests
    {
        private static FlowState Step(string step)
        {
            return FlowState.PreGame(PreGameScreen.Settings, step);
        }

        /// <summary>Клетка строки шага: ключ (Press, цель), единственный вариант строки.</summary>
        private static FlowEdge SingleEdge(FlowState state, string target)
        {
            Assert.True(
                PlayerFlow.Table.TryGetValue(state, out var row),
                "Нет строки таблицы: " + state.Name);
            Assert.True(row.ContainsKey(new FlowKey(CommandKind.Press, target)), "Нет клетки цели: " + target);
            return Assert.Single(row[new FlowKey(CommandKind.Press, target)]);
        }

        /// <summary>(1) Шаг Hold: «›» ведёт на шаг Methods с действием Settings.MethodsPage;
        /// «−»/«+» (Settings.HoldStep:) остаются на шаге Hold с прежним действием (цель-имя).</summary>
        [Fact]
        public void HoldStep_RowsPerTable()
        {
            var hold = Step("Hold");

            var methodsPage = SingleEdge(hold, Targets.SettingsMethodsPage);
            Assert.Equal(Step("Methods"), methodsPage.To);
            Assert.Equal(Targets.SettingsMethodsPage, methodsPage.Action);
            Assert.Null(methodsPage.Guard);

            var holdStep = SingleEdge(hold, Targets.SettingsHoldStepPrefix);
            Assert.Equal(hold, holdStep.To);
            Assert.Equal(Targets.SettingsHoldStepPrefix, holdStep.Action);
            Assert.Null(holdStep.Guard);
        }

        /// <summary>(2) Шаг Methods: «‹» ведёт на шаг Hold с действием Settings.HoldPage;
        /// включатели (Settings.MethodToggle:) остаются на шаге Methods с прежним действием.</summary>
        [Fact]
        public void MethodsStep_RowsPerTable()
        {
            var methods = Step("Methods");

            var holdPage = SingleEdge(methods, Targets.SettingsHoldPage);
            Assert.Equal(Step("Hold"), holdPage.To);
            Assert.Equal(Targets.SettingsHoldPage, holdPage.Action);
            Assert.Null(holdPage.Guard);

            var methodToggle = SingleEdge(methods, Targets.SettingsMethodTogglePrefix);
            Assert.Equal(methods, methodToggle.To);
            Assert.Equal(Targets.SettingsMethodTogglePrefix, methodToggle.Action);
            Assert.Null(methodToggle.Guard);
        }

        /// <summary>(3) Строка экрана Settings: Cancel ведёт в Menu (ShowMenu), Back ведёт
        /// в Menu (HeaderBack), клеток страниц Press на экране нет (оба шага действуют).</summary>
        [Fact]
        public void ScreenRow_HasCancelAndBack_NoPageCells()
        {
            var screen = FlowState.PreGame(PreGameScreen.Settings);
            Assert.True(
                PlayerFlow.Table.TryGetValue(screen, out var row),
                "Нет строки таблицы: " + screen.Name);

            var cancel = Assert.Single(row[new FlowKey(CommandKind.Cancel, null)]);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), cancel.To);
            Assert.Equal("ShowMenu", cancel.Action);

            var back = Assert.Single(row[new FlowKey(CommandKind.Back, null)]);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), back.To);
            Assert.Equal("HeaderBack", back.Action);

            foreach (var target in new[]
                     {
                         Targets.SettingsMethodsPage,
                         Targets.SettingsHoldPage,
                         Targets.SettingsHoldStepPrefix,
                         Targets.SettingsMethodTogglePrefix,
                     })
            {
                Assert.False(row.ContainsKey(new FlowKey(CommandKind.Press, target)), "Клетка на экране: " + target);
            }
        }

        /// <summary>(4) Других шагов у экрана нет: шаги Settings — Hold и Methods; в таблице
        /// нет состояний Settings с другим шагом.</summary>
        [Fact]
        public void Settings_HasExactlyTwoSteps()
        {
            Assert.Equal(new[] { "Hold", "Methods" }, PreGameSteps.Of(PreGameScreen.Settings));

            var states = new HashSet<string>();
            foreach (var state in PlayerFlow.Table.Keys)
            {
                if (state.Stage == Stage.PreGame && state.Screen == PreGameScreen.Settings)
                {
                    states.Add(state.Step);
                }
            }

            Assert.Equal(new HashSet<string> { string.Empty, "Hold", "Methods" }, states);
        }
    }
}
