// MainWindow.Solver.cs — остаток области решателя: данные показов настройки, метрики курсора,
// оценка позы и однострочные вызовы вынесенных сущностей. Тела SolveSceneSetup,
// SnapshotCapturePlane и TrackCaptureGestures переехали слово в слово в Features/SceneSetupSolver.cs
// (решатель полной настройки сцены) и Features/CaptureGestureTracker.cs (трекер протокола записи) —
// T111f8sv1, specs/player/trial-architecture.md; окно отдаёт им свои данные через явные
// реализации ISceneSetupSolverHost и ICaptureGestureTrackerHost ниже.
using System.Collections.Generic;
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window, ISceneSetupSolverHost, ICaptureGestureTrackerHost
    {
        /// <summary>Решатель полной настройки сцены (T111f8sv1): тело SolveSceneSetup переехало
        /// в Features/SceneSetupSolver.cs, данные окна решатель читает через хост.</summary>
        private readonly SceneSetupSolver solver = new SceneSetupSolver();

        /// <summary>Трекер жестов протокола записи (T111f8sv1): тела TrackCaptureGestures и
        /// снимка плоскости переехали в Features/CaptureGestureTracker.cs, личные данные
        /// трекера тоже; секунду записи и позу окно подаёт через хост.</summary>
        internal readonly CaptureGestureTracker tracker = new CaptureGestureTracker(); // internal: читатели напрямую (T111f8mw7)

        /// <summary>Отклонение последнего не сошедшегося решателя, м (T111f4d, часть b2):
        /// переходник чтения к решателю (T111f8sv1): пишет решатель (LastDeviationM), читает
        /// фича настройки через ISceneSetupHost для статуса шага повтора; решателя нет — NaN.</summary>
        private double sceneSetupLastDeviationM => solver.LastDeviationM;

        /// <summary>Гейт покрытия (T14/P0.4): валидных костей в сравнении не меньше MinCoverageBones.</summary>
        private bool CoverageOk(TrialComparison comparison) => settingsState.TrialParams.CoverageOk(comparison);

        /// <summary>Кривая мёртвой зоны/насыщения скорера (TrialParams) на одном среднем отклонении:
        /// 1 - clamp((clamp(mean, 0, Saturation) - DeadZone) / (Saturation - DeadZone), 0, 1) (S22).</summary>
        private double PoseScore01(double meanDevRad) => settingsState.TrialParams.PoseScore01(meanDevRad);

        /// <summary>Решатель полной настройки сцены: тело переехало в SceneSetupSolver.Solve
        /// (T111f8sv1).</summary>
        private void SolveSceneSetup() => solver.Solve(this);

        /// <summary>Плоскость экрана и размер окна для расчёта курсора протокола (T111c):
        /// тик окна снимает значения на потоке окна, поток кадров читает снимок. Гейт регрессии
        /// записи остался в окне (T111f8sv1), снимок ведёт трекер.</summary>
        private void SnapshotCapturePlane()
        {
            if (opts.Regress != "capture")
            {
                return;
            }

            tracker.Snapshot(GestureScreenPlane(), shell.ActualWidth, shell.ActualHeight);
        }

        /// <summary>Кадр записи в трекер протокола: тело переехало в CaptureGestureTracker.Track
        /// (T111f8sv1).</summary>
        private void TrackCaptureGestures() => tracker.Track(this);

        /// <summary>Событие решателя в раковину до игры (T111f8sv1): хост решателя подаёт исход,
        /// окно кладёт его в preGameFlow с прежним видом события SceneSolved.</summary>
        private void EmitSceneSolved(string outcome) => preGameFlow.Emit(CommandKind.SceneSolved, outcome);

        // --- T111f8mw: члены перенесены сюда из MainWindow.cs по основному месту использования, текст без изменений ---
        /// <summary>Принятые показы всех мест по порядку (S113): показы копятся, решатель идёт по всем сразу.</summary>
        internal readonly List<ScreenAim> sceneSetupAims = new(); // internal: Regression/PreGameSceneDemos читает (К16-c)
        /// <summary>Принятые показы текущего места (S113): сбрасываются, когда решатель не сошёлся.</summary>
        internal readonly List<ScreenAim> sceneSetupPassAims = new(); // internal: Regression/PreGameSceneDemos читает (К16-c)
        /// <summary>Круг настройки, 1..SetupMaxRounds (S113, T110af3b): круг — три места, центр, лево, право.</summary>
        internal int sceneSetupRound = 1; // internal: читатели напрямую (T111f8mw7)
        /// <summary>Экран, действовавший в текущем месте: начальное приближение решателя (S112).</summary>
        private ScreenPlane? sceneSetupActing;
        internal readonly PreGameFlow preGameFlow; // раковина событий до игры (T111f4): фича подаёт события через эту поверхность, переходников ввода не знает

        /// <summary>Строки «<сек> nod|shake|cursor …» из потока кадров: переехали в трекер
        /// (T111f8sv1), регрессии читают через переходник.</summary>
        internal List<string> captureEvents => tracker.captureEvents; // internal: Regression/CaptureRunRegression (T111f8sr)

        // --- T111f8sv1: поверхность окна для решателя (Features/SceneSetupSolver.cs) ---
        double? ISceneSetupSolverHost.SceneSetupDiagonal => sceneSetupDiagonal;
        List<ScreenAim> ISceneSetupSolverHost.SceneSetupAims => sceneSetupAims;
        List<ScreenAim> ISceneSetupSolverHost.SceneSetupPassAims => sceneSetupPassAims;
        SceneSetupPlace ISceneSetupSolverHost.SceneSetupPlace => sceneSetupPlace;
        ScreenPlane? ISceneSetupSolverHost.SceneSetupActing { get => sceneSetupActing; set => sceneSetupActing = value; }
        int ISceneSetupSolverHost.SceneSetupRound => sceneSetupRound;
        List<(double X, double Z)> ISceneSetupSolverHost.SceneSetupCenterSamples => sceneSetupCenterSamples;
        ScreenPlane? ISceneSetupSolverHost.SceneSetupSolved { set => sceneSetupSolved = value; }
        double ISceneSetupSolverHost.SceneSetupLastMeanM { set => sceneSetupLastMeanM = value; }
        double ISceneSetupSolverHost.SceneSetupCenterX { set => sceneSetupCenterX = value; }
        double ISceneSetupSolverHost.SceneSetupCenterZ { set => sceneSetupCenterZ = value; }
        SceneSettings ISceneSetupSolverHost.Scene { get => scene; set => scene = value; }
        string ISceneSetupSolverHost.SceneSetupPlaceName(SceneSetupPlace place) => SceneSetupPlaceName(place);
        (double X, double Z, double LeftX, double LeftZ)? ISceneSetupSolverHost.SceneSetupPlayerPosition() => SceneSetupPlayerPosition();
        void ISceneSetupSolverHost.Note(string kind, string details) => journal?.Note(kind, details);
        void ISceneSetupSolverHost.SayDebug(string line) => SayDebug(line);
        double ISceneSetupSolverHost.SceneCheckTolM => SceneCheckFeature.SceneCheckTolM;
        int ISceneSetupSolverHost.SetupMaxRounds => SetupMaxRounds;
        void ISceneSetupSolverHost.SaveScene() => SaveScene();
        void ISceneSetupSolverHost.EmitSceneSolved(string outcome) => EmitSceneSolved(outcome);

        // --- T111f8sv1: поверхность окна для трекера протокола (Features/CaptureGestureTracker.cs) ---
        double ICaptureGestureTrackerHost.ReplaySec() => ReplaySec();
        ReconstructedPose? ICaptureGestureTrackerHost.NearestPoseForGestures(bool hold) => NearestPoseForGestures(hold);
    }
}
