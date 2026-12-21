// T111f5b: безоконная проверка фичи «3D сцена и пол» (specs/player/trial-architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», шаг 6): фича с подставными поверхностями — заглушки
// ISceneView и ISceneHost; после вызова метода фичи элементы вида получили ожидаемый показ,
// а общие поля пола окна (живут в заглушке окна) изменились как в сегодняшнем коде.
// Методы с устройствами без окна не проверяются: UpdateScene при запущенной сессии (нужна
// живая сессия сенсора PlayerSession) — проверен только путь «сенсор не запущен»; медиа и
// таймеров у фичи нет. Фича создаётся и вызывается в одном STA-потоке StaRunner (владение
// WPF: SceneCanvas и TextBlock), окно не создаётся.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.View;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Заглушка вида: живые элементы сцены, как в окне; фича показывает через ISceneView.</summary>
    internal sealed class StubSceneView : ISceneView
    {
        public SceneCanvas SceneFrontValue = null!;
        public SceneCanvas SceneTopValue = null!;
        public TextBlock SceneStatsValue = null!;
        public TextBlock SceneNoSensorValue = null!;

        public void SetupWpf()
        {
            SceneFrontValue = new SceneCanvas(false, "вид спереди (x, y)");
            SceneTopValue = new SceneCanvas(true, "вид сверху (x, z)");
            SceneStatsValue = new TextBlock();
            SceneNoSensorValue = new TextBlock { Visibility = Visibility.Collapsed };
        }

        public SceneCanvas SceneFront => SceneFrontValue;
        public SceneCanvas SceneTop => SceneTopValue;
        public TextBlock SceneStats => SceneStatsValue;
        public TextBlock SceneNoSensor => SceneNoSensorValue;
    }

    /// <summary>Заглушка окна: общие поля пола хранят простые поля; сессия — null (без сенсора).</summary>
    internal sealed class StubSceneHost : ISceneHost
    {
        public long LastFloorSampleUsValue = -1;
        public List<double> FloorAnkleHeightsValue = new List<double>();
        public bool AnkleReadyValue;
        public double AnkleFloorYmValue;
        public readonly object FloorYSyncValue = new object();
        public double? RawFloorYValue;
        public FloorSource FloorSourceValue = FloorSource.Estimating;
        public double FloorYmValue;
        public double MeasuredFloorHeightMValue = double.NaN;
        public SceneSettings SceneValue = SceneSettings.Empty;
        public int TickValue;

        public long LastFloorSampleUs { get => LastFloorSampleUsValue; set => LastFloorSampleUsValue = value; }
        public List<double> FloorAnkleHeights => FloorAnkleHeightsValue;
        public bool AnkleReady { get => AnkleReadyValue; set => AnkleReadyValue = value; }
        public double AnkleFloorYm { get => AnkleFloorYmValue; set => AnkleFloorYmValue = value; }
        public object FloorYSync => FloorYSyncValue;
        public double? RawFloorY { get => RawFloorYValue; set => RawFloorYValue = value; }
        public FloorSource FloorSource { get => FloorSourceValue; set => FloorSourceValue = value; }
        public double FloorYm { get => FloorYmValue; set => FloorYmValue = value; }
        public double MeasuredFloorHeightM { get => MeasuredFloorHeightMValue; set => MeasuredFloorHeightMValue = value; }
        public SceneSettings Scene => SceneValue;
        public PlayerSession? Session => null; // сессия сенсора — устройство, без окна не создаётся
        public int Tick => TickValue;
        public int NearestUserId(SkeletonFrame frame, string trackerId) => -1;
    }

    /// <summary>Фича «3D сцена и пол» без окна (T111f5b): расчёт пола (S15, T17, S133) и показ
    /// живой сцены без сессии (S16).</summary>
    public class SceneFeatureTests
    {
        private static void Run(Action<SceneFeature, StubSceneHost, StubSceneView> action)
        {
            StaRunner.Run(() =>
            {
                var host = new StubSceneHost();
                var view = new StubSceneView();
                view.SetupWpf();
                action(new SceneFeature(host, view), host, view);
            });
        }

        /// <summary>Поза с суставами на оси Y (высоты лодыжек для пола).</summary>
        private static ReconstructedPose Pose(params (string Name, double Y)[] joints)
        {
            var list = new List<ReconstructedJoint>();
            foreach (var (name, y) in joints)
            {
                list.Add(new ReconstructedJoint(name, 0, y, 0, JointOrigin.Measured, 1.0));
            }

            return new ReconstructedPose(0, list);
        }

        private static void PushAnkleSamples(SceneFeature feature, StubSceneHost host, int count)
        {
            for (var i = 0; i < count; i++)
            {
                feature.CollectFloorSample(Pose(("AnkleLeft", 1.0 + 0.1 * i)), 1000 + i);
            }
        }

        [Fact]
        public void CollectFloorSample_DeduplicatesByDeviceTimeUs()
        {
            Run((feature, host, _) =>
            {
                var pose = Pose(("AnkleLeft", 1.0), ("AnkleRight", 1.2));
                feature.CollectFloorSample(pose, 100);
                feature.CollectFloorSample(pose, 100); // тот же кадр: дедуп по времени (T17)
                Assert.Single(host.FloorAnkleHeights);
                Assert.Equal(1.0, host.FloorAnkleHeights[0]); // минимум валидных лодыжек (S15)
                feature.CollectFloorSample(pose, 200); // новый кадр: дописан
                Assert.Equal(2, host.FloorAnkleHeights.Count);
                Assert.Equal(200, host.LastFloorSampleUs);
            });
        }

        [Fact]
        public void CollectFloorSample_PoseWithoutAnklesAddsNothing()
        {
            Run((feature, host, _) =>
            {
                feature.CollectFloorSample(Pose(("SpineBase", 1.0)), 100); // лодыжек нет — сэмпла нет
                Assert.Empty(host.FloorAnkleHeights);
                Assert.Equal(100, host.LastFloorSampleUs); // время кадра учтено до разбора позы
            });
        }

        [Fact]
        public void RecalcFloor_ReadyOnlyAfterMinSamples()
        {
            Run((feature, host, _) =>
            {
                PushAnkleSamples(feature, host, 29); // меньше FloorMinSamples (30)
                feature.RecalcFloor();
                Assert.False(host.AnkleReady);
                Assert.Equal(0, host.AnkleFloorYm);
                PushAnkleSamples(feature, host, 1);
                feature.RecalcFloor();
                Assert.True(host.AnkleReady);
                Assert.Equal(1.0, host.AnkleFloorYm); // 2-й перцентиль окна из 30 = минимум (S15)
            });
        }

        [Fact]
        public void UpdateFloor_TrackerFloorAcceptedImmediately()
        {
            Run((feature, host, _) =>
            {
                feature.TrackFloorY(new SkeletonFrame(1, 0, Array.Empty<TrackedUser>(), null, -1.25));
                feature.UpdateFloor();
                Assert.Equal(FloorSource.Tracker, host.FloorSource);
                Assert.Equal(1.25, host.MeasuredFloorHeightM, 10); // измеренная высота под камерой (S133)
                Assert.Equal(-1.25, host.FloorYm, 10); // первое валидное значение — сразу, без сглаживания (T17)
            });
        }

        [Fact]
        public void UpdateFloor_ShiftsFloorByManualSensorHeight()
        {
            Run((feature, host, _) =>
            {
                host.SceneValue = SceneSettings.Empty.WithSensorHeightManual(2.0); // внесено рулеткой (S133)
                feature.TrackFloorY(new SkeletonFrame(1, 0, Array.Empty<TrackedUser>(), null, -1.25));
                feature.UpdateFloor();
                Assert.Equal(-2.0, host.FloorYm, 10); // сдвиг на разницу измеренной и внесённой (1.25 - 2.0)
            });
        }

        [Fact]
        public void UpdateFloor_AnkleFallbackWhenNoTrackerFloor()
        {
            Run((feature, host, _) =>
            {
                PushAnkleSamples(feature, host, 30);
                feature.RecalcFloor();
                feature.UpdateFloor(); // RawFloorY остался null
                Assert.Equal(FloorSource.Ankles, host.FloorSource);
                Assert.Equal(host.AnkleFloorYm, host.FloorYm, 10);
            });
        }

        [Fact]
        public void FloorHudLine_ReportsSource()
        {
            Run((feature, host, _) =>
            {
                var inv = CultureInfo.InvariantCulture;
                Assert.Equal("пол: оцениваю", feature.FloorHudLine(inv));
                host.FloorSourceValue = FloorSource.Tracker;
                host.FloorYmValue = -1.25;
                Assert.Equal("пол: -1.25 м (kinect)", feature.FloorHudLine(inv));
                host.FloorSourceValue = FloorSource.Ankles;
                host.FloorYmValue = 1.0;
                Assert.Equal("пол: 1.00 м (лодыжки)", feature.FloorHudLine(inv));
            });
        }

        [Fact]
        public void UpdateScene_WithoutSessionShowsNoSensor()
        {
            Run((feature, host, view) =>
            {
                feature.UpdateScene();
                Assert.Equal(Topology.Kinect, view.SceneFront.TrackerId); // без сессии — Kinect (S16)
                Assert.Equal(Topology.Kinect, view.SceneTop.TrackerId);
                Assert.Contains("людей в кадре: 0", view.SceneStats.Text);
                Assert.Contains("пол: оцениваю", view.SceneStats.Text);
                Assert.Equal(Visibility.Visible, view.SceneNoSensor.Visibility);
            });
        }

        [Fact]
        public void UpdateScene_StatsRefreshEverySixthTick()
        {
            Run((feature, host, view) =>
            {
                host.TickValue = 1; // не шестой тик: HUD не переписывается
                feature.UpdateScene();
                Assert.Equal(string.Empty, view.SceneStats.Text);
                host.TickValue = 6;
                feature.UpdateScene();
                Assert.Contains("скелет: 0.0 fps", view.SceneStats.Text);
            });
        }
    }
}
