// Regression/CatalogCameraRegression.cs — сегмент «экраны ракурса карточки записи» прогона
// catalog (К16-cat1, нарезка водителей регрессий, T111f8sr4, specs/player/trial-architecture.md):
// «Ракурс ›» пятой колонки ряда 2, страницы ряда положений, «Ракурсы эталона» с выбором
// «Один ракурс»/«Два ракурса» и сохранением в файл настройки сразу, ряд второго ракурса,
// возвраты «Основной ›» и покачиванием, «1 Спереди» закрывает экран. Тела перенесены слово
// в слово (раздел 5.3 arch-facts-regression-drivers-split.md); члены окна — через window,
// журнал проверок — через checks, помощники каталога — через ui, посадка экранов — через
// uiChecks; тексты и порядок строк журнала и протокола не меняются.

using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Сегмент «экраны ракурса карточки записи» прогона catalog: ряд положений
    /// «Ракурса» с листанием у края, «Ракурсы эталона» с выбором числа видов и сохранением
    /// в файл настройки сразу, ряд второго ракурса, возвраты «Основной ›» и покачиванием,
    /// выбор положения закрывает экран на карточку записи
    /// (S130, S134, S146, T109zc2, T110y2).</summary>
    internal sealed class CatalogCameraRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CatalogUi ui;
        private readonly CultureInfo inv;

        public CatalogCameraRegression(MainWindow window, RegressionChecks checks, CatalogUi ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public async Task Run(PreGameUiChecks uiChecks)
        {
            // 6b: экран «Ракурс» и отдельный экран «Ракурсы эталона» (S130, S134, S146, T109zc2):
            // «Ракурсы ›» пятой колонки ряда 2 открывает экран числа видов, выбор «Один
            // ракурс»/«Два ракурса» сохраняется в файл настройки сразу (в регрессиях файл
            // демонстрационный data/preview/appearance-demo.json, рабочий appearance.json
            // не пишется); «Второй ›» ведёт в ряд второго ракурса, выбор положения второго вида
            // экран не закрывает, «Основной ›» возвращает основной ряд, «нет» головой из ряда
            // второго ракурса ведёт в основной, из основного — на карточку записи (S146)
            MainWindow.FindButtonByText(window.preGame.Root, "Ракурс ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            checks.Say("шаг=ракурс-ряд screen=" + window.preGame.CurrentScreen
                + " положений=" + window.preGame.CameraButtonCount.ToString(inv)
                + " состояние=" + window.preGame.RecordStatusText);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Camera
                && window.preGame.CameraButtonCount == 9
                && window.preGame.HeaderText == "Ракурс",
                "на «Ракурсе» основной ряд: девять положений доступно",
                "screen=" + window.preGame.CurrentScreen + ", положений=" + window.preGame.CameraButtonCount.ToString(inv)
                + ", заголовок=" + window.preGame.HeaderText);
            // страницы по пять (S146, T110y2): страница 1 — положения 1-5, «Ракурсы ›» на второй
            checks.Assert(window.preGame.BandCount == 5 && MainWindow.FindButtonByText(window.preGame.Root, "Ракурсы ›") == null,
                "страница 1 «Ракурса» — пять положений без «Ракурсы ›»",
                "кнопок=" + window.preGame.BandCount.ToString(inv));
            window.preGame.TurnPage(1); // листание у края зовёт тот же TurnPage (S149, T110y2)
            window.shell.UpdateLayout();
            var viewsOpenButton = MainWindow.FindButtonByText(window.preGame.Root, "Ракурсы ›");
            checks.Assert(window.preGame.BandCount == 5 && viewsOpenButton != null,
                "страница 2 «Ракурса» — четыре положения и «Ракурсы ›»",
                "кнопок=" + window.preGame.BandCount.ToString(inv)
                + ", ракурсы=" + (viewsOpenButton != null));

            viewsOpenButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            if (window.viewsFeature.ViewCount != 1)
            {
                // прежний запуск (например, ui с --views 2) мог оставить в демо-файле два ракурса:
                // «Один ракурс» возвращает известное исходное состояние
                MainWindow.FindButtonByText(window.preGame.Root, "Один ракурс")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                window.shell.UpdateLayout();
            }

            // выбор перестраивает экран (подсветка числа видов), кнопки ищутся заново
            var viewsOneButton = MainWindow.FindButtonByText(window.preGame.Root, "Один ракурс");
            var viewsTwoButton = MainWindow.FindButtonByText(window.preGame.Root, "Два ракурса");
            checks.Say("шаг=ракурсы-эталона screen=" + window.preGame.CurrentScreen
                + " заголовок=" + window.preGame.HeaderText
                + " один=" + (viewsOneButton != null) + "/" + ui.IsSelected(viewsOneButton)
                + " два=" + (viewsTwoButton != null) + "/" + ui.IsSelected(viewsTwoButton));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Views
                && window.preGame.HeaderText == "Ракурсы эталона"
                && viewsOneButton != null && viewsTwoButton != null
                && ui.IsSelected(viewsOneButton) && !ui.IsSelected(viewsTwoButton)
                && MainWindow.FindButtonByText(window.preGame.Root, "Второй ›") == null,
                "«Ракурсы ›» открывает экран «Ракурсы эталона»: один ракурс выбран, «Второй ›» скрыта",
                "screen=" + window.preGame.CurrentScreen + ", заголовок=" + window.preGame.HeaderText
                + ", один=" + (viewsOneButton != null) + "/" + ui.IsSelected(viewsOneButton)
                + ", два=" + (viewsTwoButton != null) + "/" + ui.IsSelected(viewsTwoButton));
            uiChecks.AssertScreenFits("ракурсы эталона", expectedTargets: 5); // шапка и «Один ракурс», «Два ракурса» (T109t5e, S146)

            MainWindow.FindButtonByText(window.preGame.Root, "Два ракурса")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            var savedViews = AppearanceStore.Load(window.settingsState.AppearancePath);
            viewsOneButton = MainWindow.FindButtonByText(window.preGame.Root, "Один ракурс"); // экран перестроен
            viewsTwoButton = MainWindow.FindButtonByText(window.preGame.Root, "Два ракурса");
            var secondOpenButton = MainWindow.FindButtonByText(window.preGame.Root, "Второй ›");
            checks.Say("шаг=два-ракурса viewCount=" + window.viewsFeature.ViewCount.ToString(inv)
                + " файл=" + savedViews.ViewCount.ToString(inv) + "/" + savedViews.SecondCamera
                + " второй=" + (secondOpenButton != null));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Views
                && window.viewsFeature.ViewCount == 2 && savedViews.ViewCount == 2
                && savedViews.SecondCamera == window.viewsFeature.SecondViewCamera
                && secondOpenButton != null
                && ui.IsSelected(viewsTwoButton) && !ui.IsSelected(viewsOneButton),
                "«Два ракурса» включает два вида, настройка сразу в файле, экран остаётся, видна «Второй ›»",
                "screen=" + window.preGame.CurrentScreen + ", viewCount=" + window.viewsFeature.ViewCount.ToString(inv)
                + ", файл=" + savedViews.ViewCount.ToString(inv) + "/" + savedViews.SecondCamera
                + ", второй=" + window.viewsFeature.SecondViewCamera + ", кнопка=" + (secondOpenButton != null));
            uiChecks.AssertScreenFits("ракурсы эталона: два ракурса", expectedTargets: 6); // шапка и три кнопки (T109t5e, S146)

            secondOpenButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Camera
                && window.preGame.CameraButtonCount == 9
                && window.preGame.BandCount == 5
                && MainWindow.FindButtonByText(window.preGame.Root, "Основной ›") == null,
                "«Второй ›» открывает ряд второго ракурса: девять положений, страница 1 без угловой",
                "screen=" + window.preGame.CurrentScreen + ", положений=" + window.preGame.CameraButtonCount.ToString(inv)
                + ", кнопок=" + window.preGame.BandCount.ToString(inv));
            window.preGame.TurnPage(1); // «Основной ›» и положение 7 стоят на странице 2 (S146, T110y2)
            window.shell.UpdateLayout();
            checks.Assert(MainWindow.FindButtonByText(window.preGame.Root, "Основной ›") != null,
                "страница 2 ряда второго ракурса несёт «Основной ›»",
                "кнопок=" + window.preGame.BandCount.ToString(inv));

            MainWindow.FindButtonByText(window.preGame.Root, "7 Слева")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            savedViews = AppearanceStore.Load(window.settingsState.AppearancePath);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Camera
                && window.viewsFeature.SecondViewCamera == "c07" && savedViews.SecondCamera == "c07" && savedViews.ViewCount == 2,
                "положение второго вида сохранено в файл настройки сразу, экран не закрыт",
                "screen=" + window.preGame.CurrentScreen + ", второй=" + window.viewsFeature.SecondViewCamera
                + ", файл=" + savedViews.ViewCount.ToString(inv) + "/" + savedViews.SecondCamera);

            MainWindow.FindButtonByText(window.preGame.Root, "Основной ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            window.preGame.TurnPage(1); // «Ракурсы ›» основного ряда стоит на странице 2 (S146, T110y2)
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Camera
                && window.viewsFeature.ViewCount == 2 && MainWindow.FindButtonByText(window.preGame.Root, "Ракурсы ›") != null
                && window.preGame.CameraButtonCount == 9,
                "«Основной ›» возвращает основной ряд, «Ракурсы ›» на странице 2",
                "screen=" + window.preGame.CurrentScreen + ", viewCount=" + window.viewsFeature.ViewCount.ToString(inv)
                + ", положений=" + window.preGame.CameraButtonCount.ToString(inv));

            // «нет» головой из ряда второго ракурса ведёт в основной ряд (S146, T109zc2):
            // снова «Ракурсы ›» → «Второй ›», покачивание возвращает основной ряд, экран открыт
            MainWindow.FindButtonByText(window.preGame.Root, "Ракурсы ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            MainWindow.FindButtonByText(window.preGame.Root, "Второй ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            window.OnGestureShake();
            window.shell.UpdateLayout();
            window.preGame.TurnPage(1); // покачивание вернуло основной ряд на страницу 1 (вход заново)
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Camera
                && MainWindow.FindButtonByText(window.preGame.Root, "Ракурсы ›") != null
                && MainWindow.FindButtonByText(window.preGame.Root, "Основной ›") == null,
                "покачивание из ряда второго ракурса ведёт в основной ряд, экран не закрыт",
                "screen=" + window.preGame.CurrentScreen
                + ", ракурсы=" + (MainWindow.FindButtonByText(window.preGame.Root, "Ракурсы ›") != null)
                + ", основной=" + (MainWindow.FindButtonByText(window.preGame.Root, "Основной ›") != null));

            MainWindow.FindButtonByText(window.preGame.Root, "Ракурсы ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            MainWindow.FindButtonByText(window.preGame.Root, "Один ракурс")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            savedViews = AppearanceStore.Load(window.settingsState.AppearancePath);
            checks.Assert(window.viewsFeature.ViewCount == 1 && savedViews.ViewCount == 1
                && window.preGame.CurrentScreen == PreGameScreen.Views,
                "«Один ракурс» возвращает один ракурс, настройка сразу в файле, экран остаётся",
                "viewCount=" + window.viewsFeature.ViewCount.ToString(inv) + ", файл=" + savedViews.ViewCount.ToString(inv)
                + ", screen=" + window.preGame.CurrentScreen);

            window.OnGestureShake();
            window.shell.UpdateLayout();
            // вход заново открывает «Ракурс» на странице 1 основного ряда (правка T110y2f):
            // пять положений, «Ракурсы ›» стоит на странице 2, «1 Спереди» — на странице 1
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Camera
                && window.preGame.BandCount == 5
                && MainWindow.FindButtonByText(window.preGame.Root, "Ракурсы ›") == null
                && MainWindow.FindButtonByText(window.preGame.Root, "1 Спереди") != null,
                "покачивание с «Ракурсов эталона» ведёт в основной ряд «Ракурса», страница 1",
                "screen=" + window.preGame.CurrentScreen);

            MainWindow.FindButtonByText(window.preGame.Root, "1 Спереди")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Record,
                "выбор положения закрыл экран «Ракурс» на карточку записи (S146)",
                "screen=" + window.preGame.CurrentScreen);
        }
    }
}
