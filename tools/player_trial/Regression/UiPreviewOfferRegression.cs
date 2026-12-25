// Regression/UiPreviewOfferRegression.cs — сегмент «предложение показа и режим
// показа» прогона ui (T111f8sr, нарезка сценария прогона ui на сегменты,
// specs/player/trial-architecture.md): T109o2 (S106, trial-dance-flow.md):
// временный профиль с пустой историей, «Посмотреть» играет носитель без оценки,
// показ останавливают кнопка и поза остановки, «Танцевать» без сенсора даёт
// отсчёт, показ записан строкой с preview и итогом 0, повторный «Старт»
// предложения не открывает. Код перенесён слово в слово из UiRegression.cs
// (T111f5a1); обращение к членам окна — через window, к журналу проверок —
// через checks, к посадке экранов — через ui, к статическим помощникам окна —
// через MainWindow.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Сегмент «предложение показа и режим показа» прогона ui (T109o2):
    /// первый «Старт» карточки открывает предложение, «Посмотреть» и поза остановки
    /// завершают показ, «Показ закончен», строка истории с preview, повторный
    /// «Старт» предложения не открывает.</summary>
    internal sealed class UiPreviewOfferRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public UiPreviewOfferRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        public async Task Run()
        {
            // T109o2: предложение показа и режим показа (S106, trial-dance-flow.md): временный
            // профиль с пустой историей — первый «Старт» карточки открывает предложение;
            // «Посмотреть» играет носитель без оценки; показ останавливают кнопка и поза
            // остановки; «Показ закончен»: «Танцевать» без сенсора даёт отсчёт; показ записан
            // строкой с preview и итогом 0; повторный «Старт» предложения не открывает
            window.countdownBox.SelectedIndex = 0; // полный отсчёт попытки 3-2-1 после «Танцевать»
            var savedProfilesPathO2 = window.profilesPath;
            var savedProfilesO2 = window.profiles;
            var savedAppliedProfileIdO2 = window.appliedProfileId;
            var previewHistoryDir = Path.Combine(Path.GetTempPath(), "player_trial_regress_preview_history");
            var previewProfilesPath = Path.Combine(previewHistoryDir, "profiles.json");
            if (Directory.Exists(previewHistoryDir))
            {
                Directory.Delete(previewHistoryDir, true);
            }

            var previewProfile = UserProfile.Create("ПоказUi", "#7FD3FF", DateTime.UtcNow);
            ProfileStore.Save(previewProfilesPath, new ProfileStoreState(new List<UserProfile> { previewProfile }, previewProfile.Id));
            window.profilesPath = previewProfilesPath;
            window.profiles = ProfileStore.Load(previewProfilesPath);
            window.appliedProfileId = window.profiles.CurrentId;
            window.preGame.SetProfiles(window.profiles);
            window.historyOwner = string.Empty; // EnsureHistory при показе карточки читает историю нового профиля
            window.previewOfferShownSeq = null; // предложение ещё не показывали (поля окна от прежних шагов)
            if (window.catalog.Count == 0)
            {
                // регрессия ui идёт без --ui game: каталог игры при старте окна не загружался,
                // OpenRecord по пустому каталогу молча не открывает карточку (находка T109lk)
                window.catalog = RecordCatalog.LoadGame(Path.Combine(MainWindow.RepoRoot(), "specs", "player"));
            }
            var previewHistoryPath = Path.Combine(previewHistoryDir, "history", window.profiles.CurrentId + ".jsonl");
            try
            {
                window.userInput.Submit(new FlowCommand(CommandKind.ToTracks, null, FlowSource.Pointer)); // из игры в библиотеку командой «К трекам» (C0): автомат уходит на экраны до игры, прерванной попытки нет
                window.OpenRecord(window.opts.Seq);
                window.shell.UpdateLayout();
                checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Record, "карточка записи открыта для показа",
                    "screen=" + window.preGame.CurrentScreen);
                // носитель открыт до «Старта» карточки (долг доказательства A3, B7e): паузу за экраном
                // показа ставит обработчик нажатия, и журнал шага не зависит от времени открытия носителя
                var offerOpened = await MainWindow.WaitFor(() => window.mediaOk, TimeSpan.FromSeconds(15));
                checks.Assert(offerOpened, "носитель открыт до первого «Старта» карточки",
                    offerOpened ? "mediaOk=True" : "таймаут 15 с, mediaOk=False");
                var offerStartButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Старт");
                checks.Assert(offerStartButton != null, "«Старт» карточки найден перед предложением показа",
                    "кнопка=" + (offerStartButton != null));
                if (offerStartButton != null) // без кнопки сценарий падал NullReferenceException (T109lk)
                {
                    offerStartButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                }
                window.shell.UpdateLayout();
                checks.Assert(window.preGame.CurrentScreen == PreGameScreen.PreviewOffer && window.preGame.PreviewOfferRoot != null,
                    "первый «Старт» карточки открывает предложение показа",
                    "screen=" + window.preGame.CurrentScreen + ", Root=" + (window.preGame.PreviewOfferRoot != null));
                checks.Assert(MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Посмотреть") != null
                        && MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Сразу танцевать") != null,
                    "ряд 2 предложения: «Посмотреть» и «Сразу танцевать»",
                    "screen=" + window.preGame.CurrentScreen);
                checks.Assert(window.preGame.HeaderText == "Показ", "шапка предложения называет экран",
                    "header=" + window.preGame.HeaderText);

                // покачивание головы («нет») с предложения ведёт на карточку записи, как
                // «‹ Назад» (S106, T109zg); уход с экрана закрывает предложение за запуск
                // окна — для «Посмотреть» ниже предложение открывают повторным «Стартом»
                window.OnGestureShake();
                checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Record && window.stage == Stage.PreGame,
                    "покачивание на предложении ведёт на карточку записи",
                    "screen=" + window.preGame.CurrentScreen + ", stage=" + window.stage);
                window.previewOfferShownSeq = null;
                var offerOpenedAgain = await MainWindow.WaitFor(() => window.mediaOk, TimeSpan.FromSeconds(15)); // первый «Старт» перезагрузил носитель (B7e)
                checks.Assert(offerOpenedAgain, "носитель открыт до повторного «Старта» после покачивания",
                    offerOpenedAgain ? "mediaOk=True" : "таймаут 15 с, mediaOk=False");
                var offerStartButtonAgain = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Старт");
                checks.Assert(offerStartButtonAgain != null, "«Старт» карточки найден после возврата с предложения",
                    "кнопка=" + (offerStartButtonAgain != null));
                offerStartButtonAgain!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                window.shell.UpdateLayout();
                checks.Assert(window.preGame.CurrentScreen == PreGameScreen.PreviewOffer,
                    "повторный «Старт» после покачивания снова открывает предложение",
                    "screen=" + window.preGame.CurrentScreen);

                // «Посмотреть»: ступень Play в режиме показа — носитель с нуля, надпись и кнопка
                var watchButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Посмотреть");
                checks.Assert(watchButton != null, "кнопка «Посмотреть» найдена на предложении",
                    "кнопка=" + (watchButton != null));
                watchButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var previewPlaying = await MainWindow.WaitFor(() => window.stage == Stage.Play && window.previewMode && !window.paused, TimeSpan.FromSeconds(8));
                checks.Assert(previewPlaying, "«Посмотреть» открыл режим показа: носитель идёт",
                    "stage=" + window.stage + ", показ=" + window.previewMode + ", paused=" + window.paused);
                checks.Assert(window.game.PreviewRoot.Visibility == Visibility.Visible, "надпись «Показ» показана",
                    "Root=" + window.game.PreviewRoot.Visibility);
                var previewStopButton = MainWindow.FindButtonByText(window.game.Bottom, "Остановить показ");
                checks.Assert(previewStopButton != null, "кнопка «Остановить показ» в нижней полосе HUD",
                    "кнопка=" + (previewStopButton != null));
                checks.Assert(window.lastScore == null, "оценка в показе не считается", "score=" + (window.lastScore != null));
                await Task.Delay(1200);
                checks.Assert(!window.paused && window.media.Position.TotalSeconds > 0.5,
                    "показ идёт с нуля и уходит с нуля", "paused=" + window.paused + ", pos=" + window.Pos() + "s");

                // кнопка «Остановить показ» — конец показа
                previewStopButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                window.shell.UpdateLayout();
                checks.Assert(!window.previewMode && window.preGame.CurrentScreen == PreGameScreen.PreviewDone && window.stage == Stage.PreGame,
                    "кнопка остановила показ: открыт экран «Показ закончен»",
                    "показ=" + window.previewMode + ", screen=" + window.preGame.CurrentScreen + ", stage=" + window.stage);
                checks.Assert(window.game.PreviewRoot.Visibility == Visibility.Collapsed, "надпись «Показ» скрыта после конца показа",
                    "Root=" + window.game.PreviewRoot.Visibility);
                checks.Assert(MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Танцевать") != null
                        && MainWindow.FindButtonByText(window.preGame.GestureRoot!, "К трекам") != null,
                    "ряд 2 «Показа закончен»: «Танцевать» и «К трекам»",
                    "screen=" + window.preGame.CurrentScreen);
                ui.AssertScreenFits("показ закончен", expectedTargets: 5); // шапка и «Танцевать», «К трекам» (T109t5e)
                var previewRows = TrialHistory.Load(previewHistoryPath);
                checks.Assert(previewRows.Count == 1 && previewRows[0].Preview && previewRows[0].Total01 == 0.0,
                    "показ записан строкой preview с итогом 0",
                    "строк=" + previewRows.Count + (previewRows.Count > 0
                        ? ", preview=" + previewRows[0].Preview
                            + ", total=" + previewRows[0].Total01.ToString("0.###", inv)
                        : string.Empty));

                // «Танцевать» с «Показа закончен»: без сенсора — сразу отсчёт попытки (S106)
                var danceNowButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Танцевать");
                checks.Assert(danceNowButton != null, "кнопка «Танцевать» найдена на «Показе закончен»",
                    "кнопка=" + (danceNowButton != null));
                danceNowButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                checks.Assert(window.stage == Stage.Play && window.countdownRemaining > 0 && !window.previewMode,
                    "«Танцевать» начал попытку с отсчётом (без сенсора ожидания нет)",
                    "stage=" + window.stage + ", осталось=" + window.countdownRemaining.ToString(inv)
                    + ", показ=" + window.previewMode);
                var attemptStarted = await MainWindow.WaitFor(() => !window.paused, TimeSpan.FromSeconds(8));
                checks.Assert(attemptStarted && window.media.Position.TotalSeconds < 1.0,
                    "попытка после «Танцевать» стартовала с нуля", "paused=" + window.paused + ", pos=" + window.Pos() + "s");

                // уход до трети танца строки попытки не пишет: история только с показом
                window.userInput.Submit(new FlowCommand(CommandKind.ToTracks, null, FlowSource.Pointer)); // уход из попытки командой «К трекам» (C0)
                checks.Assert(TrialHistory.Load(previewHistoryPath).Count == 1,
                    "прерванная до трети попытка строки не добавила",
                    "строк=" + TrialHistory.Load(previewHistoryPath).Count);

                // повторный «Старт» предложения не открывает (строка с preview в истории)
                window.OpenRecord(window.opts.Seq);
                var repeatOpened = await MainWindow.WaitFor(() => window.mediaOk, TimeSpan.FromSeconds(15)); // B7e
                checks.Assert(repeatOpened, "носитель открыт до повторного «Старта» без предложения",
                    repeatOpened ? "mediaOk=True" : "таймаут 15 с, mediaOk=False");
                var repeatStartButton = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Старт");
                checks.Assert(repeatStartButton != null, "«Старт» карточки найден для повтора",
                    "кнопка=" + (repeatStartButton != null));
                repeatStartButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(300);
                checks.Assert(window.preGame.CurrentScreen != PreGameScreen.PreviewOffer && window.stage == Stage.Play && window.countdownRemaining > 0,
                    "повторный «Старт» предложения не открывает",
                    "screen=" + window.preGame.CurrentScreen + ", осталось=" + window.countdownRemaining.ToString(inv));

                // поза остановки останавливает показ: фикстура — файл истории временного
                // профиля очищается и отметка предложения снимается, показ доступен снова
                File.Delete(previewHistoryPath);
                window.historyOwner = string.Empty;
                window.previewOfferShownSeq = null;
                window.BackToLibrary();
                window.OpenRecord(window.opts.Seq);
                window.shell.UpdateLayout();
                var offerOpened2 = await MainWindow.WaitFor(() => window.mediaOk, TimeSpan.FromSeconds(15)); // B7e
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
                var previewRows2 = TrialHistory.Load(previewHistoryPath);
                checks.Assert(previewRows2.Count == 1 && previewRows2[0].Preview,
                    "показ, остановленный позой, записан строкой preview",
                    "строк=" + previewRows2.Count);

                // «К трекам» с «Показа закончен» ведёт в главное меню
                MainWindow.FindButtonByText(window.preGame.GestureRoot!, "К трекам")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu && window.stage == Stage.PreGame,
                    "«К трекам» с «Показа закончен» ведёт в главное меню",
                    "screen=" + window.preGame.CurrentScreen + ", stage=" + window.stage);
                checks.Assert(TrialHistory.Load(previewHistoryPath).Count == 1,
                    "уход с «Показа закончен» новых строк не пишет",
                    "строк=" + TrialHistory.Load(previewHistoryPath).Count);
            }
            finally
            {
                window.profilesPath = savedProfilesPathO2;
                window.profiles = savedProfilesO2;
                window.appliedProfileId = savedAppliedProfileIdO2;
                window.preGame.SetProfiles(window.profiles);
                window.historyOwner = string.Empty;
                window.countdownBox.SelectedIndex = 2; // ступень «Отсчёт» возвращена
                if (window.mediaOk && window.paused)
                {
                    window.TogglePlay(); // блок ушёл с паузой («К трекам» и концы показа): вернуть игру для шага F4
                }
            }
        }
    }
}
