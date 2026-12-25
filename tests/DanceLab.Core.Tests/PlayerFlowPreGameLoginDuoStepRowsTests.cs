// T111f4 (вход вдвоём): тесты ядра — строка шага Duo входа (specs/player/trial-pregame-states.md,
// таблица «Вход (экран Login)», поправки 25.12.2026 11:20 и 12:10): кнопки мест ведут строкой
// шага (клетки строки экрана с теми же ключами заменяются при сборке, ExpandStepRows),
// Duo.Solo — четыре варианта со своим условием у каждого, Duo.Play — четыре варианта «Вход»,
// вопрос места AskSolo и голос без места остаются на шаге Duo, окончание RitualBodiesLost
// перезапускает счёт.

namespace DanceLab.Core.Tests
{
    using System.Collections.Generic;
    using DanceLab.Core.Flow;
    using Xunit;

    /// <summary>Ядро, Flow (T111f4): строка шага Duo входа вдвоём в таблице переходов.</summary>
    public class PlayerFlowPreGameLoginDuoStepRowsTests
    {
        private static FlowState Step(string step)
        {
            return PreGameSteps.State(PreGameScreen.Login, step);
        }

        private static IReadOnlyList<FlowEdge> Press(string target)
        {
            return PlayerFlow.Table[Step("Duo")][new FlowKey(CommandKind.Press, target)];
        }

        /// <summary>(1) Кнопки мест: SlotAccept остаётся на шаге Duo, SlotProfile ведёт в
        /// список профилей без шага, SlotNewProfile — в карточку создания со входа вдвоём
        /// (DuoNew); без условий, действие каждого — цель кнопки (правило имени цели).</summary>
        [Fact]
        public void SlotButtons_LeadByTable_StayOrToSlotScreens()
        {
            var accept = Assert.Single(Press(Targets.DuoSlotAcceptPrefix));
            Assert.Null(accept.Guard);
            Assert.Equal(Step("Duo"), accept.To);
            Assert.Equal(Targets.DuoSlotAcceptPrefix, accept.Action);

            var profile = Assert.Single(Press(Targets.DuoSlotProfilePrefix));
            Assert.Null(profile.Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Profiles), profile.To);
            Assert.Equal(Targets.DuoSlotProfilePrefix, profile.Action);

            var newProfile = Assert.Single(Press(Targets.DuoSlotNewProfilePrefix));
            Assert.Null(newProfile.Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.ProfileEdit, "DuoNew"), newProfile.To);
            Assert.Equal(Targets.DuoSlotNewProfilePrefix, newProfile.Action);
        }

        /// <summary>(2) «Войти одному» места: четыре варианта в порядке таблицы, у каждого
        /// своё условие (поправка 12:10); без профиля и во всех прочих случаях — главное меню.</summary>
        [Fact]
        public void Solo_FourVariantsWithOwnGuards()
        {
            var cell = Press(Targets.DuoSoloPrefix);
            Assert.Equal(4, cell.Count);
            Assert.Equal(PreGameGuards.DuoSoloTutorialDue, cell[0].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Tutorial, "Point"), cell[0].To);
            Assert.Equal(PreGameGuards.DuoSoloSceneCheckNoScreen, cell[1].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.SceneCheck, "NoScreen"), cell[1].To);
            Assert.Equal(PreGameGuards.DuoSoloSceneCheckWanted, cell[2].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.SceneCheck, "Point1"), cell[2].To);
            Assert.Null(cell[3].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), cell[3].To);
            for (var i = 0; i < 4; i++)
            {
                Assert.Equal(Targets.DuoSoloPrefix, cell[i].Action);
            }
        }

        /// <summary>(3) «Играть вдвоём»: четыре варианта псевдоцели «Вход» в порядке таблицы
        /// (TutorialDue, SceneCheckNoScreen, SceneCheckWanted, безусловное меню).</summary>
        [Fact]
        public void Play_FourEnterVariants()
        {
            var cell = Press(Targets.DuoPlay);
            Assert.Equal(4, cell.Count);
            Assert.Equal(PreGameGuards.TutorialDue, cell[0].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Tutorial, "Point"), cell[0].To);
            Assert.Equal(PreGameGuards.SceneCheckNoScreen, cell[1].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.SceneCheck, "NoScreen"), cell[1].To);
            Assert.Equal(PreGameGuards.SceneCheckWanted, cell[2].Guard);
            Assert.Equal(PreGameSteps.State(PreGameScreen.SceneCheck, "Point1"), cell[2].To);
            Assert.Null(cell[3].Guard);
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), cell[3].To);
            for (var i = 0; i < 4; i++)
            {
                Assert.Equal(Targets.DuoPlay, cell[i].Action);
            }
        }

        /// <summary>(4) Вопрос места «войти одному?»: клетка строки шага остаётся на шаге
        /// Duo; команду подаёт только фича, ограничения источника у клетки нет.</summary>
        [Fact]
        public void AskSolo_StaysOnDuoStep()
        {
            var ask = Assert.Single(Press(Targets.DuoAskSoloPrefix));
            Assert.Null(ask.Guard);
            Assert.Equal(Step("Duo"), ask.To);
            Assert.Equal(Targets.DuoAskSoloPrefix, ask.Action);
        }

        /// <summary>(5) Голос «да» и «нет» без места: клетки Confirm и Cancel остаются на
        /// шаге Duo с действиями Duo.VoiceYes и Duo.VoiceNo (мосты экрана заменены).</summary>
        [Fact]
        public void VoiceYesNo_StayOnDuoStep()
        {
            var yes = Assert.Single(PlayerFlow.Table[Step("Duo")][new FlowKey(CommandKind.Confirm, null)]);
            Assert.Null(yes.Guard);
            Assert.Equal(Step("Duo"), yes.To);
            Assert.Equal(Targets.DuoVoiceYes, yes.Action);

            var no = Assert.Single(PlayerFlow.Table[Step("Duo")][new FlowKey(CommandKind.Cancel, null)]);
            Assert.Null(no.Guard);
            Assert.Equal(Step("Duo"), no.To);
            Assert.Equal(Targets.DuoVoiceNo, no.Action);
        }

        /// <summary>(6) Тела мест пропали (LoginOutcome с условием RitualBodiesLost): вход
        /// вдвоём выключается, счёт начинается заново на шаге Counting.</summary>
        [Fact]
        public void Outcome_BodiesLost_RestartsCounting()
        {
            var cell = PlayerFlow.Table[Step("Duo")][new FlowKey(CommandKind.LoginOutcome, null)];
            var lost = Assert.Single(cell);
            Assert.Equal(PreGameGuards.RitualBodiesLost, lost.Guard);
            Assert.Equal(Step("Counting"), lost.To);
            Assert.Equal(Targets.LoginDuoLost, lost.Action);
        }
    }
}
