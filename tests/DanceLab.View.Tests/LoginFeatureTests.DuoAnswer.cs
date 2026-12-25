using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace DanceLab.View.Tests
{
    public partial class LoginFeatureTests
    {
        [Fact]
        public void ApplyDuoAnswer_NodAtPinnedPlace_EntersDuo()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make();
                for (var i = 0; i < 2; i++)
                {
                    host.DuoRitualFinished[i] = true;
                    host.DuoSlotProfiles[i] = Profile(i == 0 ? "Аня" : "Гость");
                }

                feature.ApplyDuoAnswer(0, yes: true);
                Assert.Contains("EnterDuo", host.Calls); // оба места готовы: кивок места начинает игру вдвоём
                Assert.Equal(0, view.SetRitualDuoCount); // панель в этом ответе не пересчитывается
            });
        }

        [Fact]
        public void ApplyDuoAnswer_ShakeAtSuggest_OpensProfileChooser()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make();
                host.DuoRitualFinished[1] = true;
                host.DuoRitualMatch[1] = new ProfileMatch(Profile("Гость"), (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0);

                feature.ApplyDuoAnswer(1, yes: false); // покачивание места с предложением — «Выбрать профиль» (S19)
                Assert.Contains("OpenProfiles", host.ProfilesActions.Calls); // фича входа зовёт фичу профилей напрямую (правило 9, T111f5b3)
                Assert.Equal(1, host.DuoSlotChoosing); // выбор профиля — для правого места (T107c2)
                Assert.Equal(0, view.SetRitualDuoCount);
            });
        }

        [Fact]
        public void AcceptDuoSlot_PinsProfileAndRefreshesPanel()
        {
            StaRunner.Run(() =>
            {
                var guest = Profile("Гость");
                var (feature, view, host) = Make();
                host.DuoRitualMatch[1] = new ProfileMatch(guest, 0.99);

                feature.AcceptDuoSlot(PlayerSide.Right);
                Assert.Same(guest, host.DuoSlotProfiles[1]);
                Assert.False(host.DuoSoloAsked[1]);
                Assert.Equal(1, view.SetRitualDuoCount);
            });
        }
    }
}
