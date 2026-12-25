// T111f8sl29: тесты сущности записи сцены в файл этого запуска (SceneCheckSceneStore):
// пустой путь, запись файла с показом вида, сохранение прежней версии при второй записи.
// Временные файлы создаются и удаляются внутри факта.

using System;
using System.IO;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты SceneCheckSceneStore (T111f8sl29): запись сцены на временных файлах;
    /// сцена и путь файла — через заглушку окна.</summary>
    public class SceneCheckSceneStoreTests
    {
        /// <summary>Заглушки и сущность записи в одном сборе (T111f8sl29).</summary>
        private static (SceneCheckSceneStore Store, StubSceneCheckView View, StubSceneCheckHost Host) MakeStore()
        {
            var host = new StubSceneCheckHost();
            var view = new StubSceneCheckView();
            var store = new SceneCheckSceneStore(host, view, null);
            return (store, view, host);
        }

        /// <summary>Временный путь файла сцены для факта.</summary>
        private static string TempScenePath()
        {
            return Path.Combine(Path.GetTempPath(), "sl29-scenecheck-" + Guid.NewGuid().ToString("N") + ".json");
        }

        /// <summary>Факт: пустой путь файла сцены — сохранение не делает ничего (S110).</summary>
        [Fact]
        public void SaveScene_EmptyPath_DoesNothing()
        {
            var (store, view, host) = MakeStore();
            host.ScenePathValue = string.Empty;
            store.SaveScene();
            Assert.Empty(view.Calls);
            Assert.Equal(0, host.SceneWrites);
        }

        /// <summary>Факт: запись сцены пишет файл и показывает сцену на параметрах (S110, S117, T109t1).</summary>
        [Fact]
        public void SaveScene_WritesFile_AndShowsScene()
        {
            var (store, view, host) = MakeStore();
            var path = TempScenePath();
            try
            {
                host.ScenePathValue = path;
                host.SceneValue = SceneSettings.Empty;
                store.SaveScene();
                Assert.True(File.Exists(path));
                Assert.Contains("SetScene", view.Calls);
            }
            finally
            {
                File.Delete(path);
            }
        }

        /// <summary>Факт: вторая запись сохраняет прежнюю версию как историю (S110, T109s).</summary>
        [Fact]
        public void SaveScene_SecondCall_KeepsPreviousVersion()
        {
            var (store, view, host) = MakeStore();
            var path = TempScenePath();
            try
            {
                host.ScenePathValue = path;
                host.SceneValue = SceneSettings.Empty;
                store.SaveScene();
                store.SaveScene();
                var loaded = SceneStore.Load(path);
                Assert.True(loaded.Versions.Count == 2, "прежние сцены копятся в историях версий (S110, T109s)");
                Assert.All(loaded.Versions, v => Assert.Equal(host.SceneValue.DiagonalIn, v.DiagonalIn, 9));
                Assert.Equal(host.SceneValue.DiagonalIn, loaded.Current.DiagonalIn, 9);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
