using System;
using System.IO;
using DanceLab.Voice;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Поверхность VoiceDeviceProbe (T111f8sl13): проверка наличия модели Vosk (S85) и
    /// поиск микрофонного массива сенсора (S86). Вынесено из VoiceController.</summary>
    public class VoiceDeviceProbeTests
    {
        [Fact]
        public void IsModelPresent_MissingDir_IsFalse()
        {
            var missing = Path.Combine(Path.GetTempPath(), "t111f8sl13-" + Guid.NewGuid().ToString("N"));
            Assert.False(VoiceDeviceProbe.IsModelPresent(missing));
        }

        [Fact]
        public void IsModelPresent_FullLayout_IsTrue()
        {
            var root = Path.Combine(Path.GetTempPath(), "t111f8sl13-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(root, "am"));
            Directory.CreateDirectory(Path.Combine(root, "ivector"));
            File.WriteAllBytes(Path.Combine(root, "am", "final.mdl"), new byte[] { 1 });
            File.WriteAllBytes(Path.Combine(root, "ivector", "final.ie"), new byte[] { 1 });
            try
            {
                Assert.True(VoiceDeviceProbe.IsModelPresent(root));
            }
            finally
            {
                Directory.Delete(root, true);
            }
        }

        [Fact]
        public void IsModelPresent_PartialLayout_IsFalse()
        {
            var root = Path.Combine(Path.GetTempPath(), "t111f8sl13-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(root, "am"));
            File.WriteAllBytes(Path.Combine(root, "am", "final.mdl"), new byte[] { 1 });
            try
            {
                Assert.False(VoiceDeviceProbe.IsModelPresent(root));
            }
            finally
            {
                Directory.Delete(root, true);
            }
        }

        [Fact]
        public void FindDevice_Result_IsNullOrArrayName()
        {
            var name = VoiceDeviceProbe.FindDevice();
            Assert.True(name == null || name.IndexOf(VoiceListener.DefaultDevicePart, StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }
}
