using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class DuoLoginAnswersTests
    {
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
