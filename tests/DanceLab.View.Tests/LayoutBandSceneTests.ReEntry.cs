using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutBandSceneHelpers;

namespace DanceLab.View.Tests
{
    /// <summary>Группа «Повторный вход» файла LayoutBandSceneTests (T111f8u7).</summary>
    public partial class LayoutBandSceneTests
    {
        // ------------------------------------------------------------------
        // 11. Повторный вход: экран → другой экран → тот же экран снова без
        //     исключения «уже является логическим дочерним» (пересадка элементов
        //     в поле содержания, T110y3b).
        // ------------------------------------------------------------------

        [Fact]
        public void ReEntry_SceneScreens_SecondEntry_NoLogicalChildError()
        {
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var chrome = new PreGameChrome();
                    DemoProfilesInto(chrome);
                    chrome.SetScene(DemoScene());
                    foreach (var screen in new[]
                    {
                        PreGameScreen.SceneCheck,
                        PreGameScreen.SceneParams,
                        PreGameScreen.SceneSetup,
                        PreGameScreen.Scene3d,
                    })
                    {
                        chrome.Show(screen);
                        chrome.Show(PreGameScreen.Menu);
                        chrome.Show(screen); // повторный вход на тот же экран
                    }

                    // пересадка текстов шага показов между полосой и колонкой: дважды
                    chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
                    chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
                    chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0,
                "повторный вход на экраны сцены бросает исключение: " + string.Join("; ", failures));
        }
    }
}
