// T111f8vw1: безоконные проверки подвида панели «Сцена сенсора» (S16): панель скрыта,
// канвасы спереди/сверху в двух колонках, статистика в нижней строке на всю ширину,
// надпись «сенсор не запущен» поверх, views добавлен в mainArea. Поток STA
// (StaRunner), окно не создаётся — проверяется только поверхность подвида.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид панели «Сцена сенсора» (T111f8vw1): построение и начальные состояния.</summary>
    public class SensorPanelViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<SensorPanelView, Grid, Grid> body)
        {
            StaRunner.Run(() =>
            {
                var views = new Grid();
                var mainArea = new Grid();
                var text = new SolidColorBrush(Color.FromRgb(0xe6, 0xe6, 0xea));
                var panel = new SensorPanelView(text, views, mainArea);
                body(panel, views, mainArea);
            });
        }

        /// <summary>(а) Панель по умолчанию скрыта и добавлена в mainArea вместе с views.</summary>
        [Fact]
        public void Build_HidesSceneViewAndAddsViewsToMainArea()
        {
            Run((panel, views, mainArea) =>
            {
                Assert.Equal(Visibility.Collapsed, panel.SceneView.Visibility);
                Assert.True(mainArea.Children.Contains(views));
            });
        }

        /// <summary>(б) Раскладка панели: четыре ребёнка — вид спереди (колонка 0) и вид
        /// сверху (колонка 1) в верхней строке, статистика снизу на всю ширину.</summary>
        [Fact]
        public void Build_PlacesCanvasesAndStatsInGrid()
        {
            Run((panel, views, mainArea) =>
            {
                Assert.Equal(4, panel.SceneView.Children.Count);
                Assert.Equal(0, Grid.GetColumn(panel.SceneFront));
                Assert.Equal(0, Grid.GetRow(panel.SceneFront));
                Assert.Equal(1, Grid.GetColumn(panel.SceneTop));
                Assert.Equal(0, Grid.GetRow(panel.SceneTop));
                Assert.Equal(1, Grid.GetRow(panel.SceneStats));
                Assert.Equal(2, Grid.GetColumnSpan(panel.SceneStats));
            });
        }

        /// <summary>(в) Статистика: моноширинная строка с тёмной подложкой, отступы панели.</summary>
        [Fact]
        public void Build_StatsUsesMonospacePlate()
        {
            Run((panel, views, mainArea) =>
            {
                Assert.Equal("Consolas", panel.SceneStats.FontFamily.Source);
                Assert.Equal(15, panel.SceneStats.FontSize);
                Assert.NotNull(panel.SceneStats.Background);
                Assert.Equal(new Thickness(10, 0, 10, 10), panel.SceneStats.Margin);
            });
        }

        /// <summary>(г) Без сессии панель показывает «сенсор не запущен» поверх,
        /// без перехвата кликов, на всю ширину обеих колонок.</summary>
        [Fact]
        public void Build_NoSensorOverlaySpansColumnsWithoutHitTest()
        {
            Run((panel, views, mainArea) =>
            {
                Assert.Equal("сенсор не запущен", panel.SceneNoSensor.Text);
                Assert.False(panel.SceneNoSensor.IsHitTestVisible);
                Assert.Equal(2, Grid.GetColumnSpan(panel.SceneNoSensor));
                Assert.Equal(0, Grid.GetRow(panel.SceneNoSensor));
            });
        }
    }
}
