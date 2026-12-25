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
        public void EnterSolo_WithoutProfile_OpensMenu()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make();
                host.PlayersCount = 2;
                host.Duo = true;

                feature.EnterSolo(PlayerSide.Left);
                Assert.False(host.Duo);
                Assert.Equal(1, host.PlayersCount);
                Assert.Contains("SetDuoHeader(False, )", view.Calls);
                Assert.Contains("SetPlayersSwitch(False, 1)", view.Calls);
                Assert.Contains("Show(Menu)", view.Calls);
                Assert.Equal(Stage.PreGame, host.Stage); // после входа открывается главное меню (S140)
                Assert.Null(host.RemeasureProfileId);
            });
        }

        [Fact]
        public void SwitchLoginMode_ToDuo_SetsViewAndResets()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make();
                host.DuoConfirmDeclined = true;

                feature.SwitchLoginMode(toDuo: true);
                Assert.Contains("SetLoginDuo(True)", view.Calls);
                Assert.Contains("SetDuoConfirmOffer(False)", view.Calls);
                Assert.False(host.DuoConfirmDeclined); // отказ не переживает смену режима (T110z1)
                Assert.False(host.RitualFinished);
                Assert.Equal(RitualPhase.Waiting, host.LastRitualState.Phase);
            });
        }
    }
}
