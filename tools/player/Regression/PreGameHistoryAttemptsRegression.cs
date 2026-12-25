// Regression/PreGameHistoryAttemptsRegression.cs — сегмент «строки истории попыток» прогона
// pregame (нарезка водителей регрессий, specs/player/architecture.md): финиш тем же
// путём, что конец трека (9a), рестарт после записи строки (9b), выход до трети танца
// строки не даёт (9c), прерванная после трети записана неоконченной (9d), карточка записи
// после попыток (9f), экран «История» и «Мерки» (9g). Код перенесён слово в слово (T111f8sr);
// обращение к членам окна — через window, к журналу проверок — через checks,
// к проверкам интерфейса — через ui.

using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Сегмент «строки истории попыток»: оконченная попытка одной строкой, рестарт,
    /// выходы до и после трети танца, карточка записи после попыток, экран «История» с «Мерками»
    /// (trial-history, раздел 2, T103c; S145, S147).</summary>
    internal sealed class PreGameHistoryAttemptsRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameHistoryAttemptsRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        private int CountText(DependencyObject rootObject, string needle) => ui.CountText(rootObject, needle);

        public async Task Run(string historyPath)
        {
                    // 9a: оконченная попытка: финиш тем же путём, что конец трека, одна строка done=true
                    window.attemptOpen = true;
                    window.lastScore = new AttemptScore(0.75, 0.72, 3, 0.8, 0.0);
                    window.soloBody.CoverageSum = 24.0;
                    window.soloBody.CoverageCount = 30;
                    if (window.carrierState.MediaOk && !window.paused)
                    {
                        window.media.Pause();
                        window.Checks.StagePlay(PlaySteps.Paused);
                        window.UpdatePlayButton();
                    }

                    window.attemptFeature.FinishPlayback(); // драйвер 9a: метод фичи напрямую — событие на ступени PreGame строки не имеет (T111f3b4)
                    window.Checks.StagePlay(PlaySteps.Final); // шаг итога ставит проверка: вход шаг не пишет (B7d)
                    var finished = AttemptHistory.Load(historyPath);
                    checks.Say("шаг=история-финиш строк=" + finished.Count + (finished.Count > 0
                        ? " done=" + finished[0].Done
                            + " total=" + finished[0].Total01.ToString("0.###", inv)
                            + " errors=" + finished[0].Errors
                            + " speed=" + finished[0].Speed.ToString("0.###", inv)
                        : string.Empty));
                    checks.Assert(finished.Count == 1 && finished[0].Done && finished[0].Seq == window.opts.Seq
                            && Math.Abs(finished[0].Total01 - 0.72) < 1e-9 && finished[0].Errors == 3
                            && Math.Abs(finished[0].Speed - window.speedFactor) < 1e-9,
                        "оконченная попытка записана одной строкой",
                        "строк=" + finished.Count + (finished.Count > 0
                            ? ", done=" + finished[0].Done
                                + ", total=" + finished[0].Total01.ToString("0.###", inv)
                                + ", errors=" + finished[0].Errors
                                + ", speed=" + finished[0].Speed.ToString("0.###", inv)
                                + " против " + window.speedFactor.ToString("0.###", inv)
                            : string.Empty));
                    checks.Assert(finished.Count == 1 && Math.Abs(finished[0].Coverage01 - 0.8) < 1e-9,
                        "покрытие попытки — среднее за трек",
                        "coverage=" + (finished.Count > 0 ? finished[0].Coverage01.ToString("0.###", inv) : "?"));

                    // 9b: рестарт после оконченной строки не добавляет: запись погасила attemptOpen
                    window.RestartFromZero();
                    window.Checks.StagePlay(PlaySteps.Playing); // шаг после рестарта ставит проверка: вход шаг не пишет (B7d)
                    checks.Assert(AttemptHistory.Load(historyPath).Count == 1, "рестарт после записи строки не добавляет",
                        "строк=" + AttemptHistory.Load(historyPath).Count);

                    // 9c: уход в библиотеку до трети танца строки не даёт
                    if (window.carrierState.MediaOk && !window.paused)
                    {
                        window.media.Pause();
                        window.Checks.StagePlay(PlaySteps.Paused);
                        window.UpdatePlayButton();
                    }

                    window.attemptOpen = true;
                    window.lastScore = new AttemptScore(0.75, 0.72, 3, 0.8, 0.0);
                    window.soloBody.CoverageSum = 24.0;
                    window.soloBody.CoverageCount = 30;
                    window.media.Position = TimeSpan.Zero;
                    var clockBeforeExit = window.ClockSeconds();
                    var danceSec = window.TrackDurationSec();
                    checks.Say("шаг=история-выход clock=" + clockBeforeExit.ToString("0.00", inv)
                        + " танец=" + danceSec.ToString("0.00", inv)
                        + " треть=" + (danceSec / 3.0).ToString("0.00", inv));
                    window.BackToLibrary();
                    checks.Assert(AttemptHistory.Load(historyPath).Count == 1, "выход до трети танца строки не даёт",
                        "clock=" + clockBeforeExit.ToString("0.00", inv)
                        + ", строк=" + AttemptHistory.Load(historyPath).Count);

                    // 9d: уход в библиотеку не меньше трети — строка done=false, sec не меньше трети
                    window.attemptOpen = true;
                    window.lastScore = new AttemptScore(0.75, 0.72, 3, 0.8, 0.0);
                    window.soloBody.CoverageSum = 24.0;
                    window.soloBody.CoverageCount = 30;
                    window.media.Position = TimeSpan.FromSeconds(danceSec / 2.0);
                    var seeked = await MainWindow.WaitFor(() => window.ClockSeconds() >= danceSec / 3.0, TimeSpan.FromSeconds(3));
                    checks.Assert(seeked, "носитель перемотан дальше трети танца",
                        "clock=" + window.ClockSeconds().ToString("0.00", inv)
                        + ", треть=" + (danceSec / 3.0).ToString("0.00", inv));
                    window.BackToLibrary();
                    var interrupted = AttemptHistory.Load(historyPath);
                    checks.Assert(interrupted.Count == 2 && !interrupted[1].Done && interrupted[1].Sec >= danceSec / 3.0 - 0.001,
                        "прерванная после трети записана неоконченной",
                        "строк=" + interrupted.Count + (interrupted.Count > 1
                            ? ", done=" + interrupted[1].Done
                                + ", sec=" + interrupted[1].Sec.ToString("0.00", inv)
                                + ", треть=" + (danceSec / 3.0).ToString("0.00", inv)
                            : string.Empty));

                    // 9f: карточка записи (S145, T109lg) после записанных попыток: строка состояния
                    // называет запись и сложность, «Ракурс ›» ряда 1 и «Старт» ряда 2 на месте;
                    // строка попыток с карточки убрана по S145, попытки читает экран «История» (S147)
                    window.EnsureHistory(); // история читается при первом показе карточки записи
                    checks.Assert(window.history.Count == 2, "история профиля прочитана при первом показе карточки",
                        "строк=" + window.history.Count);
                    window.OpenRecord(window.opts.Seq);
                    window.shell.UpdateLayout();
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Record
                        && window.preGame.RecordStatusText.Contains("Связка 5")
                        && window.preGame.RecordStatusText.Contains("Сложность")
                        && MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Ракурс ›") != null
                        && MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Старт") != null,
                        "карточка записи после попыток открыта: строка состояния называет запись и сложность, «Ракурс ›» и «Старт» на месте",
                        "screen=" + window.preGame.CurrentScreen + ", состояние=" + window.preGame.RecordStatusText);

                    // 9g: экран «История» (S147, T109ld): строки-карточки попыток, строк столько же,
                    // сколько попыток; «История» открывается плиткой «Профиля»; по дороге проверяется
                    // «Мерки»: таблица мерок, целей нет, кроме шапки
                    window.preGame.Show(PreGameScreen.Profile);
                    window.shell.UpdateLayout();
                    ui.AssertScreenFits("профиль");
                    var measuresTile = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Мерки");
                    checks.Assert(measuresTile != null, "кнопка «Мерки» на «Профиле» найдена",
                        "screen=" + window.preGame.CurrentScreen);
                    measuresTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    window.shell.UpdateLayout();
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Measures,
                        "«Мерки» открывает таблицу мерок", "screen=" + window.preGame.CurrentScreen);
                    ui.AssertScreenFits("мерки");
                    // целей нет, кроме шапки (S147): живой путь «Профиль» — «Мерки» чистит ряды
                    // (дефект критика T109ld2: плитки «Профиля» оставались целями жеста);
                    // профиль сценария носит имя «История», как плитка ряда 2, поэтому среди
                    // двух целей имя плашки носит ровно одна цель шапки (ProfilePlateText)
