// SecondViewControllerLayersTests.cs — правило показа второй сцены (T109ze-a7, T112a8-a):
// помощник ShowSecondScene при показе видит только призрак эталона и зовёт правило окна
// ShowSecondSceneLayers один раз — оно, единственное, пишет видимость слоёв игроков;
// при сворачивании второй сцены призрак свёрнут и правило звано один раз. Носители
// MediaElement живые, файлы не открывают; WPF-элементы требуют STA, факт идёт через
// StaRunner. Окно не создаётся (образец SecondViewControllerTests).
using System.Windows;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SecondViewControllerLayersTests
    {
        /// <summary>Показ второй сцены (S1, S6, T109ze-a7, T112a8-a): secondGhost виден и
        /// правило окна звано один раз — контроллер сам видимость слоёв игроков не пишет.</summary>
        [Fact]
        public void Show_SecondGhostVisible_RuleCalledOnce()
        {
            StaRunner.Run(() =>
            {
                var (host, controller, _) = Make();
                controller.ViewCount = 2;

                controller.ApplySecondViewSource(); // вторая сцена показана: файла второй камеры нет

                Assert.Equal(Visibility.Visible, host.SecondGhost.Visibility); // призрак эталона виден (S1)
                Assert.Equal(1, host.ShowSecondSceneLayersCalls); // правило окна звано один раз (T112a8-a)
            });
        }

        /// <summary>Сворачивание второй сцены (S136, T112a8-a): после показа и возврата на
        /// один ракурс secondGhost свёрнут и правило окна звано один раз для скрытия.</summary>
        [Fact]
        public void Collapse_SecondGhostCollapsed_RuleCalledOnce()
        {
            StaRunner.Run(() =>
            {
                var (host, controller, _) = Make();
                controller.ViewCount = 2;
                controller.ApplySecondViewSource(); // сначала показ: призрак виден
                Assert.Equal(Visibility.Visible, host.SecondGhost.Visibility);
                host.ShowSecondSceneLayersCalls = 0; // считаем только скрытие

                controller.ViewCount = 1;
                controller.ApplySecondViewSource(); // один ракурс: вторая сцена скрыта (S136)

                Assert.Equal(Visibility.Collapsed, host.SecondGhost.Visibility);
                Assert.Equal(1, host.ShowSecondSceneLayersCalls); // правило окна звано один раз (T112a8-a)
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
