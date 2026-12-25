// T111f8sl36: тесты конца и выхода SceneSetupFinishExit — закрытие настройки в меню после
// шага итога и выход без сохранения (S126, T110ac, T109t3) на подставном окне и виде,
// без окна.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneSetupFinishExitTests
    {
        private readonly RoundStepsHost host = new();
        private readonly FinishExitView view = new();
        private readonly SceneSetupRoundState roundState;
        private readonly SceneSetupFinishExit step;

        public SceneSetupFinishExitTests()
        {
            roundState = new SceneSetupRoundState(host);
            step = new SceneSetupFinishExit(host, view, new SceneSetupShowAccept(0.5, 3.0), roundState);
        }

        /// <summary>«Готов» шага итога: флаг вниз, пауза сброшена, экран настройки закрывается в меню (S126, T110ac).</summary>
        [Fact]
        public void Finish_FromSetupScreen_ShowsMenuAndCloses()
        {
            host.SceneSetupActive = true;
            host.SceneSetupPauseUntil = 5.0;
            view.CurrentScreen = PreGameScreen.SceneSetup;

            step.FinishSceneSetup();

            Assert.False(host.SceneSetupActive);
            Assert.Equal(-1.0, host.SceneSetupPauseUntil);
            Assert.Equal(new[] { PreGameScreen.Menu }, view.Shows);
        }

        /// <summary>Финиш с чужого экрана закрывает настройку без показа меню (S126).</summary>
        [Fact]
        public void Finish_FromOtherScreen_ClosesWithoutNavigation()
        {
            host.SceneSetupActive = true;
            view.CurrentScreen = PreGameScreen.Scene3d;

            step.FinishSceneSetup();

            Assert.False(host.SceneSetupActive);
            Assert.Empty(view.Shows);
        }

        /// <summary>Выход без сохранения: флаг вниз, пауза и срок итога сброшены, навигации нет (T109t3, S124).</summary>
        [Fact]
        public void Abandon_ResetsProgressWithoutNavigation()
        {
            host.SceneSetupActive = true;
            host.SceneSetupPauseUntil = 5.0;
            roundState.SceneSetupDoneUntil = 9.0;

            step.AbandonSceneSetup();

            Assert.False(host.SceneSetupActive);
            Assert.Equal(-1.0, host.SceneSetupPauseUntil);
            Assert.Equal(-1.0, roundState.SceneSetupDoneUntil);
            Assert.Empty(view.Shows);
        }
    }

    /// <summary>Подставной вид конца и выхода: записывает показы экранов.</summary>
    internal sealed class FinishExitView : ISceneSetupView
    {
        public readonly List<PreGameScreen> Shows = new();
        public PreGameScreen CurrentScreen { get; set; } = PreGameScreen.SceneSetup;
        public double? SelectedSetupDiagonalStep => null;
        public string SceneSetupResultText => string.Empty;
        public SceneCanvas Scene3dCanvas => null!;
        public int ResetSetupDiagonalCalls;
        public void ResetSetupDiagonal() => ResetSetupDiagonalCalls++;
        public void SetSceneSetupStep(PreGameChrome.SceneSetupStep step) { }
        public void SetSceneSetupHint(string text) { }
        public void SetSceneSetupCounter(int shown, int total) { }
        public void SetSceneSetupPassLine(string text) { }
        public void SetSceneSetupHold(double progress) { }
        public void SetSceneSetupPoint(int index) { }
        public void SetSceneSetupResult(string text) { }
        public void SetSceneSetupPlaceHint(string title, string remaining) { }
        public void SetSceneSetupStatus(string text) { }
        public void SetScene(SceneSettings scene) { }
        public void Show(PreGameScreen screen, string? remeasureProfileId = null) => Shows.Add(screen);
    }
}
