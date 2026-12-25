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
    }
}
