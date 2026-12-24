using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Тесты совпадения сложения (T111f8sa2, BuildMatcher): SetKnownBuilds берёт не больше
    /// двух непустых сложений; совпадение — медиана валидных мерок человека за окно
    /// BuildCompareSec, сходство не меньше PlayerBuildMatchAt; до зрелости окна, без мерок,
    /// с невалидными мерками и с другим сложением человек не совпадает; Reset чистит окна,
    /// известные сложения остаются.
    /// </summary>
    public class BuildMatcherTests
    {
        private const double Dt = 1.0 / 30.0;

        /// <summary>Мерки первого сложения: рост 1,70 м.</summary>
        private static BodyMeasures M0()
        {
            return new BodyMeasures(1.70, 0.40, 0.30, 0.55, 0.85, 0.55, 10.0);
        }

        /// <summary>Мерки второго сложения: рост на 15 см больше, плечи шире на 10 %.</summary>
        private static BodyMeasures M1()
        {
            return new BodyMeasures(1.85, 0.44, 0.30, 0.55, 0.85, 0.55, 10.0);
        }

        /// <summary>Человек кадра.</summary>
        private static PersonAt P(int id, BodyMeasures? measures)
        {
            return new PersonAt(id, 2.0, 0.0, 1.0, measures);
        }

        /// <summary>Подаёт кадр с одним человеком по 1/30 с от fromSec до toSec.</summary>
        private static void Run(BuildMatcher matcher, double fromSec, double toSec, PersonAt person)
        {
            for (var t = fromSec; t <= toSec + 1e-9; t += Dt)
            {
                matcher.Update(t, new List<PersonAt> { person });
            }
        }

        [Fact]
        public void SetKnownBuilds_TakesAtMostTwoNonNull_NullListMeansEntrance()
        {
            var matcher = new BuildMatcher();
            Assert.Equal(0, matcher.BuildCount); // сложения не заданы — вход

            matcher.SetKnownBuilds(new[] { M0(), null!, M1(), M0() });
            Assert.Equal(2, matcher.BuildCount); // нулевые пропущены, больше двух не взято

            matcher.SetKnownBuilds(null!);
            Assert.Equal(0, matcher.BuildCount);
        }

        [Fact]
        public void Matches_OnlyAfterWindowMatures()
        {
            var matcher = new BuildMatcher();
            matcher.SetKnownBuilds(new[] { M0() });
            var person = P(1, M0());

            Run(matcher, 0.0, 0.9, person);
            Assert.False(matcher.Matches(1, 0, 0.933)); // окно ещё не набрало BuildCompareSec

            Run(matcher, 0.933, 1.0, person);
            Assert.True(matcher.Matches(1, 0, 1.0)); // медиана постоянных мерок — точное сходство

            Assert.False(matcher.Matches(2, 0, 1.0)); // человек без окон не совпадает
        }

        [Fact]
        public void NullAndInvalidMeasures_NeverMatch()
        {
            var matcher = new BuildMatcher();
            matcher.SetKnownBuilds(new[] { M0() });

            Run(matcher, 0.0, 2.0, P(1, null));
            Assert.False(matcher.Matches(1, 0, 2.0)); // null мерки в окно не идут

            var invalid = new BodyMeasures(double.NaN, 0.40, 0.30, 0.55, 0.85, 0.55, 10.0);
            Run(matcher, 2.033, 4.0, P(1, invalid));
            Assert.False(matcher.Matches(1, 0, 4.0)); // невалидные мерки не совпадают
        }

        [Fact]
        public void OtherBuild_DoesNotMatch_MatchesAny_FindsSecond()
        {
            var matcher = new BuildMatcher();
            matcher.SetKnownBuilds(new[] { M0(), M1() });
            var person = P(1, M1());

            Run(matcher, 0.0, 1.0, person);
            Assert.False(matcher.Matches(1, 0, 1.0)); // мерки второго сложения против первого
            Assert.True(matcher.Matches(1, 1, 1.0)); // против своего — совпадает
            Assert.True(matcher.MatchesAny(1, 1.0));

            var stranger = P(2, null);
            Run(matcher, 1.033, 2.0, stranger);
            Assert.False(matcher.MatchesAny(2, 2.0)); // без мерок не совпадает ни с одним
        }

        [Fact]
        public void Reset_ClearsWindows_KeepsKnownBuilds()
        {
            var matcher = new BuildMatcher();
            matcher.SetKnownBuilds(new[] { M0() });
            var person = P(1, M0());
            Run(matcher, 0.0, 1.0, person);
            Assert.True(matcher.Matches(1, 0, 1.0));

            matcher.Reset();
            Assert.False(matcher.Matches(1, 0, 1.0)); // окна чисты — человек ещё не совпал
            Assert.Equal(1, matcher.BuildCount); // сложения остались

            Run(matcher, 1.033, 2.1, person);
            Assert.True(matcher.Matches(1, 0, 2.1)); // совпал снова без нового SetKnownBuilds
        }
    }
}
