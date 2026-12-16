using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using DanceLab.Voice;
using Xunit;

namespace DanceLab.Voice.Tests
{
    public class VoiceTests
    {
        /// <summary>Все 26 фраз словаря с ожидаемыми действиями и параметрами (specs/player/trial-voice-menu.md, T80).</summary>
        private static readonly (string Phrase, VoiceAction Action, string? Genre, int? Type)[] DictionaryCases =
        {
            ("балетный джаз", VoiceAction.Style, "JB", null),
            ("брейк", VoiceAction.Style, "BR", null),
            ("ваак", VoiceAction.Style, "WA", null),
            ("стрит", VoiceAction.Style, "JS", null),
            ("крамп", VoiceAction.Style, "KR", null),
            ("эль эй", VoiceAction.Style, "LH", null),
            ("лок", VoiceAction.Style, "LO", null),
            ("поп музыка", VoiceAction.Style, "PO", null),
            ("хип хоп", VoiceAction.Style, "MH", null),
            ("хаус", VoiceAction.Style, "HO", null),
            ("все", VoiceAction.FilterAll, null, null),
            ("базовые", VoiceAction.FilterBasic, null, null),
            ("продвинутые", VoiceAction.FilterAdvanced, null, null),
            ("тип ноль", VoiceAction.OpenType, null, 0),
            ("тип один", VoiceAction.OpenType, null, 1),
            ("тип два", VoiceAction.OpenType, null, 2),
            ("тип три", VoiceAction.OpenType, null, 3),
            ("тип четыре", VoiceAction.OpenType, null, 4),
            ("тип пять", VoiceAction.OpenType, null, 5),
            ("профиль", VoiceAction.Profile, null, null),
            ("старт", VoiceAction.Start, null, null),
            ("назад", VoiceAction.Back, null, null),
            ("готово", VoiceAction.Done, null, null),
            ("дальше", VoiceAction.Resume, null, null),
            ("заново", VoiceAction.Restart, null, null),
            ("к трекам", VoiceAction.ToTracks, null, null),
        };

        [Fact]
        public void PhraseTable_EachPhraseMapsToItsAction()
        {
            Assert.Equal(26, DictionaryCases.Length);
            foreach (var (phrase, action, genre, type) in DictionaryCases)
            {
                var command = VoicePhraseTable.Default.Parse(phrase, 0.9, 1.5);
                Assert.NotNull(command);
                Assert.Equal(phrase, command!.Text);
                Assert.Equal(action, command.Action);
                Assert.Equal(genre, command.GenreCode);
                Assert.Equal(type, command.TypeNumber);
                Assert.Equal(0.9, command.Confidence);
                Assert.Equal(1.5, command.EndSec);
            }
        }

        [Fact]
        public void PhraseTable_CountIs26()
        {
            Assert.Equal(26, VoicePhraseTable.Default.Phrases.Count);
        }

        [Fact]
        public void PhraseTable_CaseAndSpacesDoNotMatter()
        {
            var exactStart = VoicePhraseTable.Default.Parse("старт", 0.5, 1.0);
            var upperStart = VoicePhraseTable.Default.Parse("  СТАРТ  ", 0.5, 1.0);
            Assert.NotNull(exactStart);
            Assert.NotNull(upperStart);
            Assert.Equal(exactStart!.Action, upperStart!.Action);
            Assert.Equal(VoiceAction.Start, upperStart.Action);
            Assert.Null(upperStart.GenreCode);
            Assert.Null(upperStart.TypeNumber);
            Assert.Equal("старт", upperStart.Text);

            var exactType = VoicePhraseTable.Default.Parse("тип пять", 0.5, 1.0);
            var spacedType = VoicePhraseTable.Default.Parse("тип   пять", 0.5, 1.0);
            Assert.NotNull(exactType);
            Assert.NotNull(spacedType);
            Assert.Equal(exactType!.Action, spacedType!.Action);
            Assert.Equal(5, spacedType.TypeNumber); // номера типов как на карточках записей: «тип пять» = 5
            Assert.Equal("тип пять", spacedType.Text);
        }

        [Fact]
        public void PhraseTable_VariantsMapToTheirCommand()
        {
            // варианты произношения: измерено 16.12.2026 на синтезированных фразах большой моделью без переразбора
            Assert.Equal(17, VoicePhraseTable.Default.Variants.Count);
            foreach (var (variant, canonical) in new[]
            {
                ("джаз", "балетный джаз"),
                ("вакинг", "ваак"), ("вэйлок", "ваак"), ("вак", "ваак"),
                ("гранд", "крамп"), ("крамп стиль", "крамп"),
                ("эл эй", "эль эй"), ("эй", "эль эй"), ("лос анджелес", "эль эй"),
                ("локинг", "лок"), ("лок стиль", "лок"), ("блок", "лок"), ("блог", "лок"),
                ("поп", "поп музыка"), ("поп-музыка", "поп музыка"),
                ("к треком", "к трекам"), ("к списку", "к трекам"), ("треки", "к трекам"), ("типа один", "тип один"),
            })
            {
                var command = VoicePhraseTable.Default.Parse(variant, 0.5, 1.0);
                var expected = VoicePhraseTable.Default.Parse(canonical, 0.5, 1.0);
                Assert.NotNull(command);
                Assert.NotNull(expected);
                Assert.Equal(canonical, command!.Text);
                Assert.Equal(expected!.Action, command.Action);
                Assert.Equal(expected.GenreCode, command.GenreCode);
                Assert.Equal(expected.TypeNumber, command.TypeNumber);
            }
        }

        [Fact]
        public void PhraseTable_UnknownTextGivesNull()
        {
            Assert.Null(VoicePhraseTable.Default.Parse("привет", 0.5, 1.0));
            Assert.Null(VoicePhraseTable.Default.Parse("", 0.5, 1.0));
            Assert.Null(VoicePhraseTable.Default.Parse("старт и дальше", 0.5, 1.0));
        }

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
