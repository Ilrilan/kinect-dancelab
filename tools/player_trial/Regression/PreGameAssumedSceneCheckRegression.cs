// Regression/PreGameAssumedSceneCheckRegression.cs — блок «проверка без сцены и плоскость
// по предположению» сегмента «Проверка сцены» прогона pregame (нарезка сегмента на
// файлы-сценарии, specs/player/trial-architecture.md): предложение проверки без сцены
// с ответом головой, кивок и покачивание на нём, голос «да» и «нет», плоскость курсора
// по экрану по предположению (S120) и null без направления корпуса. Код перенесён слово
// в слово из PreGameSceneCheckRegression.cs (T111f8sr); обращение к членам окна — через
// window, к журналу проверок — через checks, к помощникам интерфейса — через ui.

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using DanceLab.Voice;

namespace PlayerTrial
{
    /// <summary>Блок «проверка без сцены и плоскость по предположению» сегмента «Проверка
    /// сцены» прогона pregame: предложение проверки без сцены с ответами головой и голосом,
    /// плоскость курсора по предположению (S120).</summary>
    internal sealed class PreGameAssumedSceneCheckRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameAssumedSceneCheckRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public void Run()
        {
            // 1c-без-экрана (specs/player/trial-scene.md, S114, S121, T110b): сцены нет —
            // после входа показывается предложение «Настроить сцену»/«Позже», ответ дают
            // головой. Живого входа с сессией в регрессии нет (без сенсора EnterAs ничего
            // не открывает): вызов с пустой сценой остаётся в меню, экран и ответ головой
            // проверяют теми же командами, что зовёт окно
            window.SceneForChecks = SceneSettings.Empty;
            window.SaveScene();
            window.preGame.SetScene(window.SceneForChecks);
            window.preGame.Show(PreGameScreen.Menu);
            window.OpenSceneCheckAfterLogin();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "без сенсорной сессии предложение проверки после входа не открывается (S114)",
                "screen=" + window.preGame.CurrentScreen);
            window.preGame.Show(PreGameScreen.SceneCheck);
            window.preGame.SetSceneCheckNoScreen(true);
            window.shell.UpdateLayout();
            ui.AssertScreenFits("проверка без сцены");
            checks.Assert(window.CollectGestureTargets(window.preGame.GestureRoot!).Count == 5,
                "на проверке без сцены целей пять: шапка с «Нет», «Настроить сцену» и «Позже» (T110y3b, S155)",
                "целей=" + window.CollectGestureTargets(window.preGame.GestureRoot!).Count.ToString(inv));
            checks.Assert(window.preGame.SceneCheckNoScreen && window.preGame.SceneCheckSetupButton != null
                    && MainWindow.FindButtonByText(window.preGame.Root, "Настроить сцену") != null
                    && MainWindow.FindButtonByText(window.preGame.Root, "Позже") != null,
                "без экрана сцены после входа открывается экран проверки с кнопками «Настроить сцену» и «Позже»",
                "noScreen=" + window.preGame.SceneCheckNoScreen + ", screen=" + window.preGame.CurrentScreen);
            checks.Assert(window.preGame.SceneCheckCounterText.Length == 0 && window.preGame.SceneCheckResultText.Length == 0,
                "в предложении без экрана счётчик и результат пусты",
                "counter=«" + window.preGame.SceneCheckCounterText + "», result=«" + window.preGame.SceneCheckResultText + "»");
            // строки шага NoScreen ведут те же действия, что кнопки (T111f4k3a): Confirm
            // «Настроить сцену» на шаг Diagonal, Cancel «Позже» в меню
            var noScreenRows = PlayerFlow.Table[FlowState.PreGame(PreGameScreen.SceneCheck, "NoScreen")];
            var noScreenConfirm = noScreenRows[new FlowKey(CommandKind.Confirm, null)][0];
            var noScreenCancel = noScreenRows[new FlowKey(CommandKind.Cancel, null)][0];
            checks.Assert(noScreenConfirm.Action == Targets.SceneSetupRequested
                    && noScreenConfirm.To == FlowState.PreGame(PreGameScreen.SceneSetup, "Diagonal")
                    && noScreenCancel.Action == Targets.SceneCheckSkipped
                    && noScreenCancel.To == FlowState.PreGame(PreGameScreen.Menu),
                "предложение без экрана ведут строки шага NoScreen: Confirm настройка, Cancel меню (S121)",
                "confirm=" + noScreenConfirm.Action + ", cancel=" + noScreenCancel.Action);

            // кивок на проверке без сцены открывает настройку (S121, T110b); плоскости нет,
            // как в живом входе без экрана, — демо-подмену прячет gestureSceneSuppressed
            window.GestureSceneSuppressedForChecks = true;
            window.gestures.Reset();
            var noScreenSteps = window.gestures.StepCount;
            window.DriveGestures(GestureDemo.Stance(), 30); // стойка: часы трекера идут, жеста нет
            window.DriveGestures(MainWindow.WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.SceneSetup && window.gestures.StepCount > noScreenSteps
                    && !window.gestures.CursorVisible,
                "кивок на экране проверки без сцены открывает настройку",
                "screen=" + window.preGame.CurrentScreen
                + ", StepCount+" + (window.gestures.StepCount - noScreenSteps).ToString(inv)
                + ", курсор=" + window.gestures.CursorVisible);
            window.GestureSceneSuppressedForChecks = false;

