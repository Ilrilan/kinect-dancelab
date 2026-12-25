// Тесты сущности GesturePlaneResolver (T111f8in1): плоскость жеста по сохранённой сцене,
// по предполагаемому экрану на живом запуске, демо-сцена без сенсора в регрессии, подавление
// слоя жеста прячет и сцену, и демо-подмену. Хост — записывающая заглушка IGesturePlaneHost,
// окно не создаётся.

using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Плоскость жеста (T111f8in1): решение по флагам и сцене.</summary>
    public class GesturePlaneResolverTests
    {
        /// <summary>Записывающая заглушка поверхности окна: флаги подавления и данные сцены.</summary>
        private sealed class HostStub : IGesturePlaneHost
        {
            public bool Suppressed;
            public bool PlaneFromScene = false;
            public bool NoSensor;
            public string? Regress;
            public string? GameState = null;
            public ScreenPlane? Scene;
            public ScreenPlane? Assumed;

            bool IGesturePlaneHost.GestureSceneSuppressed => Suppressed;
            bool IGesturePlaneHost.GesturePlaneFromScene => PlaneFromScene;
            bool IGesturePlaneHost.NoSensor => NoSensor;
            string? IGesturePlaneHost.Regress => Regress;
            string? IGesturePlaneHost.GameState => GameState;
            ScreenPlane? IGesturePlaneHost.SceneScreen => Scene;
            ScreenPlane? IGesturePlaneHost.AssumedScreen() => Assumed;
        }

        /// <summary>Экран из загруженной сцены приоритетен (S115): возвращается как есть.</summary>
        [Fact]
        public void ScreenFromLoadedScene_Wins()
        {
            var host = new HostStub();
            host.Scene = GestureDemo.Scene;
            host.Assumed = GestureDemo.Scene;

            Assert.Same(GestureDemo.Scene, new GesturePlaneResolver(host).GestureScreenPlane());
        }

        /// <summary>Живой запуск без настроенного экрана (S120, T110d): экран по предположению.</summary>
        [Fact]
        public void AssumedScreen_OnLiveRun_WithoutSceneScreen()
        {
            var host = new HostStub();
            host.Assumed = GestureDemo.Scene;

            Assert.Same(GestureDemo.Scene, new GesturePlaneResolver(host).GestureScreenPlane());
        }

        /// <summary>Регрессия без сенсора (решение по T109li): курсор по демо-сцене, не по
        /// файлу сцены — детерминированность шагов.</summary>
        [Fact]
        public void DemoScene_WithoutSensor_InRegression()
        {
            var host = new HostStub();
            host.NoSensor = true;
            host.Regress = "demo";

            Assert.Same(GestureDemo.Scene, new GesturePlaneResolver(host).GestureScreenPlane());
        }

        /// <summary>Подавление слоя жеста (S120, T109u): плоскости нет вовсе, курсора нет —
        /// и сцена, и демо-подмена спрятаны.</summary>
        [Fact]
        public void Suppression_GivesNoPlane_EvenWithScene()
        {
            var host = new HostStub();
            host.Suppressed = true;
            host.Scene = GestureDemo.Scene;
            host.NoSensor = true;
            host.Regress = "demo";

            Assert.Null(new GesturePlaneResolver(host).GestureScreenPlane());
        }
    }
}
