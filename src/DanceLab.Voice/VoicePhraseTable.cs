using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;

namespace DanceLab.Voice
{
    /// <summary>Действие голосовой команды в меню и на паузе (specs/player/voice-menu.md, S87).</summary>
    public enum VoiceAction
    {
        /// <summary>Заглушка: команда не задана.</summary>
        None,

        /// <summary>Выбрать стиль библиотеки, код жанра в GenreCode.</summary>
        Style,

        /// <summary>Фильтр «базовые».</summary>
        FilterBasic,

        /// <summary>Фильтр «продвинутые».</summary>
        FilterAdvanced,

        /// <summary>Фильтр «полные» — вкладка полных танцев (specs/player/catalog.md, раздел 12).</summary>
        FilterFull,

        /// <summary>Открыть карточку записи с номером типа в TypeNumber.</summary>
        OpenType,

        /// <summary>Открыть профили.</summary>
        Profile,

        /// <summary>Старт попытки.</summary>
        Start,

        /// <summary>Назад.</summary>
        Back,

        /// <summary>Снять с паузы.</summary>
        Resume,

        /// <summary>Начать попытку заново.</summary>
        Restart,

        /// <summary>С паузы к библиотеке.</summary>
        ToTracks,

        /// <summary>Скорость на ступень ниже на карточке записи, до запуска трека (specs/player/voice-menu.md, S92).</summary>
        SpeedDown,

        /// <summary>Скорость на ступень выше на карточке записи, до запуска трека (specs/player/voice-menu.md, S92).</summary>
        SpeedUp,

        /// <summary>Обычная скорость 1× на карточке записи, до запуска трека (specs/player/voice-menu.md, S92).</summary>
        SpeedNormal,

        /// <summary>Выбрать положение ракурса, номер положения в TypeNumber (specs/player/voice-menu.md, S93).</summary>
        ViewAngle,

        /// <summary>Два ракурса эталона (specs/player/reference-views.md, S130, S134, T109zc).</summary>
        ViewsTwo,

        /// <summary>Один ракурс эталона (specs/player/reference-views.md, S130, S134, T109zc).</summary>
        ViewsOne,

        /// <summary>«Да» на экране-вопросе: как кивок, главное действие экрана (specs/player/scene.md, S121; voice-menu.md, S87, T110c).</summary>
        Yes,

        /// <summary>«Нет» на экране-вопросе: как покачивание головой, запасное действие экрана (specs/player/scene.md, S121; voice-menu.md, S87, T110c).</summary>
        No,

        /// <summary>Следующая страница списка (specs/player/voice-menu.md, S87, правило «Листание голосом (T110x2)», T110x2a).</summary>
        PageNext,

        /// <summary>Предыдущая страница списка (specs/player/voice-menu.md, S87, правило «Листание голосом (T110x2)», T110x2a).</summary>
        PagePrev,
    }

    /// <summary>Распознанная команда: фраза словаря с действием и метками распознавания (specs/player/voice-menu.md, T80).</summary>
    public sealed class VoiceCommand
    {
        public VoiceCommand(string text, double confidence, double endSec, VoiceAction action, string? genreCode, int? typeNumber)
        {
            Text = text;
            Confidence = confidence;
            EndSec = endSec;
            Action = action;
            GenreCode = genreCode;
            TypeNumber = typeNumber;
        }

        /// <summary>Фраза словаря в её исходном виде.</summary>
        public string Text { get; }

        /// <summary>Уверенность распознавателя 0..1; данных нет: 0.</summary>
        public double Confidence { get; }

        /// <summary>Конец фразы, секунды поданного потока.</summary>
        public double EndSec { get; }

        /// <summary>Действие команды.</summary>
        public VoiceAction Action { get; }

        /// <summary>Код жанра, только Style: JB, BR, WA, JS, KR, LH, LO, PO, MH, HO.</summary>
        public string? GenreCode { get; }

        /// <summary>Номер: тип записи для OpenType 0..5, положение ракурса для ViewAngle 1..9 (S93).</summary>
        public int? TypeNumber { get; }
    }

