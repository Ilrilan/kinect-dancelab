using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные проверки правки первого контура T110y2f (specs/player/trial-layout-gesture.md,
    /// S149): один индикатор листания PageIndicator на все экраны (кольцо целиком внутри окна
    /// по правилу T110y1b и на экранах паузы, показ без поднятой руки), угловая кнопка
    /// PauseCameraCornerButton по надписи текущей страницы и повторный вход на «Изменить»
    /// без исключения «уже является логическим дочерним». Экраны строятся в корне 1320 на 780
    /// в потоке STA без окна (StaRunner), как в LayoutBandTests. С T110y3d здесь и возврат
    /// рамки экранов до игры после смены размера площади у свёрнутого корня.
    /// </summary>
    public class LayoutBandFixTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Допуск сравнений: 1 пиксель (бриф T110y1).</summary>
        private const double Px = 1.0;

        /// <summary>Отступ кольца индикатора листания от края окна, пикселей (T110y1b).</summary>
        private const double RingEdge = 6.0;

        /// <summary>Индикатор листания экрана положений паузы (S149, правка T110y2f): на
        /// странице 1 кольцо «›» целиком внутри игровой площади с отступом не меньше 6 пикселей,
        /// диаметр min(0,113 H; поле − 12) = 76,14, центр — середина бокового поля справа и
        /// центр полосы по вертикали; стрелка 0,06 H = 46,8. Показ ставит построение полосы —
        /// без SetPausePageIndicator из теста; на «Ракурсах эталона» индикатор скрыт.</summary>
        [Fact]
        public void PauseCameraScreen_Page1_IndicatorRing_InsideArea()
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
                    game.OpenPauseCamera(); // показ индикатора — от построения полосы (S149)
                    var host = new Grid { Width = RootWidth, Height = RootHeight };
                    host.Children.Add(game.Overlay);
                    host.Measure(new Size(RootWidth, RootHeight));
                    host.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                    host.UpdateLayout();

                    Assert.True(game.PausePageIndicatorVisible,
                        "индикатор листания не показан на странице 1 сразу после открытия экрана");
                    var ring = game.PausePageRingForwardElement;
                    Assert.Equal(Visibility.Visible, ring.Visibility);
                    var rect = ring.TransformToAncestor(host).TransformBounds(new Rect(ring.RenderSize));
                    Assert.True(rect.Left >= RingEdge - Px,
                        "кольцо ближе 6 пикселей к левому краю: " + rect.Left.ToString("0.00", CultureInfo.InvariantCulture));
                    Assert.True(rect.Top >= RingEdge - Px,
                        "кольцо ближе 6 пикселей к верхнему краю: " + rect.Top.ToString("0.00", CultureInfo.InvariantCulture));
                    Assert.True(rect.Right <= RootWidth - RingEdge + Px,
                        "кольцо ближе 6 пикселей к правому краю: правый край " + rect.Right.ToString("0.00", CultureInfo.InvariantCulture));
                    Assert.True(rect.Bottom <= RootHeight - RingEdge + Px,
                        "кольцо ближе 6 пикселей к нижнему краю: " + rect.Bottom.ToString("0.00", CultureInfo.InvariantCulture));

                    // диаметр — меньшее из 0,113 H (88,14) и (поле − 12) = 76,14; центр — середина
                    // бокового поля справа и центр полосы (0,05 заголовка + 0,008 зазор + полполосы)
                    var margin = 0.113 * RootHeight;
                    var expectedDiameter = Math.Min(0.113 * RootHeight, margin - 12.0);
                    Assert.True(Math.Abs(rect.Width - expectedDiameter) <= Px,
                        "диаметр кольца " + rect.Width.ToString("0.00", CultureInfo.InvariantCulture)
                        + ", ожидалось " + expectedDiameter.ToString("0.00", CultureInfo.InvariantCulture));
                    Assert.True(Math.Abs((rect.Left + rect.Right) / 2.0 - (RootWidth - margin / 2.0)) <= Px,
                        "центр кольца не в середине бокового поля справа");
                    // центр полосы внутри подложки экрана (0,05 заголовка + 0,008 зазор +
                    // полполосы) плюс верх подложки в окне — без окна выравнивание видит холст
                    var canvas = (Canvas)ring.Parent;
                    var canvasRect = canvas.TransformToAncestor(host).TransformBounds(new Rect(canvas.RenderSize));
                    var centerY = canvasRect.Top + (0.05 + 0.008 + StripMath.BandHeightFrac / 2.0) * RootHeight;
                    Assert.True(Math.Abs((rect.Top + rect.Bottom) / 2.0 - centerY) <= Px,
                        "центр кольца не в центре полосы по вертикали");

                    // стрелка «›» шрифтом 0,06 H = 46,8 (правка T110y1b)
                    var arrow = (TextBlock)game.PausePageArrowForwardElement;
                    Assert.Equal(Visibility.Visible, arrow.Visibility);
                    Assert.True(Math.Abs(arrow.FontSize - 0.06 * RootHeight) <= Px,
                        "шрифт стрелки " + arrow.FontSize.ToString("0.00", CultureInfo.InvariantCulture)
                        + ", ожидался " + (0.06 * RootHeight).ToString("0.00", CultureInfo.InvariantCulture));

                    // «Ракурсы эталона» через угловую кнопку страницы 2: индикатор скрыт.
                    // Кнопка объявляет Press PauseViewsScreen (T111f5d2p), экран открывает
                    // действие таблицы (OpenViews) — зовём его же, как проводку окна
                    game.TurnPauseCameraPage(1);
                    host.UpdateLayout();
                    var corner = DescendantButtons(game.PauseCameraRoot)
                        .First(b => b.Content is TextBlock text && text.Text == "Ракурсы ›");
                    Assert.Equal(CommandKind.Press, FlowDecl.GetKind(corner));
                    Assert.Equal(Targets.PauseViewsScreen, FlowDecl.GetTarget(corner));
                    game.OpenPauseViews();
                    host.UpdateLayout();
                    Assert.False(game.PausePageIndicatorVisible,
                        "индикатор листания показан на «Ракурсах эталона»");
                    result = ("pause-indicator", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "индикатор паузы без окна не проверен: " + string.Join("; ", failures));
            Assert.True(result != null, "индикатор паузы не проверен");
        }

        /// <summary>Угловая кнопка экрана положений паузы (S146, правка T110y2f): на странице 1
        /// её нет (null), после листания на страницу 2 — кнопка «Ракурсы ›» самой страницы.</summary>
        [Fact]
        public void PauseCameraScreen_CornerButton_ByPage()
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

                    Assert.Null(game.PauseCameraCornerButton); // страница 1: пять положений без угла
                    game.TurnPauseCameraPage(1);
                    host.UpdateLayout();
                    var expected = DescendantButtons(game.PauseCameraRoot)
                        .First(b => b.Content is TextBlock text && text.Text == "Ракурсы ›");
                    Assert.Same(expected, game.PauseCameraCornerButton);
                    result = ("pause-corner", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "угловая кнопка паузы без окна не проверена: " + string.Join("; ", failures));
            Assert.True(result != null, "угловая кнопка паузы не проверена");
        }

        /// <summary>Повторный вход на «Изменить» (правка T110y2f): «Цвет» и возврат, уход на
        /// «Профиль» и снова «Изменить» — без исключения «уже является логическим дочерним»;
        /// поле имени каждый раз в поле содержания, введённый текст сохраняется.</summary>
        [Fact]
        public void ProfileEdit_Reentry_NameFieldStays()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var chrome = new PreGameChrome();
                    var window = new Grid { Width = RootWidth, Height = RootHeight };
                    var area = new Grid();
                    window.Children.Add(area);
                    area.Children.Add(chrome.Root);
                    chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: false));
                    chrome.Show(PreGameScreen.Profile); // «Профиль» без выбора показывает текущий
                    chrome.OpenProfileEdit();
                    Arrange(window, RootWidth, RootHeight);

                    var box = Descendants(chrome.ContentPanel).OfType<TextBox>().FirstOrDefault();
                    Assert.NotNull(box);
                    Assert.True(HasAncestor(box!, chrome.ContentPanel), "поле имени не в поле содержания");
                    var storedName = box!.Text; // имя профиля: после ухода-возврата поле заполнено им
                    box.Text = "Тест-имя";

                    // путь 1: «Цвет» (выбор возвращает на «Изменить») — второй BuildEditorContent
                    chrome.Show(PreGameScreen.ProfileColours);
                    chrome.Show(PreGameScreen.ProfileEdit);
                    Arrange(window, RootWidth, RootHeight);
                    var boxAfterColours = Descendants(chrome.ContentPanel).OfType<TextBox>().FirstOrDefault();
                    Assert.NotNull(boxAfterColours);
                    Assert.True(HasAncestor(boxAfterColours!, chrome.ContentPanel),
                        "после «Цвета» поле имени не в поле содержания");
                    Assert.Equal("Тест-имя", boxAfterColours!.Text); // правка не теряется в той же сессии

                    // путь 2: уход на «Профиль» и снова «Изменить» — вход заново читает сохранённое
                    // имя профиля (правка без «Сохранить» отбрасывается, как по «Отмене»)
                    chrome.Show(PreGameScreen.Profile);
                    chrome.OpenProfileEdit();
                    Arrange(window, RootWidth, RootHeight);
                    var boxAfterBack = Descendants(chrome.ContentPanel).OfType<TextBox>().FirstOrDefault();
                    Assert.NotNull(boxAfterBack);
                    Assert.True(HasAncestor(boxAfterBack!, chrome.ContentPanel),
                        "после возврата поле имени не в поле содержания");
                    Assert.Equal(storedName, boxAfterBack!.Text);
                    result = ("profile-edit-reentry", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "повторный «Изменить» без окна не проверен: " + string.Join("; ", failures));
            Assert.True(result != null, "повторный «Изменить» не проверен");
        }

        /// <summary>Карточка записи под рядом целей (S145, правка первого контура T110y3f):
        /// верх карточки 0,518 H в координатах окна — от 0,518 H до 0,525 H, низ не выходит за
        /// низ поля содержания (0,733 H). Сценарии брифа: ряд с «Один»/«Вдвоём» (три
        /// исполнения, парный режим) и ряд без них (два исполнения, вне парного режима).
        /// Проверка на двух размерах окна — 1320 на 780 и 1264 на 713 (снимки record-card):
        /// прежде отступ 0,364 H ставился при построении от запасной высоты 780, и на окне
        /// 1264 на 713 верх карточки вставал на 0,552 H — низ обрезался краем поля.</summary>
        [Fact]
        public void RecordCard_UnderContentRow_FitsField_AtWindowSizes()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    foreach (var scenario in new (string Label, bool Duo)[]
                    {
                        ("три исполнения, парный режим", true),
                        ("два исполнения, вне парного режима", false),
                    })
                    {
                        // каждый размер окна — свежий экран, как в NarrowScreens (LayoutFitsTests):
                        // построение идёт до первой разметки, точную геометрию ставит раскладка
                        foreach (var (width, height) in new (double, double)[]
                        {
                            (RootWidth, RootHeight), // окно по умолчанию 1320 на 780
                            (1264.0, 713.0), // окно снимков record-card
                        })
                        {
                            var chrome = new PreGameChrome();
                            var window = new Grid { Width = width, Height = height };
                            var area = new Grid();
                            window.Children.Add(area);
                            area.Children.Add(chrome.Root);
                            RecordCardInto(chrome, scenario.Duo, takeCount: scenario.Duo ? 3 : 2);
                            ArrangeAt(window, area, width, height);
                            var card = Descendants(chrome.ContentPanel)
                                .OfType<Border>()
                                .FirstOrDefault(border => border.Child is StackPanel); // карточка — единственная панель-плашка
                            Assert.True(card != null,
                                scenario.Label + " при " + width.ToString("0", CultureInfo.InvariantCulture)
                                + "x" + height.ToString("0", CultureInfo.InvariantCulture)
                                + ": карточка записи не найдена в поле содержания");
                            AssertCardInField(scenario.Label, card!, window, width, height);
                        }
                    }

                    result = ("record-card-under-row", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "карточка записи под рядом не проверена: " + string.Join("; ", failures));
            Assert.True(result != null, "карточка записи под рядом не проверена");
        }

        /// <summary>Возврат к экранам до игры после смены размера окна (T110y3d): главное меню
        /// размечается в площади 1320 на 780; корень сворачивается (игра), площадь уменьшается
        /// до 1100 на 660 — SizeChanged у свёрнутого корня не приходит, строки рамки остаются
        /// от прежней высоты; после показа корня («К трекам», ApplyStage) рамка пересчитывается
        /// от площади: низ корня равен высоте площади, шапка и кнопки полосы целиком внутри.</summary>
        [Fact]
        public void MainMenu_AfterShowInShrunkArea_FitsShrunkArea()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var chrome = new PreGameChrome();
                    DemoProfilesInto(chrome);
                    var window = new Grid();
                    var area = new Grid(); // площадь — родитель корня, как shell у окна
                    window.Children.Add(area);
                    area.Children.Add(chrome.Root);
                    chrome.Show(PreGameScreen.Menu);
                    ArrangeAt(window, area, RootWidth, RootHeight); // 1320 на 780

                    // свёрнутый корень (игра): площадь уменьшается, SizeChanged не приходит;
                    // очередь разметки вычищена целиком, как у окна после смены размера
                    chrome.Root.Visibility = Visibility.Collapsed;
                    ArrangeAt(window, area, 1100.0, 660.0);
                    area.UpdateLayout();

                    // показ корня («К трекам», ApplyStage): рамка пересчитывается от площади,
                    // потому что SizeChanged у корня после показа может не прийти (T110y3d);
                    // дальше — пассивный проход разметки, как у окна перед проверкой раскладки
                    chrome.Root.Visibility = Visibility.Visible;
                    chrome.RefreshBandFrame();
                    chrome.Root.UpdateLayout();

                    var rootRect = chrome.Root.TransformToAncestor(area)
                        .TransformBounds(new Rect(chrome.Root.RenderSize));
                    Assert.True(Math.Abs(rootRect.Bottom - 660.0) <= Px,
                        "низ корня " + rootRect.Bottom.ToString("0.0", CultureInfo.InvariantCulture)
                        + " не равен высоте площади 660: высота корня "
                        + chrome.Root.ActualHeight.ToString("0.0", CultureInfo.InvariantCulture));
                    var clipped = new List<string>();
                    foreach (var button in DescendantButtons(chrome.Root))
                    {
                        if (button.Visibility != Visibility.Visible)
                        {
                            continue;
                        }

                        var rect = button.TransformToAncestor(area)
                            .TransformBounds(new Rect(button.RenderSize));
                        if (rect.Bottom > 660.0 + Px || rect.Right > 1100.0 + Px
                            || rect.Top < -Px || rect.Left < -Px)
                        {
                            clipped.Add((button.Content is TextBlock text ? text.Text : button.Tag?.ToString() ?? "?")
                                + " " + rect.Left.ToString("0", CultureInfo.InvariantCulture)
                                + "," + rect.Top.ToString("0", CultureInfo.InvariantCulture) + " "
                                + rect.Width.ToString("0", CultureInfo.InvariantCulture)
                                + "x" + rect.Height.ToString("0", CultureInfo.InvariantCulture));
                        }
                    }

                    Assert.True(clipped.Count == 0,
                        "кнопки за пределами площади 1100 на 660 после показа корня: "
                        + string.Join("; ", clipped));
                    result = ("menu-after-shrink", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0,
                "меню после смены площади не проверено: " + string.Join("; ", failures));
            Assert.True(result != null, "меню после смены площади не проверено");
        }

        /// <summary>Видимое уменьшение площади на том же экране (T110y3d2): меню 1320 на 780,
        /// корень всё время виден, площадь уменьшается до 1100 на 660 — без смены экрана и без
        /// явного вызова RefreshBandFrame рамка следует за площадью: низ корня равен высоте
        /// площади (допуск 1 пиксель), шапка и кнопки полосы целиком внутри.</summary>
        [Fact]
        public void MainMenu_VisibleShrink_FollowsArea()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var chrome = new PreGameChrome();
                    DemoProfilesInto(chrome);
                    var window = new Grid();
                    var area = new Grid(); // площадь — родитель корня, как shell у окна
                    window.Children.Add(area);
                    area.Children.Add(chrome.Root);
                    chrome.Show(PreGameScreen.Menu);
                    ArrangeAt(window, area, RootWidth, RootHeight); // 1320 на 780

                    // уменьшение окна (F11, мышью) на том же экране: SizeChanged у корня не
                    // приходит, пока сумму абсолютных строк никто не пересчитает (T110y3d2)
                    ArrangeAt(window, area, 1100.0, 660.0);
                    area.UpdateLayout();
                    window.UpdateLayout();

                    var rootRect = chrome.Root.TransformToAncestor(area)
                        .TransformBounds(new Rect(chrome.Root.RenderSize));
                    Assert.True(Math.Abs(rootRect.Bottom - 660.0) <= Px,
                        "низ корня " + rootRect.Bottom.ToString("0.0", CultureInfo.InvariantCulture)
                        + " не равен высоте площади 660: высота корня "
                        + chrome.Root.ActualHeight.ToString("0.0", CultureInfo.InvariantCulture));
                    var clipped = new List<string>();
                    foreach (var button in DescendantButtons(chrome.Root))
                    {
                        if (button.Visibility != Visibility.Visible)
                        {
                            continue;
                        }

                        var rect = button.TransformToAncestor(area)
                            .TransformBounds(new Rect(button.RenderSize));
                        if (rect.Bottom > 660.0 + Px || rect.Right > 1100.0 + Px
                            || rect.Top < -Px || rect.Left < -Px)
                        {
                            clipped.Add((button.Content is TextBlock text ? text.Text : button.Tag?.ToString() ?? "?")
                                + " " + rect.Left.ToString("0", CultureInfo.InvariantCulture)
                                + "," + rect.Top.ToString("0", CultureInfo.InvariantCulture) + " "
                                + rect.Width.ToString("0", CultureInfo.InvariantCulture)
                                + "x" + rect.Height.ToString("0", CultureInfo.InvariantCulture));
                        }
                    }

                    Assert.True(clipped.Count == 0,
                        "кнопки за пределами площади 1100 на 660: " + string.Join("; ", clipped));
                    result = ("menu-visible-shrink", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0,
                "меню при видимом уменьшении не проверено: " + string.Join("; ", failures));
            Assert.True(result != null, "меню при видимом уменьшении не проверено");
        }

        /// <summary>Границы карточки против поля содержания (T110y3f): верх 0,518-0,525 H,
        /// низ не ниже 0,733 H.</summary>
        private static void AssertCardInField(string label, FrameworkElement card, Grid window, double width, double height)
        {
            var rect = card.TransformToAncestor(window).TransformBounds(new Rect(card.RenderSize));
            Assert.True(rect.Top >= (0.518 * height) - Px && rect.Top <= (0.525 * height) + Px,
                label + " при " + width.ToString("0", CultureInfo.InvariantCulture) + "x"
                + height.ToString("0", CultureInfo.InvariantCulture) + ": верх карточки "
                + rect.Top.ToString("0.0", CultureInfo.InvariantCulture) + ", ожидается "
                + (0.518 * height).ToString("0.0", CultureInfo.InvariantCulture) + ".."
                + (0.525 * height).ToString("0.0", CultureInfo.InvariantCulture));
            Assert.True(rect.Bottom <= (0.733 * height) + Px,
                label + " при " + width.ToString("0", CultureInfo.InvariantCulture) + "x"
                + height.ToString("0", CultureInfo.InvariantCulture) + ": низ карточки "
                + rect.Bottom.ToString("0.0", CultureInfo.InvariantCulture)
                + " выходит за низ поля содержания " + (0.733 * height).ToString("0.0", CultureInfo.InvariantCulture));
        }

        /// <summary>Карточка записи с рядом целей (S145, дубль пути окна из LayoutFitsTests):
        /// связка LO advanced m0, takeCount исполнений; duo — «Один»/«Вдвоём», как окно в
        /// парном режиме. Завершает SetSpeed, SetCameraPositions (без видео — все девять
        /// положений) и SetViewCamera.</summary>
        private static void RecordCardInto(PreGameChrome chrome, bool duo, int takeCount)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(
                System.IO.Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), "dancelab-tests-no-data"));
            chrome.SetRecords(catalog, "LO");
            var entry = catalog.First(e => e.Seq == "gLO_sFM_cAll_d13_mLO0_ch01");
            var takes = TakesOf(catalog, entry).Take(takeCount).ToList();
            chrome.SetRecord(takes[0]);
            chrome.SetTakes(takes, takes[0]);
            chrome.SetDuoHeader(duo, duo ? "Аня и Михаил" : string.Empty);
            chrome.SetPlayersSwitch(duo, duo ? 2 : 1);
            chrome.Show(PreGameScreen.Record);
            chrome.SetSpeed(1.0);
            chrome.SetCameraPositions(Enumerable.Range(1, 9).ToList()); // без видео: CardViewCameras даёт 1-9
            chrome.SetViewCamera("c01", 9, true);
        }

        /// <summary>Дубль TakesOf окна (MainWindow.cs): исполнения связки записи — тот же
        /// стиль, класс и номер; полный танец — единственное исполнение сам.</summary>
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

        /// <summary>Демо-хранилище профилей с текущим «Демо» (S147).</summary>
        private static void DemoProfilesInto(PreGameChrome chrome)
        {
            chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: true));
        }

        /// <summary>Разметка окна с площадью явных размеров (как в BuildScreen LayoutFitsTests
        /// и как у окна: PlayArea.Layout при окнах не уже 1,65 к 1 равна окну): смену размера
        /// ловит SizeChanged корня — UpdateGridMetrics переигрывает геометрию рамки.</summary>
        private static void ArrangeAt(Grid window, Grid area, double width, double height)
        {
            var (areaWidth, areaHeight, top) = PlayArea.Layout(width, height);
            window.Width = width;
            window.Height = height;
            area.Width = areaWidth;
            area.Height = areaHeight;
            area.VerticalAlignment = VerticalAlignment.Top;
            area.Margin = new Thickness(0, top, 0, 0);
            window.Measure(new Size(width, height));
            window.Arrange(new Rect(0, 0, width, height));
            window.UpdateLayout();
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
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

        /// <summary>Предок element по цепочке визуальных родителей (замена IsVisible без окна).</summary>
        private static bool HasAncestor(DependencyObject element, DependencyObject ancestor)
        {
            var node = element;
            while (node != null)
            {
                if (ReferenceEquals(node, ancestor))
                {
                    return true;
                }

                node = System.Windows.Media.VisualTreeHelper.GetParent(node);
            }

            return false;
        }
    }
}
