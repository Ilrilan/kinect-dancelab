// T155 + T110ah2b (specs/player/trial-gesture-menu-confirmation.md, разделы Contract
// «Кнопка «Нет»» и «суффикс источника в строке activate»): без окна — для каждого экрана
// до игры видимость кнопки «Нет» совпадает с PlayerFlow.ScreenHasCancel (клетка Cancel
// в строке экрана или в строках его шагов, принцип «видимость — из таблицы, без второго
// списка»), суффикс источника в строке
// activate — по LastConfirmSource; с окном — на «Стилях» кнопка «Нет» видна и её нажатие
// ведёт в меню (команда Cancel через PointerInput и таблицу), в главном меню кнопки нет.
// Окно в тестовом хосте без Show — как в MainWindowFlowWiringTests, та же безпараллельная
// коллекция (WPF-стили и thread affinity).

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Видимость кнопки «Нет» и суффикс источника нажатия — без окна.</summary>
    public class NoButtonTableTests
    {
        /// <summary>(а) Для каждого экрана до игры видимость «Нет» совпадает с новым правилом
        /// T111f4b3: клетка (Cancel, null) в строке экрана или в строках его шагов
        /// (PlayerFlow.ScreenHasCancel) — единственный источник списка экранов с «нет»
        /// (S155, T155). Для экранов, у которых ни одна строка шага не несёт клетку Cancel,
        /// дополнительно старое правило: видимость равна наличию строки (Cancel, null)
        /// в строке экрана.</summary>
        [Fact]
        public void NoButtonShown_MatchesCancelRow_ForEveryState()
        {
            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                Assert.Equal(PlayerFlow.ScreenHasCancel(screen), PreGameChrome.NoButtonShown(screen));

                if (StepRowsHaveCancel(screen))
                {
                    continue; // клетка «нет» на шаге: правило строки экрана там не действует
                }

                var hasCancelRow = PlayerFlow.Table.TryGetValue(FlowState.PreGame(screen), out var row)
                    && row.ContainsKey(new FlowKey(CommandKind.Cancel, null));
                Assert.Equal(hasCancelRow, PreGameChrome.NoButtonShown(screen));
            }
        }

        /// <summary>Есть ли клетка (Cancel, null) в строке хотя бы одного шага экрана.</summary>
        private static bool StepRowsHaveCancel(PreGameScreen screen)
        {
            foreach (var step in PreGameSteps.Of(screen))
            {
                if (PlayerFlow.Table.TryGetValue(FlowState.PreGame(screen, step), out var stepRow)
                    && stepRow.ContainsKey(new FlowKey(CommandKind.Cancel, null)))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>(б) У главного меню строк таблицы нет — кнопки «Нет» там нет.</summary>
        [Fact]
        public void NoButtonShown_Menu_False()
        {
            Assert.False(PreGameChrome.NoButtonShown(PreGameScreen.Menu));
        }

        /// <summary>(в) Суффикс источника нажатия в строке activate (S154, T110ah2b):
        /// «side-arm» — вторая рука, «foot» — нога, «hold» — удержание; «nod» и пусто — без суффикса.</summary>
        [Fact]
        public void ConfirmSourceSuffix_BySource()
        {
            Assert.Equal(" [вторая рука в сторону]", ConfirmSources.Suffix("side-arm"));
            Assert.Equal(" [нога]", ConfirmSources.Suffix("foot"));
            Assert.Equal(" [удержание]", ConfirmSources.Suffix("hold"));
            Assert.Equal(string.Empty, ConfirmSources.Suffix("nod"));
            Assert.Equal(string.Empty, ConfirmSources.Suffix(string.Empty));
        }
    }

    /// <summary>Кнопка «Нет» в шапке с окном: видимость по экрану и нажатие ведёт в меню.</summary>
    [Collection("MainWindowSerial")]
    public class NoButtonWindowTests
    {
        /// <summary>Окно в тестовом хосте в игровом оформлении (как в MainWindowFlowWiringTests).</summary>
        private static MainWindow CreateWindowInGame(out PreGameChrome preGame)
        {
            var window = new MainWindow(new Options());
            typeof(MainWindow).GetMethod("SetUiMode", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                .Invoke(window, new object[] { UiMode.Game });
            typeof(MainWindow).GetMethod("ShowPreGame", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                .Invoke(window, new object[] { true });
            preGame = (PreGameChrome)typeof(MainWindow).GetField("preGame", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                .GetValue(window)!;
            return window;
        }

        /// <summary>(г) На «Стилях» кнопка «Нет» видна, стоит первой слева левее «‹ Назад»
        /// и её нажатие ведёт в меню: команда Cancel с источником Pointer через таблицу —
        /// тот же путь, что у покачивания (S155, T155).</summary>
        [Fact]
        public void Styles_NoButtonVisible_FirstAtLeft_ClickLeadsToMenu()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame);
                preGame.Show(PreGameScreen.Styles);
                var shell = (UIElement)typeof(MainWindow).GetField("shell", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                    .GetValue(window)!;
                shell.UpdateLayout();

                var noButton = preGame.NoButton;
                Assert.Equal(Visibility.Visible, noButton.Visibility);
                Assert.Equal(CommandKind.Cancel, FlowDecl.GetKind(noButton)); // команда Cancel, своей подписки Click нет
                Assert.True(noButton.HorizontalAlignment == HorizontalAlignment.Left, "«Нет» — первое место слева");

                var back = FindBackButton(preGame.Root);
                Assert.True(back != null, "«‹ Назад» на «Стилях» есть");

                noButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // путь мыши: Click корня с handledEventsToo

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);

            });
        }

        /// <summary>(д) В главном меню кнопки «Нет» нет: у состояния Menu строк Cancel нет.</summary>
        [Fact]
        public void Menu_NoButtonHidden()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame);
                preGame.Show(PreGameScreen.Menu);
                var shell = (UIElement)typeof(MainWindow).GetField("shell", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                    .GetValue(window)!;
                shell.UpdateLayout();

                Assert.Equal(Visibility.Collapsed, preGame.NoButton.Visibility);

            });
        }

        /// <summary>Кнопка «‹ Назад» шапки: первая кнопка-плашка с командой Back (поиск по дереву).</summary>
        private static Button? FindBackButton(DependencyObject root)
        {
            var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
                if (child is Button button && FlowDecl.GetKind(button) == CommandKind.Back)
                {
                    return button;
                }

                var nested = FindBackButton(child);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }
    }

    /// <summary>Кнопка «Нет» шапки игрового экрана (S155, T155b): видимость на паузе и итогах,
    /// команда Cancel, цели паузы с «Нет» проходят Fits. Окно не создаётся (StaRunner).</summary>
    public class NoButtonPlayTests
    {
        /// <summary>(а) На паузе кнопка видима и объявляет Cancel; в игре без паузы её нет;
        /// на итоговой карточке покачивание ничего не делает — кнопки нет; таблица —
        /// единственный источник (PlayNoButtonShown).</summary>
        [Fact]
        public void Play_NoButton_PauseVisible_FinalHidden_GameHidden_CancelDeclared()
        {
            StaRunner.Run(() =>
            {
                var game = new GameChrome();

                Assert.True(GameChrome.PlayNoButtonShown(), "у состояния Play в таблице есть строка Cancel");
                Assert.Equal(CommandKind.Cancel, FlowDecl.GetKind(game.NoButton)); // команда Cancel, своей подписки нет
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility); // в игре без паузы кнопки нет

                game.SetPaused(true); // пауза без отсчёта: UpdatePausePill ведёт видимость «Нет»

                Assert.Equal(Visibility.Visible, game.NoButton.Visibility);

                game.ShowCountdown(3); // отсчёт «Приготовиться»: кнопка снова скрыта (S155)
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility);

                game.ShowCountdown(null); // отсчёт кончился, пауза стоит: кнопка видима
                Assert.Equal(Visibility.Visible, game.NoButton.Visibility);

                game.SetPaused(false); // танец идёт: кнопки нет
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility);

                game.ShowFinal("Трек пройден", "82%", "статистика"); // итоги: покачивание ничего
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility); // не делает — кнопки нет

                // (в) итоги при активной паузе (пауза позой/клавишей до конца трека не снята):
                // кнопка скрыта и среди целей итогов её нет — ровно две кнопки полосы (S151)
                game.SetPaused(true);
                game.SetPauseMenu(true);
                game.ShowFinal("Трек пройден", "82%", "статистика");
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility);

                var finalTargets = new List<Zone>();
                CollectVisibleButtons(game.FinalBandRoot, finalTargets);
                if (game.NoButton.Visibility == Visibility.Visible)
                {
                    finalTargets.Add(new Zone(0, 0, game.NoButton.ActualWidth, game.NoButton.ActualHeight));
                }

                Assert.Equal(2, finalTargets.Count); // «Старт» и «К трекам» — «Нет» среди целей нет (S155)

                // итоги скрыты, пауза снята: танец идёт — кнопки нет (при активной паузе
                // после закрытия итогов кнопка законно возвращается: там покачивание работает)
                game.SetPaused(false);
                game.ShowFinal(null, null, null);
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility);
            });
        }

        /// <summary>(б) Число целей паузы с «Нет» и без (логика CollectPauseGestureTargets:
        /// «Нет» первой целью, когда видима): на паузе с меню — меню 4 + «Нет» = 5, Fits по
        /// числу проходит (предел 13, S98 с S155); без паузы «Нет» скрыта — только меню 4.
        /// Зоны сжатости к кнопкам HUD-полос неприменимы: полосы HUD вне сетки жестов (S148),
        /// зоны для них не строятся.</summary>
        [Fact]
        public void PauseTargets_WithNoButton_FitByCount()
        {
            StaRunner.Run(() =>
            {
                var game = new GameChrome();
                game.SetPaused(true);
                game.SetPauseMenu(true);
                game.SetTrack("Проверка");
                var top = (Grid)game.Top;
                top.Measure(new Size(1320.0, 780.0));
                top.Arrange(new Rect(0, 0, 1320.0, 780.0));
                game.PauseMenuRoot.Measure(new Size(1320.0, 780.0));
                game.PauseMenuRoot.Arrange(new Rect(0, 0, 1320.0, 780.0));

                var withNoButton = new List<Zone>();
                CollectVisibleButtons(game.PauseMenuRoot, withNoButton);
                CollectVisibleButtons(game.NoButton, withNoButton);
                if (game.NoButton.Visibility == Visibility.Visible)
                {
                    // сама кнопка «Нет»: скан ниже неё её не находит
                    withNoButton.Add(new Zone(0, 0, game.NoButton.ActualWidth, game.NoButton.ActualHeight));
                }

                Assert.Equal(Visibility.Visible, game.NoButton.Visibility);
                Assert.Equal(5, withNoButton.Count); // меню 4 + «Нет» (S155)
                Assert.True(withNoButton.Count <= GestureTargetsMath.MaxTargets,
                    "целей паузы с «Нет» не больше MaxTargets: " + withNoButton.Count
                    + ", предел " + GestureTargetsMath.MaxTargets);

                game.SetPaused(false); // танец: «Нет» скрыта — только четыре кнопки меню
                var withoutNoButton = new List<Zone>();
                CollectVisibleButtons(game.PauseMenuRoot, withoutNoButton);
                Assert.Equal(Visibility.Collapsed, game.NoButton.Visibility);
                Assert.Equal(4, withoutNoButton.Count);
            });
        }

        /// <summary>Видимые кнопки под корнем в зоны (скан как в CollectGestureTargets:
        /// видимые кнопки, координаты в системе непосредственного родителя).</summary>
        private static void CollectVisibleButtons(DependencyObject node, List<Zone> zones)
        {
            var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(node, i);
                if (child is Button button && button.Visibility == Visibility.Visible)
                {
                    // IsVisible не проверяется: без окна подключённости к PresentationSource нет
                    zones.Add(new Zone(0, 0, button.ActualWidth, button.ActualHeight));
                }

                if (child is System.Windows.Media.Visual || child is System.Windows.Media.Media3D.Visual3D)
                {
                    CollectVisibleButtons(child, zones);
                }
            }
        }
    }

    /// <summary>Кнопка «Нет» в шапке без окна: первое место слева, левее «‹ Назад», с двумя
    /// проходами разметки (как в LoginLayoutTests: ширины плашек и отступы от SizeChanged).</summary>
    public class NoButtonHeaderLayoutTests
    {
        /// <summary>Размеры окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>На «Стилях» «Нет» видна, стоит в левом верхнем углу шапки, «‹ Назад» —
        /// правее неё с отступом не меньше ширины «Нет» и зазора (S155, T155). Замер в том же
        /// STA-потоке: свойства WPF чужого потока читать нельзя (как в LoginLayoutTests).</summary>
        [Fact]
        public void Styles_NoButtonFirstAtLeft_BackToItsRight()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var (areaWidth, areaHeight, top) = PlayArea.Layout(RootWidth, RootHeight);
                var window = new Grid { Width = RootWidth, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top;
                area.Margin = new Thickness(0, top, 0, 0);
                chrome.Show(PreGameScreen.Styles);
                Arrange(window, RootWidth, RootHeight);
                Arrange(window, RootWidth, RootHeight); // второй проход: ширины плашек от SizeChanged

                var noButton = chrome.NoButton;
                Assert.Equal(Visibility.Visible, noButton.Visibility);
                var noText = noButton.Content as TextBlock;
                Assert.True(noText != null && noText.Text == "Нет", "подпись кнопки — «Нет»");

                var back = FindBack(chrome.Root);
                Assert.True(back != null, "«‹ Назад» на «Стилях» есть");
                var noCenter = noButton.Margin.Left + (noButton.ActualWidth / 2.0);
                Assert.True(noCenter < RootWidth / 2.0, "«Нет» у левого края шапки (S155)");

                // «‹ Назад» при видимой «Нет» — в правой группе, левее плашки профиля; зоны
                // «‹ Назад» и профиля разводятся на 0,25 H + 0,10 H между центрами (правило
                // плашек, T109lb2). Координаты — в системе корня chrome
                Assert.True(back!.Parent is StackPanel,
                    "«‹ Назад» в правой группе шапки (S155): родитель=" + back.Parent.GetType().Name
                    + ", отступ=" + back.Margin.Left.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + ", Нет-отступ=" + noButton.Margin.Left.ToString(System.Globalization.CultureInfo.InvariantCulture));
                var visualRoot = (System.Windows.Media.Visual)chrome.Root;
                var profile = chrome.HeaderPlates().OfType<Button>().LastOrDefault(b => !ReferenceEquals(b, back));
                Assert.True(profile != null, "плашка профиля в шапке найдена");
                var backCenter = back.TransformToAncestor(visualRoot)
                    .Transform(new Point(back.ActualWidth / 2.0, back.ActualHeight / 2.0)).X;
                var profileCenter = profile!.TransformToAncestor(visualRoot)
                    .Transform(new Point(profile.ActualWidth / 2.0, profile.ActualHeight / 2.0)).X;
                var zoneSpan = (0.25 * chrome.Root.ActualHeight) + (0.10 * chrome.Root.ActualHeight);
                var dist = Math.Abs(profileCenter - backCenter);
                Assert.True(dist >= zoneSpan - 1.0,
                    "зоны «‹ Назад» и профиля не сжаты (T109lb2): расстояние центров="
                    + dist.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + ", требуется " + zoneSpan.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " (корень " + chrome.Root.ActualHeight.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + ", Назад центр " + backCenter.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + ", профиль центр " + profileCenter.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + ", Назад-отступ " + back.Margin.Left.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")");
            });
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        private static Button? FindBack(DependencyObject root)
        {
            var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
                if (child is Button button && FlowDecl.GetKind(button) == CommandKind.Back)
                {
                    return button;
                }

                var nested = FindBack(child);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }
    }
}
