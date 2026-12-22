// Regression/PreGameMenuRegression.cs — сегмент «Меню, настройки, параметры сцены» прогона
// pregame (К16-f, нарезка водителей регрессий, specs/player/trial-architecture.md): шесть
// кнопок главного меню, настройки игры (время удержания, «−» и «+», граница 6,0 с, выход
// шапкой, покачивание), удержание точки полной настройки по времени из настроек, экран
// «Параметры сцены» из файла с известными числами и без сцены. Код сегмента перенесён
// слово в слово (К16, строка T111f8y–T111f8af); обращение к членам окна — через window,
// к журналу проверок — через checks, к помощникам интерфейса — через ui.

using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>Сегмент «Меню, настройки, параметры сцены» прогона pregame: цели главного
    /// меню, настройки времени удержания, экран «Параметры сцены» по файлу известных чисел
    /// и без сцены (S116, S117, T109t1, T110ae4).</summary>
    internal sealed class PreGameMenuRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameMenuRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public void Run()
        {
            // 1c-параметры (specs/player/trial-scene.md, S116, S117, T109t1): главное меню
            // предлагает пять кнопок-целей; «Параметры сцены» открывает экран параметров;
            // таблица показывает величины из файла с известными числами; выбор ступени
            // подсвечивается, «Сохранить» пишет диагональ в файл сцены; «‹ Назад» — в меню
            ui.AssertScreenFits("главное меню");
            var menuTargets = window.CollectGestureTargets(window.preGame.GestureRoot!);
            foreach (var title in new[] { "Танцевать", "Обучение", "Настройка сцены", "Параметры сцены", "3D сцена", "Настройки" })
            {
                checks.Assert(menuTargets.Any(t => t.Element is Button menuButton
                        && menuButton.Content is TextBlock menuLabel && menuLabel.Text == title),
                    "в главном меню шесть кнопок-целей", "цели не содержат «" + title + "»");
            }

            // настройки игры (specs/player/trial-settings.md, «Регрессии», T110ae4): кнопка
            // главного меню, экран со значением, «−» и «+» с записью демо-файла, граница,
            // покачивание, удержание точки полной настройки по времени из настроек
            window.ApplyTuning(TuningSettings.Default); // удержание сброшено к умолчанию для шагов ниже
            checks.Assert(Math.Abs(window.TuningForChecks.HoldSec - TuningSettings.DefaultHoldSec) < 1e-9,
                "настройки удержания сброшены к умолчанию",
                "holdSec=" + window.TuningForChecks.HoldSec.ToString("0.0", inv));
            checks.Assert(window.preGame.MenuSettingsButton != null,
                "в главном меню есть кнопка «Настройки»", "screen=" + window.preGame.CurrentScreen);
            window.preGame.MenuSettingsButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Settings
                    && window.preGame.SettingsHoldValueText == "2,5 с",
                "экран «Настройки» показывает время удержания 2,5 с",
                "screen=" + window.preGame.CurrentScreen + ", значение=" + window.preGame.SettingsHoldValueText);
            window.preGame.SettingsMinusButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.SettingsHoldValueText == "2,0 с" && Math.Abs(window.TuningForChecks.HoldSec - 2.0) < 1e-9
                    && Math.Abs(TuningStore.Load(window.TuningPathForChecks).HoldSec - 2.0) < 1e-9,
                "кнопка «−» уменьшает время удержания до 2,0 с и пишет демо-файл настроек",
                "значение=" + window.preGame.SettingsHoldValueText + ", holdSec=" + window.TuningForChecks.HoldSec.ToString("0.0", inv)
                + ", файл=" + TuningStore.Load(window.TuningPathForChecks).HoldSec.ToString("0.0", inv));
            window.preGame.SettingsPlusButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.SettingsHoldValueText == "2,5 с"
                    && Math.Abs(window.TuningForChecks.HoldSec - TuningSettings.DefaultHoldSec) < 1e-9,
                "кнопка «+» возвращает 2,5 с",
                "значение=" + window.preGame.SettingsHoldValueText + ", holdSec=" + window.TuningForChecks.HoldSec.ToString("0.0", inv));
            window.ApplyTuning(new TuningSettings(TuningSettings.MaxHoldSec));
            window.preGame.SettingsPlusButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.SettingsHoldValueText == "6,0 с"
                    && Math.Abs(window.TuningForChecks.HoldSec - TuningSettings.MaxHoldSec) < 1e-9,
                "на границе 6,0 с кнопка «+» ничего не делает",
                "значение=" + window.preGame.SettingsHoldValueText + ", holdSec=" + window.TuningForChecks.HoldSec.ToString("0.0", inv));
            window.ApplyTuning(TuningSettings.Default);
            // «‹ Главное» шапки с настроек ведёт в главное меню (S2, T110ae4): экран первого уровня
            var settingsBackButton = MainWindow.FindButtonByText(window.preGame.Root, "‹ Главное");
            checks.Assert(settingsBackButton != null, "на экране «Настройки» кнопка шапки «‹ Главное» найдена",
                "screen=" + window.preGame.CurrentScreen);
            settingsBackButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "на экране «Настройки» кнопка шапки «‹ Главное» ведёт в главное меню",
                "screen=" + window.preGame.CurrentScreen);
            window.preGame.Show(PreGameScreen.Settings); // покачивание проверяется на открытом экране настроек
            window.shell.UpdateLayout();
            window.DriveGestures(GestureDemo.Stance(), 30); // пауза стойкой гасит кулдаун (как в шагах T110ac)
            window.DriveGestures(GestureDemo.Shake(0.10), 9);
            window.DriveGestures(GestureDemo.Shake(-0.10), 9);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "покачивание на экране настроек ведёт в главное меню",
                "screen=" + window.preGame.CurrentScreen);
            window.ApplyTuning(new TuningSettings(2.0)); // удержание точки — из настройки (S3, T110ae4)
            window.StartSceneSetup();
            window.shell.UpdateLayout();
            var tuneSetNext = MainWindow.FindButtonByText(window.preGame.Root, "Дальше ›");
            checks.Assert(tuneSetNext != null, "«Дальше ›» полной настройки найдена для проверки удержания из настроек",
                "screen=" + window.preGame.CurrentScreen);
            tuneSetNext!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var tuneSetReady = MainWindow.FindButtonByText(window.preGame.Root, "Готов");
            checks.Assert(tuneSetReady != null, "«Готов» полной настройки найдена для проверки удержания из настроек",
                "screen=" + window.preGame.CurrentScreen);
            tuneSetReady!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var tuneAimsBefore = window.sceneSetupAims.Count;
            var (tuneU, tuneV) = MainWindow.SceneSetupTargets[0];
            var tuneX = tuneU * window.shell.ActualWidth;
            var tuneY = (1.0 - tuneV) * window.shell.ActualHeight;
            window.GestureDemoPoseForChecks = GestureDemo.PointAt(tuneX, tuneY, window.shell.ActualWidth, window.shell.ActualHeight);
            var tuneTicksToAccept = 0;
            for (var ticks = 0; ticks < 200 && window.sceneSetupAims.Count == tuneAimsBefore; ticks++)
            {
                tuneTicksToAccept = ticks;
                window.StepSceneSetup(1.0 / 30.0);
            }

            window.GestureDemoPoseForChecks = null;
            checks.Assert(window.sceneSetupAims.Count == tuneAimsBefore + 1
                    && tuneTicksToAccept >= (int)(window.TuningForChecks.HoldSec * 30),
                "удержание точки настройки срабатывает по времени из настроек: принят не раньше 2,0 секунд часов настройки и принят",
                "показов=" + window.sceneSetupAims.Count.ToString(inv)
                + ", тиков до приёма=" + tuneTicksToAccept.ToString(inv));
            window.preGame.GoBack(); // выход из настройки кнопкой шапки — без сохранения
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "выход из настройки после проверки удержания ведёт в меню",
                "screen=" + window.preGame.CurrentScreen);
            window.ApplyTuning(TuningSettings.Default); // настройки возвращены к умолчанию для остальных шагов

            // файл с известными числами (S117, T109t1): в регрессии это data/preview/scene-demo.json,
            // как у быстрой проверки; известная сцена — демо-экран 65 дюймов, пол 1,2 метра,
            // направление 0, точка игрока (0; 0,95; 0), проверка 0,05 метра
            window.SceneForChecks = SceneSettings.Empty
                .WithScreen(GestureDemo.Scene, DateTime.UtcNow)
                .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
                .WithFacing(0.0, new DanceLab.Core.Scene.Vec3(0.0, 0.95, 0.0))
                .WithCheck(0.05, DateTime.UtcNow);
            window.SaveScene();
            window.preGame.SetScene(window.SceneForChecks);
            var paramsButton = MainWindow.FindButtonByText(window.preGame.Root, "Параметры сцены");
            checks.Assert(paramsButton != null, "кнопка «Параметры сцены» главного меню найдена",
                "screen=" + window.preGame.CurrentScreen);
            paramsButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.SceneParams,
                "кнопка «Параметры сцены» открывает экран параметров",
                "screen=" + window.preGame.CurrentScreen);
            window.shell.UpdateLayout();
            ui.AssertScreenFits("параметры сцены");
            checks.Assert(window.CollectGestureTargets(window.preGame.GestureRoot!).Count == 9,
                "на «Параметрах сцены» целей девять: шапка с «Нет», четыре ступени, «Высота сенсора ›» и «Сохранить» (T110y3b, S133, S155)",
                "целей=" + window.CollectGestureTargets(window.preGame.GestureRoot!).Count.ToString(inv));
            checks.Assert(window.preGame.SceneParamsText.Contains("65") && window.preGame.SceneParamsText.Contains("1.44")
                    && window.preGame.SceneParamsText.Contains("0.81") && window.preGame.SceneParamsText.Contains("1.20")
                    && window.preGame.SceneParamsText.Contains("0.95")
                    && window.preGame.SceneParamsText.Contains("измерено") && window.preGame.SceneParamsText.Contains("внесено"),
                "параметры сцены показывают величины из файла",
                "таблица=" + window.preGame.SceneParamsText);
            checks.Assert(window.preGame.SceneParamsText.Contains("Дистанция до экрана")
                    && window.preGame.SceneParamsText.Contains("2.50")
                    && window.preGame.SceneParamsText.Contains("Средняя ошибка проверки")
                    && window.preGame.SceneParamsText.Contains("5.0 см"),
                "таблица показывает дистанцию до экрана и ошибку последней проверки (S117, T109t2)",
                "таблица=" + window.preGame.SceneParamsText);
            checks.Assert(window.preGame.DiagonalButtonTitles.SequenceEqual(new[] { "43", "50", "55", "65" }),
                "ряд 2 называет ступени диагонали",
                "ступени=" + string.Join(",", window.preGame.DiagonalButtonTitles));
            checks.Assert(window.preGame.SelectedDiagonalButtonTitle == "65",
                "ступень текущей диагонали подсвечена",
                "подсвечена=" + (window.preGame.SelectedDiagonalButtonTitle ?? "нет"));
            var step50 = MainWindow.FindButtonByText(window.preGame.Root, "50");
            checks.Assert(step50 != null, "кнопка ступени «50» найдена", "screen=" + window.preGame.CurrentScreen);
            step50!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.SelectedDiagonalButtonTitle == "50",
                "выбор ступени переносит подсветку",
                "подсвечена=" + (window.preGame.SelectedDiagonalButtonTitle ?? "нет"));
            checks.Assert(Math.Abs(SceneStore.Load(window.ScenePathForChecks).Current.DiagonalIn - 65.0) < 1e-9,
                "выбор ступени сам файл сцены не пишет",
                "diagonalIn=" + SceneStore.Load(window.ScenePathForChecks).Current.DiagonalIn.ToString("0.0", inv));
            var saveDiagonal = MainWindow.FindButtonByText(window.preGame.Root, "Сохранить");
            checks.Assert(saveDiagonal != null, "кнопка «Сохранить» на параметрах сцены найдена",
                "screen=" + window.preGame.CurrentScreen);
            saveDiagonal!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(Math.Abs(SceneStore.Load(window.ScenePathForChecks).Current.DiagonalIn - 50.0) < 1e-9,
                "«Сохранить» пишет диагональ в файл сцены",
                "diagonalIn=" + SceneStore.Load(window.ScenePathForChecks).Current.DiagonalIn.ToString("0.0", inv));
            checks.Assert(window.preGame.SelectedDiagonalButtonTitle == "50",
                "после сохранения подсвечена сохранённая ступень",
                "подсвечена=" + (window.preGame.SelectedDiagonalButtonTitle ?? "нет"));
            window.preGame.GoBack();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "«‹ Назад» с параметров сцены ведёт в главное меню",
                "screen=" + window.preGame.CurrentScreen);

            // 1c-пусто (specs/player/trial-scene.md, S117, T109t1, T109t4): сцены нет —
            // «Сцена не настроена» в ряду 1 и кнопка «Настроить сцену» в ряду 2, открывающая
            // полную настройку тем же событием, что пункт главного меню; ступеней и
            // «Сохранить» нет (целей три: шапка и «Настроить сцену»)
            window.SceneForChecks = SceneSettings.Empty;
            window.preGame.SetScene(window.SceneForChecks);
            window.preGame.Show(PreGameScreen.SceneParams);
            window.shell.UpdateLayout();
            ui.AssertScreenFits("параметры сцены без сцены");
            checks.Assert(window.preGame.SceneParamsText == "Сцена не настроена",
                "без сцены таблица называет «Сцена не настроена»",
                "таблица=" + window.preGame.SceneParamsText);
            checks.Assert(window.preGame.DiagonalButtonTitles.Count == 0 && MainWindow.FindButtonByText(window.preGame.Root, "Сохранить") == null,
                "без сцены ступеней диагонали и «Сохранить» нет",
                "ступеней=" + window.preGame.DiagonalButtonTitles.Count.ToString(inv));
            checks.Assert(window.CollectGestureTargets(window.preGame.GestureRoot!).Count == 4,
                "на «Параметрах сцены» без сцены целей четыре: шапка с «Нет» и «Настроить сцену» (S155)",
                "целей=" + window.CollectGestureTargets(window.preGame.GestureRoot!).Count.ToString(inv));
            var setupFromEmpty = MainWindow.FindButtonByText(window.preGame.Root, "Настроить сцену");
            checks.Assert(setupFromEmpty != null, "без сцены на «Параметрах сцены» есть кнопка «Настроить сцену»",
                "screen=" + window.preGame.CurrentScreen);
            setupFromEmpty!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.SceneSetup,
                "«Настроить сцену» открывает полную настройку (та же, что пункт меню)",
                "screen=" + window.preGame.CurrentScreen);
            window.preGame.GoBack();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu,
                "«‹ Главное» возвращает из полной настройки в главное меню",
                "screen=" + window.preGame.CurrentScreen);
            window.SceneForChecks = SceneStore.Load(window.ScenePathForChecks).Current;
            window.preGame.SetScene(window.SceneForChecks);
            window.preGame.Show(PreGameScreen.Menu); // продолжение регрессии — из главного меню
        }
    }
}
