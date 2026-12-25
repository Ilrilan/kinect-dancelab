// Regression/PreGameSceneSetupAnswersRegression.cs — сегмент «ответы на шагах точности и
// готовности» прогона pregame (К16-g, файл 4 из 4 группы «Полная настройка», нарезка
// водителей регрессий, specs/player/trial-architecture.md): покачивание на «Точность
// низка» сохраняет сцену как есть; вторая рука без кнопки повторяет настройку; голос
// «нет» и голос «да» на «Точность низка»; показ не принят при движении руки и принят
// после остановки через время удержания; число целей шага повтора показа; голос «да» на
// шаге готовности открывает шаг показов. Код перенесён слово в слово (К16, строка
// T111f8y–T111f8af); обращение к членам окна — через window, к журналу проверок — через
// checks, к проверкам интерфейса — через ui, к помощникам показов сцены — через demos.

using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>Сегмент «ответы на шагах точности и готовности» прогона pregame:
    /// покачивание на «Точность низка» и «Сохранить как есть», вторая рука без кнопки
    /// на «Точность низка», голос «нет» и голос «да» на «Точность низка», показ при
    /// движении руки и после остановки, шаг повтора показа, голос «да» на шаге
    /// готовности (S84, S87, S121, S125, S130, S152, T110ac, T110c, T110af3b, T110ah2b).</summary>
    internal sealed class PreGameSceneSetupAnswersRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly PreGameSceneDemos demos;
        private readonly CultureInfo inv;

        public PreGameSceneSetupAnswersRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, PreGameSceneDemos demos, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.demos = demos;
            this.inv = inv;
        }

        private void SetupEnterPoints() => demos.SetupEnterPoints();

        // закрывавшая локальная функция замыкала setupShiftPx из класса точности:
        // то же выражение в момент вызова (ширина окна за прогон не меняется, значение то же)
        private void SetupReachAccuracyLow() => demos.SetupReachAccuracyLow(0.20 / GestureDemo.Scene.WidthM * window.shell.ActualWidth);

        public async Task Run()
        {
            SetupReachAccuracyLow();
            window.DriveGestures(GestureDemo.Stance(), 26);
            window.DriveGestures(GestureDemo.Shake(0.10), 9);
            window.DriveGestures(GestureDemo.Shake(-0.10), 9);
            checks.Assert(window.sceneSetupState.Stage == SceneSetupStage.Done
                    && window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Done
                    && window.preGame.SceneSetupHintText == "Сцена сохранена как есть"
                    && !double.IsNaN(window.scene.CheckErrorM),
                "покачивание на «Точность низка» сохраняет сцену как есть",
                "stage=" + window.sceneSetupState.Stage + ", hint=«" + window.preGame.SceneSetupHintText + "»"
                + ", checkErrorM=" + window.scene.CheckErrorM.ToString("0.0000", inv) + " м");
            var keptAsIsScene = SceneStore.Load(window.settingsState.ScenePath).Current;
            var keptAsIsDiff = Math.Abs(keptAsIsScene.CheckErrorM - window.sceneSetupState.SceneSetupLastMeanM);
            checks.Assert(keptAsIsScene.Screen != null && !double.IsNaN(keptAsIsScene.CheckErrorM)
                    && keptAsIsDiff < 0.005,
                "«Сохранить как есть» пишет в файл последний экран и последнее среднее смещение",
                "экран=" + (keptAsIsScene.Screen != null)
                + ", checkErrorM=" + keptAsIsScene.CheckErrorM.ToString("0.0000", inv)
                + " м, среднее=" + window.sceneSetupState.SceneSetupLastMeanM.ToString("0.0000", inv)
                + " м, разница=" + keptAsIsDiff.ToString("0.0000", inv) + " м");

            // (9b) вторая рука без выбранной кнопки на «Точность низка» (S152, T110af3b,
            // контракт «Окно: проверки» specs/player/trial-gesture-menu-change.md): рука
            // указывает в центр без цели, вторая в стороне — в первые AccuracyLowNodDelaySec
            // 1,5 с шага ничего не делает, позже «Повторить настройку» — шаг готовности.
            // Часы настройки идут только в StepSceneSetup: пока ticks < 1,5 с, мост
            // LegacyHeadYes блокирует Confirm(Gesture). Подтверждение второй руки — одно
            // на выдвижение: перед повторной подачей рука опускается стойкой (26 кадров
            // гасят угол ниже SideArmRestDeg), иначе второй фронт не приходит
            SetupReachAccuracyLow();
            for (var ticks = 0; ticks < 30; ticks++)
            {
                window.StepSceneSetup(1.0 / 30.0); // 1,0 с после открытия шага (часы настройки)
            }

            window.DriveGestures(GestureDemo.WithSideArm(
                window.GesturePointAt(window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0), 90.0), 20);
            checks.Assert(window.sceneSetupState.Stage == SceneSetupStage.AccuracyLow
                    && window.preGame.SetupStep == PreGameChrome.SceneSetupStep.AccuracyLow,
                "вторая рука без кнопки в первые 1,5 с «Точность низка» ничего не делает (S152, T110ah2b)",
                "stage=" + window.sceneSetupState.Stage + ", step=" + window.preGame.SetupStep);
            for (var ticks = 0; ticks < 36; ticks++)
            {
                window.StepSceneSetup(1.0 / 30.0); // ещё 1,2 с: суммарно 2,2 с после открытия
            }

            window.DriveGestures(GestureDemo.Stance(), 26); // рука вниз: новое выдвижение взводится
            window.DriveGestures(GestureDemo.WithSideArm(
                window.GesturePointAt(window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0), 90.0), 20);
            checks.Assert(window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready
                    && window.preGame.SceneSetupHintText == SceneSetupTexts.SceneSetupHintReady,
                "вторая рука после задержки выполняет «Повторить настройку»: шаг готовности (S152, T110ah2b)",
                "step=" + window.preGame.SetupStep + ", hint=«" + window.preGame.SceneSetupHintText + "»");

            // голос «нет» на «Точность низка» (S84, S87, S121, T110c): то же, что покачивание, —
            // «Сохранить как есть». Нет модели или фикстуры: шаг голоса пропущен с записью
            // в журнал, как прежние голосовые шаги
            var accuracyNetFixture = MainWindow.VoiceFixturePath("нет");
            if (window.voice.ModelPresent && accuracyNetFixture != null && File.Exists(accuracyNetFixture))
            {
                SetupReachAccuracyLow();
                var net = MainWindow.ReadWavPcm16(accuracyNetFixture);
                window.voice.FeedFixture(net, net.Length); // команда придёт в поток окна через очередь диспетчера
                var kept = await MainWindow.WaitFor(() => window.sceneSetupState.Stage == SceneSetupStage.Done,
                    TimeSpan.FromSeconds(3));
                checks.Assert(kept && window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Done
                        && window.preGame.SceneSetupHintText == "Сцена сохранена как есть",
                    "голос «нет» на «Точность низка» сохраняет сцену как есть",
                    "stage=" + window.sceneSetupState.Stage + ", hint=«" + window.preGame.SceneSetupHintText + "»");
                window.preGame.SceneSetupDoneButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu && !window.sceneSetupState.SceneSetupActive,
                    "после голоса «нет» кнопка «Готов» открывает главное меню (S126, T110ac)",
                    "screen=" + window.preGame.CurrentScreen + ", active=" + window.sceneSetupState.SceneSetupActive);
            }
            else
            {
                checks.Say("шаг=голос-нет-точность пропущен: нет модели или фикстуры");
            }

            // голос «да» на «Точность низка» (S84, S87, S121, S130, T110c): «Повторить
            // настройку» — показы сбрасываются, шаг готовности. Нет модели или фикстуры:
            // шаг голоса пропущен с записью в журнал, как прежние голосовые шаги
            var accuracyDaFixture = MainWindow.VoiceFixturePath("да");
            if (window.voice.ModelPresent && accuracyDaFixture != null && File.Exists(accuracyDaFixture))
            {
                SetupReachAccuracyLow();
                var da = MainWindow.ReadWavPcm16(accuracyDaFixture);
                window.voice.FeedFixture(da, da.Length); // команда придёт в поток окна через очередь диспетчера
                var voiceRestart = await MainWindow.WaitFor(
                    () => window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready, TimeSpan.FromSeconds(3));
                checks.Assert(voiceRestart && window.sceneSetupState.Stage == SceneSetupStage.Ready
                        && window.preGame.SceneSetupHintText == SceneSetupTexts.SceneSetupHintReady,
                    "голос «да» на «Точность низка» повторяет настройку: шаг готовности",
                    "stage=" + window.sceneSetupState.Stage + ", hint=«" + window.preGame.SceneSetupHintText + "»");
                window.preGame.GoBack(); // выход с настройки без сохранения
                checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu && !window.sceneSetupState.SceneSetupActive,
                    "после голоса «да» выход с настройки ведёт в главное меню",
                    "screen=" + window.preGame.CurrentScreen + ", active=" + window.sceneSetupState.SceneSetupActive);
            }
            else
            {
                checks.Say("шаг=голос-да-точность пропущен: нет модели или фикстуры");
            }

            // (д) показ не принят, пока рука двигалась; после остановки принят через
            // время удержания из настроек (те же часы, что вели удержание;
            // S125, T110ac, T110ae4)
            SetupEnterPoints();
            var (moveU, moveV) = SceneSetupState.Targets[0];
            var moveX = moveU * window.shell.ActualWidth;
            var moveY = (1.0 - moveV) * window.shell.ActualHeight;
            // 3 секунды движения: треугольный ход туда-обратно, размах 250 px, период 0,6 с —
            // скорость хода по модулю постоянная, 500 px за 0,3 с ≈ 23 град/с на плоскости
            // демо-сцены (1 градус ≈ 73 px), выше порога покоя StillSpeedDegPerSec 12 град/с;
            // дрожь и медленный синус (80 px, 1 с ≈ 7 град/с) этим порогом считаются покоем
            for (var ticks = 0; ticks < 90; ticks++)
            {
                var moveT = ticks / 30.0;
                // tri(t) = 4·|frac(t/T + 0,25) − 0,5| − 1: значения от −1 до 1, ход линейный,
                // скорость по модулю постоянная (T = 0,6 с)
                var moveTri = 4.0 * Math.Abs(moveT / 0.6 + 0.25 - Math.Floor(moveT / 0.6 + 0.25)) - 1.0;
                window.gestureDemoPose = GestureDemo.PointAt(
                    moveX + (250.0 * moveTri), moveY,
                    window.shell.ActualWidth, window.shell.ActualHeight);
                window.StepSceneSetup(1.0 / 30.0);
            }

            checks.Assert(window.sceneSetupState.Aims.Count == 0,
                "показ не принят, пока рука двигалась",
                "показов=" + window.sceneSetupState.Aims.Count.ToString(inv));
            window.gestureDemoPose = GestureDemo.PointAt(moveX, moveY, window.shell.ActualWidth, window.shell.ActualHeight);
            var moveAims = window.sceneSetupState.Aims.Count;
            var ticksToAccept = 0;
            for (var ticks = 0; ticks < 200 && window.sceneSetupState.Aims.Count == moveAims; ticks++)
            {
                ticksToAccept = ticks;
                window.StepSceneSetup(1.0 / 30.0);
            }

            window.gestureDemoPose = null;
            checks.Assert(window.sceneSetupState.Aims.Count == moveAims + 1 && ticksToAccept >= (int)(window.settingsState.Tuning.HoldSec * 30),
                "после остановки показ принят не раньше времени удержания из настроек",
                "показов=" + window.sceneSetupState.Aims.Count.ToString(inv)
                + ", тиков до приёма=" + ticksToAccept.ToString(inv));
            window.preGame.GoBack();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu && !window.sceneSetupState.SceneSetupActive,
                "выход с настройки после проверки приёма ведёт в главное меню",
                "screen=" + window.preGame.CurrentScreen);

            // число целей шага повтора показа (решатель не сошёлся, S113; T110y3b):
            // шапка с «Нет» и «Повторить показ» — четыре; полоса строит RebuildSceneSetup
            window.StartSceneSetup();
            window.shell.UpdateLayout();
            window.preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Retry);
            window.shell.UpdateLayout();
            ui.AssertScreenFits("полная настройка: повтор показа");
            checks.Assert(window.CollectGestureTargets(window.preGame.GestureRoot!).Count == 4,
                "на шаге повтора показа целей четыре: шапка с «Нет» и «Повторить показ» (T110y3b, S155)",
                "целей=" + window.CollectGestureTargets(window.preGame.GestureRoot!).Count.ToString(inv));
            window.preGame.GoBack();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu && !window.sceneSetupState.SceneSetupActive,
                "выход с шага повтора ведёт в главное меню",
                "screen=" + window.preGame.CurrentScreen + ", active=" + window.sceneSetupState.SceneSetupActive);

            // голос «да» на шаге готовности полной настройки (S84, S87, S121, T110c):
            // фикстура «да» без микрофона нажимает «Готов» — открывается шаг показов
            // с первой точки и первого прохода, как от кивка. Нет модели или фикстуры:
            // шаг пропущен с записью в журнал, как прежние голосовые шаги
            var readyDaFixture = MainWindow.VoiceFixturePath("да");
            if (window.voice.ModelPresent && readyDaFixture != null && File.Exists(readyDaFixture))
            {
                window.StartSceneSetup();
                var daNext = MainWindow.FindButtonByText(window.preGame.Root, "Дальше ›");
                checks.Assert(daNext != null, "«Дальше ›» шага диагонали для голоса «да» найдена",
                    "screen=" + window.preGame.CurrentScreen);
                daNext!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                checks.Assert(window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready,
                    "вход для голоса «да» открыт шаг готовности", "step=" + window.preGame.SetupStep);
                var da = MainWindow.ReadWavPcm16(readyDaFixture);
                window.voice.FeedFixture(da, da.Length); // команда придёт в поток окна через очередь диспетчера
                var voiceReady = await MainWindow.WaitFor(
                    () => window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Points, TimeSpan.FromSeconds(3));
                checks.Assert(voiceReady && window.preGame.SceneSetupCounterText == "1 из 5"
                        && window.preGame.SceneSetupPassLineText == "Круг 1 из 2 · центр",
                    "голос «да» на шаге готовности нажимает «Готов»: шаг показов открыт",
                    "step=" + window.preGame.SetupStep
                    + ", счётчик=" + window.preGame.SceneSetupCounterText
                    + ", круг=" + window.preGame.SceneSetupPassLineText);
                window.preGame.GoBack();
                checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu && !window.sceneSetupState.SceneSetupActive,
                    "после голоса «да» выход с настройки ведёт в главное меню",
                    "screen=" + window.preGame.CurrentScreen + ", active=" + window.sceneSetupState.SceneSetupActive);
            }
            else
            {
                checks.Say("шаг=голос-да-готовность пропущен: нет модели или фикстуры");
            }
        }
    }
}
