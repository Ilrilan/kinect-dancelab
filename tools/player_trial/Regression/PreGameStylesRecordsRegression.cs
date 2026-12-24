// Regression/PreGameStylesRecordsRegression.cs — сегмент «путь по новому дереву: стиль,
// записи, карточка записи, кто играет» прогона pregame (К16-j, нарезка водителей регрессий,
// specs/player/trial-architecture.md): главное меню (плашка профиля в шапке и шесть кнопок
// полосы), стиль с листанием у края и голосом, «Локинг» открывает записи с вкладками,
// карточка записи в рамке, «‹ Стили» и «‹ Главное» шапки, «нет» головой с записей,
// «Кто играет» и «Профиль»; на каждом экране проверка «экран помещается в сетку». Код
// перенесён слово в слово (К16, строка T111f8y–T111f8af); обращение к членам окна — через
// window, к журналу проверок — через checks, к проверкам интерфейса — через ui.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Voice;

namespace PlayerTrial
{
    /// <summary>Сегмент «путь по новому дереву: стиль, записи, карточка записи, кто играет»
    /// прогона pregame: главное меню, листание стиля у края и голосом, вкладки записей,
    /// карточка записи, выходы по шапке и «нет» головой, экраны «Кто играет» и «Профиль»
    /// (S2, S140–S145, S147, S149, T109lc, T109ld, T110ae3, T110ae4, T110x2, T110y1,
    /// T110y2, T110y3a).</summary>
    internal sealed class PreGameStylesRecordsRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameStylesRecordsRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public async Task Run()
        {
            // 1new: путь по новому дереву (specs/player/trial-layout-gesture.md, S140, S141,
            // редакция 3, T110y1): главное меню → стиль с полосой и листанием у края → записи
            // с вкладками и листанием → карточка записи → назад по шапке; на каждом экране
            // проверка «экран помещается в сетку»
            ui.AssertScreenFits("главное меню");
            var menuBandTargets = window.CollectGestureTargets(window.preGame.GestureRoot!);
            // целей меню: одна плашка профиля в шапке («‹ Назад» в шапке меню нет, S142)
            // и шесть кнопок полосы — добавилась «Настройки» (S2, T110ae3, T110ae4)
            checks.Assert(menuBandTargets.Count == 7, "целей главного меню семь: плашка профиля и шесть кнопок полосы",
                "целей=" + menuBandTargets.Count.ToString(inv));
            var danceMenuButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Танцевать");
            checks.Assert(danceMenuButton != null, "кнопка «Танцевать» найдена в главном меню",
                "screen=" + window.preGame.CurrentScreen);
            danceMenuButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Styles && window.preGame.HeaderText == "Стиль",
                "«Танцевать» открывает экран стиля", "screen=" + window.preGame.CurrentScreen + ", header=" + window.preGame.HeaderText);
            ui.AssertScreenFits("стиль");
            var stylesTargets = window.CollectGestureTargets(window.preGame.GestureRoot!);
            checks.Assert(stylesTargets.Count == 8, "целей «Стиля» восемь: три в шапке («Нет», «‹ Главное», профиль) и пять в полосе (S155)",
                "целей=" + stylesTargets.Count.ToString(inv));
            checks.Assert(window.preGame.StylesPage == 0 && window.preGame.StylesPageCount == 4
                    && window.preGame.StyleButtonTitles.Count == 5 && window.preGame.SelectedStyleButtonTitle == null,
                "первая страница стиля показывает пять стилей из четырёх страниц, текущий стиль на ней не стоит",
                "страница=" + window.preGame.StylesPage.ToString(inv)
                + ", страниц=" + window.preGame.StylesPageCount.ToString(inv)
                + ", стилей=" + window.preGame.StyleButtonTitles.Count.ToString(inv)
                + ", выбран=" + (window.preGame.SelectedStyleButtonTitle ?? "нет"));

