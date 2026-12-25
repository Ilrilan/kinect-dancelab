using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SceneCheckFeatureTests
    {
        /// <summary>Факт 8: «Сохранить» без выбранного — сцена и вид не меняются (S117, S133).</summary>
        [Fact]
        public void ApplySceneParamsSave_NothingSelected_DoesNothing()
        {
            Run((feature, view, host) =>
            {
                feature.ApplySceneParamsSave();
                Assert.Empty(view.Calls);
                Assert.Equal(0, host.SceneWrites);
            });
        }

        /// <summary>Факт 9: выбранная ступень диагонали пишется в сцену (S117, T109t1).</summary>
        [Fact]
        public void ApplySceneParamsSave_DiagonalSelected_WritesDiagonal()
        {
            Run((feature, view, host) =>
            {
                view.SelectedDiagonalStepValue = 65.0;
                feature.ApplySceneParamsSave();
                Assert.Equal(65.0, host.SceneValue.DiagonalIn);
                Assert.Empty(view.Calls); // ветка высоты не шла: измерение не показывается
                Assert.Equal(1, host.SceneWrites);
            });
        }

        /// <summary>Факт 10: внесённая высота становится высотой пола сцены, наклон и крен от
        /// сенсора; измерение показывается «рядом» (S133).</summary>
        [Fact]
        public void ApplySceneParamsSave_ManualHeight_WritesHeightAndFloor()
        {
            Run((feature, view, host) =>
            {
                host.SceneValue = SceneSettings.Empty.WithFloor(new FloorInfo(1.2, 5.0, 3.0));
                view.SelectedSensorHeightStepValue = 1.4;
                feature.ApplySceneParamsSave();
                Assert.Equal(1.4, host.SceneValue.SensorHeightManualM);
                Assert.Equal(new FloorInfo(1.4, 5.0, 3.0), host.SceneValue.Floor); // высота внесённая, наклон и крен прежние
                Assert.Equal(2, host.SceneWrites); // WithSensorHeightManual и WithFloor — две записи, как в коде
                Assert.Contains(view.Calls, c => c.StartsWith("SetMeasuredSensorHeight ")); // измерение NaN для «рядом»
            });
        }

        /// <summary>Факт 11: «по сенсору» — полу возвращается измеренная высота, наклон и крен
        /// прежние; внесённой высоты больше нет (S133).</summary>
        [Fact]
        public void ApplySceneParamsSave_BySensor_RestoresMeasuredHeight()
        {
            Run((feature, view, host) =>
            {
                host.SceneValue = SceneSettings.Empty.WithFloor(new FloorInfo(1.2, 5.0, 3.0));
                host.MeasuredFloorHeightMValue = 1.3;
                view.SelectedSensorHeightBySensorValue = true; // ступень не выбрана
                feature.ApplySceneParamsSave();
                Assert.False(host.SceneValue.SensorHeightManualM.HasValue);
                Assert.Equal(new FloorInfo(1.3, 5.0, 3.0), host.SceneValue.Floor);
                Assert.Contains(view.Calls, c => c == "SetMeasuredSensorHeight 1.3");
            });
        }
    }
}
