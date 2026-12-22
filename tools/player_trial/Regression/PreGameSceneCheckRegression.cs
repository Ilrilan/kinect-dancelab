// Regression/PreGameSceneCheckRegression.cs — сегмент «Проверка сцены» прогона pregame
// (К16-e, нарезка водителей регрессий, specs/player/trial-architecture.md): три точки
// быстрой проверки на точных и сдвинутых демо-лучах, «сцена верна», вход в полную
// настройку с экрана ошибки, «Позже», сценарий без сцены, голос да/нет, плоскость курсора
// по предположению. Код сегмента перенесён слово в слово (К16, строка T111f8y–T111f8af);
// обращение к членам окна — через window, к журналу проверок — через checks,
// к помощникам интерфейса — через ui, к помощникам показов сцены — через demos.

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
    /// <summary>Сегмент «Проверка сцены» прогона pregame: быстрый проход трёх точек,
    /// экран ошибки со входом в полную настройку и выходом в меню, «Позже», проверка
    /// без сцены с ответами головой и голосом, плоскость курсора по предположению (S120).</summary>
    internal sealed class PreGameSceneCheckRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly PreGameSceneDemos demos;
        private readonly CultureInfo inv;

        public PreGameSceneCheckRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, PreGameSceneDemos demos, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.demos = demos;
            this.inv = inv;
        }

        public void Run()
        {
            // (а) точные демо-лучи в пиксель кружка: луч указания от точки глаз (S127,
            // T110af1 — GestureDemo.PointAt строит луч Eye → HandTip через GestureMath.FromScreen
            // в точку демо-сцены, соответствующую долям кружка в системе координат курсора);
            // плоскость проверки в регрессии — демо-сцена (GestureScreenPlane),
            // поэтому средняя ошибка близка к нулю
            for (var i = 0; i < MainWindow.SceneCheckPoints.Length && window.sceneCheckActive; i++)
            {
                demos.CheckDrivePoint(i, 0.0);
                checks.Assert(window.sceneCheckIndex == i + 1,
                    "точка " + (i + 1).ToString(inv) + " принята удержанием остановленной руки",
                    "index=" + window.sceneCheckIndex.ToString(inv)
                    + ", ошибка=" + window.sceneCheckErrors[i].ToString("0.0000", inv) + " м");
            }

            checks.Assert(!window.sceneCheckActive, "быстрая проверка закончилась после трёх точек", "active=" + window.sceneCheckActive);
            checks.Assert(window.preGame.SceneCheckResultText.Contains("сцена верна"),
                "результат проверки называет среднюю ошибку и вердикт",
                "result=" + window.preGame.SceneCheckResultText);
            checks.Assert(!double.IsNaN(window.SceneForChecks.CheckErrorM) && window.SceneForChecks.CheckErrorM <= MainWindow.SceneCheckTolM,
                "быстрая проверка пишет среднюю ошибку не больше допуска",
                "checkErrorM=" + window.SceneForChecks.CheckErrorM.ToString("0.0000", inv)
                + ", допуск=" + MainWindow.SceneCheckTolM.ToString("0.00", inv));
            var checkSavedScene = SceneStore.Load(window.ScenePathForChecks).Current;
            checks.Assert(!double.IsNaN(checkSavedScene.CheckErrorM) && checkSavedScene.CheckErrorM <= MainWindow.SceneCheckTolM,
                "средняя ошибка записана в файл сцены не больше допуска",
                "checkErrorM=" + checkSavedScene.CheckErrorM.ToString("0.0000", inv)
                + ", допуск=" + MainWindow.SceneCheckTolM.ToString("0.00", inv));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.SceneCheck,
                "после пройденной проверки итог стоит с результатом на экране проверки (S126, T110ac)",
                "screen=" + window.preGame.CurrentScreen);
            for (var ticks = 0; ticks < 100; ticks++)
            {
                window.StepSceneCheck(1.0 / 30.0);
            }

            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "итог проверки уходит в меню сам через три секунды (S126, T110ac)",
                "screen=" + window.preGame.CurrentScreen);

            // (в) во время проверки курсор жеста не показывается: окно подаёт пустую
            // плоскость экрана, кивок и покачивание при этом работают (S114, T110s3)
            window.StartSceneCheck();
            window.shell.UpdateLayout();
            demos.CheckMock = window.preGame.SceneCheckViewRect();
            demos.CheckDrivePoint(0, 0.0);
            checks.Assert(!window.gestures.CursorVisible,
                "во время проверки курсор жеста не показывается (S114, T110s3)",
                "курсор=" + window.gestures.CursorVisible);

            // (б) лучи со сдвигом 150 пикселей: средняя ошибка выше SceneCheckTolM —
            // «точность ниже допуска», кнопки «Настроить сцену» и «Позже» с ответом
            // головой, запись проверки в файл сцены не делается
            window.StartSceneCheck();
            window.shell.UpdateLayout();
            var checkErrorBeforeFail = SceneStore.Load(window.ScenePathForChecks).Current.CheckErrorM;
            for (var i = 0; i < MainWindow.SceneCheckPoints.Length && window.sceneCheckActive; i++)
            {
                demos.CheckDrivePoint(i, 150.0);
                checks.Assert(window.sceneCheckIndex == i + 1,
                    "сдвинутый луч тоже принимается: точка " + (i + 1).ToString(inv),
                    "index=" + window.sceneCheckIndex.ToString(inv)
                    + ", ошибка=" + window.sceneCheckErrors[i].ToString("0.0000", inv) + " м");
            }

            var checkMeanFail = 0.0;
            foreach (var error in window.sceneCheckErrors)
            {
                checkMeanFail += error;
            }

            checkMeanFail /= window.sceneCheckErrors.Length;
            checks.Assert(!window.sceneCheckActive && window.preGame.CurrentScreen == PreGameScreen.SceneCheck
                    && window.preGame.SceneCheckOverTolerance && window.preGame.SceneCheckSetupButton != null
                    && MainWindow.FindButtonByText(window.preGame.Root, "Настроить сцену") != null
                    && MainWindow.FindButtonByText(window.preGame.Root, "Позже") != null
                    && window.preGame.HeadAnswer.Yes != null && window.preGame.HeadAnswer.No != null,
                "лучи со сдвигом 150 пикселей дают «точность ниже допуска» с кнопками «Настроить сцену» и «Позже»",
                "active=" + window.sceneCheckActive + ", screen=" + window.preGame.CurrentScreen
                + ", overTolerance=" + window.preGame.SceneCheckOverTolerance
                + ", среднее=" + checkMeanFail.ToString("0.0000", inv) + " м, результат=«"
                + window.preGame.SceneCheckResultText + "»");
            checks.Assert(checkMeanFail > MainWindow.SceneCheckTolM
                    && window.preGame.SceneCheckResultText.Contains("точность ниже допуска"),
                "средняя ошибка сдвинутых лучей выше допуска и названа в результате",
                "среднее=" + checkMeanFail.ToString("0.0000", inv)
                + ", допуск=" + MainWindow.SceneCheckTolM.ToString("0.00", inv)
                + ", result=" + window.preGame.SceneCheckResultText);
            window.shell.UpdateLayout(); // подсчёт после раскладки: полоса построена, цели на месте (T110y3f)
            checks.Assert(window.CollectGestureTargets(window.preGame.GestureRoot!).Count == 5,
                "на проверке выше допуска целей пять: шапка с «Нет», «Настроить сцену» и «Позже» (T110y3b, S155)",
                "целей=" + window.CollectGestureTargets(window.preGame.GestureRoot!).Count.ToString(inv));
            checks.Assert(SceneStore.Load(window.ScenePathForChecks).Current.CheckErrorM.Equals(checkErrorBeforeFail),
                "при ошибке выше допуска проверка в файл сцены не пишется",
                "checkErrorM=" + SceneStore.Load(window.ScenePathForChecks).Current.CheckErrorM.ToString("0.0000", inv)
                + ", было=" + checkErrorBeforeFail.ToString("0.0000", inv));

            // покачивание на экране ошибки ведёт в главное меню (S121, T110s3). Пауза
            // стойкой перед покачиванием гасит кулдаун приёмов (CooldownSec 0,8 с = 24 тика)
            window.DriveGestures(GestureDemo.Stance(), 26);
            window.DriveGestures(GestureDemo.Shake(0.10), 9);
            window.DriveGestures(GestureDemo.Shake(-0.10), 9);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu && !window.sceneCheckActive,
                "покачивание на экране ошибки ведёт в главное меню",
                "screen=" + window.preGame.CurrentScreen);

            // кивок на экране ошибки открывает полную настройку (S121, T110s3): проверка
            // со сдвинутыми лучами заново, затем стойка и кивок
            window.StartSceneCheck();
            window.shell.UpdateLayout();
            for (var i = 0; i < MainWindow.SceneCheckPoints.Length && window.sceneCheckActive; i++)
            {
                demos.CheckDrivePoint(i, 150.0);
            }

            checks.Assert(window.preGame.SceneCheckOverTolerance,
                "повторная проверка со сдвинутыми лучами снова на экране ошибки",
                "overTolerance=" + window.preGame.SceneCheckOverTolerance
                + ", screen=" + window.preGame.CurrentScreen);
            window.gestures.Reset();
            window.DriveGestures(GestureDemo.Stance(), 26);
            window.DriveGestures(GestureDemo.Nod(-0.10), 15);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.SceneSetup,
                "кивок на экране ошибки открывает полную настройку",
                "screen=" + window.preGame.CurrentScreen);
            window.preGame.GoBack(); // настройка без сохранения — к главному меню
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu, "выход с настройки ведёт в меню",
                "screen=" + window.preGame.CurrentScreen);

            // (г) показ не принят, пока рука двигалась; после остановки принят через
            // время удержания из настроек (те же часы, что копят удержание;
            // S125, T110ac, T110ae4)
            window.StartSceneCheck();
            window.shell.UpdateLayout();
            var (chkMoveU, chkMoveV) = MainWindow.SceneCheckPoints[0];
            var chkMoveX = demos.CheckMock.Left + (chkMoveU * demos.CheckMock.Width);
            var chkMoveY = demos.CheckMock.Top + ((1.0 - chkMoveV) * demos.CheckMock.Height);
            // 3 секунды движения: треугольный ход туда-обратно, размах 250 px, период 0,6 с —
            // скорость хода по модулю постоянная, 500 px за 0,3 с ≈ 23 град/с на плоскости
            // демо-сцены (1 градус ≈ 73 px), выше порога покоя StillSpeedDegPerSec 12 град/с;
            // дрожь и медленный синус (80 px, 1 с ≈ 7 град/с) этим порогом считаются покоем
            for (var ticks = 0; ticks < 90; ticks++)
            {
                var chkMoveT = ticks / 30.0;
                // tri(t) = 4·|frac(t/T + 0,25) − 0,5| − 1: значения от −1 до 1, ход линейный,
                // скорость по модулю постоянная (T = 0,6 с)
                var chkMoveTri = 4.0 * Math.Abs(chkMoveT / 0.6 + 0.25 - Math.Floor(chkMoveT / 0.6 + 0.25)) - 1.0;
                window.GestureDemoPoseForChecks = GestureDemo.PointAt(
                    chkMoveX + (250.0 * chkMoveTri), chkMoveY,
                    window.shell.ActualWidth, window.shell.ActualHeight);
                window.StepSceneCheck(1.0 / 30.0);
            }

            checks.Assert(window.sceneCheckIndex == 0,
                "показ не принят, пока рука двигалась",
                "index=" + window.sceneCheckIndex.ToString(inv));
            window.GestureDemoPoseForChecks = GestureDemo.PointAt(chkMoveX, chkMoveY, window.shell.ActualWidth, window.shell.ActualHeight);
            var chkTicksToAccept = 0;
            for (var ticks = 0; ticks < 220 && window.sceneCheckIndex == 0 && window.sceneCheckActive; ticks++)
            {
                chkTicksToAccept = ticks;
                window.StepSceneCheck(1.0 / 30.0);
            }

            window.GestureDemoPoseForChecks = null;
            checks.Assert(window.sceneCheckIndex == 1 && chkTicksToAccept >= (int)(window.TuningForChecks.HoldSec * 30),
                "после остановки показ принят не раньше времени удержания из настроек",
                "index=" + window.sceneCheckIndex.ToString(inv)
                + ", тиков до приёма=" + chkTicksToAccept.ToString(inv));
            window.sceneCheckActive = false; // проверка (г) не прогоняется до конца: аккуратный сброс
            window.preGame.Show(PreGameScreen.Menu);

            // 1c-позже (specs/player/trial-scene.md, S114, T109s): «Позже» пропускает проверку
            // без записи результата
            var checkErrorBeforeLater = window.SceneForChecks.CheckErrorM;
            window.StartSceneCheck();
            window.shell.UpdateLayout();
            var later = MainWindow.FindButtonByText(window.preGame.Root, "Позже");
            checks.Assert(later != null, "кнопка «Позже» на быстрой проверке найдена",
                "screen=" + window.preGame.CurrentScreen);
            later!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(!window.sceneCheckActive && window.preGame.CurrentScreen == PreGameScreen.Menu,
                "«Позже» пропускает проверку: открыто главное меню", "screen=" + window.preGame.CurrentScreen);
            checks.Assert(window.SceneForChecks.CheckErrorM.Equals(checkErrorBeforeLater),
                "«Позже» не пишет результат проверки",
                "checkErrorM=" + window.SceneForChecks.CheckErrorM.ToString("0.0000", inv));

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
            checks.Assert(window.preGame.HeadAnswer.Yes != null && window.preGame.HeadAnswer.No != null,
                "предложение без экрана ждёт ответ головой (S121)",
                "yes=" + (window.preGame.HeadAnswer.Yes != null) + ", no=" + (window.preGame.HeadAnswer.No != null));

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

            // голос «да» и «нет» на экране-вопросе делает то же, что кивок и покачивание
            // (specs/player/trial-voice-menu.md, S84, S87, T110d): тот же путь OnVoiceCommand,
            // что у ракурсов на паузе; AnswerHead сам различает экраны-вопросы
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
