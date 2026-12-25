// MainWindow.Scene3d.cs — 3D сцена и пол: пересылки области в SceneFeature (шаблон выноса
// фичи, шаг 5) и явные реализации поверхностей ISceneView/ISceneHost: элементы живой сцены
// (sceneFront, sceneTop, sceneStats, sceneNoSensor) живут у подвида sensorPanel (T111f8mw4),
// общие поля пола остаются полями окна.
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window, ISceneHost, ISceneView
    {
        private SceneFeature? _sceneFeature;

        /// <summary>Фича «3D сцена и пол» (T111f5b): создаётся лениво, при первом обращении из
        /// пересылок. Элементы сцены и общие поля пола — поля окна, поэтому окно реализует обе
        /// поверхности и передаётся фиче дважды (host и view).</summary>
        internal SceneFeature sceneFeature => _sceneFeature ??= new SceneFeature(this, this); // internal: читатели напрямую (T111f8mw7)

        // --- Пересылки: методы зовутся из других областей окна (Capture, Startup; шаблон, шаг 5) ---
        private void RecalcFloor() => sceneFeature.RecalcFloor();
        private void TrackFloorY(SkeletonFrame f) => sceneFeature.TrackFloorY(f);
        private void UpdateFloor() => sceneFeature.UpdateFloor();
        private void UpdateScene() => sceneFeature.UpdateScene();

        // --- Поверхности: показ живой сцены (ISceneView) и члены окна вне области (ISceneHost),
        // которые перенесённый код зовёт по именам; закрытые члены окна остаются закрытыми. ---
        SceneCanvas ISceneView.SceneFront => sensorPanel.SceneFront;
        SceneCanvas ISceneView.SceneTop => sensorPanel.SceneTop;
        TextBlock ISceneView.SceneStats => sensorPanel.SceneStats;
        TextBlock ISceneView.SceneNoSensor => sensorPanel.SceneNoSensor;

        double ISceneHost.MeasuredFloorHeightM { get => measuredFloorHeightM; set => measuredFloorHeightM = value; }
        SceneSettings ISceneHost.Scene => scene;
        PlayerSession? ISceneHost.Session => session;
        int ISceneHost.Tick => tick;
        int ISceneHost.NearestUserId(SkeletonFrame frame, string trackerId) => NearestUserId(frame, trackerId);
    }
}
