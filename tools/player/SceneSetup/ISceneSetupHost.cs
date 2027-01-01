// T111f8aj (T111f8, шаг С-1, specs/player/architecture.md): контракт ISceneSetupHost —
// перенесено слово в слово из Features/SceneSetupFeature.cs (разбор arch-facts-login-scene-setup-split.md, С-1).

using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна на время переноса: члены окна вне области, которые перенесённый
    /// код зовёт сегодня (шаблон выноса, шаг 3; принцип 5), и оставшиеся в окне поля области — у
    /// них есть потребители вне области (Input, Journal, Advisor, Solver, Startup, Settings,
    /// Regression). Сужается с каждым шагом, к T111f7 — пустая. Реализует MainWindow явной
    /// реализацией интерфейса в MainWindow.SceneSetup.cs.</summary>
    internal interface ISceneSetupHost
    {
        // --- Методы окна вне области ---
        void SayDebug(string line);
        void SolveSceneSetup(); // решатель места: владелец — MainWindow.Solver.cs (чужая область)
        ReconstructedPose? NearestPoseForGestures();
        // --- Общее состояние приложения (живёт в окне) ---
        Stage Stage { get; }
        PlayerSession? Session { get; }
        bool GesturesFrozen { get; }
        SceneSettings Scene { get; set; }
        /// <summary>Ширина и высота игровой площади окна (shell.ActualWidth и shell.ActualHeight):
        /// элемент остаётся у окна, наружу идут числа (правило 9 шаблона, T112s-c6f).</summary>
        double ShellWidth { get; }
        double ShellHeight { get; }
        /// <summary>Перестройка компоновки игровой площади окна (shell.UpdateLayout()): элемент
        /// остаётся у окна (правило 9 шаблона, T112s-c6f).</summary>
        void UpdateShellLayout();
        ReconstructedPose? GestureDemoPose { get; set; }

        // --- Поля области, оставшиеся в окне: читают и пишут другие области окна и проверки ---
        bool SceneSetupActive { get; set; }
        SceneSetupStage SceneSetupStage { get; set; }
        double? SceneSetupDiagonal { get; set; }
        List<ScreenAim> SceneSetupAims { get; }
        List<ScreenAim> SceneSetupPassAims { get; }
        int SceneSetupRound { get; set; }
        SceneSetupPlace SceneSetupPlace { get; set; }
        int SceneSetupPoint { get; set; }
        ScreenPlane? SceneSetupActing { get; set; }
        ScreenPlane? SceneSetupSolved { get; set; }
        double SceneSetupLastMeanM { get; set; }
        double SceneSetupLastDeviationM { get; } // отклонение последнего не сошедшегося решателя (T111f4d, часть b2): пишет Solver, фича читает
        double SceneSetupCenterX { get; set; }
        double SceneSetupCenterZ { get; set; }
        List<(double X, double Z)> SceneSetupCenterSamples { get; }
        bool SceneSetupZoneAsked { get; set; }
        double SceneSetupAccuracyLowOpenedAt { get; set; }
        double SceneSetupPauseUntil { get; set; }
        double SceneSetupClock { get; set; }

        // --- Общие константы области (их читают Startup, Input, Solver и проверки) ---
        (double U, double V)[] SceneSetupTargets { get; }
        double SetupPlaceSettleSec { get; }
        int SetupMaxRounds { get; }
        double AccuracyLowNodDelaySec { get; }
        double SceneSetupDoneSec { get; }
        double SceneSetupPauseSec { get; }
        string SceneSetupHintDiagonal { get; }
        string SceneSetupHintReady { get; }
        string SceneSetupHintRetry { get; }
    }
}
