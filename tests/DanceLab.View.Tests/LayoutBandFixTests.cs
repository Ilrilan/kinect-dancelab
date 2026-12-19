using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные проверки правки первого контура T110y2f (specs/player/trial-layout-gesture.md,
    /// S149): один индикатор листания PageIndicator на все экраны (кольцо целиком внутри окна
    /// по правилу T110y1b и на экранах паузы, показ без поднятой руки), угловая кнопка
    /// PauseCameraCornerButton по надписи текущей страницы и повторный вход на «Изменить»
    /// без исключения «уже является логическим дочерним». Экраны строятся в корне 1320 на 780
    /// в потоке STA без окна (StaRunner), как в LayoutBandTests.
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

                    // «Ракурсы эталона» через угловую кнопку страницы 2: индикатор скрыт
                    game.TurnPauseCameraPage(1);
                    host.UpdateLayout();
                    var corner = DescendantButtons(game.PauseCameraRoot)
                        .First(b => b.Content is TextBlock text && text.Text == "Ракурсы ›");
                    corner.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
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
