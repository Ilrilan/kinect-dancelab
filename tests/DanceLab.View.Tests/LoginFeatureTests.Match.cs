// T111f4 (шаг второй): факты фичи входа — MatchKind по данным совпадения и пороги
// LoginMatch, те же, что ряды кнопок вида (specs/player/trial-pregame-states.md,
// таблица «Вход (экран Login)», поправка 10:10). Подачу события LoginOutcome по окончании
// счёта и при перезапуске в заглушке не довести: ветки StepRitual требуют кадра сенсора
// или демо-трека руководителя, у заглушки хоста их нет; подаваемый состав исходов
// проверяют строки таблицы (PlayerFlowPreGameLoginStepRowsTests.cs).

using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class LoginFeatureTests
    {
        private static ProfileMatch Match(UserProfile? profile, double similarity)
        {
            return new ProfileMatch(profile, similarity);
        }

        /// <summary>(1) MatchKind по данным совпадения после оконченного счёта:
        /// профиль узнан — Known, предложен — Suggest, совпадения нет — None.</summary>
        [Fact]
        public void MatchKind_FollowsMatchData()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost
                {
                    LastRitualState = Done(),
                    RitualMatch = Match(Profile("Аня"), 1.0),
                };
                var feature = new LoginFeature(host, new StubView(), null,
                    () => host.ProfilesActions, host.SceneCheckActions, new FlowRecorder());
                Assert.Equal("Known", feature.MatchKind());

                host.RitualMatch = Match(Profile("Боря"), (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2);
                Assert.Equal("Suggest", feature.MatchKind());

                host.RitualMatch = Match(null, 0.0);
                Assert.Equal("None", feature.MatchKind());
            });
        }

        /// <summary>(2) Пороги LoginMatch — пороги рядов кнопок вида (известности
        /// ProfileMatcher): на KnownAt профиль узнан, ниже KnownAt и не ниже SuggestAt —
        /// предложен, ниже SuggestAt или без профиля — совпадения нет; в перезаписи
        /// мерок финальной фазы нет.</summary>
        [Fact]
        public void LoginMatch_UsesMatcherThresholds()
        {
            var state = Done();
            var profile = Profile("Аня");

            var known = LoginFeature.LoginMatch(state, Match(profile, ProfileMatcher.KnownAt), false);
            Assert.True(known.Final);
            Assert.True(known.Known);
            Assert.True(known.Suggest);

            var between = LoginFeature.LoginMatch(
                state, Match(profile, (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2), false);
            Assert.False(between.Known);
            Assert.True(between.Suggest);

            Assert.False(LoginFeature.LoginMatch(state, Match(profile, ProfileMatcher.SuggestAt / 2), false).Suggest);
            Assert.False(LoginFeature.LoginMatch(state, Match(null, 1.0), false).Known);

            var remeasure = LoginFeature.LoginMatch(state, Match(profile, 1.0), true);
            Assert.False(remeasure.Final);
            Assert.False(remeasure.Known);
        }
    }
}
