// Regression/CatalogRingCardsRegression.cs — сценарий каталога, кольцо ракурсов и шаги 9-13
// (К16-cat2, нарезка водителей регрессий, specs/player/trial-architecture.md): кольцо ракурсов
// (четыре проверки положения камер и выбор положения 1), шаг 9 запись с видео, шаг 10 карточка
// с показателями, шаг 11 голос, шаг 12 вкладка «Полные», шаг 13 листание у края. Тела из
// RunCatalogRegression перенесены слово в слово (раздел 5.3 arch-facts-regression-drivers-split.md);
// члены окна — через window, журнал проверок — через checks, помощники каталога — через ui,
// таблица показателей — через CatalogStatsTable; тексты и порядок строк журнала и протокола не меняются.

using System;
using System.Globalization;
using System.IO;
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
    /// <summary>Вторая половина прогона catalog, группа «кольцо ракурсов, шаги 9-13»:
    /// проверки положения камер кольца, запись с видео, карточка с показателями по таблице,
    /// голос, вкладка «Полные», листание у края.</summary>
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

            // 11: голос: «связка N» открывает карточку связки открытой вкладки, «базовые» и
            // «продвинутые» переключают вкладку (фикстуры из manifest.json по фразе)
            var linkFixture = MainWindow.VoiceFixturePath("связка три");
            var basicFixture = MainWindow.VoiceFixturePath("базовые");
            var advancedFixture = MainWindow.VoiceFixturePath("продвинутые");
            var cardOpened11 = false;
            var switchedBasic11 = false;
            var switchedAdvanced11 = false;
            if (window.voice.ModelPresent && linkFixture != null && File.Exists(linkFixture))
            {
                var pcm = MainWindow.ReadWavPcm16(linkFixture);
                window.voice.FeedFixture(pcm, pcm.Length); // команда придёт в поток окна через очередь диспетчера
                cardOpened11 = await MainWindow.WaitFor(() =>
                    window.preGame.CurrentScreen == PreGameScreen.Record && ui.EntryTypeNo(window.CardSeqForChecks) == "3",
                    TimeSpan.FromSeconds(3));
            }

            window.BackToLibrary();
            ui.OpenStyleFromMenu("Локинг"); // голос «базовые»/«продвинутые» слушает на записях стиля
            if (window.voice.ModelPresent && basicFixture != null && File.Exists(basicFixture))
            {
                var pcm = MainWindow.ReadWavPcm16(basicFixture);
                window.voice.FeedFixture(pcm, pcm.Length);
                switchedBasic11 = await MainWindow.WaitFor(() => ui.IsSelected(MainWindow.FindButtonByText(window.preGame.Root, "Базовые 6")),
                    TimeSpan.FromSeconds(3));
            }

            if (window.voice.ModelPresent && advancedFixture != null && File.Exists(advancedFixture))
            {
                var pcm = MainWindow.ReadWavPcm16(advancedFixture);
                window.voice.FeedFixture(pcm, pcm.Length);
                switchedAdvanced11 = await MainWindow.WaitFor(() => ui.IsSelected(MainWindow.FindButtonByText(window.preGame.Root, "Продвинутые 6")),
                    TimeSpan.FromSeconds(3));
            }

            checks.Say("шаг=голос cardOpened=" + cardOpened11 + " cardSeq=" + window.CardSeqForChecks
                + " базовые=" + switchedBasic11 + " продвинутые=" + switchedAdvanced11
                + " model=" + window.voice.ModelPresent);
            checks.Assert(cardOpened11 && switchedBasic11 && switchedAdvanced11,
                "голос: «связка три» открывает карточку, «базовые»/«продвинутые» переключают вкладку",
                "cardOpened=" + cardOpened11 + ", cardSeq=" + window.CardSeqForChecks
                + ", базовые=" + switchedBasic11 + ", продвинутые=" + switchedAdvanced11);

            // 12: вкладка «Полные» (T98, раздел 12; S144): карточки танцев с названиями, пять
            // на первой странице из двух; рамка T110y3a — вкладка в полосе, ряд карточек
            // в поле содержания, страницы по пять
            MainWindow.FindButtonByText(window.preGame.Root, "Полные 9")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            var fullCards = window.preGame.CardTitles;
            checks.Say("шаг=полные карточек=" + fullCards.Count + ": " + string.Join(", ", fullCards)
                + " страница=" + (window.preGame.RecordsPage + 1).ToString(inv) + " из " + window.preGame.RecordsPageCount.ToString(inv)
                + " полные=" + ui.IsSelected(ui.FindButtonStartingWith(window.preGame.Root, "Полные ")).ToString(inv));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Records
                && ui.IsSelected(ui.FindButtonStartingWith(window.preGame.Root, "Полные "))
                && fullCards.Count == 5
                && fullCards.All(t => t.Length > 0 && t != "-" && t != "—")
                && window.preGame.RecordsPage == 0 && window.preGame.RecordsPageCount == 2,
                "вкладка «Полные»: пять карточек танцев первой страницы из двух",
                "карточек=" + fullCards.Count + ", страница=" + (window.preGame.RecordsPage + 1).ToString(inv)
                    + " из " + window.preGame.RecordsPageCount.ToString(inv)
                + ", полные=" + ui.IsSelected(ui.FindButtonStartingWith(window.preGame.Root, "Полные ")).ToString(inv));

            // 13: листание у края (T98, раздел 12; S144; рамка T110y3a — кнопок «›»/«‹» нет):
            // TurnPage +1 — вторая страница с четырьмя карточками, TurnPage −1 — первая с пятью;
            // за границей листание ничего не делает, как жест у края (S149)
            window.preGame.TurnPage(1);
            await Task.Delay(200);
            window.shell.UpdateLayout();
            var lastCards13 = window.preGame.CardTitles.Count;
            var lastPage13 = window.preGame.RecordsPage;
            var forwardBlocked13 = !window.preGame.CanTurnForward && window.preGame.CanTurnBackward;
            checks.Say("шаг=страница-2 карточек=" + lastCards13 + " страница=" + (lastPage13 + 1).ToString(inv)
                + " из " + window.preGame.RecordsPageCount.ToString(inv)
                + " ›-дальше-нет=" + forwardBlocked13.ToString(inv));
            window.preGame.TurnPage(1); // за последней страницей — ничего
            await Task.Delay(100);
            window.shell.UpdateLayout();
            var stayedOnLast13 = window.preGame.RecordsPage == lastPage13;
            window.preGame.TurnPage(-1);
            await Task.Delay(200);
            window.shell.UpdateLayout();
            var firstBack13 = window.preGame.CardTitles.Count == 5 && window.preGame.RecordsPage == 0
                && window.preGame.CanTurnForward && !window.preGame.CanTurnBackward;
            checks.Say("шаг=страница-1 карточек=" + window.preGame.CardTitles.Count + " страница=" + (window.preGame.RecordsPage + 1).ToString(inv)
                + " остался-на-последней=" + stayedOnLast13.ToString(inv)
                + " ›-есть=" + window.preGame.CanTurnForward.ToString(inv)
                + " ‹-нет=" + (!window.preGame.CanTurnBackward).ToString(inv));
            checks.Assert(lastCards13 == 4 && lastPage13 == 1 && forwardBlocked13 && stayedOnLast13 && firstBack13,
                "листание у края: страницы меняют набор карточек, за границей страница не меняется",
                "страница-2: карточек=" + lastCards13 + ", страница=" + (lastPage13 + 1).ToString(inv)
                + ", ›-дальше-нет=" + forwardBlocked13.ToString(inv)
                + ", за-границей=" + stayedOnLast13.ToString(inv)
                + ", страница-1: карточек=" + window.preGame.CardTitles.Count + ", страница=" + (window.preGame.RecordsPage + 1).ToString(inv)
                + ", ‹-назад-нет=" + (!window.preGame.CanTurnBackward).ToString(inv));
        }
    }
}
