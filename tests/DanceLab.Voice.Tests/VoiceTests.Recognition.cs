using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
            var entries = SkipIfNoVoiceAssets(out var modelDir, out var fixturesDir);
            // один слушатель на все фикстуры: большая модель грузится один раз, Stop освобождает распознаватель, а не модель
            // FixtureFeedRetry: повторы как в FeedFixture игры, без них подачи нестабильны (T112z-b1-e-k-e)
            using (var listener = new VoiceListener(modelDir, VoicePhraseTable.Default) { FixtureFeedRetry = true })
            {
                var commands = new List<VoiceCommand>();
                listener.Command += commands.Add;
                foreach (var entry in entries)
                {
                    var data = ReadPcm(Path.Combine(fixturesDir, entry.File)); // без заголовка WAV: заголовок как отсчёты мешает распознаванию
                    commands.Clear();
                    var fed = listener.Feed(data, data.Length);
                    listener.Stop();
                    var expected = VoicePhraseTable.Default.Parse(entry.Phrase, 1.0, 0.0);
                    Assert.NotNull(expected);
                    Assert.True(commands.Count == 1, "фраза \"" + entry.Phrase + "\": ожидалась ровно одна команда, пришло " + commands.Count + ": " + entry.File);
                    Assert.Equal(expected!.Action, commands[0].Action);
                    Assert.Equal(expected.GenreCode, commands[0].GenreCode);
                    Assert.Equal(expected.TypeNumber, commands[0].TypeNumber);
                    // итог подачи: команда словаря и число попыток в границе повтора (замечание 10)
                    Assert.True(fed.Matched && fed.Command != null, "итог подачи без команды: " + entry.File);
                    Assert.True(fed.Command.Action == commands[0].Action, "итог подачи: действие " + fed.Command.Action + " вместо " + commands[0].Action + ": " + entry.File);
                    Assert.InRange(fed.Attempts, 1, 6);
                }
            }
        }

        /// <summary>Порядок набора e2e «two-views-duo» (T112z-b1-e-k) без «паузы»: фикстуры
        /// паузы в манифесте нет (T112z-b1-e-k-b), остальные фразы есть; подачи через один
        /// слушатель, тест утверждает список команд каждой подачи, а не финальный текст.</summary>
        private static readonly string[] DuoSequence =
        {
            "два ракурса", "один ракурс", "два ракурса", "два ракурса",
        };

        /// <summary>Последовательность фикстур через один слушатель (T112z-b1-e-k, пункт 3):
        /// каждая подача распознаётся в одну команду независимо от предыдущих подач.</summary>
        [SkippableFact]
        public void FixtureSequence_ThroughOneListener_RecognizesEachFeed()
        {
            var entries = SkipIfNoVoiceAssets(out var modelDir, out var fixturesDir);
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
            using (var listener = new VoiceListener(modelDir, VoicePhraseTable.Default) { FixtureFeedRetry = true })
            {
                var commands = new List<VoiceCommand>();
                listener.Command += commands.Add;
                foreach (var phrase in DuoSequence)
                {
                    var data = ReadPcm(Path.Combine(fixturesDir, files[phrase]));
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

        /// <summary>Подача без повторов (FixtureFeedRetry выключен, состояние по умолчанию):
        /// одна подача фикстуры распознаётся ровно в одну команду словаря; итог подачи несёт
        /// команду и одну попытку (замечания 10 и 13 первого контура).</summary>
        [SkippableFact]
        public void FixtureFeed_WithoutRetry_RecognizedOnce()
        {
            var entries = SkipIfNoVoiceAssets(out var modelDir, out var fixturesDir);
            // по умолчанию FixtureFeedRetry не ставится: подача идёт одной попыткой, Feed сам завершает её Stop
            using (var listener = new VoiceListener(modelDir, VoicePhraseTable.Default))
            {
                var commands = new List<VoiceCommand>();
                listener.Command += commands.Add;
                var data = ReadPcm(Path.Combine(fixturesDir, entries[0].File));
                var fed = listener.Feed(data, data.Length);
                var expected = VoicePhraseTable.Default.Parse(entries[0].Phrase, 1.0, 0.0);
                Assert.NotNull(expected);
                Assert.True(commands.Count == 1, "подача \"" + entries[0].Phrase + "\" без повторов: ожидалась ровно одна команда, пришло " + commands.Count + ": " + entries[0].File);
                Assert.Equal(expected!.Action, commands[0].Action);
                Assert.True(fed.Matched && fed.Command != null, "подача без повторов: итог без команды: " + entries[0].File);
                Assert.True(fed.Attempts == 1, "подача без повторов: ожидалась 1 попытка, сделано " + fed.Attempts + ": " + entries[0].File);
                Assert.True(fed.Command.Action == commands[0].Action, "итог подачи: действие " + fed.Command.Action + " вместо " + commands[0].Action + ": " + entries[0].File);
            }
        }

        /// <summary>Heard на одну подачу фикстуры с повторами зовётся один раз, за принятый
        /// результат (замечание 9 первого контура). Порядок событий воспроизводит повтор:
        /// в ветке повторов Command приходит внутри попытки, отложенный Heard после неё;
        /// на старом коде (Heard внутри HandleResult до Command на каждом итоге попытки)
        /// тест падает на порядке или числе событий уже при первой попытке.</summary>
        [SkippableFact]
        public void FixtureFeed_Retry_HeardFiresOncePerFeed()
        {
            var entries = SkipIfNoVoiceAssets(out var modelDir, out var fixturesDir);
            using (var listener = new VoiceListener(modelDir, VoicePhraseTable.Default) { FixtureFeedRetry = true })
            {
                var events = new List<string>();
                listener.Command += command => events.Add("command: " + command.Action);
                listener.Heard += (text, confidence) => events.Add("heard: " + text);
                var data = ReadPcm(Path.Combine(fixturesDir, entries[0].File));
                listener.Feed(data, data.Length);
                Assert.True(events.Count(e => e.StartsWith("heard", StringComparison.Ordinal)) == 1,
                    "подача \"" + entries[0].Phrase + "\": ожидался один Heard на подачу, события: " + string.Join(" | ", events));
                Assert.True(events.Count == 2, "подача \"" + entries[0].Phrase + "\": ожидались ровно два события (Command и Heard), пришло " + events.Count + ": " + string.Join(" | ", events));
                Assert.True(events[0].StartsWith("command", StringComparison.Ordinal),
                    "Heard должен приходить за принятым результатом после Command, порядок: " + string.Join(" | ", events));
            }
        }

        /// <summary>Неудача подачи фикстуры: тишина не даёт команды, итог несёт признак
        /// неудачи и число сделанных попыток, с повторами ровно 6 (замечание 10 первого контура).</summary>
        [SkippableFact]
        public void FixtureFeed_Silence_ReportsFailureWithAttempts()
        {
            SkipIfNoVoiceAssets(out var modelDir, out _);
            var silence = new byte[32000];
            using (var listener = new VoiceListener(modelDir, VoicePhraseTable.Default) { FixtureFeedRetry = true })
            {
                var commands = new List<VoiceCommand>();
                listener.Command += commands.Add;
                var fed = listener.Feed(silence, silence.Length);
                Assert.False(fed.Matched);
                Assert.Null(fed.Command);
                Assert.True(fed.Attempts == 6, "тишина с повторами: ожидалось 6 попыток, сделано " + fed.Attempts);
                Assert.True(commands.Count == 0, "тишина дала команды: " + commands.Count);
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

        /// <summary>Модель и манифест фикстур есть, иначе тест пропускается; возвращает записи манифеста.</summary>
        private static List<FixtureEntry> SkipIfNoVoiceAssets(out string modelDir, out string fixturesDir)
        {
            modelDir = ResolveDir("DANCELAB_VOSK_MODEL", "data", "models", "vosk-model-ru-0.42") ?? "";
            fixturesDir = ResolveDir("DANCELAB_VOSK_FIXTURES", "data", "voice-fixtures") ?? "";
            var manifestPath = fixturesDir.Length == 0 ? null : Path.Combine(fixturesDir, "manifest.json");
            Skip.IfNot(modelDir.Length > 0 && VoiceListener.ModelPresent(modelDir),
                "нет модели или фикстур: модель не найдена (" + (modelDir.Length == 0 ? "каталог не определён" : modelDir) + ")");
            Skip.IfNot(manifestPath != null && File.Exists(manifestPath),
                "нет модели или фикстур: манифест отсутствует (" + (manifestPath ?? "каталог не определён") + ")");
            var entries = JsonSerializer.Deserialize<List<FixtureEntry>>(File.ReadAllBytes(manifestPath!)) ?? new List<FixtureEntry>();
            Skip.IfNot(entries.Count > 0, "нет модели или фикстур: манифест пуст (" + manifestPath! + ")");
            return entries;
        }

        /// <summary>Каталог из переменной окружения или от корня репозитория: модель
        /// DANCELAB_VOSK_MODEL, фикстуры DANCELAB_VOSK_FIXTURES (T112z-b1-e-k), только чтение.</summary>
        private static string? ResolveDir(string envName, params string[] parts)
        {
            var env = Environment.GetEnvironmentVariable(envName);
            return string.IsNullOrEmpty(env) ? RepoPath(parts) : env;
        }

        /// <summary>Путь от корня репозитория (DanceLab.sln) или null.</summary>
        private static string? RepoPath(params string[] parts)
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "DanceLab.sln")))
                dir = dir.Parent;
            return dir == null ? null : Path.Combine(new[] { dir.FullName }.Concat(parts).ToArray());
        }
    }
}
