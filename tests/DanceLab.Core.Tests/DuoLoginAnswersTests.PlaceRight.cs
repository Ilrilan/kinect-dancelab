using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class DuoLoginAnswersTests
    {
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
    }
}
