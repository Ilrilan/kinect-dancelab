using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка экрана входа в три колонки (S122, T110g, specs/player/trial-pre-game.md,
    /// «Панели входа»): панель «Эталон», блок состояния, панель «Вы»; холсты loginLeaderScene и
    /// loginUserScene равного размера, не пересекаются и стоят в разных половинах экрана; подписи
    /// «Эталон» и «Вы» над панелями; у обоих холстов UserAtReferenceRoot истинно (S123); без
    /// человека в панели «Вы» виден спокойный текст «Встаньте перед сенсором», после
    /// SetRitualScene с кадром человека он скрыт, в левом холсте игрока нет (мера —
    /// GhostCanvas.UserBounds, та же проекция, что ReferenceBounds). Переключатель S123 включён
    /// у сцены обучения и у призрака игрового экрана, выключен у второго вида и зон игры вдвоём
    /// (MainWindow собирается в STA без Show — конструктор только строит UI). Экран строится
    /// в корне 1320 на 780 через обёртку игровой площади, как в LayoutFitsTests; окно не
    /// создаётся и не показывается.
    /// </summary>
    public class LoginLayoutTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        private readonly ITestOutputHelper output;

        public LoginLayoutTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        /// <summary>Строит экран входа без окна: корень окна 1320 на 780, обёртка игровой площади
        /// (PlayArea.Layout, как окно и LayoutFitsTests), в площади chrome.Root; два прохода
        /// разметки — на первом SizeChanged входа задаёт ширины панелей. Замер (measure) выполняется
        /// в том же STA-потоке: свойства WPF чужого потока читать нельзя.</summary>
        private static void BuildLogin(Action<PreGameChrome>? feed, Action<PreGameChrome, Grid> measure)
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var chromeRoot = (Grid)chrome.Root;
                var (areaWidth, areaHeight, top) = PlayArea.Layout(RootWidth, RootHeight);
                var window = new Grid { Width = RootWidth, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top; // сдвиг сверху, полосы поровну
                area.Margin = new Thickness(0, top, 0, 0);
                feed?.Invoke(chrome);
                chrome.Show(PreGameScreen.Login);
                Arrange(window, RootWidth, RootHeight);
                Arrange(window, RootWidth, RootHeight); // второй проход: ширины панелей от SizeChanged
                measure(chrome, chromeRoot);
            });
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        /// <summary>TextBlock с точным текстом в поддереве; текста нет — null.</summary>
        private static TextBlock? TextOf(DependencyObject node, string text)
        {
            foreach (var element in Descendants(node))
            {
                if (element is TextBlock block && block.Text == text)
                {
                    return block;
                }
            }

            return null;
        }

        private static IEnumerable<DependencyObject> Descendants(DependencyObject node)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                yield return child;
                foreach (var nested in Descendants(child))
                {
                    yield return nested;
                }
            }
        }

        private static Rect BoundsIn(FrameworkElement element, FrameworkElement ancestor)
        {
            return element.TransformToAncestor(ancestor).TransformBounds(new Rect(element.RenderSize));
        }

        /// <summary>Три колонки (S122): холсты панелей равного размера, не пересекаются и стоят
        /// в разных половинах экрана (эталон слева, «Вы» справа); подписи «Эталон» и «Вы» над
        /// панелями; у обоих холстов UserAtReferenceRoot, эталон панели «Вы» невидим; без человека
        /// в панели «Вы» виден «Встаньте перед сенсором».</summary>
        [Fact]
        public void LoginScreen_ThreeColumns_PanelsSeparated()
        {
            int columns = 0;
            double leaderWidth = -1, userWidth = -1, leaderHeight = -1, userHeight = -1;
            double leaderFont = -1, userFont = -1, standFontSize = -1;
            double leaderOpacity = -1, userOpacity = -1;
            bool leaderSwitch = false, userSwitch = false;
            bool standTextFound = false;
            Visibility standVisibility = Visibility.Collapsed;
            Rect leaderBounds = Rect.Empty, userBounds = Rect.Empty;
            double chromeWidth = -1;
            BuildLogin(chrome2 =>
                chrome2.SetRitualScene(new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0), null, 0, string.Empty), (chrome, chromeRoot) =>
            {
                columns = LoginScreenProbe.ColumnCount(chrome);
                var leader = LoginScreenProbe.LeaderScene(chrome);
                var user = LoginScreenProbe.UserScene(chrome);
                leaderWidth = leader.ActualWidth;
                userWidth = user.ActualWidth;
                leaderHeight = leader.ActualHeight;
                userHeight = user.ActualHeight;
                leaderOpacity = leader.ReferenceOpacity;
                userOpacity = user.ReferenceOpacity;
                leaderSwitch = leader.UserAtReferenceRoot;
                userSwitch = user.UserAtReferenceRoot;
                leaderBounds = BoundsIn(leader, chromeRoot);
                userBounds = BoundsIn(user, chromeRoot);
                standVisibility = LoginScreenProbe.StandTextVisibility(chrome);
                standTextFound = TextOf(chromeRoot, "Встаньте перед сенсором") != null;
                standFontSize = TextOf(chromeRoot, "Встаньте перед сенсором")?.FontSize ?? -1;
                leaderFont = TextOf(chromeRoot, "Эталон")?.FontSize ?? -1;
                userFont = TextOf(chromeRoot, "Вы")?.FontSize ?? -1;
                chromeWidth = chromeRoot.ActualWidth;
                output.WriteLine($"canvas widths: leader {leaderWidth:0.0}, user {userWidth:0.0}; columns {columns}");
                output.WriteLine($"leader bounds {leaderBounds}, user bounds {userBounds}");
            });

            Assert.Equal(3, columns);
            // холсты панелей равного размера и одного вида (S122): ширина от UpdateLoginPanelSizes
            // на 1320 — (1320 − 488 − 148)/2 = 342, высота прежней сцены 520
            Assert.True(leaderWidth > 0, "холст панели «Эталон» не размечен");
            Assert.True(Math.Abs(leaderWidth - userWidth) < 0.5,
                "холсты панелей разной ширины: " + leaderWidth.ToString("0.0") + " и " + userWidth.ToString("0.0"));
            Assert.True(Math.Abs(leaderHeight - userHeight) < 0.5,
                "холсты панелей разной высоты: " + leaderHeight.ToString("0.0") + " и " + userHeight.ToString("0.0"));
            Assert.Equal(520.0, leaderHeight, 0);
            Assert.Equal(342.0, leaderWidth, 0);
            Assert.True(leaderBounds.Right <= userBounds.Left,
                "холсты панелей пересекаются: эталон " + leaderBounds.ToString() + ", «Вы» " + userBounds.ToString());
            Assert.True((leaderBounds.Left + leaderBounds.Right) / 2.0 < chromeWidth / 2.0
                && (userBounds.Left + userBounds.Right) / 2.0 > chromeWidth / 2.0,
                "панели не в разных половинах экрана: эталон " + leaderBounds.ToString() + ", «Вы» " + userBounds.ToString());
            // подписи панелей (trial-labels, «Подписи панелей входа»): шрифт заголовков блока входа — 24
            Assert.True(leaderFont > 0, "подпись «Эталон» не найдена");
            Assert.True(userFont > 0, "подпись «Вы» не найдена");
            Assert.Equal(24.0, leaderFont, 0);
            Assert.Equal(24.0, userFont, 0);
            // переключатель S123 у обеих панелей; эталон панели «Вы» невидим и задаёт камеру
            Assert.True(leaderSwitch, "у панели «Эталон» выключен UserAtReferenceRoot");
            Assert.True(userSwitch, "у панели «Вы» выключен UserAtReferenceRoot");
            Assert.Equal(1.0, leaderOpacity, 0);
            Assert.Equal(0.0, userOpacity, 0);
            // без человека в панели «Вы»: спокойный текст виден (S122)
            Assert.True(standTextFound, "текст «Встаньте перед сенсором» не найден");
            Assert.Equal(Visibility.Visible, standVisibility);
            Assert.Equal(15.0, standFontSize, 0);
        }

        /// <summary>С кадром человека (S122): спокойный текст панели «Вы» скрыт, в правом холсте
        /// нарисована фигура игрока, в левом холсте игрока нет (мера — GhostCanvas.UserBounds).</summary>
        [Fact]
        public void LoginScreen_WithUser_StandTextHides_LeftCanvasHasNoUser()
        {
            Visibility standVisibility = Visibility.Visible;
            bool userDrawnInLeader = true;
            bool userDrawnInUser = false;
            BuildLogin(chrome2 => chrome2.SetRitualScene(
                new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0), new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0.4), 1, "в стороны"), (chrome, _) =>
            {
                standVisibility = LoginScreenProbe.StandTextVisibility(chrome);
                userDrawnInLeader = LoginScreenProbe.LeaderScene(chrome).UserBounds().HasValue;
                userDrawnInUser = LoginScreenProbe.UserScene(chrome).UserBounds().HasValue;
                output.WriteLine($"leader UserBounds has value: {userDrawnInLeader}, user UserBounds: {userDrawnInUser}");
            });

            Assert.Equal(Visibility.Collapsed, standVisibility);
            Assert.False(userDrawnInLeader, "в левом холсте нарисован игрок, а должна быть только панель «Эталон»");
            Assert.True(userDrawnInUser, "в правом холсте нет нарисованного игрока");
        }

        /// <summary>Переключатель S123 (T110g, T110k): включён у сцены обучения, у призрака
        /// игрового экрана и у призраков зон игры вдвоём (ось середины зоны — корень эталона,
        /// призрак игрока стоит у корня эталона); выключен у призрака второго вида.</summary>
        [Fact]
        public void TutorialGameAndZoneGhosts_UserAtReferenceRootOnlyWhereSpecified()
        {
            bool tutorial = false, game = false, second = false, zoneLeft = false, zoneRight = false;
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome(); // сцена обучения строится в конструкторе
                tutorial = chrome.TutorialScene.UserAtReferenceRoot;
                var window = new MainWindow(new Options()); // без Show: призраки — поля окна
                game = window.ghost.UserAtReferenceRoot;
                second = window.secondGhost.UserAtReferenceRoot;
                zoneLeft = window.duoScreen.ZoneGhostLeft.UserAtReferenceRoot;
                zoneRight = window.duoScreen.ZoneGhostRight.UserAtReferenceRoot;
            });

            Assert.True(tutorial, "у сцены обучения выключен UserAtReferenceRoot");
            Assert.True(game, "у призрака игрового экрана выключен UserAtReferenceRoot");
            Assert.False(second, "у призрака второго вида включён UserAtReferenceRoot");
            Assert.True(zoneLeft, "у зоны слева выключен UserAtReferenceRoot");
            Assert.True(zoneRight, "у зоны справа выключен UserAtReferenceRoot");
        }
    }
}
