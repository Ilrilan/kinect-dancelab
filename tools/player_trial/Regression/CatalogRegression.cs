// Regression/CatalogRegression.cs — автоматическая проверка каталога (RunCatalogRegression).
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        private async Task RunCatalogRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-catalog.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
            var failures = new List<string>();
            void Say(string line) => log.Say(line);
            void Assert(bool ok, string name, string detail)
            {
                log.StepName = name;
                Say("ASSERT " + name + ": " + (ok ? "PASS" : "FAIL") + " (" + detail + ")");
                if (!ok)
                {
                    failures.Add(name + " (" + detail + ")");
                }
            }

            string Tr() => track == null ? "null" : "загружен";
            Say("regress catalog: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");

            // длительность и звёзды записи из таблицы показателей, текстом (T96, раздел 10);
            // записи со строкой нет — прочерки
            string DurationFromStatsTable(string seq)
            {
                foreach (var line in File.ReadAllLines(RepoPath("data/derived/trial/stats.tsv")))
                {
                    var parts = line.Split('\t');
                    if (parts.Length > 10 && parts[0] == seq
                        && double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out var sec))
                    {
                        var total = (int)Math.Round(sec);
                        return total / 60 + ":" + (total % 60).ToString("00", inv);
                    }
                }

                return "—";
            }

            string StarsFromStatsTable(string seq)
            {
                foreach (var line in File.ReadAllLines(RepoPath("data/derived/trial/stats.tsv")))
                {
                    var parts = line.Split('\t');
                    if (parts.Length > 10 && parts[0] == seq)
                    {
                        return parts[10];
                    }
                }

                return "—";
            }

            string DurationSecFromStatsTable(string seq)
            {
                foreach (var line in File.ReadAllLines(RepoPath("data/derived/trial/stats.tsv")))
                {
                    var parts = line.Split('\t');
                    if (parts.Length > 10 && parts[0] == seq)
                    {
                        return parts[5];
                    }
                }

                return "—";
            }

            // клик по карточке библиотеки по её реальному пути: рамка карточки ловит MouseLeftButtonDown (T96)
            void OpenCard(Border? card)
            {
                card?.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
                {
                    RoutedEvent = UIElement.MouseLeftButtonDownEvent,
                });
            }

            bool IsSelected(Button? button) => button != null
                && button.Background is SolidColorBrush brush && brush.Color == GameStyle.AccentColor;

            // первая кнопка с текстом на таком начале: вкладка «Полные N» — число танцев своё
            // у каждого стиля, по точному тексту вкладку не найти (T101d)
            Button? FindButtonStartingWith(DependencyObject root, string prefix)
            {
                var count = VisualTreeHelper.GetChildrenCount(root);
                for (var i = 0; i < count; i++)
                {
                    var child = VisualTreeHelper.GetChild(root, i);
                    if (child is Button button)
                    {
                        var text = button.Content as string ?? (button.Content as TextBlock)?.Text;
                        if (text != null && text.StartsWith(prefix, StringComparison.Ordinal))
                        {
                            return button;
                        }
                    }

                    if (child is Visual || child is Visual3D)
                    {
                        var nested = FindButtonStartingWith(child, prefix);
                        if (nested != null)
                        {
                            return nested;
                        }
                    }
                }

                return null;
            }

            try
            {
                // 1: на входе открыты записи «Локинг»: вкладка «Базовые 6» и пять карточек в ряду
                // (T96, раздел 11; S144, T109lb)
                await Task.Delay(1000);
                shell.UpdateLayout();
                Say("шаг=старт screen=" + preGame.CurrentScreen + " genre=" + preGame.CurrentGenre
                    + " карточек=" + CountCardTitles(preGame.Root));
                Assert(preGame.CurrentScreen == PreGameScreen.Records
                    && IsSelected(FindButtonByText(preGame.Root, "Базовые 6"))
                    && !IsSelected(FindButtonByText(preGame.Root, "Продвинутые 6"))
                    && CountCardTitles(preGame.Root) == 5,
                    "на входе открыта вкладка «Базовые 6» с пятью карточками в ряду",
                    "screen=" + preGame.CurrentScreen + ", карточек=" + CountCardTitles(preGame.Root)
                    + ", базовые=" + IsSelected(FindButtonByText(preGame.Root, "Базовые 6"))
                    + ", продвинутые=" + IsSelected(FindButtonByText(preGame.Root, "Продвинутые 6")));

                // 2: «экран помещается в сетку» (S141; рамка T110y3a): целей одиннадцать (шапка с «Нет» 3,
                // вкладки полосы 3, карточки ряда 5; листания-кнопок больше нет), Fits истинно
                var recordTargets = CollectGestureTargets(preGame.GestureRoot!);
                var recordZones = ScreenZones.Build(recordTargets, shell.ActualWidth, shell.ActualHeight); // полоса — BuildStrip, прочие — Build (T110y3g)
                Say("шаг=сетка-записи целей=" + recordTargets.Count.ToString(inv)
                    + " Fits=" + ScreenFit.Fits(recordZones, shell.ActualHeight).ToString(inv)
                    + " зоны=" + string.Join(";", recordZones.Select((z, i) => i + ":" + z.Width.ToString("0", inv) + "x" + z.Height.ToString("0", inv))));
                Assert(recordTargets.Count == 11 && ScreenFit.Fits(recordZones, shell.ActualHeight),
                    "на записях одиннадцать целей (шапка с «Нет» 3, вкладки 3, карточки 5) и экран помещается в сетку (S155)",
                    "целей=" + recordTargets.Count.ToString(inv)
                    + ", Fits=" + ScreenFit.Fits(recordZones, shell.ActualHeight).ToString(inv));

                // 3: шапка записей «Записи: Локинг» (S142)
                Say("шаг=шапка text=" + preGame.HeaderText);
                Assert(preGame.HeaderText == "Записи: Локинг",
                    "шапка показывает «Записи: Локинг»", "text=" + preGame.HeaderText);

                // 4: вкладка «Продвинутые» открывается с шестью карточками: пять на первой странице
                // из двух (S144; рамка T110y3a: вкладка в полосе, смена класса ведёт первую страницу)
                FindButtonByText(preGame.Root, "Продвинутые 6")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                Say("шаг=продвинутые карточек=" + CountCardTitles(preGame.Root)
                    + " продвинутые=" + IsSelected(FindButtonByText(preGame.Root, "Продвинутые 6"))
                    + " страница=" + (preGame.RecordsPage + 1).ToString(inv) + " из "
                    + preGame.RecordsPageCount.ToString(inv));
                Assert(IsSelected(FindButtonByText(preGame.Root, "Продвинутые 6"))
                    && CountCardTitles(preGame.Root) == 5
                    && preGame.RecordsPage == 0 && preGame.RecordsPageCount == 2,
                    "вкладка «Продвинутые» открывается с пятью карточками первой страницы",
                    "карточек=" + CountCardTitles(preGame.Root)
                    + ", продвинутые=" + IsSelected(FindButtonByText(preGame.Root, "Продвинутые 6"))
                    + ", страница=" + (preGame.RecordsPage + 1).ToString(inv) + " из "
                    + preGame.RecordsPageCount.ToString(inv));

                // 5: карточка «Связка 1» продвинутой вкладки (S145, T109lc): три исполнения в порядке
                // CompareTakes, кнопки «‹»/«›» в ряду 2, на первом «‹» выключена, карточка показывает
                // первое (танцор 15, есть видео), строка состояния называет исполнение
                OpenCard(FindCardByTitle(preGame.Root, "Связка 1"));
                await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                shell.UpdateLayout();
                Say("шаг=карточка cardSeq=" + cardSeq + " исполнений=" + preGame.TakesCount.ToString(inv)
                    + " состояние=" + preGame.RecordStatusText);
                Assert(preGame.CurrentScreen == PreGameScreen.Record
                    && cardSeq == "gLO_sFM_cAll_d15_mLO1_ch16"
                    && preGame.TakesCount == 3
                    && preGame.TakePrevButton != null && preGame.TakeNextButton != null
                    && !preGame.TakePrevButton.IsEnabled && preGame.TakeNextButton.IsEnabled
                    && preGame.RecordStatusText.Contains("Танцор 15"),
                    "карточка «Связка 1» с тремя исполнениями, показан танцор 15, «‹» на первом выключена",
                    "screen=" + preGame.CurrentScreen + ", cardSeq=" + cardSeq
                    + ", исполнений=" + preGame.TakesCount.ToString(inv)
                    + ", ‹ вкл=" + (preGame.TakePrevButton?.IsEnabled.ToString(inv) ?? "нет")
                    + ", › вкл=" + (preGame.TakeNextButton?.IsEnabled.ToString(inv) ?? "нет")
                    + ", состояние=" + preGame.RecordStatusText);

                // 6: шаги «›» по исполнениям меняют запись карточки в порядке CompareTakes
                // (танцор 15, 13, 14), выбранное исполнение в строке состояния, на последнем «›» выключена
                preGame.TakeNextButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                var afterFirstStep = preGame.CurrentScreen == PreGameScreen.Record
                    && cardSeq == "gLO_sFM_cAll_d13_mLO1_ch02"
                    && preGame.RecordStatusText.Contains("Танцор 13");
                preGame.TakeNextButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                Say("шаг=исполнение-14 cardSeq=" + cardSeq + " состояние=" + preGame.RecordStatusText
                    + " ‹ вкл=" + (preGame.TakePrevButton?.IsEnabled.ToString(inv) ?? "нет")
                    + " › вкл=" + (preGame.TakeNextButton?.IsEnabled.ToString(inv) ?? "нет"));
                Assert(afterFirstStep
                    && cardSeq == "gLO_sFM_cAll_d14_mLO1_ch09"
                    && preGame.RecordStatusText.Contains("Танцор 14")
                    && preGame.TakePrevButton != null && preGame.TakePrevButton.IsEnabled
                    && preGame.TakeNextButton != null && !preGame.TakeNextButton.IsEnabled,
                    "шаги «›» идут по исполнениям связки, на последнем «›» выключена",
                    "после первого ›: cardSeq=gLO_sFM_cAll_d13_mLO1_ch02 (" + afterFirstStep.ToString(inv) + ")"
                    + ", теперь cardSeq=" + cardSeq
                    + ", состояние=" + preGame.RecordStatusText);

                // 6b: экран «Ракурс» и отдельный экран «Ракурсы эталона» (S130, S134, S146, T109zc2):
                // «Ракурсы ›» пятой колонки ряда 2 открывает экран числа видов, выбор «Один
                // ракурс»/«Два ракурса» сохраняется в файл настройки сразу (в регрессиях файл
                // демонстрационный data/preview/appearance-demo.json, рабочий appearance.json
                // не пишется); «Второй ›» ведёт в ряд второго ракурса, выбор положения второго вида
                // экран не закрывает, «Основной ›» возвращает основной ряд, «нет» головой из ряда
                // второго ракурса ведёт в основной, из основного — на карточку записи (S146)
                FindButtonByText(preGame.Root, "Ракурс ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                Say("шаг=ракурс-ряд screen=" + preGame.CurrentScreen
                    + " положений=" + preGame.CameraButtonCount.ToString(inv)
                    + " состояние=" + preGame.RecordStatusText);
                Assert(preGame.CurrentScreen == PreGameScreen.Camera
                    && preGame.CameraButtonCount == 9
                    && preGame.HeaderText == "Ракурс",
                    "на «Ракурсе» основной ряд: девять положений доступно",
                    "screen=" + preGame.CurrentScreen + ", положений=" + preGame.CameraButtonCount.ToString(inv)
                    + ", заголовок=" + preGame.HeaderText);
                // страницы по пять (S146, T110y2): страница 1 — положения 1-5, «Ракурсы ›» на второй
                Assert(preGame.BandCount == 5 && FindButtonByText(preGame.Root, "Ракурсы ›") == null,
                    "страница 1 «Ракурса» — пять положений без «Ракурсы ›»",
                    "кнопок=" + preGame.BandCount.ToString(inv));
                preGame.TurnPage(1); // листание у края зовёт тот же TurnPage (S149, T110y2)
                shell.UpdateLayout();
                var viewsOpenButton = FindButtonByText(preGame.Root, "Ракурсы ›");
                Assert(preGame.BandCount == 5 && viewsOpenButton != null,
                    "страница 2 «Ракурса» — четыре положения и «Ракурсы ›»",
                    "кнопок=" + preGame.BandCount.ToString(inv)
                    + ", ракурсы=" + (viewsOpenButton != null));

                viewsOpenButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                if (viewCount != 1)
                {
                    // прежний запуск (например, ui с --views 2) мог оставить в демо-файле два ракурса:
                    // «Один ракурс» возвращает известное исходное состояние
                    FindButtonByText(preGame.Root, "Один ракурс")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    await Task.Delay(200);
                    shell.UpdateLayout();
                }

                // выбор перестраивает экран (подсветка числа видов), кнопки ищутся заново
                var viewsOneButton = FindButtonByText(preGame.Root, "Один ракурс");
                var viewsTwoButton = FindButtonByText(preGame.Root, "Два ракурса");
                Say("шаг=ракурсы-эталона screen=" + preGame.CurrentScreen
                    + " заголовок=" + preGame.HeaderText
                    + " один=" + (viewsOneButton != null) + "/" + IsSelected(viewsOneButton)
                    + " два=" + (viewsTwoButton != null) + "/" + IsSelected(viewsTwoButton));
                Assert(preGame.CurrentScreen == PreGameScreen.Views
                    && preGame.HeaderText == "Ракурсы эталона"
                    && viewsOneButton != null && viewsTwoButton != null
                    && IsSelected(viewsOneButton) && !IsSelected(viewsTwoButton)
                    && FindButtonByText(preGame.Root, "Второй ›") == null,
                    "«Ракурсы ›» открывает экран «Ракурсы эталона»: один ракурс выбран, «Второй ›» скрыта",
                    "screen=" + preGame.CurrentScreen + ", заголовок=" + preGame.HeaderText
                    + ", один=" + (viewsOneButton != null) + "/" + IsSelected(viewsOneButton)
                    + ", два=" + (viewsTwoButton != null) + "/" + IsSelected(viewsTwoButton));

                FindButtonByText(preGame.Root, "Два ракурса")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                var savedViews = AppearanceStore.Load(appearancePath);
                viewsOneButton = FindButtonByText(preGame.Root, "Один ракурс"); // экран перестроен
                viewsTwoButton = FindButtonByText(preGame.Root, "Два ракурса");
                var secondOpenButton = FindButtonByText(preGame.Root, "Второй ›");
                Say("шаг=два-ракурса viewCount=" + viewCount.ToString(inv)
                    + " файл=" + savedViews.ViewCount.ToString(inv) + "/" + savedViews.SecondCamera
                    + " второй=" + (secondOpenButton != null));
                Assert(preGame.CurrentScreen == PreGameScreen.Views
                    && viewCount == 2 && savedViews.ViewCount == 2
                    && savedViews.SecondCamera == secondViewCamera
                    && secondOpenButton != null
                    && IsSelected(viewsTwoButton) && !IsSelected(viewsOneButton),
                    "«Два ракурса» включает два вида, настройка сразу в файле, экран остаётся, видна «Второй ›»",
                    "screen=" + preGame.CurrentScreen + ", viewCount=" + viewCount.ToString(inv)
                    + ", файл=" + savedViews.ViewCount.ToString(inv) + "/" + savedViews.SecondCamera
                    + ", второй=" + secondViewCamera + ", кнопка=" + (secondOpenButton != null));

                secondOpenButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Camera
                    && preGame.CameraButtonCount == 9
                    && preGame.BandCount == 5
                    && FindButtonByText(preGame.Root, "Основной ›") == null,
                    "«Второй ›» открывает ряд второго ракурса: девять положений, страница 1 без угловой",
                    "screen=" + preGame.CurrentScreen + ", положений=" + preGame.CameraButtonCount.ToString(inv)
                    + ", кнопок=" + preGame.BandCount.ToString(inv));
                preGame.TurnPage(1); // «Основной ›» и положение 7 стоят на странице 2 (S146, T110y2)
                shell.UpdateLayout();
                Assert(FindButtonByText(preGame.Root, "Основной ›") != null,
                    "страница 2 ряда второго ракурса несёт «Основной ›»",
                    "кнопок=" + preGame.BandCount.ToString(inv));

                FindButtonByText(preGame.Root, "7 Слева")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                savedViews = AppearanceStore.Load(appearancePath);
                Assert(preGame.CurrentScreen == PreGameScreen.Camera
                    && secondViewCamera == "c07" && savedViews.SecondCamera == "c07" && savedViews.ViewCount == 2,
                    "положение второго вида сохранено в файл настройки сразу, экран не закрыт",
                    "screen=" + preGame.CurrentScreen + ", второй=" + secondViewCamera
                    + ", файл=" + savedViews.ViewCount.ToString(inv) + "/" + savedViews.SecondCamera);

                FindButtonByText(preGame.Root, "Основной ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                preGame.TurnPage(1); // «Ракурсы ›» основного ряда стоит на странице 2 (S146, T110y2)
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Camera
                    && viewCount == 2 && FindButtonByText(preGame.Root, "Ракурсы ›") != null
                    && preGame.CameraButtonCount == 9,
                    "«Основной ›» возвращает основной ряд, «Ракурсы ›» на странице 2",
                    "screen=" + preGame.CurrentScreen + ", viewCount=" + viewCount.ToString(inv)
                    + ", положений=" + preGame.CameraButtonCount.ToString(inv));

                // «нет» головой из ряда второго ракурса ведёт в основной ряд (S146, T109zc2):
                // снова «Ракурсы ›» → «Второй ›», покачивание возвращает основной ряд, экран открыт
                FindButtonByText(preGame.Root, "Ракурсы ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                FindButtonByText(preGame.Root, "Второй ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                OnGestureShake();
                shell.UpdateLayout();
                preGame.TurnPage(1); // покачивание вернуло основной ряд на страницу 1 (вход заново)
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Camera
                    && FindButtonByText(preGame.Root, "Ракурсы ›") != null
                    && FindButtonByText(preGame.Root, "Основной ›") == null,
                    "покачивание из ряда второго ракурса ведёт в основной ряд, экран не закрыт",
                    "screen=" + preGame.CurrentScreen
                    + ", ракурсы=" + (FindButtonByText(preGame.Root, "Ракурсы ›") != null)
                    + ", основной=" + (FindButtonByText(preGame.Root, "Основной ›") != null));

                FindButtonByText(preGame.Root, "Ракурсы ›")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                FindButtonByText(preGame.Root, "Один ракурс")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                savedViews = AppearanceStore.Load(appearancePath);
                Assert(viewCount == 1 && savedViews.ViewCount == 1
                    && preGame.CurrentScreen == PreGameScreen.Views,
                    "«Один ракурс» возвращает один ракурс, настройка сразу в файле, экран остаётся",
                    "viewCount=" + viewCount.ToString(inv) + ", файл=" + savedViews.ViewCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen);

                OnGestureShake();
                shell.UpdateLayout();
                // вход заново открывает «Ракурс» на странице 1 основного ряда (правка T110y2f):
                // пять положений, «Ракурсы ›» стоит на странице 2, «1 Спереди» — на странице 1
                Assert(preGame.CurrentScreen == PreGameScreen.Camera
                    && preGame.BandCount == 5
                    && FindButtonByText(preGame.Root, "Ракурсы ›") == null
                    && FindButtonByText(preGame.Root, "1 Спереди") != null,
                    "покачивание с «Ракурсов эталона» ведёт в основной ряд «Ракурса», страница 1",
                    "screen=" + preGame.CurrentScreen);

                FindButtonByText(preGame.Root, "1 Спереди")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                Assert(preGame.CurrentScreen == PreGameScreen.Record,
                    "выбор положения закрыл экран «Ракурс» на карточку записи (S146)",
                    "screen=" + preGame.CurrentScreen);

                // 7: «Старт» запускает выбранное исполнение — запись танцора 14 на ступени Play.
                // T109o2 (S106): если в истории профиля запуска этой записи нет, «Старт» сначала
                // открывает предложение показа — «Сразу танцевать» продолжает сценарий той же попыткой
                FindButtonByText(preGame.Root, "Старт")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                if (preGame.CurrentScreen == PreGameScreen.PreviewOffer)
                {
                    Assert(preGame.PreviewOfferRoot != null
                            && FindButtonByText(preGame.Root, "Посмотреть") != null
                            && FindButtonByText(preGame.Root, "Сразу танцевать") != null,
                        "первый «Старт» карточки открыл предложение показа (S106)",
                        "экран=" + preGame.CurrentScreen);
                    FindButtonByText(preGame.Root, "Сразу танцевать")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Say("шаг=предложение-показа: «Сразу танцевать»");
                }

                Say("шаг=старт stage=" + stage + " seq=" + opts.Seq + " cardSeq=" + cardSeq + " track=" + Tr());
                Assert(stage == Stage.Play && opts.Seq == "gLO_sFM_cAll_d14_mLO1_ch09"
                    && cardSeq == "gLO_sFM_cAll_d14_mLO1_ch09" && track != null,
                    "«Старт» запускает выбранное исполнение",
                    "stage=" + stage + ", seq=" + opts.Seq + ", cardSeq=" + cardSeq + ", track=" + Tr());

                // 8: запись без видео — призрак на всю ширину, панель видео скрыта, кнопка и подпись
                // ракурса видны, кольцо из девяти положений (T108b, specs/player/trial-catalog.md,
                // раздел 13); выбор положения 1 поворачивает сцену и не трогает носитель
                shell.UpdateLayout();
                var sourceBefore8 = media.Source;
                var musicFileBefore8 = currentMusicFile;
                Say("шаг=без-видео videoPanel=" + videoPanel.Visibility + " ghost="
                    + Grid.GetColumn(ghostPanel) + "+" + Grid.GetColumnSpan(ghostPanel)
                    + " кнопка-ракурса=" + game.CameraButtonElement.Visibility
                    + " текст-ракурса=" + game.CameraTextElement.Visibility
                    + " кольцо=" + ringButtons.Count
                    + " подпись=" + ((TextBlock)game.CameraTextElement).Text);
                Assert(Grid.GetColumn(ghostPanel) == 0 && Grid.GetColumnSpan(ghostPanel) == 2
                    && ghostPanel.Visibility == Visibility.Visible
                    && videoPanel.Visibility == Visibility.Collapsed
                    && game.CameraButtonElement.Visibility == Visibility.Visible
                    && game.CameraTextElement.Visibility == Visibility.Visible
                    && ((TextBlock)game.CameraTextElement).Text == "Ракурс 1"
                    && ringButtons.Count == 9,
                    "у записи без видео призрак занимает обе колонки, видео скрыто, кнопка и подпись ракурса видны («Ракурс 1», умолчание «актёр лицом в камеру»), кольцо из девяти положений",
                    "ghost=" + Grid.GetColumn(ghostPanel) + "+" + Grid.GetColumnSpan(ghostPanel)
                    + ", videoPanel=" + videoPanel.Visibility
                    + ", кнопка=" + game.CameraButtonElement.Visibility
                    + ", текст=" + ((TextBlock)game.CameraTextElement).Text
                    + ", кольцо=" + ringButtons.Count);

                // стрелка танцора в центре кольца и ориентация кольца (T108e, specs/player/
                // trial-labels.md): стрелка — не кнопка, подсказка — строка из словаря меток;
                // кольцо — вид сверху: камера 3 правее центра (правый бок), 7 левее (левый бок),
                // 1 выше центра (лицо), 5 ниже (спина)
                var ringArrow = RingArrowElement;
                Assert(ringArrow is System.Windows.Shapes.Path && ringArrow is not Button,
                    "в кольце есть стрелка танцора, и она не кнопка", "тип=" + ringArrow.GetType().Name);
                Assert(ringArrow.ToolTip as string == RingArrowToolTip,
                    "подсказка стрелки равна строке из словаря меток", "подсказка=" + (ringArrow.ToolTip as string ?? "нет"));
                // угол 0 — буквальное число: CameraRing.DancerGazeDeg = 270, геометрия нарисована
                // остриём вверх (на 270), поворот добавляет разницу DancerGazeDeg - 270 = 0
                var arrowRotation = ringArrow.RenderTransform as RotateTransform;
                Assert(arrowRotation is not null && Math.Abs(arrowRotation.Angle - 0.0) < 1e-9,
                    "стрелка направлена по константе взгляда танцора (0 градусов: остриё вверх)",
                    "трансформация=" + ringArrow.RenderTransform.GetType().Name
                    + ", угол=" + arrowRotation?.Angle.ToString("0.0", inv));
                Button RingButton(string tag) => ringButtons.First(b => (string)b.Tag == tag);
                double CenterXOf(Button button) => Canvas.GetLeft(button) + button.Width / 2;
                double CenterYOf(Button button) => Canvas.GetTop(button) + button.Height / 2;
                Assert(CenterXOf(RingButton("c03")) > CameraRing.CenterX + 1e-9,
                    "камера 3 правее центра кольца (правый бок)",
                    "центрX=" + CenterXOf(RingButton("c03")).ToString("0.0", inv) + ", центр=" + CameraRing.CenterX.ToString("0.0", inv));
                Assert(CenterXOf(RingButton("c07")) < CameraRing.CenterX - 1e-9,
                    "камера 7 левее центра кольца (левый бок)",
                    "центрX=" + CenterXOf(RingButton("c07")).ToString("0.0", inv) + ", центр=" + CameraRing.CenterX.ToString("0.0", inv));
                Assert(CenterYOf(RingButton("c01")) < CameraRing.CenterY - 1e-9,
                    "камера 1 выше центра кольца (лицо)",
                    "центрY=" + CenterYOf(RingButton("c01")).ToString("0.0", inv) + ", центр=" + CameraRing.CenterY.ToString("0.0", inv));
                Assert(CenterYOf(RingButton("c05")) > CameraRing.CenterY + 1e-9,
                    "камера 5 ниже центра кольца (спина)",
                    "центрY=" + CenterYOf(RingButton("c05")).ToString("0.0", inv) + ", центр=" + CameraRing.CenterY.ToString("0.0", inv));
                SwitchAngle("c01");
                shell.UpdateLayout();
                Say("шаг=без-видео-ракурс1 yaw=" + ghost.CameraYawRad.ToString("0.000", inv)
                    + " подпись=" + ((TextBlock)game.CameraTextElement).Text
                    + " source=" + (media.Source == sourceBefore8).ToString(inv)
                    + " музыка=" + (currentMusicFile == musicFileBefore8).ToString(inv)
                    + " videoPanel=" + videoPanel.Visibility);
                Assert(ghost.CameraYawRad == YawRad("c01")
                    && ((TextBlock)game.CameraTextElement).Text == "Ракурс 1"
                    && videoPanel.Visibility == Visibility.Collapsed
                    && media.Source == sourceBefore8
                    && currentMusicFile == musicFileBefore8,
                    "выбор положения 1 поворачивает сцену, подпись «Ракурс 1», видео по-прежнему скрыто, источник и путь музыки не изменились",
                    "yaw=" + ghost.CameraYawRad.ToString("0.000", inv) + " против " + YawRad("c01").ToString("0.000", inv)
                    + ", текст=" + ((TextBlock)game.CameraTextElement).Text
                    + ", videoPanel=" + videoPanel.Visibility
                    + ", source=" + (media.Source == sourceBefore8).ToString(inv)
                    + ", музыка=" + (currentMusicFile == musicFileBefore8).ToString(inv));

                // 9: запись с видео (танцор 15) через листание исполнений (S145, T109lg): карточка
                // двумя рядами кнопок, строка состояния называет запись и сложность, «Ракурс ›»
                // на месте; прежний смысл проверки: запись с видео открывается, файл нужной камеры
                // подставляется, панель видео и ракурсы на игровом экране видны
                BackToLibrary(); // «К трекам» открывает главное меню (S140)
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "«К трекам» открыло главное меню",
                    "screen=" + preGame.CurrentScreen);
                OpenStyleFromMenu("Локинг");
                OpenCard(FindCardByTitle(preGame.Root, "Связка 1")); // запомненное исполнение — танцор 14
                await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                shell.UpdateLayout();
                preGame.TakePrevButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // танцор 14 → 13
                await Task.Delay(200);
                preGame.TakePrevButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // танцор 13 → 15
                await Task.Delay(200);
                shell.UpdateLayout();
                var cardWithVideo = preGame.CurrentScreen == PreGameScreen.Record
                    && cardSeq == "gLO_sFM_cAll_d15_mLO1_ch16"
                    && preGame.RecordStatusText.Contains("Связка 1")
                    && preGame.RecordStatusText.Contains("Сложность")
                    && preGame.RecordStatusText.Contains("Танцор 15")
                    && FindButtonByText(preGame.Root, "1×") != null
                    && FindButtonByText(preGame.Root, "Ракурс ›") != null
                    && FindButtonByText(preGame.Root, "Старт") != null;
                Say("шаг=с-видео-карточка cardSeq=" + cardSeq + " состояние=" + preGame.RecordStatusText
                    + " карточка=" + cardWithVideo.ToString(inv));
                FindButtonByText(preGame.Root, "Старт")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var offerShown9 = DismissPreviewOffer(); // первый «Старт» записи без строк истории открывает предложение показа (S106, T109o2)
                var opened15 = await WaitFor(() => mediaOk && videoOk, TimeSpan.FromSeconds(6));
                shell.UpdateLayout();
                Say("шаг=с-видео предложение=" + offerShown9.ToString(inv)
                    + " opened=" + opened15 + " mediaOk=" + mediaOk + " videoOk=" + videoOk
                    + " cardSeq=" + cardSeq + " videoPanel=" + videoPanel.Visibility + "@" + Grid.GetColumn(videoPanel)
                    + " ghost=" + Grid.GetColumn(ghostPanel) + " кнопка=" + game.CameraButtonElement.Visibility);
                Assert(cardWithVideo && opened15 && cardSeq == "gLO_sFM_cAll_d15_mLO1_ch16" && stage == Stage.Play
                    && Grid.GetColumn(videoPanel) == 0 && videoPanel.Visibility == Visibility.Visible
                    && Grid.GetColumn(ghostPanel) == 1 && ghostPanel.Visibility == Visibility.Visible
                    && game.CameraButtonElement.Visibility == Visibility.Visible
                    && game.CameraTextElement.Visibility == Visibility.Visible,
                    "запись с видео с карточки по S145 (два ряда кнопок, строка состояния называет запись и сложность, «Ракурс ›» на месте): файл нужной камеры подставлен, панель видео и ракурсы видны",
                    "карточка=" + cardWithVideo.ToString(inv) + ", opened=" + opened15 + ", cardSeq=" + cardSeq
                    + ", videoPanel=" + videoPanel.Visibility + "@" + Grid.GetColumn(videoPanel)
                    + ", ghost=" + Grid.GetColumn(ghostPanel) + ", кнопка=" + game.CameraButtonElement.Visibility
                    + ", текст=" + game.CameraTextElement.Visibility);

                // 10: карточка «Связка 1» показывает длительность и звёзды первой записи (танцор 15)
                // по строке таблицы показателей
                BackToLibrary();
                shell.UpdateLayout();
                OpenStyleFromMenu("Локинг"); // вход в стиль открывает вкладку, где есть записи (S144)
                FindButtonByText(preGame.Root, "Продвинутые 6")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                var cardTitle10 = FindTextBlockByText(preGame.Root, "Связка 1");
                var cardColumn10 = cardTitle10?.Parent as StackPanel;
                var cardDuration10 = cardColumn10 != null && cardColumn10.Children.Count > 2
                    ? ((TextBlock)cardColumn10.Children[1]).Text : null;
                var cardStarsBlock10 = cardColumn10 != null && cardColumn10.Children.Count > 2
                    ? cardColumn10.Children[2] as TextBlock : null;
                var statsDuration15 = DurationSecFromStatsTable("gLO_sFM_cAll_d15_mLO1_ch16");
                var statsStars15 = StarsFromStatsTable("gLO_sFM_cAll_d15_mLO1_ch16");
                // звёзды собраны Inlines (Run): свойство Text у такого TextBlock пустое, число
                // заполненных звёзд — по Run с «★» (T96)
                static int StarCount(TextBlock? block)
                {
                    if (block == null)
                    {
                        return -1;
                    }

                    var filled = 0;
                    foreach (var inline in block.Inlines)
                    {
                        if (inline is Run run && run.Text == "★")
                        {
                            filled++;
                        }
                    }

                    return filled;
                }

                var cardStars10 = StarCount(cardStarsBlock10);
                Say("шаг=карточка-показатели длительность=" + (cardDuration10 ?? "нет")
                    + " звёзды=" + cardStars10.ToString(inv)
                    + " таблица: длительность=" + statsDuration15 + ", звёзды=" + statsStars15);
                Assert(cardDuration10 != null && cardStars10 >= 0
                    && cardDuration10 == DurationFromStatsTable("gLO_sFM_cAll_d15_mLO1_ch16")
                    && statsStars15 != "—" && cardStars10.ToString(inv) == statsStars15,
                    "карточка связки показывает длительность и звёзды первой записи из таблицы",
                    "карточка=" + (cardDuration10 ?? "нет") + "/" + cardStars10.ToString(inv)
                    + ", таблица=" + statsDuration15 + "/" + statsStars15);

                // 11: голос: «связка N» открывает карточку связки открытой вкладки, «базовые» и
                // «продвинутые» переключают вкладку (фикстуры из manifest.json по фразе)
                var linkFixture = VoiceFixturePath("связка три");
                var basicFixture = VoiceFixturePath("базовые");
                var advancedFixture = VoiceFixturePath("продвинутые");
                var cardOpened11 = false;
                var switchedBasic11 = false;
                var switchedAdvanced11 = false;
                if (voice.ModelPresent && linkFixture != null && File.Exists(linkFixture))
                {
                    var pcm = ReadWavPcm16(linkFixture);
                    voice.FeedFixture(pcm, pcm.Length); // команда придёт в поток окна через очередь диспетчера
                    cardOpened11 = await WaitFor(() =>
                        preGame.CurrentScreen == PreGameScreen.Record && EntryTypeNo(cardSeq) == "3",
                        TimeSpan.FromSeconds(3));
                }

                BackToLibrary();
                OpenStyleFromMenu("Локинг"); // голос «базовые»/«продвинутые» слушает на записях стиля
                if (voice.ModelPresent && basicFixture != null && File.Exists(basicFixture))
                {
                    var pcm = ReadWavPcm16(basicFixture);
                    voice.FeedFixture(pcm, pcm.Length);
                    switchedBasic11 = await WaitFor(() => IsSelected(FindButtonByText(preGame.Root, "Базовые 6")),
                        TimeSpan.FromSeconds(3));
                }

                if (voice.ModelPresent && advancedFixture != null && File.Exists(advancedFixture))
                {
                    var pcm = ReadWavPcm16(advancedFixture);
                    voice.FeedFixture(pcm, pcm.Length);
                    switchedAdvanced11 = await WaitFor(() => IsSelected(FindButtonByText(preGame.Root, "Продвинутые 6")),
                        TimeSpan.FromSeconds(3));
                }

                Say("шаг=голос cardOpened=" + cardOpened11 + " cardSeq=" + cardSeq
                    + " базовые=" + switchedBasic11 + " продвинутые=" + switchedAdvanced11
                    + " model=" + voice.ModelPresent);
                Assert(cardOpened11 && switchedBasic11 && switchedAdvanced11,
                    "голос: «связка три» открывает карточку, «базовые»/«продвинутые» переключают вкладку",
                    "cardOpened=" + cardOpened11 + ", cardSeq=" + cardSeq
                    + ", базовые=" + switchedBasic11 + ", продвинутые=" + switchedAdvanced11);

                // 12: вкладка «Полные» (T98, раздел 12; S144): карточки танцев с названиями, пять
                // на первой странице из двух; рамка T110y3a — вкладка в полосе, ряд карточек
                // в поле содержания, страницы по пять
                FindButtonByText(preGame.Root, "Полные 9")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                var fullCards = preGame.CardTitles;
                Say("шаг=полные карточек=" + fullCards.Count + ": " + string.Join(", ", fullCards)
                    + " страница=" + (preGame.RecordsPage + 1).ToString(inv) + " из " + preGame.RecordsPageCount.ToString(inv)
                    + " полные=" + IsSelected(FindButtonStartingWith(preGame.Root, "Полные ")).ToString(inv));
                Assert(preGame.CurrentScreen == PreGameScreen.Records
                    && IsSelected(FindButtonStartingWith(preGame.Root, "Полные "))
                    && fullCards.Count == 5
                    && fullCards.All(t => t.Length > 0 && t != "-" && t != "—")
                    && preGame.RecordsPage == 0 && preGame.RecordsPageCount == 2,
                    "вкладка «Полные»: пять карточек танцев первой страницы из двух",
                    "карточек=" + fullCards.Count + ", страница=" + (preGame.RecordsPage + 1).ToString(inv)
                        + " из " + preGame.RecordsPageCount.ToString(inv)
                    + ", полные=" + IsSelected(FindButtonStartingWith(preGame.Root, "Полные ")).ToString(inv));

                // 13: листание у края (T98, раздел 12; S144; рамка T110y3a — кнопок «›»/«‹» нет):
                // TurnPage +1 — вторая страница с четырьмя карточками, TurnPage −1 — первая с пятью;
                // за границей листание ничего не делает, как жест у края (S149)
                preGame.TurnPage(1);
                await Task.Delay(200);
                shell.UpdateLayout();
                var lastCards13 = preGame.CardTitles.Count;
                var lastPage13 = preGame.RecordsPage;
                var forwardBlocked13 = !preGame.CanTurnForward && preGame.CanTurnBackward;
                Say("шаг=страница-2 карточек=" + lastCards13 + " страница=" + (lastPage13 + 1).ToString(inv)
                    + " из " + preGame.RecordsPageCount.ToString(inv)
                    + " ›-дальше-нет=" + forwardBlocked13.ToString(inv));
                preGame.TurnPage(1); // за последней страницей — ничего
                await Task.Delay(100);
                shell.UpdateLayout();
                var stayedOnLast13 = preGame.RecordsPage == lastPage13;
                preGame.TurnPage(-1);
                await Task.Delay(200);
                shell.UpdateLayout();
                var firstBack13 = preGame.CardTitles.Count == 5 && preGame.RecordsPage == 0
                    && preGame.CanTurnForward && !preGame.CanTurnBackward;
                Say("шаг=страница-1 карточек=" + preGame.CardTitles.Count + " страница=" + (preGame.RecordsPage + 1).ToString(inv)
                    + " остался-на-последней=" + stayedOnLast13.ToString(inv)
                    + " ›-есть=" + preGame.CanTurnForward.ToString(inv)
                    + " ‹-нет=" + (!preGame.CanTurnBackward).ToString(inv));
                Assert(lastCards13 == 4 && lastPage13 == 1 && forwardBlocked13 && stayedOnLast13 && firstBack13,
                    "листание у края: страницы меняют набор карточек, за границей страница не меняется",
                    "страница-2: карточек=" + lastCards13 + ", страница=" + (lastPage13 + 1).ToString(inv)
                    + ", ›-дальше-нет=" + forwardBlocked13.ToString(inv)
                    + ", за-границей=" + stayedOnLast13.ToString(inv)
                    + ", страница-1: карточек=" + preGame.CardTitles.Count + ", страница=" + (preGame.RecordsPage + 1).ToString(inv)
                    + ", ‹-назад-нет=" + (!preGame.CanTurnBackward).ToString(inv));

                // 14: музыка из токена music= (T98, раздел 12, S10): карточка танца без ряда исполнений
                // (поправка первого контура T98a), «Старт» грузит запись с музыкой 052.wav и без видео
                BackToLibrary();
                shell.UpdateLayout();
                OpenStyleFromMenu("Брейк");
                FindButtonStartingWith(preGame.Root, "Полные ")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(200);
                shell.UpdateLayout();
                var breakCards14 = preGame.CardTitles;
                var breakTitle14 = breakCards14.Count > 0 ? breakCards14[0] : null;
                OpenCard(breakTitle14 == null ? null : FindCardByTitle(preGame.Root, breakTitle14));
                var recordOpened14 = await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                shell.UpdateLayout();
                var takesHidden14 = preGame.TakesCount <= 1 && preGame.TakePrevButton == null && preGame.TakeNextButton == null;
                var breakCardSeq14 = cardSeq;
                FindButtonByText(preGame.Root, "Старт")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var offerShown14 = DismissPreviewOffer(); // первый «Старт» танца без строк истории открывает предложение показа (S106, T109o2)
                var loaded14 = await WaitFor(() => track != null && currentMusicFile != null, TimeSpan.FromSeconds(6));
                shell.UpdateLayout();
                var expectedMusic14 = RepoPath("data/finedance/extracted/finedance/music_wav/052.wav");
                Say("шаг=музыка-токен предложение=" + offerShown14.ToString(inv)
                    + " карточка=" + breakTitle14 + " cardSeq=" + breakCardSeq14
                    + " исполнений=" + preGame.TakesCount.ToString(inv) + " loaded=" + loaded14
                    + " музыка=" + currentMusicFile + " videoOk=" + videoOk + " stage=" + stage);
                Assert(recordOpened14 && takesHidden14 && breakCardSeq14 == "fd052"
                    && loaded14 && stage == Stage.Play && cardSeq == "fd052"
                    && currentMusicFile == expectedMusic14 && !videoOk,
                    "музыка полного танца берётся из токена music=, кнопок исполнений у танца нет",
                    "карточка=" + breakTitle14 + ", cardSeq=" + breakCardSeq14
                    + ", исполнений=" + preGame.TakesCount.ToString(inv) + ", loaded=" + loaded14
                    + ", музыка=" + currentMusicFile + ", ожидание=" + expectedMusic14
                    + ", videoOk=" + videoOk + ", stage=" + stage);

                // 16: заголовок игрового экрана полного танца (T98c, раздел 12): после «Старта» проверки
                // 14 (третья проверка ступени 2, T98) в шапке «Брейк · AlphaTeam» — стиль и песня, а не
                // имя записи fd052 (specs/player/trial-labels.md, раздел 3); проверка идёт сразу за 14,
                // пока игра показывает fd052
                shell.UpdateLayout();
                var trackTitle16 = (game.TrackTextElement as TextBlock)?.Text;
                Say("шаг=заголовок-полного title=" + trackTitle16 + " cardSeq=" + cardSeq + " stage=" + stage);
                Assert(stage == Stage.Play && cardSeq == "fd052" && trackTitle16 == "Брейк · AlphaTeam",
                    "заголовок игрового экрана полного танца «Брейк · AlphaTeam»",
                    "title=" + trackTitle16 + ", cardSeq=" + cardSeq + ", stage=" + stage);

                // 15: полный танец открывается на карточке записи не дольше двух секунд (T98, раздел 12, S10):
                // первый танец «Китайского классического» (fd021), эталон до клика ещё не читался
                BackToLibrary();
                shell.UpdateLayout();
                OpenStyleFromMenu("Китайский классический");
                await Task.Delay(200);
                shell.UpdateLayout();
                var ccTitle15 = preGame.CardTitles.Count > 0 ? preGame.CardTitles[0] : null;
                var ccCard15 = ccTitle15 == null ? null : FindCardByTitle(preGame.Root, ccTitle15);
                var openedAt15 = DateTime.UtcNow;
                OpenCard(ccCard15);
                var opened15full = await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                var openSec15 = (DateTime.UtcNow - openedAt15).TotalSeconds;
                shell.UpdateLayout();
                Say("шаг=открытие-полного карточка=" + ccTitle15 + " cardSeq=" + cardSeq
                    + " opened=" + opened15full + " секунд=" + openSec15.ToString("0.00", inv));
                Assert(opened15full && ccCard15 != null && cardSeq == "fd021" && openSec15 <= 2.0,
                    "полный танец открывается на карточке записи не дольше двух секунд",
                    "карточка=" + ccTitle15 + ", cardSeq=" + cardSeq
                    + ", opened=" + opened15full + ", секунд=" + openSec15.ToString("0.00", inv));

                // 17: танец Motorica с подобранной музыкой (T101d, specs/studio/music-pick.md, раздел 5):
                // первый по порядку каталога танец с music=data/motorica/music_pick/: вкладка «Полные»,
                // его стиль, листание «›» до его карточки (если страниц несколько), клик по карточке
                // и «Старт»: музыка открывает файл токена, файл есть, заголовок игрового экрана
                // «<стиль> · <название трека>», видео нет; танцев с подбором в каталоге нет —
                // проверка пропускается с записью в журнал
                var pick17 = catalog.FirstOrDefault(e => e.Music.StartsWith("data/motorica/music_pick/", StringComparison.Ordinal));
                if (pick17 == null)
                {
                    Say("шаг=подобранная-музыка: танцев с music=data/motorica/music_pick/ в каталоге нет — проверка пропущена");
                }
                else
                {
                    var pickTitle17 = pick17.Title.Length > 0 ? pick17.Title : "Танец " + pick17.TypeNo;
                    var expectedMusic17 = RepoPath(pick17.Music);
                    BackToLibrary();
                    shell.UpdateLayout();
                    OpenStyleFromMenu(pick17.GenreName); // вход в стиль сам откроет вкладку, где есть записи
                    await Task.Delay(200);
                    shell.UpdateLayout();
                    var pickCard17 = FindCardByTitle(preGame.Root, pickTitle17);
                    var turned17 = 0;
                    while (pickCard17 == null && preGame.RecordsPage < preGame.RecordsPageCount - 1)
                    {
                        preGame.TurnPage(1); // листание у края (S149, T110y3a)
                        await Task.Delay(200);
                        shell.UpdateLayout();
                        turned17++;
                        pickCard17 = FindCardByTitle(preGame.Root, pickTitle17);
                    }

                    Say("шаг=подобранная-музыка запись=" + pick17.Seq + " стиль=" + pick17.GenreName
                        + " карточка=" + pickTitle17 + " страница=" + (preGame.RecordsPage + 1).ToString(inv)
                        + " из " + preGame.RecordsPageCount.ToString(inv)
                        + " листаний=" + turned17.ToString(inv) + " карточка-найдена=" + (pickCard17 != null));
                    OpenCard(pickCard17);
                    var opened17 = await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                    shell.UpdateLayout();
                    var pickCardSeq17 = cardSeq;
                    FindButtonByText(preGame.Root, "Старт")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    var offerShown17 = DismissPreviewOffer(); // первый «Старт» танца без строк истории открывает предложение показа (S106, T109o2)
                    var loaded17 = await WaitFor(() => track != null && currentMusicFile != null, TimeSpan.FromSeconds(6));
                    shell.UpdateLayout();
                    var trackTitle17 = (game.TrackTextElement as TextBlock)?.Text;
                    Say("шаг=подобранная-музыка-старт предложение=" + offerShown17.ToString(inv)
                        + " cardSeq=" + cardSeq + " opened=" + opened17
                        + " loaded=" + loaded17 + " музыка=" + currentMusicFile + " ожидание=" + expectedMusic17
                        + " файл-есть=" + (currentMusicFile != null && File.Exists(currentMusicFile))
                        + " заголовок=" + trackTitle17 + " videoOk=" + videoOk + " stage=" + stage);
                    Assert(opened17 && pickCardSeq17 == pick17.Seq && cardSeq == pick17.Seq
                        && loaded17 && stage == Stage.Play
                        && currentMusicFile != null && currentMusicFile == expectedMusic17
                        && File.Exists(currentMusicFile) && !videoOk
                        && trackTitle17 == pick17.GenreName + " · " + pickTitle17,
                        "танец Motorica с подобранной музыкой открывает файл токена, заголовок «стиль · трек»",
                        "запись=" + pick17.Seq + ", стиль=" + pick17.GenreName + ", карточка=" + pickTitle17
                        + ", страница=" + (preGame.RecordsPage + 1).ToString(inv) + " из "
                        + preGame.RecordsPageCount.ToString(inv)
                        + ", листаний=" + turned17.ToString(inv)
                        + ", opened=" + opened17 + ", cardSeq=" + cardSeq + ", loaded=" + loaded17
                        + ", stage=" + stage + ", музыка=" + currentMusicFile + ", ожидание=" + expectedMusic17
                        + ", файл-есть=" + (currentMusicFile != null && File.Exists(currentMusicFile))
                        + ", заголовок=" + trackTitle17 + ", videoOk=" + videoOk);
                }
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс catalog: PASS."
                : "Регресс catalog: FAIL — " + failures[0]);
            Close();
        }
    }
}
