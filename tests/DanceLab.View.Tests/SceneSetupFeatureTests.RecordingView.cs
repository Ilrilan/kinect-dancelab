
using System;
using System.Collections.Generic;
using System.Windows.Controls;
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
        /// <summary>Записывающая заглушка вида: собирает вызовы показа настройки сцены и 3D-сцены.</summary>
        private sealed class RecordingView : ISceneSetupView
        {
            public int ResetSetupDiagonalCalls;
            public readonly List<PreGameChrome.SceneSetupStep> SceneSetupStepCalls = new List<PreGameChrome.SceneSetupStep>();
            public readonly List<string> SceneSetupHintCalls = new List<string>();
            public readonly List<(int Shown, int Total)> SceneSetupCounterCalls = new List<(int, int)>();
            public readonly List<string> SceneSetupPassLineCalls = new List<string>();
            public readonly List<double> SceneSetupHoldCalls = new List<double>();
            public readonly List<int> SceneSetupPointCalls = new List<int>();
            public readonly List<string> SceneSetupResultCalls = new List<string>();
            public readonly List<(string Title, string Remaining)> SceneSetupPlaceHintCalls = new List<(string, string)>();
            public readonly List<string> SceneSetupStatusCalls = new List<string>();
            public double? SelectedSetupDiagonalStepResult = null;
            public string SceneSetupResultTextResult = string.Empty;
            public readonly List<SceneSettings> SetSceneCalls = new List<SceneSettings>();
            public readonly List<PreGameScreen> ShowCalls = new List<PreGameScreen>();
            public PreGameScreen CurrentScreenResult = PreGameScreen.Login;

            public void ResetSetupDiagonal()
            {
                ResetSetupDiagonalCalls++;
            }

            public void SetSceneSetupStep(PreGameChrome.SceneSetupStep step)
            {
                SceneSetupStepCalls.Add(step);
            }

            public void SetSceneSetupHint(string text)
            {
                SceneSetupHintCalls.Add(text);
            }

            public void SetSceneSetupCounter(int shown, int total)
            {
                SceneSetupCounterCalls.Add((shown, total));
            }

            public void SetSceneSetupPassLine(string text)
            {
                SceneSetupPassLineCalls.Add(text);
            }

            public void SetSceneSetupHold(double progress)
            {
                SceneSetupHoldCalls.Add(progress);
            }

            public void SetSceneSetupPoint(int index)
            {
                SceneSetupPointCalls.Add(index);
            }

            public void SetSceneSetupResult(string text)
            {
                SceneSetupResultCalls.Add(text);
            }

            public void SetSceneSetupPlaceHint(string title, string remaining)
            {
                SceneSetupPlaceHintCalls.Add((title, remaining));
            }

            public void SetSceneSetupStatus(string text)
            {
                SceneSetupStatusCalls.Add(text);
            }

            public double? SelectedSetupDiagonalStep => SelectedSetupDiagonalStepResult;

            public string SceneSetupResultText => SceneSetupResultTextResult;

            public void SetScene(SceneSettings scene)
            {
                SetSceneCalls.Add(scene);
            }

            public void Show(PreGameScreen screen, string? remeasureProfileId = null)
            {
                ShowCalls.Add(screen);
            }

            public PreGameScreen CurrentScreen => CurrentScreenResult;

            public SceneCanvas Scene3dCanvas => null!; // UpdateScene3d без окна не проверяется
        }
    }
}
