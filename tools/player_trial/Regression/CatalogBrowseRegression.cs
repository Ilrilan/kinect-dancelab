// Regression/CatalogBrowseRegression.cs — сценарий «просмотр каталога» (К16-cat1, нарезка
// водителей регрессий, specs/player/trial-architecture.md): каталог стилей, записи, карточка,
// «Старт», запись без видео, стрелка и словарь меток; экраны «Ракурс» и «Ракурсы эталона» —
// Regression/CatalogCameraRegression.cs (T111f8sr4). Тела из RunCatalogRegression перенесены
// слово в слово (раздел 5.3 arch-facts-regression-drivers-split.md); члены окна — через
// window, журнал проверок — через checks, помощники каталога — через ui; тексты и порядок
// строк журнала и протокола не меняются.

using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Первая половина прогона catalog: вкладки и карточки библиотеки, шаги
    /// исполнений, «Старт» выбранного исполнения, запись без видео (призрак, стрелка
    /// кольца, словарь меток); экраны «Ракурс» и «Ракурсы эталона» —
    /// Regression/CatalogCameraRegression.cs (T111f8sr4).</summary>
    internal sealed class CatalogBrowseRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CatalogUi ui;
        private readonly CultureInfo inv;

        // снимки шага 8 (источник и путь музыки до проверок кольца): их читает вторая
        // половина сценария в корне (Regression/CatalogRegression.cs, после вызова Run())
        private Uri? sourceBefore8;
        private string? musicFileBefore8;

        /// <summary>Источник медиа, снятый до проверок шага 8 (прежняя локальная sourceBefore8).</summary>
        internal Uri? SourceBefore8 => sourceBefore8; // internal: MainWindow (К16-cat1), только чтение

        /// <summary>Путь музыки, снятый до проверок шага 8 (прежняя локальная musicFileBefore8).</summary>
        internal string? MusicFileBefore8 => musicFileBefore8; // internal: MainWindow (К16-cat1), только чтение

        public CatalogBrowseRegression(MainWindow window, RegressionChecks checks, CatalogUi ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public async Task Run()
        {
            var uiChecks = new PreGameUiChecks(window, checks, inv); // посадка экранов и число целей (T109t5e)
            // 1: на входе открыты записи «Локинг»: вкладка «Базовые 6» и пять карточек в ряду
            // (T96, раздел 11; S144, T109lb)
            await Task.Delay(1000);
            window.shell.UpdateLayout();
            checks.Say("шаг=старт screen=" + window.preGame.CurrentScreen + " genre=" + window.preGame.CurrentGenre
                + " карточек=" + MainWindow.CountCardTitles(window.preGame.Root));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Records
                && ui.IsSelected(MainWindow.FindButtonByText(window.preGame.Root, "Базовые 6"))
                && !ui.IsSelected(MainWindow.FindButtonByText(window.preGame.Root, "Продвинутые 6"))
                && MainWindow.CountCardTitles(window.preGame.Root) == 5,
                "на входе открыта вкладка «Базовые 6» с пятью карточками в ряду",
                "screen=" + window.preGame.CurrentScreen + ", карточек=" + MainWindow.CountCardTitles(window.preGame.Root)
                + ", базовые=" + ui.IsSelected(MainWindow.FindButtonByText(window.preGame.Root, "Базовые 6"))
                + ", продвинутые=" + ui.IsSelected(MainWindow.FindButtonByText(window.preGame.Root, "Продвинутые 6")));

            // 2: «экран помещается в сетку» (S141; рамка T110y3a): целей одиннадцать (шапка с «Нет» 3,
            // вкладки полосы 3, карточки ряда 5; листания-кнопок больше нет), Fits истинно
            var recordTargets = window.CollectGestureTargets(window.preGame.GestureRoot!);
            var recordZones = ScreenZones.Build(recordTargets, window.shell.ActualWidth, window.shell.ActualHeight); // полоса — BuildStrip, прочие — Build (T110y3g)
            checks.Say("шаг=сетка-записи целей=" + recordTargets.Count.ToString(inv)
                + " Fits=" + ScreenFit.Fits(recordZones, window.shell.ActualHeight).ToString(inv)
                + " зоны=" + string.Join(";", recordZones.Select((z, i) => i + ":" + z.Width.ToString("0", inv) + "x" + z.Height.ToString("0", inv))));
            checks.Assert(recordTargets.Count == 11 && ScreenFit.Fits(recordZones, window.shell.ActualHeight),
                "на записях одиннадцать целей (шапка с «Нет» 3, вкладки 3, карточки 5) и экран помещается в сетку (S155)",
                "целей=" + recordTargets.Count.ToString(inv)
                + ", Fits=" + ScreenFit.Fits(recordZones, window.shell.ActualHeight).ToString(inv));

            // 3: шапка записей «Записи: Локинг» (S142)
            checks.Say("шаг=шапка text=" + window.preGame.HeaderText);
            checks.Assert(window.preGame.HeaderText == "Записи: Локинг",
                "шапка показывает «Записи: Локинг»", "text=" + window.preGame.HeaderText);

            // 4: вкладка «Продвинутые» открывается с шестью карточками: пять на первой странице
            // из двух (S144; рамка T110y3a: вкладка в полосе, смена класса ведёт первую страницу)
            MainWindow.FindButtonByText(window.preGame.Root, "Продвинутые 6")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            checks.Say("шаг=продвинутые карточек=" + MainWindow.CountCardTitles(window.preGame.Root)
                + " продвинутые=" + ui.IsSelected(MainWindow.FindButtonByText(window.preGame.Root, "Продвинутые 6"))
                + " страница=" + (window.preGame.RecordsPage + 1).ToString(inv) + " из "
                + window.preGame.RecordsPageCount.ToString(inv));
            checks.Assert(ui.IsSelected(MainWindow.FindButtonByText(window.preGame.Root, "Продвинутые 6"))
                && MainWindow.CountCardTitles(window.preGame.Root) == 5
                && window.preGame.RecordsPage == 0 && window.preGame.RecordsPageCount == 2,
                "вкладка «Продвинутые» открывается с пятью карточками первой страницы",
                "карточек=" + MainWindow.CountCardTitles(window.preGame.Root)
                + ", продвинутые=" + ui.IsSelected(MainWindow.FindButtonByText(window.preGame.Root, "Продвинутые 6"))
                + ", страница=" + (window.preGame.RecordsPage + 1).ToString(inv) + " из "
                + window.preGame.RecordsPageCount.ToString(inv));

            // 5: карточка «Связка 1» продвинутой вкладки (S145, T109lc): три исполнения в порядке
            // CompareTakes, кнопки «‹»/«›» в ряду 2, на первом «‹» выключена, карточка показывает
            // первое (танцор 15, есть видео), строка состояния называет исполнение
            ui.OpenCard(MainWindow.FindCardByTitle(window.preGame.Root, "Связка 1"));
            await MainWindow.WaitFor(() => window.preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
            window.shell.UpdateLayout();
            checks.Say("шаг=карточка cardSeq=" + window.CardSeqForChecks + " исполнений=" + window.preGame.TakesCount.ToString(inv)
                + " состояние=" + window.preGame.RecordStatusText);
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Record
                && window.CardSeqForChecks == "gLO_sFM_cAll_d15_mLO1_ch16"
                && window.preGame.TakesCount == 3
                && window.preGame.TakePrevButton != null && window.preGame.TakeNextButton != null
                && !window.preGame.TakePrevButton.IsEnabled && window.preGame.TakeNextButton.IsEnabled
                && window.preGame.RecordStatusText.Contains("Танцор 15"),
                "карточка «Связка 1» с тремя исполнениями, показан танцор 15, «‹» на первом выключена",
                "screen=" + window.preGame.CurrentScreen + ", cardSeq=" + window.CardSeqForChecks
                + ", исполнений=" + window.preGame.TakesCount.ToString(inv)
                + ", ‹ вкл=" + (window.preGame.TakePrevButton?.IsEnabled.ToString(inv) ?? "нет")
                + ", › вкл=" + (window.preGame.TakeNextButton?.IsEnabled.ToString(inv) ?? "нет")
                + ", состояние=" + window.preGame.RecordStatusText);

            // 6: шаги «›» по исполнениям меняют запись карточки в порядке CompareTakes
            // (танцор 15, 13, 14), выбранное исполнение в строке состояния, на последнем «›» выключена
            window.preGame.TakeNextButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            var afterFirstStep = window.preGame.CurrentScreen == PreGameScreen.Record
                && window.CardSeqForChecks == "gLO_sFM_cAll_d13_mLO1_ch02"
                && window.preGame.RecordStatusText.Contains("Танцор 13");
            window.preGame.TakeNextButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            checks.Say("шаг=исполнение-14 cardSeq=" + window.CardSeqForChecks + " состояние=" + window.preGame.RecordStatusText
                + " ‹ вкл=" + (window.preGame.TakePrevButton?.IsEnabled.ToString(inv) ?? "нет")
                + " › вкл=" + (window.preGame.TakeNextButton?.IsEnabled.ToString(inv) ?? "нет"));
            checks.Assert(afterFirstStep
                && window.CardSeqForChecks == "gLO_sFM_cAll_d14_mLO1_ch09"
                && window.preGame.RecordStatusText.Contains("Танцор 14")
                && window.preGame.TakePrevButton != null && window.preGame.TakePrevButton.IsEnabled
                && window.preGame.TakeNextButton != null && !window.preGame.TakeNextButton.IsEnabled,
                "шаги «›» идут по исполнениям связки, на последнем «›» выключена",
                "после первого ›: cardSeq=gLO_sFM_cAll_d13_mLO1_ch02 (" + afterFirstStep.ToString(inv) + ")"
                + ", теперь cardSeq=" + window.CardSeqForChecks
                + ", состояние=" + window.preGame.RecordStatusText);

            // 6b: экраны «Ракурс» и «Ракурсы эталона» карточки записи — Regression/CatalogCameraRegression.cs
            // (T111f8sr4): тела перенесены слово в слово, порядок шагов не меняется
            var camera = new CatalogCameraRegression(window, checks, ui, inv);
            await camera.Run(uiChecks);

            // 7: «Старт» запускает выбранное исполнение — запись танцора 14 на ступени Play.
            // T109o2 (S106): если в истории профиля запуска этой записи нет, «Старт» сначала
            // открывает предложение показа — «Сразу танцевать» продолжает сценарий той же попыткой
            MainWindow.FindButtonByText(window.preGame.Root, "Старт")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            if (window.preGame.CurrentScreen == PreGameScreen.PreviewOffer)
            {
                checks.Assert(window.preGame.PreviewOfferRoot != null
                        && MainWindow.FindButtonByText(window.preGame.Root, "Посмотреть") != null
                        && MainWindow.FindButtonByText(window.preGame.Root, "Сразу танцевать") != null,
                    "первый «Старт» карточки открыл предложение показа (S106)",
                    "экран=" + window.preGame.CurrentScreen);
                MainWindow.FindButtonByText(window.preGame.Root, "Сразу танцевать")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                checks.Say("шаг=предложение-показа: «Сразу танцевать»");
            }

            checks.Say("шаг=старт stage=" + window.StageForChecks + " seq=" + window.OptsForChecks.Seq + " cardSeq=" + window.CardSeqForChecks + " track=" + ui.Tr());
            checks.Assert(window.StageForChecks == Stage.Play && window.OptsForChecks.Seq == "gLO_sFM_cAll_d14_mLO1_ch09"
                && window.CardSeqForChecks == "gLO_sFM_cAll_d14_mLO1_ch09" && window.TrackForChecks != null,
                "«Старт» запускает выбранное исполнение",
                "stage=" + window.StageForChecks + ", seq=" + window.OptsForChecks.Seq + ", cardSeq=" + window.CardSeqForChecks + ", track=" + ui.Tr());

            // 8: запись без видео — призрак на всю ширину, панель видео скрыта, кнопка и подпись
            // ракурса видны, кольцо из девяти положений (T108b, specs/player/trial-catalog.md,
            // раздел 13); выбор положения 1 поворачивает сцену и не трогает носитель
            window.shell.UpdateLayout();
            sourceBefore8 = window.media.Source;
            musicFileBefore8 = window.CurrentMusicFileForChecks;
            checks.Say("шаг=без-видео videoPanel=" + window.videoPanel.Visibility + " ghost="
                + Grid.GetColumn(window.ghostPanel) + "+" + Grid.GetColumnSpan(window.ghostPanel)
                + " кнопка-ракурса=" + window.game.CameraButtonElement.Visibility
                + " текст-ракурса=" + window.game.CameraTextElement.Visibility
                + " кольцо=" + window.ringButtons.Count
                + " подпись=" + ((TextBlock)window.game.CameraTextElement).Text);
            checks.Assert(Grid.GetColumn(window.ghostPanel) == 0 && Grid.GetColumnSpan(window.ghostPanel) == 2
                && window.ghostPanel.Visibility == Visibility.Visible
                && window.videoPanel.Visibility == Visibility.Collapsed
                && window.game.CameraButtonElement.Visibility == Visibility.Visible
                && window.game.CameraTextElement.Visibility == Visibility.Visible
                && ((TextBlock)window.game.CameraTextElement).Text == "Ракурс 1"
                && window.ringButtons.Count == 9,
                "у записи без видео призрак занимает обе колонки, видео скрыто, кнопка и подпись ракурса видны («Ракурс 1», умолчание «актёр лицом в камеру»), кольцо из девяти положений",
                "ghost=" + Grid.GetColumn(window.ghostPanel) + "+" + Grid.GetColumnSpan(window.ghostPanel)
                + ", videoPanel=" + window.videoPanel.Visibility
                + ", кнопка=" + window.game.CameraButtonElement.Visibility
                + ", текст=" + ((TextBlock)window.game.CameraTextElement).Text
                + ", кольцо=" + window.ringButtons.Count);

            // стрелка танцора в центре кольца и ориентация кольца (T108e, specs/player/
            // trial-labels.md): стрелка — не кнопка, подсказка — строка из словаря меток;
            // кольцо — вид сверху: камера 3 правее центра (правый бок), 7 левее (левый бок),
            // 1 выше центра (лицо), 5 ниже (спина)
            var ringArrow = window.RingArrowElement;
            checks.Assert(ringArrow is System.Windows.Shapes.Path && ringArrow is not Button,
                "в кольце есть стрелка танцора, и она не кнопка", "тип=" + ringArrow.GetType().Name);
            checks.Assert(ringArrow.ToolTip as string == MainWindow.RingArrowToolTip, // const — доступ по имени типа (К16-cat1)
                "подсказка стрелки равна строке из словаря меток", "подсказка=" + (ringArrow.ToolTip as string ?? "нет"));
            // угол 0 — буквальное число: CameraRing.DancerGazeDeg = 270, геометрия нарисована
            // остриём вверх (на 270), поворот добавляет разницу DancerGazeDeg - 270 = 0
            var arrowRotation = ringArrow.RenderTransform as RotateTransform;
            checks.Assert(arrowRotation is not null && Math.Abs(arrowRotation.Angle - 0.0) < 1e-9,
                "стрелка направлена по константе взгляда танцора (0 градусов: остриё вверх)",
                "трансформация=" + ringArrow.RenderTransform.GetType().Name
                + ", угол=" + arrowRotation?.Angle.ToString("0.0", inv));
        }
    }
}
