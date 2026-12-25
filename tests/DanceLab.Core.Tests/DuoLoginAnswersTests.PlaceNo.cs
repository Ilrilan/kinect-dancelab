using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class DuoLoginAnswersTests
    {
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
    }
}
