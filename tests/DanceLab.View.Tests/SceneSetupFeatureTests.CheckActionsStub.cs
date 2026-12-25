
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
        /// <summary>Записывающая заглушка фичи быстрой проверки: запись сцены настройкой считается;
        /// остальные члены поверхности (правило 9, T111f5b3) настройка не зовёт.</summary>
        private sealed class CheckActionsStub : ISceneCheckActions
        {
            public int SaveSceneCalls;

            public bool SceneCheckActive { get; set; }

            public double SceneCheckDoneUntil { get; set; }

            public void SaveScene()
            {
                SaveSceneCalls++;
            }

            public void OpenSceneCheckAfterLogin()
            {
            }

            public void CalibrateSceneFromRitual(DanceLab.Capture.SceneInfo? frameScene)
            {
            }
        }
    }
}
