// Regression/UiCountdownRestartRegression.cs — сегмент «„Сначала“ (R) во время отсчёта»
// прогона ui (T111f8sr, нарезка сценария прогона ui на сегменты, specs/player/architecture.md):
// T109m5: «Сначала» во время отсчёта «Приготовиться» перезапускает отсчёт попытки,
// тики прежнего отсчёта не долетают, попытка в истории дописывается одной строкой;
// R во время отсчёта попытки перезапускает отсчёт с трёх. Код перенесён слово в слово
// из UiRegression.cs (T111f5a1); обращение к членам окна — через window, к журналу
// проверок — через checks, к статическим помощникам окна — через MainWindow.
// T112w-a: обе проверки времени носителя ждут факт через MediaPositionWait, а не
// фиксированную паузу; T112w-a2: окно контроля только при достигнутом факте, в строке
// отказа ожидания причина (порог, откат, повторная пауза); T112w-p: в строке отказа
// «порог не достигнут» печатаются и максимум, и последнее чтение позиции.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Сегмент «„Сначала“ (R) во время отсчёта» прогона ui (T109m5):
    /// рестарт в отсчёте «Приготовиться» и в отсчёте попытки, история дописывается
    /// одной строкой.</summary>
    internal sealed class UiCountdownRestartRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public UiCountdownRestartRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        // посадка носителя перед позой — локальная функция корня прогона, её зовут
        // и остаток: приходит делегатом параметром Run
        public async Task Run(Func<string, double, Task> StopPoseRunwayAsync)
        {
            // T109m5: «Сначала» (R) во время отсчёта «Приготовиться» перезапускает отсчёт
            // попытки: трек стоит на нуле, идёт полный отсчёт 3-2-1 (ступень «Отсчёт» — 3),
            // по конце — пуск с нуля ровно один; тики прежнего отсчёта не долетают, попытка
            // в истории дописывается одной строкой. Профиль и оценка временные — как в
            // шаге 9 pregame (T103c): без сенсора попытку в ходу поднимает только регрессия
            var savedProfilesPathUi = window.Profiles.profilesPath;
            var savedProfilesUi = window.profiles;
            var savedAppliedProfileIdUi = window.Profiles.appliedProfileId;
            var uiHistoryDir = Path.Combine(Path.GetTempPath(), "player_trial_regress_ui_history");
            var uiProfilesPath = Path.Combine(uiHistoryDir, "profiles.json");
            if (Directory.Exists(uiHistoryDir))
            {
                Directory.Delete(uiHistoryDir, true);
            }

            var uiProfile = UserProfile.Create("ИсторияUi", "#7FD3FF", DateTime.UtcNow);
            ProfileStore.Save(uiProfilesPath, new ProfileStoreState(new List<UserProfile> { uiProfile }, uiProfile.Id));
            window.Profiles.profilesPath = uiProfilesPath;
            window.profiles = ProfileStore.Load(uiProfilesPath);
            window.Profiles.appliedProfileId = window.profiles.CurrentId;
            window.preGame.SetProfiles(window.profiles);
            var uiHistoryPath = Path.Combine(uiHistoryDir, "history", window.profiles.CurrentId + ".jsonl");
            window.debugPanel.CountdownBox.SelectedIndex = 0; // полный отсчёт попытки 3-2-1
            // попытка с трети танка плюс 0,1 (T109li): прерванная пишется только с трети танца
            // (history, раздел 2), а с половины при 1.5 у удержания из настройки нет
            // запаса до конца видео; на ступени 1.0 от трети поза срабатывает к 6,4 с —
            // до конца записи 7 с
            await StopPoseRunwayAsync("R в отсчёте", window.TrackDurationSec() / 3.0 + 0.1);
            window.attemptOpen = true;
            window.lastScore = new AttemptScore(0.75, 0.72, 3, 0.8, 0.0); // оценка задана руками (--no-sensor)
            window.soloBody.CoverageSum = 24.0;
            window.soloBody.CoverageCount = 30;
            window.stopPoseDemoFrame = StopPoseDemo.Pose();
            var uiPoseFired = await MainWindow.WaitFor(() => window.paused && window.stopPoseRollback, TimeSpan.FromSeconds(10));
            window.debugPanel.SpeedSlider.Value = 1.5; // ступень для шагов после позы (см. StopPoseRunwayAsync)
            checks.Assert(uiPoseFired, "поза остановки ставит паузу с откатом перед R в отсчёте",
                "paused=" + window.paused + ", откат=" + window.stopPoseRollback);
            var uiPoseClock = window.attemptFeature.StopPoseStartClock;
            var resumeButtonUi = MainWindow.FindButtonByText(window.game.PauseMenuRoot!, "Продолжить");
            resumeButtonUi!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // отсчёт «Приготовиться»
            await Task.Delay(300);
            checks.Assert(window.resumeCountdown && window.countdownRemaining > 0,
                "идёт отсчёт «Приготовиться» перед R",
                "осталось=" + window.countdownRemaining.ToString(inv) + ", пригот=" + window.resumeCountdown);
            window.SendKey(Key.R); // «Сначала» во время отсчёта «Приготовиться» (T109m5)
            window.stopPoseDemoFrame = null;
            await Task.Delay(300);
            checks.Assert(!window.resumeCountdown && window.countdownRemaining == 3,
                "R во время отсчёта «Приготовиться» даёт отсчёт попытки с трёх",
                "осталось=" + window.countdownRemaining.ToString(inv) + ", пригот=" + window.resumeCountdown);
            checks.Assert(window.game.PrepareTextElement.Visibility == Visibility.Collapsed,
                "надпись «Приготовиться» снята после R",
                "видимость=" + window.game.PrepareTextElement.Visibility);
            checks.Assert(window.paused && window.media.Position.TotalSeconds <= 0.5,
                "трек стоит на нуле во время перезапущенного отсчёта",
                "paused=" + window.paused + ", pos=" + window.Pos() + "s");
            if (window.viewsFeature.ViewCount == 2 && window.carrierState.Media2Ok)
            {
                // «Сначала» во время отсчёта ведёт оба носителя (T109zb): второй тоже на нуле и стоит
                checks.Assert(window.paused && window.media2.Position.TotalSeconds <= 0.5,
                    "второй вид стоит на нуле во время перезапущенного отсчёта",
                    "paused=" + window.paused + ", pos2=" + window.media2.Position.TotalSeconds.ToString("0.000", inv) + "s");
            }

            var uiRestarted = await MainWindow.WaitFor(() => !window.paused, TimeSpan.FromSeconds(8));
            checks.Assert(uiRestarted, "после перезапущенного отсчёта попытка стартовала", "paused=" + window.paused);
            checks.Assert(window.media.Position.TotalSeconds < 1.0, "попытка стартовала с нуля", "pos=" + window.Pos() + "s");
            if (window.viewsFeature.ViewCount == 2 && window.carrierState.Media2Ok)
            {
                checks.Assert(window.media2.Position.TotalSeconds < 1.0,
                    "после отсчёта оба вида стартовали с нуля",
                    "pos2=" + window.media2.Position.TotalSeconds.ToString("0.000", inv) + "s");
            }
            // ожидание факта вместо фиксированной паузы (T112w-a, смена regression-waits-change);
            // откат и повторная пауза во время ожидания замечает помощник (T112w-a2)
            var uiGrew = await MediaPositionWait.Until(window, MediaPositionFactKind.Threshold, 0.5, TimeSpan.FromSeconds(8), () => !window.paused);
            checks.Assert(uiGrew.Achieved,
                "носитель ушёл с нуля: позиция доросла до 0,5 с не дольше чем за 8 с",
                (uiGrew.Achieved
                    ? "pos=" + window.Pos() + "s"
                    : uiGrew.RolledBack
                        ? "откат: макс=" + uiGrew.PrevPosition.ToString("0.000", inv)
                            + "s, pos=" + uiGrew.Position.ToString("0.000", inv) + "s"
                        : (uiGrew.PausedAgain ? "повторная пауза: " : "порог не достигнут: ")
                            + "макс=" + uiGrew.PrevPosition.ToString("0.000", inv)
                            + "s, pos=" + uiGrew.Position.ToString("0.000", inv) + "s")
                + ", paused=" + window.paused
                + ", ожидание=" + uiGrew.Elapsed.TotalSeconds.ToString("0.00", inv) + "s");
            if (uiGrew.Achieved)
            {
                await Task.Delay(1500); // окно контроля от момента зафиксированного факта
                var uiPosAfterStart = window.media.Position.TotalSeconds;
                checks.Assert(uiPosAfterStart - uiGrew.Position >= 0.5,
                    "повторного рестарта нет: за окно контроля 1,5 с носитель вырос не меньше чем на 0,5 с",
                    "pos=" + uiGrew.Position.ToString("0.000", inv) + "s, стало=" + uiPosAfterStart.ToString("0.000", inv)
                    + "s, paused=" + window.paused
                    + ", ожидание=" + uiGrew.Elapsed.TotalSeconds.ToString("0.00", inv) + "s");
            }
            var uiHistoryLines = AttemptHistory.Load(uiHistoryPath).Count;
            checks.Assert(uiHistoryLines == 1,
                "в истории одна новая попытка (устаревший тик не дописал вторую)",
                "строк=" + uiHistoryLines.ToString(inv)
                + ", clock прерванной=" + uiPoseClock.ToString("0.000", inv));

            // T109m5: R во время отсчёта попытки перезапускает отсчёт с трёх
            var startButtonUi = MainWindow.FindButtonByText(window.game.Bottom, "Старт");
            checks.Assert(startButtonUi != null, "кнопка «Старт» попытки в нижней полосе найдена",
                "кнопка=" + (startButtonUi != null));
            startButtonUi!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // отсчёт попытки (S14)
            await Task.Delay(300);
            checks.Assert(window.paused && window.countdownRemaining == 3 && !window.resumeCountdown,
                "«Старт» дал отсчёт попытки с трёх",
                "paused=" + window.paused + ", осталось=" + window.countdownRemaining.ToString(inv));
            window.SendKey(Key.R); // «Сначала» во время отсчёта попытки (T109m5)
            await Task.Delay(300);
            checks.Assert(window.countdownRemaining == 3 && !window.resumeCountdown,
                "R во время отсчёта попытки перезапускает отсчёт с трёх",
                "осталось=" + window.countdownRemaining.ToString(inv) + ", пригот=" + window.resumeCountdown);
            var uiRestarted2 = await MainWindow.WaitFor(() => !window.paused, TimeSpan.FromSeconds(8));
            checks.Assert(uiRestarted2, "после R в отсчёте попытки попытка стартовала с нуля", "paused=" + window.paused);
            // то же ожидание факта и окно контроля (T112w-a); откат и повторная пауза —
            // T112w-a2, часть окна только при достигнутом факте
            var uiGrew2 = await MediaPositionWait.Until(window, MediaPositionFactKind.Threshold, 0.5, TimeSpan.FromSeconds(8), () => !window.paused);
            checks.Assert(uiGrew2.Achieved,
                "после R в отсчёте попытки носитель ушёл с нуля: позиция доросла до 0,5 с не дольше чем за 8 с",
                (uiGrew2.Achieved
                    ? "pos=" + window.Pos() + "s"
                    : uiGrew2.RolledBack
                        ? "откат: макс=" + uiGrew2.PrevPosition.ToString("0.000", inv)
                            + "s, pos=" + uiGrew2.Position.ToString("0.000", inv) + "s"
                        : (uiGrew2.PausedAgain ? "повторная пауза: " : "порог не достигнут: ")
                            + "макс=" + uiGrew2.PrevPosition.ToString("0.000", inv)
                            + "s, pos=" + uiGrew2.Position.ToString("0.000", inv) + "s")
                + ", paused=" + window.paused
                + ", ожидание=" + uiGrew2.Elapsed.TotalSeconds.ToString("0.00", inv) + "s");
            if (uiGrew2.Achieved)
            {
                await Task.Delay(1500); // окно контроля от момента зафиксированного факта
                var uiPosAfterR = window.media.Position.TotalSeconds;
                checks.Assert(uiPosAfterR - uiGrew2.Position >= 0.5,
                    "после R в отсчёте попытки повторного рестарта нет: за окно контроля 1,5 с носитель вырос не меньше чем на 0,5 с",
                    "pos=" + uiGrew2.Position.ToString("0.000", inv) + "s, стало=" + uiPosAfterR.ToString("0.000", inv)
                    + "s, paused=" + window.paused
                    + ", ожидание=" + uiGrew2.Elapsed.TotalSeconds.ToString("0.00", inv) + "s");
            }
            checks.Assert(AttemptHistory.Load(uiHistoryPath).Count == 1,
                "история не дополнена рестартом в отсчёте попытки",
                "строк=" + AttemptHistory.Load(uiHistoryPath).Count.ToString(inv));
            window.Profiles.profilesPath = savedProfilesPathUi; // восстановление профиля и ступени «Отсчёт»
            window.profiles = savedProfilesUi;
            window.Profiles.appliedProfileId = savedAppliedProfileIdUi;
            window.preGame.SetProfiles(window.profiles);
            window.debugPanel.CountdownBox.SelectedIndex = 2;
        }
    }
}
