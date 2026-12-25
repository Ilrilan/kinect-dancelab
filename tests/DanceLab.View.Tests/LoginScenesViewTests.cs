// T111f8pg4: безоконные проверки подвида сетки и панелей сцен экрана входа (раздел «Виды»,
// T111f8sa): шесть строк и три колонки экрана, две панели сцен по колонкам 0 и 2, скрытая
// рамка сцены вдвоём в колонке сцены, ширины трёх холстов вдвоём. Поток STA (StaRunner),
// окно не создаётся — как в HeaderViewTests.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид сетки и панелей сцен экрана входа (T111f8pg4): построение и размещения.</summary>
    public class LoginScenesViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся;
        /// помощники класса приходят заглушками: холст, хост, панель с подписью.</summary>
        private static void Run(Action<LoginScenesView, Grid> body)
        {
            StaRunner.Run(() =>
            {
                var loginScreen = new Grid();
                var view = new LoginScenesView(loginScreen, new GhostCanvas(), () => new GhostCanvas(),
                    () => new Grid(), MakeScenePanel);
                body(view, loginScreen);
            });
        }

        /// <summary>Заглушка помощника панелей класса: подпись над рамкой, как MakeLoginScenePanel.</summary>
        private static (StackPanel Panel, TextBlock Label) MakeScenePanel(string caption, Border frame)
        {
            var label = new TextBlock { Text = caption };
            var panel = new StackPanel();
            panel.Children.Add(label);
            panel.Children.Add(frame);
            return (panel, label);
        }

        /// <summary>(а) У экрана входа шесть строк и три колонки (S58, T109lm).</summary>
        [Fact]
        public void Build_ScreenHasSixRowsAndThreeColumns()
        {
            Run((view, loginScreen) =>
            {
                Assert.Equal(6, loginScreen.RowDefinitions.Count);
                Assert.Equal(3, loginScreen.ColumnDefinitions.Count);
            });
        }

        /// <summary>(б) Две панели сцен добавлены в экран по колонкам 0 и 2, ряд 1 с охватом 5
        /// (S122, T109lm).</summary>
        [Fact]
        public void Build_SoloPanelsAddedAtColumnsZeroAndTwo()
        {
            Run((view, loginScreen) =>
            {
                Assert.Equal(3, loginScreen.Children.Count);
                Assert.Same(view.LeaderPanel, loginScreen.Children[0]);
                Assert.Same(view.UserPanel, loginScreen.Children[1]);
                Assert.Equal(0, Grid.GetColumn(view.LeaderPanel));
                Assert.Equal(2, Grid.GetColumn(view.UserPanel));
                Assert.Equal(1, Grid.GetRow(view.LeaderPanel));
                Assert.Equal(5, Grid.GetRowSpan(view.LeaderPanel));
            });
        }

        /// <summary>(в) Рамка сцены вдвоём добавлена в экран, скрыта и стоит в колонке сцены
        /// (T107c, T110g2).</summary>
        [Fact]
        public void Build_DuoSceneFrameAddedCollapsedInSceneColumn()
        {
            Run((view, loginScreen) =>
            {
                Assert.Same(view.DuoSceneFrame, loginScreen.Children[2]);
                Assert.Equal(Visibility.Collapsed, view.DuoSceneFrame.Visibility);
                Assert.Equal(0, Grid.GetColumn(view.DuoSceneFrame));
                Assert.Equal(1, Grid.GetRow(view.DuoSceneFrame));
                Assert.Equal(5, Grid.GetRowSpan(view.DuoSceneFrame));
            });
        }

        /// <summary>(г) У трёх холстов вдвоём ширины 180, 240, 180 и высота 520 (T107c2).</summary>
        [Fact]
        public void Build_DuoCanvasesHaveSceneWidths()
        {
            Run((view, loginScreen) =>
            {
                Assert.Equal(180, view.DuoLeft.Width);
                Assert.Equal(240, view.DuoCenter.Width);
                Assert.Equal(180, view.DuoRight.Width);
                Assert.Equal(520, view.DuoLeft.Height);
            });
        }
    }
}
