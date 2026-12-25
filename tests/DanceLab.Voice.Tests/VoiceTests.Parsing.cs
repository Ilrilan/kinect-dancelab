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
    }
}
