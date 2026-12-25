// ScreenPanelsVisibility.cs — показ и скрытие фиксированных панелей по экрану. Вынесено из
// PreGameChrome.Show (T111f8sl27, specs/player/trial-architecture.md): блок видимостей панелей
// перенесён слово в слово, элементы панелей тип получает конструктором.

using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>
    /// Показ и скрытие фиксированных панелей по экрану (S140): у экранов до трека есть набор
    /// постоянных панелей, видимость каждой определяется текущим экраном (T111f8sl27). Тип
    /// состояния не держит, строится на вызов.
    /// </summary>
    internal sealed class ScreenPanelsVisibility
    {
        private readonly Grid loginScreen;
        private readonly Grid measuresScreen;
        private readonly TextBlock statusHint;
        private readonly Border tutorialMentorPanel;
        private readonly Grid sceneCheckScreen;
        private readonly Grid sceneSetupScreen;
        private readonly Grid scene3dScreen;
        private readonly Grid sceneParamsTable;
        private readonly Canvas sceneSetupPointsLayer;
        private readonly StackPanel sceneSetupTopStrip;

        /// <summary>Набор панелей экранов до трека; видимость каждой ставит Show.</summary>
        public ScreenPanelsVisibility(
            Grid loginScreen,
            Grid measuresScreen,
            TextBlock statusHint,
            Border tutorialMentorPanel,
            Grid sceneCheckScreen,
            Grid sceneSetupScreen,
            Grid scene3dScreen,
            Grid sceneParamsTable,
            Canvas sceneSetupPointsLayer,
            StackPanel sceneSetupTopStrip)
        {
            this.loginScreen = loginScreen;
            this.measuresScreen = measuresScreen;
            this.statusHint = statusHint;
            this.tutorialMentorPanel = tutorialMentorPanel;
            this.sceneCheckScreen = sceneCheckScreen;
            this.sceneSetupScreen = sceneSetupScreen;
            this.scene3dScreen = scene3dScreen;
            this.sceneParamsTable = sceneParamsTable;
            this.sceneSetupPointsLayer = sceneSetupPointsLayer;
            this.sceneSetupTopStrip = sceneSetupTopStrip;
        }

        /// <summary>Ставит видимости панелей по экрану; слой точек и верхняя строка показаны
        /// только на «Полной настройке сцены» на шаге точек.</summary>
        public void Show(PreGameScreen screen, PreGameChrome.SceneSetupStep sceneSetupStep)
        {
            loginScreen.Visibility = screen == PreGameScreen.Login ? Visibility.Visible : Visibility.Collapsed;
            measuresScreen.Visibility = screen == PreGameScreen.Measures ? Visibility.Visible : Visibility.Collapsed;
            statusHint.Visibility = Visibility.Visible; // подсказка видна и на «Изменить» (правка T110y2f)
            tutorialMentorPanel.Visibility = screen == PreGameScreen.Tutorial ? Visibility.Visible : Visibility.Collapsed;
            sceneCheckScreen.Visibility = screen == PreGameScreen.SceneCheck ? Visibility.Visible : Visibility.Collapsed;
            sceneSetupScreen.Visibility = screen == PreGameScreen.SceneSetup ? Visibility.Visible : Visibility.Collapsed;
            scene3dScreen.Visibility = screen == PreGameScreen.Scene3d ? Visibility.Visible : Visibility.Collapsed;
            sceneParamsTable.Visibility = screen == PreGameScreen.SceneParams ? Visibility.Visible : Visibility.Collapsed;
            sceneSetupPointsLayer.Visibility = screen == PreGameScreen.SceneSetup
                && sceneSetupStep == PreGameChrome.SceneSetupStep.Points ? Visibility.Visible : Visibility.Hidden;
            sceneSetupTopStrip.Visibility = screen == PreGameScreen.SceneSetup
                && sceneSetupStep == PreGameChrome.SceneSetupStep.Points ? Visibility.Visible : Visibility.Hidden;
        }
    }
}
