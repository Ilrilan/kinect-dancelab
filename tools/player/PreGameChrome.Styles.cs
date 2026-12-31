// PreGameChrome.Styles.cs — стили и записи: стиль, библиотека, страницы записей.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Styles» в partial-класс, без изменения кода.
// T111f8sl9 (правило размеров файлов): изолированные части вынесены в свои типы —
// RecordCardsBuilder (группировка записей), RecordsCardFactory (карточка записи),
// RecordTabsBuilder (вкладки класса), StylesGridModel (страница «Стиль»); здесь прежняя
// поверхность, состояние экрана и обёртки к вынесенным типам.
// T111f8pgy1: библиотека записей (записи каталога, стиль, вкладка класса) вынесена в тип
// RecordsLibrary; здесь прежняя поверхность: переходники к типу, BuildCards (карточка RecordCard —
// внутренний тип RecordsLibrary.cs), состояние страниц и экраны.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    /// <summary>
    /// Часть класса PreGameChrome: стили и записи: стиль, библиотека, страницы записей (specs/player/pre-game.md,
    /// specs/player/layout-gesture.md). Построение страницы стилей, группировка записей, карточка и вкладки
    /// вынесены в свои типы (T111f8sl9); имена и сигнатуры членов прежние.
    /// </summary>
    internal sealed partial class PreGameChrome : IRecordsLibraryHost
    {
        private RecordsLibrary? recordsLibraryField;
        /// <summary>Библиотека записей (T111f8pgy1): состояние и тела SetRecords, SetGenre,
        /// SetClass и RecordOfType; создана на месте прежних полей группы.</summary>
        private RecordsLibrary recordsLibrary => recordsLibraryField ??= new RecordsLibrary(this, (genre, advanced, full) => BuildCards(genre, advanced, full).Count);

        /// <summary>Группировка записей в карточки стиля (T111f8sl9) — в типе библиотеки записей
        /// (T111f8pgy1).</summary>
        private RecordCardsBuilder recordCards => recordsLibrary.RecordCards;

        /// <summary>Карточка записи на «Записях» (T111f8sl9) — в типе библиотеки записей
        /// (T111f8pgy1).</summary>
        private RecordsCardFactory recordsCard => recordsLibrary.RecordsCard;

        /// <summary>Код выбранного стиля библиотеки (S64, T76).</summary>
        public string CurrentGenre => genreCode;
        /// <summary>Названия кнопок стилей показанной страницы в порядке — для проверок регрессии
        /// (S143); перестраивает RebuildStyles.</summary>
        public IReadOnlyList<string> StyleButtonTitles => styleButtonTitles;
        /// <summary>Название выбранной кнопки стиля — для проверок регрессии (S143); нет — null.</summary>
        public string? SelectedStyleButtonTitle => selectedStyleButtonTitle;
        /// <summary>Кнопка «‹» листания стилей (S143); одной страницы нет — null.</summary>
        public Button? StylesPrevButton => stylesPrevButton;
        /// <summary>Кнопка «›» листания стилей (S143); одной страницы нет — null.</summary>
        public Button? StylesNextButton => stylesNextButton;
        /// <summary>Заголовки карточек показанной страницы в порядке — для проверок регрессии
        /// (T98, пункт 10); перестраивает RebuildRecords.</summary>
        public IReadOnlyList<string> CardTitles => cardTitles;
        /// <summary>Показанная страница карточек записей с нуля — для проверок регрессии
        /// (S144; T98, пункт 10); листание у края (S149, T110y3a).</summary>
        public int RecordsPage => recordsPage;
        /// <summary>Число страниц карточек открытой вкладки — для проверок регрессии
        /// (S144; T98, пункт 10; T110y3a).</summary>
        public int RecordsPageCount => PageCount();
        /// <summary>Запоминает записи, стиль и вкладку класса, перестраивает записи (S144, T68;
        /// T95, разделы 3, 6): при входе открыты базовые — от простого к сложному (S3);
        /// тело в типе библиотеки записей (T111f8pgy1).</summary>
        public void SetRecords(List<RecordEntry> entries, string genreCode, bool advanced = false) => recordsLibrary.SetRecords(entries, genreCode, advanced);
        /// <summary>Меняет выбранный стиль и открывает его записи (S143, S144; T95, раздел 3):
        /// выбор класса сохраняется; в новом стиле связок этого класса нет — открывается первый
        /// класс, в котором у стиля есть связки (порядок: базовые, продвинутые, полные);
        /// тело в типе библиотеки записей (T111f8pgy1).</summary>
        public void SetGenre(string genreCode) => recordsLibrary.SetGenre(genreCode);
        /// <summary>Вкладка класса записей (S144; T95, разделы 3, 6, 9; T98, раздел 12):
        /// страница открывается первая; тело в типе библиотеки записей (T111f8pgy1).</summary>
        public void SetClass(bool advanced, bool full = false) => recordsLibrary.SetClass(advanced, full);
        /// <summary>Число страниц стилей (S143): девятнадцать стилей страницами по пять.</summary>
        private int CountStylesPages()
        {
            return StylesGridModel.PageCount(StylesPerPage);
        }
        /// <summary>Листание страницы карточек записей (S144; T98, раздел 12): шаг −1 или +1,
        /// за границей — ничего.</summary>
        private void TurnRecordsPage(int step)
        {
            var page = recordsPage + step;
            if (page < 0 || page >= PageCount())
            {
                return;
            }

            recordsPage = page;
            RebuildRecords();
        }
        /// <summary>Листание страницы стилей (S143): шаг −1 или +1, за границей — ничего.
        /// Открыто с T110y1: тот же переворот зовёт окно листанием у края (S149).</summary>
        public void TurnStylesPage(int step)
        {
            var page = stylesPage + step;
            if (page < 0 || page >= CountStylesPages())
            {
                return;
            }

            stylesPage = page;
            RebuildStyles();
        }
        /// <summary>Первая запись связки номера типа на открытой вкладке класса (T95, разделы 9-10;
        /// S87, T82): связки с таким номером на вкладке нет — null; тело в типе библиотеки
        /// записей (T111f8pgy1).</summary>
        public RecordEntry? RecordOfType(int typeNumber) => recordsLibrary.RecordOfType(typeNumber);
        /// <summary>Показанная страница стилей с нуля (T110y1, S143).</summary>
        public int StylesPage => stylesPage;
        /// <summary>Число страниц стилей (T110y1, S143).</summary>
        public int StylesPageCount => CountStylesPages();
        /// <summary>Экран «Стиль» (S143, рамка редакции 3, T110y1): все стили в порядке GenreOrder
        /// страницами по пять в полосе с листанием, четыре страницы (5, 5, 5, 4); кнопок страниц
        /// нет — листание у края (S149); текущий стиль подсвечен. Страницу собирает
        /// StylesGridModel (T111f8sl9).</summary>
        private void RebuildStyles()
        {
            contentPanel.Children.Clear();
            styleButtonTitles.Clear();
            selectedStyleButtonTitle = null;
            stylesPrevButton = null;
            stylesNextButton = null;
            var pageCount = CountStylesPages();
            if (stylesPage >= pageCount)
            {
                stylesPage = Math.Max(0, pageCount - 1);
            }

            var page = StylesGridModel.Items(stylesPage, StylesPerPage, genreCode);
            styleButtonTitles.AddRange(page.Titles);
            selectedStyleButtonTitle = page.SelectedTitle;
            band.SetBand(true, page.Items.ToArray());
            // индикатор (S149): «›» — есть следующая страница, «‹» — есть предыдущая;
            // прогресс колец ведёт окно листанием у края
            SetPageIndicator(stylesPage < pageCount - 1, stylesPage > 0, 0.0, 0.0);
        }
        /// <summary>Экран «Записи» (S144; рамка редакции 3, T110y3a): полоса — вкладки класса
        /// («Базовые», «Продвинутые», «Полные», «Полные» только у стилей с полными танцами,
        /// выбранная подсвечена); в поле содержания ряд карточек записей выбранного класса по
        /// StripMath.Row(5, W, H, paged) — название в две строки, длительность, шкала
        /// сложности; страниц больше одной — листание у края (S149), индикатор на высоте
        /// ряда карточек. Смена класса ведёт первую страницу (SetClass).</summary>
        private void RebuildRecords()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;

            // вкладки класса в полосе (S144; T95, разделы 4, 6): порядок всюду базовые,
            // продвинутые, полные; элементы собирает RecordTabsBuilder (T111f8sl9)
            var basicCards = BuildCards(genreCode, false, false);
            var advancedCards = BuildCards(genreCode, true, false);
            var fullCards = BuildCards(genreCode, false, true);
            band.SetBand(false, RecordTabsBuilder.Build(basicCards.Count, advancedCards.Count, fullCards.Count, classAdvanced, classFull).ToArray());

            // карточки выбранного класса (S144): страницами по пять в поле содержания,
            // память: эталоны вне страницы освобождаются
            var allCards = BuildCards(genreCode, classAdvanced, classFull);
            var pageCount = (allCards.Count + CardsPerPage - 1) / CardsPerPage;
            if (recordsPage >= pageCount)
            {
                recordsPage = Math.Max(0, pageCount - 1);
            }

            cardTitles.Clear();
            var shown = new HashSet<RecordEntry>();
            var start = recordsPage * CardsPerPage;
            var end = Math.Min(allCards.Count, start + CardsPerPage);
            var cards = new List<FrameworkElement>();
            for (var i = start; i < end; i++)
            {
                var card = allCards[i];
                var title = card.Full ? DanceTitle(card.Takes[0]) : "Связка " + card.TypeNo;
                cardTitles.Add(title);
                cards.Add(MakeRecordsCard(card, title)); // пять карточек страницы (S144)
                foreach (var take in card.Takes)
                {
                    shown.Add(take);
                }
            }

            band.PlaceCardsRow(cards, paged: pageCount > 1);
            SetPageIndicator(recordsPage < pageCount - 1, recordsPage > 0, 0.0, 0.0);
            // индикатор страницы у ряда карточек в строке подсказки (ux-menu, замечание 2,
            // T112z-e3-b): «2 из 2 · Рука: …»; одной страницы нет — стандартная подсказка
            SetStatusLine(RecordsPageHint());
            foreach (var entry in records)
            {
                if (entry.TrackRead && !shown.Contains(entry) && !ReferenceEquals(entry, currentRecord))
                {
                    entry.ReleaseTrack();
                }
            }
        }
        /// <summary>Строка подсказки «Записей» с индикатором страницы (ux-menu, замечание 2,
        /// T112z-e3-b): «2 из 2 · Рука: наведите на кнопку · Кивок: да · Покачивание: нет и
        /// назад»; способов подтверждения нет при выключенных (S156). Одна страница — пусто,
        /// строку занимает стандартная подсказка жестов (T110y1b).</summary>
        private string RecordsPageHint()
        {
            var pages = RecordsPageCount;
            var indicator = pages > 1
                ? (recordsPage + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " из " + pages.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            return indicator.Length > 0
                ? indicator + " · " + GestureHints.GestureHint(false, confirmMethods.Nod, confirmMethods.Shake)
                : string.Empty;
        }
        /// <summary>Строка подсказки «Ракурсов эталона» с голосом (ux-scene, замечание 10,
        /// T112z-e3-b): подсказка жестов и «Голос: один ракурс, два ракурса».</summary>
        private string ViewsVoiceHint()
        {
            return GestureHints.GestureHint(false, confirmMethods.Nod, confirmMethods.Shake)
                + " · Голос: один ракурс, два ракурса";
        }
        /// <summary>Карточка записи на «Записях» (S144; T110y3a): оформление строит
        /// RecordsCardFactory (T111f8sl9); здесь первая запись связки приватной карточки.</summary>
        private FrameworkElement MakeRecordsCard(RecordCard card, string title)
        {
            return recordsCard.Create(card.Takes[0], title);
        }
        /// <summary>
        /// Карточки стиля на вкладке класса (T95, разделы 5-6; T98, раздел 12): группы собирает
        /// RecordCardsBuilder (T111f8sl9); здесь перевод групп в приватную карточку библиотеки.
        /// </summary>
        private List<RecordCard> BuildCards(string genreCode, bool advanced, bool full)
        {
            var groups = recordCards.Build(records, genreCode, advanced, full);
            var cards = new List<RecordCard>(groups.Count);
            foreach (var group in groups)
            {
                var card = new RecordCard
                {
                    GenreCode = group.GenreCode,
                    Full = group.Full,
                    Advanced = group.Advanced,
                    TypeNo = group.TypeNo,
                };
                card.Takes.AddRange(group.Takes);
                cards.Add(card);
            }

            return cards;
        }

        // --- T111f8pgy1: поля группы стали переходниками к типу библиотеки записей ---
        /// <summary>Записи каталога из последнего SetRecords (S64) — в типе библиотеки записей.</summary>
        private List<RecordEntry> records => recordsLibrary.Records;
        /// <summary>Выбранный стиль из последнего SetRecords/SetGenre (S64) — в типе библиотеки записей.</summary>
        private string genreCode => recordsLibrary.GenreCode;
        /// <summary>Выбранная вкладка класса (T95, раздел 6): true — «Продвинутые», false — «Базовые»;
        /// SetGenre выбор класса сохраняет (раздел 3) — в типе библиотеки записей.</summary>
        private bool classAdvanced => recordsLibrary.ClassAdvanced;
        /// <summary>Выбран класс «Полные» (T95, SetClass; T98, раздел 12): вкладка показывает
        /// карточки танцев — по одной на запись Full — в типе библиотеки записей.</summary>
        private bool classFull => recordsLibrary.ClassFull;
        /// <summary>Число карточек записей на странице (S144): пять в ряду 2.</summary>
        private const int CardsPerPage = 5;
        /// <summary>Стилей на странице экрана «Стиль» (S143, редакция 3): пять в полосе,
        /// четыре страницы (5, 5, 5, 4).</summary>
        private const int StylesPerPage = 5;
        /// <summary>Показанная страница стилей с нуля (S143): входу на экран открывает первую.</summary>
        private int stylesPage;
        /// <summary>Показанная страница карточек записей с нуля (S144, T98): входу на экран,
        /// смене стиля и класса открывает первую страницу.</summary>
        private int recordsPage;
        /// <summary>Заголовки карточек показанной страницы в порядке показа (S144; T98, пункт 10).</summary>
        private readonly List<string> cardTitles = new List<string>();
        /// <summary>Кнопка «‹» листания стилей (S143); одной страницы нет — null.</summary>
        private Button? stylesPrevButton;
        /// <summary>Кнопка «›» листания стилей (S143); одной страницы нет — null.</summary>
        private Button? stylesNextButton;
        /// <summary>Названия кнопок стилей показанной страницы в порядке (S143); перестраивает RebuildStyles.</summary>
        private readonly List<string> styleButtonTitles = new List<string>();
        /// <summary>Название выбранной кнопки стиля из последнего RebuildStyles (S143); нет — null.</summary>
        private string? selectedStyleButtonTitle;

        // --- T111f8pgy1: поверхность окна для библиотеки записей, реализация IRecordsLibraryHost явная ---
        PreGameScreen IRecordsLibraryHost.CurrentScreen => CurrentScreen;
        int IRecordsLibraryHost.RecordsPage { set => recordsPage = value; }
        void IRecordsLibraryHost.RebuildRecords() => RebuildRecords();
        void IRecordsLibraryHost.SetBreadcrumbs() => SetBreadcrumbs();
        void IRecordsLibraryHost.Show(PreGameScreen screen) => Show(screen);
    }
}
