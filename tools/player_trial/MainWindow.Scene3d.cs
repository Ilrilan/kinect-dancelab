// MainWindow.Scene3d.cs — 3D сцена и пол: пересылки области в SceneFeature (шаблон выноса
// фичи, шаг 5) и явные реализации поверхностей ISceneView/ISceneHost: элементы живой сцены
// (sceneFront, sceneTop, sceneStats, sceneNoSensor) и общие поля пола остаются полями окна.
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window, ISceneHost, ISceneView
    {
        private SceneFeature? _sceneFeature;

        /// <summary>Фича «3D сцена и пол» (T111f5b): создаётся лениво, при первом обращении из
        /// пересылок. Элементы сцены и общие поля пола — поля окна, поэтому окно реализует обе
        /// поверхности и передаётся фиче дважды (host и view).</summary>
        private SceneFeature sceneFeature => _sceneFeature ??= new SceneFeature(this, this);

        // --- Пересылки: методы зовутся из других областей окна (Capture, Startup, Play; шаблон, шаг 5) ---
        private void CollectFloorSample(ReconstructedPose pose, long deviceTimeUs) => sceneFeature.CollectFloorSample(pose, deviceTimeUs);
        private void RecalcFloor() => sceneFeature.RecalcFloor();
        private void TrackFloorY(SkeletonFrame f) => sceneFeature.TrackFloorY(f);
        private void UpdateFloor() => sceneFeature.UpdateFloor();
        private string FloorHudLine(CultureInfo inv) => sceneFeature.FloorHudLine(inv);
        private void UpdateScene() => sceneFeature.UpdateScene();

        // --- Поверхности: показ живой сцены (ISceneView) и члены окна вне области (ISceneHost),
        // которые перенесённый код зовёт по именам; закрытые члены окна остаются закрытыми. ---
        SceneCanvas ISceneView.SceneFront => sceneFront;
        SceneCanvas ISceneView.SceneTop => sceneTop;
        TextBlock ISceneView.SceneStats => sceneStats;
        TextBlock ISceneView.SceneNoSensor => sceneNoSensor;

        long ISceneHost.LastFloorSampleUs { get => lastFloorSampleUs; set => lastFloorSampleUs = value; }
        List<double> ISceneHost.FloorAnkleHeights => floorAnkleHeights;
        bool ISceneHost.AnkleReady { get => ankleReady; set => ankleReady = value; }
        double ISceneHost.AnkleFloorYm { get => ankleFloorYm; set => ankleFloorYm = value; }
        object ISceneHost.FloorYSync => floorYSync;
        double? ISceneHost.RawFloorY { get => rawFloorY; set => rawFloorY = value; }
        FloorSource ISceneHost.FloorSource { get => floorSource; set => floorSource = value; }
        double ISceneHost.FloorYm { get => floorYm; set => floorYm = value; }
        double ISceneHost.MeasuredFloorHeightM { get => measuredFloorHeightM; set => measuredFloorHeightM = value; }
        SceneSettings ISceneHost.Scene => scene;
        PlayerSession? ISceneHost.Session => session;
        int ISceneHost.Tick => tick;
        int ISceneHost.NearestUserId(SkeletonFrame frame, string trackerId) => NearestUserId(frame, trackerId);
    }
}