            // листание у края (S149, редакция 3): рука демо-человека за правым краем на высоте
            // полосы, неподвижно время удержания из настроек (T110ae4) — вторая страница;
            // край полосы 0,856 H
            var bandCenterY = 0.856 * window.shell.ActualHeight;
            window.DriveGestures(window.GesturePointAt(1.06 * window.shell.ActualWidth, bandCenterY), window.HoldTicks(1.5));
            checks.Assert(window.preGame.StylesPage == 1 && window.preGame.StyleButtonTitles.Count == 5,
                "рука за правым краем время удержания из настроек переворачивает на вторую страницу",
                "страница=" + window.preGame.StylesPage.ToString(inv)
                + ", стилей=" + window.preGame.StyleButtonTitles.Count.ToString(inv)
                + ", " + ui.PagerState());
            // рука вернулась в окно (взвод листания), затем за левый край — первая страница
            window.DriveGestures(window.GesturePointAt(window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0), 15);
            window.DriveGestures(window.GesturePointAt(-0.06 * window.shell.ActualWidth, bandCenterY), window.HoldTicks(1.5));
            checks.Assert(window.preGame.StylesPage == 0 && window.preGame.StyleButtonTitles.Count == 5,
                "рука за левым краем возвращает на первую страницу",
                "страница=" + window.preGame.StylesPage.ToString(inv)
                + ", " + ui.PagerState());
            // на первой странице листание назад не действует: рука за левым краем держится дольше удержания из настроек
            window.DriveGestures(window.GesturePointAt(window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0), 15);
            window.DriveGestures(window.GesturePointAt(-0.06 * window.shell.ActualWidth, bandCenterY), window.HoldTicks(1.5));
            checks.Assert(window.preGame.StylesPage == 0, "на первой странице рука за левым краем страницу не меняет",
                "страница=" + window.preGame.StylesPage.ToString(inv)
                + ", " + ui.PagerState());
            // на последней странице листание вперёд не действует: рука за правым краем дольше удержания из настроек
            window.preGame.TurnStylesPage(3); // четвёртая страница (S143): 5, 5, 5, 4
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.StylesPage == 3 && window.preGame.StyleButtonTitles.Count == 4,
                "на последней странице стиля четыре кнопки",
                "страница=" + window.preGame.StylesPage.ToString(inv)
                + ", стилей=" + window.preGame.StyleButtonTitles.Count.ToString(inv));
            window.DriveGestures(window.GesturePointAt(1.06 * window.shell.ActualWidth, bandCenterY), window.HoldTicks(1.5));
            checks.Assert(window.preGame.StylesPage == 3, "на последней странице рука за правым краем страницу не меняет",
                "страница=" + window.preGame.StylesPage.ToString(inv)
                + ", " + ui.PagerState());
            window.preGame.TurnStylesPage(-3); // первая страница для шагов ниже
            window.shell.UpdateLayout();

            // листание голосом (T110x2, T110y3a): на «Стиле» фикстура «следующая страница»
            // перелистывает на вторую страницу, «предыдущая страница» — обратно на первую;
            // курсор не нужен: листание голосом работает и с опущенной рукой. Нет модели
            // или фикстур в манифесте — шаг пропускается с записью в журнал
            var nextPageFixture = MainWindow.VoiceFixturePath("следующая страница");
            var prevPageFixture = MainWindow.VoiceFixturePath("предыдущая страница");
            if (window.voice.ModelPresent && nextPageFixture != null && File.Exists(nextPageFixture)
                && prevPageFixture != null && File.Exists(prevPageFixture))
            {
                window.DriveGestures(GestureDemo.Stance(), 5); // рука опущена: голос листает без курсора
                var nextPagePcm = MainWindow.ReadWavPcm16(nextPageFixture);
                window.voice.FeedFixture(nextPagePcm, nextPagePcm.Length);
                var voicePageTurned = await MainWindow.WaitFor(() => window.preGame.StylesPage == 1, TimeSpan.FromSeconds(3));
                window.shell.UpdateLayout();
                checks.Assert(voicePageTurned, "«следующая страница» голосом перелистывает «Стиль» на вторую страницу",
                    "страница=" + window.preGame.StylesPage.ToString(inv));
                var prevPagePcm = MainWindow.ReadWavPcm16(prevPageFixture);
                window.voice.FeedFixture(prevPagePcm, prevPagePcm.Length);
                var voicePageBack = await MainWindow.WaitFor(() => window.preGame.StylesPage == 0, TimeSpan.FromSeconds(3));
                window.shell.UpdateLayout();
                checks.Assert(voicePageBack, "«предыдущая страница» голосом возвращает «Стиль» на первую страницу",
                    "страница=" + window.preGame.StylesPage.ToString(inv));
            }
            else
            {
                checks.Say("шаг=голос-листание пропущен: нет модели или фикстур ("
                    + (nextPageFixture ?? "нет") + ", " + (prevPageFixture ?? "нет") + ")");
            }

            // «Локинг» открывает записи: вкладка с записями, карточки в ряду (S143, S144);
            // «Локинг» стоит на второй странице (пять стилей на странице, редакция 3)
            window.preGame.TurnStylesPage(1);
            window.shell.UpdateLayout();
            // в наборе регрессии у «Локинг» три базовые связки, «Полных» нет: вкладки «Базовые 3»
            // и «Продвинутые 3», одна страница, листания нет (S144)
            var lockStyleButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Локинг");
            checks.Assert(lockStyleButton != null, "кнопка «Локинг» найдена на экране стиля",
                "screen=" + window.preGame.CurrentScreen);
            lockStyleButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Records && window.preGame.HeaderText == "Записи: Локинг"
                    && ui.TabSelected("Базовые 3") && window.preGame.CardTitles.Count == 3
                    && window.preGame.RecordsPageCount == 1,
                "«Локинг» открывает записи: вкладка «Базовые 3» в полосе, три карточки, одной странице листания нет",
                "screen=" + window.preGame.CurrentScreen + ", header=" + window.preGame.HeaderText
                + ", базовые=" + ui.TabSelected("Базовые 3").ToString(inv)
                + ", карточек=" + window.preGame.CardTitles.Count.ToString(inv)
                + ", страниц=" + window.preGame.RecordsPageCount.ToString(inv));
            ui.AssertScreenFits("записи");

            // карточка записи (S145, T109lc): связка 5 набора регрессии; два ряда целей,
            // сведения в строке состояния, «Назад» стала шапкой «‹ Записи»
            var comboCard = MainWindow.FindCardByTitle(window.preGame.Root, "Связка 5");
            checks.Assert(comboCard != null, "карточка «Связка 5» найдена на «Записях»",
                "карточек=" + window.preGame.CardTitles.Count.ToString(inv));
            var firstTakeOfCombo5 = window.preGame.RecordOfType(5);
            checks.Assert(FlowDecl.GetKind(comboCard!) == CommandKind.Press && FlowDecl.GetTarget(comboCard!) == Targets.RecordOpen(firstTakeOfCombo5?.Seq ?? string.Empty),
                "карточка «Связка 5» объявляет команду Record.Open первого исполнения (T111f5d2i)",
                "target=" + FlowDecl.GetTarget(comboCard!));
            new CatalogUi(window).OpenCard(comboCard); // тот же путь, что клик мышью: PointerInput по MouseLeftButtonDown (T111f5d2i)
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Record && window.CardSeqForChecks == (firstTakeOfCombo5?.Seq ?? string.Empty),
                "карточка «Связка 5» открыта с записи первого исполнения",
                "screen=" + window.preGame.CurrentScreen + ", cardSeq=" + window.CardSeqForChecks);
            ui.AssertScreenFits("карточка записи");
            checks.Say("шаг=карточка-состояние текст=" + window.preGame.RecordStatusText
                + " исполнений=" + window.preGame.TakesCount.ToString(inv));
            checks.Assert(window.preGame.RecordStatusText.Contains("Связка 5") && window.preGame.RecordStatusText.Contains("Сложность"),
                "строка состояния карточки называет запись и сложность",
                "текст=" + window.preGame.RecordStatusText);
            // карточка записи в рамке (S145, T110y2): полоса из шести («0,5×»..«2×»,
            // «Ракурс ›», «Старт»), сведений карточка в поле содержания, ряд целей над
            // карточкой — «‹»/«›» исполнений при больше одного; «Один»/«Вдвоём» вне duo нет
            checks.Assert(window.preGame.BandCount == 6
                    && MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Ракурс ›") != null
                    && MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Старт") != null
                    && MainWindow.FindButtonByText(window.preGame.GestureRoot!, "0,5×") != null,
                "полоса карточки записи — шесть кнопок: ступени скорости, «Ракурс ›» и «Старт»",
                "кнопок=" + window.preGame.BandCount.ToString(inv)
                + ", screen=" + window.preGame.CurrentScreen);
            checks.Assert((window.preGame.TakesCount > 1) == (window.preGame.TakePrevButton != null && window.preGame.TakeNextButton != null)
                    && window.preGame.PlayersOneButton == null && window.preGame.PlayersTwoButton == null,
                "кнопки исполнений в ряду только при больше одного исполнения, «Один»/«Вдвоём» вне duo нет",
                "исполнений=" + window.preGame.TakesCount.ToString(inv)
                + ", ‹=" + (window.preGame.TakePrevButton != null).ToString(inv)
                + ", ›=" + (window.preGame.TakeNextButton != null).ToString(inv));
            var cardBackButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "‹ Записи");
            checks.Assert(cardBackButton != null, "«‹ Записи» шапки найдена на карточке", "screen=" + window.preGame.CurrentScreen);
            cardBackButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Records, "«‹ Записи» ведёт к записям стиля",
                "screen=" + window.preGame.CurrentScreen);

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

            // «Кто играет» и «Профиль» (S147, T109ld): карточки игроков, текущий отмечен,
            // выбор открывает «Профиль», «Танцевать» делает игрока текущим и открывает меню
            window.OpenProfiles();
            ui.AssertScreenFits("кто играет");
            checks.Assert(window.preGame.ProfileCardNames.Count == window.profiles.Profiles.Count,
                "карточки игроков показаны все", "карточек=" + window.preGame.ProfileCardNames.Count.ToString(inv)
                + ", профилей=" + window.profiles.Profiles.Count.ToString(inv));
            checks.Assert(window.preGame.MarkedProfileCard == window.profiles.Current?.Name,
                "текущий игрок отмечен", "отмечен=" + (window.preGame.MarkedProfileCard ?? "нет")
                + ", текущий=" + (window.profiles.Current?.Name ?? "нет"));
            var anyaCard = window.preGame.ProfileCardButton("Аня");
            checks.Assert(anyaCard != null, "карточка «Аня» найдена на «Кто играет»",
                "screen=" + window.preGame.CurrentScreen);
            anyaCard!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // путь мыши: команду Profile.Card ведёт таблица (T111f5d2zb2)
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Profile && window.preGame.ProfileStatusText.Contains("Аня"),
                "выбор карточки открывает «Профиль» со сводкой игрока",
                "screen=" + window.preGame.CurrentScreen + ", сводка=" + window.preGame.ProfileStatusText);
            ui.AssertScreenFits("профиль");
            var danceTile = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Танцевать");
            checks.Assert(danceTile != null, "кнопка «Танцевать» на «Профиле» найдена",
                "screen=" + window.preGame.CurrentScreen);
            danceTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.profiles.Current != null && window.profiles.Current.Name == "Аня"
                    && window.preGame.CurrentScreen == PreGameScreen.Menu,
                "«Танцевать» делает игрока текущим и открывает главное меню",
                "current=" + (window.profiles.Current?.Name ?? "нет") + ", screen=" + window.preGame.CurrentScreen);
        }
    }
}
