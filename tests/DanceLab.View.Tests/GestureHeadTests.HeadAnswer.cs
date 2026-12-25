using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class GestureHeadTests
    {
        [Fact]
        public void SceneCheckRows_And_SceneParamsNoScene_LeadBandActions()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var area = new Grid { Width = RootWidth, Height = RootHeight };
                area.Children.Add(chrome.Root);
                area.Measure(new Size(RootWidth, RootHeight));
                area.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                area.UpdateLayout();

                // быстрая проверка, обычная: «Позже» есть, предложения «Настроить сцену» нет (S114)
                chrome.Show(PreGameScreen.SceneCheck);
                Assert.False(chrome.SceneCheckNoScreen);
                Assert.Null(chrome.SceneCheckSetupButton);

                // быстрая проверка без экрана сцены: полоса «Настроить сцену» и «Позже»
                // (S114, S121, T110b), их ведут строки шага NoScreen (T111f4k3a): Confirm
                // «Настроить сцену» на шаг Diagonal, Cancel «Позже» в меню
                chrome.SetSceneCheckNoScreen(true);
                Assert.True(chrome.SceneCheckNoScreen);
                Assert.NotNull(chrome.SceneCheckSetupButton);
                Assert.NotNull(chrome.SceneCheckLaterButton);
                var noScreen = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.SceneCheck, "NoScreen")];
                var confirm = Assert.Single(noScreen[new FlowKey(CommandKind.Confirm, null)]);
                Assert.Equal(FlowState.PreGame(PreGameScreen.SceneSetup, "Diagonal"), confirm.To);
                Assert.Equal(Targets.SceneSetupRequested, confirm.Action);
                var cancel = Assert.Single(noScreen[new FlowKey(CommandKind.Cancel, null)]);
                Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), cancel.To);
                Assert.Equal(Targets.SceneCheckSkipped, cancel.Action);

                // ошибка выше допуска: те же кнопки, их ведут строки шага Failed (S114, T110s3)
                chrome.SetSceneCheckOverTolerance(true);
                Assert.True(chrome.SceneCheckOverTolerance);
                Assert.NotNull(chrome.SceneCheckSetupButton);
                var failed = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.SceneCheck, "Failed")];
                var failedConfirm = Assert.Single(failed[new FlowKey(CommandKind.Confirm, null)]);
                Assert.Equal(FlowState.PreGame(PreGameScreen.SceneSetup, "Diagonal"), failedConfirm.To);
                Assert.Equal(Targets.SceneSetupRequested, failedConfirm.Action);
                var failedCancel = Assert.Single(failed[new FlowKey(CommandKind.Cancel, null)]);
                Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), failedCancel.To);
                Assert.Equal(Targets.SceneCheckSkipped, failedCancel.Action);

                // «Параметры сцены» без сцены: кнопка «Настроить сцену» и строка шага NoScene
                // ведут полную настройку с шага Diagonal (S117, T109t4)
                chrome.SetScene(SceneSettings.Empty);
                chrome.Show(PreGameScreen.SceneParams);
                var noScene = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.SceneParams, "NoScene")];
                var paramsConfirm = Assert.Single(noScene[new FlowKey(CommandKind.Confirm, null)]);
                Assert.Equal(FlowState.PreGame(PreGameScreen.SceneSetup, "Diagonal"), paramsConfirm.To);
                Assert.Equal(Targets.SceneSetupRequested, paramsConfirm.Action);
                var paramsPress = Assert.Single(noScene[new FlowKey(CommandKind.Press, Targets.SceneSetupRequested)]);
                Assert.Equal(FlowState.PreGame(PreGameScreen.SceneSetup, "Diagonal"), paramsPress.To);
            });
        }

    }
}
