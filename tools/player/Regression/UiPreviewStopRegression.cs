// Regression/UiPreviewStopRegression.cs — сегмент «второй показ: поза остановки
// и «К трекам» на «Показе закончен»» прогона ui (T111f8sr18, нарезка сценария
// прогона ui на сегменты, specs/player/architecture.md): фикстура очищает
// файл истории временного профиля и снимает отметку предложения, показ доступен
// снова, второй показ останавливает поза остановки, «К трекам» с «Показа
// закончен» ведёт в главное меню, история новых строк не пишет. Код перенесён
// слово в слово из UiPreviewOfferRegression.cs (T111f8sr18); обращение к членам
// окна — через window, к журналу проверок — через checks, к посадке экранов —
// через ui.
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Сегмент «второй показ и поза остановки» прогона ui (T109o2):
    /// фикстура возвращает предложение показа, поза остановки завершает показ,
    /// «К трекам» с «Показа закончен» ведёт в главное меню.</summary>
    internal sealed class UiPreviewStopRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;

        public UiPreviewStopRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
        }

        public async Task Run(string previewHistoryPath)
        {
            // поза остановки останавливает показ: фикстура — файл истории временного
            // профиля очищается и отметка предложения снимается, показ доступен снова
            File.Delete(previewHistoryPath);
            window.historyFeature.historyOwner = string.Empty;
            window.previewOfferShownSeq = null;
            window.BackToLibrary();
            window.OpenRecord(window.opts.Seq);
            window.shell.UpdateLayout();
            var offerOpened2 = await MainWindow.WaitFor(() => window.carrierState.MediaOk, TimeSpan.FromSeconds(15)); // B7e
            checks.Assert(offerOpened2, "носитель открыт до «Старта» перед вторым показом",
                offerOpened2 ? "mediaOk=True" : "таймаут 15 с, mediaOk=False");
            var offerStartButton2 = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Старт");
            checks.Assert(offerStartButton2 != null, "«Старт» карточки найден перед вторым показом",
                "кнопка=" + (offerStartButton2 != null));
            offerStartButton2!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.PreviewOffer,
                "после очистки фикстуры предложение снова открыто", "screen=" + window.preGame.CurrentScreen);
            MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Посмотреть")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var previewPlaying2 = await MainWindow.WaitFor(() => window.stage == Stage.Play && window.previewMode && !window.paused, TimeSpan.FromSeconds(8));
            checks.Assert(previewPlaying2, "второй показ пошёл", "stage=" + window.stage + ", paused=" + window.paused);
            window.stopPoseDemoFrame = StopPoseDemo.Pose();
            var poseEndedPreview = await MainWindow.WaitFor(() => !window.previewMode && window.preGame.CurrentScreen == PreGameScreen.PreviewDone,
                TimeSpan.FromSeconds(12)); // HoldSec позы из настройки с запасом (S101, T110ae4)
            checks.Assert(poseEndedPreview, "поза остановки остановила показ: «Показ закончен»",
                "показ=" + window.previewMode + ", screen=" + window.preGame.CurrentScreen);
            ui.AssertScreenFits("показ закончен", expectedTargets: 5); // шапка и «Танцевать», «К трекам» (T109t5e)
            window.stopPoseDemoFrame = null;
            var previewRows2 = AttemptHistory.Load(previewHistoryPath);
            checks.Assert(previewRows2.Count == 1 && previewRows2[0].Preview,
                "показ, остановленный позой, записан строкой preview",
                "строк=" + previewRows2.Count);

            // «К трекам» с «Показа закончен» ведёт в главное меню
            MainWindow.FindButtonByText(window.preGame.GestureRoot!, "К трекам")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu && window.stage == Stage.PreGame,
                "«К трекам» с «Показа закончен» ведёт в главное меню",
                "screen=" + window.preGame.CurrentScreen + ", stage=" + window.stage);
            checks.Assert(AttemptHistory.Load(previewHistoryPath).Count == 1,
                "уход с «Показа закончен» новых строк не пишет",
                "строк=" + AttemptHistory.Load(previewHistoryPath).Count);
        }
    }
}
