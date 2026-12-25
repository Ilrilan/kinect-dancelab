using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Текст индикатора голоса в шапке и ширина полосы уровня (T111f8sl12,
    /// specs/player/trial-voice-menu.md, S86, S88, T82): статусы, фраза и «слушаю»,
    /// клампинг уровня 0..1. Без окна: чистые функции текста и ширины.</summary>
    public class VoiceHeaderTextTests
    {
        [Fact]
        public void NoModel_ReturnsUnavailableText()
        {
            Assert.Equal("голос недоступен", VoiceHeaderText.For(VoiceStatus.NoModel, "фраза"));
        }

        [Fact]
        public void NoDevice_ReturnsNoDeviceText()
        {
            Assert.Equal("нет микрофона", VoiceHeaderText.For(VoiceStatus.NoDevice, "фраза"));
        }

        [Fact]
        public void Off_ReturnsOffText()
        {
            Assert.Equal("выключен", VoiceHeaderText.For(VoiceStatus.Off, "фраза"));
        }

        [Fact]
        public void Disabled_ReturnsLastPhrase()
        {
            Assert.Equal("последняя фраза", VoiceHeaderText.For(VoiceStatus.Disabled, "последняя фраза"));
        }

        [Fact]
        public void Listening_ReturnsLastPhrase()
        {
            Assert.Equal("последняя фраза", VoiceHeaderText.For(VoiceStatus.Listening, "последняя фраза"));
        }

        [Fact]
        public void ListeningWithoutPhrase_ReturnsListening()
        {
            Assert.Equal("слушаю", VoiceHeaderText.For(VoiceStatus.Listening, string.Empty));
        }

        [Fact]
        public void LevelWidth_ClampsLevelTo0And1()
        {
            Assert.Equal(0.0, VoiceHeaderText.LevelWidth(-0.5), 5);
            Assert.Equal(30.0, VoiceHeaderText.LevelWidth(0.5), 5);
            Assert.Equal(60.0, VoiceHeaderText.LevelWidth(2.0), 5);
        }
    }
}
