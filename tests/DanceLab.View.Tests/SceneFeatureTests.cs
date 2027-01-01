// T111f5b: безоконная проверка фичи «3D сцена и пол» (specs/player/architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», шаг 6): фича с подставными поверхностями —
// заглушки ISceneView и ISceneHost; после вызова метода фичи операции вида получили
// ожидаемый показ, а общие поля пола окна (живут в заглушке окна) изменились как в
// сегодняшнем коде. С T112s-c7 слои сцены — заглушки ISceneLayerView, текст статистики
// и надпись «нет сенсора» — две операции заглушки ISceneView: элементов WPF нет,
// StaRunner не нужен. Методы с устройствами без окна не проверяются: UpdateScene при
// запущенной сессии (нужна живая сессия сенсора PlayerSession) — проверен только путь
// «сенсор не запущен»; медиа и таймеров у фичи нет.

using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.View;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Заглушка слоя сцены (ISceneLayerView, T112s-c7): операции показа пишут
    /// вызовы, идентификатор трекера — свойство; элемента WPF нет.</summary>
    internal sealed class StubSceneLayer : ISceneLayerView
    {
        public string TrackerId { get; set; } = "";
        public int SetUsersCalls;
        public int LastUsersCount = -1;
        public int SetFloorCalls;

        public void SetUsers(IReadOnlyList<(int id, ReconstructedPose pose)> newUsers)
        {
            SetUsersCalls++;
            LastUsersCount = newUsers.Count;
        }

        public void SetFloor(double floorMeters, bool ready) => SetFloorCalls++;
    }

    /// <summary>Заглушка вида сцены (ISceneView, T112s-c7): два слоя-заглушки, текст
    /// статистики и флаг надписи «нет сенсора» — поля; элемента WPF нет.</summary>
    internal sealed class StubSceneView : ISceneView
    {
        public readonly StubSceneLayer FrontLayer = new StubSceneLayer();
        public readonly StubSceneLayer TopLayer = new StubSceneLayer();
        public ISceneLayerView SceneFront => FrontLayer;
        public ISceneLayerView SceneTop => TopLayer;
        public string StatsText = string.Empty;
        public bool NoSensorVisible;

        public void SetSceneStats(string text) => StatsText = text;

        public void ShowNoSensor(bool visible) => NoSensorVisible = visible;
    }

    /// <summary>Заглушка окна: состояние пола с T111f8aa хранит сама фича (свойства ForChecks);
    /// сессия — null (без сенсора).</summary>
    internal sealed class StubSceneHost : ISceneHost
    {
        public double MeasuredFloorHeightMValue = double.NaN;
        public SceneSettings SceneValue = SceneSettings.Empty;
        public int TickValue;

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
            var host = new StubSceneHost();
            var view = new StubSceneView();
            action(new SceneFeature(host, view), host, view);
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
                Assert.Single(feature.FloorAnkleHeightsForChecks);
                Assert.Equal(1.0, feature.FloorAnkleHeightsForChecks[0]); // минимум валидных лодыжек (S15)
                feature.CollectFloorSample(pose, 200); // новый кадр: дописан
                Assert.Equal(2, feature.FloorAnkleHeightsForChecks.Count);
                Assert.Equal(200, feature.LastFloorSampleUsForChecks);
            });
        }

        [Fact]
        public void CollectFloorSample_PoseWithoutAnklesAddsNothing()
        {
            Run((feature, host, _) =>
            {
                feature.CollectFloorSample(Pose(("SpineBase", 1.0)), 100); // лодыжек нет — сэмпла нет
                Assert.Empty(feature.FloorAnkleHeightsForChecks);
                Assert.Equal(100, feature.LastFloorSampleUsForChecks); // время кадра учтено до разбора позы
            });
        }

        [Fact]
        public void RecalcFloor_ReadyOnlyAfterMinSamples()
        {
            Run((feature, host, _) =>
            {
                PushAnkleSamples(feature, host, 29); // меньше FloorMinSamples (30)
                feature.RecalcFloor();
                Assert.False(feature.AnkleReadyForChecks);
                Assert.Equal(0, feature.AnkleFloorYmForChecks);
                PushAnkleSamples(feature, host, 1);
                feature.RecalcFloor();
                Assert.True(feature.AnkleReadyForChecks);
                Assert.Equal(1.0, feature.AnkleFloorYmForChecks); // 2-й перцентиль окна из 30 = минимум (S15)
            });
        }

        [Fact]
        public void UpdateFloor_TrackerFloorAcceptedImmediately()
        {
            Run((feature, host, _) =>
            {
                feature.TrackFloorY(new SkeletonFrame(1, 0, Array.Empty<TrackedUser>(), null, -1.25));
                feature.UpdateFloor();
                Assert.Equal(FloorSource.Tracker, feature.FloorSourceForChecks);
                Assert.Equal(1.25, host.MeasuredFloorHeightM, 10); // измеренная высота под камерой (S133)
                Assert.Equal(-1.25, feature.FloorYmForChecks, 10); // первое валидное значение — сразу, без сглаживания (T17)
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
                Assert.Equal(-2.0, feature.FloorYmForChecks, 10); // сдвиг на разницу измеренной и внесённой (1.25 - 2.0)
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
                Assert.Equal(FloorSource.Ankles, feature.FloorSourceForChecks);
                Assert.Equal(feature.AnkleFloorYmForChecks, feature.FloorYmForChecks, 10);
            });
        }

        [Fact]
        public void FloorHudLine_ReportsSource()
        {
            Run((feature, host, _) =>
            {
                var inv = CultureInfo.InvariantCulture;
                Assert.Equal("пол: оцениваю", feature.FloorHudLine(inv));
                feature.FloorSourceForChecks = FloorSource.Tracker;
                feature.FloorYmForChecks = -1.25;
                Assert.Equal("пол: -1.25 м (kinect)", feature.FloorHudLine(inv));
                feature.FloorSourceForChecks = FloorSource.Ankles;
                feature.FloorYmForChecks = 1.0;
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
                Assert.Equal(1, view.FrontLayer.SetUsersCalls); // скелеты людей — в оба слоя (S16)
                Assert.Equal(1, view.TopLayer.SetUsersCalls);
                Assert.Equal(0, view.FrontLayer.LastUsersCount); // сессии нет — людей нет
                Assert.Equal(1, view.FrontLayer.SetFloorCalls); // пол — только слою спереди
                Assert.Equal(0, view.TopLayer.SetFloorCalls);
                Assert.Contains("людей в кадре: 0", view.StatsText);
                Assert.Contains("пол: оцениваю", view.StatsText);
                Assert.True(view.NoSensorVisible); // надпись «сенсор не запущен» показана
            });
        }

        [Fact]
        public void UpdateScene_StatsRefreshEverySixthTick()
        {
            Run((feature, host, view) =>
            {
                host.TickValue = 1; // не шестой тик: HUD не переписывается
                feature.UpdateScene();
                Assert.Equal(string.Empty, view.StatsText);
                host.TickValue = 6;
                feature.UpdateScene();
                Assert.Contains("скелет: 0.0 fps", view.StatsText);
                Assert.True(view.NoSensorVisible); // сессии нет — надпись показана (S16)
            });
        }
    }
}
