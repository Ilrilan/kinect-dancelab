// Regression/PreGameSceneSetupAccuracyRegression.cs — сегмент «неточные круги и шаг
// «Точность низка» прогона pregame (К16-g, файл 3 из 4 группы «Полная настройка», нарезка
// водителей регрессий, specs/player/trial-architecture.md): первый круг с мягким разбросом
// ±0,14 м и точный второй — «Сцена настроена», границы файла сцены; два круга с разбросом
// ±0,20 и шаг «Точность низка» с пятью целями; кивок на «Точность низка» повторяет
// настройку; вторая рука на наведённом «Готов» открывает шаг показов, в журнале activate
// с суффиксом « [вторая рука в сторону]». Код перенесён слово в слово (К16, строка
// T111f8y–T111f8af); обращение к членам окна — через window, к журналу проверок — через
// checks, к проверкам интерфейса — через ui, к помощникам показов сцены — через demos.

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>Сегмент «неточные круги и шаг «Точность низка» прогона pregame:
    /// неточный первый круг и точный второй — «Сцена настроена», границы файла сцены,
    /// два круга с разбросом и шаг «Точность низка», кивок на «Точность
    /// низка», вторая рука на наведённом «Готов» и строка журнала activate
    /// (S113, S126, S128, S130, S152, S154, T110af3c, T110ah2b).</summary>
    internal sealed class PreGameSceneSetupAccuracyRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly PreGameSceneDemos demos;
        private readonly CultureInfo inv;

        public PreGameSceneSetupAccuracyRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, PreGameSceneDemos demos, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.demos = demos;
            this.inv = inv;
        }

        private void SetupDrivePass(double offsetXpx, double shiftXM) => demos.SetupDrivePass(offsetXpx, shiftXM);
        private void SetupPlaceWait() => demos.SetupPlaceWait();
        private void SetupEnterPoints() => demos.SetupEnterPoints();

        public void Run()
        {
            var demoCenter = GestureDemo.Scene.Center;
            // (7б) первый круг неточный с мягким разбросом ±0,14 м (при ±0,20 решатель
            // держит все показы равным весом и точный второй круг даёт больше допуска),
            // второй точный: поправка после первого круга сводит второй круг в допуск —
            // «Сцена настроена» (S113, правка первого контура T110af3c); границы файла —
            // ошибка центра меньше 0,20 м (решатель держит показы обоих кругов равным
            // весом: при разбросе ±0,14 м центр уходит на 0,137 м, прогон 20.12.2026),
            // средняя меньше допуска SceneCheckTolM 0,10 м
            SetupEnterPoints();
            var setupShiftPx = 0.20 / GestureDemo.Scene.WidthM * window.shell.ActualWidth;
            var setupSoftShiftPx = 0.14 / GestureDemo.Scene.WidthM * window.shell.ActualWidth;
            var roundOneMeanM = double.NaN; // среднее после первого круга — в деталях assert'ов
            for (var pass = 0; pass < SceneSetupState.SetupMaxRounds * 3; pass++) // шесть мест: первый круг ±0,14, второй точно
            {
                SetupPlaceWait();
                SetupDrivePass(
                    pass < 3 ? setupSoftShiftPx : 0.0,
                    window.SceneSetupDemoShiftM(window.sceneSetupState.Place));
                if (pass == 2)
                {
                    roundOneMeanM = window.sceneSetupState.SceneSetupLastMeanM;
                    // сразу после показов права первого круга — шаг показов с «Поправка
                    // внесена…» и активной паузой (S113, как в шаге 7)
                    checks.Assert(window.sceneSetupState.SceneSetupActive && window.sceneSetupState.Stage == SceneSetupStage.Points
                            && window.sceneSetupState.SceneSetupPauseUntil > 0.0
                            && window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Points
                            && window.preGame.SceneSetupResultText.StartsWith("Поправка внесена", StringComparison.Ordinal),
                        "неточный первый круг: после права строка «Поправка внесена…» на шаге показов, пауза",
                        "active=" + window.sceneSetupState.SceneSetupActive + ", stage=" + window.sceneSetupState.Stage
                        + ", result=«" + window.preGame.SceneSetupResultText + "»"
                        + ", среднее=" + roundOneMeanM.ToString("0.0000", inv) + " м");
                    for (var ticks = 0; ticks < 120 && window.sceneSetupState.SceneSetupPauseUntil > 0.0; ticks++)
                    {
                        window.StepSceneSetup(1.0 / 30.0); // пауза SceneSetupPauseSec 4 с — 120 тиков
                    }

                    checks.Assert(window.sceneSetupState.Stage == SceneSetupStage.Place
                            && window.sceneSetupState.SceneSetupRound == 2 && window.sceneSetupState.Place == SceneSetupPlace.Center
                            && window.preGame.SceneSetupPlaceTitleText == SceneSetupTexts.SceneSetupPlaceTitleCenter,
                        "неточный первый круг: после паузы второй круг с «Вернитесь в центр»",
                        "stage=" + window.sceneSetupState.Stage + ", круг=" + window.sceneSetupState.SceneSetupRound.ToString(inv)
                        + ", место=" + window.sceneSetupState.Place
                        + ", заголовок=«" + window.preGame.SceneSetupPlaceTitleText + "»"
                        + ", среднее=" + roundOneMeanM.ToString("0.0000", inv) + " м");
                    continue;
                }

                for (var ticks = 0; ticks < 120 && window.sceneSetupState.SceneSetupPauseUntil > 0.0; ticks++)
                {
                    window.StepSceneSetup(1.0 / 30.0); // пауза SceneSetupPauseSec 4 с — 120 тиков
                }
            }

            checks.Assert(window.sceneSetupState.Stage == SceneSetupStage.Done
                    && window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Done
                    && window.preGame.SceneSetupHintText == "Сцена настроена",
                "первый круг неточный, второй точный: «Сцена настроена» со второго круга (S113)",
                "stage=" + window.sceneSetupState.Stage + ", hint=«" + window.preGame.SceneSetupHintText + "»"
                + ", result=«" + window.preGame.SceneSetupResultText + "»"
                + ", среднее первого круга=" + roundOneMeanM.ToString("0.0000", inv)
                + " м, среднее второго круга=" + window.sceneSetupState.SceneSetupLastMeanM.ToString("0.0000", inv) + " м");
            window.preGame.SceneSetupDoneButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(!window.sceneSetupState.SceneSetupActive && window.preGame.CurrentScreen == PreGameScreen.Menu,
                "после «Готов» точного второго круга открыто главное меню",
                "screen=" + window.preGame.CurrentScreen + ", active=" + window.sceneSetupState.SceneSetupActive);
            var mixedSavedScene = SceneStore.Load(window.settingsState.ScenePath).Current;
            var mixedCenterError = mixedSavedScene.Screen == null ? double.MaxValue : Math.Sqrt(
                Math.Pow(mixedSavedScene.Screen.Center.X - demoCenter.X, 2)
                + Math.Pow(mixedSavedScene.Screen.Center.Y - demoCenter.Y, 2)
                + Math.Pow(mixedSavedScene.Screen.Center.Z - demoCenter.Z, 2));
            checks.Assert(mixedSavedScene.Screen != null && mixedCenterError < 0.20,
                "после неточного и точного кругов ошибка центра в файле меньше 0,20 метра "
                + "(решатель держит показы обоих кругов равным весом: при разбросе ±0,14 м "
                + "первого круга центр уходит на 0,137 м, измерено прогоном 20.12.2026)",
                "ошибка центра=" + mixedCenterError.ToString("0.0000", inv) + " м");
            checks.Assert(!double.IsNaN(mixedSavedScene.CheckErrorM) && mixedSavedScene.CheckErrorM < SceneCheckFeature.SceneCheckTolM,
                "после неточного и точного кругов средняя ошибка в файле меньше допуска 0,10 метра",
                "checkErrorM=" + mixedSavedScene.CheckErrorM.ToString("0.0000", inv)
                + ", допуск=" + SceneCheckFeature.SceneCheckTolM.ToString("0.00", inv) + " м");

            // (7) два круга из трёх мест (S113, S128, T110af3c): показы со сдвигом ±0,20
            // ширины экрана демо-сцены с чередованием знака по точкам внутри места,
            // перед каждым местом — выдержка зоны; после права первого круга «Поправка
            // внесена…» на шаге показов и пауза SceneSetupPauseSec, затем второй круг
            // с «Вернитесь в центр»; после права второго — шаг «Точность низка»
            SetupEnterPoints();
            for (var pass = 0; pass < SceneSetupState.SetupMaxRounds * 3; pass++) // шесть мест двух кругов
            {
                SetupPlaceWait();
                SetupDrivePass(setupShiftPx, window.SceneSetupDemoShiftM(window.sceneSetupState.Place));
                if (pass == 2)
                {
                    checks.Assert(window.sceneSetupState.SceneSetupActive && window.sceneSetupState.Stage == SceneSetupStage.Points
                            && window.sceneSetupState.SceneSetupPauseUntil > 0.0
                            && window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Points
                            && window.preGame.SceneSetupResultText.StartsWith("Поправка внесена", StringComparison.Ordinal)
                            && window.preGame.SceneSetupResultText.Contains("Пройдите круг ещё раз: центр, влево, вправо"),
                        "после права первого круга строка «Поправка внесена…» на шаге показов, пауза",
                        "active=" + window.sceneSetupState.SceneSetupActive + ", stage=" + window.sceneSetupState.Stage
                        + ", result=«" + window.preGame.SceneSetupResultText + "»");
                    for (var ticks = 0; ticks < 120 && window.sceneSetupState.SceneSetupPauseUntil > 0.0; ticks++)
                    {
                        window.StepSceneSetup(1.0 / 30.0); // пауза SceneSetupPauseSec 4 с — 120 тиков
                    }

                    checks.Assert(window.sceneSetupState.Stage == SceneSetupStage.Place
                            && window.sceneSetupState.SceneSetupRound == 2 && window.sceneSetupState.Place == SceneSetupPlace.Center
                            && window.preGame.SceneSetupPlaceTitleText == SceneSetupTexts.SceneSetupPlaceTitleCenter,
                        "после паузы второй круг начинается шагом места «Вернитесь в центр»",
                        "stage=" + window.sceneSetupState.Stage + ", круг=" + window.sceneSetupState.SceneSetupRound.ToString(inv)
                        + ", место=" + window.sceneSetupState.Place
                        + ", заголовок=«" + window.preGame.SceneSetupPlaceTitleText + "»");
                    continue;
                }

                for (var ticks = 0; ticks < 120 && window.sceneSetupState.SceneSetupPauseUntil > 0.0; ticks++)
                {
                    window.StepSceneSetup(1.0 / 30.0); // пауза SceneSetupPauseSec 4 с — 120 тиков
                }
            }

            // T111f4d часть a: пары ответов головы на шагах настройки сцены сняты, кивок
            // и покачивание ведут строки таблицы шага AccuracyLow — Confirm и Cancel (T111f4fx1)
            var confirmRows = window.machine.Rows(new FlowCommand(CommandKind.Confirm, null, default)).Count;
            var cancelRows = window.machine.Rows(new FlowCommand(CommandKind.Cancel, null, default)).Count;
            checks.Assert(window.sceneSetupState.Stage == SceneSetupStage.AccuracyLow
                    && window.preGame.SetupStep == PreGameChrome.SceneSetupStep.AccuracyLow
                    && window.preGame.SceneSetupResultText.StartsWith("Точность низка", StringComparison.Ordinal)
                    && confirmRows > 0 && cancelRows > 0
                    && MainWindow.FindTextBlockByText(window.preGame.Root, "Кивок — повторить настройку") != null
                    && MainWindow.FindTextBlockByText(window.preGame.Root, "Покачивание головой — сохранить как есть") != null
                    && MainWindow.FindTextBlockByText(window.preGame.Root, "Можно голосом: „да“ или „нет“") != null,
                "после шести мест двух кругов открыт шаг «Точность низка» с тремя строками инструкции",
                "stage=" + window.sceneSetupState.Stage + ", result=«" + window.preGame.SceneSetupResultText + "»"
                + ", confirm=" + confirmRows.ToString(inv) + ", cancel=" + cancelRows.ToString(inv));
            window.shell.UpdateLayout();
            ui.AssertScreenFits("полная настройка: точность низка");
            checks.Assert(window.CollectGestureTargets(window.preGame.GestureRoot!).Count == 5,
                "на шаге «Точность низка» целей пять: шапка с «Нет», «Повторить настройку» и «Сохранить как есть» (T110y3b, S155)",
                "целей=" + window.CollectGestureTargets(window.preGame.GestureRoot!).Count.ToString(inv));

            // (8) кивок без выбранной кнопки на «Точность низка» (S130, T110af3c): в первые
            // AccuracyLowNodDelaySec 1,5 с шага ничего не делает, позже — «Повторить настройку»
            for (var ticks = 0; ticks < 30; ticks++)
            {
                window.StepSceneSetup(1.0 / 30.0); // 1,0 с после открытия шага (часы настройки)
            }

            window.DriveGestures(GestureDemo.Stance(), 26);
            window.DriveGestures(GestureDemo.Nod(-0.10), 15);
            checks.Assert(window.sceneSetupState.Stage == SceneSetupStage.AccuracyLow
                    && window.preGame.SetupStep == PreGameChrome.SceneSetupStep.AccuracyLow,
                "кивок без кнопки в первые 1,5 с «Точность низка» ничего не делает",
                "stage=" + window.sceneSetupState.Stage + ", step=" + window.preGame.SetupStep);
            for (var ticks = 0; ticks < 36; ticks++)
            {
                window.StepSceneSetup(1.0 / 30.0); // ещё 1,2 с: суммарно 2,2 с после открытия
            }

            window.DriveGestures(GestureDemo.Stance(), 26);
            window.DriveGestures(GestureDemo.Nod(-0.10), 15);
            checks.Assert(window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready
                    && window.preGame.SceneSetupHintText == SceneSetupTexts.SceneSetupHintReady,
                "кивок после задержки выполняет «Повторить настройку»: шаг готовности",
                "step=" + window.preGame.SetupStep + ", hint=«" + window.preGame.SceneSetupHintText + "»");

            // (8b) вторая рука на шаге готовности (S152, контракт «Окно: проверки»
            // specs/player/trial-gesture-menu-change.md, T110ah2b): рука на «Готов», вторая
            // рука в стороне — кнопка нажата тем же путём, что кивком: шаг показов с первой
            // точки; в журнале activate с суффиксом « [вторая рука в сторону]» (S154, T110ah2b)
            window.shell.UpdateLayout();
            var readySideArmButton = MainWindow.FindButtonByText(window.preGame.Root, "Готов");
            checks.Assert(readySideArmButton != null, "кнопка «Готов» найдена для второй руки",
                "step=" + window.preGame.SetupStep);
            var readySideAim = ui.ZoneAim(window.CollectGestureTargets(window.preGame.GestureRoot!), readySideArmButton!, "жесты-настройка");
            window.DriveGestures(GestureDemo.WithSideArm(window.GesturePointAt(readySideAim.X, readySideAim.Y), 90.0), 30);
            checks.Assert(window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Points
                    && window.preGame.SceneSetupCounterText == "1 из 5",
                "вторая рука на наведённом «Готов» открывает шаг показов (S152, T110ah2b)",
                "step=" + window.preGame.SetupStep + ", счётчик=" + window.preGame.SceneSetupCounterText);
            if (window.opts.Journal)
            {
                var sideArmActivate = false;
                foreach (var raw in MainWindow.ReadJournalLines(window.journal == null ? string.Empty : window.journal.Path))
                {
                    var parsed = JournalLine.Parse(raw);
                    sideArmActivate |= parsed.Kind == "input" && parsed.What == "activate"
                        && parsed.Details.Contains("нажатие цели жестом: Готов")
                        && parsed.Details.EndsWith(" [вторая рука в сторону]", StringComparison.Ordinal);
                }

                checks.Assert(sideArmActivate, "в журнале activate «Готов» с суффиксом « [вторая рука в сторону]» (T110ah2b)",
                    "activate=" + sideArmActivate.ToString(inv));
                checks.Say("шаг=8b-вторая-рука готовность=«Готов» activate=" + sideArmActivate.ToString(inv));
            }
        }
    }
}
