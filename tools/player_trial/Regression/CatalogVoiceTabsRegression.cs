// Regression/CatalogVoiceTabsRegression.cs — сценарий каталога, шаги 11-13 (T111f8sr5, нарезка
// Regression/CatalogRingCardsRegression.cs, specs/player/trial-architecture.md): голос —
// «связка три» открывает карточку связки открытой вкладки, «базовые» и «продвинутые»
// переключают вкладку, вкладка «Полные», листание у края. Тела из CatalogRingCardsRegression.Run
// перенесены слово в слово; члены окна — через window, журнал проверок — через checks,
// помощники каталога — через ui; тексты и порядок строк журнала и протокола не меняются.

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.View;

namespace PlayerTrial
{
    /// <summary>Вторая половина прогона catalog, группа «шаги 11-13»: голос — «связка три»
    /// открывает карточку связки открытой вкладки, «базовые» и «продвинутые» переключают
    /// вкладку, вкладка «Полные», листание страниц у края.</summary>
    internal sealed class CatalogVoiceTabsRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CatalogUi ui;
        private readonly CultureInfo inv;

        public CatalogVoiceTabsRegression(MainWindow window, RegressionChecks checks, CatalogUi ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public async Task Run()
        {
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