    /// <summary>
    /// Словарь голосовых команд (specs/player/voice-menu.md, S87, S92, S93, T80; единый словарь действий —
    /// specs/player/labels.md, T87; полные танцы — specs/player/catalog.md, раздел 12;
    /// ракурс — catalog.md, раздел 13; «два ракурса», «один ракурс» — reference-views.md,
    /// S134, T109zc; «да», «готово» и «нет» — scene.md, S121, правка 19.12.2026 по живому
    /// прогону, T110c; «следующая страница», «предыдущая страница» — voice-menu.md, S87,
    /// правило «Листание голосом (T110x2)», T110x2a):
    /// 57 команд, у каждой основной
    /// фразы (её говорят и синтезируют для проверок) и варианты произношения по измерению 16.12.2026 на фразах,
    /// синтезированных русским голосом, большой моделью без переразбора (T85); фразы «полные» и девяти новых
    /// стилей измерены синтезом 16.12.2026, искажённые формы («полная», «корейский по», «китайские
    /// классический», «китайские народной») стали вариантами (T98c); «ракурсы восемь», «ракурсы сзади» —
    /// по синтезу 18.12.2026 (T108a); «следующая», «предыдущая» — по спеке S87, без измерения (T110x2a);
    /// «два курсе» — как большая модель слышит синтез 19.12.2026, проба voice_probe 31.12.2026 (T112z-e1);
    /// «два ракурсе» по подачам той же пробы, измерение 01.01.2027 (T112z-b1-e-k).
    /// Разбор итогового текста распознавателя без регистра, с дефисом как пробелом и без лишних пробелов.
    /// </summary>
    public sealed class VoicePhraseTable
    {
        /// <summary>Команда: основная фраза, действие, параметры и варианты произношения.</summary>
        private sealed class Entry
        {
            public Entry(string phrase, VoiceAction action, string? genreCode, int? typeNumber, params string[] variants)
            {
                Phrase = phrase;
                Action = action;
                GenreCode = genreCode;
                TypeNumber = typeNumber;
                var forms = new List<string>(variants.Length + 1) { Normalize(phrase) };
                foreach (var variant in variants)
                {
                    forms.Add(Normalize(variant));
                }

                Forms = forms;
            }

            public string Phrase { get; }

            public VoiceAction Action { get; }

            public string? GenreCode { get; }

            public int? TypeNumber { get; }

            /// <summary>Основная фраза и варианты в нормальной форме.</summary>
            public IReadOnlyList<string> Forms { get; }
        }

        private static readonly VoicePhraseTable DefaultInstance = new VoicePhraseTable();

        private readonly List<Entry> _entries;

        private readonly ReadOnlyCollection<string> _phrases;

        private readonly ReadOnlyCollection<(string Phrase, string Variant)> _variants;

