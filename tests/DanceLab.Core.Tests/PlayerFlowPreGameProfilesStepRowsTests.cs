// T111f4: тесты ядра — шаги экрана Profiles в таблице переходов (specs/player/
// trial-pregame-states.md, «Профили и редактор»): ProfilesReturn даёт константу всем
// экранам вне поддерева профилей, кроме Login, все имена различны и названы таблицей;
// на шаге Plain закрытие (Back, Cancel, Press Profile.Close) ведёт по одному условному
// варианту на каждый экран возврата, «Новый профиль» и карточка игрока ведут в редактор
// и на карточку; FromLogin и DuoSlot закрываются на вход, Remeasure — на карточку
// профиля, «Новый профиль» ведёт в редактор создания из списка (поправка 08:51);
// у строки экрана Profiles без шага осталась только плашка.

using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4): строки шагов экрана Profiles в таблице.</summary>
    public class PlayerFlowPreGameProfilesStepRowsTests
    {
        private static FlowState Pre(PreGameScreen screen)
        {
            return FlowState.PreGame(screen);
        }

        /// <summary>Экраны возврата списка: вне поддерева профилей, кроме Login.</summary>
        private static readonly PreGameScreen[] ReturnScreens =
        {
            PreGameScreen.Menu, PreGameScreen.Styles, PreGameScreen.Records, PreGameScreen.Record,
            PreGameScreen.Camera, PreGameScreen.Views, PreGameScreen.PreviewOffer, PreGameScreen.PreviewDone,
            PreGameScreen.Tutorial, PreGameScreen.SceneCheck, PreGameScreen.SceneParams,
            PreGameScreen.SceneSetup, PreGameScreen.Scene3d, PreGameScreen.Settings, PreGameScreen.Stub,
        };

        private static IReadOnlyList<FlowEdge> Cell(FlowState state, CommandKind kind, string? target)
        {
            return PlayerFlow.Table[state][new FlowKey(kind, target)];
        }

        /// <summary>(1) ProfilesReturn даёт константу всем экранам, кроме восьми экранов
        /// поддерева профилей и Login; имена различны и входят в GuardNames.All()
        /// (общий инвариант: каждая константа условий названа таблицей).</summary>
        [Fact]
        public void ProfilesReturn_CoversEveryScreenOutsideProfileSubtree()
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                var expected = ReturnScreens.Contains(screen) ? "ProfilesReturn" + screen : null;
                Assert.Equal(expected, PreGameGuards.ProfilesReturn(screen));
                if (expected != null)
                {
                    names.Add(expected);
                }
            }

            Assert.Equal(15, names.Count);
            var all = GuardNames.All();
            foreach (var name in names)
            {
                Assert.True(all.Contains(name), name + " не в GuardNames.All()");
            }
        }

        /// <summary>(2) Шаг Plain: у Cancel, Back и Press Profile.Close по пятнадцать
        /// вариантов в порядке перечисления PreGameScreen, у каждого условие, цель и
        /// действие как в контракте.</summary>
        [Fact]
        public void PlainStep_CloseLeadsBackToReturnScreen_WithPerScreenGuard()
        {
            var state = PreGameSteps.State(PreGameScreen.Profiles, "Plain");
            foreach (var kind in new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.Press })
            {
                var target = kind == CommandKind.Press ? Targets.ProfileClose : null;
                var edges = Cell(state, kind, target);
                Assert.Equal(ReturnScreens.Length, edges.Count);
                for (var i = 0; i < ReturnScreens.Length; i++)
                {
                    Assert.Equal("ProfilesReturn" + ReturnScreens[i], edges[i].Guard);
                    Assert.Equal(Pre(ReturnScreens[i]), edges[i].To);
                    Assert.Equal(Targets.ProfileClose, edges[i].Action);
                }
            }
        }

        /// <summary>(2b) Шаг Plain: New и Card ведут в редактор создания из списка и на
        /// карточку профиля, без условий.</summary>
        [Fact]
        public void PlainStep_NewAndCard_LeadToEditorAndCardWithoutGuard()
        {
            var state = PreGameSteps.State(PreGameScreen.Profiles, "Plain");
            var newEdge = Assert.Single(Cell(state, CommandKind.Press, Targets.ProfileNew));
            Assert.Equal(PreGameSteps.State(PreGameScreen.ProfileEdit, "NewFromList"), newEdge.To);
            Assert.Equal(Targets.ProfileNew, newEdge.Action);
            Assert.Null(newEdge.Guard);

            var cardEdge = Assert.Single(Cell(state, CommandKind.Press, Targets.ProfileCardPrefix));
            Assert.Equal(PreGameSteps.State(PreGameScreen.Profile, "Plain"), cardEdge.To);
            Assert.Equal(Targets.ProfileCardPrefix, cardEdge.Action);
            Assert.Null(cardEdge.Guard);
        }

        /// <summary>(3) Шаги FromLogin и DuoSlot: закрытие одним безусловным вариантом
        /// на Login; New как на Plain, Card на карточку профиля (DuoSlot — с шагом места).</summary>
        [Fact]
        public void FromLoginAndDuoSlot_CloseUnconditionallyOnLogin()
        {
            var fromLogin = PreGameSteps.State(PreGameScreen.Profiles, "FromLogin");
            foreach (var kind in new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.Press })
            {
                var edge = Assert.Single(Cell(fromLogin, kind, kind == CommandKind.Press ? Targets.ProfileClose : null));
                Assert.Null(edge.Guard);
                Assert.Equal(Pre(PreGameScreen.Login), edge.To);
                Assert.Equal(Targets.ProfileClose, edge.Action);
            }

            Assert.Equal(PreGameSteps.State(PreGameScreen.ProfileEdit, "NewFromList"),
                Assert.Single(Cell(fromLogin, CommandKind.Press, Targets.ProfileNew)).To);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Profile, "Plain"),
                Assert.Single(Cell(fromLogin, CommandKind.Press, Targets.ProfileCardPrefix)).To);

            var duo = PreGameSteps.State(PreGameScreen.Profiles, "DuoSlot");
            foreach (var kind in new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.Press })
            {
                var edge = Assert.Single(Cell(duo, kind, kind == CommandKind.Press ? Targets.ProfileClose : null));
                Assert.Null(edge.Guard);
                Assert.Equal(Pre(PreGameScreen.Login), edge.To);
            }

            Assert.Equal(PreGameSteps.State(PreGameScreen.Profile, "DuoSlot"),
                Assert.Single(Cell(duo, CommandKind.Press, Targets.ProfileCardPrefix)).To);
        }

        /// <summary>(4) Шаг Remeasure: закрытие и Card ведут на карточку профиля
        /// (Profile.Plain), New ведёт в редактор создания из списка (поправка 08:51).</summary>
        [Fact]
        public void RemeasureStep_CloseCardAndNewLeadToTheirTargets()
        {
            var state = PreGameSteps.State(PreGameScreen.Profiles, "Remeasure");
            foreach (var kind in new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.Press })
            {
                var edge = Assert.Single(Cell(state, kind, kind == CommandKind.Press ? Targets.ProfileClose : null));
                Assert.Null(edge.Guard);
                Assert.Equal(PreGameSteps.State(PreGameScreen.Profile, "Plain"), edge.To);
            }

            Assert.Equal(PreGameSteps.State(PreGameScreen.Profile, "Plain"),
                Assert.Single(Cell(state, CommandKind.Press, Targets.ProfileCardPrefix)).To);
            Assert.Equal(PreGameSteps.State(PreGameScreen.ProfileEdit, "NewFromList"),
                Assert.Single(Cell(state, CommandKind.Press, Targets.ProfileNew)).To);
        }

        /// <summary>(5) У состояния Profiles без шага из перенесённых клеток осталась
        /// только плашка Profile.Open: строк экрана Cancel и Back нет.</summary>
        [Fact]
        public void BareScreenRow_KeepsOnlyProfileOpenCell()
        {
            var row = PlayerFlow.Table[Pre(PreGameScreen.Profiles)];
            var press = row.Where(pair => pair.Key.Kind == CommandKind.Press).ToList();
            var cell = Assert.Single(press);
            Assert.Equal(Targets.ProfileOpen, cell.Key.TargetId);
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Cancel, null)), "строки Cancel у экрана нет");
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Back, null)), "строки Back у экрана нет");
        }
    }
}
