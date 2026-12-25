// Regression/PreGameStylesExitRegression.cs — сегмент «выходы с записей и стиля назад»
// прогона pregame (T111f8sr, нарезка водителей регрессий, specs/player/trial-architecture.md):
// «‹ Стили» шапки ведёт к стилю, «‹ Главное» шапки ведёт в главное меню, «нет» головой
// с записей: записи → стиль → главное меню. Код перенесён слово в слово (T111f8sr);
// обращение к членам окна — через window, к журналу проверок — через checks.
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Сегмент «выходы с записей и стиля назад» прогона pregame: шапки
    /// «‹ Стили» и «‹ Главное», покачивание с записей и стиля (S142).</summary>
    internal sealed class PreGameStylesExitRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;

        public PreGameStylesExitRegression(MainWindow window, RegressionChecks checks)
        {
            this.window = window;
            this.checks = checks;
        }

        public void Run()
        {
            // «‹ Стили» шапки ведёт к стилю, «‹ Главное» шапки ведёт в главное меню (S142)
            var headerStylesButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "‹ Стили");
            checks.Assert(headerStylesButton != null, "«‹ Стили» шапки найдена на «Записях»", "screen=" + window.preGame.CurrentScreen);
            headerStylesButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Styles, "«‹ Стили» шапки ведёт к стилю",
                "screen=" + window.preGame.CurrentScreen);
            var headerMenuButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "‹ Главное");
            checks.Assert(headerMenuButton != null, "«‹ Главное» шапки найдена на «Стиле»", "screen=" + window.preGame.CurrentScreen);
            headerMenuButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu, "«‹ Главное» шапки ведёт в главное меню",
                "screen=" + window.preGame.CurrentScreen);

            // «нет» головой: записи → стиль → главное меню (S142)
            window.preGame.SetGenre("LO");
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Records,
                "записи «Локинг» открыты для проверки покачивания", "screen=" + window.preGame.CurrentScreen);
            window.OnGestureShake();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Styles, "покачивание на «Записях» ведёт к «Стилю»",
                "screen=" + window.preGame.CurrentScreen);
            window.OnGestureShake();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu, "покачивание на «Стиле» ведёт в главное меню",
                "screen=" + window.preGame.CurrentScreen);
        }
    }
}
