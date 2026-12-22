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
            // журнальный стержень прогона — общий RegressionChecks (К16-cat1): журнал сеанса пуст,
            // прежнее тело Assert каталога совпадает с телом RegressionChecks.Assert, кроме строки
            // journal?.Reason(«регрессия»), которая при пустом журнале ничего не делает (сверка скриптом)
            var checks = new RegressionChecks(log, journal: null);
            var failures = checks.Failures;
            var ui = new CatalogUi(this);
            void Say(string line) => checks.Say(line);
            void Assert(bool ok, string name, string detail) => checks.Assert(ok, name, detail);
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
            void OpenCard(Border? card) => ui.OpenCard(card);

            bool IsSelected(Button? button) => ui.IsSelected(button);

            // первая кнопка с текстом на таком начале: вкладка «Полные N» — число танцев своё
            // у каждого стиля, по точному тексту вкладку не найти (T101d)
            Button? FindButtonStartingWith(DependencyObject root, string prefix) => ui.FindButtonStartingWith(root, prefix);

            try
            {
                // первая половина сценария «просмотр каталога» — Regression/CatalogBrowseRegression.cs (К16-cat1):
                // тела перенесены слово в слово, порядок шагов не меняется
                var browse = new CatalogBrowseRegression(this, checks, ui, inv, opts);
                await browse.Run();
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
                    + " source=" + (media.Source == browse.SourceBefore8).ToString(inv)
                    + " музыка=" + (currentMusicFile == browse.MusicFileBefore8).ToString(inv)
                    + " videoPanel=" + videoPanel.Visibility);
                Assert(ghost.CameraYawRad == YawRad("c01")
                    && ((TextBlock)game.CameraTextElement).Text == "Ракурс 1"
                    && videoPanel.Visibility == Visibility.Collapsed
                    && media.Source == browse.SourceBefore8
                    && currentMusicFile == browse.MusicFileBefore8,
                    "выбор положения 1 поворачивает сцену, подпись «Ракурс 1», видео по-прежнему скрыто, источник и путь музыки не изменились",
                    "yaw=" + ghost.CameraYawRad.ToString("0.000", inv) + " против " + YawRad("c01").ToString("0.000", inv)
                    + ", текст=" + ((TextBlock)game.CameraTextElement).Text
                    + ", videoPanel=" + videoPanel.Visibility
                    + ", source=" + (media.Source == browse.SourceBefore8).ToString(inv)
                    + ", музыка=" + (currentMusicFile == browse.MusicFileBefore8).ToString(inv));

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

