// PreGameChrome.Styles.cs — стили и записи: стиль, библиотека, страницы записей.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Styles» в partial-класс, без изменения кода.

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

namespace PlayerTrial
{
    /// <summary>
    /// Часть класса PreGameChrome: стили и записи: стиль, библиотека, страницы записей (specs/player/trial-pre-game.md,
    /// specs/player/trial-layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome
    {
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
        /// T95, разделы 3, 6): при входе открыты базовые — от простого к сложному (S3).</summary>
        public void SetRecords(List<RecordEntry> entries, string genreCode, bool advanced = false)
        {
            records = entries;
            this.genreCode = genreCode;
            classAdvanced = advanced;
            classFull = false;
            recordsPage = 0;
            if (CurrentScreen == PreGameScreen.Records)
            {
                RebuildRecords();
                SetBreadcrumbs();
            }
        }
        /// <summary>Меняет выбранный стиль и открывает его записи (S143, S144; T95, раздел 3):
        /// выбор класса сохраняется; в новом стиле связок этого класса нет — открывается первый
        /// класс, в котором у стиля есть связки (порядок: базовые, продвинутые, полные).</summary>
        public void SetGenre(string genreCode)
        {
            this.genreCode = genreCode;
            recordsPage = 0;                        // смена стиля — первая страница (S144)
            if (BuildCards(genreCode, classAdvanced, classFull).Count == 0)
            {
                if (BuildCards(genreCode, false, false).Count > 0)
                {
                    classAdvanced = false;
                    classFull = false;
                }
                else if (BuildCards(genreCode, true, false).Count > 0)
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

            if (CurrentScreen == PreGameScreen.Records)
            {
                RebuildRecords();
                SetBreadcrumbs();
            }
            else
            {
                Show(PreGameScreen.Records); // выбор стиля и голос «локинг» открывают записи (S143)
            }
        }
        /// <summary>Вкладка класса записей (S144; T95, разделы 3, 6, 9; T98, раздел 12):
        /// страница открывается первая.</summary>
        public void SetClass(bool advanced, bool full = false)
        {
            classAdvanced = advanced;
            classFull = full;
            recordsPage = 0;
            if (CurrentScreen == PreGameScreen.Records)
            {
                RebuildRecords();
            }
        }
        /// <summary>Число страниц стилей (S143): девятнадцать стилей страницами по пять.</summary>
        private int CountStylesPages()
        {
            return (RecordCatalog.GenreOrder.Length + StylesPerPage - 1) / StylesPerPage;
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
        /// S87, T82): связки с таким номером на вкладке нет — null.</summary>
        public RecordEntry? RecordOfType(int typeNumber)
        {
            foreach (var card in BuildCards(genreCode, classAdvanced, classFull))
            {
                if (int.TryParse(card.TypeNo, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var number)
                    && number == typeNumber)
                {
                    return card.Takes[0];
                }
            }

            return null;
        }
        /// <summary>Показанная страница стилей с нуля (T110y1, S143).</summary>
        public int StylesPage => stylesPage;
        /// <summary>Число страниц стилей (T110y1, S143).</summary>
        public int StylesPageCount => CountStylesPages();
        /// <summary>Экран «Стиль» (S143, рамка редакции 3, T110y1): все стили в порядке GenreOrder
        /// страницами по пять в полосе с листанием, четыре страницы (5, 5, 5, 4); кнопок страниц
        /// нет — листание у края (S149); текущий стиль подсвечен.</summary>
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

            var start = stylesPage * StylesPerPage;
            var codes = RecordCatalog.GenreOrder;
            var items = new List<BandItem>();
            for (var i = 0; i < StylesPerPage && start + i < codes.Length; i++)
            {
                var code = codes[start + i];
                var name = RecordCatalog.GenreName(code);
                var selected = code == genreCode;
                styleButtonTitles.Add(name);
                if (selected)
                {
                    selectedStyleButtonTitle = name;
                }

                // выбор стиля открывает «Записи» (S143): команда таблицы (T111f5d2z1),
                // действие окна зарегистрировано (Record.Genre, MainWindow.Flow.Record.cs)
                items.Add(new BandItem(name, CommandKind.Press, Targets.RecordGenre(code), selected));
            }

            SetBand(true, items.ToArray());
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

            // вкладки класса в полосе (S144; T95, разделы 4, 6): «Базовые N», «Продвинутые N» и
            // «Полные N», вкладка видна при N больше нуля, выбранная подсвечена; порядок всюду
            // базовые, продвинутые, полные
            var basicCards = BuildCards(genreCode, false, false);
            var advancedCards = BuildCards(genreCode, true, false);
            var fullCards = BuildCards(genreCode, false, true);
            var tabs = new List<BandItem>();
            if (basicCards.Count > 0)
            {
                tabs.Add(new BandItem("Базовые " + basicCards.Count, CommandKind.Press, Targets.RecordClassBasic, !classAdvanced && !classFull));
            }

            if (advancedCards.Count > 0)
            {
                tabs.Add(new BandItem("Продвинутые " + advancedCards.Count, CommandKind.Press, Targets.RecordClassAdvanced, classAdvanced && !classFull));
            }

            if (fullCards.Count > 0)
            {
                tabs.Add(new BandItem("Полные " + fullCards.Count, CommandKind.Press, Targets.RecordClassFull, classFull));
            }

            SetBand(false, tabs.ToArray());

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

            PlaceCardsRow(cards, paged: pageCount > 1);
            SetPageIndicator(recordsPage < pageCount - 1, recordsPage > 0, 0.0, 0.0);
            foreach (var entry in records)
            {
                if (entry.TrackRead && !shown.Contains(entry) && !ReferenceEquals(entry, currentRecord))
                {
                    entry.ReleaseTrack();
                }
            }
        }
        /// <summary>Карточка записи на «Записях» (S144; T110y3a): название в две строки,
        /// длительность и шкала сложности; мышь и жест открывают карточку командой
        /// Record.Open:Seq (T111f5d2i). Геометрию слота ряда ставит PlaceCardsRow.</summary>
        private FrameworkElement MakeRecordsCard(RecordCard card, string title)
        {
            var first = card.Takes[0];
            var body = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10),
            };
            var titleLabel = GameStyle.MakeText(title, 22, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            titleLabel.TextWrapping = TextWrapping.Wrap; // название в две строки (S144)
            titleLabel.TextAlignment = TextAlignment.Center;
            titleLabel.MaxHeight = 70; // две строки шрифта 22: длинные названия обрезаются, целиком в подсказке
            titleLabel.TextTrimming = TextTrimming.CharacterEllipsis;
            titleLabel.ToolTip = title;
            body.Children.Add(titleLabel);
            var duration = GameStyle.MakeText(
                    first.Stats == null ? "—" : FormatDuration(first.Stats.DurationSec),
                    15,
                    GameStyle.Solid(GameStyle.DimColor));
            duration.HorizontalAlignment = HorizontalAlignment.Center;
            duration.Margin = new Thickness(0, 6, 0, 0);
            body.Children.Add(duration);
            var stars = MakeStars(first.Stats?.Difficulty(DifficultyScale.Default));
            stars.HorizontalAlignment = HorizontalAlignment.Center;
            stars.Margin = new Thickness(0, 6, 0, 0);
            body.Children.Add(stars);

            var cardBorder = new Border
            {
                Background = GameStyle.Solid(GameStyle.PanelColor),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(GameStyle.Radius),
                Cursor = Cursors.Hand,
                Child = body,
            };

            // при наведении рамка акцента: триггер свойства можно задать только стилем (S70, T68)
            var style = new Style(typeof(Border));
            style.Setters.Add(new Setter(Border.BorderBrushProperty, GameStyle.Solid(GameStyle.PanelBorder)));
            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BorderBrushProperty, GameStyle.Solid(GameStyle.AccentColor)));
            style.Triggers.Add(hover);
            cardBorder.Style = style;

