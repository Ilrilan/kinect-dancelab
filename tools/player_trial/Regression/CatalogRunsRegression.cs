// Regression/CatalogRunsRegression.cs — сценарий каталога, шаги 14-17 (К16-cat2, нарезка
// водителей регрессий, specs/player/trial-architecture.md): запуск полных танцев — музыка
// из токена music=, заголовок игрового экрана, открытие полного танца не дольше двух секунд,
// танец Motorica с подобранной музыкой. Тела из RunCatalogRegression перенесены слово в слово
// (раздел 5.3 arch-facts-regression-drivers-split.md); члены окна — через window, журнал
// проверок — через checks, помощники каталога — через ui; тексты и порядок строк журнала
// и протокола не меняются.

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Вторая половина прогона catalog, группа «шаги 14-17»: запуск полных танцев —
    /// музыка из токена, заголовок «стиль · трек», время открытия карточки, подобранная музыка
    /// Motorica.</summary>
    internal sealed class CatalogRunsRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CatalogUi ui;
        private readonly CultureInfo inv;

        public CatalogRunsRegression(MainWindow window, RegressionChecks checks, CatalogUi ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public async Task Run()
        {
            // 14: музыка из токена music= (T98, раздел 12, S10): карточка танца без ряда исполнений
            // (поправка первого контура T98a), «Старт» грузит запись с музыкой 052.wav и без видео
            window.BackToLibrary();
            window.shell.UpdateLayout();
            ui.OpenStyleFromMenu("Брейк");
            ui.FindButtonStartingWith(window.preGame.Root, "Полные ")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(200);
            window.shell.UpdateLayout();
            var breakCards14 = window.preGame.CardTitles;
            var breakTitle14 = breakCards14.Count > 0 ? breakCards14[0] : null;
            ui.OpenCard(breakTitle14 == null ? null : MainWindow.FindCardByTitle(window.preGame.Root, breakTitle14));
            var recordOpened14 = await MainWindow.WaitFor(() => window.preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
            window.shell.UpdateLayout();
            var takesHidden14 = window.preGame.TakesCount <= 1 && window.preGame.TakePrevButton == null && window.preGame.TakeNextButton == null;
            var breakCardSeq14 = window.CardSeqForChecks;
            MainWindow.FindButtonByText(window.preGame.Root, "Старт")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var offerShown14 = ui.DismissPreviewOffer(); // первый «Старт» танца без строк истории открывает предложение показа (S106, T109o2)
            var loaded14 = await MainWindow.WaitFor(() => window.TrackForChecks != null && window.CurrentMusicFileForChecks != null, TimeSpan.FromSeconds(6));
            window.shell.UpdateLayout();
            var expectedMusic14 = MainWindow.RepoPath("data/finedance/extracted/finedance/music_wav/052.wav");
            checks.Say("шаг=музыка-токен предложение=" + offerShown14.ToString(inv)
                + " карточка=" + breakTitle14 + " cardSeq=" + breakCardSeq14
                + " исполнений=" + window.preGame.TakesCount.ToString(inv) + " loaded=" + loaded14
                + " музыка=" + window.CurrentMusicFileForChecks + " videoOk=" + window.VideoOkForChecks + " stage=" + window.StageForChecks);
            checks.Assert(recordOpened14 && takesHidden14 && breakCardSeq14 == "fd052"
                && loaded14 && window.StageForChecks == Stage.Play && window.CardSeqForChecks == "fd052"
                && window.CurrentMusicFileForChecks == expectedMusic14 && !window.VideoOkForChecks,
                "музыка полного танца берётся из токена music=, кнопок исполнений у танца нет",
                "карточка=" + breakTitle14 + ", cardSeq=" + breakCardSeq14
                + ", исполнений=" + window.preGame.TakesCount.ToString(inv) + ", loaded=" + loaded14
                + ", музыка=" + window.CurrentMusicFileForChecks + ", ожидание=" + expectedMusic14
                + ", videoOk=" + window.VideoOkForChecks + ", stage=" + window.StageForChecks);

            // 16: заголовок игрового экрана полного танца (T98c, раздел 12): после «Старта» проверки
            // 14 (третья проверка ступени 2, T98) в шапке «Брейк · AlphaTeam» — стиль и песня, а не
            // имя записи fd052 (specs/player/trial-labels.md, раздел 3); проверка идёт сразу за 14,
            // пока игра показывает fd052
            window.shell.UpdateLayout();
            var trackTitle16 = (window.game.TrackTextElement as TextBlock)?.Text;
            checks.Say("шаг=заголовок-полного title=" + trackTitle16 + " cardSeq=" + window.CardSeqForChecks + " stage=" + window.StageForChecks);
            checks.Assert(window.StageForChecks == Stage.Play && window.CardSeqForChecks == "fd052" && trackTitle16 == "Брейк · AlphaTeam",
                "заголовок игрового экрана полного танца «Брейк · AlphaTeam»",
                "title=" + trackTitle16 + ", cardSeq=" + window.CardSeqForChecks + ", stage=" + window.StageForChecks);

            // 15: полный танец открывается на карточке записи не дольше двух секунд (T98, раздел 12, S10):
            // первый танец «Китайского классического» (fd021), эталон до клика ещё не читался
            window.BackToLibrary();
            window.shell.UpdateLayout();
            ui.OpenStyleFromMenu("Китайский классический");
            await Task.Delay(200);
            window.shell.UpdateLayout();
            var ccTitle15 = window.preGame.CardTitles.Count > 0 ? window.preGame.CardTitles[0] : null;
            var ccCard15 = ccTitle15 == null ? null : MainWindow.FindCardByTitle(window.preGame.Root, ccTitle15);
            var openedAt15 = DateTime.UtcNow;
            ui.OpenCard(ccCard15);
            var opened15full = await MainWindow.WaitFor(() => window.preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
            var openSec15 = (DateTime.UtcNow - openedAt15).TotalSeconds;
            window.shell.UpdateLayout();
            checks.Say("шаг=открытие-полного карточка=" + ccTitle15 + " cardSeq=" + window.CardSeqForChecks
                + " opened=" + opened15full + " секунд=" + openSec15.ToString("0.00", inv));
            checks.Assert(opened15full && ccCard15 != null && window.CardSeqForChecks == "fd021" && openSec15 <= 2.0,
                "полный танец открывается на карточке записи не дольше двух секунд",
                "карточка=" + ccTitle15 + ", cardSeq=" + window.CardSeqForChecks
                + ", opened=" + opened15full + ", секунд=" + openSec15.ToString("0.00", inv));

            // 17: танец Motorica с подобранной музыкой (T101d, specs/studio/music-pick.md, раздел 5):
            // первый по порядку каталога танец с music=data/motorica/music_pick/: вкладка «Полные»,
            // его стиль, листание «›» до его карточки (если страниц несколько), клик по карточке
            // и «Старт»: музыка открывает файл токена, файл есть, заголовок игрового экрана
            // «<стиль> · <название трека>», видео нет; танцев с подбором в каталоге нет —
            // проверка пропускается с записью в журнал
            var pick17 = window.CatalogForChecks.FirstOrDefault(e => e.Music.StartsWith("data/motorica/music_pick/", StringComparison.Ordinal));
            if (pick17 == null)
            {
                checks.Say("шаг=подобранная-музыка: танцев с music=data/motorica/music_pick/ в каталоге нет — проверка пропущена");
            }
            else
            {
                var pickTitle17 = pick17.Title.Length > 0 ? pick17.Title : "Танец " + pick17.TypeNo;
                var expectedMusic17 = MainWindow.RepoPath(pick17.Music);
                window.BackToLibrary();
                window.shell.UpdateLayout();
                ui.OpenStyleFromMenu(pick17.GenreName); // вход в стиль сам откроет вкладку, где есть записи
                await Task.Delay(200);
                window.shell.UpdateLayout();
                var pickCard17 = MainWindow.FindCardByTitle(window.preGame.Root, pickTitle17);
                var turned17 = 0;
                while (pickCard17 == null && window.preGame.RecordsPage < window.preGame.RecordsPageCount - 1)
                {
                    window.preGame.TurnPage(1); // листание у края (S149, T110y3a)
                    await Task.Delay(200);
                    window.shell.UpdateLayout();
                    turned17++;
                    pickCard17 = MainWindow.FindCardByTitle(window.preGame.Root, pickTitle17);
                }

                checks.Say("шаг=подобранная-музыка запись=" + pick17.Seq + " стиль=" + pick17.GenreName
                    + " карточка=" + pickTitle17 + " страница=" + (window.preGame.RecordsPage + 1).ToString(inv)
                    + " из " + window.preGame.RecordsPageCount.ToString(inv)
                    + " листаний=" + turned17.ToString(inv) + " карточка-найдена=" + (pickCard17 != null));
                ui.OpenCard(pickCard17);
                var opened17 = await MainWindow.WaitFor(() => window.preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                window.shell.UpdateLayout();
                var pickCardSeq17 = window.CardSeqForChecks;
                MainWindow.FindButtonByText(window.preGame.Root, "Старт")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var offerShown17 = ui.DismissPreviewOffer(); // первый «Старт» танца без строк истории открывает предложение показа (S106, T109o2)
                var loaded17 = await MainWindow.WaitFor(() => window.TrackForChecks != null && window.CurrentMusicFileForChecks != null, TimeSpan.FromSeconds(6));
                window.shell.UpdateLayout();
                var trackTitle17 = (window.game.TrackTextElement as TextBlock)?.Text;
                checks.Say("шаг=подобранная-музыка-старт предложение=" + offerShown17.ToString(inv)
                    + " cardSeq=" + window.CardSeqForChecks + " opened=" + opened17
                    + " loaded=" + loaded17 + " музыка=" + window.CurrentMusicFileForChecks + " ожидание=" + expectedMusic17
                    + " файл-есть=" + (window.CurrentMusicFileForChecks != null && File.Exists(window.CurrentMusicFileForChecks))
                    + " заголовок=" + trackTitle17 + " videoOk=" + window.VideoOkForChecks + " stage=" + window.StageForChecks);
                checks.Assert(opened17 && pickCardSeq17 == pick17.Seq && window.CardSeqForChecks == pick17.Seq
                    && loaded17 && window.StageForChecks == Stage.Play
                    && window.CurrentMusicFileForChecks != null && window.CurrentMusicFileForChecks == expectedMusic17
                    && File.Exists(window.CurrentMusicFileForChecks) && !window.VideoOkForChecks
                    && trackTitle17 == pick17.GenreName + " · " + pickTitle17,
                    "танец Motorica с подобранной музыкой открывает файл токена, заголовок «стиль · трек»",
                    "запись=" + pick17.Seq + ", стиль=" + pick17.GenreName + ", карточка=" + pickTitle17
                    + ", страница=" + (window.preGame.RecordsPage + 1).ToString(inv) + " из "
                    + window.preGame.RecordsPageCount.ToString(inv)
                    + ", листаний=" + turned17.ToString(inv)
                    + ", opened=" + opened17 + ", cardSeq=" + window.CardSeqForChecks + ", loaded=" + loaded17
                    + ", stage=" + window.StageForChecks + ", музыка=" + window.CurrentMusicFileForChecks + ", ожидание=" + expectedMusic17
                    + ", файл-есть=" + (window.CurrentMusicFileForChecks != null && File.Exists(window.CurrentMusicFileForChecks))
                    + ", заголовок=" + trackTitle17 + ", videoOk=" + window.VideoOkForChecks);
            }
        }
    }
}
