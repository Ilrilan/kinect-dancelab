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
            var modelDir = ResolveModelDir();
            var fixturesDir = ResolveFixturesDir();
            var manifestPath = fixturesDir == null ? null : Path.Combine(fixturesDir, "manifest.json");
            Skip.IfNot(!string.IsNullOrEmpty(modelDir) && VoiceListener.ModelPresent(modelDir!),
                "нет модели или фикстур: модель не найдена (" + (modelDir ?? "каталог не определён") + ")");
            Skip.IfNot(manifestPath != null && File.Exists(manifestPath!),
                "нет модели или фикстур: манифест отсутствует (" + (manifestPath ?? "каталог не определён") + ")");

            var entries = JsonSerializer.Deserialize<List<FixtureEntry>>(File.ReadAllBytes(manifestPath!)) ?? new List<FixtureEntry>();
            Skip.IfNot(entries.Count > 0, "нет модели или фикстур: манифест пуст (" + manifestPath! + ")");
            // один слушатель на все фикстуры: большая модель грузится один раз, Stop освобождает распознаватель, а не модель
            // FixtureFeedRetry: повторы как в FeedFixture игры, без них подачи нестабильны (T112z-b1-e-k-e)
            using (var listener = new VoiceListener(modelDir!, VoicePhraseTable.Default) { FixtureFeedRetry = true })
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

        /// <summary>Порядок набора e2e «two-views-duo» (T112z-b1-e-k) без «паузы»: фикстуры
        /// паузы в манифесте нет (T112z-b1-e-k-b), остальные фразы есть; подачи через один
        /// слушатель, финальный текст не должен зависеть от предыдущих подач.</summary>
        private static readonly string[] DuoSequence =
        {
            "два ракурса", "один ракурс", "два ракурса", "два ракурса",
        };

        /// <summary>Последовательность фикстур через один слушатель (T112z-b1-e-k, пункт 3):
        /// каждая подача распознаётся в одну команду независимо от предыдущих подач.</summary>
        [SkippableFact]
        public void FixtureSequence_ThroughOneListener_RecognizesEachFeed()
        {
            var modelDir = ResolveModelDir();
            var fixturesDir = ResolveFixturesDir();
            var manifestPath = fixturesDir == null ? null : Path.Combine(fixturesDir, "manifest.json");
            Skip.IfNot(!string.IsNullOrEmpty(modelDir) && VoiceListener.ModelPresent(modelDir!),
                "нет модели или фикстур: модель не найдена (" + (modelDir ?? "каталог не определён") + ")");
            Skip.IfNot(manifestPath != null && File.Exists(manifestPath!),
                "нет модели или фикстур: манифест отсутствует (" + (manifestPath ?? "каталог не определён") + ")");

            var entries = JsonSerializer.Deserialize<List<FixtureEntry>>(File.ReadAllBytes(manifestPath!)) ?? new List<FixtureEntry>();
            var files = new Dictionary<string, string>();
            foreach (var entry in entries)
            {
                if (!files.ContainsKey(entry.Phrase))
                {
                    files[entry.Phrase] = entry.File;
                }
            }

            var missing = new List<string>();
            foreach (var phrase in DuoSequence)
            {
                if (!files.ContainsKey(phrase))
                {
                    missing.Add(phrase);
                }
            }

            Skip.IfNot(missing.Count == 0, "нет фикстур для фраз: " + string.Join(", ", missing));
            // один слушатель на всю последовательность: подача и Stop на каждую фразу, как в e2e
            // FixtureFeedRetry: повторы как в FeedFixture игры, без них подачи нестабильны (T112z-b1-e-k-e)
            using (var listener = new VoiceListener(modelDir!, VoicePhraseTable.Default) { FixtureFeedRetry = true })
            {
                var commands = new List<VoiceCommand>();
                listener.Command += commands.Add;
                foreach (var phrase in DuoSequence)
                {
                    var data = ReadPcm(Path.Combine(fixturesDir!, files[phrase]));
                    commands.Clear();
                    listener.Feed(data, data.Length);
                    listener.Stop();
                    var expected = VoicePhraseTable.Default.Parse(phrase, 1.0, 0.0);
                    Assert.NotNull(expected);
                    Assert.True(commands.Count == 1, "подача \"" + phrase + "\": ожидалась ровно одна команда, пришло " + commands.Count + ", услышано: " + (commands.Count == 0 ? "ничего" : string.Join(" | ", commands.ConvertAll(c => c.Text + " (" + c.Action + ")"))) + ": " + files[phrase]);
                    Assert.True(expected!.Action == commands[0].Action, "подача \"" + phrase + "\": действие " + commands[0].Action + " вместо " + expected.Action + ", услышано: " + commands[0].Text + ": " + files[phrase]);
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

        /// <summary>Каталог модели: переменная окружения DANCELAB_VOSK_MODEL, иначе
        /// data/models/vosk-model-ru-0.42 от корня репозитория.</summary>
        private static string? ResolveModelDir()
        {
            var modelDir = Environment.GetEnvironmentVariable("DANCELAB_VOSK_MODEL");
            if (!string.IsNullOrEmpty(modelDir))
            {
                return modelDir;
            }

            var root = FindRepoRoot();
            return root == null ? null : Path.Combine(root, "data", "models", "vosk-model-ru-0.42");
        }

        /// <summary>Каталог фикстур: переменная окружения DANCELAB_VOSK_FIXTURES (T112z-b1-e-k),
        /// иначе data/voice-fixtures от корня репозитория. Только чтение.</summary>
        private static string? ResolveFixturesDir()
        {
            var fixturesDir = Environment.GetEnvironmentVariable("DANCELAB_VOSK_FIXTURES");
            if (!string.IsNullOrEmpty(fixturesDir))
            {
                return fixturesDir;
            }

            var root = FindRepoRoot();
            return root == null ? null : Path.Combine(root, "data", "voice-fixtures");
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
