// T111f4: тесты ядра — шаги экрана ProfileEdit (specs/player/trial-pregame-states.md,
// «Профили и редактор», таблица шагов ProfileEdit): «Сохранить» строкой с условием
// (правка — на карточку профиля, создание — TutorialDue в обучение или иначе в меню,
// создание для места — на вход вдвоём), «Отмена», «Назад» и Press Profile.EditCancel —
// строками вместо мостов; у строки экрана строк Cancel и Back и мостов редактора нет,
// клетка перезаписи мерок объявлена в файле профилей и ведёт на Login.Remeasure.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4): строки шагов редактора профиля в таблице.</summary>
    public class PlayerFlowPreGameProfileEditorStepRowsTests
    {
        private static IReadOnlyList<FlowEdge> Cell(FlowState state, CommandKind kind, string? target)
        {
            return PlayerFlow.Table[state][new FlowKey(kind, target)];
        }

        /// <summary>Клетки Cancel, Back и Press Profile.EditCancel: один безусловный
        /// вариант на названное состояние, действие — имя цели.</summary>
        private static void AssertCancelLeadsTo(FlowState state, FlowState to)
        {
            foreach (var kind in new[] { CommandKind.Cancel, CommandKind.Back, CommandKind.Press })
            {
                var edge = Assert.Single(Cell(state, kind, kind == CommandKind.Press ? Targets.ProfileEditCancel : null));
                Assert.Null(edge.Guard);
                Assert.Equal(to, edge.To);
                Assert.Equal(Targets.ProfileEditCancel, edge.Action);
            }
        }

        /// <summary>Press Profile.Save: два варианта в порядке контракта — TutorialDue
        /// в Tutorial.Point, иначе безусловно в Menu; действие — имя цели.</summary>
        private static void AssertSaveTutorialDueOrMenu(FlowState state)
        {
            var edges = Cell(state, CommandKind.Press, Targets.ProfileSave);
            Assert.Equal(2, edges.Count);
            Assert.Equal(PreGameGuards.TutorialDue, edges[0].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Tutorial, "Point"), edges[0].To);
            Assert.Null(edges[1].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), edges[1].To);
            Assert.Equal(Targets.ProfileSave, edges[0].Action);
            Assert.Equal(Targets.ProfileSave, edges[1].Action);
        }

        /// <summary>(1) New: сохранение двумя вариантами в порядке, отмена — на вход.</summary>
        [Fact]
        public void NewStep_SaveTwoVariants_CancelLeadsToLogin()
        {
            var state = PreGameSteps.State(PreGameScreen.ProfileEdit, "New");
            AssertSaveTutorialDueOrMenu(state);
            AssertCancelLeadsTo(state, FlowState.PreGame(PreGameScreen.Login));
        }

        /// <summary>(2) DuoNew: сохранение и отмена ведут на вход вдвоём (Login.Duo).</summary>
        [Fact]
        public void DuoNewStep_SaveAndCancelLeadToLoginDuo()
        {
            var state = PreGameSteps.State(PreGameScreen.ProfileEdit, "DuoNew");
            var edge = Assert.Single(Cell(state, CommandKind.Press, Targets.ProfileSave));
            Assert.Null(edge.Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Login, "Duo"), edge.To);
            Assert.Equal(Targets.ProfileSave, edge.Action);
            AssertCancelLeadsTo(state, PreGameSteps.State(PreGameScreen.Login, "Duo"));
        }

        /// <summary>(3) NewFromList: сохранение как на New, отмена — на экран Profiles
        /// без шага (шаг списка определяет окно по данным читателя).</summary>
        [Fact]
        public void NewFromListStep_SaveTwoVariants_CancelLeadsToBareProfiles()
        {
            var state = PreGameSteps.State(PreGameScreen.ProfileEdit, "NewFromList");
            AssertSaveTutorialDueOrMenu(state);
            AssertCancelLeadsTo(state, FlowState.PreGame(PreGameScreen.Profiles));
        }

        /// <summary>(4) Edit: сохранение и отмена ведут на карточку профиля (Profile.Plain).</summary>
        [Fact]
        public void EditStep_SaveAndCancelLeadToProfilePlain()
        {
            var state = PreGameSteps.State(PreGameScreen.ProfileEdit, "Edit");
            var edge = Assert.Single(Cell(state, CommandKind.Press, Targets.ProfileSave));
            Assert.Null(edge.Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Profile, "Plain"), edge.To);
            Assert.Equal(Targets.ProfileSave, edge.Action);
            AssertCancelLeadsTo(state, PreGameSteps.State(PreGameScreen.Profile, "Plain"));
        }

        /// <summary>(5) Строка экрана: строк Cancel и Back нет, мостов Profile.Save и
        /// Profile.EditCancel нет; клетка перезаписи мерок ведёт на Login.Remeasure и
        /// объявлена в файле профилей (у строк входа экрана ProfileEdit нет).</summary>
        [Fact]
        public void BareScreenRow_KeepsRemeasureCell_WithoutEditorBridges()
        {
            var row = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.ProfileEdit)];
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Cancel, null)), "строки Cancel у экрана нет");
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Back, null)), "строки Back у экрана нет");
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.ProfileSave)), "моста Profile.Save у экрана нет");
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.ProfileEditCancel)), "моста Profile.EditCancel у экрана нет");

            var remeasure = Assert.Single(row[new FlowKey(CommandKind.Press, Targets.RemeasureMeasures)]);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Login, "Remeasure"), remeasure.To);
            Assert.Equal(Targets.RemeasureMeasures, remeasure.Action);
            Assert.False(PlayerFlow.PreGameLoginRows().ContainsKey(FlowState.PreGame(PreGameScreen.ProfileEdit)),
                "в строках входа экрана ProfileEdit быть не должно");
        }
    }
}
