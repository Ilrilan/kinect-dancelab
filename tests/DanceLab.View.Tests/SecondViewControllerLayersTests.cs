// SecondViewControllerLayersTests.cs — правило показа второй сцены (T109ze-a7): помощник
// ShowSecondScene при показе видит только призрак эталона, оба слоя игроков свёрнуты — их
// показывает только правило окна ShowSecondSceneLayers; при сворачивании второй сцены
// скрыты все три холста. Носители MediaElement живые, файлы не открывают; WPF-элементы
// требуют STA, факт идёт через StaRunner. Окно не создаётся (образец SecondViewControllerTests).
using System.Windows;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SecondViewControllerLayersTests
    {
        /// <summary>Показ второй сцены (S1, S6, T109ze-a7): secondGhost виден, оба слоя
        /// игроков свёрнуты — их показывает только правило окна (ShowSecondSceneLayers).</summary>
        [Fact]
        public void Show_SecondGhostVisible_UserLayersCollapsed()
        {
            StaRunner.Run(() =>
            {
                var (host, controller, _) = Make();
                controller.ViewCount = 2;

                controller.ApplySecondViewSource(); // вторая сцена показана: файла второй камеры нет

                Assert.Equal(Visibility.Visible, host.SecondGhost.Visibility); // призрак эталона виден (S1)
                Assert.Equal(Visibility.Collapsed, host.SecondUserLeft.Visibility); // слои свёрнуты (T109ze-a7)
                Assert.Equal(Visibility.Collapsed, host.SecondUserRight.Visibility);
            });
        }

        /// <summary>Сворачивание второй сцены (S136, T109ze-a7): после показа и возврата на
        /// один ракурс скрыты все три холста — призрак эталона и оба слоя игроков.</summary>
        [Fact]
        public void Collapse_AllThreeCanvasesCollapsed()
        {
            StaRunner.Run(() =>
            {
                var (host, controller, _) = Make();
                controller.ViewCount = 2;
                controller.ApplySecondViewSource(); // сначала показ: призрак виден
                Assert.Equal(Visibility.Visible, host.SecondGhost.Visibility);

                controller.ViewCount = 1;
                controller.ApplySecondViewSource(); // один ракурс: вторая сцена скрыта (S136)

                Assert.Equal(Visibility.Collapsed, host.SecondGhost.Visibility);
                Assert.Equal(Visibility.Collapsed, host.SecondUserLeft.Visibility); // все три холста скрыты
                Assert.Equal(Visibility.Collapsed, host.SecondUserRight.Visibility);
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
