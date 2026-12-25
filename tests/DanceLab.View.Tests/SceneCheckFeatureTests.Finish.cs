using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SceneCheckFeatureTests
    {
        /// <summary>Факт 6: средняя ошибка в допуске — итог «сцена верна» пишется в сцену,
        /// итог простоял с результатом и уходит в меню сам (S114, S126, T110ac).</summary>
        [Fact]
        public void FinishSceneCheck_MeanWithinTolerance_WritesCheckAndSchedulesMenu()
        {
            Run((feature, view, host) =>
            {
                feature.sceneCheckActive = true;
                feature.sceneCheckErrors[0] = 0.02;
                feature.sceneCheckErrors[1] = 0.04;
                feature.sceneCheckErrors[2] = 0.03;
                feature.FinishSceneCheck();
                Assert.False(feature.sceneCheckActive);
                Assert.Contains(view.Calls, c => c.StartsWith("SetSceneCheck 0 3 ") && c.Contains("сцена верна"));
                Assert.DoesNotContain(view.Calls, c => c.Contains("точность ниже допуска"));
                Assert.Equal(0.03, host.SceneValue.CheckErrorM, 9);
                Assert.Equal(3.0, feature.sceneCheckDoneUntil, 9); // часы 0 + SceneCheckDoneSec 3.0
                Assert.Equal(1, host.SceneWrites); // одна запись — итог проверки; SaveScene вышел рано: SetScene нет
                Assert.DoesNotContain(view.Calls, c => c == "SetScene");
            });
        }

        /// <summary>Факт 7: средняя ошибка выше допуска — «точность ниже допуска», предложение
        /// настройки, запись проверки в сцену не делается (S114, T110s3).</summary>
        [Fact]
        public void FinishSceneCheck_MeanAboveTolerance_OffersSetupWithoutSaving()
        {
            Run((feature, view, host) =>
            {
                feature.sceneCheckActive = true;
                feature.sceneCheckErrors[0] = 0.30;
                feature.sceneCheckErrors[1] = 0.30;
                feature.sceneCheckErrors[2] = 0.30;
                feature.FinishSceneCheck();
                Assert.False(feature.sceneCheckActive);
                Assert.Contains(view.Calls, c => c == "SetSceneCheckOverTolerance True");
                Assert.Contains(view.Calls, c => c.StartsWith("SetSceneCheck 0 3 ") && c.Contains("точность ниже допуска"));
                Assert.Equal(0, host.SceneWrites); // сцена не изменилась
                Assert.Equal(-1.0, feature.sceneCheckDoneUntil); // автоуход не назначен
            });
        }
    }
}
