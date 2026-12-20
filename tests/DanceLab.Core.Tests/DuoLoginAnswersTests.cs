using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Правило ответов входа вдвоём (specs/player/trial-login-no-mouse-change.md, «Ядро», S18-S23):
    /// отдельный тест на каждую строку таблицы — все виды мест для «да» и «нет»; вопрос
    /// «войти одному?» и его снятие; приоритет вопроса над «Играть вдвоём»; «да» без места при
    /// двух готовых, при одном вопросе, при двух вопросах, при вопросе с неготовым и с готовым
    /// напарником; «нет» без места при одном законченном и при двух; место Counting не отвечает.
    /// </summary>
    public class DuoLoginAnswersTests
    {
        private static DuoPlaceState Counting(bool soloAsked = false) =>
            new DuoPlaceState(DuoPlaceKind.Counting, soloAsked);

        private static DuoPlaceState Ready(bool soloAsked = false) =>
            new DuoPlaceState(DuoPlaceKind.Profile, soloAsked);

        private static DuoPlaceState Suggest(bool soloAsked = false) =>
            new DuoPlaceState(DuoPlaceKind.Suggest, soloAsked);

        private static DuoPlaceState NoMatch(bool soloAsked = false) =>
            new DuoPlaceState(DuoPlaceKind.NoMatch, soloAsked);

        private static DuoLoginAction Decide(DuoPlaceState left, DuoPlaceState right, PlayerSide? place, bool yes) =>
            DuoLoginAnswers.Decide(new[] { left, right }, place, yes);

        private static PlayerSide? PlaceOf(DuoLoginAction action) => action.Place;

        // --- Ответ места: «да» (таблица: Suggest, NoMatch, Profile, Counting, SoloAsked) ---

        [Fact]
        public void PlaceYes_Counting_DoesNothing()
        {
            var action = Decide(Counting(), Counting(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.None, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void PlaceYes_BothReady_PlaysDuo()
        {
            var action = Decide(Ready(), Ready(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.PlayDuo, action.Kind);
            Assert.Null(PlaceOf(action)); // действие общее: играет вдвоём
        }

        [Fact]
        public void PlaceYes_ProfileSecondNotReady_DoesNothing()
        {
            var action = Decide(Ready(), Counting(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.None, action.Kind);
        }

        [Fact]
        public void PlaceYes_Suggest_AcceptsSuggested()
        {
            var action = Decide(Suggest(), Counting(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.AcceptSuggested, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void PlaceYes_NoMatch_OpensNewProfile()
        {
            var action = Decide(NoMatch(), Counting(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.NewProfile, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void PlaceYes_SoloAsked_EntersSolo()
        {
            var action = Decide(Ready(soloAsked: true), Counting(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.EnterSolo, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        // --- Ответ места: «нет» (таблица: Profile, Suggest, NoMatch, Counting, SoloAsked) ---

        [Fact]
        public void PlaceNo_Profile_AsksSolo()
        {
            var action = Decide(Ready(), Counting(), PlayerSide.Left, yes: false);
            Assert.Equal(DuoLoginActionKind.AskSolo, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void PlaceNo_Suggest_OpensChooseProfile()
        {
            var action = Decide(Suggest(), Counting(), PlayerSide.Left, yes: false);
            Assert.Equal(DuoLoginActionKind.ChooseProfile, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void PlaceNo_NoMatch_OpensChooseProfile()
        {
            var action = Decide(NoMatch(), Counting(), PlayerSide.Left, yes: false);
            Assert.Equal(DuoLoginActionKind.ChooseProfile, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void PlaceNo_Counting_DoesNothing()
        {
            var action = Decide(Counting(), Counting(), PlayerSide.Left, yes: false);
            Assert.Equal(DuoLoginActionKind.None, action.Kind);
        }

        [Fact]
        public void PlaceNo_SoloAsked_NoneRemovesQuestion()
        {
            var action = Decide(Ready(soloAsked: true), Counting(), PlayerSide.Left, yes: false);
            Assert.Equal(DuoLoginActionKind.None, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action)); // место знает, чей вопрос снимать
        }

        // --- Правое место: та же таблица зеркально ---

        [Fact]
        public void PlaceRightYes_Suggest_AcceptsRightPlace()
        {
            var action = Decide(Counting(), Suggest(), PlayerSide.Right, yes: true);
            Assert.Equal(DuoLoginActionKind.AcceptSuggested, action.Kind);
            Assert.Equal(PlayerSide.Right, PlaceOf(action));
        }

        [Fact]
        public void PlaceRightNo_Profile_AsksSoloAtRightPlace()
        {
            var action = Decide(Counting(), Ready(), PlayerSide.Right, yes: false);
            Assert.Equal(DuoLoginActionKind.AskSolo, action.Kind);
            Assert.Equal(PlayerSide.Right, PlaceOf(action));
        }

        // --- Приоритет вопроса «войти одному?» над «Играть вдвоём» (S22) ---

        [Fact]
        public void PlaceYes_SoloAskedWithBothReady_EntersSoloBeforePlayDuo()
        {
            var action = Decide(Ready(soloAsked: true), Ready(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.EnterSolo, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        // --- Голос «да» без места (S23) ---

        [Fact]
        public void VoiceYes_BothReady_PlaysDuo()
        {
            var action = Decide(Ready(), Ready(), null, yes: true);
            Assert.Equal(DuoLoginActionKind.PlayDuo, action.Kind);
            Assert.Null(PlaceOf(action));
        }

        [Fact]
        public void VoiceYes_UniqueSoloAskedSecondNotReady_EntersSolo()
        {
            var action = Decide(Ready(soloAsked: true), Counting(), null, yes: true);
            Assert.Equal(DuoLoginActionKind.EnterSolo, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void VoiceYes_SoloAskedSecondReady_DoesNothing()
        {
            // вопрос «войти одному?» при двух готовых местах: голос молчит (S23)
            var action = Decide(Ready(soloAsked: true), Ready(), null, yes: true);
            Assert.Equal(DuoLoginActionKind.None, action.Kind);
        }

        [Fact]
        public void VoiceYes_TwoSoloAsked_DoesNothing()
        {
            var action = Decide(Ready(soloAsked: true), Ready(soloAsked: true), null, yes: true);
            Assert.Equal(DuoLoginActionKind.None, action.Kind);
        }

        [Fact]
        public void VoiceYes_UniqueSuggest_AcceptsSuggested()
        {
            var action = Decide(Counting(), Suggest(), null, yes: true);
            Assert.Equal(DuoLoginActionKind.AcceptSuggested, action.Kind);
            Assert.Equal(PlayerSide.Right, PlaceOf(action));
        }

        [Fact]
        public void VoiceYes_UniqueNoMatch_OpensNewProfile()
        {
            var action = Decide(NoMatch(), Counting(), null, yes: true);
            Assert.Equal(DuoLoginActionKind.NewProfile, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void VoiceYes_TwoSuggest_DoesNothing()
        {
            var action = Decide(Suggest(), Suggest(), null, yes: true);
            Assert.Equal(DuoLoginActionKind.None, action.Kind);
        }

        [Fact]
        public void VoiceYes_NothingReady_DoesNothing()
        {
            var action = Decide(Counting(), Counting(), null, yes: true);
            Assert.Equal(DuoLoginActionKind.None, action.Kind);
        }

        // --- Голос «нет» без места (S23) ---

        [Fact]
        public void VoiceNo_UniqueFinishedProfile_AsksSolo()
        {
            var action = Decide(Ready(), Counting(), null, yes: false);
            Assert.Equal(DuoLoginActionKind.AskSolo, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void VoiceNo_UniqueFinishedSuggest_OpensChooseProfile()
        {
            var action = Decide(Counting(), Suggest(), null, yes: false);
            Assert.Equal(DuoLoginActionKind.ChooseProfile, action.Kind);
            Assert.Equal(PlayerSide.Right, PlaceOf(action));
        }

        [Fact]
        public void VoiceNo_UniqueFinishedNoMatch_OpensChooseProfile()
        {
            var action = Decide(NoMatch(), Counting(), null, yes: false);
            Assert.Equal(DuoLoginActionKind.ChooseProfile, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void VoiceNo_UniqueFinishedSoloAsked_NoneRemovesQuestion()
        {
            var action = Decide(Ready(soloAsked: true), Counting(), null, yes: false);
            Assert.Equal(DuoLoginActionKind.None, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void VoiceNo_TwoFinished_DoesNothing()
        {
            var action = Decide(Ready(), Suggest(), null, yes: false);
            Assert.Equal(DuoLoginActionKind.None, action.Kind);
        }

        [Fact]
        public void VoiceNo_AllCounting_DoesNothing()
        {
            var action = Decide(Counting(), Counting(), null, yes: false);
            Assert.Equal(DuoLoginActionKind.None, action.Kind);
        }
    }
}
