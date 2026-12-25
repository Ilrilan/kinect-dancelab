// T111f4: тесты ядра — шаги карточки профиля (specs/player/trial-pregame-states.md,
// таблица шагов Profile, строки 52-53): выбор профиля строкой таблицы с условием
// вместо моста; выбор для места входа вдвоём возвращает на вход вдвоём, обычный
// выбор ведёт в обучение (первый шаг Point) или меню (ProfilesFeature.SelectProfile,
// ApplyProfiles); строка экрана Profile с Cancel и Back осталась как есть.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4): строки шагов экрана Profile в таблице.</summary>
    public class PlayerFlowPreGameProfileCardStepRowsTests
    {
        private static IReadOnlyList<FlowEdge> Cell(FlowState state, CommandKind kind, string? target)
        {
            return PlayerFlow.Table[state][new FlowKey(kind, target)];
        }

        /// <summary>(1) Шаг Plain: у Press Profile.Select: два варианта в порядке —
        /// условие TutorialDue ведёт на обучение (Tutorial.Point), безусловный — на меню;
        /// действие у обоих равно ключу.</summary>
        [Fact]
        public void PlainStep_SelectHasTwoVariants_TutorialDueThenMenu()
        {
            var edges = Cell(PreGameSteps.State(PreGameScreen.Profile, "Plain"), CommandKind.Press, Targets.ProfileSelectPrefix);
            Assert.Equal(2, edges.Count);
            Assert.Equal(PreGameGuards.TutorialDue, edges[0].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Tutorial, "Point"), edges[0].To);
            Assert.Equal(Targets.ProfileSelectPrefix, edges[0].Action);
            Assert.Null(edges[1].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), edges[1].To);
            Assert.Equal(Targets.ProfileSelectPrefix, edges[1].Action);
        }

        /// <summary>(2) Шаг DuoSlot: один безусловный вариант на вход вдвоём (Login.Duo).</summary>
        [Fact]
        public void DuoSlotStep_SelectLeadsToLoginDuo_Unconditionally()
        {
            var edge = Assert.Single(Cell(PreGameSteps.State(PreGameScreen.Profile, "DuoSlot"), CommandKind.Press, Targets.ProfileSelectPrefix));
            Assert.Null(edge.Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Login, "Duo"), edge.To);
            Assert.Equal(Targets.ProfileSelectPrefix, edge.Action);
        }

        /// <summary>(3) У строки экрана Profile без шага нет клетки Press Profile.Select:;
        /// Cancel и Back ведут на Profiles без шага (шаг определяет окно по данным
        /// читателя, правило 3 контракта).</summary>
        [Fact]
        public void BareScreenRow_HasNoSelectCell_CancelAndBackLeadToProfiles()
        {
            var row = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Profile)];
            Assert.False(
                row.ContainsKey(new FlowKey(CommandKind.Press, Targets.ProfileSelectPrefix)),
                "клетки Press Profile.Select: у строки экрана нет");
            foreach (var kind in new[] { CommandKind.Cancel, CommandKind.Back })
            {
                var edge = Assert.Single(row[new FlowKey(kind, null)]);
                Assert.Null(edge.Guard);
                Assert.Equal(FlowState.PreGame(PreGameScreen.Profiles), edge.To);
            }
        }
    }
}
