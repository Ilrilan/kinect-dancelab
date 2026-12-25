using System.Collections.Generic;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты чистых расчётов параметров сцены (T111f8sl20, SceneParamsCalc):
    /// демо-образец сцены и применение выбранных ступеней; записи сцены собирает список.</summary>
    public class SceneParamsCalcTests
    {
        /// <summary>Факт 1: ничего не выбрано — записей сцены нет, показа нет (S117, S133).</summary>
        [Fact]
        public void Apply_NothingSelected_NoWrites()
        {
            var writes = new List<SceneSettings>();
            var (shown, changed) = SceneParamsCalc.Apply(
                SceneSettings.Empty, null, null, false, double.NaN, writes.Add);
            Assert.False(changed);
            Assert.False(shown.HasValue);
            Assert.Empty(writes);
        }

        /// <summary>Факт 2: выбранная ступень диагонали пишется одной записью, ветка высоты
        /// не шла — показа нет (S117, T109t1).</summary>
        [Fact]
        public void Apply_DiagonalSelected_WritesDiagonalOnce()
        {
            var writes = new List<SceneSettings>();
            var (shown, changed) = SceneParamsCalc.Apply(
                SceneSettings.Empty, 65.0, null, false, double.NaN, writes.Add);
            Assert.True(changed);
            Assert.False(shown.HasValue);
            Assert.Single(writes);
            Assert.Equal(65.0, writes[0].DiagonalIn);
        }

        /// <summary>Факт 3: внесённая высота становится высотой пола сцены, наклон и крен от
        /// сенсора; две записи, как в коде; измерение подаётся на показ даже без измерения (S133).</summary>
        [Fact]
        public void Apply_ManualHeight_WritesHeightAndFloor()
        {
            var writes = new List<SceneSettings>();
            var scene = SceneSettings.Empty.WithFloor(new FloorInfo(1.2, 5.0, 3.0));
            var (shown, changed) = SceneParamsCalc.Apply(
                scene, null, 1.4, false, double.NaN, writes.Add);
            Assert.True(changed);
            Assert.True(shown.HasValue); // подаётся виду и без измерения (NaN)
            Assert.Equal(2, writes.Count); // WithSensorHeightManual и WithFloor — две записи, как в коде
            Assert.Equal(1.4, writes[1].SensorHeightManualM);
            Assert.Equal(new FloorInfo(1.4, 5.0, 3.0), writes[1].Floor);
        }

        /// <summary>Факт 4: «по сенсору» — полу возвращается измеренная высота, наклон и крен
        /// прежние; внесённой высоты больше нет; измерение идёт на показ (S133).</summary>
        [Fact]
        public void Apply_BySensor_RestoresMeasuredHeight()
        {
            var writes = new List<SceneSettings>();
            var scene = SceneSettings.Empty.WithFloor(new FloorInfo(1.2, 5.0, 3.0));
            var (shown, changed) = SceneParamsCalc.Apply(
                scene, null, null, true, 1.3, writes.Add);
            Assert.True(changed);
            Assert.Equal(1.3, shown!.Value, 9);
            Assert.Equal(3, writes.Count); // высота, пол от сенсора, возврат измеренной высоты
            Assert.False(writes[2].SensorHeightManualM.HasValue);
            Assert.Equal(new FloorInfo(1.3, 5.0, 3.0), writes[2].Floor);
        }

        /// <summary>Факт 5: демо-образец «Параметров сцены» — экран 65 дюймов, пол 1,2 м,
        /// направление 0 и точка (0; 0,95; 0), проверка 0,05 м (trial-scene S119, T109t1).</summary>
        [Fact]
        public void Demo_HasDemoFixture()
        {
            var scene = SceneParamsCalc.Demo();
            Assert.NotNull(scene.Screen);
            Assert.Equal(65.0, scene.DiagonalIn);
            Assert.Equal(new FloorInfo(1.2, 0.0, 0.0), scene.Floor);
            Assert.Equal(0.0, scene.FacingDeg, 9);
            Assert.Equal(0.95, scene.PlayerStart!.Value.Y, 9);
            Assert.Equal(0.05, scene.CheckErrorM, 9);
        }
    }
}
