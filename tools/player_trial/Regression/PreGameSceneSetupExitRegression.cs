// Regression/PreGameSceneSetupExitRegression.cs — сегмент «выходы полной настройки и «3D сцена»»
// прогона pregame (К16-h, нарезка водителей регрессий, specs/player/trial-architecture.md):
// «‹ Назад» полной настройки ведёт в главное меню без записи файла сцены; полная настройка
// без плоскости не показывает курсор жеста; «3D сцена» главного меню открывает аксонометрию
// (вид можно вращать): с файлом сцены рисует экран, сенсоры, пол и игрока, без сцены —
// только пол и скелеты с подписью «Сцена не настроена». Код перенесён слово в слово (К16,
// строка T111f8y–T111f8af); обращение к членам окна — через window, к журналу проверок —
// через checks, к проверкам интерфейса — через ui.

using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>Сегмент «выходы полной настройки и «3D сцена»» прогона pregame: «‹ Назад»
    /// полной настройки ведёт в главное меню без записи файла сцены, настройка без плоскости
    /// не показывает курсор жеста, «3D сцена» открывает аксонометрию с файлом сцены и без
    /// него (S112, S118, S122, S125, S155, T109t2, T109t5d, T110ab).</summary>
    internal sealed class PreGameSceneSetupExitRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameSceneSetupExitRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public void Run()
        {
            // 1c-назад (S112, T109t2): «‹ Назад» полной настройки ведёт в главное меню
            // без сохранения — файл сцены и число версий не меняются; показ за 20 тиков
            // (0,67 с — меньше остановки 0,3 с и удержания 3 с, S125) не принимается
            var sceneBeforeBack = SceneStore.Load(window.ScenePathForChecks);
            window.StartSceneSetup();
            var backNext = MainWindow.FindButtonByText(window.preGame.Root, "Дальше ›");
            checks.Assert(backNext != null, "«Дальше ›» повторного входа найдена", "screen=" + window.preGame.CurrentScreen);
            backNext!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var backReady = MainWindow.FindButtonByText(window.preGame.Root, "Готов");
            checks.Assert(backReady != null, "«Готов» повторного входа найдена", "screen=" + window.preGame.CurrentScreen);
            backReady!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.GestureDemoPoseForChecks = window.GesturePointAt(window.shell.ActualWidth * 0.1, window.shell.ActualHeight * 0.1);
            for (var ticks = 0; ticks < 20; ticks++)
            {
                window.StepSceneSetup(1.0 / 30.0);
            }

            window.GestureDemoPoseForChecks = null;
            checks.Assert(window.sceneSetupAims.Count == 0, "показ без удержания (рука движется время больше удержания из настроек) не принят",
                "показов=" + window.sceneSetupAims.Count.ToString(inv));
            window.preGame.GoBack();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "«‹ Назад» полной настройки ведёт в главное меню", "screen=" + window.preGame.CurrentScreen);
            var sceneAfterBack = SceneStore.Load(window.ScenePathForChecks);
            checks.Assert(sceneAfterBack.Versions.Count == sceneBeforeBack.Versions.Count
                    && Math.Abs(sceneAfterBack.Current.DiagonalIn - sceneBeforeBack.Current.DiagonalIn) < 1e-9,
                "«‹ Назад» полной настройки не пишет сцену",
                "версий было=" + sceneBeforeBack.Versions.Count.ToString(inv)
                + ", стало=" + sceneAfterBack.Versions.Count.ToString(inv));

            // полная настройка без плоскости (specs/player/trial-scene-change.md, S122, T110ab):
            // с выключателем «плоскости нет» (включается и снимается как в шагах T109u)
            // курсор жеста на шаге диагонали не показывается, хотя демо-рука указывает
            // на «Дальше ›», — иначе кивок при поднятой руке нажимал бы чужую кнопку
            window.StartSceneSetup();
            window.shell.UpdateLayout();
            var noPlaneNext = MainWindow.FindButtonByText(window.preGame.Root, "Дальше ›");
            checks.Assert(noPlaneNext != null, "«Дальше ›» шага диагонали найдена для проверки без плоскости",
                "screen=" + window.preGame.CurrentScreen);
            window.GestureSceneSuppressedForChecks = true;
            window.gestures.Reset();
            var noPlaneSteps = window.gestures.StepCount;
            var noPlaneAim = window.GestureAimAt(noPlaneNext!);
            window.DriveGestures(window.GesturePointAt(noPlaneAim.X, noPlaneAim.Y), 9);
            checks.Assert(window.gestures.StepCount > noPlaneSteps && !window.gestures.CursorVisible,
                "полная настройка без плоскости: курсор не показывается",
                "StepCount+" + (window.gestures.StepCount - noPlaneSteps).ToString(inv)
                + ", курсор=" + window.gestures.CursorVisible);
            window.GestureSceneSuppressedForChecks = false;
            window.preGame.GoBack();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "выход с настройки после проверки без плоскости ведёт в главное меню",
                "screen=" + window.preGame.CurrentScreen);

            // 1c-3d (specs/player/trial-scene.md, S118, T109t2): «3D сцена» главного меню
            // открывает аксонометрию, не заглушку; с сценой рисуются телевизор, сенсор, пол
            // и игрок; без сцены — только пол и скелеты с подписью «Сцена не настроена»
            var scene3dButton = MainWindow.FindButtonByText(window.preGame.Root, "3D сцена");
            checks.Assert(scene3dButton != null, "кнопка «3D сцена» главного меню найдена",
                "screen=" + window.preGame.CurrentScreen);
            scene3dButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Scene3d,
                "«3D сцена» открывает аксонометрию, не заглушку", "screen=" + window.preGame.CurrentScreen);
            window.shell.UpdateLayout();
            ui.AssertScreenFits("3D сцена");
            // целей ровно три (шапка с «Нет»: «Нет», «‹ Главное» и плашка профиля, S155), кнопки главного меню
            // чужими целями не остались (дефект критика T109t5d)
            var scene3dTargets = window.CollectGestureTargets(window.preGame.GestureRoot!);
            checks.Assert(scene3dTargets.Count == 3,
                "на «3D сцене» целей три: шапка с «Нет», «‹ Главное» и плашка профиля (S155)",
                "целей=" + scene3dTargets.Count.ToString(inv));
            var scene3dMenuLeftovers = scene3dTargets
                .Select(t => t.Element as Button)
                .Where(b => b != null && b.Content is TextBlock menuLabel
                    && (menuLabel.Text == "Танцевать" || menuLabel.Text == "Обучение"
                        || menuLabel.Text == "Настройка сцены" || menuLabel.Text == "Параметры сцены"))
                .Select(b => b!.Content is TextBlock label ? label.Text : string.Empty)
                .Distinct()
                .ToList();
            checks.Assert(scene3dMenuLeftovers.Count == 0,
                "кнопок главного меню среди целей «3D сцены» нет",
                "чужих целей=" + scene3dMenuLeftovers.Count.ToString(inv)
                + (scene3dMenuLeftovers.Count > 0 ? ": " + string.Join(", ", scene3dMenuLeftovers) : string.Empty));
            var scene3dSummary = window.preGame.Scene3dCanvas.AxonSummary();
            checks.Assert(scene3dSummary.Screen && scene3dSummary.Sensors && scene3dSummary.Floor
                    && scene3dSummary.Player && scene3dSummary.Shapes >= 20,
                "3D сцена рисует экран, сенсор, пол и игрока",
                "фигур=" + scene3dSummary.Shapes.ToString(inv)
                + ", экран=" + scene3dSummary.Screen
                + ", сенсор=" + scene3dSummary.Sensors
                + ", пол=" + scene3dSummary.Floor
                + ", игрок=" + scene3dSummary.Player);
            checks.Assert(Math.Abs(window.preGame.Scene3dCanvas.AxonViewYawDegrees() - 32.0) < 1e-9,
                "вид аксонометрии стоит на начальном азимуте",
                "yaw=" + window.preGame.Scene3dCanvas.AxonViewYawDegrees().ToString("0.0", inv));
            window.preGame.Scene3dCanvas.RotateAxon(20.0, -8.0);
            checks.Assert(Math.Abs(window.preGame.Scene3dCanvas.AxonViewYawDegrees() - 52.0) < 1e-9
                    && Math.Abs(window.preGame.Scene3dCanvas.AxonViewPitchDegrees() - 14.0) < 1e-9,
                "вид аксонометрии вращается",
                "yaw=" + window.preGame.Scene3dCanvas.AxonViewYawDegrees().ToString("0.0", inv)
                + ", pitch=" + window.preGame.Scene3dCanvas.AxonViewPitchDegrees().ToString("0.0", inv));
            window.preGame.Scene3dCanvas.RotateAxon(-20.0, 8.0);
            window.preGame.GoBack();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "«‹ Назад» с 3D сцены ведёт в главное меню", "screen=" + window.preGame.CurrentScreen);
            window.preGame.SetScene(SceneSettings.Empty);
            window.preGame.Show(PreGameScreen.Scene3d);
            window.shell.UpdateLayout();
            var scene3dEmpty = window.preGame.Scene3dCanvas.AxonSummary();
            checks.Assert(!scene3dEmpty.Screen && !scene3dEmpty.Player && scene3dEmpty.Shapes > 0,
                "без сцены 3D рисует только пол и скелеты",
                "фигур=" + scene3dEmpty.Shapes.ToString(inv)
                + ", экран=" + scene3dEmpty.Screen + ", игрок=" + scene3dEmpty.Player);
            checks.Assert(window.preGame.Scene3dCaptionVisibility == Visibility.Visible,
                "без сцены подпись «Сцена не настроена» видна",
                "caption=" + window.preGame.Scene3dCaptionVisibility);
            window.preGame.SetScene(window.SceneForChecks = SceneStore.Load(window.ScenePathForChecks).Current);
            window.preGame.Show(PreGameScreen.Menu); // продолжение регрессии — из главного меню
        }
    }
}
