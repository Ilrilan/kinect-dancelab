// SecondViewControllerLayersTests.cs — правило показа второй сцены (T109ze-a7, T112a8-a):
// помощник ShowSecondScene при показе видит только призрак эталона и зовёт правило окна
// ShowSecondSceneLayers один раз — оно, единственное, пишет видимость слоёв игроков;
// при сворачивании второй сцены призрак свёрнут и правило звано один раз. С T112s-c6b
// элементы окна за ISecondSceneView: факты — на записывающей заглушке StubSecondSceneView,
// слои — заглушки StubGhostCanvas; элементов WPF нет, StaRunner не нужен. Окно не создаётся.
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
            var (view, controller, _, host) = MakeStub();
            controller.ViewCount = 2;

            controller.ApplySecondViewSource(); // вторая сцена показана: файла второй камеры нет

            Assert.True(view.LastGhostVisible == true); // призрак эталона виден (S1)
            Assert.Equal(1, view.GhostVisibleWrites); // показ один
            Assert.Equal(1, host.ShowSecondSceneLayersCalls); // правило окна звано один раз (T112a8-a)
        }

        /// <summary>Сворачивание второй сцены (S136, T112a8-a): после показа и возврата на
        /// один ракурс secondGhost свёрнут и правило окна звано один раз для скрытия.</summary>
        [Fact]
        public void Collapse_SecondGhostCollapsed_RuleCalledOnce()
        {
            var (view, controller, _, host) = MakeStub();
            controller.ViewCount = 2;
            controller.ApplySecondViewSource(); // сначала показ: призрак виден
            Assert.True(view.LastGhostVisible == true);
            host.ShowSecondSceneLayersCalls = 0; // считаем только скрытие
            view.GhostVisibleWrites = 0;

            controller.ViewCount = 1;
            controller.ApplySecondViewSource(); // один ракурс: вторая сцена скрыта (S136)

            Assert.True(view.LastGhostVisible == false); // призрак свёрнут
            Assert.Equal(1, view.GhostVisibleWrites); // скрытие один
            Assert.Equal(1, host.ShowSecondSceneLayersCalls); // правило окна звано один раз (T112a8-a)
        }

        /// <summary>Ракурс второй камеры (S137, T112a3, факт Х2): при показе второй сцены угол
        /// второй камеры получает каждый холст вида SecondSceneLayers: призрак эталона
        /// и оба слоя игроков; поимённых членов слоёв контроллер не читает.</summary>
        [Fact]
        public void Show_YawAppliedToEverySecondSceneCanvas()
        {
            var (view, controller, _, _) = MakeStub();
            controller.ViewCount = 2;
            var layers = new[] { new StubGhostCanvas(), new StubGhostCanvas(), new StubGhostCanvas() };
            view.LayerList.AddRange(layers);

            controller.ApplySecondViewSource(); // вторая сцена показана с углом камеры c03

            var expected = CameraCodes.YawRad(controller.SecondViewCamera);
            Assert.Equal(3, view.SecondSceneLayers.Count);
            for (var i = 0; i < view.SecondSceneLayers.Count; i++)
            {
                Assert.Equal(expected, view.SecondSceneLayers[i].CameraYawRad, 10); // каждый холст вида (T112a3)
            }

            Assert.Same(layers[0], view.SecondSceneLayers[0]); // слои — те же холсты, что добавил тест
        }

        /// <summary>Безоконная тройка: заглушка вида второго вида, окно без элементов
        /// (носители — StubCarrierView) и заглушка действий носителя (T112s-c6b).</summary>
        private static (StubSecondSceneView View, SecondViewController Controller, FakeMedia Media, ViewsPaneHost Host) MakeStub()
        {
            var host = new ViewsPaneHost();
            var view = new StubSecondSceneView();
            var media = new FakeMedia();
            return (view, new SecondViewController(host, view, () => media), media, host);
        }
    }
}