        private VoicePhraseTable()
        {
            _entries = new List<Entry>
            {
                new Entry("балетный джаз", VoiceAction.Style, "JB", null, "джаз"),
                new Entry("брейк", VoiceAction.Style, "BR", null),
                new Entry("ваак", VoiceAction.Style, "WA", null, "вакинг", "вэйлок", "вак"),
                new Entry("стрит", VoiceAction.Style, "JS", null),
                new Entry("крамп", VoiceAction.Style, "KR", null, "гранд", "крамп стиль"),
                new Entry("эль эй", VoiceAction.Style, "LH", null, "эл эй", "эй", "лос анджелес"),
                new Entry("лок", VoiceAction.Style, "LO", null, "локинг", "лок стиль", "блок", "блог"),
                new Entry("поп музыка", VoiceAction.Style, "PO", null, "поп"),
                new Entry("хип хоп", VoiceAction.Style, "MH", null),
                new Entry("хаус", VoiceAction.Style, "HO", null),
                // стили полных танцев (T98): порядок словаря надписей (specs/player/labels.md,
                // раздел 2); фразы измерены синтезом 16.12.2026
                new Entry("урбан", VoiceAction.Style, "UR", null),
                new Entry("корейский поп", VoiceAction.Style, "KP", null, "кей поп", "корейский по"),
                new Entry("микс", VoiceAction.Style, "MX", null),
                new Entry("китайский классический", VoiceAction.Style, "CC", null, "китайские классический"),
                new Entry("китайский народный", VoiceAction.Style, "CF", null, "китайские народной"),
                new Entry("классический джаз", VoiceAction.Style, "JZ", null),
                new Entry("чарльстон", VoiceAction.Style, "CH", null),
                new Entry("тэп", VoiceAction.Style, "TP", null),
                new Entry("свободный стиль", VoiceAction.Style, "CA", null),
                new Entry("базовые", VoiceAction.FilterBasic, null, null),
                new Entry("продвинутые", VoiceAction.FilterAdvanced, null, null),
                new Entry("полные", VoiceAction.FilterFull, null, null, "полный танец", "полные танцы", "полная"),
                // номера связок как на карточках записей: от ноля до пяти
                new Entry("связка ноль", VoiceAction.OpenType, null, 0, "тип ноль"),
                new Entry("связка один", VoiceAction.OpenType, null, 1, "тип один"),
                new Entry("связка два", VoiceAction.OpenType, null, 2, "тип два"),
                new Entry("связка три", VoiceAction.OpenType, null, 3, "тип три"),
                new Entry("связка четыре", VoiceAction.OpenType, null, 4, "тип четыре"),
                new Entry("связка пять", VoiceAction.OpenType, null, 5, "тип пять"),
                new Entry("выбрать профиль", VoiceAction.Profile, null, null, "профиль"),
                new Entry("старт", VoiceAction.Start, null, null),
                new Entry("назад", VoiceAction.Back, null, null),
                new Entry("продолжить", VoiceAction.Resume, null, null, "дальше"),
                new Entry("сначала", VoiceAction.Restart, null, null, "заново"),
                new Entry("к трекам", VoiceAction.ToTracks, null, null, "к треком", "к списку", "треки"),
                // скорость голосом до запуска трека (S92, T92): девять форм измерены 16.12.2026 синтезом на большой модели
                new Entry("медленнее", VoiceAction.SpeedDown, null, null, "замедли", "в два раза медленнее"),
                new Entry("быстрее", VoiceAction.SpeedUp, null, null, "ускорь", "в два раза быстрее"),
                new Entry("обычная скорость", VoiceAction.SpeedNormal, null, null, "обычный темп", "нормальная скорость"),
                // ракурс голосом (S93, T108a; ориентация по кадрам T108e 18.12.2026): номер положения
                // в TypeNumber; «спереди» 1 (лицо), «сзади» 5 (спина), «слева» 7 (левый бок),
                // «справа» 3 (правый бок) — положение на кольце-виде-сверху
                new Entry("ракурс один", VoiceAction.ViewAngle, null, 1),
                new Entry("ракурс два", VoiceAction.ViewAngle, null, 2),
                new Entry("ракурс три", VoiceAction.ViewAngle, null, 3),
                new Entry("ракурс четыре", VoiceAction.ViewAngle, null, 4),
                new Entry("ракурс пять", VoiceAction.ViewAngle, null, 5),
                new Entry("ракурс шесть", VoiceAction.ViewAngle, null, 6),
                new Entry("ракурс семь", VoiceAction.ViewAngle, null, 7),
                new Entry("ракурс восемь", VoiceAction.ViewAngle, null, 8, "ракурсы восемь"),
                new Entry("ракурс девять", VoiceAction.ViewAngle, null, 9),
                new Entry("ракурс спереди", VoiceAction.ViewAngle, null, 1),
                new Entry("ракурс сзади", VoiceAction.ViewAngle, null, 5, "ракурсы сзади"),
                new Entry("ракурс слева", VoiceAction.ViewAngle, null, 7),
                new Entry("ракурс справа", VoiceAction.ViewAngle, null, 3),
                // число ракурсов эталона голосом (S134, T109zc): на карточке записи и на паузе;
                // «два ракурса»: вариант «два курсе» — как модель vosk-model-ru-0.42 слышит синтез
                // 19.12.2026 (проба voice_probe по dva_rakursa.wav 31.12.2026, T112z-e1);
                // «один ракурс» узнаётся своей фразой (odin_rakurs.wav, та же проба);
                // вариант «два ракурсе»: измерение 01.01.2027, задача T112z-b1-e-k: 2 из 8 подач
                new Entry("два ракурса", VoiceAction.ViewsTwo, null, null, "два курсе", "два ракурсе"),
                new Entry("один ракурс", VoiceAction.ViewsOne, null, null),
                // «да» и «нет» на экранах-вопросах входа и сцены (правка 19.12.2026 по живому
                // прогону, T110c): «да» и «готово» как кивок, «нет» как покачивание головой;
                // измеренных вариантов нет — фразы в словаре без вариантов
                new Entry("да", VoiceAction.Yes, null, null),
                new Entry("готово", VoiceAction.Yes, null, null),
                new Entry("нет", VoiceAction.No, null, null),
                // листание списков голосом (S87, правило «Листание голосом (T110x2)», T110x2a):
                // маршрутизация в окне — задача T110y3a; варианты «следующая», «предыдущая»
                // по спеке, синтез основных фраз измерен voice_probe 19.12.2026
                new Entry("следующая страница", VoiceAction.PageNext, null, null, "следующая"),
                new Entry("предыдущая страница", VoiceAction.PagePrev, null, null, "предыдущая"),
            };
            _phrases = new ReadOnlyCollection<string>(_entries.Select(e => e.Phrase).ToList());
            var variants = new List<(string Phrase, string Variant)>();
            foreach (var entry in _entries)
            {
                for (var i = 1; i < entry.Forms.Count; i++)
                {
                    variants.Add((entry.Phrase, entry.Forms[i]));
                }
            }

            _variants = new ReadOnlyCollection<(string Phrase, string Variant)>(variants);
        }

