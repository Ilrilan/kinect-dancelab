// MainWindow.SceneCheck.cs — быстрая проверка сцены: пересылки к SceneCheckFeature и поверхность окна ISceneCheckHost.
// Фича области переехала в Features/SceneCheckFeature.cs (T111f5b, specs/player/trial-architecture.md,
// шаблон выноса фичи): окно оставило пересылки методов, которые зовутся из других областей и из
// проверок (Regression/, Shots/) — вызывающий код не менялся (принцип 11), и реализует ISceneCheckHost
// явным интерфейсом, чтобы закрытые члены окна остались закрытыми и чужие файлы не правились.
using System.Windows;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window, ISceneCheckHost
    {
        private SceneCheckFeature? _sceneCheckFeature;

        /// <summary>Фича быстрой проверки сцены создаётся при первом обращении; конструктор окна не правился (шаблон выноса, п. 4). Поверхность событий до игры передаётся как у обучения (T111f4, часть e).</summary>
        internal SceneCheckFeature sceneCheckFeature => _sceneCheckFeature ??= new SceneCheckFeature( // internal: читатели напрямую (T111f8mw7)
            this, preGame, journal, sceneCheckAccept, preGameFlow);

        // Пересылки (шаблон выноса, п. 5): зовутся из других областей окна (Login, Tutorial, Solver,
        // SceneSetup, Startup), из подписок окна и из проверок (Regression/).
        internal void SaveScene() => sceneCheckFeature.SaveScene(); // internal: Regression/PreGameSceneCheckRegression (К16-e)
        private void ApplySceneParamsSave() => sceneCheckFeature.ApplySceneParamsSave();
        internal static SceneSettings DemoSceneParams() => SceneCheckFeature.DemoSceneParams(); // internal: StartupProfileShots (T111f8st2)
        internal void OpenSceneCheckAfterLogin() => sceneCheckFeature.OpenSceneCheckAfterLogin(); // internal: Regression/PreGameSceneCheckRegression (К16-e)
        internal void StartSceneCheck() => sceneCheckFeature.StartSceneCheck(); // internal: Regression/PreGameLoginRegression (К16-d)
        internal void StepSceneCheck(double dt) => sceneCheckFeature.StepSceneCheck(dt); // internal: Regression/PreGameSceneDemos (К16-c)
        private void SkipSceneCheck() => sceneCheckFeature.SkipSceneCheck();

        // ISceneCheckHost — реализация окна (шаблон выноса, п. 3).
        SceneSettings ISceneCheckHost.Scene { get => scene; set => scene = value; }
        string ISceneCheckHost.ScenePath => settingsState.ScenePath;
        double ISceneCheckHost.RitualFacingRad => ritualState.RitualFacingRad;
        DanceLab.Core.Scene.Vec3? ISceneCheckHost.RitualRootPos => ritualState.RitualRootPos;
        double ISceneCheckHost.MeasuredFloorHeightM => measuredFloorHeightM;
        PlayerSession? ISceneCheckHost.Session => session;
        bool ISceneCheckHost.GesturesFrozen => gesturesFrozen;
        ReconstructedPose? ISceneCheckHost.GestureDemoPose => gestureDemoPose;
        ReconstructedPose? ISceneCheckHost.NearestPoseForGestures() => NearestPoseForGestures();
        ScreenPlane? ISceneCheckHost.GestureScreenPlane() => GestureScreenPlane();
        void ISceneCheckHost.SayDebug(string line) => SayDebug(line);
        double ISceneCheckHost.ShellWidth => shell.ActualWidth;
        double ISceneCheckHost.ShellHeight => shell.ActualHeight;
    }
}
