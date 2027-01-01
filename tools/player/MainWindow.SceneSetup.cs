// MainWindow.SceneSetup.cs — настройка сцены: пересылки области в SceneSetupFeature (T111f5b).
// Тела методов области переехали в Features/SceneSetupFeature.cs слово в слово (шаблон выноса
// фичи, specs/player/architecture.md, раздел «Фичи», шаг 5): пересылки остаются, пока их
// зовут MainWindow.cs (регистрации событий), Startup (тики и демо-драйверы), Advisor, Input,
// Journal, Solver и проверки Regression. Явная реализация ISceneSetupHost — ниже: закрытые
// члены окна остаются закрытыми. Вид реализует ISceneSetupView (PreGameChrome.SceneSetup.cs,
// PreGameChrome.SceneParams.cs и остальные части PreGameChrome).
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window, ISceneSetupHost
    {
        private SceneSetupFeature? _sceneSetupFeature;

        /// <summary>Фича «настройка сцены» (T111f5b): создаётся лениво, при первом обращении из
        /// пересылок. Правило приёма показов — поле окна (инициализатор зовёт константу окна),
        /// фича проверки передаётся для записи сцены (ISceneCheckActions).</summary>
        private SceneSetupFeature sceneSetupFeature => _sceneSetupFeature ??= new SceneSetupFeature(
            this, preGame, journal, sceneSetupState.SceneSetupAccept, sceneCheckFeature, preGameFlow, Clock);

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
        bool ISceneSetupHost.SceneSetupActive { get => sceneSetupState.SceneSetupActive; set => sceneSetupState.SceneSetupActive = value; }
        SceneSetupStage ISceneSetupHost.SceneSetupStage { get => sceneSetupState.Stage; set => sceneSetupState.Stage = value; }
        double? ISceneSetupHost.SceneSetupDiagonal { get => sceneSetupState.SceneSetupDiagonal; set => sceneSetupState.SceneSetupDiagonal = value; }
        List<ScreenAim> ISceneSetupHost.SceneSetupAims => sceneSetupState.Aims;
        List<ScreenAim> ISceneSetupHost.SceneSetupPassAims => sceneSetupState.PassAims;
        int ISceneSetupHost.SceneSetupRound { get => sceneSetupState.SceneSetupRound; set => sceneSetupState.SceneSetupRound = value; }
        SceneSetupPlace ISceneSetupHost.SceneSetupPlace { get => sceneSetupState.Place; set => sceneSetupState.Place = value; }
        int ISceneSetupHost.SceneSetupPoint { get => sceneSetupState.SceneSetupPoint; set => sceneSetupState.SceneSetupPoint = value; }
        ScreenPlane? ISceneSetupHost.SceneSetupActing { get => sceneSetupState.Acting; set => sceneSetupState.Acting = value; }
        ScreenPlane? ISceneSetupHost.SceneSetupSolved { get => sceneSetupState.SceneSetupSolved; set => sceneSetupState.SceneSetupSolved = value; }
        double ISceneSetupHost.SceneSetupLastMeanM { get => sceneSetupState.SceneSetupLastMeanM; set => sceneSetupState.SceneSetupLastMeanM = value; }
        double ISceneSetupHost.SceneSetupLastDeviationM => sceneSetupLastDeviationM; // пишет решатель, фича читает (T111f4d, часть b2)
        double ISceneSetupHost.SceneSetupCenterX { get => sceneSetupState.SceneSetupCenterX; set => sceneSetupState.SceneSetupCenterX = value; }
        double ISceneSetupHost.SceneSetupCenterZ { get => sceneSetupState.SceneSetupCenterZ; set => sceneSetupState.SceneSetupCenterZ = value; }
        List<(double X, double Z)> ISceneSetupHost.SceneSetupCenterSamples => sceneSetupState.SceneSetupCenterSamples;
        bool ISceneSetupHost.SceneSetupZoneAsked { get => sceneSetupState.SceneSetupZoneAsked; set => sceneSetupState.SceneSetupZoneAsked = value; }
        double ISceneSetupHost.SceneSetupAccuracyLowOpenedAt { get => sceneSetupState.SceneSetupAccuracyLowOpenedAt; set => sceneSetupState.SceneSetupAccuracyLowOpenedAt = value; }
        double ISceneSetupHost.SceneSetupPauseUntil { get => sceneSetupState.SceneSetupPauseUntil; set => sceneSetupState.SceneSetupPauseUntil = value; }
        double ISceneSetupHost.SceneSetupClock { get => sceneSetupState.SceneSetupClock; set => sceneSetupState.SceneSetupClock = value; }
        (double U, double V)[] ISceneSetupHost.SceneSetupTargets => SceneSetupState.Targets;
        double ISceneSetupHost.SetupPlaceSettleSec => SceneSetupState.SetupPlaceSettleSec;
        int ISceneSetupHost.SetupMaxRounds => SceneSetupState.SetupMaxRounds;
        double ISceneSetupHost.AccuracyLowNodDelaySec => SceneSetupState.AccuracyLowNodDelaySec;
        double ISceneSetupHost.SceneSetupDoneSec => SceneSetupState.SceneSetupDoneSec;
        double ISceneSetupHost.SceneSetupPauseSec => SceneSetupState.SceneSetupPauseSec;
        string ISceneSetupHost.SceneSetupHintDiagonal => SceneSetupTexts.SceneSetupHintDiagonal;
        string ISceneSetupHost.SceneSetupHintReady => SceneSetupTexts.SceneSetupHintReady;
        string ISceneSetupHost.SceneSetupHintRetry => SceneSetupTexts.SceneSetupHintRetry;

        // --- Пересылки области настройки сцены (шаблон, шаг 5): тела — в SceneSetupFeature;
        // пересылка снимается, когда вызывающая область сама становится фичей. ---
        // T112s-b12-a: фича принимает целевой шаг параметром, обёртки прямых вызовов
        // (Regression, StartupProfileShots) берут его из таблицы потока: имя шага в теле
        // не называется, передаётся To строки входа и строк шагов. T112s-b12-b: то же для
        // BeginSceneSetupPlace и ShowSceneSetupDone; обёртка KeepSceneSetupAsIs снята,
        // звал её только узел потока.
        internal void StartSceneSetup() => sceneSetupFeature.StartSceneSetup(SceneSetupEntryTo()); // internal: Regression/PreGameSceneDemos (К16-c)
        private void OpenScene3d() => sceneSetupFeature.OpenScene3d();
        internal void GoSceneSetupNext() => sceneSetupFeature.GoSceneSetupNext(SceneSetupNextTo()); // internal: StartupProfileShots (T111f8st2)
        internal void GoSceneSetupReady() => sceneSetupFeature.GoSceneSetupReady(SceneSetupPointsTo()); // internal: StartupProfileShots (T111f8st2)
        internal void BeginSceneSetupPlace(SceneSetupPlace place) => sceneSetupFeature.BeginSceneSetupPlace(place, SceneSetupPlaceTo()); // internal: StartupProfileShots (T111f8st2), цель из To строки (T112s-b12-b)
        internal void UpdateSceneSetupPlaceHint(double? offsetM) => sceneSetupFeature.UpdateSceneSetupPlaceHint(offsetM); // internal: StartupProfileShots (T111f8st2)

        /// <summary>Строки и клетки таблицы для обёрток прямых вызовов (T112s-b12-a): вход
        /// Menu (Diagonal), клетка Confirm строки Diagonal (Ready) и строки Ready (Points);
        /// путь поиска один, продуктовая функция FlowEdgeTarget.StepOf, копий нет.
        /// T112s-b12-b: строка Points без-guard вариантов не имеет (Elapsed под guard
        /// SceneSetupPauseOver, SceneSolved под guard исходов решателя), поэтому обёртки
        /// шага места и итога берут цель из варианта с guard: место с решённого места
        /// (SceneSolvedPlace) ведёт на Place, итог после сохранения (SceneSolvedSaved) на Done.</summary>
        private static FlowState SceneSetupStepState(string step) => FlowState.PreGame(PreGameScreen.SceneSetup, step);
        private static string SceneSetupEntryTo() => FlowEdgeTarget.StepOf(FlowState.PreGame(PreGameScreen.Menu), new FlowKey(CommandKind.Press, Targets.SceneSetupRequested));
        private static string SceneSetupNextTo() => FlowEdgeTarget.StepOf(SceneSetupStepState(SceneSetupEntryTo()), new FlowKey(CommandKind.Confirm, null));
        private static string SceneSetupPointsTo() => FlowEdgeTarget.StepOf(SceneSetupStepState(SceneSetupNextTo()), new FlowKey(CommandKind.Confirm, null));
        private static string SceneSetupPlaceTo() => PlayerFlow.Table[SceneSetupStepState(SceneSetupPointsTo())]
            [new FlowKey(CommandKind.SceneSolved, null)]
            .First(edge => edge.Guard == PreGameGuards.SceneSolvedPlace).To.Step;
        private static string SceneSetupDoneTo() => PlayerFlow.Table[SceneSetupStepState(SceneSetupPointsTo())]
            [new FlowKey(CommandKind.SceneSolved, null)]
            .First(edge => edge.Guard == PreGameGuards.SceneSolvedSaved).To.Step;
        internal string SceneSetupPlaceName(SceneSetupPlace place) => sceneSetupFeature.SceneSetupPlaceName(place); // internal: Regression/PreGameSceneDemos (К16-c)
        private (double X, double Z, double LeftX, double LeftZ)? SceneSetupPlayerPosition() => sceneSetupFeature.SceneSetupPlayerPosition();
        private bool SceneSetupAccuracyLowNodAllowed() => sceneSetupFeature.SceneSetupAccuracyLowNodAllowed();
        internal double SceneSetupDemoShiftM(SceneSetupPlace place) => SceneSetupDriver.DemoShiftM(place); // internal: Regression/PreGameSceneDemos (К16-c)
        internal void DriveSceneSetupLowShot() => SceneSetupDriver.DriveLowShot(sceneSetupFeature); // internal: ShotBeams (T111f8st1)
        internal void ShowSceneSetupDone(string hint, string result) => sceneSetupFeature.ShowSceneSetupDone(SceneSetupDoneTo(), hint, result); // internal: Regression/PreGameSceneSetupPointsRegression (К16-g), цель из To строки (T112s-b12-b)
        internal void StepSceneSetup(double dt) => sceneSetupFeature.StepSceneSetup(dt); // internal: Regression/PreGameSceneDemos (К16-c)
        private void FinishSceneSetup() => sceneSetupFeature.FinishSceneSetup();
        private void UpdateScene3d() => sceneSetupFeature.UpdateScene3d();
    }
}
