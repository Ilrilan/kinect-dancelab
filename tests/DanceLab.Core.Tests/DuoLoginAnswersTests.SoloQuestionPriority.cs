using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class DuoLoginAnswersTests
    {
        // --- Приоритет вопроса «войти одному?» над «Играть вдвоём» (S22) ---

        [Fact]
        public void PlaceYes_SoloAskedWithBothReady_EntersSoloBeforePlayDuo()
        {
            var action = Decide(Ready(soloAsked: true), Ready(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.EnterSolo, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }
    }
}
