// Regression/CatalogRingCardsRegression.cs — сценарий каталога, кольцо ракурсов и шаги 9-10
// (К16-cat2, нарезка водителей регрессий, specs/player/trial-architecture.md): кольцо ракурсов
// (четыре проверки положения камер и выбор положения 1), шаг 9 запись с видео, шаг 10 карточка
// с показателями; шаги 11-13 (голос, вкладка «Полные», листание у края) — в
// CatalogVoiceTabsRegression (T111f8sr5). Тела из RunCatalogRegression перенесены слово в слово
// (раздел 5.3 arch-facts-regression-drivers-split.md); члены окна — через window, журнал
// проверок — через checks, помощники каталога — через ui, таблица показателей — через
// CatalogStatsTable; тексты и порядок строк журнала и протокола не меняются.

using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.View;

namespace PlayerTrial
{
    /// <summary>Вторая половина прогона catalog, группа «кольцо ракурсов, шаги 9-10»:
    /// проверки положения камер кольца, запись с видео, карточка с показателями по таблице;
    /// шаги 11-13 (голос, вкладка «Полные», листание у края) — в CatalogVoiceTabsRegression.</summary>
    internal sealed class CatalogRingCardsRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CatalogUi ui;
        private readonly CultureInfo inv;

        // снимки шага 8 (значения browse.SourceBefore8 и browse.MusicFileBefore8 на момент
        // создания класса): их читают проверки кольца, дальше они не меняются
        private readonly Uri? sourceBefore8;
        private readonly string? musicFileBefore8;

        private readonly string statsPath;

        public CatalogRingCardsRegression(MainWindow window, RegressionChecks checks, CatalogUi ui,
            Uri? sourceBefore8, string? musicFileBefore8, string statsPath, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.sourceBefore8 = sourceBefore8;
            this.musicFileBefore8 = musicFileBefore8;
            this.statsPath = statsPath;
            this.inv = inv;
        }

