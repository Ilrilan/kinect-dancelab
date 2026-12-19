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
        /// <summary>Все 57 фраз словаря с ожидаемыми действиями и параметрами (specs/player/trial-labels.md, T87;
        /// скорость — trial-voice-menu.md, S92; полные танцы — trial-catalog.md, раздел 12;
        /// ракурс — trial-voice-menu.md, S93; число ракурсов — trial-reference-views.md, S134, T109zc;
        /// «да», «готово» и «нет» — trial-scene.md, S121, T110c; листание страниц — trial-voice-menu.md,
        /// S87, правило «Листание голосом (T110x2)», T110x2a).</summary>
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
            ("урбан", VoiceAction.Style, "UR", null),
            ("корейский поп", VoiceAction.Style, "KP", null),
            ("микс", VoiceAction.Style, "MX", null),
            ("китайский классический", VoiceAction.Style, "CC", null),
            ("китайский народный", VoiceAction.Style, "CF", null),
            ("классический джаз", VoiceAction.Style, "JZ", null),
            ("чарльстон", VoiceAction.Style, "CH", null),
            ("тэп", VoiceAction.Style, "TP", null),
            ("свободный стиль", VoiceAction.Style, "CA", null),
            ("базовые", VoiceAction.FilterBasic, null, null),
            ("продвинутые", VoiceAction.FilterAdvanced, null, null),
            ("полные", VoiceAction.FilterFull, null, null),
            ("связка ноль", VoiceAction.OpenType, null, 0),
            ("связка один", VoiceAction.OpenType, null, 1),
            ("связка два", VoiceAction.OpenType, null, 2),
            ("связка три", VoiceAction.OpenType, null, 3),
            ("связка четыре", VoiceAction.OpenType, null, 4),
            ("связка пять", VoiceAction.OpenType, null, 5),
            ("выбрать профиль", VoiceAction.Profile, null, null),
            ("старт", VoiceAction.Start, null, null),
            ("назад", VoiceAction.Back, null, null),
            ("продолжить", VoiceAction.Resume, null, null),
            ("сначала", VoiceAction.Restart, null, null),
            ("к трекам", VoiceAction.ToTracks, null, null),
            ("медленнее", VoiceAction.SpeedDown, null, null),
            ("быстрее", VoiceAction.SpeedUp, null, null),
            ("обычная скорость", VoiceAction.SpeedNormal, null, null),
            // ракурс голосом (S93, T108a; ориентация по кадрам T108e): номер положения в TypeNumber,
            // «спереди» 1 (лицо), «сзади» 5 (спина), «слева» 7, «справа» 3
            ("ракурс один", VoiceAction.ViewAngle, null, 1),
            ("ракурс два", VoiceAction.ViewAngle, null, 2),
            ("ракурс три", VoiceAction.ViewAngle, null, 3),
            ("ракурс четыре", VoiceAction.ViewAngle, null, 4),
            ("ракурс пять", VoiceAction.ViewAngle, null, 5),
            ("ракурс шесть", VoiceAction.ViewAngle, null, 6),
            ("ракурс семь", VoiceAction.ViewAngle, null, 7),
            ("ракурс восемь", VoiceAction.ViewAngle, null, 8),
            ("ракурс девять", VoiceAction.ViewAngle, null, 9),
            ("ракурс спереди", VoiceAction.ViewAngle, null, 1),
            ("ракурс сзади", VoiceAction.ViewAngle, null, 5),
            ("ракурс слева", VoiceAction.ViewAngle, null, 7),
            ("ракурс справа", VoiceAction.ViewAngle, null, 3),
            // число ракурсов эталона (S134, T109zc): переключение на карточке записи и на паузе
            ("два ракурса", VoiceAction.ViewsTwo, null, null),
            ("один ракурс", VoiceAction.ViewsOne, null, null),
            // «да» и «нет» на экранах-вопросах входа и сцены (S87, T110c): «да» и «готово»
            // как кивок, «нет» как покачивание головой
            ("да", VoiceAction.Yes, null, null),
            ("готово", VoiceAction.Yes, null, null),
            ("нет", VoiceAction.No, null, null),
            // листание страниц голосом (S87, T110x2): «следующая страница» — PageNext,
            // «предыдущая страница» — PagePrev, маршрутизация в окне — T110y3a
            ("следующая страница", VoiceAction.PageNext, null, null),
            ("предыдущая страница", VoiceAction.PagePrev, null, null),
        };

        [Fact]
        public void PhraseTable_EachPhraseMapsToItsAction()
        {
            Assert.Equal(57, DictionaryCases.Length);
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
        public void PhraseTable_CountIs57()
        {
            Assert.Equal(57, VoicePhraseTable.Default.Phrases.Count);
        }

        /// <summary>«Да» и «нет» на экранах-вопросах (S87, T110c): «да» и «готово» дают Yes, «нет» даёт No; регистр и пробелы не мешают.</summary>
        [Fact]
        public void PhraseTable_YesNoPhrasesGiveTheirActions()
        {
            var da = VoicePhraseTable.Default.Parse("да", 0.9, 1.0);
            Assert.NotNull(da);
            Assert.Equal(VoiceAction.Yes, da!.Action);
            Assert.Equal("да", da.Text);
            Assert.Null(da.GenreCode);
            Assert.Null(da.TypeNumber);

            var gotovo = VoicePhraseTable.Default.Parse("готово", 0.9, 1.0);
            Assert.NotNull(gotovo);
            Assert.Equal(VoiceAction.Yes, gotovo!.Action);
            Assert.Equal("готово", gotovo.Text);
            Assert.Null(gotovo.GenreCode);
            Assert.Null(gotovo.TypeNumber);

            var net = VoicePhraseTable.Default.Parse("нет", 0.9, 1.0);
            Assert.NotNull(net);
            Assert.Equal(VoiceAction.No, net!.Action);
            Assert.Equal("нет", net.Text);
            Assert.Null(net.GenreCode);
            Assert.Null(net.TypeNumber);

            var upperNet = VoicePhraseTable.Default.Parse("  НЕТ  ", 0.5, 1.0);
            Assert.NotNull(upperNet);
            Assert.Equal(VoiceAction.No, upperNet!.Action);
            Assert.Equal("нет", upperNet.Text);

            var spacedDa = VoicePhraseTable.Default.Parse("  да  ", 0.5, 1.0);
            Assert.NotNull(spacedDa);
            Assert.Equal(VoiceAction.Yes, spacedDa!.Action);
            Assert.Equal("да", spacedDa.Text);

            var upperGotovo = VoicePhraseTable.Default.Parse("Готово", 0.5, 1.0);
            Assert.NotNull(upperGotovo);
            Assert.Equal(VoiceAction.Yes, upperGotovo!.Action);
            Assert.Equal("готово", upperGotovo.Text);
        }

        /// <summary>Листание голосом (S87, T110x2): «следующая страница» и вариант «следующая» дают PageNext,
        /// «предыдущая страница» и вариант «предыдущая» дают PagePrev; регистр и пробелы не мешают;
        /// «страница» сама по себе и чужой текст дают null; «дальше» по-прежнему вариант «продолжить»,
        /// «назад» — своё действие.</summary>
        [Fact]
        public void PhraseTable_PagePhrasesGiveTheirActions()
        {
            var next = VoicePhraseTable.Default.Parse("следующая страница", 0.9, 1.0);
            Assert.NotNull(next);
            Assert.Equal(VoiceAction.PageNext, next!.Action);
            Assert.Equal("следующая страница", next.Text);
            Assert.Null(next.GenreCode);
            Assert.Null(next.TypeNumber);

            var upperNext = VoicePhraseTable.Default.Parse("  СЛЕДУЮЩАЯ   страница ", 0.5, 1.0);
            Assert.NotNull(upperNext);
            Assert.Equal(VoiceAction.PageNext, upperNext!.Action);
            Assert.Equal("следующая страница", upperNext.Text);

            var nextVariant = VoicePhraseTable.Default.Parse("следующая", 0.5, 1.0);
            Assert.NotNull(nextVariant);
            Assert.Equal(VoiceAction.PageNext, nextVariant!.Action);
            Assert.Equal("следующая страница", nextVariant.Text);
            Assert.Null(nextVariant.TypeNumber);

            var prev = VoicePhraseTable.Default.Parse("предыдущая страница", 0.9, 1.0);
            Assert.NotNull(prev);
            Assert.Equal(VoiceAction.PagePrev, prev!.Action);
            Assert.Equal("предыдущая страница", prev.Text);
            Assert.Null(prev.GenreCode);
            Assert.Null(prev.TypeNumber);

            var prevVariant = VoicePhraseTable.Default.Parse("Предыдущая", 0.5, 1.0);
            Assert.NotNull(prevVariant);
            Assert.Equal(VoiceAction.PagePrev, prevVariant!.Action);
            Assert.Equal("предыдущая страница", prevVariant.Text);

            // «страница» сама по себе — не команда; чужой текст тоже
            Assert.Null(VoicePhraseTable.Default.Parse("страница", 0.5, 1.0));
            Assert.Null(VoicePhraseTable.Default.Parse("листай вперёд", 0.5, 1.0));

            // «дальше» остаётся вариантом «продолжить», «назад» — своим действием
            var dalshe = VoicePhraseTable.Default.Parse("дальше", 0.5, 1.0);
            Assert.NotNull(dalshe);
            Assert.Equal(VoiceAction.Resume, dalshe!.Action);
            Assert.Equal("продолжить", dalshe.Text);
            var nazad = VoicePhraseTable.Default.Parse("назад", 0.5, 1.0);
            Assert.NotNull(nazad);
            Assert.Equal(VoiceAction.Back, nazad!.Action);
            Assert.Equal("назад", nazad.Text);
        }

        [Fact]
        public void PhraseTable_ViewsCountPhrasesGiveTheirActions()
        {
            // число ракурсов эталона голосом (S134, T109zc): «два ракурса» и «один ракурс»
            // разбираются своими действиями; «ракурс два» остаётся положением, а не числом видов
            var two = VoicePhraseTable.Default.Parse("Два  ракурса", 0.8, 2.0);
            Assert.NotNull(two);
            Assert.Equal(VoiceAction.ViewsTwo, two!.Action);
            Assert.Equal("два ракурса", two.Text);
            Assert.Null(two.GenreCode);
            Assert.Null(two.TypeNumber);
            var one = VoicePhraseTable.Default.Parse("один ракурс", 0.8, 2.0);
            Assert.NotNull(one);
            Assert.Equal(VoiceAction.ViewsOne, one!.Action);
            Assert.Equal("один ракурс", one.Text);
            var positionTwo = VoicePhraseTable.Default.Parse("ракурс два", 0.8, 2.0);
            Assert.NotNull(positionTwo);
            Assert.Equal(VoiceAction.ViewAngle, positionTwo!.Action); // «ракурс два» — положение, не число видов
            Assert.Equal(2, positionTwo.TypeNumber);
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

            var exactType = VoicePhraseTable.Default.Parse("связка пять", 0.5, 1.0);
            var spacedType = VoicePhraseTable.Default.Parse("связка   пять", 0.5, 1.0);
            Assert.NotNull(exactType);
            Assert.NotNull(spacedType);
            Assert.Equal(exactType!.Action, spacedType!.Action);
            Assert.Equal(5, spacedType.TypeNumber); // номер связки как на карточках записей: «связка пять» = 5
            Assert.Equal("связка пять", spacedType.Text);
        }

        [Fact]
        public void PhraseTable_VariantsMapToTheirCommand()
        {
            // варианты произношения: прежние основные фразы и измеренные 16.12.2026 на синтезированных
            // фразах большой моделью без переразбора (specs/player/trial-labels.md, T87); услышанные
            // формы «полная», «корейский по», «китайские классический», «китайские народной» —
            // варианты своих команд (T98c); «ракурсы восемь», «ракурсы сзади» — по синтезу
            // 18.12.2026 (T108a)
            Assert.Equal(43, VoicePhraseTable.Default.Variants.Count);
            foreach (var (variant, canonical) in new[]
            {
                ("джаз", "балетный джаз"),
                ("вакинг", "ваак"), ("вэйлок", "ваак"), ("вак", "ваак"),
                ("гранд", "крамп"), ("крамп стиль", "крамп"),
                ("эл эй", "эль эй"), ("эй", "эль эй"), ("лос анджелес", "эль эй"),
                ("локинг", "лок"), ("лок стиль", "лок"), ("блок", "лок"), ("блог", "лок"),
                ("поп", "поп музыка"), ("поп-музыка", "поп музыка"),
                ("кей поп", "корейский поп"), ("корейский по", "корейский поп"),
                ("полный танец", "полные"), ("полные танцы", "полные"), ("полная", "полные"),
                ("китайские классический", "китайский классический"),
                ("китайские народной", "китайский народный"),
                ("ракурсы восемь", "ракурс восемь"),
                ("ракурсы сзади", "ракурс сзади"),
                ("следующая", "следующая страница"), ("предыдущая", "предыдущая страница"),
                ("к треком", "к трекам"), ("к списку", "к трекам"), ("треки", "к трекам"),
                ("тип ноль", "связка ноль"), ("тип один", "связка один"), ("типа один", "связка один"),
                ("тип два", "связка два"), ("тип три", "связка три"), ("тип четыре", "связка четыре"),
                ("тип пять", "связка пять"),
                ("профиль", "выбрать профиль"), ("дальше", "продолжить"), ("заново", "сначала"),
                ("замедли", "медленнее"), ("в два раза медленнее", "медленнее"),
                ("ускорь", "быстрее"), ("в два раза быстрее", "быстрее"),
                ("обычный темп", "обычная скорость"), ("нормальная скорость", "обычная скорость"),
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

            // бывшие основные фразы стали вариантами: «дальше» даёт Resume с Text «продолжить», «заново» — Restart с Text «сначала»
            var resume = VoicePhraseTable.Default.Parse("дальше", 0.5, 1.0);
            Assert.NotNull(resume);
            Assert.Equal(VoiceAction.Resume, resume!.Action);
            Assert.Equal("продолжить", resume.Text);
            var restart = VoicePhraseTable.Default.Parse("заново", 0.5, 1.0);
            Assert.NotNull(restart);
            Assert.Equal(VoiceAction.Restart, restart!.Action);
            Assert.Equal("сначала", restart.Text);

            // скорость голосом (S92, T92): «в два раза медленнее» даёт SpeedDown с Text «медленнее»,
            // «обычный темп» — SpeedNormal с Text «обычная скорость»
            var speedDown = VoicePhraseTable.Default.Parse("в два раза медленнее", 0.5, 1.0);
            Assert.NotNull(speedDown);
            Assert.Equal(VoiceAction.SpeedDown, speedDown!.Action);
            Assert.Equal("медленнее", speedDown.Text);
            var speedNormal = VoicePhraseTable.Default.Parse("обычный темп", 0.5, 1.0);
            Assert.NotNull(speedNormal);
            Assert.Equal(VoiceAction.SpeedNormal, speedNormal!.Action);
            Assert.Equal("обычная скорость", speedNormal.Text);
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
