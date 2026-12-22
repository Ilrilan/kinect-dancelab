// Regression/PreGameSceneSetupPointsRegression.cs — сегмент «точный круг по трём местам,
// итог и файл сцены» прогона pregame (К16-g, часть 2 из 2, нарезка водителей регрессий,
// specs/player/trial-architecture.md): показы центра первого круга, шаг места лево —
// вне зоны шаг держится, вход в зону открывает показы, показ вне зоны не принят, точки
// левого места, правое место, «Сцена настроена», файл сцены с известными числами
// (ошибка центра меньше 0,05 м, средняя меньше 0,02 м), автоуход в меню через четыре
// секунды. Продолжает шаг показов, открытый предыдущим сегментом: экран не
// переоткрывается. Код перенесён слово в слово (К16, строка T111f8y–T111f8af); обращение
// к членам окна — через window, к журналу проверок — через checks, к помощникам показов
// сцены — через demos.

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>Сегмент «точный круг по трём местам, итог и файл сцены» прогона pregame:
    /// показы центра и двух мест, итог «Сцена настроена», границы файла сцены, автоуход
    /// в меню (S112, S113, S126, S128, T110ac, T110af3c).</summary>
    internal sealed class PreGameSceneSetupPointsRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly PreGameSceneDemos demos;
        private readonly CultureInfo inv;

        public PreGameSceneSetupPointsRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, PreGameSceneDemos demos, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.demos = demos;
            this.inv = inv;
        }

        internal void SetupDrivePass(double offsetXpx, double shiftXM) => demos.SetupDrivePass(offsetXpx, shiftXM); // internal: Regression/PreGameRegression (К16-g)
        internal void SetupPlaceWait() => demos.SetupPlaceWait(); // internal: Regression/PreGameRegression (К16-g)
        internal void SetupEnterPoints() => demos.SetupEnterPoints(); // internal: Regression/PreGameRegression (К16-g)

        public void Run()
        {
            var setupPassTicks = (int)Math.Ceiling(window.TuningForChecks.HoldSec * 30) + 120;
            demos.SetupPassTicks = setupPassTicks;
            // (1) показы центра первого круга (S112, S128, T110af3c): пять точек приняты,
            // следующий шаг — место лево
            SetupDrivePass(0.0, 0.0);
            checks.Assert(window.sceneSetupAims.Count == 5
                    && window.SceneSetupStageForChecks == SceneSetupStage.Place
                    && window.SceneSetupPlaceForChecks == SceneSetupPlace.Left
                    && window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Place
                    && window.preGame.SceneSetupPlaceTitleText == MainWindow.SceneSetupPlaceTitleLeft,
                "после пяти показов центра открыт шаг места «Сместитесь на шаг влево»",
                "показов=" + window.sceneSetupAims.Count.ToString(inv)
                + ", stage=" + window.SceneSetupStageForChecks + ", место=" + window.SceneSetupPlaceForChecks
                + ", заголовок=«" + window.preGame.SceneSetupPlaceTitleText + "»");
            checks.Assert(!window.gestures.CursorVisible,
                "во время показов курсор жеста не показывается (S112, T110s2)",
                "курсор=" + window.gestures.CursorVisible);

            // (2) шаг места держится, пока игрок вне зоны (S128, T110af3c): 0,25 м в сторону
            // левого плеча — 2 секунды тиков, шаг места и показы на месте
            window.GestureDemoPoseForChecks = GestureDemo.PointAt(
                window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0,
                window.shell.ActualWidth, window.shell.ActualHeight, 0.25);
            for (var ticks = 0; ticks < 60; ticks++)
            {
                window.StepSceneSetup(1.0 / 30.0);
            }

            checks.Assert(window.SceneSetupStageForChecks == SceneSetupStage.Place && window.sceneSetupAims.Count == 5,
                "вне зоны (0,25 м) шаг места держится: показы не начинаются",
                "stage=" + window.SceneSetupStageForChecks + ", показов=" + window.sceneSetupAims.Count.ToString(inv)
                + ", осталось=«" + window.preGame.SceneSetupPlaceRemainingText + "»");

            // (3) вход в зону (S128, T110af3c): 0,60 м в сторону левого плеча — на 0,9 с
            // ещё шаг места (выдержка SetupPlaceSettleSec 1,0), на 1,1 с — показы
            window.GestureDemoPoseForChecks = GestureDemo.PointAt(
                window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0,
                window.shell.ActualWidth, window.shell.ActualHeight, 0.60);
            for (var ticks = 0; ticks < 27; ticks++)
            {
                window.StepSceneSetup(1.0 / 30.0);
            }

            checks.Assert(window.SceneSetupStageForChecks == SceneSetupStage.Place,
                "0,9 секунды в зоне — шаг места ещё открыт (выдержка не прошла)",
                "stage=" + window.SceneSetupStageForChecks + ", тиков=27");
            for (var ticks = 0; ticks < 6; ticks++)
            {
                window.StepSceneSetup(1.0 / 30.0);
            }

            checks.Assert(window.SceneSetupStageForChecks == SceneSetupStage.Points
                    && window.SceneSetupPlaceForChecks == SceneSetupPlace.Left
                    && window.preGame.SceneSetupCounterText == "1 из 5",
                "1,1 секунда в зоне — показы левого места с первой точки",
                "stage=" + window.SceneSetupStageForChecks + ", место=" + window.SceneSetupPlaceForChecks
                + ", счётчик=" + window.preGame.SceneSetupCounterText);

            // (4) показ вне зоны не принимается (S128, T110af3c): 0,25 м от центра — 3 секунды
            // тиков, строка состояния зовёт вернуться, показ не принят; вернулся на 0,60 —
            // показ принят, строка состояния снова «Точка N из 5»
            var zoneAimsBefore = window.sceneSetupAims.Count;
            window.GestureDemoPoseForChecks = GestureDemo.PointAt(
                window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0,
                window.shell.ActualWidth, window.shell.ActualHeight, 0.25);
            for (var ticks = 0; ticks < 90; ticks++)
            {
                window.StepSceneSetup(1.0 / 30.0);
            }

            checks.Assert(window.sceneSetupAims.Count == zoneAimsBefore && window.SceneSetupZoneAskedForChecks
                    && window.preGame.SceneSetupPointLineText == MainWindow.SceneSetupZoneReturnLeft,
                "показ вне зоны не принят: строка состояния «Вернитесь на шаг влево»",
                "показов=" + window.sceneSetupAims.Count.ToString(inv)
                + ", зовёт вернуться=" + window.SceneSetupZoneAskedForChecks
                + ", строка=«" + window.preGame.SceneSetupPointLineText + "»");
            window.GestureDemoPoseForChecks = GestureDemo.PointAt(
                window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0,
                window.shell.ActualWidth, window.shell.ActualHeight, 0.60);
            for (var ticks = 0; ticks < 10 && window.SceneSetupZoneAskedForChecks; ticks++)
            {
                window.StepSceneSetup(1.0 / 30.0); // возврат в зону: строка состояния снова «Точка N из 5»
            }

            checks.Assert(!window.SceneSetupZoneAskedForChecks && window.preGame.SceneSetupPointLineText == "Точка 1 из 5",
                "вернулся в зону — строка состояния снова «Точка 1 из 5»",
                "зовёт вернуться=" + window.SceneSetupZoneAskedForChecks
                + ", строка=«" + window.preGame.SceneSetupPointLineText + "»");
            for (var ticks = 0; ticks < setupPassTicks && window.sceneSetupAims.Count == zoneAimsBefore; ticks++)
            {
                window.UpdateGestures();
                window.StepSceneSetup(1.0 / 30.0);
            }

            checks.Assert(window.sceneSetupAims.Count == zoneAimsBefore + 1
                    && window.preGame.SceneSetupPointLineText == "Точка 2 из 5",
                "вернулся в зону — показ принят, строка состояния «Точка 2 из 5»",
                "показов=" + window.sceneSetupAims.Count.ToString(inv)
                + ", строка=«" + window.preGame.SceneSetupPointLineText + "»");

            // (5) остальные точки левого места (S113, T110af3c): пять показов места приняты,
            // следующий шаг — место право
            SetupDrivePass(0.0, 0.60);
            checks.Assert(window.sceneSetupAims.Count == 10
                    && window.SceneSetupStageForChecks == SceneSetupStage.Place
                    && window.SceneSetupPlaceForChecks == SceneSetupPlace.Right
                    && window.preGame.SceneSetupPlaceTitleText == MainWindow.SceneSetupPlaceTitleRight,
                "после пяти показов левого места открыт шаг места «Сместитесь на шаг вправо»",
                "показов=" + window.sceneSetupAims.Count.ToString(inv)
                + ", место=" + window.SceneSetupPlaceForChecks
                + ", заголовок=«" + window.preGame.SceneSetupPlaceTitleText + "»");

            // (6) правое место (S128, T110af3c): 0,60 м в сторону правого плеча — показы
            // начинаются через секунду в зоне; пять точек точными лучами — «Сцена настроена»
            window.GestureDemoPoseForChecks = GestureDemo.PointAt(
                window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0,
                window.shell.ActualWidth, window.shell.ActualHeight, -0.60);
            for (var ticks = 0; ticks < 33 && window.SceneSetupStageForChecks == SceneSetupStage.Place; ticks++)
            {
                window.StepSceneSetup(1.0 / 30.0);
            }

            checks.Assert(window.SceneSetupStageForChecks == SceneSetupStage.Points && window.SceneSetupPlaceForChecks == SceneSetupPlace.Right,
                "правое место: секунда в зоне открыла показы",
                "stage=" + window.SceneSetupStageForChecks + ", место=" + window.SceneSetupPlaceForChecks);
            SetupDrivePass(0.0, -0.60);
            checks.Assert(window.sceneSetupAims.Count == 15
                    && window.SceneSetupStageForChecks == SceneSetupStage.Done
                    && window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Done
                    && window.preGame.SceneSetupDoneButton != null
                    && window.preGame.SceneSetupHintText == "Сцена настроена"
                    && window.preGame.SceneSetupResultText.StartsWith("Среднее смещение", StringComparison.Ordinal),
                "точные показы трёх мест завершают настройку: шаг Done, «Сцена настроена» (S126, T110ac)",
                "показов=" + window.sceneSetupAims.Count.ToString(inv)
                + ", stage=" + window.SceneSetupStageForChecks + ", hint=«" + window.preGame.SceneSetupHintText + "»"
                + ", result=«" + window.preGame.SceneSetupResultText + "»");
            window.preGame.SceneSetupDoneButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(!window.SceneSetupActiveForChecks && window.preGame.CurrentScreen == PreGameScreen.Menu,
                "после итога настройки кнопка «Готов» открывает главное меню (S126, T110ac)",
                "screen=" + window.preGame.CurrentScreen + ", active=" + window.SceneSetupActiveForChecks);
            var demoCenter = GestureDemo.Scene.Center;
            var setupSavedScene = SceneStore.Load(window.ScenePathForChecks).Current;
            var savedCenterError = setupSavedScene.Screen == null ? double.MaxValue : Math.Sqrt(
                Math.Pow(setupSavedScene.Screen.Center.X - demoCenter.X, 2)
                + Math.Pow(setupSavedScene.Screen.Center.Y - demoCenter.Y, 2)
                + Math.Pow(setupSavedScene.Screen.Center.Z - demoCenter.Z, 2));
            checks.Assert(setupSavedScene.Screen != null && savedCenterError < 0.05,
                "сцена в файле с ошибкой центра меньше 0,05 метра относительно экрана демо-сцены",
                "ошибка центра=" + savedCenterError.ToString("0.0000", inv) + " м");
            checks.Assert(Math.Abs(setupSavedScene.DiagonalIn - 65.0) < 1e-9,
                "выбранная диагональ записана в сцену",
                "diagonalIn=" + setupSavedScene.DiagonalIn.ToString("0.0", inv));
            checks.Assert(!double.IsNaN(setupSavedScene.CheckErrorM) && setupSavedScene.CheckErrorM < 0.02,
                "сцена в файле со средней ошибкой меньше 0,02 метра",
                "checkErrorM=" + setupSavedScene.CheckErrorM.ToString("0.0000", inv) + " м");

            // снова шаг итога: автоуход в меню через SceneSetupDoneSec 4 секунды
            // (130 тиков по 1/30 с покрывают срок с запасом) (S126, T110ac)
            window.StartSceneSetup();
            window.ShowSceneSetupDone("Сцена настроена", "Среднее смещение 2.0 см");
            for (var ticks = 0; ticks < 130; ticks++)
            {
                window.StepSceneSetup(1.0 / 30.0);
            }

            checks.Assert(!window.SceneSetupActiveForChecks && window.preGame.CurrentScreen == PreGameScreen.Menu,
                "итог настройки уходит в меню сам через четыре секунды (S126, T110ac)",
                "screen=" + window.preGame.CurrentScreen + ", active=" + window.SceneSetupActiveForChecks);
        }
    }
}