var measuresTargets = window.CollectGestureTargets(window.preGame.GestureRoot!);
checks.Assert(measuresTargets.Count == 3
&& MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Танцевать") == null
&& MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Изменить") == null
&& MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Удалить") == null
&& MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Что потренировать") == null
&& measuresTargets.Count(t => t.Element is Button plateButton
&& MainWindow.ButtonContentText(plateButton) == window.preGame.ProfilePlateText) == 1,
"на «Мерках» целей жеста три шапки («Нет», «‹ Профиль», плашка профиля), плиток «Профиля» среди них нет",
                        "целей=" + measuresTargets.Count.ToString(inv)
                        + ", плашка=" + window.preGame.ProfilePlateText
                        + ", screen=" + window.preGame.CurrentScreen);
                    var measuresBack = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "‹ Профиль");
                    checks.Assert(measuresBack != null, "«‹ Профиль» шапки найдена на «Мерках»",
                        "screen=" + window.preGame.CurrentScreen);
                    measuresBack!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Profile,
                        "«‹ Профиль» возвращается на «Профиль»", "screen=" + window.preGame.CurrentScreen);
                    var historyTile = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "История");
                    checks.Assert(historyTile != null, "кнопка «История» на «Профиле» найдена",
                        "screen=" + window.preGame.CurrentScreen);
                    historyTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    window.shell.UpdateLayout();
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.History,
                        "«История» открывает список попыток", "экран=" + window.preGame.CurrentScreen);
                    ui.AssertScreenFits("история");
                    checks.Assert(CountText(window.preGame.GestureRoot!, "Локинг · базовая связка 5 ·") == 2,
                        "в списке истории строк столько же, сколько попыток",
                        "строк=" + CountText(window.preGame.GestureRoot!, "Локинг · базовая связка 5 ·") + " из 2");
                    // стиль первым в названии строки (trial-labels, раздел 3, T103d2e):
                    // между временем и ступенью стоит название стиля (« · Локинг · базовая связка 5 · »)
                    checks.Assert(CountText(window.preGame.GestureRoot!, " · Локинг · базовая связка 5 · ") == 2,
                        "в строке списка стиль стоит первым в названии",
                        "строк=" + CountText(window.preGame.GestureRoot!, " · Локинг · базовая связка 5 · ") + " из 2");
        }
    }
}
