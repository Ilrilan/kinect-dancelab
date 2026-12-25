using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Поверхность VoiceStateResolver (T111f8sl13): статус по фактам — настройки (S156),
    /// клавиша V (S90), модель (S85), устройство (S86), экран (S84). Вынесено из VoiceController.</summary>
    public class VoiceStateResolverTests
    {
        [Fact]
        public void Resolve_VoiceNotAllowed_IsOff_DespiteEverythingElse()
        {
            Assert.Equal(VoiceStatus.Off, VoiceStateResolver.Resolve(voiceAllowed: false, enabled: true, modelPresent: true, hasDevice: true, allowed: true));
        }

        [Fact]
        public void Resolve_DisabledByKey_IsOff()
        {
            Assert.Equal(VoiceStatus.Off, VoiceStateResolver.Resolve(voiceAllowed: true, enabled: false, modelPresent: true, hasDevice: true, allowed: true));
        }

        [Fact]
        public void Resolve_NoModel_IsNoModel()
        {
            Assert.Equal(VoiceStatus.NoModel, VoiceStateResolver.Resolve(voiceAllowed: true, enabled: true, modelPresent: false, hasDevice: true, allowed: true));
        }

        [Fact]
        public void Resolve_NoDevice_IsNoDevice()
        {
            Assert.Equal(VoiceStatus.NoDevice, VoiceStateResolver.Resolve(voiceAllowed: true, enabled: true, modelPresent: true, hasDevice: false, allowed: true));
        }

        [Fact]
        public void Resolve_ScreenAllowed_IsListening()
        {
            Assert.Equal(VoiceStatus.Listening, VoiceStateResolver.Resolve(voiceAllowed: true, enabled: true, modelPresent: true, hasDevice: true, allowed: true));
        }

        [Fact]
        public void Resolve_ScreenNotAllowed_IsDisabled()
        {
            Assert.Equal(VoiceStatus.Disabled, VoiceStateResolver.Resolve(voiceAllowed: true, enabled: true, modelPresent: true, hasDevice: true, allowed: false));
        }
    }
}
