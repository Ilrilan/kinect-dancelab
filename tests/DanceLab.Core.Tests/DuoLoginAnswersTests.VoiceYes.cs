using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class DuoLoginAnswersTests
    {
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
    }
}
