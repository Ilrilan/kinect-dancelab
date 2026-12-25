// T111f4 (шаг второй): тесты ядра — строки шагов входа без вдвоём (specs/player/trial-pregame-states.md,
// таблица «Вход (экран Login)», поправки 25.12.2026 08:45 и 10:10): у каждого шага своя клетка
// события LoginOutcome с теми исходами, которые фича подаёт на этом шаге (факт на каждый шаг);
// псевдоцель «Вход» — четыре варианта в порядке таблицы; в строке экрана Login нет Press-клеток
// входа без вдвоём и нет клеток Confirm и Cancel (T111f4k2: ответ головой ведут строки шагов
// Counting и Question с условием DuoConfirmOffer), в строке Remeasure нет Confirm и Cancel.

namespace DanceLab.Core.Tests
{
    using System.Collections.Generic;
    using System.Linq;
    using DanceLab.Core.Flow;
    using Xunit;

    /// <summary>Ядро, Flow (T111f4): строки шагов входа без вдвоём и строка экрана входа.</summary>
    public class PlayerFlowPreGameLoginStepRowsTests
    {
        /// <summary>Шесть результатов счёта в порядке таблицы: условие и шаг назначения.</summary>
        private static readonly (string Guard, string Step)[] Results =
        {
            (PreGameGuards.RitualDoneKnown, "Done.Known"),
            (PreGameGuards.RitualDoneSuggest, "Done.Suggest"),
            (PreGameGuards.RitualDoneNone, "Done.None"),
            (PreGameGuards.RitualTimedOutKnown, "TimedOut.Known"),
            (PreGameGuards.RitualTimedOutSuggest, "TimedOut.Suggest"),
            (PreGameGuards.RitualTimedOutNone, "TimedOut.None"),
        };

        private static FlowState Step(string step)
        {
            return PreGameSteps.State(PreGameScreen.Login, step);
        }

        private static IReadOnlyList<FlowEdge> Edges(string step, CommandKind kind, string? target = null)
        {
            return PlayerFlow.Table[Step(step)][new FlowKey(kind, target)];
        }

        /// <summary>Шесть результатов счёта с позиции at: условия RitualDone и RitualTimedOut
        /// с тремя совпадениями ведут на шаги Done.* и TimedOut.* с действием Login.RitualResult.</summary>
        private static void AssertResults(IReadOnlyList<FlowEdge> cell, int at)
        {
            for (var i = 0; i < Results.Length; i++)
            {
                Assert.Equal(Results[i].Guard, cell[at + i].Guard);
                Assert.Equal(Step(Results[i].Step), cell[at + i].To);
                Assert.Equal(Targets.LoginRitualResult, cell[at + i].Action);
            }
        }

