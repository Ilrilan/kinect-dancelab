
using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SceneSetupFeatureTests
    {
        /// <summary>Записывающая заглушка окна: общее состояние и константы области — те же значения, что в MainWindow.</summary>
        private sealed class RecordingHost : ISceneSetupHost
        {
            public readonly List<string> SayDebugCalls = new List<string>();
            public int SolveSceneSetupCalls;
            public ReconstructedPose? NearestPoseForGesturesResult = null;
            public Stage StageResult = Stage.PreGame;
            public PlayerSession? SessionResult = null;
            public bool GesturesFrozenResult;
            public SceneSettings SceneState = SceneSettings.Empty;
            public ReconstructedPose? GestureDemoPoseResult = null;

            public (double U, double V)[] SceneSetupTargets { get; } = SetupTargets;
            public double SetupPlaceSettleSec => 1.0;
            public int SetupMaxRounds => 2;
            public double AccuracyLowNodDelaySec => 1.5;
            public double SceneSetupDoneSec => 4.0;
            public double SceneSetupPauseSec => 4.0;
            public string SceneSetupHintDiagonal => "Выберите диагональ телевизора";
            public string SceneSetupHintReady => "Встаньте на своё место, лицом к телевизору. Показы делаются три раза: отсюда, затем на шаг влево и на шаг вправо.";
            public string SceneSetupHintRetry => "Не получилось, покажите на точки ещё раз";
            public string SceneSetupPlaceTitleLeft => "Сместитесь на шаг влево";
            public string SceneSetupPlaceTitleRight => "Сместитесь на шаг вправо";
            public string SceneSetupPlaceTitleCenter => "Вернитесь в центр";
            public string SceneSetupZoneReturnLeft => "Вернитесь на шаг влево";

            public void SayDebug(string line)
            {
                SayDebugCalls.Add(line);
            }

            public void SolveSceneSetup()
            {
                SolveSceneSetupCalls++;
            }

            public ReconstructedPose? NearestPoseForGestures()
            {
                return NearestPoseForGesturesResult;
            }

            public Stage Stage => StageResult;

            public PlayerSession? Session => SessionResult;

            public bool GesturesFrozen => GesturesFrozenResult;

            public SceneSettings Scene { get => SceneState; set => SceneState = value; }

            public double ShellWidthValue; // драйверам снимков числа отдаёт заглушка — без окна (T112s-c6f)
            public double ShellHeightValue;
            public double ShellWidth => ShellWidthValue;
            public double ShellHeight => ShellHeightValue;
            public void UpdateShellLayout() { }

            public ReconstructedPose? GestureDemoPose { get => GestureDemoPoseResult; set => GestureDemoPoseResult = value; }

            public bool SceneSetupActive { get; set; }

            public SceneSetupStage SceneSetupStage { get; set; } = SceneSetupStage.Diagonal;

            public double? SceneSetupDiagonal { get; set; }

            public List<ScreenAim> SceneSetupAims { get; } = new List<ScreenAim>();

            public List<ScreenAim> SceneSetupPassAims { get; } = new List<ScreenAim>();

            public int SceneSetupRound { get; set; } = 1;

            public SceneSetupPlace SceneSetupPlace { get; set; } = SceneSetupPlace.Center;

            public int SceneSetupPoint { get; set; }

            public ScreenPlane? SceneSetupActing { get; set; }

            public ScreenPlane? SceneSetupSolved { get; set; }

            public double SceneSetupLastMeanM { get; set; } = double.NaN;

            public double SceneSetupLastDeviationM => double.NaN; // решатель в тестах подставной, отклонения нет (T111f4d, часть b2)

            public double SceneSetupCenterX { get; set; } = double.NaN;

            public double SceneSetupCenterZ { get; set; } = double.NaN;

            public List<(double X, double Z)> SceneSetupCenterSamples { get; } = new List<(double, double)>();

            public bool SceneSetupZoneAsked { get; set; }

            public double SceneSetupAccuracyLowOpenedAt { get; set; } = double.NaN;

            public double SceneSetupPauseUntil { get; set; } = -1.0;

            public double SceneSetupClock { get; set; }
        }
    }
}
