using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка раскладки (T109lt2, specs/player/trial-layout-gesture.md, S141):
    /// экран PreGameChrome строится в корне Grid 1320 на 780 в потоке STA без создания окна,
    /// разметка Measure/Arrange/UpdateLayout, цели собираются по правилу окна
    /// CollectGestureTargets (MainWindow.cs): видимые и доступные кнопки без Tag «no-gesture»
    /// и элементы с прикреплённым Gesture.Action, границы через TransformToAncestor к корню.
    /// У элемента без показанного окна IsVisible может быть ложью, поэтому видимость тест
    /// определяет по свойству Visibility вдоль предков до корня. Правило сборки целей
    /// продублировано здесь (метод окна не трогался); позже его стоит вынести в общий
    /// помощник, чтобы тест и окно не разошлись.
    ///
    /// Проверки по брифу T109lt2:
    /// - новые экраны (главное меню, «Стиль» страницами, «Записи» с вкладками и карточками,
    ///   заглушка «В разработке»): по зонам основного поля GestureTargetsMath.Fits истинно и
    ///   целей на экране не больше 12; зоны строит один общий вызов GestureTargetsMath.Build,
    ///   цели классифицируются по строке корневой сетки (0 — шапка, 2 — ряд 1, 4 — ряд 2);
    /// - плашки шапки («‹ Назад» и профиль): их зоны обрезаны верхним краем окна (высота
    ///   меньше 0,25 H, это допустимо), поэтому Fits ядра по ним не проверяется; проверяются
    ///   ширина зоны (не меньше 0,25 H или ширины кнопки, если кнопка шире), зазор между
    ///   зоной плашки и любой зоной ряда 1 (не меньше 0,10 H) и правило T109lb2: центр
    ///   плашки не ближе 0,125 H к боковому краю окна (зона не обрезана боком);
    /// - экраны, которые ещё не перестроены (карточка записи, профиль, обучение): тесты
    ///   фиксируют факт первого прогона «помещается» или «не помещается» с числом целей и
    ///   самой сжатой зоной в сообщении; после разбивки этих экранов другие задачи перевернут
    ///   ожидания на правило сетки.
    /// Итог замера 18.12.2026: основное поле всех новых экранов проходит (меню 5 целей,
    /// «Стиль» 9/10/4, «Записи» 9 на вкладках и страницах, заглушка 0; колонки 201.6x195);
    /// после сдвига плашек от краёв в PreGameChrome (T109lb2) плашки проходят ширину, зазор
    /// и центр от края на всех экранах с шапкой: зона «‹ …» 195x121 вместо обрезанных
    /// 152.9 и 145.3, у плашки профиля прежние 195x121.5.
    /// </summary>
    public class LayoutFitsTests
    {
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Допуск сравнений в пикселях: ширина/зазор сравниваются с запасом на double.</summary>
        private const double Eps = 1e-6;

        /// <summary>Карточка записи с рядом исполнений: LO advanced m0 в каталоге игры — три исполнения.</summary>
        private const string CardSeq = "gLO_sFM_cAll_d13_mLO0_ch01";

        // ------------------------------------------------------------------
        // Вход (S74, S76): жесты выключены, целей нет.
        // ------------------------------------------------------------------

        [Fact]
        public void LoginScreen_GesturesOff_NoTargets()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Login);
            });

            Assert.Null(layout.Chrome.GestureRoot);
            Assert.Equal(0, layout.TotalCount);
            Assert.Equal(0, layout.FieldCount);
            Assert.True(layout.FieldFits);
        }

        // ------------------------------------------------------------------
        // Новые экраны (T109lb): пункт 1 брифа — Fits по зонам основного поля,
        // целей на экране не больше 12.
        // ------------------------------------------------------------------

        [Fact]
        public void MenuScreen_MainField_Fits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Menu);
            });

            AssertFieldFits(layout, "Главное меню");
            // главное меню (S140): пять кнопок в ряду 1, «‹ Назад» в шапке нет (S142)
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(1, layout.RowCount(0)); // только плашка профиля
        }

        [Fact]
        public void StylesScreen_MainField_Fits_Page1()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome));

            AssertFieldFits(layout, "Стиль, страница 1");
            // 19 стилей страницами по 8 (S143): страница 1 — пять стилей ряда 1,
            // три стиля ряда 2 и включённая «›» в ряду 2
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(4, layout.RowCount(4));
            Assert.Equal(9, layout.FieldCount);
        }

        [Fact]
        public void StylesScreen_MainField_Fits_Page2()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome), TurnStylesForward);

            AssertFieldFits(layout, "Стиль, страница 2");
            // страница 2 — 8 стилей и обе кнопки листания
            Assert.Equal(10, layout.FieldCount);
        }

        [Fact]
        public void StylesScreen_MainField_Fits_Page3()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome), TurnStylesForwardTwice);

            AssertFieldFits(layout, "Стиль, страница 3");
            // 19 стилей: страница 3 — три стиля ряда 1 и включённая «‹» ряда 2 («›» выключена)
            Assert.Equal(3, layout.RowCount(2));
            Assert.Equal(4, layout.FieldCount);
        }

        [Fact]
        public void RecordsScreen_MainField_Fits_FirstPage()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome));

            AssertFieldFits(layout, "Записи LO, вкладка базовых, страница 1");
            // ряд 1: вкладки класса LO (базовые 12, продвинутые 18, полные 9) и включённая «›»
            Assert.Equal(4, layout.RowCount(2));
            // ряд 2 (S144): пять карточек
            Assert.Equal(5, layout.RowCount(4));
        }

        [Fact]
        public void RecordsScreen_MainField_Fits_LastPage()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome),
                (chrome, root) => chrome.ShowLastPage());

            AssertFieldFits(layout, "Записи LO, вкладка базовых, последняя страница");
            // 6 карточек базовых, 5 на страницу: последняя — 1 карточка
            Assert.Equal(1, layout.RowCount(4));
        }

        [Fact]
        public void RecordsScreen_MainField_Fits_FullTab()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome),
                (chrome, root) => chrome.SetClass(false, true));

            AssertFieldFits(layout, "Записи LO, вкладка полных, страница 1");
            // вкладка «Полные 9»: три вкладки ряда 1 и включённая «›», пять карточек ряда 2
            Assert.Equal(4, layout.RowCount(2));
            Assert.Equal(5, layout.RowCount(4));
        }

        [Fact]
        public void StubScreen_MainField_Fits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Stub);
            });

            AssertFieldFits(layout, "Заглушка «В разработке»");
            // заглушка (S140): «В разработке», целей в основном поле нет, кроме шапки
            Assert.Equal(0, layout.FieldCount);
            Assert.True(layout.StubTextFound, "текст «В разработке» не найден");
        }

        // ------------------------------------------------------------------
        // Плашки шапки (S142): пункт 2 брифа — ширина зоны плашки не меньше
        // 0,25 H (или ширины кнопки, если кнопка шире), зазор между зоной
        // плашки и любой зоной ряда 1 не меньше 0,10 H.
        // ------------------------------------------------------------------

        [Fact]
        public void HeaderPlates_WidthAndGap_Menu()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Menu);
            });

            AssertPlates(layout, "Главное меню");
        }

        /// <summary>Плашки шапки «Стиля» (S142, T109lb2): «‹ Главное» шириной 94.7 стоит на
        /// отступе 50,2 (0,125 H − половина ширины), зона 195x121 без обрезки боком; плашка
        /// профиля проходит без сдвига (центр в 118,8 от правого края при нужных 97,5).</summary>
        [Fact]
        public void HeaderPlates_WidthAndGap_Styles()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome));

            AssertPlates(layout, "Стиль");
        }

        /// <summary>Плашки шапки «Записей» (S142, T109lb2): «‹ Стили» шириной 79.6 стоит на
        /// отступе 57,7 (0,125 H − половина ширины), зона 195x121 без обрезки боком; плашка
        /// профиля проходит без сдвига.</summary>
        [Fact]
        public void HeaderPlates_WidthAndGap_Records()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome));

            AssertPlates(layout, "Записи");
        }

        /// <summary>Плашки шапки заглушки (S142, T109lb2): та же «‹ Главное» на отступе 50,2,
        /// зона 195x121 без обрезки боком; плашка профиля проходит без сдвига. Основное поле
        /// пусто (заглушка целей не имеет), зазор до ряда 1 неприменим.</summary>
        [Fact]
        public void HeaderPlates_WidthAndGap_Stub()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Stub);
            });

            AssertPlates(layout, "Заглушка");
        }

        // ------------------------------------------------------------------
        // Экраны, которые ещё не перестроены (бриф T109lt2, пункт 3): тесты
        // фиксируют факт первого прогона с числами в сообщении. Шапка после
        // T109lb сама даёт зоны высотой меньше 0,25 H, поэтому «не помещается»
        // ниже — в том числе из-за плашек шапки; после разбивки экранов другие
        // задачи перевернут ожидания на правило сетки.
        // ------------------------------------------------------------------

        [Fact]
        public void RecordCardScreen_OldLayout_Fact()
        {
            var layout = BuildScreen(chrome =>
            {
                var catalog = GameCatalogInto(chrome);
                var entry = catalog.First(e => e.Seq == CardSeq);
                chrome.SetHistory(DemoHistory.Build()); // EnsureHistory у окна: демо-история снимков
                chrome.SetRecord(entry);
                chrome.SetTakes(TakesOf(catalog, entry), entry);
                chrome.Show(PreGameScreen.Record);
                chrome.SetSpeed(1.0);
                chrome.SetViewCamera("c01", 0, true); // UpdateCardViewCamera: видео в копии нет
            });

            AssertFact(layout, "Карточка записи");
            AssertPlateCenters(layout, "Карточка записи"); // шапка общая, правило T109lb2 действует и здесь
        }

        [Fact]
        public void ProfileScreen_OldLayout_Fact()
        {
            var layout = BuildScreen(chrome =>
            {
                GameCatalogInto(chrome);
                chrome.SetHistory(DemoHistory.Build());
                chrome.Show(PreGameScreen.Profile);
            });

            AssertFact(layout, "Профиль");
            AssertPlateCenters(layout, "Профиль"); // шапка общая, правило T109lb2 действует и здесь
        }

        [Fact]
        public void TutorialScreen_OldLayout_Fact()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Tutorial);
                chrome.SetTutorialSpeaker(true);
                var step = TutorialStep.Point;
                var shift = GestureLeader.HeadShift(step, 0.3);
                chrome.ShowTutorial(step, GestureLeader.PoseAt(step, 0.3), null, shift.XM, shift.YM, 0.3);
            });

            AssertFact(layout, "Обучение");
            AssertPlateCenters(layout, "Обучение"); // шапка общая, правило T109lb2 действует и здесь
        }

        // ------------------------------------------------------------------
        // Данные экранов
        // ------------------------------------------------------------------

        /// <summary>Демо-профили в chrome, как у состояний снимков (S68): в памяти, «Демо» текущий.</summary>
        private static void DemoProfilesInto(PreGameChrome chrome)
        {
            chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: true));
        }

        /// <summary>Каталог игры по specs/player (RecordCatalog.LoadGame, как у снимков и обычного
        /// запуска), открыт стиль LO; таблицы показателей data нет — записи без Stats.</summary>
        private static List<RecordEntry> GameCatalogInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"));
            chrome.SetRecords(catalog, "LO");
            return catalog;
        }

        /// <summary>Каталог и экран «Стиль» (S143): страница 1, стиль LO выбран.</summary>
        private static void CatalogIntoStyles(PreGameChrome chrome)
        {
            GameCatalogInto(chrome);
            chrome.Show(PreGameScreen.Styles);
        }

        /// <summary>Каталог и экран «Записи» (S144): вкладка базовых, страница 1.</summary>
        private static void CatalogIntoRecords(PreGameChrome chrome)
        {
            GameCatalogInto(chrome);
            chrome.Show(PreGameScreen.Records);
        }

        /// <summary>Дубль TakesOf окна (MainWindow.cs): исполнения связки записи — тот же стиль,
        /// класс и номер; полный танец — единственное исполнение сам.</summary>
        private static List<RecordEntry> TakesOf(List<RecordEntry> catalog, RecordEntry entry)
        {
            if (entry.Full)
            {
                return new List<RecordEntry> { entry };
            }

            var takes = catalog.Where(e => !e.Full
                && e.GenreCode == entry.GenreCode
                && e.Advanced == entry.Advanced
                && e.TypeNo == entry.TypeNo).ToList();
            takes.Sort(PreGameChrome.CompareTakes);
            return takes;
        }

        // ------------------------------------------------------------------
        // Взаимодействие: листание «Стиля» кликом кнопки ряда 2 (TurnStylesPage
        // у окна закрыт; Click — маршрутизируемое событие, обработчик клика
        // срабатывает без окна и мыши).
        // ------------------------------------------------------------------

        private static void TurnStylesForward(PreGameChrome chrome, Grid chromeRoot)
        {
            ClickRowButton(chromeRoot, 4, "›", "кнопка листания «›» ряда 2 «Стиля»");
        }

        private static void TurnStylesForwardTwice(PreGameChrome chrome, Grid chromeRoot)
        {
            ClickRowButton(chromeRoot, 4, "›", "кнопка листания «›» ряда 2 «Стиля» (шаг 1)");
            ClickRowButton(chromeRoot, 4, "›", "кнопка листания «›» ряда 2 «Стиля» (шаг 2)");
        }

        private static void ClickRowButton(Grid chromeRoot, int row, string glyph, string what)
        {
            var button = FindRowButton(chromeRoot, row, glyph);
            Assert.True(button != null, what + " не найдена на строке " + row + " корневой сетки");
            button!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        }

        /// <summary>Включённая кнопка ряда с текстом-глифом («‹» или «›») в поддереве строки
        /// корневой сетки: у кнопки листания содержимое — TextBlock с глифом.</summary>
        private static Button? FindRowButton(Grid chromeRoot, int row, string glyph)
        {
            foreach (var element in Descendants(chromeRoot))
            {
                if (element is Button button && button.IsEnabled
                    && button.Content is TextBlock label && label.Text == glyph
                    && RootRowOf(button, chromeRoot) == row)
                {
                    return button;
                }
            }

            return null;
        }

        /// <summary>Есть ли в дереве TextBlock с таким текстом.</summary>
        private static bool ContainsText(DependencyObject node, string text)
        {
            foreach (var child in ChildrenOf(node))
            {
                if (child is TextBlock block && block.Text == text)
                {
                    return true;
                }

                if (ContainsText(child, text))
                {
                    return true;
                }
            }

            return false;
        }

        private static IEnumerable<DependencyObject> ChildrenOf(DependencyObject node)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                yield return VisualTreeHelper.GetChild(node, i);
            }
        }

        private static IEnumerable<FrameworkElement> Descendants(DependencyObject node)
        {
            foreach (var child in ChildrenOf(node))
            {
                if (child is FrameworkElement element)
                {
                    yield return element;
                }

                foreach (var descendant in Descendants(child))
                {
                    yield return descendant;
                }
            }
        }

        // ------------------------------------------------------------------
        // Построение и измерение
        // ------------------------------------------------------------------

        private sealed class TargetInfo
        {
            public FrameworkElement Element = null!;

            /// <summary>Имя цели для сообщений: текст кнопки или тип элемента; снимается
            /// внутри STA-потока, без окна элементы с другого потока читать нельзя.</summary>
            public string Name = string.Empty;
            public int Row;
            public Zone Bound;
            public Zone Zone;
        }

        private sealed class Layout
        {
            public PreGameChrome Chrome = null!;
            public Grid ChromeRoot = null!;
            public List<TargetInfo> Targets = new List<TargetInfo>();
            public List<Zone> FieldZones = new List<Zone>();

            /// <summary>Есть ли в дереве текст «В разработке» (снимается внутри STA-потока).</summary>
            public bool StubTextFound { get; set; }

            public int TotalCount
            {
                get { return Targets.Count; }
            }

            public int FieldCount
            {
                get { return FieldZones.Count; }
            }

            public int RowCount(int row)
            {
                return Targets.Count(t => t.Row == row);
            }

            public bool FieldFits { get; set; }
            public bool AllFits { get; set; }
            public string Tightest { get; set; } = string.Empty;
            public string TightestField { get; set; } = string.Empty;
            public double[] RowHeights { get; set; } = Array.Empty<double>();
        }

        /// <summary>Строит экран без окна: chrome.Root в Grid 1320 на 780, Measure, Arrange,
        /// UpdateLayout, затем interact (листание, вкладка) и повторная разметка, затем сбор
        /// целей и зон. Всё внутри потока STA.</summary>
        private static Layout BuildScreen(Action<PreGameChrome> feed, Action<PreGameChrome, Grid>? interact = null)
        {
            Layout? result = null;
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var chromeRoot = (Grid)chrome.Root;
                var root = new Grid { Width = RootWidth, Height = RootHeight };
                root.Children.Add(chrome.Root);
                feed(chrome);
                Arrange(root);
                interact?.Invoke(chrome, chromeRoot);
                Arrange(root);
                result = MeasureTargets(chrome, chromeRoot, root);
            });
            return result!;
        }

        private static void Arrange(Grid root)
        {
            root.Measure(new Size(RootWidth, RootHeight));
            root.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            root.UpdateLayout();
        }

        /// <summary>Границы целей и зоны: то же преобразование, что у окна (MainWindow.cs,
        /// CollectGestureTargets): TransformToAncestor к корню, цели без нулевой стороны.
        /// Один общий вызов GestureTargetsMath.Build по всем целям, как у окна; цель
        /// классифицируется строкой прямого предка в корневой сетке chrome (0 — шапка,
        /// 2 — ряд 1, 4 — ряд 2, прочее — содержимое прежних экранов).</summary>
        private static Layout MeasureTargets(PreGameChrome chrome, Grid chromeRoot, Grid root)
        {
            var layout = new Layout { Chrome = chrome, ChromeRoot = chromeRoot };
            layout.RowHeights = chromeRoot.RowDefinitions.Select(r => r.ActualHeight).ToArray();
            layout.StubTextFound = ContainsText(chromeRoot, "В разработке");
            var gestureRoot = chrome.GestureRoot;
            if (gestureRoot != null)
            {
                foreach (var element in CollectTargets(gestureRoot, root))
                {
                    var rect = element.TransformToAncestor(root).TransformBounds(new Rect(element.RenderSize));
                    if (rect.Width > 0 && rect.Height > 0)
                    {
                        layout.Targets.Add(new TargetInfo
                        {
                            Element = element,
                            Name = DescribeElement(element),
                            Row = RootRowOf(element, chromeRoot),
                            Bound = new Zone(rect.Left, rect.Top, rect.Width, rect.Height),
                            Zone = default,
                        });
                    }
                }
            }

            var bounds = layout.Targets.Select(t => t.Bound).ToList();
            var zones = GestureTargetsMath.Build(bounds, RootWidth, RootHeight);
            for (var i = 0; i < layout.Targets.Count; i++)
            {
                layout.Targets[i].Zone = zones[i];
                if (layout.Targets[i].Row == 2 || layout.Targets[i].Row == 4)
                {
                    layout.FieldZones.Add(zones[i]);
                }
            }

            layout.FieldFits = GestureTargetsMath.Fits(layout.FieldZones, RootHeight);
            layout.AllFits = GestureTargetsMath.Fits(zones, RootHeight);
            layout.Tightest = DescribeTightest(zones);
            layout.TightestField = DescribeTightest(layout.FieldZones);
            return layout;
        }

        /// <summary>Сбор целей — дубль правила окна CollectGestureTargets (MainWindow.cs), с той
        /// разницей, что видимость определяется по свойству Visibility вдоль предков до корня:
        /// у элемента без показанного окна IsVisible может быть ложью. Позже правило стоит
        /// вынести в общий помощник окна и теста.</summary>
        private static List<FrameworkElement> CollectTargets(DependencyObject root, DependencyObject visualRoot)
        {
            var list = new List<FrameworkElement>();
            CollectTargets(root, visualRoot, list);
            return list;
        }

        private static void CollectTargets(DependencyObject node, DependencyObject visualRoot, List<FrameworkElement> list)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (child is FrameworkElement element && VisibleToRoot(element, visualRoot)
                    && (element.Tag as string) != "no-gesture"
                    && ((element is Button button && button.IsEnabled) || Gesture.GetAction(element) != null))
                {
                    list.Add(element);
                }

                if (child is Visual || child is System.Windows.Media.Media3D.Visual3D)
                {
                    CollectTargets(child, visualRoot, list);
                }
            }
        }

        /// <summary>Видимость по цепочке предков до корня: у каждого FrameworkElement на пути
        /// Visibility должен быть Visible (замена IsVisible для не показанного дерева).</summary>
        private static bool VisibleToRoot(FrameworkElement element, DependencyObject root)
        {
            var node = (DependencyObject)element;
            while (node != null)
            {
                if (node is FrameworkElement frameworkElement && frameworkElement.Visibility != Visibility.Visible)
                {
                    return false;
                }

                if (ReferenceEquals(node, root))
                {
                    return true;
                }

                node = VisualTreeHelper.GetParent(node);
            }

            return false; // корень не достигнут: элемент вне дерева
        }

        /// <summary>Строка корневой сетки chrome, в поддереве прямого предка которой лежит цель:
        /// 0 — шапка, 2 — ряд 1, 4 — ряд 2; −1 — корень не достигнут.</summary>
        private static int RootRowOf(FrameworkElement element, Grid chromeRoot)
        {
            var node = (DependencyObject)element;
            while (node != null)
            {
                var parent = VisualTreeHelper.GetParent(node);
                if (ReferenceEquals(parent, chromeRoot) && node is FrameworkElement child)
                {
                    return Grid.GetRow(child);
                }

                node = parent;
            }

            return -1;
        }

        // ------------------------------------------------------------------
        // Проверки
        // ------------------------------------------------------------------

        /// <summary>Пункт 1 брифа: Fits по зонам основного поля истинно и целей на экране
        /// не больше 12; число целей и самая сжатая зона — в сообщении.</summary>
        private static void AssertFieldFits(Layout layout, string screen)
        {
            Assert.True(layout.FieldFits, "«" + screen + "»: поле не помещается по правилу сетки: целей поле="
                + layout.FieldCount + ", всего=" + layout.TotalCount + ", самая сжатая зона поля " + layout.TightestField);
            Assert.True(layout.TotalCount <= GestureTargetsMath.MaxTargets,
                "«" + screen + "»: целей на экране " + layout.TotalCount + " больше " + GestureTargetsMath.MaxTargets);
        }

        /// <summary>Пункт 2 брифа: у каждой плашки шапки ширина зоны не меньше 0,25 H (или
        /// ширины кнопки, если кнопка шире), зазор между зоной плашки и любой зоной ряда 1
        /// не меньше 0,10 H; плюс правило T109lb2 — центр плашки не ближе 0,125 H к боковому
        /// краю окна (AssertPlateCenters); высота зоны плашки меньше 0,25 H — допустимо
        /// (обрезка верхним краем окна), нарушение фиксируется в сообщении. Все нарушения
        /// собираются разом, чтобы в отказе были числа по всем плашкам.</summary>
        private static void AssertPlates(Layout layout, string screen)
        {
            var minSide = GestureTargetsMath.MinZoneFrac * RootHeight;
            var gap = GestureTargetsMath.GapFrac * RootHeight;
            var plates = layout.Targets.Where(t => t.Row == 0).ToList();
            var row1 = layout.Targets.Where(t => t.Row == 2).ToList();
            Assert.True(plates.Count > 0, "«" + screen + "»: плашек шапки не найдено (целей всего "
                + layout.TotalCount + ")");
            var problems = new List<string>();
            AppendPlateCenterProblems(layout, problems);
            foreach (var plate in plates)
            {
                var name = plate.Name;
                var requiredWidth = Math.Max(minSide, plate.Bound.Width);
                if (plate.Zone.Width < requiredWidth - Eps)
                {
                    problems.Add("плашка " + name + " сжата по ширине: зона " + Format(plate.Zone)
                        + ", кнопка " + Format(plate.Bound) + ", требуется ширина " + FormatNumber(requiredWidth));
                }

                if (plate.Zone.Height >= minSide + Eps)
                {
                    problems.Add("плашка " + name + " не обрезана верхним краем: зона " + Format(plate.Zone)
                        + " (ожидалась высота меньше " + FormatNumber(minSide) + ")");
                }

                foreach (var target in row1)
                {
                    var separation = Separation(plate.Zone, target.Zone);
                    if (separation < gap - Eps)
                    {
                        problems.Add("плашка " + name + ": зазор до зоны ряда 1 (" + Format(target.Zone)
                            + ") равен " + FormatNumber(separation) + ", меньше " + FormatNumber(gap));
                    }
                }
            }

            Assert.True(problems.Count == 0, "«" + screen + "»: плашки шапки не проходят правило сетки ("
                + layout.TotalCount + " целей на экране): " + string.Join("; ", problems));
        }

        /// <summary>Правило T109lb2 на всех экранах с шапкой: центр плашки не ближе 0,125
        /// высоты окна к боковому краю — зона шириной 0,25 H целиком в окне, боком не обрезана.
        /// Расстояние считается по кнопке: зона строится центрированием на кнопке, поэтому
        /// центр кнопки равен центру необрезанной зоны. Обрезка верхним краем остаётся
        /// допустимой и здесь не проверяется.</summary>
        private static void AssertPlateCenters(Layout layout, string screen)
        {
            var problems = new List<string>();
            AppendPlateCenterProblems(layout, problems);
            Assert.True(problems.Count == 0, "«" + screen + "»: центр плашки шапки ближе 0,125 высоты окна к боковому краю ("
                + layout.TotalCount + " целей на экране): " + string.Join("; ", problems));
        }

        /// <summary>Нарушения правила T109lb2 по всем плашкам строки 0: у каждой расстояние
        /// центра кнопки до ближайшего бокового края окна не меньше 0,125 высоты окна.</summary>
        private static void AppendPlateCenterProblems(Layout layout, List<string> problems)
        {
            var minCenter = GestureTargetsMath.MinZoneFrac / 2.0 * RootHeight;
            foreach (var plate in layout.Targets.Where(t => t.Row == 0))
            {
                var left = plate.Bound.CenterX;
                var right = RootWidth - left;
                if (Math.Min(left, right) < minCenter - Eps)
                {
                    problems.Add("плашка " + plate.Name + ": центр в " + FormatNumber(left)
                        + " от левого края и в " + FormatNumber(right) + " от правого, нужно не меньше "
                        + FormatNumber(minCenter));
                }
            }
        }

        /// <summary>Пункт 3 брифа: факт первого прогона по всем целям экрана (числа сняты
        /// прогоном 18.12.2026, карточка 13 целей и зона 0x137, профиль 16 и 330x0, обучение
        /// 3 и 153x121 — все «не помещаются», у карточки и профиля рамки старой раскладки, у
        /// обучения и у остальных зона плашки шапки 153x121 после обрезки краями). После
        /// разбивки этих экранов другие задачи перевернут ожидание на правило сетки.</summary>
        private static void AssertFact(Layout layout, string screen)
        {
            Assert.False(layout.AllFits, "«" + screen + "» помещается по факту первого прогона — факт изменился: целей="
                + layout.TotalCount + ", самая сжатая " + layout.Tightest);
        }

        // ------------------------------------------------------------------
        // Описания для сообщений
        // ------------------------------------------------------------------

        private static string DescribeElement(FrameworkElement element)
        {
            if (element is Button button && button.Content is TextBlock label && label.Text.Length > 0)
            {
                return "«" + label.Text + "»";
            }

            return element.GetType().Name;
        }

        private static string Format(Zone zone)
        {
            return FormatNumber(zone.X) + "," + FormatNumber(zone.Y) + " "
                + FormatNumber(zone.Width) + "x" + FormatNumber(zone.Height);
        }

        private static string FormatNumber(double value)
        {
            return value.ToString("0.#", CultureInfo.InvariantCulture);
        }

        /// <summary>Самая сжатая зона: наименьшая из меньших сторон; для сообщений с числами.</summary>
        private static string DescribeTightest(IReadOnlyList<Zone> zones)
        {
            if (zones.Count == 0)
            {
                return "нет зон";
            }

            var best = 0;
            for (var i = 1; i < zones.Count; i++)
            {
                if (Math.Min(zones[i].Width, zones[i].Height) < Math.Min(zones[best].Width, zones[best].Height))
                {
                    best = i;
                }
            }

            var minSide = GestureTargetsMath.MinZoneFrac * RootHeight;
            var zone = zones[best];
            return "зона " + best.ToString(CultureInfo.InvariantCulture) + ": "
                + zone.Width.ToString("0", CultureInfo.InvariantCulture) + "x"
                + zone.Height.ToString("0", CultureInfo.InvariantCulture)
                + " при минимуме стороны " + minSide.ToString("0", CultureInfo.InvariantCulture);
        }

        /// <summary>Разнос пары прямоугольных зон: наибольшее из осевых расстояний (по оси X,
        /// если зоны разведены по горизонтали, иначе по Y); отрицательное — перекрытие. Тот же
        /// критерий разведённости, что у GestureTargetsMath.SeparatePair.</summary>
        private static double Separation(Zone a, Zone b)
        {
            var gapX = Math.Max(a.X, b.X) - Math.Min(a.Right, b.Right);
            var gapY = Math.Max(a.Y, b.Y) - Math.Min(a.Bottom, b.Bottom);
            return Math.Max(gapX, gapY);
        }
    }
}
