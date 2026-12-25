using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class AdvisorPromptsTests
    {
        [Fact]
        public void RecommendationName_ThreeLevels()
        {
            Assert.Equal("Локинг · базовая связка 3",
                AdvisorPrompts.RecommendationName(new DanceRef("b3", "LO", "Локинг", false, false, "3", 120.0, "X")));
            Assert.Equal("Локинг · продвинутая связка 3",
                AdvisorPrompts.RecommendationName(new DanceRef("a3", "LO", "Локинг", true, false, "3", 120.0, "X")));
            Assert.Equal("Брейк · AlphaTeam",
                AdvisorPrompts.RecommendationName(new DanceRef("f1", "BR", "Брейк", false, true, "", 120.0, "AlphaTeam")));
        }

        /// <summary>Полный танец без названия: с номером «Танец N», без номера просто «Танец».</summary>
        [Fact]
        public void RecommendationName_FullWithoutTitle()
        {
            Assert.Equal("Локинг · Танец 3",
                AdvisorPrompts.RecommendationName(new DanceRef("f1", "LO", "Локинг", false, true, "3", 120.0, "")));
            Assert.Equal("Локинг · Танец",
                AdvisorPrompts.RecommendationName(new DanceRef("f2", "LO", "Локинг", false, true, "", 120.0, "")));
        }

        /// <summary>Перегрузка по частям даёт тот же текст, что перегрузка по DanceRef.</summary>
        [Fact]
        public void RecommendationName_PartsOverload_MatchesDanceRef()
        {
            var dances = new[]
            {
                new DanceRef("b3", "LO", "Локинг", false, false, "3", 120.0, "Metallic Funk"),
                new DanceRef("a3", "LO", "Локинг", true, false, "3", 120.0, "Lock It Up"),
                new DanceRef("f1", "BR", "Брейк", false, true, "", 120.0, "AlphaTeam"),
                new DanceRef("f2", "LO", "Локинг", false, true, "3", 120.0, ""),
                new DanceRef("f3", "LO", "Локинг", false, true, "", 120.0, "")
            };
            foreach (var dance in dances)
            {
                Assert.Equal(AdvisorPrompts.RecommendationName(dance),
                    AdvisorPrompts.RecommendationName(dance.GenreName, dance.Advanced, dance.Full,
                        dance.TypeNo, dance.Title));
            }
        }

        /// <summary>Пустая ссылка вместо номера или названия читается как пустая строка, без исключения;
        /// у связки без номера нет пробела на конце.</summary>
        [Fact]
        public void RecommendationName_PartsOverload_NullParts_NoException()
        {
            Assert.Equal("Локинг · базовая связка",
                AdvisorPrompts.RecommendationName("Локинг", false, false, null, null));
            Assert.Equal("Локинг · продвинутая связка",
                AdvisorPrompts.RecommendationName("Локинг", true, false, null, "Metallic Funk"));
            Assert.Equal("Локинг · Танец",
                AdvisorPrompts.RecommendationName("Локинг", false, true, null, null));
        }
    }
}
