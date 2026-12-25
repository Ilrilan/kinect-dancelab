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
        public void ResetDuoLogin_ClearsPlacesAndShowsSoloView()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make();
                host.DuoSlotProfiles[0] = Profile("Аня");
                host.DuoSlotChoosing = 1;
                host.DuoSlotCreating = 0;
                host.DuoConfirmDeclined = true;

                feature.ResetDuoLogin();
                Assert.Null(host.DuoSlotProfiles[0]);
                Assert.Null(host.DuoSlotChoosing);
                Assert.Null(host.DuoSlotCreating);
                Assert.False(host.DuoConfirmDeclined);
                Assert.False(host.DuoSoloAsked[0]);
                Assert.Contains("SetLoginDuoCreateMode(False)", view.Calls);
                Assert.Contains("SetDuoConfirmOffer(False)", view.Calls);
                Assert.Contains("SetLoginDuo(False)", view.Calls);
            });
        }

        [Fact]
        public void ResetDuoLogin_RecalculatesKnownBuilds()
        {
            StaRunner.Run(() =>
            {
                var (feature, _, host) = Make();
                feature.ResetDuoLogin();
                Assert.Equal(1, host.Calls.Count(c => c == "ApplyKnownBuilds")); // места сброшены — сложения снова по текущему профилю (S131, T131b1)
            });
        }

        [Fact]
        public void HostSurface_PlayerIdInsteadOfNearestUserId()
        {
            // Поверхность фичи: тело игрока приходит от пикера (PlayerId); «ближайший к сенсору»
            // из поверхности убран (живую ветку ритуала без сессии не проверить — прогон pregame).
            Assert.Null(typeof(ILoginHost).GetMethod("NearestUserId"));
            Assert.NotNull(typeof(ILoginHost).GetProperty("PlayerId"));
        }
    }
}
