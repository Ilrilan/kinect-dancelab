// Тесты признака данных сцены (S117, T109t1): пустое состояние хранилища таблицы не имеет.
// Вынесено вместе с типом SceneParamsKnown (T111f8sl28); окно не создаётся.

using System;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneParamsKnownTests
    {
        [Fact]
        public void EmptySceneHasNoData()
        {
            Assert.False(SceneParamsKnown.HasData(SceneSettings.Empty));
        }

        [Fact]
        public void FloorMakesSceneKnown()
        {
            var data = new SceneSettings(0.0, null, new FloorInfo(1.20, 1.0, 2.0),
                double.NaN, null, double.NaN, null, null);
            Assert.True(SceneParamsKnown.HasData(data));
        }

        [Fact]
        public void PlayerStartMakesSceneKnown()
        {
            var data = new SceneSettings(0.0, null, null, double.NaN,
                new Vec3(0.3, 0.1, 0.4), double.NaN, null, null);
            Assert.True(SceneParamsKnown.HasData(data));
        }

        [Fact]
        public void ManualHeightMakesSceneKnown()
        {
            var data = new SceneSettings(0.0, null, null, double.NaN, null,
                double.NaN, null, null, null, 1.23);
            Assert.True(SceneParamsKnown.HasData(data));
        }
    }
}