        public async Task Run()
        {
            Button RingButton(string tag) => window.ringButtons.First(b => (string)b.Tag == tag);
            double CenterXOf(Button button) => Canvas.GetLeft(button) + button.Width / 2;
            double CenterYOf(Button button) => Canvas.GetTop(button) + button.Height / 2;
            checks.Assert(CenterXOf(RingButton("c03")) > CameraRing.CenterX + 1e-9,
                "камера 3 правее центра кольца (правый бок)",
                "центрX=" + CenterXOf(RingButton("c03")).ToString("0.0", inv) + ", центр=" + CameraRing.CenterX.ToString("0.0", inv));
            checks.Assert(CenterXOf(RingButton("c07")) < CameraRing.CenterX - 1e-9,
                "камера 7 левее центра кольца (левый бок)",
                "центрX=" + CenterXOf(RingButton("c07")).ToString("0.0", inv) + ", центр=" + CameraRing.CenterX.ToString("0.0", inv));
            checks.Assert(CenterYOf(RingButton("c01")) < CameraRing.CenterY - 1e-9,
                "камера 1 выше центра кольца (лицо)",
                "центрY=" + CenterYOf(RingButton("c01")).ToString("0.0", inv) + ", центр=" + CameraRing.CenterY.ToString("0.0", inv));
            checks.Assert(CenterYOf(RingButton("c05")) > CameraRing.CenterY + 1e-9,
                "камера 5 ниже центра кольца (спина)",
                "центрY=" + CenterYOf(RingButton("c05")).ToString("0.0", inv) + ", центр=" + CameraRing.CenterY.ToString("0.0", inv));
            window.SwitchAngle("c01");
            window.shell.UpdateLayout();
            checks.Say("шаг=без-видео-ракурс1 yaw=" + window.ghost.CameraYawRad.ToString("0.000", inv)
                + " подпись=" + ((TextBlock)window.game.CameraTextElement).Text
                + " source=" + (window.media.Source == sourceBefore8).ToString(inv)
                + " музыка=" + (window.CurrentMusicFileForChecks == musicFileBefore8).ToString(inv)
                + " videoPanel=" + window.videoPanel.Visibility);
            checks.Assert(window.ghost.CameraYawRad == MainWindow.YawRad("c01")
                && ((TextBlock)window.game.CameraTextElement).Text == "Ракурс 1"
                && window.videoPanel.Visibility == Visibility.Collapsed
                && window.media.Source == sourceBefore8
                && window.CurrentMusicFileForChecks == musicFileBefore8,
                "выбор положения 1 поворачивает сцену, подпись «Ракурс 1», видео по-прежнему скрыто, источник и путь музыки не изменились",
                "yaw=" + window.ghost.CameraYawRad.ToString("0.000", inv) + " против " + MainWindow.YawRad("c01").ToString("0.000", inv)
                + ", текст=" + ((TextBlock)window.game.CameraTextElement).Text
                + ", videoPanel=" + window.videoPanel.Visibility
                + ", source=" + (window.media.Source == sourceBefore8).ToString(inv)
                + ", музыка=" + (window.CurrentMusicFileForChecks == musicFileBefore8).ToString(inv));

            // 9: запись с видео (танцор 15) через листание исполнений (S145, T109lg): карточка
            // двумя рядами кнопок, строка состояния называет запись и сложность, «Ракурс ›»
            // на месте; прежний смысл проверки: запись с видео открывается, файл нужной камеры
            // подставляется, панель видео и ракурсы на игровом экране видны
            window.BackToLibrary(); // «К трекам» открывает главное меню (S140)
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu, "«К трекам» открыло главное меню",
                "screen=" + window.preGame.CurrentScreen);
            ui.OpenStyleFromMenu("Локинг");
            ui.OpenCard(MainWindow.FindCardByTitle(window.preGame.Root, "Связка 1")); // запомненное исполнение — танцор 14
            await MainWindow.WaitFor(() => window.preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
            window.shell.UpdateLayout();
            window.preGame.TakePrevButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // танцор 14 → 13
            await Task.Delay(200);
            window.preGame.TakePrevButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // танцор 13 → 15
            await Task.Delay(200);
            window.shell.UpdateLayout();
            var cardWithVideo = window.preGame.CurrentScreen == PreGameScreen.Record
                && window.CardSeqForChecks == "gLO_sFM_cAll_d15_mLO1_ch16"
                && window.preGame.RecordStatusText.Contains("Связка 1")
                && window.preGame.RecordStatusText.Contains("Сложность")
                && window.preGame.RecordStatusText.Contains("Танцор 15")
                && MainWindow.FindButtonByText(window.preGame.Root, "1×") != null
                && MainWindow.FindButtonByText(window.preGame.Root, "Ракурс ›") != null
                && MainWindow.FindButtonByText(window.preGame.Root, "Старт") != null;
            checks.Say("шаг=с-видео-карточка cardSeq=" + window.CardSeqForChecks + " состояние=" + window.preGame.RecordStatusText
                + " карточка=" + cardWithVideo.ToString(inv));
            MainWindow.FindButtonByText(window.preGame.Root, "Старт")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var offerShown9 = ui.DismissPreviewOffer(); // первый «Старт» записи без строк истории открывает предложение показа (S106, T109o2)
            var opened15 = await MainWindow.WaitFor(() => window.MediaOkForChecks && window.VideoOkForChecks, TimeSpan.FromSeconds(6));
            window.shell.UpdateLayout();
            checks.Say("шаг=с-видео предложение=" + offerShown9.ToString(inv)
                + " opened=" + opened15 + " mediaOk=" + window.MediaOkForChecks + " videoOk=" + window.VideoOkForChecks
                + " cardSeq=" + window.CardSeqForChecks + " videoPanel=" + window.videoPanel.Visibility + "@" + Grid.GetColumn(window.videoPanel)
                + " ghost=" + Grid.GetColumn(window.ghostPanel) + " кнопка=" + window.game.CameraButtonElement.Visibility);
            checks.Assert(cardWithVideo && opened15 && window.CardSeqForChecks == "gLO_sFM_cAll_d15_mLO1_ch16" && window.StageForChecks == Stage.Play
                && Grid.GetColumn(window.videoPanel) == 0 && window.videoPanel.Visibility == Visibility.Visible
                && Grid.GetColumn(window.ghostPanel) == 1 && window.ghostPanel.Visibility == Visibility.Visible
                && window.game.CameraButtonElement.Visibility == Visibility.Visible
                && window.game.CameraTextElement.Visibility == Visibility.Visible,
                "запись с видео с карточки по S145 (два ряда кнопок, строка состояния называет запись и сложность, «Ракурс ›» на месте): файл нужной камеры подставлен, панель видео и ракурсы видны",
                "карточка=" + cardWithVideo.ToString(inv) + ", opened=" + opened15 + ", cardSeq=" + window.CardSeqForChecks
                + ", videoPanel=" + window.videoPanel.Visibility + "@" + Grid.GetColumn(window.videoPanel)
                + ", ghost=" + Grid.GetColumn(window.ghostPanel) + ", кнопка=" + window.game.CameraButtonElement.Visibility
                + ", текст=" + window.game.CameraTextElement.Visibility);

            // 10: карточка «Связка 1» показывает длительность и звёзды первой записи (танцор 15)
            // по строке таблицы показателей
            window.BackToLibrary();
            window.shell.UpdateLayout();
            ui.OpenStyleFromMenu("Локинг"); // вход в стиль открывает вкладку, где есть записи (S144)
            MainWindow.FindButtonByText(window.preGame.Root, "Продвинутые 6")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            var cardTitle10 = MainWindow.FindTextBlockByText(window.preGame.Root, "Связка 1");
            var cardColumn10 = cardTitle10?.Parent as StackPanel;
            var cardDuration10 = cardColumn10 != null && cardColumn10.Children.Count > 2
                ? ((TextBlock)cardColumn10.Children[1]).Text : null;
            var cardStarsBlock10 = cardColumn10 != null && cardColumn10.Children.Count > 2
                ? cardColumn10.Children[2] as TextBlock : null;
            var statsDuration15 = CatalogStatsTable.DurationSecFromStatsTable("gLO_sFM_cAll_d15_mLO1_ch16", statsPath);
            var statsStars15 = CatalogStatsTable.StarsFromStatsTable("gLO_sFM_cAll_d15_mLO1_ch16", statsPath);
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
            checks.Say("шаг=карточка-показатели длительность=" + (cardDuration10 ?? "нет")
                + " звёзды=" + cardStars10.ToString(inv)
                + " таблица: длительность=" + statsDuration15 + ", звёзды=" + statsStars15);
            checks.Assert(cardDuration10 != null && cardStars10 >= 0
                && cardDuration10 == CatalogStatsTable.DurationFromStatsTable("gLO_sFM_cAll_d15_mLO1_ch16", statsPath, inv)
                && statsStars15 != "—" && cardStars10.ToString(inv) == statsStars15,
                "карточка связки показывает длительность и звёзды первой записи из таблицы",
                "карточка=" + (cardDuration10 ?? "нет") + "/" + cardStars10.ToString(inv)
                + ", таблица=" + statsDuration15 + "/" + statsStars15);

            await new CatalogVoiceTabsRegression(window, checks, ui, inv).Run();
        }
    }
}
