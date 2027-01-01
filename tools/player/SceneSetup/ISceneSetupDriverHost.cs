// T111f8aj (T111f8, шаг С-3, specs/player/architecture.md): контракт владельца для водителей
// снимков настройки (Regression/SceneSetupDriver.cs): ровно те члены состояния шага и вида,
// которых касаются перенесённые тела. Реализует SceneSetupFeature явными реализациями.

using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность владельца для SceneSetupDriver (T111f8aj): состояние шага
    /// настройки и числа игровой площади, которые читают водители снимков и регрессий;
    /// элементы остались у окна (T112s-c6f).</summary>
    internal interface ISceneSetupDriverHost
    {
        /// <summary>Ширина и высота игровой площади окна (shell.ActualWidth и shell.ActualHeight):
        /// элемент остаётся у окна, наружу идут числа (правило 9 шаблона, T112s-c6f).</summary>
        double ShellWidth { get; }
        double ShellHeight { get; }
        /// <summary>Перестройка компоновки игровой площади окна (shell.UpdateLayout()): элемент
        /// остаётся у окна (правило 9 шаблона, T112s-c6f).</summary>
        void UpdateShellLayout();
        SceneSetupStage Stage { get; }
        int Point { get; }
        List<ScreenAim> PassAims { get; }
        SceneSetupPlace Place { get; }
        double PauseUntil { get; }
        ReconstructedPose? GestureDemoPose { set; }
        int MaxRounds { get; }
        (double U, double V)[] Targets { get; }
        void Step(double dt);
    }
}
