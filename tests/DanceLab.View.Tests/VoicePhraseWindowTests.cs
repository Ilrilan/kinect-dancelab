using System;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Поверхность VoicePhraseWindow (T111f8sl13): последняя фраза видна PhraseShowSec
    /// секунд, потом пусто. Вынесено из VoiceController.</summary>
    public class VoicePhraseWindowTests
    {
        [Fact]
        public void Current_WithoutSet_IsEmpty()
        {
            Assert.Equal(string.Empty, new VoicePhraseWindow().Current);
        }

        [Fact]
        public void Set_MakesPhraseVisible()
        {
            var window = new VoicePhraseWindow();
            window.Set("да");
            Assert.Equal("да", window.Current);
        }

        [Fact]
        public void Set_Twice_ShowsLatest()
        {
            var window = new VoicePhraseWindow();
            window.Set("нет");
            window.Set("да");
            Assert.Equal("да", window.Current);
        }

        [Fact]
        public void Set_OldMoment_IsEmpty()
        {
            var window = new VoicePhraseWindow();
            window.Set("да", DateTime.UtcNow - TimeSpan.FromSeconds(VoiceController.PhraseShowSec + 1.0));
            Assert.Equal(string.Empty, window.Current);
        }

        [Fact]
        public void Set_MomentInsideWindow_IsVisible()
        {
            var window = new VoicePhraseWindow();
            window.Set("да", DateTime.UtcNow - TimeSpan.FromSeconds(VoiceController.PhraseShowSec - 1.0));
            Assert.Equal("да", window.Current);
        }
    }
}
