// T111f4h: тесты ядра — строки старта попытки семейства Record
// (specs/player/trial-pregame-states.md, «Записи и показ (старт попытки)»): клетки
// «Старт», «Посмотреть», «Сразу танцевать» и «Танцевать» после показа — варианты по
// таблице контракта: условие, цель-состояние и действие в порядке строк; «Танцевать»
// меню ведёт в Styles с действием Record.OpenStyles («Record.Dance» отдано строкам
// попытки); клеток-мостов пути с целями старта попытки в таблице нет.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4h): строки старта попытки.</summary>
    public class PlayerFlowPreGameRecordStartRowsTests
    {
        /// <summary>Ожидаемые варианты клеток старта попытки: экран, цель клетки, условие,
        /// цель-состояние, действие — буквально по таблице контракта, в порядке строк.</summary>
        private static (PreGameScreen Screen, string Target, string? Guard, FlowState To, string Action)[] ExpectedVariants()
        {
            var waitStartPose = PlaySteps.State(PlaySteps.WaitStartPose);
            var countdown = PlaySteps.State(PlaySteps.Countdown);
            var preview = PlaySteps.State(PlaySteps.Preview);
            return new (PreGameScreen, string, string?, FlowState, string)[]
            {
                (PreGameScreen.Record, Targets.RecordStart, PreGameGuards.PreviewOfferWanted, FlowState.PreGame(PreGameScreen.PreviewOffer), Targets.RecordOfferPreview),
                (PreGameScreen.Record, Targets.RecordStart, PlayGuards.GateWanted, waitStartPose, Targets.RecordStart),
                (PreGameScreen.Record, Targets.RecordStart, null, countdown, Targets.RecordStart),
                (PreGameScreen.PreviewOffer, Targets.PreviewWatch, null, preview, Targets.RecordWatch),
                (PreGameScreen.PreviewOffer, Targets.PreviewDance, PlayGuards.GateWanted, waitStartPose, Targets.RecordDance),
                (PreGameScreen.PreviewOffer, Targets.PreviewDance, null, countdown, Targets.RecordDance),
                (PreGameScreen.PreviewDone, Targets.PreviewDoneDance, PlayGuards.GateWanted, waitStartPose, Targets.RecordDance),
                (PreGameScreen.PreviewDone, Targets.PreviewDoneDance, null, countdown, Targets.RecordDance),
            };
        }

        /// <summary>(1) Варианты клеток старта попытки в порядке таблицы контракта:
        /// у каждой клетки ровно столько вариантов, сколько строк в таблице, условие,
        /// цель-состояние и действие каждого варианта на своём месте.</summary>
        [Fact]
        public void StartRows_VariantsInOrder_MatchContractTable()
        {
            var seen = new Dictionary<(PreGameScreen Screen, string Target), int>();
            foreach (var (screen, target, guard, to, action) in ExpectedVariants())
            {
                var row = PlayerFlow.Table[FlowState.PreGame(screen)];
                var key = new FlowKey(CommandKind.Press, target);
                Assert.True(row.ContainsKey(key), screen + ": нет клетки " + target);
                seen.TryGetValue((screen, target), out var index);
                var edges = row[key];
                Assert.True(index < edges.Count, screen + ", " + target + ": вариантов меньше ожидаемого");
                var edge = edges[index];
                Assert.Equal(guard, edge.Guard);
                Assert.Equal(to, edge.To);
                Assert.Equal(action, edge.Action);
                seen[(screen, target)] = index + 1;
            }

            foreach (var pair in seen)
            {
                var edges = PlayerFlow.Table[FlowState.PreGame(pair.Key.Screen)][
                    new FlowKey(CommandKind.Press, pair.Key.Target)];
                Assert.Equal(pair.Value, edges.Count);
            }
        }

        /// <summary>(2) «Танцевать» меню: безусловная строка ведёт в Styles с действием
        /// Record.OpenStyles (T111f4h: имя «Record.Dance» отдано строкам попытки).</summary>
        [Fact]
        public void MenuDanceRow_LeadsToStyles_WithOpenStylesAction()
        {
            var edges = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Menu)][
                new FlowKey(CommandKind.Press, Targets.RecordDance)];
            var edge = Assert.Single(edges);

            Assert.Null(edge.Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Styles), edge.To);
            Assert.Equal(Targets.RecordOpenStyles, edge.Action);
        }

        /// <summary>(3) Мостов пути с целями старта попытки в таблице нет (T111f4h:
        /// BridgeCell сняты, старт попытки ведут строки с вариантами).</summary>
        [Fact]
        public void StartTargets_NoBridgeCells()
        {
            foreach (var target in new[] { Targets.RecordStart, Targets.PreviewWatch, Targets.PreviewDance, Targets.PreviewDoneDance })
            {
                foreach (var stateRow in PlayerFlow.Table)
                {
                    if (stateRow.Key.Stage != Stage.PreGame)
                    {
                        continue;
                    }

                    var key = new FlowKey(CommandKind.Press, target);
                    if (!stateRow.Value.ContainsKey(key))
                    {
                        continue;
                    }

                    foreach (var edge in stateRow.Value[key])
                    {
                        Assert.False(edge.Bridge, "мост не снят: " + stateRow.Key.Name + ", " + target);
                    }
                }
            }
        }
    }
}
