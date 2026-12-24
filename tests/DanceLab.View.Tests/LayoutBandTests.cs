using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка новой рамки «Кнопки снизу» (T110y1, specs/player/trial-layout-gesture.md,
    /// редакция 3: «Считалка», S141, S143, S148, S149, контракт «Безоконная проверка раскладки»):
    /// экран строится в корне 1320 на 780 в потоке STA без окна (StaRunner), разметка
    /// Measure/Arrange/UpdateLayout, цели собираются по правилу окна CollectGestureTargets
    /// (видимые доступные кнопки без Tag «no-gesture» и элементы с Gesture.Action), зоны полосы —
    /// по BuildStrip, прочих целей — по Build.
    ///
    /// Проверки по брифу T110y1:
    /// - главное меню: пять кнопок полосы, слоты по StripMath.Slots(5, 1320, 780, false) —
    ///   X 48,36; 297,85; 547,34; 796,84; 1046,33, ширина 225,31, верх 603,72, высота 127,92
    ///   (допуск 1 пиксель); Fits истинно по BuildStrip; полоса не ниже 0,774 H. Бриф ждёт
    ///   7 целей на меню: по коду их 6 — в шапке меню одна плашка (профиль), «‹ Назад» нет
    ///   (S142); расхождение брифа с кодом записано в отчёт задачи, тест держит 6;
    /// - «Стиль», страница 1: пять кнопок с листанием шириной 209,4 и полем 88,14,
    ///   индикатор листания показан;
    /// - узкое окно 1287 на 780 (площадь 1,65 к 1): Fits истинно, кнопка не уже 0,25 H;
    /// - меню паузы (GameChrome без окна): четыре кнопки шириной 287,7 по
    ///   StripMath.Slots(4, W, H, false).
    ///
    /// Проверки по правке первого контура T110y1b (снимки ведущего проекта):
    /// - шапка на экранах рамки у верхнего края: низ плашек не ниже 0,12 H, верх поля
    ///   содержания не выше 0,15 H (пункт 1);
    /// - кольцо индикатора листания целиком внутри окна с отступом не меньше 6 пикселей
    ///   на «Стиле», диаметр — меньшее из 0,113 H и (поле − 12) (пункт 3);
    /// - нижняя полоса HUD: повторные SetPauseMenu(false) не возвращают полосу, скрытую
    ///   UpdateBottomVisibility(false) (пункт 6); строка подсказки меню паузы — текст
    ///   словаря без «и назад» (пункт 2).
    /// </summary>
    public class LayoutBandTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Ширина узкого окна (площадь 1,65 к 1, «Считалка»): 1287 на 780.</summary>
        private const double NarrowRootWidth = 1287.0;

        /// <summary>Допуск сравнений: 1 пиксель (бриф T110y1).</summary>
        private const double Px = 1.0;

        /// <summary>Отступ кольца индикатора листания от края окна, пикселей (T110y1b).</summary>
        private const double RingEdge = 6.0;

        private sealed class BandLayout
        {
            public PreGameChrome Chrome = null!;
            public double Width;
            public double Height;

            /// <summary>Границы целей полосы (Tag «band-target») в порядке сбора.</summary>
            public List<Zone> BandBounds = new List<Zone>();

            /// <summary>Границы целей ряда содержания (Tag «band-target» над карточкой записи,
            /// T110y2): полоса — ниже 0,7 высоты, ряд — выше.</summary>
            public List<Zone> RowBounds = new List<Zone>();

            /// <summary>Имена целей ряда содержания в порядке сбора (T110y2).</summary>
            public List<string> RowNames = new List<string>();

            /// <summary>Fits по зонам ряда содержания.</summary>
            public bool RowFits;

            /// <summary>Границы всех целей в порядке сбора.</summary>
            public List<Zone> AllBounds = new List<Zone>();

            /// <summary>Имена целей (текст кнопки) в порядке сбора.</summary>
            public List<string> Names = new List<string>();

            /// <summary>Зоны полосы по GestureTargetsMath.BuildStrip.</summary>
            public List<Zone> StripZones = new List<Zone>();

            /// <summary>Fits по зонам полосы.</summary>
            public bool StripFits;

            /// <summary>Прямоугольники видимых плашек шапки в координатах площади (T110y1b).</summary>
            public List<Rect> HeaderPlateRects = new List<Rect>();

            /// <summary>Прямоугольник поля содержания в координатах площади (T110y1b).</summary>
            public Rect ContentRect;

            /// <summary>Прямоугольники видимых колец индикатора листания в координатах площади (T110y1b).</summary>
            public List<Rect> RingRects = new List<Rect>();

            /// <summary>Прямоугольник карточки записи в координатах площади (правка T110y2f).</summary>
            public Rect CardRect = Rect.Empty;
        }

        // ------------------------------------------------------------------
        // 1. Главное меню: полоса из шести по счёту «Считалки» — заполнена
        // до предела шести полосных целей кнопкой «Настройки» (T110y1, T110ae3).
        // ------------------------------------------------------------------

        [Fact]
        public void MenuScreen_BandButtons_ByStripMath()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Menu);
            });

            Assert.True(layout.Chrome.IsBandFrame, "главное меню в новой рамке");
            Assert.Equal(6, layout.BandBounds.Count);
            var slots = StripMath.Slots(6, layout.Width, layout.Height, false);
            var expectedX = new[] { 35.88, 246.39, 456.90, 667.41, 877.92, 1088.43 };
            for (var i = 0; i < layout.BandBounds.Count; i++)
            {
                var bound = layout.BandBounds[i];
                Assert.True(Math.Abs(bound.X - expectedX[i]) <= Px,
                    "кнопка " + i + " меню: X " + bound.X.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось " + expectedX[i].ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(bound.X - slots[i].X) <= Px,
                    "кнопка " + i + " меню: X не из StripMath.Slots");
                Assert.True(Math.Abs(bound.Width - slots[i].Width) <= Px,
                    "кнопка " + i + " меню: ширина " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось " + slots[i].Width.ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(bound.Y - StripMath.BandTopFrac * layout.Height) <= Px,
                    "кнопка " + i + " меню: верх " + bound.Y.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидался 0,774 H");
                Assert.True(Math.Abs(bound.Height - StripMath.BandHeightFrac * layout.Height) <= Px,
                    "кнопка " + i + " меню: высота " + bound.Height.ToString("0.00", CultureInfo.InvariantCulture));
            }

            // полоса не ниже 0,774 H: верх всех кнопок полосы
            Assert.True(layout.BandBounds.All(b => b.Y >= StripMath.BandTopFrac * layout.Height - Px),
                "кнопки полосы выше 0,774 H");

            // Fits по зонам полосы (BuildStrip)
            Assert.True(layout.StripFits, "полоса главного меню не проходит Fits по BuildStrip");

            // целей на меню: 7 — плашка профиля в шапке и шесть кнопок полосы («‹ Назад»
            // в шапке меню нет, S142); полоса заполнена до предела шести (T110ae3)
            Assert.Equal(7, layout.AllBounds.Count);
        }

        // ------------------------------------------------------------------
        // 2. «Стиль», страница 1: пять кнопок с листанием, индикатор показан.
        // ------------------------------------------------------------------

        [Fact]
        public void StylesScreen_Page1_PagedBand_WithIndicator()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                GameCatalogInto(chrome);
                chrome.Show(PreGameScreen.Styles);
            });

            Assert.True(layout.Chrome.IsBandFrame, "«Стиль» в новой рамке");
            Assert.Equal(5, layout.BandBounds.Count);
            var slots = StripMath.Slots(5, layout.Width, layout.Height, true);
            for (var i = 0; i < layout.BandBounds.Count; i++)
            {
                Assert.True(Math.Abs(layout.BandBounds[i].Width - slots[i].Width) <= Px,
                    "кнопка " + i + " стиля: ширина " + layout.BandBounds[i].Width.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось " + slots[i].Width.ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(layout.BandBounds[i].X - slots[i].X) <= Px,
                    "кнопка " + i + " стиля: X " + layout.BandBounds[i].X.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось " + slots[i].X.ToString("0.00", CultureInfo.InvariantCulture));
            }

            // поле с листанием 88,14 (0,113 H): первая кнопка от левого края площади
            Assert.True(Math.Abs(layout.BandBounds[0].X - 0.113 * layout.Height) <= Px,
                "поле листаемой полосы " + layout.BandBounds[0].X.ToString("0.00", CultureInfo.InvariantCulture)
                + ", ожидалось " + (0.113 * layout.Height).ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(layout.StripFits, "полоса «Стиля» не проходит Fits по BuildStrip");
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания не показан на странице 1");
            Assert.Equal(4, layout.Chrome.StylesPageCount);
            Assert.Equal(0, layout.Chrome.StylesPage);
            Assert.Equal(5, layout.Chrome.BandTitles.Count);
        }

        // ------------------------------------------------------------------
        // 2a. «Локинг» на второй странице «Стиля» (T110y3h, редакция 3): пять
        //     стилей на странице, «Локинг» седьмой в GenreOrder; листание
        //     TurnStylesPage(1) — тот же вызов, что окно делает в снимке
        //     gesture-point.
        // ------------------------------------------------------------------

        [Fact]
        public void StylesScreen_Locking_OnSecondPage_AfterTurnForward()
        {
            // состояние chrome читается и листается внутри STA-потока (BuildScreen):
            // снаружи доступны только обычные данные, снимаем их копиями
            (int PageBefore, int PageAfter, int PageCount, List<string> First, List<string> Second)? result = null;
            BuildScreen(RootWidth, chrome =>
            {
                GameCatalogInto(chrome);
                chrome.Show(PreGameScreen.Styles);
                var first = new List<string>(chrome.BandTitles);
                var pageBefore = chrome.StylesPage;
                var pageCount = chrome.StylesPageCount;
                // листание вперёд на одну страницу — вызов состояния gesture-point (T110y3h)
                chrome.TurnStylesPage(1);
                result = (pageBefore, chrome.StylesPage, pageCount, first, new List<string>(chrome.BandTitles));
            });

            Assert.True(result != null, "BuildScreen не выполнил feed");
            var state = result!.Value;
            // первая страница: пять кнопок, «Локинг» на ней нет (седьмой в GenreOrder)
            Assert.Equal(0, state.PageBefore);
            Assert.Equal(4, state.PageCount);
            Assert.Equal(5, state.First.Count);
            Assert.DoesNotContain("Локинг", state.First);
            // листание вперёд на страницу 2 показывает «Локинг»
            Assert.Equal(1, state.PageAfter);
            Assert.Contains("Локинг", state.Second);
        }

        // ------------------------------------------------------------------
        // 3. Узкое окно 1287 на 780: площадь 1,65 к 1, полоса помещается.
        // ------------------------------------------------------------------

        [Fact]
        public void NarrowArea_StylesBand_Fits_NotNarrowerThanQuarter()
        {
            var layout = BuildScreen(NarrowRootWidth, chrome =>
            {
                GameCatalogInto(chrome);
                chrome.Show(PreGameScreen.Styles);
            });

            Assert.True(layout.StripFits, "полоса «Стиля» на площади 1,65 к 1 не проходит Fits");
            var minSide = GestureTargetsMath.MinZoneFrac * layout.Height;
            foreach (var bound in layout.BandBounds)
            {
                Assert.True(bound.Width >= minSide - Px,
                    "кнопка полосы уже 0,25 H: " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture));
            }
        }

        // ------------------------------------------------------------------
        // 4. Меню паузы (GameChrome без окна): полоса четырёх по Slots(4).
        // ------------------------------------------------------------------

        [Fact]
        public void PauseMenu_FourBandButtons_ByStripMath()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var game = new GameChrome();
                    game.SetWindowSize(RootWidth, RootHeight);
                    game.SetPauseMenuHint(string.Empty);
                    game.SetPauseMenu(true);
                    var host = new Grid { Width = RootWidth, Height = RootHeight };
                    host.Children.Add(game.Overlay);
                    host.Measure(new Size(RootWidth, RootHeight));
                    host.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                    host.UpdateLayout();
                    var buttons = DescendantButtons(game.PauseMenuRoot)
                        .Where(b => b.Visibility == Visibility.Visible && b.IsEnabled).ToList();
                    Assert.Equal(4, buttons.Count);
                    var slots = StripMath.Slots(4, RootWidth, RootHeight, false);
                    for (var i = 0; i < buttons.Count; i++)
                    {
                        var rect = buttons[i].TransformToAncestor(host)
                            .TransformBounds(new Rect(buttons[i].RenderSize));
                        Assert.True(Math.Abs(rect.Width - slots[i].Width) <= Px,
                            "кнопка паузы " + i + ": ширина " + rect.Width.ToString("0.00", CultureInfo.InvariantCulture)
                            + ", ожидалось " + slots[i].Width.ToString("0.00", CultureInfo.InvariantCulture));
                        Assert.True(Math.Abs(rect.Y - StripMath.BandTopFrac * RootHeight) <= Px,
                            "кнопка паузы " + i + ": верх " + rect.Y.ToString("0.00", CultureInfo.InvariantCulture));
                    }

                    // нижняя полоса HUD на паузе скрыта, верхняя видна (S148)
                    Assert.Equal(Visibility.Collapsed, game.Bottom.Visibility);
                    Assert.Equal(Visibility.Visible, game.Top.Visibility);
                    result = ("pause", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "меню паузы без окна не строится: " + string.Join("; ", failures));
            Assert.True(result != null, "меню паузы не проверено");
        }

        // ------------------------------------------------------------------
        // 5. Шапка на экранах рамки у верхнего края, поле содержания под ней
        //    (правка первого контура T110y1b, пункт 1: на снимках шапка встала
        //    на 0,35 H — при явной высоте Stretch центрировал её в строке 0,733 H).
        // ------------------------------------------------------------------

        [Fact]
        public void BandScreens_HeaderPlates_AtTop_ContentBelow()
        {
            foreach (var feed in new Action<PreGameChrome>[] { MenuInto, GameCatalogInto })
            {
                var layout = BuildScreen(RootWidth, feed);

                Assert.True(layout.Chrome.IsBandFrame, "экран в новой рамке");
                Assert.True(layout.HeaderPlateRects.Count > 0, "видимые плашки шапки не найдены");
                var plateBottomLimit = 0.12 * layout.Height; // низ плашек не ниже 0,12 H (93,6 пикселя)
                foreach (var rect in layout.HeaderPlateRects)
                {
                    Assert.True(rect.Bottom <= plateBottomLimit + Px,
                        "плашка шапки ниже 0,12 H: низ " + rect.Bottom.ToString("0.00", CultureInfo.InvariantCulture)
                        + ", граница " + plateBottomLimit.ToString("0.00", CultureInfo.InvariantCulture));
                }

                // верх поля содержания не выше 0,15 H, то есть не левее шапки (0,154 H)
                var contentTopLimit = 0.15 * layout.Height;
                Assert.True(layout.ContentRect.Top >= contentTopLimit - Px,
                    "поле содержания выше 0,15 H: верх " + layout.ContentRect.Top.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", граница " + contentTopLimit.ToString("0.00", CultureInfo.InvariantCulture));
            }
        }

        // ------------------------------------------------------------------
        // 6. Кольцо индикатора листания целиком внутри окна («Стиль», страница 1)
        //    (правка первого контура T110y1b, пункт 3: кольцо 88 пикселей в поле
        //    88 пикселей резалось краем окна).
        // ------------------------------------------------------------------

        [Fact]
        public void StylesScreen_PageIndicatorRing_InsideWindow()
        {
            var layout = BuildScreen(RootWidth, GameCatalogInto);

            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания не показан");
            Assert.Single(layout.RingRects); // на странице 1 виден только кольцо «›»
            var rect = layout.RingRects[0];
            Assert.True(rect.Left >= RingEdge - Px,
                "кольцо ближе 6 пикселей к левому краю: " + rect.Left.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(rect.Top >= RingEdge - Px,
                "кольцо ближе 6 пикселей к верхнему краю: " + rect.Top.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(rect.Right <= layout.Width - RingEdge + Px,
                "кольцо ближе 6 пикселей к правому краю: правый край " + rect.Right.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(rect.Bottom <= layout.Height - RingEdge + Px,
                "кольцо ближе 6 пикселей к нижнему краю: " + rect.Bottom.ToString("0.00", CultureInfo.InvariantCulture));

            // диаметр — меньшее из 0,113 H и (боковое поле − 12 пикселей); центр — середина
            // бокового поля по горизонтали и центр полосы по вертикали
            var margin = 0.113 * layout.Height;
            var expectedDiameter = Math.Min(0.113 * layout.Height, margin - 12.0);
            Assert.True(Math.Abs(rect.Width - expectedDiameter) <= Px,
                "диаметр кольца " + rect.Width.ToString("0.00", CultureInfo.InvariantCulture)
                + ", ожидалось " + expectedDiameter.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(Math.Abs((rect.Left + rect.Right) / 2.0 - (layout.Width - margin / 2.0)) <= Px,
                "центр кольца не в середине бокового поля справа");
            var bandCenterY = (StripMath.BandTopFrac + StripMath.BandHeightFrac / 2.0) * layout.Height;
            Assert.True(Math.Abs((rect.Top + rect.Bottom) / 2.0 - bandCenterY) <= Px,
                "центр кольца не в центре полосы по вертикали");
        }

        // ------------------------------------------------------------------
        // 7. Нижняя полоса HUD: повторные SetPauseMenu(false) не возвращают полосу,
        //    скрытую методом видимости (правка первого контура T110y1b, пункт 6:
        //    после F4 полоса снова становилась видимой).
        // ------------------------------------------------------------------

        [Fact]
        public void PauseMenu_RepeatedClose_DoesNotShowHiddenBottom()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var game = new GameChrome();
                    game.UpdateBottomVisibility(false); // как после F4: отладка прячет полосу
                    Assert.Equal(Visibility.Collapsed, game.Bottom.Visibility);
                    game.SetPauseMenu(false);
                    game.SetPauseMenu(false);
                    game.SetPauseMenu(false);
                    Assert.Equal(Visibility.Collapsed, game.Bottom.Visibility);

                    // в игровом оформлении полоса видна, меню паузы прячет её, закрытие возвращает
                    game.UpdateBottomVisibility(true);
                    Assert.Equal(Visibility.Visible, game.Bottom.Visibility);
                    game.SetPauseMenu(true);
                    Assert.Equal(Visibility.Collapsed, game.Bottom.Visibility);
                    game.SetPauseMenu(false);
                    Assert.Equal(Visibility.Visible, game.Bottom.Visibility);

                    // строка подсказки меню паузы получает текст из словаря (S148, T110y1b):
                    // как подсказка полосы, но без «и назад» — на паузе покачивание продолжает танец
                    Assert.Equal("Рука: наведите на кнопку · Кивок: да · Покачивание: нет", GestureHints.GestureHintPause);
                    // главное меню — та же строка словаря без «и назад» (правка T110y2f, trial-labels.md)
                    Assert.Equal("Рука: наведите на кнопку · Кивок: да · Покачивание: нет", GestureHints.GestureHintMenu);
                    var chrome = new PreGameChrome();
                    Assert.Equal(GestureHints.GestureHintPause, chrome.MenuHintText);
                    result = ("pause-bottom", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "нижняя полоса без окна не проверена: " + string.Join("; ", failures));
            Assert.True(result != null, "нижняя полоса не проверена");
        }

        // T110y2: карточка записи, «Ракурс», «Ракурсы эталона», «Кто играет»,
        // «Профиль», «Изменить», «Цвет», «Удалить», экран положений на паузе.
        // ------------------------------------------------------------------

        /// <summary>Карточка записи (S145, T110y2): полоса из шести «0,5×», «1×», «1,5×», «2×»,
        /// «Ракурс ›», «Старт»; слоты StripMath.Slots(6, W, H, false), кнопка не уже 195 (0,25 H);
        /// вне duo и с одним исполнением ряда нет, целей восемь с шапкой.</summary>
        [Fact]
        public void RecordScreen_SixBandButtons_NoRow()
        {
            var layout = BuildScreen(RootWidth, chrome => RecordCardInto(chrome, duo: false, multipleTakes: false));

            Assert.True(layout.Chrome.IsBandFrame, "карточка записи в новой рамке");
            Assert.Equal(6, layout.BandBounds.Count);
            var slots = StripMath.Slots(6, layout.Width, layout.Height, false);
            for (var i = 0; i < layout.BandBounds.Count; i++)
            {
                Assert.True(Math.Abs(layout.BandBounds[i].X - slots[i].X) <= Px,
                    "кнопка " + i + " карточки: X не из StripMath.Slots(6)");
                Assert.True(Math.Abs(layout.BandBounds[i].Width - slots[i].Width) <= Px,
                    "кнопка " + i + " карточки: ширина " + layout.BandBounds[i].Width.ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(layout.BandBounds[i].Width >= 0.25 * layout.Height - Px,
                    "кнопка карточки уже 195 (0,25 H): " + layout.BandBounds[i].Width.ToString("0.00", CultureInfo.InvariantCulture));
            }

            Assert.Empty(layout.RowBounds); // вне duo и с одним исполнением ряда нет (S145)
            Assert.True(layout.StripFits, "полоса карточки записи не проходит Fits по BuildStrip");
            Assert.Equal(9, layout.AllBounds.Count); // две плашки шапки и шесть кнопок полосы
        }

        /// <summary>Ряд целей над карточкой записи в парном запуске с несколькими исполнениями
        /// (S145, T110y2; правка T110y2f): «Один» и «Вдвоём» в слотах 1-2, «‹» в слоте 3 и «›»
        /// в слоте 5 вокруг подписи-не-цели «Исполнение N из M»; кнопки ряда высотой 0,164 H
        /// с верхом 0,338 H (верх зоны жеста 0,25 H — 0,295 H по «Считалке»); карточка записи
        /// ниже ряда, зазор не меньше 0,016 H.</summary>
        [Fact]
        public void RecordScreen_DuoRow_ByStripMathRow()
        {
            var layout = BuildScreen(RootWidth, chrome => RecordCardInto(chrome, duo: true, multipleTakes: true));

            Assert.Equal(4, layout.RowBounds.Count); // «Один», «Вдвоём», «‹», «›»; подпись не цель
            Assert.Equal(new[] { "Один", "Вдвоём", "‹", "›" }, layout.RowNames);
            var slots = StripMath.Row(5, layout.Width, layout.Height, false);
            // duo с несколькими исполнениями (S145, T110y2): «Один» и «Вдвоём» в слотах 1-2,
            // «‹» в слоте 3, подпись-не-цель в слоте 4, «›» в слоте 5
            var expectedSlots = new[] { 0, 1, 2, 4 };
            var buttonHeight = StripMath.BandHeightFrac * layout.Height;
            var rowTop = 0.338 * layout.Height; // правка T110y2f: верх зоны 0,295 H, кнопка ниже на (0,25−0,164)/2
            for (var i = 0; i < layout.RowBounds.Count; i++)
            {
                var bound = layout.RowBounds[i];
                var slot = slots[expectedSlots[i]];
                Assert.True(Math.Abs(bound.X - slot.X) <= Px,
                    "кнопка ряда " + i + ": X " + bound.X.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидался слот " + slot.X.ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(bound.Width - slot.Width) <= Px,
                    "кнопка ряда " + i + ": ширина не из StripMath.Row(5)");
                Assert.True(Math.Abs(bound.Height - buttonHeight) <= Px,
                    "кнопка ряда " + i + ": высота не 0,164 H");
                Assert.True(Math.Abs(bound.Y - rowTop) <= Px,
                    "кнопка ряда " + i + ": верх " + bound.Y.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидался 0,338 H");
            }

            // карточка записи ниже ряда (S145, правка T110y2f): верх не выше 0,518 H,
            // зазор от ряда (низ 0,502 H) не меньше 0,016 H
            Assert.True(layout.CardRect != Rect.Empty, "карточка записи не найдена в поле содержания");
            Assert.True(layout.CardRect.Top >= 0.518 * layout.Height - Px,
                "карточка записи выше 0,518 H: верх " + layout.CardRect.Top.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(layout.CardRect.Top >= rowTop + buttonHeight + 0.016 * layout.Height - Px,
                "карточка записи наезжает на ряд целей");
            Assert.True(layout.RowFits, "ряд карточки записи не проходит Fits по BuildStrip");
            Assert.True(layout.StripFits, "полоса карточки записи не проходит Fits по BuildStrip");
        }

        /// <summary>«Кто играет» с листанием (S147, T110y2): страницы по пять, поля 88,14 и
        /// кнопка 209,4, индикатор листания показан; «Новый профиль» на последней странице.</summary>
        [Fact]
        public void ProfilesScreen_PagedBand_ByStripMath()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                PagedProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profiles);
            });

            Assert.True(layout.Chrome.IsBandFrame, "«Кто играет» в новой рамке");
            Assert.Equal(5, layout.BandBounds.Count);
            var slots = StripMath.Slots(5, layout.Width, layout.Height, true);
            Assert.True(Math.Abs(layout.BandBounds[0].X - 0.113 * layout.Height) <= Px,
                "поле листаемой полосы " + layout.BandBounds[0].X.ToString("0.00", CultureInfo.InvariantCulture)
                + ", ожидалось 88,14");
            Assert.True(Math.Abs(layout.BandBounds[0].Width - 209.4) <= Px,
                "кнопка «Кто играет» шириной " + layout.BandBounds[0].Width.ToString("0.00", CultureInfo.InvariantCulture)
                + ", ожидалось 209,4");
            for (var i = 0; i < layout.BandBounds.Count; i++)
            {
                Assert.True(Math.Abs(layout.BandBounds[i].X - slots[i].X) <= Px,
                    "кнопка " + i + " «Кто играет»: X не из StripMath.Slots(5, paged)");
            }

            Assert.True(layout.StripFits, "полоса «Кто играет» не проходит Fits по BuildStrip");
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания не показан");
            // «Новый профиль» на последней (третьей) странице
            var last = BuildScreen(RootWidth, chrome =>
            {
                PagedProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profiles);
                chrome.TurnPage(2);
            });
            // десять профилей и «Новый профиль» последней — страницы 5, 5 и «Новый профиль»
            Assert.Single(last.BandBounds);
            Assert.True(last.Names.Contains("Новый профиль"),
                "«Новый профиль» не найден на последней странице: " + string.Join(", ", last.Names));
        }

        /// <summary>«Ракурсы эталона» (S146, T110y2): полоса из трёх «Один ракурс», «Два ракурса»,
        /// «Второй ›» — кнопки 390 по центру (слот шире 0,50 H приравнивается, ряд центрируется).</summary>
        [Fact]
        public void ViewsScreen_ThreeBandButtons_Centered390()
        {
            var layout = BuildScreen(RootWidth, chrome => ViewsScreenInto(chrome, viewCount: 2));

            Assert.True(layout.Chrome.IsBandFrame, "«Ракурсы эталона» в новой рамке");
            Assert.Equal(3, layout.BandBounds.Count);
            foreach (var bound in layout.BandBounds)
            {
                Assert.True(Math.Abs(bound.Width - 390.0) <= Px,
                    "кнопка «Ракурсов эталона» шириной " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось 390");
            }

            // ряд по центру: левый отступ равен правому
            var leftMargin = layout.BandBounds[0].X;
            var rightMargin = layout.Width - (layout.BandBounds[2].X + layout.BandBounds[2].Width);
            Assert.True(Math.Abs(leftMargin - rightMargin) <= Px,
                "полоса из трёх не по центру: слева " + leftMargin.ToString("0.00", CultureInfo.InvariantCulture)
                + ", справа " + rightMargin.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(layout.StripFits, "полоса «Ракурсов эталона» не проходит Fits по BuildStrip");
        }

        /// <summary>«Удалить» (S147, T110y2): полоса из двух «Удалить», «Отмена» — кнопки 390
        /// по центру; текст подтверждения в поле содержания, целей четыре с шапкой.</summary>
        [Fact]
        public void ProfileDeleteScreen_TwoBandButtons_Centered390()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profile);
                chrome.OpenProfileDelete();
            });

            Assert.True(layout.Chrome.IsBandFrame, "«Удалить» в новой рамке");
            Assert.Equal(2, layout.BandBounds.Count);
            foreach (var bound in layout.BandBounds)
            {
                Assert.True(Math.Abs(bound.Width - 390.0) <= Px,
                    "кнопка «Удалить» шириной " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось 390");
            }

            var leftMargin = layout.BandBounds[0].X;
            var rightMargin = layout.Width - (layout.BandBounds[1].X + layout.BandBounds[1].Width);
            Assert.True(Math.Abs(leftMargin - rightMargin) <= Px,
                "полоса из двух не по центру: слева " + leftMargin.ToString("0.00", CultureInfo.InvariantCulture)
                + ", справа " + rightMargin.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.Equal(5, layout.AllBounds.Count); // две плашки шапки и две кнопки
            Assert.True(layout.StripFits, "полоса «Удалить» не проходит Fits по BuildStrip");
        }

        /// <summary>«Ракурс» (S146, T110y2) на узкой площади 1287 на 780: страница 1 — пять
        /// положений, Fits истинно, кнопки не уже 0,25 H; страниц две.</summary>
        [Fact]
        public void CameraScreen_Page1_NarrowArea_Fits()
        {
            var layout = BuildScreen(NarrowRootWidth, chrome =>
            {
                CameraScreenInto(chrome, AllNinePositions());
            });

            Assert.True(layout.Chrome.IsBandFrame, "«Ракурс» в новой рамке");
            Assert.Equal(5, layout.BandBounds.Count);
            Assert.Equal(9, layout.Chrome.CameraButtonCount); // девять положений доступно, страниц две
            Assert.True(layout.StripFits, "полоса «Ракурса» на площади 1,65 к 1 не проходит Fits");
            var minSide = GestureTargetsMath.MinZoneFrac * layout.Height;
            foreach (var bound in layout.BandBounds)
            {
                Assert.True(bound.Width >= minSide - Px,
                    "кнопка положения уже 0,25 H: " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture));
            }
        }

        /// <summary>Экран положений на паузе (S148, T110y2, GameChrome без окна): страница 1 —
        /// пять кнопок полосы, листание у края (TurnPauseCameraPage) ведёт на страницу 2 —
        /// четыре положения и «Ракурсы ›»; «Ракурсы эталона» — две-три кнопки; кнопки обоих
        /// экранов строятся тем же CameraRowsBuilder, что до игры.</summary>
        [Fact]
        public void PauseCameraScreen_BandPages_ByStripMath()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var game = new GameChrome();
                    game.SetWindowSize(RootWidth, RootHeight);
                    game.SetPauseCameraScreens(new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, 1, 1, 3);
                    game.OpenPauseCamera();
                    var host = new Grid { Width = RootWidth, Height = RootHeight };
                    host.Children.Add(game.Overlay);
                    host.Measure(new Size(RootWidth, RootHeight));
                    host.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                    host.UpdateLayout();
                    Assert.Equal(2, game.PauseCameraPagesCount());
                    var buttons = DescendantButtons(game.PauseCameraRoot)
                        .Where(b => b.Visibility == Visibility.Visible && b.IsEnabled).ToList();
                    Assert.Equal(5, buttons.Count);
                    var slots = StripMath.Slots(5, RootWidth, RootHeight, true);
                    for (var i = 0; i < buttons.Count; i++)
                    {
                        var rect = buttons[i].TransformToAncestor(host)
                            .TransformBounds(new Rect(buttons[i].RenderSize));
                        Assert.True(Math.Abs(rect.X - slots[i].X) <= Px,
                            "кнопка положений паузы " + i + ": X не из StripMath.Slots(5, paged)");
                        Assert.True(Math.Abs(rect.Y - StripMath.BandTopFrac * RootHeight) <= Px,
                            "кнопка положений паузы " + i + ": верх " + rect.Y.ToString("0.00", CultureInfo.InvariantCulture)
                            + ", ожидался 0,774 H");
                    }

                    // страница 2: четыре положения и «Ракурсы ›»
                    game.TurnPauseCameraPage(1);
                    host.UpdateLayout();
                    buttons = DescendantButtons(game.PauseCameraRoot)
                        .Where(b => b.Visibility == Visibility.Visible && b.IsEnabled).ToList();
                    Assert.Equal(5, buttons.Count);
                    Assert.True(buttons.Any(b => b.Content is TextBlock t && t.Text == "Ракурсы ›"),
                        "«Ракурсы ›» не найдена на странице 2 экрана положений паузы");

                    // «Ракурсы эталона» на паузе: две кнопки при одном ракурсе, та же полоса;
                    // открыть действием таблицы (OpenViews) — угловая кнопка объявляет
                    // Press PauseViewsScreen (T111f5d2p), читается как в PointerInput
                    var corner = buttons.FirstOrDefault(b => b.Content is TextBlock t && t.Text == "Ракурсы ›");
                    Assert.True(corner != null, "«Ракурсы ›» не найдена для открытия «Ракурсов эталона»");
                    Assert.Equal(CommandKind.Press, FlowDecl.GetKind(corner));
                    Assert.Equal(Targets.PauseViewsScreen, FlowDecl.GetTarget(corner));
                    game.OpenPauseViews();
                    host.UpdateLayout();
                    var viewsButtons = DescendantButtons(game.PauseViewsRoot)
                        .Where(b => b.Visibility == Visibility.Visible && b.IsEnabled).ToList();
                    Assert.Equal(2, viewsButtons.Count);
                    var viewSlots = StripMath.Slots(2, RootWidth, RootHeight, false);
                    Assert.True(Math.Abs(viewsButtons[0].ActualWidth - viewSlots[0].Width) <= Px,
                        "кнопка «Ракурсов эталона» паузы шириной " + viewsButtons[0].ActualWidth.ToString("0.00", CultureInfo.InvariantCulture));
                    result = ("pause-camera", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "экран положений паузы без окна не строится: " + string.Join("; ", failures));
            Assert.True(result != null, "экран положений паузы не проверен");
        }

        // ------------------------------------------------------------------
        // Построение и измерение
        // ------------------------------------------------------------------

        private static BandLayout BuildScreen(double width, Action<PreGameChrome> feed)
        {
            BandLayout? result = null;
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var (areaWidth, areaHeight, top) = PlayArea.Layout(width, RootHeight);
                var window = new Grid { Width = width, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top;
                area.Margin = new Thickness(0, top, 0, 0);
                feed(chrome);
                Arrange(window, width, RootHeight);
                Arrange(window, width, RootHeight);
                result = MeasureTargets(chrome, area, areaWidth, areaHeight);
            });
            return result!;
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        /// <summary>Цели и зоны: сбор по правилу окна CollectGestureTargets (видимость по
        /// Visibility вдоль предков — без окна IsVisible может быть ложью), зоны полосы по
        /// BuildStrip, прочих целей по Build; группы не расталкиваются, как в слое жестов.</summary>
        private static BandLayout MeasureTargets(PreGameChrome chrome, Grid area, double width, double height)
        {
            var layout = new BandLayout { Chrome = chrome, Width = width, Height = height };
            var band = new List<FrameworkElement>();
            var row = new List<FrameworkElement>();
            var other = new List<FrameworkElement>();
            foreach (var element in Descendants(chrome.GestureRoot!))
            {
                if (element is Button button && VisibleToRoot(button, area) && button.IsEnabled
                    && (button.Tag as string) != "no-gesture")
                {
                    var rect = button.TransformToAncestor(area).TransformBounds(new Rect(button.RenderSize));
                    if (rect.Width <= 0 || rect.Height <= 0)
                    {
                        continue;
                    }

                    layout.AllBounds.Add(new Zone(rect.Left, rect.Top, rect.Width, rect.Height));
                    layout.Names.Add(button.Content as TextBlock is TextBlock label ? label.Text : button.GetType().Name);
                    if ((button.Tag as string) == "band-target")
                    {
                        var bound = new Zone(rect.Left, rect.Top, rect.Width, rect.Height);
                        if (rect.Top < 0.7 * height)
                        {
                            layout.RowBounds.Add(bound); // ряд содержания над карточкой записи (T110y2)
                            layout.RowNames.Add(layout.Names[layout.Names.Count - 1]);
                            row.Add(button);
                        }
                        else
                        {
                            layout.BandBounds.Add(bound); // полоса снизу (T110y1)
                            band.Add(button);
                        }
                    }
                    else
                    {
                        other.Add(button);
                    }
                }
            }

            var bandZones = GestureTargetsMath.BuildStrip(
                band.Select(b => ZoneOf(b, area)).ToList(), width, height);
            var rowZones = GestureTargetsMath.BuildStrip(
                row.Select(b => ZoneOf(b, area)).ToList(), width, height);
            var otherZones = GestureTargetsMath.Build(
                other.Select(b => ZoneOf(b, area)).ToList(), width, height);
            layout.StripZones = bandZones.ToList();
            layout.StripFits = GestureTargetsMath.Fits(layout.StripZones, height);
            layout.RowFits = GestureTargetsMath.Fits(rowZones, height);
            foreach (var plate in chrome.HeaderPlates())
            {
                layout.HeaderPlateRects.Add(plate.TransformToAncestor(area)
                    .TransformBounds(new Rect(plate.RenderSize)));
            }

            layout.ContentRect = chrome.ContentPanel.TransformToAncestor(area)
                .TransformBounds(new Rect(chrome.ContentPanel.RenderSize));
            var card = chrome.ContentPanel.Children.OfType<Border>().FirstOrDefault();
            if (card != null)
            {
                layout.CardRect = card.TransformToAncestor(area)
                    .TransformBounds(new Rect(card.RenderSize));
            }

            foreach (var ring in new[] { chrome.PageRingForwardElement, chrome.PageRingBackwardElement })
            {
                if (ring.Visibility == Visibility.Visible)
                {
                    layout.RingRects.Add(ring.TransformToAncestor(area)
                        .TransformBounds(new Rect(ring.RenderSize)));
                }
            }


            return layout;
        }

        private static Zone ZoneOf(FrameworkElement element, Grid area)
        {
            var rect = element.TransformToAncestor(area).TransformBounds(new Rect(element.RenderSize));
            return new Zone(rect.Left, rect.Top, rect.Width, rect.Height);
        }

        private static IEnumerable<FrameworkElement> Descendants(DependencyObject node)
        {
            var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(node, i);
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

        private static IEnumerable<Button> DescendantButtons(DependencyObject node)
        {
            foreach (var element in Descendants(node))
            {
                if (element is Button button)
                {
                    yield return button;
                }
            }
        }

        /// <summary>Видимость по цепочке предков до корня (замена IsVisible без показанного окна).</summary>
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

                node = System.Windows.Media.VisualTreeHelper.GetParent(node);
            }

            return false;
        }

        /// <summary>Карточка записи в состояниях (S145): как в LayoutFitsTests.RecordCardInto —
        /// несколько исполнений LO advanced m0 (три) или одно исполнение (полный танец).</summary>
        private static void RecordCardInto(PreGameChrome chrome, bool duo, bool multipleTakes)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(System.IO.Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), "dancelab-tests-no-data"));
            chrome.SetRecords(catalog, "LO");
            RecordEntry current;
            List<RecordEntry> takes;
            if (multipleTakes)
            {
                var entry = catalog.First(e => e.Seq == "gLO_sFM_cAll_d13_mLO0_ch01");
                takes = CatalogTakes(catalog, entry);
                current = takes.Count > 2 ? takes[1] : entry;
            }
            else
            {
                current = catalog.FirstOrDefault(e => e.Full && e.GenreCode == "LO") ?? catalog.First(e => e.Full);
                takes = CatalogTakes(catalog, current);
            }

            chrome.SetRecord(current);
            chrome.SetTakes(takes, current);
            chrome.SetDuoHeader(duo, duo ? "Аня и Михаил" : string.Empty);
            chrome.SetPlayersSwitch(duo, duo ? 2 : 1);
            chrome.Show(PreGameScreen.Record);
            chrome.SetSpeed(1.0);
            chrome.SetCameraPositions(AllNinePositions());
            chrome.SetViewCamera("c01", 9, true);
        }

        /// <summary>Экран «Ракурс» (S146): путь окна — карточка, «Ракурс ›»; список положений
        /// окно передаёт SetCameraPositions (CardViewCameras).</summary>
        private static void CameraScreenInto(PreGameChrome chrome, List<int> positions)
        {
            RecordCardInto(chrome, duo: false, multipleTakes: false);
            chrome.SetCameraPositions(positions);
            chrome.SetViewCamera("c01", Math.Max(positions.Count, 1), true);
            chrome.Show(PreGameScreen.Camera);
        }

        /// <summary>Экран «Ракурсы эталона» (S146): путь окна — карточка, «Ракурс ›»,
        /// «Ракурсы ›»; состояние числа ракурсов — SetViewsState.</summary>
        private static void ViewsScreenInto(PreGameChrome chrome, int viewCount)
        {
            RecordCardInto(chrome, duo: false, multipleTakes: false);
            chrome.SetViewsState(viewCount, "c03");
            chrome.Show(PreGameScreen.Views);
        }

        /// <summary>Девять положений ракурса 1-9 (без видео, S146).</summary>
        private static List<int> AllNinePositions()
        {
            var list = new List<int>();
            for (var i = 1; i <= 9; i++)
            {
                list.Add(i);
            }

            return list;
        }

        /// <summary>Хранилище из десяти профилей (S147): страницы с листанием, как в LayoutFitsTests.</summary>
        private static void PagedProfilesInto(PreGameChrome chrome)
        {
            var names = new[] { "Аня", "Борис", "Вера", "Глеб", "Даша", "Егор", "Женя", "Игорь", "Лена", "Миша" };
            var profiles = new List<UserProfile>();
            foreach (var name in names)
            {
                profiles.Add(UserProfile.Create(name, "#FFC24A",
                    new DateTime(2026, 12, 15, 10, 40, 0, DateTimeKind.Utc)));
            }

            chrome.SetProfiles(new ProfileStoreState(profiles, profiles[0].Id));
        }

        /// <summary>Исполнения связки (дубль окна): тот же стиль, класс и номер.</summary>
        private static List<RecordEntry> CatalogTakes(List<RecordEntry> catalog, RecordEntry entry)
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

        /// <summary>Каталог игры и «Стиль» (S143): страница 1, как в LayoutFitsTests.</summary>
        private static void GameCatalogInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(System.IO.Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), "dancelab-tests-no-data"));
            chrome.SetRecords(catalog, "LO");
            chrome.Show(PreGameScreen.Styles);
        }

        /// <summary>Главное меню с демо-профилями (как в тесте полосы меню).</summary>
        private static void MenuInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            chrome.Show(PreGameScreen.Menu);
        }

        /// <summary>Демо-профили (как в LayoutFitsTests): «Демо» есть, текущего нет.</summary>
        private static void DemoProfilesInto(PreGameChrome chrome)
        {
            chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: false));
        }
    }
}
