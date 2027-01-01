// T111f8sl27: безоконные проверки ScreenPanelsVisibility — показ и скрытие фиксированных
// панелей по экрану: панель своего экрана видна, прочие скрыты, подсказка статуса видна
// всегда, слой точек и верхняя строка показываются только на шаге точек полной настройки
// сцены. С T112s-c2 конструктор принимает словарь PanelId → UIElement. Поток STA
// (StaRunner), окно не создаётся; тесты создают элементы WPF — в сбойной среде не идут.

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Показ и скрытие панелей по экрану (T111f8sl27): по факту на группу панелей.</summary>
    public class ScreenPanelsVisibilityTests
    {
        /// <summary>Набор панелей экранов до трека; создаётся в STA-потоке (владение WPF);
        /// регистрация в словаре в порядке членов PanelId (T112s-c2).</summary>
        private sealed class Bundle
        {
            public readonly Grid Login = new Grid();
            public readonly Grid Measures = new Grid();
            public readonly TextBlock StatusHint = new TextBlock();
            public readonly Border Mentor = new Border();
            public readonly Grid SceneCheck = new Grid();
            public readonly Grid SceneSetup = new Grid();
            public readonly Grid Scene3d = new Grid();
            public readonly Grid ParamsTable = new Grid();
            public readonly Canvas Points = new Canvas();
            public readonly StackPanel TopStrip = new StackPanel();

            public ScreenPanelsVisibility Build() => new ScreenPanelsVisibility(
                new Dictionary<PanelId, UIElement>
                {
                    [PanelId.Login] = Login,
                    [PanelId.Measures] = Measures,
                    [PanelId.Mentor] = Mentor,
                    [PanelId.SceneCheck] = SceneCheck,
                    [PanelId.SceneSetup] = SceneSetup,
                    [PanelId.Scene3d] = Scene3d,
                    [PanelId.SceneParamsTable] = ParamsTable,
                    [PanelId.PointsLayer] = Points,
                    [PanelId.TopStrip] = TopStrip,
                },
                StatusHint);
        }

        /// <summary>(а) Вход: панель входа видна, прочие панели экранов скрыты, подсказка
        /// статуса видна.</summary>
        [Fact]
        public void Show_Login_ShowsLoginPanel_HidesOthers()
        {
            StaRunner.Run(() =>
            {
                var b = new Bundle();
                var visibility = b.Build();

                visibility.Show(PreGameScreen.Login, SceneSetupStep.Diagonal);

                Assert.Equal(Visibility.Visible, b.Login.Visibility);
                Assert.Equal(Visibility.Collapsed, b.Measures.Visibility);
                Assert.Equal(Visibility.Collapsed, b.Mentor.Visibility);
                Assert.Equal(Visibility.Collapsed, b.SceneCheck.Visibility);
                Assert.Equal(Visibility.Visible, b.StatusHint.Visibility);
            });
        }

        /// <summary>(б) Замеры: панель замеров видна, вход скрыт, таблица параметров скрыта.</summary>
        [Fact]
        public void Show_Measures_ShowsMeasuresPanel_HidesLogin()
        {
            StaRunner.Run(() =>
            {
                var b = new Bundle();
                var visibility = b.Build();

                visibility.Show(PreGameScreen.Measures, SceneSetupStep.Diagonal);

                Assert.Equal(Visibility.Visible, b.Measures.Visibility);
                Assert.Equal(Visibility.Collapsed, b.Login.Visibility);
                Assert.Equal(Visibility.Collapsed, b.ParamsTable.Visibility);
            });
        }

        /// <summary>(в) Полная настройка сцены на шаге точек: экран настройки, слой точек и
        /// верхняя строка видны, 3D сцена скрыта.</summary>
        [Fact]
        public void Show_SceneSetupAtPoints_ShowsPointsLayerAndTopStrip()
        {
            StaRunner.Run(() =>
            {
                var b = new Bundle();
                var visibility = b.Build();

                visibility.Show(PreGameScreen.SceneSetup, SceneSetupStep.Points);

                Assert.Equal(Visibility.Visible, b.SceneSetup.Visibility);
                Assert.Equal(Visibility.Visible, b.Points.Visibility);
                Assert.Equal(Visibility.Visible, b.TopStrip.Visibility);
                Assert.Equal(Visibility.Collapsed, b.Scene3d.Visibility);
            });
        }

        /// <summary>(г) Полная настройка сцены не на шаге точек: слой точек и верхняя строка
        /// скрыты, экран настройки виден.</summary>
        [Fact]
        public void Show_SceneSetupBeforePoints_HidesPointsLayerAndTopStrip()
        {
            StaRunner.Run(() =>
            {
                var b = new Bundle();
                var visibility = b.Build();

                visibility.Show(PreGameScreen.SceneSetup, SceneSetupStep.Diagonal);

                Assert.Equal(Visibility.Visible, b.SceneSetup.Visibility);
                Assert.Equal(Visibility.Hidden, b.Points.Visibility);
                Assert.Equal(Visibility.Hidden, b.TopStrip.Visibility);
            });
        }

        /// <summary>(д) Главное меню: все панели экранов скрыты, подсказка статуса видна.</summary>
        [Fact]
        public void Show_Menu_HidesAllScreenPanels_KeepsStatusHint()
        {
            StaRunner.Run(() =>
            {
                var b = new Bundle();
                var visibility = b.Build();

                visibility.Show(PreGameScreen.Menu, SceneSetupStep.Diagonal);

                Assert.Equal(Visibility.Collapsed, b.Login.Visibility);
                Assert.Equal(Visibility.Collapsed, b.Measures.Visibility);
                Assert.Equal(Visibility.Collapsed, b.SceneCheck.Visibility);
                Assert.Equal(Visibility.Collapsed, b.SceneSetup.Visibility);
                Assert.Equal(Visibility.Collapsed, b.ParamsTable.Visibility);
                Assert.Equal(Visibility.Visible, b.StatusHint.Visibility);
            });
        }
    }
}
