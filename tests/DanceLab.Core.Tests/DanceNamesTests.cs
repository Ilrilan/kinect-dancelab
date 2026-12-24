using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Полные названия танцев (T111f8sa5): ступени связок, полный танец,
    /// перегрузка по частям, пустые части без исключения.</summary>
    public class DanceNamesTests
    {
        [Fact]
        public void ComboLevels()
        {
            Assert.Equal("Локинг · базовая связка 3",
                DanceNames.RecommendationName(new DanceRef("b3", "LO", "Локинг", false, false, "3", 120.0, "X")));
            Assert.Equal("Локинг · продвинутая связка 3",
                DanceNames.RecommendationName(new DanceRef("a3", "LO", "Локинг", true, false, "3", 120.0, "X")));
        }

        [Fact]
        public void FullDance_WithTitle()
        {
            Assert.Equal("Брейк · AlphaTeam",
                DanceNames.RecommendationName(new DanceRef("f1", "BR", "Брейк", false, true, "", 120.0, "AlphaTeam")));
        }

        [Fact]
        public void FullDance_WithoutTitle()
        {
            Assert.Equal("Локинг · Танец 3",
                DanceNames.RecommendationName(new DanceRef("f1", "LO", "Локинг", false, true, "3", 120.0, "")));
            Assert.Equal("Локинг · Танец",
                DanceNames.RecommendationName(new DanceRef("f2", "LO", "Локинг", false, true, "", 120.0, "")));
        }

        [Fact]
        public void PartsOverload_MatchesDanceRefOverload()
        {
            var dances = new[]
            {
                new DanceRef("b3", "LO", "Локинг", false, false, "3", 120.0, "Metallic Funk"),
                new DanceRef("a3", "LO", "Локинг", true, false, "3", 120.0, "Lock It Up"),
                new DanceRef("f1", "BR", "Брейк", false, true, "", 120.0, "AlphaTeam"),
                new DanceRef("f2", "LO", "Локинг", false, true, "3", 120.0, "")
            };
            foreach (var dance in dances)
            {
                Assert.Equal(DanceNames.RecommendationName(dance),
                    DanceNames.RecommendationName(dance.GenreName, dance.Advanced, dance.Full,
                        dance.TypeNo, dance.Title));
            }
        }

        [Fact]
        public void PartsOverload_NullParts_NoException()
        {
            Assert.Equal("Локинг · базовая связка",
                DanceNames.RecommendationName("Локинг", false, false, null, null));
            Assert.Equal("Локинг · продвинутая связка",
                DanceNames.RecommendationName("Локинг", true, false, null, "Metallic Funk"));
            Assert.Equal("Локинг · Танец",
                DanceNames.RecommendationName("Локинг", false, true, null, null));
        }
    }
}
