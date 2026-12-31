using DanceLab.Voice;
using Xunit;

namespace DanceLab.Voice.Tests
{
    public partial class VoiceTests
    {
        /// <summary>
        /// Уникальность форм словаря через публичный разбор (T112z-e1-b, повторный контур):
        /// для каждой основной фразы и каждого варианта произношения текст команды от
        /// Parse(формы) равен канонической фразе записи, объявившей форму. Повтор формы
        /// двух записей краснеет на форме более поздней записи: её форма разбирается
        /// в более раннюю чужую запись, и текст команды не совпадает с объявленной фразой
        /// (пример: вариант «ракурс девять» в записи «ракурс восемь» перехватывает
        /// основную фразу более поздней записи «ракурс девять»). Без копии Normalize.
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

        /// <summary>Форма form объявлена записью с основной фразой canonical: тексты обоих
        /// разборов (фразы и формы) равны canonical. Равенства действия, жанра и номера
        /// избыточны после равенства текста: команда строится из одной записи.</summary>
        private static void AssertParsesToOwnRecord(VoicePhraseTable table, string canonical, string form)
        {
            var own = table.Parse(canonical, 0.5, 1.0);
            var byForm = table.Parse(form, 0.5, 1.0);
            Assert.NotNull(own);
            Assert.NotNull(byForm);
            Assert.Equal(canonical, own!.Text);
            Assert.Equal(canonical, byForm!.Text);
        }
    }
}
