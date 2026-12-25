// T111f4c: тесты ядра — шаги экрана Camera в таблице переходов (specs/player/
// trial-pregame-states.md, «Настройки, ряд ракурса», строки Views и Camera): таблица
// построчно; в строке экрана Camera нет Cancel и Back, есть Camera.Pick:<ракурс>;
// других шагов у экрана нет.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4c): шаги Camera.Main и Camera.Second в таблице переходов.</summary>
    public class PlayerFlowPreGameCameraStepRowsTests
    {
        private static readonly FlowState Main = PreGameSteps.State(PreGameScreen.Camera, "Main");
        private static readonly FlowState Second = PreGameSteps.State(PreGameScreen.Camera, "Second");
        private static readonly FlowState Camera = FlowState.PreGame(PreGameScreen.Camera);
        private static readonly FlowState Views = FlowState.PreGame(PreGameScreen.Views);
        private static readonly FlowState Record = FlowState.PreGame(PreGameScreen.Record);

        /// <summary>(1) Views → Press Camera.SecondRow: цель Camera.Second, действие цели.</summary>
        [Fact]
        public void ViewsRow_SecondRow_LeadsToCameraSecond()
        {
            var edge = Assert.Single(PlayerFlow.Table[Views][new FlowKey(CommandKind.Press, Targets.CameraSecondRow)]);
            Assert.Equal(Second, edge.To);
            Assert.Equal(Targets.CameraSecondRow, edge.Action);
            Assert.Null(edge.Guard);
        }

        /// <summary>(2) Camera.Second: Back и Cancel ведут в Camera.Main, действие Camera.RowBack.</summary>
        [Fact]
        public void SecondRow_BackAndCancel_LeadToMain()
        {
            foreach (var kind in new[] { CommandKind.Back, CommandKind.Cancel })
            {
                var edge = Assert.Single(PlayerFlow.Table[Second][new FlowKey(kind, null)]);
                Assert.Equal(Main, edge.To);
                Assert.Equal(Targets.CameraRowBack, edge.Action);
                Assert.Null(edge.Guard);
            }
        }

        /// <summary>(3) Camera.Main: Back и Cancel ведут на карточку записи, действие Camera.RowBack.</summary>
        [Fact]
        public void MainRow_BackAndCancel_LeadToRecord()
        {
            foreach (var kind in new[] { CommandKind.Back, CommandKind.Cancel })
            {
                var edge = Assert.Single(PlayerFlow.Table[Main][new FlowKey(kind, null)]);
                Assert.Equal(Record, edge.To);
                Assert.Equal(Targets.CameraRowBack, edge.Action);
                Assert.Null(edge.Guard);
            }
        }

        /// <summary>(4) Camera (оба шага): Press Camera.Pick:<ракурс> ведёт на карточку записи
        /// клеткой строки экрана; на обоих шагах клетка та же (копия строки экрана).</summary>
        [Fact]
        public void ScreenRow_Pick_LeadsToRecord_OnBothSteps()
        {
            var key = new FlowKey(CommandKind.Press, Targets.CameraPickPrefix);
            var screenEdge = Assert.Single(PlayerFlow.Table[Camera][key]);
            Assert.Equal(Record, screenEdge.To);
            Assert.Equal(Targets.CameraPickPrefix, screenEdge.Action);
            foreach (var step in new[] { Main, Second })
            {
                Assert.Equal(screenEdge, Assert.Single(PlayerFlow.Table[step][key]));
            }
        }

        /// <summary>(5) В строке экрана Camera нет Cancel и Back; на обоих шагах клетки Back
        /// и Cancel объявлены.</summary>
        [Fact]
        public void ScreenRow_HasNoCancelAndBack_StepsDeclareThem()
        {
            var row = PlayerFlow.Table[Camera];
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Cancel, null)), "Cancel в строке экрана Camera");
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Back, null)), "Back в строке экрана Camera");
            Assert.True(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.CameraPickPrefix)), "нет Camera.Pick");
            foreach (var step in new[] { Main, Second })
            {
                var stepRow = PlayerFlow.Table[step];
                Assert.True(stepRow.ContainsKey(new FlowKey(CommandKind.Cancel, null)), step.Name + ": нет Cancel");
                Assert.True(stepRow.ContainsKey(new FlowKey(CommandKind.Back, null)), step.Name + ": нет Back");
            }
        }

        /// <summary>(6) Других шагов у экрана нет: шаговые состояния Camera — ровно Main
        /// и Second; клетки положения второго ракурса и «Основной ›» целятся в свои шаги.</summary>
        [Fact]
        public void CameraSteps_OnlyMainAndSecond_SecondRowCellsTargetSteps()
        {
            var stepStates = new List<FlowState>();
            foreach (var state in PlayerFlow.Table.Keys)
            {
                if (state.Stage == Stage.PreGame && state.Screen == PreGameScreen.Camera
                    && !string.IsNullOrEmpty(state.Step))
                {
                    stepStates.Add(state);
                }
            }

            Assert.Equal(2, stepStates.Count);
            Assert.Contains(Main, stepStates);
            Assert.Contains(Second, stepStates);

            var secondPick = Assert.Single(PlayerFlow.Table[Second][new FlowKey(CommandKind.Press, Targets.CameraSecondPrefix)]);
            Assert.Equal(Second, secondPick.To); // положение второго ракурса: ряд остаётся открытым
            var mainButton = Assert.Single(PlayerFlow.Table[Second][new FlowKey(CommandKind.Press, Targets.CameraMain)]);
            Assert.Equal(Main, mainButton.To); // «Основной ›»: ряд второго закрывается
        }
    }
}
