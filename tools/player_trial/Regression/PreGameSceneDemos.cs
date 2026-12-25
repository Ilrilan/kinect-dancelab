// Regression/PreGameSceneDemos.cs — помощники показов сцены прогона pregame (К16-c, нарезка
// водителей регрессий, specs/player/trial-architecture.md): показ точки быстрой проверки
// и показов места полной настройки. Тела из локальных функций RunPreGameRegression перенесены
// слово в слово (К16, строка T111f8y–T111f8af); обращение к членам окна — через window,
// к журналу проверок — через checks, к статическим членам окна — через MainWindow.

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>Помощники показов сцены прогона pregame: CheckDrivePoint, SetupDrivePass,
    /// SetupPlaceWait, SetupEnterPoints, SetupReachAccuracyLow.</summary>
    internal sealed class PreGameSceneDemos
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        // макет быстрой проверки в координатах окна (S114): прежний захваченный local checkMock —
        // пишется сценарием входа и группой «Проверка сцены», читается CheckDrivePoint и шагом (г)
        private Rect checkMock;

        /// <summary>Макет быстрой проверки в координатах окна (S114): прежний захваченный local
        /// checkMock — сценарий входа и группа «Проверка сцены» пишут, CheckDrivePoint читает.</summary>
        public Rect CheckMock { get => checkMock; set => checkMock = value; }

        // предел тика показов места: прежний захваченный local setupPassTicks — корень вычисляет
        // его из времени удержания настроек и задаёт демо-классу до показов
        private int setupPassTicks;

        /// <summary>Предел тика показов места (прежний захваченный local setupPassTicks):
        /// корень вычисляет его из tuning.HoldSec и задаёт до первого SetupDrivePass.</summary>
        public int SetupPassTicks { get => setupPassTicks; set => setupPassTicks = value; }

        public PreGameSceneDemos(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        // Показ одной точки проверки: offsetXpx — горизонтальный сдвиг демо-луча в
        // пикселях окна. Остановка луча наступает через StillHoldSec 0,3 с после смены
        // позы (плюс разгон сглаживания), приём — ещё через время удержания из настроек
        // (S125, T110ac, T110ae4): 220 тиков (7,3 с) на точку покрывают запасом. UpdateGestures идёт рядом с
        // тиком проверки: на проверке он подаёт пустую плоскость (курсор спрятан) —
        // его проверка (в) ниже. Часы проверки — те же, что копят удержание (S114).
        public void CheckDrivePoint(int index, double offsetXpx)
        {
            var (pointU, pointV) = SceneCheckFeature.SceneCheckPoints[index];
            var circleX = checkMock.Left + (pointU * checkMock.Width);
            var circleY = checkMock.Top + ((1.0 - pointV) * checkMock.Height);
            window.gestureDemoPose = GestureDemo.PointAt(
                circleX + offsetXpx, circleY, window.shell.ActualWidth, window.shell.ActualHeight);
            for (var ticks = 0; ticks < 220 && window.sceneCheckFeature.sceneCheckIndex == index && window.sceneCheckFeature.sceneCheckActive; ticks++)
            {
                window.UpdateGestures();
                window.StepSceneCheck(1.0 / 30.0);
            }

            window.gestureDemoPose = null;
            window.StepSceneCheck(1.0 / 30.0); // рука убрана: Still падает, следующий показ ждёт сдвига
        }

        // Показы места (S112, T110s2; места S128, T110af3c): точки с текущей точки места,
        // offsetXpx — горизонтальный сдвиг демо-луча в пикселях окна с чередованием
        // знака по точкам внутри места (точки 1, 3, 5 — со сдвигом, точки 2, 4 — в другую
        // сторону; ноль — все точки точные), shiftXM — сдвиг демо-человека в зону места
        // (S128): тот же человек стоит в зоне и показывает.
        // Остановка луча наступает через StillHoldSec 0,3 с после смены позы (плюс разгон
        // сглаживания), приём — ещё через время удержания из настроек (S125, T110ac,
        // T110ae4): предел тика — удержание из настроек с запасом на остановку и разгон.
        // UpdateGestures идёт рядом с тиком настройки: на шаге показов он подаёт пустую
        // плоскость (курсор спрятан) — его проверка (г) ниже.
        public void SetupDrivePass(double offsetXpx, double shiftXM)
        {
            window.shell.UpdateLayout();
            for (var i = 0; i < SceneSetupState.Targets.Length
                && window.sceneSetupState.Stage == SceneSetupStage.Points && window.sceneSetupState.SceneSetupPoint < SceneSetupState.Targets.Length; i++)
            {
                var pointBefore = window.sceneSetupState.SceneSetupPoint;
                var (targetU, targetV) = SceneSetupState.Targets[pointBefore];
                var aimsBefore = window.sceneSetupState.Aims.Count;
                var pointOffsetPx = pointBefore % 2 == 0 ? offsetXpx : -offsetXpx; // точки 1, 3, 5 — со сдвигом, 2, 4 — в другую сторону
                window.gestureDemoPose = GestureDemo.PointAt(
                    (targetU * window.shell.ActualWidth) + pointOffsetPx,
                    (1.0 - targetV) * window.shell.ActualHeight,
                    window.shell.ActualWidth, window.shell.ActualHeight, shiftXM);
                for (var ticks = 0; ticks < setupPassTicks && window.sceneSetupState.Aims.Count == aimsBefore; ticks++)
                {
                    window.UpdateGestures();
                    window.StepSceneSetup(1.0 / 30.0);
                }

                window.gestureDemoPose = null;
                window.StepSceneSetup(1.0 / 30.0); // рука убрана: Still падает, следующий показ ждёт сдвига
                checks.Assert(window.sceneSetupState.Aims.Count == aimsBefore + 1,
                    "точка " + (pointBefore + 1).ToString(inv) + " из 5, круг "
                        + window.sceneSetupState.SceneSetupRound.ToString(inv) + ", место «"
                        + window.SceneSetupPlaceName(window.sceneSetupState.Place) + "» принята по точке остановки",
                    "показов места=" + window.sceneSetupState.PassAims.Count.ToString(inv)
                    + ", всего=" + window.sceneSetupState.Aims.Count.ToString(inv));
            }
        }

        // Ожидание шага места (S128, T110af3c): демо-человек встаёт в зону текущего места,
        // 33 тика (1,1 с) — непрерывные SetupPlaceSettleSec 1,0 в зоне открывают показы;
        // поза остаётся: показы места идут тем же сдвинутым человеком.
        public void SetupPlaceWait()
        {
            if (window.sceneSetupState.Stage != SceneSetupStage.Place)
            {
                return;
            }

            window.gestureDemoPose = GestureDemo.PointAt(
                window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0,
                window.shell.ActualWidth, window.shell.ActualHeight, window.SceneSetupDemoShiftM(window.sceneSetupState.Place));
            for (var ticks = 0; ticks < 33 && window.sceneSetupState.Stage == SceneSetupStage.Place; ticks++)
            {
                window.StepSceneSetup(1.0 / 30.0);
            }

            checks.Assert(window.sceneSetupState.Stage == SceneSetupStage.Points,
                "место «" + window.SceneSetupPlaceName(window.sceneSetupState.Place) + "», круг "
                    + window.sceneSetupState.SceneSetupRound.ToString(inv) + ": секунда в зоне открыла показы",
                "stage=" + window.sceneSetupState.Stage);
        }

        // Вход в шаг показов повторного захода: диагональ — текущая ступень сцены,
        // «Дальше ›» и кивок «Готов» (кнопка найдена, ответ головой решает окно, S121).
        public void SetupEnterPoints()
        {
            window.StartSceneSetup();
            var next = MainWindow.FindButtonByText(window.preGame.Root, "Дальше ›");
            checks.Assert(next != null, "«Дальше ›» повторного входа найдена", "screen=" + window.preGame.CurrentScreen);
            next!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready,
                "повторный вход открыт с шага готовности", "step=" + window.preGame.SetupStep);
            window.DriveGestures(GestureDemo.Stance(), 26);
            window.DriveGestures(GestureDemo.Nod(-0.10), 15);
            checks.Assert(window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Points,
                "кивок открыл шаг показов повторного входа", "step=" + window.preGame.SetupStep);
        }

        // (9) ответы на «Точность низка» без мыши (S121, S130, T110af3c): покачивание —
        // «Сохранить как есть», голос «нет» — «Сохранить как есть», голос «да» —
        // «Повторить настройку»; каждое — с нового восхождения до шага
        public void SetupReachAccuracyLow(double setupShiftPx)
        {
            SetupEnterPoints();
            for (var pass = 0; pass < SceneSetupState.SetupMaxRounds * 3; pass++) // шесть мест двух кругов
            {
                SetupPlaceWait();
                SetupDrivePass(setupShiftPx, window.SceneSetupDemoShiftM(window.sceneSetupState.Place));
                for (var ticks = 0; ticks < 120 && window.sceneSetupState.SceneSetupPauseUntil > 0.0; ticks++)
                {
                    window.StepSceneSetup(1.0 / 30.0);
                }
            }

            checks.Assert(window.sceneSetupState.Stage == SceneSetupStage.AccuracyLow,
                "снова у шага «Точность низка»", "stage=" + window.sceneSetupState.Stage);
        }
    }
}
