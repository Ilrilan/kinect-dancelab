using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;
using DuoSlotButtons = DanceLab.Player.PreGameChrome.DuoSlotButtons;

namespace DanceLab.View.Tests
{
    public partial class LoginFeatureTests
    {
        [Fact]
        public void ApplyLoginPeople_TwoPeople_ShowsQuestion()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make(last: Waiting());
                host.RemeasureProfileId = null;
                feature.ApplyLoginPeople(2);
                Assert.Contains("SetDuoJoinOffer(False)", view.Calls);
                Assert.Contains("SetDuoConfirmOffer(True)", view.Calls);
            });
        }

        [Fact]
        public void ApplyLoginPeople_SoloDone_ShowsJoinOffer()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, _) = Make(last: Done());
                feature.ApplyLoginPeople(2);
                Assert.Contains("SetDuoJoinOffer(True)", view.Calls);
                Assert.Contains("SetDuoConfirmOffer(False)", view.Calls);
            });
        }

        [Fact]
        public void ApplyLoginPeople_UnderTwo_ResetsDecline()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make(last: Waiting());
                host.DuoConfirmDeclined = true;
                feature.ApplyLoginPeople(1);
                Assert.False(host.DuoConfirmDeclined); // людей меньше двух: отказ сброшен (S14)
                Assert.Contains("SetDuoJoinOffer(False)", view.Calls);
                Assert.Contains("SetDuoConfirmOffer(False)", view.Calls);
            });
        }

        [Fact]
        public void ApplyLoginPeople_DuoModeOn_DoesNotLead()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, _) = Make(loginDuoMode: true);
                feature.ApplyLoginPeople(2);
                Assert.Empty(view.Calls);
            });
        }
    }
}
