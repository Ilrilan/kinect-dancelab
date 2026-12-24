// T111f8si2: тесты вынесенного из voice_probe/Program.cs: контракт записи манифеста
// FixtureSynthesizer.ManifestEntry (имена ключей из JsonPropertyName, разбор манифеста,
// который пишет SynthesizeFixtures, круг сериализации как в SynthesizeNewFixtures) и
// Program.DefaultModelPath, через который FixtureChecker и MicrophoneListener берут модель.

using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using VoiceProbe;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Запись манифеста фикстур FixtureSynthesizer.ManifestEntry (T111f8si2).</summary>
    public class FixtureSynthesizerTests
    {
        [Fact]
        public void Serialize_UsesManifestKeysOfFileAndPhrase()
        {
            var entry = new FixtureSynthesizer.ManifestEntry { File = "raz-dva.wav", Phrase = "raz dva" };
            Assert.Equal("{\"file\":\"raz-dva.wav\",\"phrase\":\"raz dva\"}",
                JsonSerializer.Serialize(entry));
        }

        [Fact]
        public void Parse_ManualManifestArray_GivesFileAndPhrase()
        {
            // Формат, которым SynthesizeFixtures пишет manifest.json: пары файл-фраза.
            const string manifest = "[{\"file\":\"privet.wav\",\"phrase\":\"privet\"}]";
            var entries = JsonSerializer.Deserialize<List<FixtureSynthesizer.ManifestEntry>>(manifest);
            Assert.NotNull(entries);
            var entry = Assert.Single(entries);
            Assert.Equal("privet.wav", entry.File);
            Assert.Equal("privet", entry.Phrase);
        }

        [Fact]
        public void RoundTrip_ListKeepsOrderAndFields()
        {
            // Формат, которым SynthesizeNewFixtures дописывает манифест: новые записи в конец.
            var entries = new List<FixtureSynthesizer.ManifestEntry>
            {
                new FixtureSynthesizer.ManifestEntry { File = "a.wav", Phrase = "raz" },
                new FixtureSynthesizer.ManifestEntry { File = "b.wav", Phrase = "dva" },
            };
            var json = JsonSerializer.Serialize(entries);
            var parsed = JsonSerializer.Deserialize<List<FixtureSynthesizer.ManifestEntry>>(json);
            Assert.NotNull(parsed);
            Assert.Equal(2, parsed.Count);
            Assert.Equal("a.wav", parsed[0].File);
            Assert.Equal("raz", parsed[0].Phrase);
            Assert.Equal("b.wav", parsed[1].File);
            Assert.Equal("dva", parsed[1].Phrase);
        }

        [Fact]
        public void MissingKeys_GiveEmptyStrings()
        {
            var entry = JsonSerializer.Deserialize<FixtureSynthesizer.ManifestEntry>("{}");
            Assert.NotNull(entry);
            Assert.Equal("", entry.File);
            Assert.Equal("", entry.Phrase);
        }

        [Fact]
        public void DefaultModelPath_IsDataModelsVoskFromRoot()
        {
            Assert.Equal(
                Path.Combine("root", "data", "models", "vosk-model-ru-0.42"),
                Program.DefaultModelPath("root"));
            Assert.EndsWith(
                Path.Combine("data", "models", "vosk-model-ru-0.42"),
                Program.DefaultModelPath(null));
        }
    }
}
