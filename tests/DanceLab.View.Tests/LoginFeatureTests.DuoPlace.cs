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
        public void DuoSlotButtonsFor_ByPlaceStates()
        {
            StaRunner.Run(() =>
            {
                var (_, _, host) = Make();

                Assert.Equal(DuoSlotButtons.None, DuoLoginText.DuoSlotButtonsFor(host.DuoRitualFinished[0], host.DuoSlotProfiles[0], host.DuoRitualMatch[0])); // счёт не окончен

                host.DuoRitualFinished[0] = true;
                Assert.Equal(DuoSlotButtons.Choose, DuoLoginText.DuoSlotButtonsFor(host.DuoRitualFinished[0], host.DuoSlotProfiles[0], host.DuoRitualMatch[0])); // без совпадения

                host.DuoRitualMatch[0] = new ProfileMatch(null, ProfileMatcher.SuggestAt);
                Assert.Equal(DuoSlotButtons.Choose, DuoLoginText.DuoSlotButtonsFor(host.DuoRitualFinished[0], host.DuoSlotProfiles[0], host.DuoRitualMatch[0]));

                host.DuoRitualMatch[0] = new ProfileMatch(Profile("Гость"), (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0);
                Assert.Equal(DuoSlotButtons.Confirm, DuoLoginText.DuoSlotButtonsFor(host.DuoRitualFinished[0], host.DuoSlotProfiles[0], host.DuoRitualMatch[0])); // предложение «Это я»

                host.DuoSlotProfiles[0] = Profile("Аня");
                Assert.Equal(DuoSlotButtons.Solo, DuoLoginText.DuoSlotButtonsFor(host.DuoRitualFinished[0], host.DuoSlotProfiles[0], host.DuoRitualMatch[0])); // закреплён — «Войти одному»
            });
        }

        [Fact]
        public void DuoPlaceKindFor_ByPlaceStates()
        {
            StaRunner.Run(() =>
            {
                var (_, _, host) = Make();

                Assert.Equal(DuoPlaceKind.Counting, DuoLoginText.DuoPlaceKindFor(host.DuoRitualFinished[1], host.DuoSlotProfiles[1], host.DuoRitualMatch[1]));

                host.DuoRitualFinished[1] = true;
                Assert.Equal(DuoPlaceKind.NoMatch, DuoLoginText.DuoPlaceKindFor(host.DuoRitualFinished[1], host.DuoSlotProfiles[1], host.DuoRitualMatch[1]));

                host.DuoRitualMatch[1] = new ProfileMatch(Profile("Гость"), (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0);
                Assert.Equal(DuoPlaceKind.Suggest, DuoLoginText.DuoPlaceKindFor(host.DuoRitualFinished[1], host.DuoSlotProfiles[1], host.DuoRitualMatch[1]));

                host.DuoSlotProfiles[1] = Profile("Гость");
                Assert.Equal(DuoPlaceKind.Profile, DuoLoginText.DuoPlaceKindFor(host.DuoRitualFinished[1], host.DuoSlotProfiles[1], host.DuoRitualMatch[1]));
            });
        }

        [Fact]
        public void DuoLineText_WaitingPlace()
        {
            StaRunner.Run(() =>
            {
                var (_, _, host) = Make();
                var duo = new DuoLogin(); // последние виды мест: до тика оба места пустые (T111f8k)
                Assert.Equal("Слева: встаньте на место", DuoLoginText.DuoLineText(0,
                    host.DuoRitualState[0], host.DuoRitualFinished[0], host.DuoSoloAsked[0],
                    host.DuoSlotProfiles[0], host.DuoRitualMatch[0], duo.LastView(0), duo.LastPoses));
                Assert.Equal("Справа: встаньте на место", DuoLoginText.DuoLineText(1,
                    host.DuoRitualState[1], host.DuoRitualFinished[1], host.DuoSoloAsked[1],
                    host.DuoSlotProfiles[1], host.DuoRitualMatch[1], duo.LastView(1), duo.LastPoses));
            });
        }

        [Fact]
        public void DuoLineText_AskedSolo()
        {
            StaRunner.Run(() =>
            {
                var (_, _, host) = Make();
                var duo = new DuoLogin();
                host.DuoRitualFinished[0] = true;
                host.DuoSoloAsked[0] = true;
                Assert.Equal("Слева: войти одному? Кивните — да, покачайте — нет", DuoLoginText.DuoLineText(0,
                    host.DuoRitualState[0], host.DuoRitualFinished[0], host.DuoSoloAsked[0],
                    host.DuoSlotProfiles[0], host.DuoRitualMatch[0], duo.LastView(0), duo.LastPoses));

                host.DuoSoloAsked[0] = false;
                host.DuoSlotProfiles[0] = Profile("Аня");
                Assert.Equal("Слева: Аня", DuoLoginText.DuoLineText(0,
                    host.DuoRitualState[0], host.DuoRitualFinished[0], host.DuoSoloAsked[0],
                    host.DuoSlotProfiles[0], host.DuoRitualMatch[0], duo.LastView(0), duo.LastPoses));
            });
        }
    }
}
