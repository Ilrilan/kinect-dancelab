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
            // фразах большой моделью без переразбора (specs/player/labels.md, T87); услышанные
            // формы «полная», «корейский по», «китайские классический», «китайские народной» —
            // варианты своих команд (T98c); «ракурсы восемь», «ракурсы сзади» — по синтезу
            // 18.12.2026 (T108a); «два курсе» — по синтезу 19.12.2026, проба voice_probe (T112z-e1);
            // «два ракурсе» по подачам той же пробы (T112z-b1-e-k)
            Assert.Equal(45, VoicePhraseTable.Default.Variants.Count);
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
                ("два курсе", "два ракурса"), ("два ракурсе", "два ракурса"),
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
    }
}
