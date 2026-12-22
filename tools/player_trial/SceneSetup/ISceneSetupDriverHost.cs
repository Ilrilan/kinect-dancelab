// T111f8aj (T111f8, шаг С-3, specs/player/trial-architecture.md): контракт владельца для водителей
// снимков настройки (Regression/SceneSetupDriver.cs): ровно те члены состояния шага и вида,
// которых касаются перенесённые тела. Реализует SceneSetupFeature явными реализациями.

using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность владельца для SceneSetupDriver (T111f8aj): состояние шага
    /// настройки и элемент вида, которые читают водители снимков и регрессий.</summary>
    internal interface ISceneSetupDriverHost
    {
        Grid Shell { get; }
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