            FlowDecl.SetKind(cardBorder, CommandKind.Press); // команда карточки (T111f5d2i): мышь и жест ведёт таблица, как у кнопок
            FlowDecl.SetTarget(cardBorder, Targets.RecordOpen(first.Seq));
            return cardBorder;
        }
        /// <summary>
        /// Карточки стиля на вкладке класса (T95, разделы 5-6; T98, раздел 12): связки — записи стиля
        /// без Full и класса advanced, сгруппированные по номеру типа в порядке каталога; полные —
        /// по одной карточке на танец (одно исполнение), в порядке каталога. Takes каждой связки
        /// сортируются CompareTakes.
        /// </summary>
        private List<RecordCard> BuildCards(string genreCode, bool advanced, bool full)
        {
            var cards = new List<RecordCard>();
            if (full)
            {
                foreach (var entry in records)
                {
                    if (entry.GenreCode != genreCode || !entry.Full)
                    {
                        continue;
                    }

                    var card = new RecordCard
                    {
                        GenreCode = entry.GenreCode,
                        Full = true,
                        Advanced = entry.Advanced,
                        TypeNo = entry.TypeNo,
                    };
                    card.Takes.Add(entry);
                    cards.Add(card);
                }

                return cards;
            }

            foreach (var entry in records)
            {
                if (entry.GenreCode != genreCode || entry.Full || entry.Advanced != advanced)
                {
                    continue;
                }

                var card = cards.Find(c => c.TypeNo == entry.TypeNo);
                if (card == null)
                {
                    card = new RecordCard
                    {
                        GenreCode = entry.GenreCode,
                        Full = entry.Full,
                        Advanced = entry.Advanced,
                        TypeNo = entry.TypeNo,
                    };
                    cards.Add(card);
                }

                card.Takes.Add(entry);
            }

            foreach (var card in cards)
            {
                card.Takes.Sort(CompareTakes);
            }

            return cards;
        }
    }
}
