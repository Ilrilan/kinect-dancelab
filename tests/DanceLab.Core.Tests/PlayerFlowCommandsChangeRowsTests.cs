// T111f11a: тесты ядра — новые цели, условие и строки таблицы переходов
// (specs/player/commands-change.md, разделы «Ядро: цели и условие» и «Ядро: строки»):
// строители ступени скорости и «связка N», клетка-выбор «связка N» на «Записях»,
// голосовые команды карточки записи строками таблицы, листание экранов до игры,
// ступень скорости на ступенях Play, условие RecordTypeAvailable и имена действий
// в реестрах PlayerFlow.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f11a): цели, условие и строки изменения команд.</summary>
    public class PlayerFlowCommandsChangeRowsTests
    {
        /// <summary>(а) Строитель ступени скорости: формат «0.0» инвариантной культурой;
        /// SpeedValue читает значение обратно из шага с командой Press цели Speed:1.5.</summary>
        [Fact]
        public void SpeedTargets_BuilderFormatAndValue_InvariantCulture()
        {
            Assert.Equal("Speed:0.5", Targets.Speed(0.5));
            Assert.Equal("Speed:1.0", Targets.Speed(1));
            Assert.Equal("Speed:1.5", Targets.Speed(1.5));
            Assert.Equal("Speed:2.0", Targets.Speed(2));

            var step = new FlowStep(
                PlaySteps.State(PlaySteps.WaitStartPose),
                new FlowCommand(CommandKind.Press, "Speed:1.5", FlowSource.Voice),
                PlaySteps.State(PlaySteps.WaitStartPose),
                "Speed:",
                null);
            Assert.Equal(1.5, Targets.SpeedValue(step));
        }

        /// <summary>(б) Строитель «связка N»: число после двоеточия инвариантной культурой.</summary>
        [Fact]
        public void RecordOpenType_AppendsNumberAfterColon()
        {
            Assert.Equal("Record.OpenType:5", Targets.RecordOpenType(5));
        }

        /// <summary>(в) Строка «Записей»: ключ (Press, Record.OpenType:) — клетка-выбор
        /// из двух вариантов: под условием RecordTypeAvailable ведёт на «Запись», без
        /// условия остаётся на «Записях»; действие обоих вариантов Record.OpenType:.</summary>
        [Fact]
        public void RecordsRow_OpenTypeCell_ChoiceOfTwoVariants()
        {
            var edges = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Records)][
                new FlowKey(CommandKind.Press, Targets.RecordOpenTypePrefix)];
            Assert.Equal(2, edges.Count);

            Assert.Equal(PreGameGuards.RecordTypeAvailable, edges[0].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Record), edges[0].To);
            Assert.Equal(Targets.RecordOpenTypePrefix, edges[0].Action);

            Assert.Null(edges[1].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Records), edges[1].To);
            Assert.Equal(Targets.RecordOpenTypePrefix, edges[1].Action);
        }

        /// <summary>(г) Строка «Записи»: ключ (Start, null) — три варианта в порядке
        /// таблицы контракта (предложение показа, ожидание начальной позы, отсчёт);
        /// ключи ступеней скорости, «ракурс N» и «два/один ракурс» ведут на «Запись»
        /// без условия с именами действий карточки записи.</summary>
        [Fact]
        public void RecordRow_StartCellAndVoiceCardCommands_MatchContract()
        {
            var startEdges = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Record)][
                new FlowKey(CommandKind.Start, null)];
            Assert.Equal(3, startEdges.Count);
            Assert.Equal(PreGameGuards.PreviewOfferWanted, startEdges[0].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewOffer), startEdges[0].To);
            Assert.Equal(Targets.RecordOfferPreview, startEdges[0].Action);
            Assert.Equal(PlayGuards.GateWanted, startEdges[1].Guard);
            Assert.Equal(PlaySteps.State(PlaySteps.WaitStartPose), startEdges[1].To);
            Assert.Equal(Targets.RecordStart, startEdges[1].Action);
            Assert.Null(startEdges[2].Guard);
            Assert.Equal(PlaySteps.State(PlaySteps.Countdown), startEdges[2].To);
            Assert.Equal(Targets.RecordStart, startEdges[2].Action);

            var record = FlowState.PreGame(PreGameScreen.Record);
            var cells = new (string Target, string Action)[]
            {
                (Targets.SpeedDown, Targets.SpeedDown),
                (Targets.SpeedUp, Targets.SpeedUp),
                (Targets.SpeedNormal, Targets.SpeedNormal),
                (Targets.SpeedPrefix, Targets.SpeedPrefix),
                (Targets.CameraPrefix, Targets.RecordViewAngle),
                (Targets.PauseViewsCountPrefix, Targets.RecordViewsCount),
            };
            foreach (var (target, action) in cells)
            {
                var edge = Assert.Single(PlayerFlow.Table[record][new FlowKey(CommandKind.Press, target)]);
                Assert.Null(edge.Guard);
                Assert.Equal(record, edge.To);
                Assert.Equal(action, edge.Action);
            }
        }

        /// <summary>(д) Листание экранов до игры: строки Styles, Records, Camera, Profiles,
        /// History, NextUp несут (PageNext, null) и (PagePrev, null) с целью «тот же экран»
        /// и действием PreGame.Page; строки шагов Camera.Main, Camera.Second и всех шагов
        /// Profiles несут обе клетки (копия строки экрана, T111f4a); у Settings клетки
        /// листания нет.</summary>
        [Fact]
        public void PreGamePaging_ScreensAndSteps_PageNextPrevSameScreen()
        {
            var screens = new[]
            {
                PreGameScreen.Styles,
                PreGameScreen.Records,
                PreGameScreen.Camera,
                PreGameScreen.Profiles,
                PreGameScreen.History,
                PreGameScreen.NextUp,
            };
            foreach (var screen in screens)
            {
                // цель клеток листания строк шагов — состояние экрана, не шаг
                // (строка экрана копируется в шаги с её целями, T111f4a)
                AssertPaging(FlowState.PreGame(screen), FlowState.PreGame(screen), screen.ToString());
                foreach (var step in PreGameSteps.Of(screen))
                {
                    AssertPaging(FlowState.PreGame(screen, step), FlowState.PreGame(screen), screen + "/" + step);
                }
            }

            Assert.False(
                PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Settings)]
                    .ContainsKey(new FlowKey(CommandKind.PageNext, null)),
                "Settings: клетки листания не ожидалось");
        }

        /// <summary>Обе клетки листания состояния: без условия, цель равна состоянию
        /// экрана (у строк шагов — состояние экрана, копия строки экрана, T111f4a),
        /// действие PreGame.Page.</summary>
        private static void AssertPaging(FlowState state, FlowState expectedTo, string name)
        {
            var row = PlayerFlow.Table[state];
            var next = Assert.Single(row[new FlowKey(CommandKind.PageNext, null)]);
            Assert.Null(next.Guard);
            Assert.Equal(expectedTo, next.To);
            Assert.Equal(Targets.PreGamePage, next.Action);
            var prev = Assert.Single(row[new FlowKey(CommandKind.PagePrev, null)]);
            Assert.Null(prev.Guard);
            Assert.Equal(expectedTo, prev.To);
            Assert.Equal(Targets.PreGamePage, prev.Action);
        }

        /// <summary>(е) Ступень Play: WaitStartPose, Countdown, Prepare, Playing, Preview
        /// несут (Press, Speed:) с целью «тот же шаг» и действием Speed:; Paused, PauseMenu,
        /// PauseCamera, PauseViews, Final такой клетки не имеют.</summary>
        [Fact]
        public void PlaySteps_SpeedPrefixCell_SameStepToAndAction()
        {
            foreach (var stepName in new[] { PlaySteps.WaitStartPose, PlaySteps.Countdown, PlaySteps.Prepare, PlaySteps.Playing, PlaySteps.Preview })
            {
                var state = PlaySteps.State(stepName);
                var edge = Assert.Single(
                    PlayerFlow.Table[state][new FlowKey(CommandKind.Press, Targets.SpeedPrefix)]);
                Assert.Null(edge.Guard);
                Assert.Equal(state, edge.To);
                Assert.Equal(Targets.SpeedPrefix, edge.Action);
            }

            foreach (var stepName in new[] { PlaySteps.Paused, PlaySteps.PauseMenu, PlaySteps.PauseCamera, PlaySteps.PauseViews, PlaySteps.Final })
            {
                Assert.False(
                    PlayerFlow.Table[PlaySteps.State(stepName)]
                        .ContainsKey(new FlowKey(CommandKind.Press, Targets.SpeedPrefix)),
                    stepName + ": клетки Speed: не ожидалось");
            }
        }

        /// <summary>(ж) Реестры таблицы (второго списка нет): условие RecordTypeAvailable
        /// и новые имена действий собраны из таблицы.</summary>
        [Fact]
        public void Registry_ContainsNewGuardAndActions()
        {
            Assert.Contains(PreGameGuards.RecordTypeAvailable, PlayerFlow.Guards);
            foreach (var action in new[]
            {
                Targets.PreGamePage,
                Targets.SpeedDown,
                Targets.SpeedUp,
                Targets.SpeedNormal,
                Targets.SpeedPrefix,
                Targets.RecordOpenTypePrefix,
                Targets.RecordViewAngle,
                Targets.RecordViewsCount,
            })
            {
                Assert.Contains(action, PlayerFlow.Actions);
            }
        }
    }
}