        /// <summary>Псевдоцель «Вход» с позиции at: четыре варианта в порядке таблицы —
        /// TutorialDue, SceneCheckNoScreen, SceneCheckWanted, безусловный, действие Login.Enter.</summary>
        private static void AssertEnter(IReadOnlyList<FlowEdge> cell, int at)
        {
            Assert.Equal(PreGameGuards.TutorialDue, cell[at].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Tutorial, "Point"), cell[at].To);
            Assert.Equal(PreGameGuards.SceneCheckNoScreen, cell[at + 1].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.SceneCheck, "NoScreen"), cell[at + 1].To);
            Assert.Equal(PreGameGuards.SceneCheckWanted, cell[at + 2].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.SceneCheck, "Point1"), cell[at + 2].To);
            Assert.Null(cell[at + 3].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), cell[at + 3].To);
            for (var i = 0; i < 4; i++)
            {
                Assert.Equal(Targets.LoginEnter, cell[at + i].Action);
            }
        }

        private static void AssertRestart(IReadOnlyList<FlowEdge> cell, int at, string step)
        {
            Assert.Equal(PreGameGuards.RitualRestart, cell[at].Guard);
            Assert.Equal(Step(step), cell[at].To);
            Assert.Equal(Targets.LoginRitualRestart, cell[at].Action);
        }

        /// <summary>(1) Counting: перезапуск ведёт на сам шаг, шесть результатов счёта,
        /// четыре варианта «Вход».</summary>
        [Fact]
        public void Counting_OutcomeCell_RestartResultsGreet()
        {
            var cell = Edges("Counting", CommandKind.LoginOutcome);
            Assert.Equal(11, cell.Count);
            AssertRestart(cell, 0, "Counting");
            AssertResults(cell, 1);
            AssertEnter(cell, 7);
        }

        /// <summary>(2) NoSensor: шесть результатов счёта, перезапуска и приветствия нет;
        /// «Выбрать профиль» ведёт в список.</summary>
        [Fact]
        public void NoSensor_OutcomeCell_ResultsOnly()
        {
            var cell = Edges("NoSensor", CommandKind.LoginOutcome);
            Assert.Equal(6, cell.Count);
            AssertResults(cell, 0);

            var pick = Assert.Single(Edges("NoSensor", CommandKind.Press, Targets.LoginPickProfile));
            Assert.Equal(FlowState.PreGame(PreGameScreen.Profiles), pick.To);
            Assert.Equal(Targets.LoginPickProfile, pick.Action);
        }

        /// <summary>(3) Question: перезапуск ведёт на сам шаг (вопрос остаётся), шесть
        /// результатов счёта, приветствие (безусловный вариант последним в клетке).</summary>
        [Fact]
        public void Question_OutcomeCell_RestartStaysOnQuestion()
        {
            var cell = Edges("Question", CommandKind.LoginOutcome);
            Assert.Equal(11, cell.Count);
            AssertRestart(cell, 0, "Question");
            AssertResults(cell, 1);
            AssertEnter(cell, 7);
        }

        /// <summary>(4) Done.Known: приветствие ведёт псевдоцелью «Вход»; кивок и «Это я»
        /// остались.</summary>
        [Fact]
        public void DoneKnown_OutcomeCell_GreetEnters()
        {
            var cell = Edges("Done.Known", CommandKind.LoginOutcome);
            Assert.Equal(4, cell.Count);
            AssertEnter(cell, 0);

            Assert.Equal(4, Edges("Done.Known", CommandKind.Confirm).Count);
            Assert.Equal(4, Edges("Done.Known", CommandKind.Press, Targets.LoginThisIsMe).Count);
        }

        /// <summary>(5) TimedOut.Known: перезапуск ведёт на Counting; кивок и «Это я» остались.</summary>
        [Fact]
        public void TimedOutKnown_OutcomeCell_RestartsCounting()
        {
            var cell = Edges("TimedOut.Known", CommandKind.LoginOutcome);
            Assert.Single(cell);
            AssertRestart(cell, 0, "Counting");
            Assert.Equal(4, Edges("TimedOut.Known", CommandKind.Confirm).Count);
            Assert.Equal(4, Edges("TimedOut.Known", CommandKind.Press, Targets.LoginThisIsMe).Count);
        }

        /// <summary>(6) TimedOut.Suggest: перезапуск ведёт на Counting; кивок и «Это я»,
        /// покачивание и «Выбрать профиль» — в список.</summary>
        [Fact]
        public void TimedOutSuggest_OutcomeCell_RestartsCounting()
        {
            var cell = Edges("TimedOut.Suggest", CommandKind.LoginOutcome);
            Assert.Single(cell);
            AssertRestart(cell, 0, "Counting");
            Assert.Equal(4, Edges("TimedOut.Suggest", CommandKind.Confirm).Count);
            var cancel = Assert.Single(Edges("TimedOut.Suggest", CommandKind.Cancel));
            Assert.Equal(FlowState.PreGame(PreGameScreen.Profiles), cancel.To);
            Assert.Equal(Targets.LoginPickProfile, cancel.Action);
            Assert.Equal(4, Edges("TimedOut.Suggest", CommandKind.Press, Targets.LoginThisIsMe).Count);
            Assert.Single(Edges("TimedOut.Suggest", CommandKind.Press, Targets.LoginPickProfile));
        }

        /// <summary>(7) TimedOut.None: перезапуск ведёт на Counting; кивок и покачивание
        /// ведут в список, «Выбрать профиль» тоже.</summary>
        [Fact]
        public void TimedOutNone_OutcomeCell_RestartsCounting()
        {
            var cell = Edges("TimedOut.None", CommandKind.LoginOutcome);
            Assert.Single(cell);
            AssertRestart(cell, 0, "Counting");
            var confirm = Assert.Single(Edges("TimedOut.None", CommandKind.Confirm));
            Assert.Equal(FlowState.PreGame(PreGameScreen.Profiles), confirm.To);
            Assert.Equal(
                Targets.LoginPickProfile,
                Assert.Single(Edges("TimedOut.None", CommandKind.Cancel)).Action);
            Assert.Single(Edges("TimedOut.None", CommandKind.Press, Targets.LoginPickProfile));
        }

        /// <summary>(8) Remeasure: конец перезаписи ведёт на карточку Plain с действием
        /// Login.RemeasureDone, перезапуск счёта и его таймаут возвращают на сам шаг;
        /// клеток Confirm и Cancel нет; «Выбрать профиль» и «Отмена» ряда остались.</summary>
        [Fact]
        public void Remeasure_OutcomeCell_RemeasuredRestartsTimedOut()
        {
            var cell = Edges("Remeasure", CommandKind.LoginOutcome);
            Assert.Equal(3, cell.Count);
            Assert.Equal(PreGameGuards.RitualRemeasured, cell[0].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Profile, "Plain"), cell[0].To);
            Assert.Equal(Targets.LoginRemeasureDone, cell[0].Action);
            AssertRestart(cell, 1, "Remeasure");
            Assert.Equal(PreGameGuards.RitualTimedOutNone, cell[2].Guard);
            Assert.Equal(Step("Remeasure"), cell[2].To);
            Assert.Equal(Targets.LoginRitualResult, cell[2].Action);

            // Своих клеток Confirm и Cancel у шага нет, строка экрана снята (T111f4k2):
            // кивок и покачивание в перезаписи мерок ничего не делают
            Assert.False(
                PlayerFlow.Table[Step("Remeasure")].ContainsKey(new FlowKey(CommandKind.Confirm, null)));
            Assert.False(
                PlayerFlow.Table[Step("Remeasure")].ContainsKey(new FlowKey(CommandKind.Cancel, null)));
            Assert.Equal(
                PreGameSteps.State(PreGameScreen.Profiles, "Remeasure"),
                Assert.Single(Edges("Remeasure", CommandKind.Press, Targets.LoginPickProfile)).To);
            Assert.Equal(
                PreGameSteps.State(PreGameScreen.Profile, "Plain"),
                Assert.Single(Edges("Remeasure", CommandKind.Press, Targets.ProfileClose)).To);
        }

        /// <summary>(9) Строка экрана Login: Press-клеток входа без вдвоём нет (Login.ThisIsMe,
        /// Login.NewProfile, Login.PickProfile, Profile.Close) и клеток Confirm и Cancel нет
        /// (T111f4k2: мосты сняты), клетки вдвоём и Players.Count остались.</summary>
        [Fact]
        public void ScreenRow_NoSoloPressCells_DuoCellsStay()
        {
            var row = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Login)];
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.LoginThisIsMe)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.LoginNewProfile)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.LoginPickProfile)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.ProfileClose)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Confirm, null)));
            Assert.False(row.ContainsKey(new FlowKey(CommandKind.Cancel, null)));
            Assert.True(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.DuoJoin)));
            Assert.True(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.DuoConfirm)));
            Assert.True(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.DuoDecline)));
            Assert.True(row.ContainsKey(new FlowKey(CommandKind.Press, Targets.PlayersCountPrefix)));
        }

        /// <summary>(11) Кивок и покачивание на вопросе «Играем вдвоём?» идут строками шагов
        /// (T111f4k2): на Counting и Question клетка Confirm ведёт на шаг Duo с действием
        /// Duo.Confirm при условии DuoConfirmOffer, клетка Cancel — на шаг Counting с
        /// действием Duo.Decline при том же условии; обе клетки объявлены раньше клетки
        /// события (ключ события добавлен сборщиком последним).</summary>
        [Fact]
        public void CountingAndQuestion_HeadRows_DuoConfirmOfferBeforeOutcome()
        {
            foreach (var step in new[] { "Counting", "Question" })
            {
                var row = PlayerFlow.Table[Step(step)];
                var confirm = Assert.Single(row[new FlowKey(CommandKind.Confirm, null)]);
                Assert.Equal(PreGameGuards.DuoConfirmOffer, confirm.Guard);
                Assert.Equal(Step("Duo"), confirm.To);
                Assert.Equal(Targets.DuoConfirm, confirm.Action);
                var cancel = Assert.Single(row[new FlowKey(CommandKind.Cancel, null)]);
                Assert.Equal(PreGameGuards.DuoConfirmOffer, cancel.Guard);
                Assert.Equal(Step("Counting"), cancel.To);
                Assert.Equal(Targets.DuoDecline, cancel.Action);
                Assert.Equal(new FlowKey(CommandKind.LoginOutcome, null), row.Keys.Last());
            }
        }

        /// <summary>(10) Done.Suggest и Done.None: клетки события нет (событие принято на
        /// восьми шагах); остальные клетки шагов: кивок и кнопки ведут по таблице.</summary>
        [Fact]
        public void DoneSuggestAndNone_NoOutcomeCell_OtherCellsStay()
        {
            Assert.False(PlayerFlow.Table[Step("Done.Suggest")].ContainsKey(new FlowKey(CommandKind.LoginOutcome, null)));
            Assert.False(PlayerFlow.Table[Step("Done.None")].ContainsKey(new FlowKey(CommandKind.LoginOutcome, null)));

            Assert.Equal(4, Edges("Done.Suggest", CommandKind.Confirm).Count);
            var cancel = Assert.Single(Edges("Done.Suggest", CommandKind.Cancel));
            Assert.Equal(FlowState.PreGame(PreGameScreen.Profiles), cancel.To);
            Assert.Equal(Targets.LoginPickProfile, cancel.Action);
            Assert.Equal(4, Edges("Done.Suggest", CommandKind.Press, Targets.LoginThisIsMe).Count);
            Assert.Single(Edges("Done.Suggest", CommandKind.Press, Targets.LoginPickProfile));
            Assert.Equal(
                PreGameSteps.State(PreGameScreen.ProfileEdit, "New"),
                Assert.Single(Edges("Done.Suggest", CommandKind.Press, Targets.LoginNewProfile)).To);

            var confirm = Assert.Single(Edges("Done.None", CommandKind.Confirm));
            Assert.Equal(PreGameSteps.State(PreGameScreen.ProfileEdit, "New"), confirm.To);
            Assert.Equal(Targets.LoginNewProfile, confirm.Action);
            Assert.Equal(
                FlowState.PreGame(PreGameScreen.Profiles),
                Assert.Single(Edges("Done.None", CommandKind.Cancel)).To);
            Assert.Single(Edges("Done.None", CommandKind.Press, Targets.LoginNewProfile));
            Assert.Single(Edges("Done.None", CommandKind.Press, Targets.LoginPickProfile));
        }
    }
}