        /// <summary>Общий словарь, строится один раз.</summary>
        public static VoicePhraseTable Default => DefaultInstance;

        /// <summary>Основные фразы команд в порядке словаря, только для чтения (тесты, инструмент пробы).</summary>
        public IReadOnlyList<string> Phrases => _phrases;

        /// <summary>Варианты произношения: основная фраза команды и вариант в нормальной форме (45; измеренные
        /// формы «полная», «корейский по», «китайские классический», «китайские народной» — как их слышит
        /// большая модель на синтезе 16.12.2026, T98c; «ракурсы восемь», «ракурсы сзади» — как она слышит
        /// синтез 18.12.2026, T108a; «следующая», «предыдущая» — по спеке S87 без измерения, T110x2a;
        /// «два курсе» — как она слышит синтез 19.12.2026, T112z-e1; «два ракурсе» по подачам той же
        /// пробы 01.01.2027, T112z-b1-e-k).</summary>
        public IReadOnlyList<(string Phrase, string Variant)> Variants => _variants;

        /// <summary>
        /// Разбор итогового текста: нормальная форма (Trim, нижний регистр, дефис как пробел, серии пробельных
        /// схлопнуты в один пробел, начало «типа » читается как «тип ») равна основной фразе или варианту
        /// команды: возвращается команда с Text равным основной фразе; иначе или при пустом тексте: null.
        /// </summary>
        public VoiceCommand? Parse(string text, double confidence, double endSec)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;
            var normalized = Normalize(text);
            if (normalized.StartsWith("типа ", StringComparison.Ordinal))
                normalized = "тип " + normalized.Substring(5);
            foreach (var entry in _entries)
            {
                foreach (var form in entry.Forms)
                {
                    if (form == normalized)
                        return new VoiceCommand(entry.Phrase, confidence, endSec, entry.Action, entry.GenreCode, entry.TypeNumber);
                }
            }

            return null;
        }

        private static string Normalize(string text)
        {
            var lower = text.Trim().ToLowerInvariant().Replace('-', ' ');
            return Regex.Replace(lower, @"\s+", " ");
        }
    }
}
