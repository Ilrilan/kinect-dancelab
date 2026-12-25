using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class DuoLoginAnswersTests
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
    }
}
