// T111f8si1: тесты транслитерации PhraseTransliterator (вынесена из voice_probe/Program.cs):
// кириллица словаря в латиницу, пробел в подчёркивание, незнакомые символы пропускаются,
// ё как e, ъ и ь не дают знака, прописные буквы пропускаются, пустая фраза даёт пустое имя.

using VoiceProbe;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Транслитерация PhraseTransliterator (T111f8si1): таблица T81, пробел и пропуск.</summary>
    public class PhraseTransliteratorTests
    {
        [Fact]
        public void CyrillicPhrase_LatinWithUnderscores()
        {
            Assert.Equal("bazovye_dvizheniya", PhraseTransliterator.Transliterate("базовые движения"));
        }

        [Fact]
        public void EverySpace_BecomesUnderscore()
        {
            Assert.Equal("zh_e", PhraseTransliterator.Transliterate("ж е"));
            Assert.Equal("__", PhraseTransliterator.Transliterate("  "));
        }

        [Fact]
        public void UnknownCharacters_SkippedNotReplaced()
        {
            Assert.Equal("shag", PhraseTransliterator.Transliterate("шаг1"));
            Assert.Equal("razdva", PhraseTransliterator.Transliterate("раз-два"));
        }

        [Fact]
        public void YoMapsToE_HardAndSoftSign_Empty()
        {
            Assert.Equal("moe", PhraseTransliterator.Transliterate("моё"));
            Assert.Equal("podezd", PhraseTransliterator.Transliterate("подъезд"));
        }

        [Fact]
        public void UppercaseLetters_NotInTable_Skipped()
        {
            Assert.Equal("als", PhraseTransliterator.Transliterate("Вальс"));
        }

        [Fact]
        public void EmptyPhrase_EmptyName()
        {
            Assert.Equal("", PhraseTransliterator.Transliterate(""));
        }
    }
}