            // покачивание на проверке без сцены ведёт в главное меню (S121, T110b).
            // Пауза стойкой гасит кулдаун кивка предыдущей проверки (S77, CooldownSec
            // 0,8 с = 24 тика): Show вернул тот же SceneCheck, на котором трекер видел
            // последний тик, автосброса на смене экрана нет, и все 18 тиков покачивания
            // падают в кулдаун — второй уход стороны глотается, а взвод не возвращается,
            // пока поза держит сдвиг (0,10 больше BaselineFreezeM 0,03). Стойка к тому же
            // ставит базу головы в центр, если между блоками прошло больше GraceSec 0,5 с
            // пустых кадров и трекер сбросился (база встала бы в сдвинутую голову позы)
            window.preGame.Show(PreGameScreen.SceneCheck);
            window.preGame.SetSceneCheckNoScreen(true);
            window.shell.UpdateLayout();
            window.DriveGestures(GestureDemo.Stance(), 26);
            window.DriveGestures(GestureDemo.Shake(0.10), 9);
            window.DriveGestures(GestureDemo.Shake(-0.10), 9);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "покачивание на экране проверки без сцены ведёт в главное меню",
                "screen=" + window.preGame.CurrentScreen);

            // голос «да» и «нет» делает то же, что кивок и покачивание (specs/player/
            // trial-voice-menu.md, S84, S87, T110d): тот же путь OnVoiceCommand, что у
            // ракурсов на паузе; команду ведёт строка шага, общая для мыши, жеста и голоса (T111f4k3a)
            window.preGame.Show(PreGameScreen.SceneCheck);
            window.preGame.SetSceneCheckNoScreen(true);
            window.shell.UpdateLayout();
            window.OnVoiceCommand(new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.SceneSetup,
                "голос «да» на экране-вопросе делает то же, что кивок (S87)",
                "screen=" + window.preGame.CurrentScreen);
            window.preGame.Show(PreGameScreen.SceneCheck);
            window.preGame.SetSceneCheckNoScreen(true);
            window.shell.UpdateLayout();
            window.OnVoiceCommand(new VoiceCommand("нет", 1.0, 0.0, VoiceAction.No, null, null));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "голос «нет» на экране-вопросе делает то же, что покачивание (S87)",
                "screen=" + window.preGame.CurrentScreen);

            // экран по предположению (specs/player/trial-scene.md, S120, T110d): без
            // настроенного экрана, но с данными ритуала плоскость курсора равна
            // scene.AssumedScreen(); включённый gesturePlaneFromScene отключает и демо-подмену,
            // поэтому проверка работает и в регрессии без сенсора
            window.SceneForChecks = new SceneSettings(SceneSettings.DefaultDiagonalIn, null,
                new FloorInfo(1.2, 0.0, 0.0), 0.0,
                new DanceLab.Core.Scene.Vec3(0.0, 0.95, 0.0), double.NaN, null, null);
            window.GesturePlaneFromSceneForChecks = true;
            var assumedPlane = window.GestureScreenPlane();
            var expectedAssumed = window.SceneForChecks.AssumedScreen();
            checks.Assert(assumedPlane != null && expectedAssumed != null,
                "без экрана и с данными ритуала плоскость курсора есть (S120)",
                "plane=" + (assumedPlane != null) + ", assumed=" + (expectedAssumed != null));
            var assumedCenterError = assumedPlane == null || expectedAssumed == null
                ? double.MaxValue
                : Math.Sqrt(Math.Pow(assumedPlane.Center.X - expectedAssumed.Center.X, 2.0)
                    + Math.Pow(assumedPlane.Center.Y - expectedAssumed.Center.Y, 2.0)
                    + Math.Pow(assumedPlane.Center.Z - expectedAssumed.Center.Z, 2.0));
            var assumedYawSame = assumedPlane != null && expectedAssumed != null
                && assumedPlane.YawDeg.Equals(expectedAssumed.YawDeg);
            var assumedPitchSame = assumedPlane != null && expectedAssumed != null
                && assumedPlane.PitchDeg.Equals(expectedAssumed.PitchDeg);
            checks.Assert(assumedCenterError <= 1e-6 && assumedYawSame && assumedPitchSame,
                "плоскость курсора равна экрану по предположению: центр до 1e-6, азимут и наклон те же (S120)",
                "центр=" + assumedCenterError.ToString("0.00e0", inv)
                + ", yaw=" + assumedYawSame + ", pitch=" + assumedPitchSame);

            // после «Позже» курсор показывается (S114, T110d): экран без сохранённого экрана,
            // но с данными ритуала — курсор идёт по экрану по предположению
            window.gestures.Reset();
            window.preGame.Show(PreGameScreen.Menu);
            window.shell.UpdateLayout();
            var assumedSteps = window.gestures.StepCount;
            // 9 тиков, а не 6: рука считается указывающей после HoldOnSec 0,25 с = 8 тиков
            // (trial-gesture-menu.md, строка 198), 6 тиков = 0,2 с — курсор не успевает
            // появиться; 9 тиков — та же длина, что в проверках наведения выше
            window.DriveGestures(window.GesturePointAt(window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0), 9);
            checks.Assert(window.gestures.CursorVisible && window.gestures.StepCount > assumedSteps,
                "после «Позже» курсор идёт по экрану по предположению (S114, S120)",
                "курсор=" + window.gestures.CursorVisible
                + ", StepCount+" + (window.gestures.StepCount - assumedSteps).ToString(inv));

            // без направления корпуса плоскость курсора равна null (S120): сцена пустая,
            // демо-подмены при gesturePlaneFromScene нет
            window.SceneForChecks = SceneSettings.Empty;
            checks.Assert(window.GestureScreenPlane() == null,
                "без направления корпуса плоскость курсора равна null (S120)",
                "plane=" + (window.GestureScreenPlane() != null));
            window.GesturePlaneFromSceneForChecks = false;
        }
    }
}
