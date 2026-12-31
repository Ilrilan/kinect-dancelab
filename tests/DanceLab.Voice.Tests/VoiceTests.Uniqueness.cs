using DanceLab.Voice;
using Xunit;

namespace DanceLab.Voice.Tests
{
    public partial class VoiceTests
    {
        /// <summary>
        /// Уникальность форм словаря через публичный разбор (T112z-e1-b, довесок по решению
        /// ведущего): для каждой основной фразы и каждого варианта произношения Parse(форма)
        /// возвращает ровно команду записи, объявившей форму: текст равен её основной фразе,
        /// действие, код жанра и номер совпадают. Совпадение форм двух записей ловится
        /// первым совпадением разбора (VoicePhraseTable.Parse): повторённая форма разбора
        /// вернёт команду чужой записи. Без копии приватного Normalize.
        /// </summary>
        [Fact]
        public void PhraseTable_NormalizedFormsAreAllDistinct()
        {
            var table = VoicePhraseTable.Default;
            foreach (var phrase in table.Phrases)
                AssertParsesToOwnRecord(table, phrase, phrase);
            foreach (var (canonical, variant) in table.Variants)
                AssertParsesToOwnRecord(table, canonical, variant);
        }

        /// <summary>Форма form объявлена записью с основной фразой canonical: разбор формы
        /// и разбор самой фразы дают одну команду (текст, действие, жанр, номер).</summary>
        private static void AssertParsesToOwnRecord(VoicePhraseTable table, string canonical, string form)
        {
            var own = table.Parse(canonical, 0.5, 1.0);
            var byForm = table.Parse(form, 0.5, 1.0);
            Assert.NotNull(own);
            Assert.NotNull(byForm);
            Assert.Equal(own!.Text, byForm!.Text);
            Assert.Equal(own.Action, byForm.Action);
            Assert.Equal(own.GenreCode, byForm.GenreCode);
            Assert.Equal(own.TypeNumber, byForm.TypeNumber);
        }
    }
}
