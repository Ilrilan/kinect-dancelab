// RecordsLibrary.cs — библиотека записей экрана до игры: записи каталога, стиль, вкладка класса.
// Вынесено из PreGameChrome.Styles.cs (T111f8pgy1, specs/player/trial-architecture.md): перенос
// методов, свойств с телами и полей группы «библиотека записей», тела без изменения кода.
// Операции окна (экран, страница карточек, перестройки) приходят поверхностью IRecordsLibraryHost,
// которую PreGameChrome реализует явно; BuildCards осталась в классе: карточка RecordCard —
// внутренний тип этого файла (T111f8pg5a), перевод групп в неё делает обёртка в части Styles.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Поверхность окна для библиотеки записей (T111f8pgy1): открытый экран, страница
    /// карточек и перестройки, которые зовут перенесённые тела; PreGameChrome реализует явно
    /// (образец ILoginRitualCount, T111f8lf1).</summary>
    internal interface IRecordsLibraryHost
    {
        /// <summary>Открытый экран окна.</summary>
        PreGameScreen CurrentScreen { get; }

        /// <summary>Показанная страница карточек записей; записи, стиль и класс открывают первую.</summary>
        int RecordsPage { set; }

        /// <summary>Перестройка экрана «Записи».</summary>
        void RebuildRecords();

        /// <summary>Перестройка строки пути.</summary>
        void SetBreadcrumbs();

        /// <summary>Открытие экрана.</summary>
        void Show(PreGameScreen screen);
    }

    /// <summary>
    /// Библиотека записей экрана до игры (T111f8pgy1; specs/player/trial-pre-game.md): записи каталога,
    /// выбранный стиль и вкладка класса, первая запись связки (S64, S143, S144; T95, T98). Перенесено
    /// из PreGameChrome.Styles.cs тела слово в слово; операции окна через IRecordsLibraryHost.
    /// </summary>
    internal sealed class RecordsLibrary
    {
        private readonly IRecordsLibraryHost host;

        /// <summary>Счётчик карточек вкладки класса (T111f8pgy1): обёртка BuildCards осталась
        /// в PreGameChrome, карточка RecordCard — внутренний тип RecordsLibrary.cs (T111f8pg5a).</summary>
        private readonly Func<string, bool, bool, int> buildCardsCount;

        /// <summary>Группировка записей в карточки стиля (T111f8sl9): связки по номеру типа,
        /// полные по танцам; сравнение — CompareTakes.</summary>
        private readonly RecordCardsBuilder recordCards = new RecordCardsBuilder(PreGameChrome.CompareTakes);

        /// <summary>Карточка записи на «Записях» (T111f8sl9): длительность и звёзды —
        /// RecordCardStars.FormatDuration и RecordCardStars.MakeStars.</summary>
        private readonly RecordsCardFactory recordsCard = new RecordsCardFactory(RecordCardStars.FormatDuration, stars => RecordCardStars.MakeStars(stars));

        internal RecordsLibrary(IRecordsLibraryHost host, Func<string, bool, bool, int> buildCardsCount)
        {
            this.host = host;
            this.buildCardsCount = buildCardsCount;
        }

        /// <summary>Код выбранного стиля библиотеки (S64, T76).</summary>
        public string CurrentGenre => genreCode;

        /// <summary>Запоминает записи, стиль и вкладку класса, перестраивает записи (S144, T68;
        /// T95, разделы 3, 6): при входе открыты базовые — от простого к сложному (S3).</summary>
        public void SetRecords(List<RecordEntry> entries, string genreCode, bool advanced = false)
        {
            records = entries;
            this.genreCode = genreCode;
            classAdvanced = advanced;
            classFull = false;
            host.RecordsPage = 0;
            if (host.CurrentScreen == PreGameScreen.Records)
            {
                host.RebuildRecords();
                host.SetBreadcrumbs();
            }
        }

        /// <summary>Меняет выбранный стиль и открывает его записи (S143, S144; T95, раздел 3):
        /// выбор класса сохраняется; в новом стиле связок этого класса нет — открывается первый
        /// класс, в котором у стиля есть связки (порядок: базовые, продвинутые, полные).</summary>
        public void SetGenre(string genreCode)
        {
            this.genreCode = genreCode;
            host.RecordsPage = 0;                   // смена стиля — первая страница (S144)
            if (buildCardsCount(genreCode, classAdvanced, classFull) == 0)
            {
                if (buildCardsCount(genreCode, false, false) > 0)
                {
                    classAdvanced = false;
                    classFull = false;
                }
                else if (buildCardsCount(genreCode, true, false) > 0)
                {
                    classAdvanced = true;
                    classFull = false;
                }
                else
                {
                    classAdvanced = false;
                    classFull = true;   // связок нет ни в базовом, ни в продвинутом: полные или пусто
                }
            }

            if (host.CurrentScreen == PreGameScreen.Records)
            {
                host.RebuildRecords();
                host.SetBreadcrumbs();
            }
            else
            {
                host.Show(PreGameScreen.Records); // выбор стиля и голос «локинг» открывают записи (S143)
            }
        }

        /// <summary>Вкладка класса записей (S144; T95, разделы 3, 6, 9; T98, раздел 12):
        /// страница открывается первая.</summary>
        public void SetClass(bool advanced, bool full = false)
        {
            classAdvanced = advanced;
            classFull = full;
            host.RecordsPage = 0;
            if (host.CurrentScreen == PreGameScreen.Records)
            {
                host.RebuildRecords();
            }
        }

        /// <summary>Первая запись связки номера типа на открытой вкладке класса (T95, разделы 9-10;
        /// S87, T82): связки с таким номером на вкладке нет — null.</summary>
        public RecordEntry? RecordOfType(int typeNumber)
        {
            var group = recordCards.FindOfType(records, genreCode, classAdvanced, classFull, typeNumber);
            return group == null ? null : group.Takes[0];
        }

        /// <summary>Записи каталога из последнего SetRecords (S64).</summary>
        private List<RecordEntry> records = new List<RecordEntry>();
        /// <summary>Выбранный стиль из последнего SetRecords/SetGenre (S64).</summary>
        private string genreCode = "LO";
        /// <summary>Выбранная вкладка класса (T95, раздел 6): true — «Продвинутые», false — «Базовые»;
        /// SetGenre выбор класса сохраняет (раздел 3).</summary>
        private bool classAdvanced;
        /// <summary>Выбран класс «Полные» (T95, SetClass; T98, раздел 12): вкладка показывает
        /// карточки танцев — по одной на запись Full.</summary>
        private bool classFull;

        // --- T111f8pgy1: состояние группы, которое читает окно (страницы, строка пути, карточка) ---
        /// <summary>Записи каталога — читает окно (перестройка экрана записей).</summary>
        internal List<RecordEntry> Records => records;
        /// <summary>Выбранный стиль — читает окно (страницы стилей, строка пути).</summary>
        internal string GenreCode => genreCode;
        /// <summary>Выбранная вкладка класса — читает окно (страницы, вкладки).</summary>
        internal bool ClassAdvanced => classAdvanced;
        /// <summary>Класс «Полные» — читает окно (страницы, вкладки).</summary>
        internal bool ClassFull => classFull;
        /// <summary>Группировка карточек — читает окно (обёртка BuildCards).</summary>
        internal RecordCardsBuilder RecordCards => recordCards;
        /// <summary>Оформление карточки записи — читает окно (MakeRecordsCard).</summary>
        internal RecordsCardFactory RecordsCard => recordsCard;
    }

    /// <summary>Карточка библиотеки — связка (T95, раздел 5): записи одного стиля, класса и номера
    /// типа; Takes отсортированы CompareTakes — с видео сначала, затем по номеру танцора, затем по имени.
    /// Перенесена из вложенного типа PreGameChrome (T111f8pg5a) как внутренний тип верхнего уровня.</summary>
    internal sealed class RecordCard
    {
        public string GenreCode = string.Empty;
        public bool Full;
        public bool Advanced;
        public string TypeNo = string.Empty;
        public List<RecordEntry> Takes = new List<RecordEntry>();
    }
}
