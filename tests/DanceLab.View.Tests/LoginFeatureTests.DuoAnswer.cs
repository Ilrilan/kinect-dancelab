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
        /// <summary>Кивок места при готовых обоих местах подаёт в автомат Press Duo.Play
        /// (источник Program, IPreGameFlow): исполнение ведёт строка шага Duo, машину окна
        /// проверяют MainWindowFlowWiringTests и FlowPreGameActionsTests (T111f4, «Механизм» п.8).</summary>
        [Fact]
        public void ApplyDuoAnswer_NodAtPinnedPlace_EmitsPlayDuoPress()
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
                Assert.Equal("Press:" + Targets.DuoPlay, Assert.Single(host.Flow.Events));
                Assert.Equal(0, view.SetRitualDuoCount); // панель в этом ответе не пересчитывается
            });
        }

        /// <summary>Покачивание места с предложением подаёт в автомат Press Duo.SlotProfile:Right
        /// (источник Program): выбор профиля для правого места исполняют строка шага
        /// (Profiles.DuoSlot) и действие окна OpenDuoSlotProfiles (T111f4, «Механизм» п.8, S19).</summary>
        [Fact]
        public void ApplyDuoAnswer_ShakeAtSuggest_EmitsSlotProfilePress()
        {
            StaRunner.Run(() =>
            {
                var (feature, view, host) = Make();
                host.DuoRitualFinished[1] = true;
                host.DuoRitualMatch[1] = new ProfileMatch(Profile("Гость"), (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0);

                feature.ApplyDuoAnswer(1, yes: false); // покачивание места с предложением — «Выбрать профиль» (S19)
                Assert.Equal("Press:" + Targets.DuoSlotProfile("Right"), Assert.Single(host.Flow.Events));
                Assert.Empty(host.ProfilesActions.Calls); // фича входа больше не зовёт фичу профилей напрямую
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
