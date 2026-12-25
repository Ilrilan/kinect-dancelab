// MainWindow.SceneSetup.cs — настройка сцены: пересылки области в SceneSetupFeature (T111f5b).
// Тела методов области переехали в Features/SceneSetupFeature.cs слово в слово (шаблон выноса
// фичи, specs/player/trial-architecture.md, раздел «Фичи», шаг 5): пересылки остаются, пока их
// зовут MainWindow.cs (регистрации событий), Startup (тики и демо-драйверы), Advisor, Input,
// Journal, Solver и проверки Regression. Явная реализация ISceneSetupHost — ниже: закрытые
// члены окна остаются закрытыми. Вид реализует ISceneSetupView (PreGameChrome.SceneSetup.cs,
// PreGameChrome.SceneParams.cs и остальные части PreGameChrome).
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window, ISceneSetupHost
    {
        private SceneSetupFeature? _sceneSetupFeature;

        /// <summary>Фича «настройка сцены» (T111f5b): создаётся лениво, при первом обращении из
        /// пересылок. Правило приёма показов — поле окна (инициализатор зовёт константу окна),
        /// фича проверки передаётся для записи сцены (ISceneCheckActions).</summary>
        private SceneSetupFeature sceneSetupFeature => _sceneSetupFeature ??= new SceneSetupFeature(
            this, preGame, journal, sceneSetupAccept, sceneCheckFeature, preGameFlow);

        // --- Явная реализация ISceneSetupHost: члены окна вне области, которые зовёт перенесённый
        // код, и оставшиеся в окне поля области (шаблон выноса фичи, шаг 3). ---
        void ISceneSetupHost.SayDebug(string line) => SayDebug(line);
        void ISceneSetupHost.SolveSceneSetup() => SolveSceneSetup();
        ReconstructedPose? ISceneSetupHost.NearestPoseForGestures() => NearestPoseForGestures();
        Stage ISceneSetupHost.Stage => stage;
        PlayerSession? ISceneSetupHost.Session => session;
        bool ISceneSetupHost.GesturesFrozen => gesturesFrozen;
        SceneSettings ISceneSetupHost.Scene { get => scene; set => scene = value; }
        Grid ISceneSetupHost.Shell => shell;
        ReconstructedPose? ISceneSetupHost.GestureDemoPose { get => gestureDemoPose; set => gestureDemoPose = value; }
        bool ISceneSetupHost.SceneSetupActive { get => sceneSetupActive; set => sceneSetupActive = value; }
        SceneSetupStage ISceneSetupHost.SceneSetupStage { get => sceneSetupStage; set => sceneSetupStage = value; }
        double? ISceneSetupHost.SceneSetupDiagonal { get => sceneSetupDiagonal; set => sceneSetupDiagonal = value; }
        List<ScreenAim> ISceneSetupHost.SceneSetupAims => sceneSetupAims;
        List<ScreenAim> ISceneSetupHost.SceneSetupPassAims => sceneSetupPassAims;
        int ISceneSetupHost.SceneSetupRound { get => sceneSetupRound; set => sceneSetupRound = value; }
        SceneSetupPlace ISceneSetupHost.SceneSetupPlace { get => sceneSetupPlace; set => sceneSetupPlace = value; }
        int ISceneSetupHost.SceneSetupPoint { get => sceneSetupPoint; set => sceneSetupPoint = value; }
        ScreenPlane? ISceneSetupHost.SceneSetupActing { get => sceneSetupActing; set => sceneSetupActing = value; }
        ScreenPlane? ISceneSetupHost.SceneSetupSolved { get => sceneSetupSolved; set => sceneSetupSolved = value; }
        double ISceneSetupHost.SceneSetupLastMeanM { get => sceneSetupLastMeanM; set => sceneSetupLastMeanM = value; }
        double ISceneSetupHost.SceneSetupLastDeviationM => sceneSetupLastDeviationM; // пишет решатель, фича читает (T111f4d, часть b2)
        double ISceneSetupHost.SceneSetupCenterX { get => sceneSetupCenterX; set => sceneSetupCenterX = value; }
        double ISceneSetupHost.SceneSetupCenterZ { get => sceneSetupCenterZ; set => sceneSetupCenterZ = value; }
        List<(double X, double Z)> ISceneSetupHost.SceneSetupCenterSamples => sceneSetupCenterSamples;
        bool ISceneSetupHost.SceneSetupZoneAsked { get => sceneSetupZoneAsked; set => sceneSetupZoneAsked = value; }
        double ISceneSetupHost.SceneSetupAccuracyLowOpenedAt { get => sceneSetupAccuracyLowOpenedAt; set => sceneSetupAccuracyLowOpenedAt = value; }
        double ISceneSetupHost.SceneSetupPauseUntil { get => sceneSetupPauseUntil; set => sceneSetupPauseUntil = value; }
        double ISceneSetupHost.SceneSetupClock { get => sceneSetupClock; set => sceneSetupClock = value; }
        (double U, double V)[] ISceneSetupHost.SceneSetupTargets => SceneSetupTargets;
        double ISceneSetupHost.SetupPlaceSettleSec => SetupPlaceSettleSec;
        int ISceneSetupHost.SetupMaxRounds => SetupMaxRounds;
        double ISceneSetupHost.AccuracyLowNodDelaySec => AccuracyLowNodDelaySec;
        double ISceneSetupHost.SceneSetupDoneSec => SceneSetupDoneSec;
        double ISceneSetupHost.SceneSetupPauseSec => SceneSetupPauseSec;
        string ISceneSetupHost.SceneSetupHintDiagonal => SceneSetupHintDiagonal;
        string ISceneSetupHost.SceneSetupHintReady => SceneSetupHintReady;
        string ISceneSetupHost.SceneSetupHintRetry => SceneSetupHintRetry;

        // --- Пересылки области настройки сцены (шаблон, шаг 5): тела — в SceneSetupFeature;
        // пересылка снимается, когда вызывающая область сама становится фичей. ---
        internal void StartSceneSetup() => sceneSetupFeature.StartSceneSetup(); // internal: Regression/PreGameSceneDemos (К16-c)
        private void OpenScene3d() => sceneSetupFeature.OpenScene3d();
        internal void GoSceneSetupNext() => sceneSetupFeature.GoSceneSetupNext(); // internal: StartupProfileShots (T111f8st2)
        internal void GoSceneSetupReady() => sceneSetupFeature.GoSceneSetupReady(); // internal: StartupProfileShots (T111f8st2)
        internal void BeginSceneSetupPlace(SceneSetupPlace place) => sceneSetupFeature.BeginSceneSetupPlace(place); // internal: StartupProfileShots (T111f8st2)
        internal void UpdateSceneSetupPlaceHint(double? offsetM) => sceneSetupFeature.UpdateSceneSetupPlaceHint(offsetM); // internal: StartupProfileShots (T111f8st2)
        private void RestartSceneSetupShow() => sceneSetupFeature.RestartSceneSetupShow();
        private void RestartSceneSetup() => sceneSetupFeature.RestartSceneSetup();
        internal string SceneSetupPlaceName(SceneSetupPlace place) => sceneSetupFeature.SceneSetupPlaceName(place); // internal: Regression/PreGameSceneDemos (К16-c)
        private (double X, double Z, double LeftX, double LeftZ)? SceneSetupPlayerPosition() => sceneSetupFeature.SceneSetupPlayerPosition();
        private bool SceneSetupAccuracyLowNodAllowed() => sceneSetupFeature.SceneSetupAccuracyLowNodAllowed();
        internal double SceneSetupDemoShiftM(SceneSetupPlace place) => SceneSetupDriver.DemoShiftM(place); // internal: Regression/PreGameSceneDemos (К16-c)
        internal void DriveSceneSetupLowShot() => SceneSetupDriver.DriveLowShot(sceneSetupFeature); // internal: ShotBeams (T111f8st1)
        private void KeepSceneSetupAsIs() => sceneSetupFeature.KeepSceneSetupAsIs();
        internal void ShowSceneSetupDone(string hint, string result) => sceneSetupFeature.ShowSceneSetupDone(hint, result); // internal: Regression/PreGameSceneSetupPointsRegression (К16-g)
        internal void StepSceneSetup(double dt) => sceneSetupFeature.StepSceneSetup(dt); // internal: Regression/PreGameSceneDemos (К16-c)
        private void FinishSceneSetup() => sceneSetupFeature.FinishSceneSetup();
        private void UpdateScene3d() => sceneSetupFeature.UpdateScene3d();
    }
}
