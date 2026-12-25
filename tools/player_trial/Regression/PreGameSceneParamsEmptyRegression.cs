// Regression/PreGameSceneParamsEmptyRegression.cs — сегмент «параметры сцены без сцены»
// прогона pregame (T111f8sr, нарезка водителей регрессий, specs/player/trial-architecture.md):
// сцены нет: «Сцена не настроена» в ряду 1, «Настроить сцену» открывает полную настройку
// тем же событием, что пункт главного меню, «‹ Главное» возвращает в меню. Код перенесён
// слово в слово (T111f8sr); обращение к членам окна — через window, к журналу проверок —
// через checks, к помощникам интерфейса — через ui.

using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>Сегмент «параметры сцены без сцены» прогона pregame: таблица называет
    /// «Сцена не настроена», «Настроить сцену» открывает полную настройку (S117, T109t1,
    /// T109t4).</summary>
    internal sealed class PreGameSceneParamsEmptyRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameSceneParamsEmptyRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public void Run()
        {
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
