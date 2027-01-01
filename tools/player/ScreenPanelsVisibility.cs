// ScreenPanelsVisibility.cs — показ и скрытие фиксированных панелей по экрану. Вынесено из
// PreGameChrome.Show (T111f8sl27, specs/player/architecture.md): блок видимостей панелей
// перенесён слово в слово, элементы панелей тип получает конструктором. С T112s-b3 набор
// панелей экрана читает из таблицы дескрипторов ScreenTable (принцип 7), правило шага
// точек и постоянная подсказка остаются здесь.

using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace DanceLab.Player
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

        /// <summary>Ставит видимости панелей по набору из дескриптора (T112s-b3); подсказка
        /// видна всегда; слой точек и верхняя строка показаны только на «Полной настройке
        /// сцены» на шаге точек.</summary>
        public void Show(PreGameScreen screen, SceneSetupStep sceneSetupStep)
        {
            IReadOnlyList<PanelId> panels = ScreenTable.Describe(screen).VisiblePanels;
            bool pointsStep = sceneSetupStep == SceneSetupStep.Points;
            loginScreen.Visibility = panels.Contains(PanelId.Login) ? Visibility.Visible : Visibility.Collapsed;
            measuresScreen.Visibility = panels.Contains(PanelId.Measures) ? Visibility.Visible : Visibility.Collapsed;
            statusHint.Visibility = Visibility.Visible; // подсказка видна и на «Изменить» (правка T110y2f)
            tutorialMentorPanel.Visibility = panels.Contains(PanelId.Mentor) ? Visibility.Visible : Visibility.Collapsed;
            sceneCheckScreen.Visibility = panels.Contains(PanelId.SceneCheck) ? Visibility.Visible : Visibility.Collapsed;
            sceneSetupScreen.Visibility = panels.Contains(PanelId.SceneSetup) ? Visibility.Visible : Visibility.Collapsed;
            scene3dScreen.Visibility = panels.Contains(PanelId.Scene3d) ? Visibility.Visible : Visibility.Collapsed;
            sceneParamsTable.Visibility = panels.Contains(PanelId.SceneParamsTable) ? Visibility.Visible : Visibility.Collapsed;
            sceneSetupPointsLayer.Visibility = panels.Contains(PanelId.PointsLayer) && pointsStep ? Visibility.Visible : Visibility.Hidden;
            sceneSetupTopStrip.Visibility = panels.Contains(PanelId.TopStrip) && pointsStep ? Visibility.Visible : Visibility.Hidden;
        }
    }
}
