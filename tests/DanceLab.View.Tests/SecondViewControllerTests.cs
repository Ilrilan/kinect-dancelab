// SecondViewControllerTests.cs — второй вид и число ракурсов без окна (T111f8sl1): ранние
// выходы UpdateSecondView, подпись окна второго вида в отладке, согласование раскладки при
// неизменном числе ракурсов. Носители MediaElement не создаются (медиа-пути не трогаются,
// как и в ViewsFeatureTests); WPF-элементы требуют STA, каждый факт идёт через StaRunner.
// Окно не создаётся.
using System.Windows;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SecondViewControllerTests
    {
        [Fact]
        public void SetViewCount_SameCount_AppliesLayoutOnly()
        {
            StaRunner.Run(() =>
            {
                var (_, controller, media) = Make();

                controller.SetViewCount(1); // число ракурсов не меняется: носитель второго вида не трогается

                Assert.Contains("ApplyVideoLayout", media.Calls); // видимость панели согласована
                Assert.Equal(1, controller.ViewCount);
            });
        }

        [Fact]
        public void State_Properties_RoundTrip()
        {
            StaRunner.Run(() =>
            {
                var (_, controller, _) = Make();

                controller.ViewCount = 2;
                controller.SecondViewCamera = "c07";

                Assert.Equal(2, controller.ViewCount);
                Assert.Equal("c07", controller.SecondViewCamera); // хранилище ракурсов живёт в контроллере
            });
        }

        [Fact]
        public void UpdateSecondView_OneView_DoesNothing()
        {
            StaRunner.Run(() =>
            {
                var (host, controller, media) = Make();

                controller.UpdateSecondView(); // один ракурс: ранний выход, панели и подпись не трогаются

                Assert.DoesNotContain("ApplyVideoLayout", media.Calls);
                Assert.Equal(string.Empty, host.SecondViewLabel.Text); // подпись не писалась
            });
        }

        [Fact]
        public void UpdateSecondView_TwoViews_WritesLabel_AndWaitsForVideo()
        {
            StaRunner.Run(() =>
            {
                var (host, controller, _) = Make();
                controller.ViewCount = 2;
                host.SecondViewPanel.Visibility = Visibility.Visible;
                host.Views.Visibility = Visibility.Visible;
                host.DuoViews.Visibility = Visibility.Collapsed;

                controller.UpdateSecondView(); // видео нет: только подпись, носители не трогаются

                Assert.Equal("Ракурс c03", host.SecondViewLabel.Text); // отладка: код камеры, второй ракурс по умолчанию c03
            });
        }

        [Fact]
        public void UpdateSecondView_SceneMode_HiddenPanels_DoesNothing()
        {
            StaRunner.Run(() =>
            {
                var (host, controller, _) = Make();
                controller.ViewCount = 2;
                host.SecondViewPanel.Visibility = Visibility.Visible;
                host.Views.Visibility = Visibility.Collapsed;
                host.DuoViews.Visibility = Visibility.Collapsed;

                controller.UpdateSecondView(); // режим сцены: панели сцены скрыты, вести нечего

                Assert.Equal(string.Empty, host.SecondViewLabel.Text);
            });
        }

        private static (ViewsPaneHost Host, SecondViewController Controller, FakeMedia Media) Make()
        {
            var host = new ViewsPaneHost();
            var media = new FakeMedia();
            return (host, new SecondViewController(host, () => media), media);
        }
    }
}
