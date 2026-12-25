// ProfileTextsTests.cs — проверки текстов профиля (T111f8sl21): формат «заходил», строка мерок,
// метры в сантиметрах. Без окна: чистые функции над UserProfile.

using System;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public sealed class ProfileTextsTests
    {
        private static readonly DateTime Utc = new DateTime(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc);

        [Fact]
        public void Cm_rounds_meters_to_whole_centimeters()
        {
            Assert.Equal("178", ProfileTexts.Cm(1.78));
            Assert.Equal("40", ProfileTexts.Cm(0.4));
            Assert.Equal("100", ProfileTexts.Cm(1.0));
        }

        [Fact]
        public void FormatLastUsed_shows_moscow_time()
        {
            // Москва UTC+3 без перехода на летнее время: 10:00 UTC — 13:00
            Assert.Equal("15.01 13:00", ProfileTexts.FormatLastUsed(Utc));
        }

        [Fact]
        public void MeasuresText_without_reference_tells_how_to_measure()
        {
            var profile = UserProfile.Create("Маша", "#7FD3FF", Utc);
            Assert.Equal(
                "Мерки измеряются при входе: встаньте перед сенсором и повторите три движения за призраком",
                ProfileTexts.MeasuresText(profile));
        }

        [Fact]
        public void MeasuresText_lists_six_measures_in_centimeters()
        {
            var version = new BodyMeasures(1.78, 0.40, 0.25, 0.60, 0.90, 0.55, 2.0);
            var profile = UserProfile.Restore("id-1", "Маша", "#7FD3FF", Utc, Utc, new[] { version });
            Assert.Equal(
                "Рост 178 см · плечи 40 см · таз 25 см · руки 60 см · ноги 90 см · торс 55 см",
                ProfileTexts.MeasuresText(profile));
        }
    }
}
