// T111f8sl11: проверка расчёта пола сцены, вынесенного из SceneFeature в SceneFloorEstimator:
// минимум валидных лодыжек и дедуп по времени кадра (S15, T17), готовность после 30 значений,
// приём сырого пола трекера и запись измеренной высоты (S133), сдвиг на внесённую высоту
// сенсора, запасной пол по лодыжкам, строка HUD и сброс при сбросе калибровки тела.
// WPF у расчёта нет: вид не трогается, STA не нужен; окно — заглушка StubSceneHost
// из SceneFeatureTests.cs (тот же проект тестов).

using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Расчёт пола сцены без окна (T111f8sl11).</summary>
    public class SceneFloorEstimatorTests
    {
        private static ReconstructedPose Pose(params (string Name, double Y)[] joints)
        {
            var list = new List<ReconstructedJoint>();
            foreach (var (name, y) in joints)
            {
                list.Add(new ReconstructedJoint(name, 0, y, 0, JointOrigin.Measured, 1.0));
            }

            return new ReconstructedPose(0, list);
        }

        private static void PushAnkleSamples(SceneFloorEstimator estimator, int count)
        {
            for (var i = 0; i < count; i++)
            {
                estimator.CollectFloorSample(Pose(("AnkleLeft", 1.0 + 0.1 * i)), 1000 + i);
            }
        }

        [Fact]
        public void CollectFloorSample_TakesMinValidAnkleAndDedupsByFrameTime()
        {
            var estimator = new SceneFloorEstimator(new StubSceneHost());
            var pose = Pose(("AnkleLeft", 1.0), ("AnkleRight", 1.2));
            estimator.CollectFloorSample(pose, 100);
            estimator.CollectFloorSample(pose, 100); // тот же кадр: дедуп по времени (T17)
            Assert.Single(estimator.FloorAnkleHeightsForChecks);
            Assert.Equal(1.0, estimator.FloorAnkleHeightsForChecks[0]); // минимум валидных лодыжек (S15)
            estimator.CollectFloorSample(Pose(("SpineBase", 0.5)), 200); // лодыжек нет — учтено только время кадра
            Assert.Single(estimator.FloorAnkleHeightsForChecks);
            Assert.Equal(200, estimator.LastFloorSampleUsForChecks);
        }

        [Fact]
        public void RecalcFloor_ReadyOnlyAfterMinSamples()
        {
            var estimator = new SceneFloorEstimator(new StubSceneHost());
            PushAnkleSamples(estimator, 29); // меньше FloorMinSamples (30)
            estimator.RecalcFloor();
            Assert.False(estimator.AnkleReadyForChecks);
            Assert.Equal(0, estimator.AnkleFloorYmForChecks);
            PushAnkleSamples(estimator, 1);
            estimator.RecalcFloor();
            Assert.True(estimator.AnkleReadyForChecks);
            Assert.Equal(1.0, estimator.AnkleFloorYmForChecks); // 2-й перцентиль окна из 30 = минимум (S15)
        }

        [Fact]
        public void TrackFloorYAndClearRawFloor_SwitchRawFloor()
        {
            var estimator = new SceneFloorEstimator(new StubSceneHost());
            estimator.TrackFloorY(new SkeletonFrame(1, 0, Array.Empty<TrackedUser>(), null, -1.25));
            Assert.Equal(-1.25, estimator.RawFloorYForChecks); // пол с первоисточника кадра (T17)
            estimator.ClearRawFloor(); // сенсор остановлен (StopAsync, StopNow)
            Assert.Null(estimator.RawFloorYForChecks);
        }

        [Fact]
        public void UpdateFloor_TrackerFloorAcceptedImmediatelyAndWritesMeasuredHeight()
        {
            var host = new StubSceneHost();
            var estimator = new SceneFloorEstimator(host);
            estimator.TrackFloorY(new SkeletonFrame(1, 0, Array.Empty<TrackedUser>(), null, -1.25));
            estimator.UpdateFloor();
            Assert.Equal(FloorSource.Tracker, estimator.FloorSourceForChecks);
            Assert.Equal(1.25, host.MeasuredFloorHeightMValue, 10); // измеренная высота под камерой (S133)
            Assert.Equal(-1.25, estimator.FloorYmForChecks, 10); // первое валидное значение — сразу, без сглаживания (T17)
            Assert.Equal(-1.25, estimator.FloorYm, 10); // то же значение читает фича для окна
        }

        [Fact]
        public void UpdateFloor_ShiftsByManualSensorHeight()
        {
            var host = new StubSceneHost();
            host.SceneValue = SceneSettings.Empty.WithSensorHeightManual(2.0); // внесено рулеткой (S133)
            var estimator = new SceneFloorEstimator(host);
            estimator.TrackFloorY(new SkeletonFrame(1, 0, Array.Empty<TrackedUser>(), null, -1.25));
            estimator.UpdateFloor();
            Assert.Equal(-2.0, estimator.FloorYmForChecks, 10); // сдвиг на разницу измеренной и внесённой
        }

        [Fact]
        public void UpdateFloor_AnkleFallbackWhenNoTrackerFloor()
        {
            var estimator = new SceneFloorEstimator(new StubSceneHost());
            PushAnkleSamples(estimator, 30);
            estimator.RecalcFloor();
            estimator.UpdateFloor(); // сырой пол трекера не приходил
            Assert.Equal(FloorSource.Ankles, estimator.FloorSourceForChecks);
            Assert.Equal(estimator.AnkleFloorYmForChecks, estimator.FloorYmForChecks, 10);
        }

        [Fact]
        public void FloorHudLine_ReportsSource()
        {
            var estimator = new SceneFloorEstimator(new StubSceneHost());
            var inv = CultureInfo.InvariantCulture;
            Assert.Equal("пол: оцениваю", estimator.FloorHudLine(inv));
            estimator.FloorSourceForChecks = FloorSource.Tracker;
            estimator.FloorYmForChecks = -1.25;
            Assert.Equal("пол: -1.25 м (kinect)", estimator.FloorHudLine(inv));
            estimator.FloorSourceForChecks = FloorSource.Ankles;
            estimator.FloorYmForChecks = 1.0;
            Assert.Equal("пол: 1.00 м (лодыжки)", estimator.FloorHudLine(inv));
        }

        [Fact]
        public void ResetFloor_ClearsState()
        {
            var estimator = new SceneFloorEstimator(new StubSceneHost());
            estimator.TrackFloorY(new SkeletonFrame(1, 0, Array.Empty<TrackedUser>(), null, -1.25));
            PushAnkleSamples(estimator, 5);
            estimator.ResetFloor(); // сброс калибровки тела зовёт сцену
            Assert.Null(estimator.RawFloorYForChecks);
            Assert.Empty(estimator.FloorAnkleHeightsForChecks);
            Assert.Equal(-1, estimator.LastFloorSampleUsForChecks);
            Assert.Equal(FloorSource.Estimating, estimator.FloorSourceForChecks);
            Assert.Equal(0, estimator.FloorYmForChecks);
        }
    }
}
