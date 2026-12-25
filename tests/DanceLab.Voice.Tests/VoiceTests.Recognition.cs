using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using DanceLab.Voice;
using Xunit;

namespace DanceLab.Voice.Tests
{
    public partial class VoiceTests
    {
        [Fact]
        public void ModelPresent_ReportsModelDirectory()
        {
            var dir = Path.Combine(Path.GetTempPath(), "dancelab-voice-tests-" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(dir);
                Assert.False(VoiceListener.ModelPresent(dir));
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        }

        [SkippableFact]
        public void Fixtures_RecognizedAsTheirPhrases()
        {
            var modelDir = Environment.GetEnvironmentVariable("DANCELAB_VOSK_MODEL");
            if (string.IsNullOrEmpty(modelDir))
            {
                var rootFromEnv = FindRepoRoot();
                modelDir = rootFromEnv == null ? null : Path.Combine(rootFromEnv, "data", "models", "vosk-model-ru-0.42");
            }
            var root = FindRepoRoot();
            var fixturesDir = root == null ? null : Path.Combine(root, "data", "voice-fixtures");
            var manifestPath = fixturesDir == null ? null : Path.Combine(fixturesDir, "manifest.json");
            Skip.IfNot(!string.IsNullOrEmpty(modelDir) && VoiceListener.ModelPresent(modelDir!),
                "нет модели или фикстур: модель не найдена (" + (modelDir ?? "каталог не определён") + ")");
            Skip.IfNot(manifestPath != null && File.Exists(manifestPath!),
                "нет модели или фикстур: манифест отсутствует (" + (manifestPath ?? "каталог не определён") + ")");

            var entries = JsonSerializer.Deserialize<List<FixtureEntry>>(File.ReadAllBytes(manifestPath!)) ?? new List<FixtureEntry>();
            Skip.IfNot(entries.Count > 0, "нет модели или фикстур: манифест пуст (" + manifestPath! + ")");
            // один слушатель на все фикстуры: большая модель грузится один раз, Stop освобождает распознаватель, а не модель
            using (var listener = new VoiceListener(modelDir!, VoicePhraseTable.Default))
            {
                var commands = new List<VoiceCommand>();
                listener.Command += commands.Add;
                foreach (var entry in entries)
                {
                    var data = ReadPcm(Path.Combine(fixturesDir!, entry.File)); // без заголовка WAV: заголовок как отсчёты мешает распознаванию
                    commands.Clear();
                    listener.Feed(data, data.Length);
                    listener.Stop();
                    var expected = VoicePhraseTable.Default.Parse(entry.Phrase, 1.0, 0.0);
                    Assert.NotNull(expected);
                    Assert.True(commands.Count == 1, "фраза \"" + entry.Phrase + "\": ожидалась ровно одна команда, пришло " + commands.Count + ": " + entry.File);
                    Assert.Equal(expected!.Action, commands[0].Action);
                    Assert.Equal(expected.GenreCode, commands[0].GenreCode);
                    Assert.Equal(expected.TypeNumber, commands[0].TypeNumber);
                }
            }
        }

        /// <summary>Звук фикстуры без заголовка WAV: данные chunk «data».</summary>
        private static byte[] ReadPcm(string path)
        {
            var file = File.ReadAllBytes(path);
            var offset = 12;
            while (offset + 8 <= file.Length)
            {
                var size = BitConverter.ToInt32(file, offset + 4);
                if (System.Text.Encoding.ASCII.GetString(file, offset, 4) == "data")
                {
                    var length = Math.Min(size, file.Length - offset - 8);
                    var pcm = new byte[length];
                    Array.Copy(file, offset + 8, pcm, 0, length);
                    return pcm;
                }

                offset += 8 + size + (size & 1);
            }

            throw new InvalidDataException("В файле нет звуковых данных: " + path);
        }

        /// <summary>Запись манифеста фикстур: файл со звуком и фраза словаря (ключи в манифесте строчные).</summary>
        private sealed class FixtureEntry
        {
            [JsonPropertyName("file")]
            public string File { get; set; } = "";

            [JsonPropertyName("phrase")]
            public string Phrase { get; set; } = "";
        }

        private static string? FindRepoRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "DanceLab.sln")))
                dir = dir.Parent;
            return dir?.FullName;
        }
    }
}
