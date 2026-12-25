// Regression/PreGameSceneSetupEntryRegression.cs — сегмент «вход в полную настройку:
// диагональ и готовность» прогона pregame (К16-g, файл 1 из 4 группы «Полная настройка», нарезка водителей
// регрессий, specs/player/trial-architecture.md): «Настройка сцены» главного меню
// открывает полную настройку, не заглушку; шаг диагонали — восемь целей, ступень 50
// по умолчанию и 65 по выбору, покачивание не выходит; «Дальше ›» открывает шаг
// готовности — четыре цели, покачивание ничего не делает, кивок нажимает «Готов»;
// покачивание на шаге показов не выходит. Сегмент заканчивает на открытом шаге
// показов «1 из 5», экран продолжает следующий сегмент. Код перенесён слово в слово
// (К16, строка T111f8y–T111f8af); обращение к членам окна — через window, к журналу
// проверок — через checks, к помощникам интерфейса — через ui.

using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>Сегмент «вход в полную настройку: диагональ и готовность» прогона pregame:
    /// вход «Настройка сцены» из главного меню, шаг диагонали, шаг готовности, вход в показы
    /// центра первого круга (S112, S113, S121, S124, T110s2, T110b, T110ac).</summary>
    internal sealed class PreGameSceneSetupEntryRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameSceneSetupEntryRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public void Run()
        {
            // 1c-настройка (specs/player/trial-scene.md, S112, S113, T110s2): «Настройка сцены»
            // главного меню открывает полную настройку, не заглушку; итеративная калибровка
            // по пяти точкам: точные демо-лучи — после первого прохода настройка не завершена,
            // после второго «Сцена настроена», экран в файле с ошибкой центра меньше 0,05 м
            // и средней ошибкой меньше 0,02 м
            ui.AssertScreenFits("главное меню");
            var setupButton = MainWindow.FindButtonByText(window.preGame.Root, "Настройка сцены");
            checks.Assert(setupButton != null, "кнопка «Настройка сцены» главного меню найдена",
                "screen=" + window.preGame.CurrentScreen);
            setupButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.SceneSetup,
                "«Настройка сцены» открывает полную настройку, не заглушку",
                "screen=" + window.preGame.CurrentScreen);
            window.shell.UpdateLayout();
            ui.AssertScreenFits("полная настройка: диагональ");
            checks.Assert(window.CollectGestureTargets(window.preGame.GestureRoot!).Count == 8,
                "на шаге диагонали целей восемь: шапка с «Нет», четыре ступени и «Дальше ›» (T110y3b, S155)",
                "целей=" + window.CollectGestureTargets(window.preGame.GestureRoot!).Count.ToString(inv));
            checks.Assert(window.preGame.HeaderText == "Настройка сцены", "заголовок экрана — «Настройка сцены»",
                "header=" + window.preGame.HeaderText);
            checks.Assert(window.preGame.SceneSetupHintText == SceneSetupTexts.SceneSetupHintDiagonal,
                "шаг диагонали показывает подсказку",
                "hint=" + (window.preGame.SceneSetupHintText.Length == 0 ? "пусто" : "«" + window.preGame.SceneSetupHintText + "»"));
            checks.Assert(window.preGame.SelectedSetupDiagonalStep == 50.0,
                "по умолчанию подсвечена ступень текущей диагонали сцены (50 записана «Сохранить» параметров)",
                "выбрана=" + (window.preGame.SelectedSetupDiagonalStep?.ToString("0", inv) ?? "нет"));
            // покачивание на шаге диагонали не выходит из настройки (S124, T110ac):
            // пауза стойкой гасит кулдаун покачивания (CooldownSec 0,8 с = 24 тика)
            window.DriveGestures(GestureDemo.Stance(), 26);
            window.DriveGestures(GestureDemo.Shake(0.10), 9);
            window.DriveGestures(GestureDemo.Shake(-0.10), 9);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.SceneSetup
                    && window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Diagonal
                    && window.sceneSetupState.SceneSetupActive,
                "покачивание на шаге диагонали не выходит из настройки",
                "screen=" + window.preGame.CurrentScreen + ", step=" + window.preGame.SetupStep
                + ", active=" + window.sceneSetupState.SceneSetupActive);
            var setupStep65 = MainWindow.FindButtonByText(window.preGame.Root, "65");
            checks.Assert(setupStep65 != null, "кнопка ступени «65» найдена", "screen=" + window.preGame.CurrentScreen);
            setupStep65!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.SelectedSetupDiagonalStep == 65.0,
                "выбор ступени диагонали переносит подсветку",
                "выбрана=" + (window.preGame.SelectedSetupDiagonalStep?.ToString("0", inv) ?? "нет"));
            // ступень 65: демо-лучи целятся в точки демо-сцены (65″, GestureDemo.Scene), решателю
            // нужна та же диагональ
            var setupNext = MainWindow.FindButtonByText(window.preGame.Root, "Дальше ›");
            checks.Assert(setupNext != null, "кнопка «Дальше ›» шага диагонали найдена", "screen=" + window.preGame.CurrentScreen);
            setupNext!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready
                    && window.preGame.SceneSetupHintText == SceneSetupTexts.SceneSetupHintReady,
                "«Дальше ›» открывает шаг готовности",
                "hint=" + window.preGame.SceneSetupHintText);
            window.shell.UpdateLayout(); // подсчёт после раскладки: полоса построена, цели на месте (T110y3f)
            checks.Assert(window.CollectGestureTargets(window.preGame.GestureRoot!).Count == 4,
                "на шаге готовности целей четыре: шапка с «Нет» и «Готов» (T110y3b, S155)",
                "целей=" + window.CollectGestureTargets(window.preGame.GestureRoot!).Count.ToString(inv));
            var setupReady = MainWindow.FindButtonByText(window.preGame.Root, "Готов");
            checks.Assert(setupReady != null, "кнопка «Готов» шага готовности найдена", "screen=" + window.preGame.CurrentScreen);

            // покачивание на шаге готовности ничего не делает (S121, T110b): игрок
            // только что подошёл и поворачивает голову; экран и шаг не меняются
            window.DriveGestures(GestureDemo.Shake(0.10), 9);
            window.DriveGestures(GestureDemo.Shake(-0.10), 9);
            checks.Assert(window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready
                    && window.preGame.CurrentScreen == PreGameScreen.SceneSetup,
                "покачивание на шаге готовности ничего не делает",
                "step=" + window.preGame.SetupStep + ", screen=" + window.preGame.CurrentScreen);

            // кивок на шаге готовности нажимает «Готов» (S121, T110b): цели под
            // курсором нет, ответ головой решает окно. Игрок стоит с опущенными
            // руками (стойка, PointingHand.None): T110i3 кивок доходит до FreeNod
            // и при живой плоскости экрана. Пауза стойкой перед кивком гасит
            // кулдаун покачивания выше (CooldownSec 0,8 с = 24 тика, покачивание
            // зовётся на 10-м тике): без неё порог кива на первом кадре позы не
            // остывший, сигнал глотается и до конца удержания позы не повторяется
            // (база головы заморожена: 0,10 больше BaselineFreezeM 0,03)
            var readySteps = window.gestures.StepCount;
            window.DriveGestures(GestureDemo.Stance(), 26);
            window.DriveGestures(GestureDemo.Nod(-0.10), 15);
            checks.Assert(window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Points
                    && window.preGame.SceneSetupCounterText == "1 из 5"
                    && window.preGame.SceneSetupPassLineText == "Круг 1 из 2 · центр"
                    && window.gestures.StepCount > readySteps,
                "кивок на шаге готовности нажимает «Готов»: шаг показов с первой точки, первый круг",
                "step=" + window.preGame.SetupStep
                + ", счётчик=" + window.preGame.SceneSetupCounterText
                + ", круг=" + window.preGame.SceneSetupPassLineText
                + ", StepCount+" + (window.gestures.StepCount - readySteps).ToString(inv));
            window.shell.UpdateLayout();
            checks.Assert(window.CollectGestureTargets(window.preGame.GestureRoot!).Count == 0,
                "на шаге показов целей нет: полосы нет, плашки шапки вне целей, курсор спрятан (T110y3b)",
                "целей=" + window.CollectGestureTargets(window.preGame.GestureRoot!).Count.ToString(inv));

            // покачивание на шаге показов не выходит из настройки (S124, T110ac):
            // на показах «нет» головой не задано, покачивание ничего не делает;
            // пауза стойкой гасит кулдаун покачивания (CooldownSec 0,8 с = 24 тика)
            window.DriveGestures(GestureDemo.Stance(), 26);
            window.DriveGestures(GestureDemo.Shake(0.10), 9);
            window.DriveGestures(GestureDemo.Shake(-0.10), 9);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.SceneSetup
                    && window.preGame.SetupStep == PreGameChrome.SceneSetupStep.Points
                    && window.sceneSetupState.SceneSetupActive,
                "покачивание на шаге показов не выходит из настройки",
                "screen=" + window.preGame.CurrentScreen + ", step=" + window.preGame.SetupStep
                + ", active=" + window.sceneSetupState.SceneSetupActive);
        }
    }
}
