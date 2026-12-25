// T111f8sl29: тесты сущности состояния быстрой проверки сцены (SceneCheckState):
// константы точек, допуска и срока итога и свежие значения полей. Без окна и сенсора.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты SceneCheckState (T111f8sl29): данные члена, методы шага — в тестах
    /// SceneCheckRunnerTests и SceneCheckFinishTests.</summary>
    public class SceneCheckStateTests
    {
        /// <summary>Факт: три точки проверки на ожидаемых долях макета (S114, T109s).</summary>
        [Fact]
        public void SceneCheckPoints_ThreePoints_AtExpectedFractions()
        {
            var points = SceneCheckState.SceneCheckPoints;
            Assert.Equal(3, points.Length);
            Assert.Equal(0.25, points[0].U, 9);
            Assert.Equal(0.75, points[0].V, 9);
            Assert.Equal(0.75, points[1].U, 9);
            Assert.Equal(0.25, points[1].V, 9);
            Assert.Equal(0.5, points[2].U, 9);
            Assert.Equal(0.5, points[2].V, 9);
        }

        /// <summary>Факт: допуск средней ошибки — 0,1 метра (S114, на глаз).</summary>
        [Fact]
        public void SceneCheckTolM_IsTenCentimeters()
        {
            Assert.Equal(0.10, SceneCheckState.SceneCheckTolM, 9);
        }

        /// <summary>Факт: итог простоя стоит три секунды, потом меню само (S126, T110ac).</summary>
        [Fact]
        public void SceneCheckDoneSec_IsThreeSeconds()
        {
            Assert.Equal(3.0, SceneCheckState.SceneCheckDoneSec, 9);
        }

        /// <summary>Факт: свежее состояние — проверка не идёт, точка первая, признак «выше
        /// допуска» сброшен (S114).</summary>
        [Fact]
        public void FreshState_IsNotActive_AtFirstPoint_WithoutFailure()
        {
            var state = new SceneCheckState();
            Assert.False(state.sceneCheckActive);
            Assert.Equal(0, state.sceneCheckIndex);
            Assert.False(state.sceneCheckFailed);
        }

        /// <summary>Факт: свежее состояние — итога нет (срок −1), часы на нуле (S126, T110ac).</summary>
        [Fact]
        public void FreshState_DoneUntilDisabled_ClockZero()
        {
            var state = new SceneCheckState();
            Assert.Equal(-1.0, state.sceneCheckDoneUntil, 9);
            Assert.Equal(0.0, state.sceneCheckClock, 9);
        }

        /// <summary>Факт: ошибки точек — массив длиной по числу точек, заполнен нулями (S114).</summary>
        [Fact]
        public void FreshState_ErrorsCleared_PerPointsLength()
        {
            var state = new SceneCheckState();
            Assert.Equal(SceneCheckState.SceneCheckPoints.Length, state.sceneCheckErrors.Length);
            Assert.All(state.sceneCheckErrors, e => Assert.Equal(0.0, e, 9));
        }
    }
}
