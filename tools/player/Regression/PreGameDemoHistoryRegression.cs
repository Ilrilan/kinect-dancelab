// Regression/PreGameDemoHistoryRegression.cs — сегмент «демонстрационная история и «Что
// потренировать»» прогона pregame (нарезка водителей регрессий, specs/player/architecture.md):
// попытка другой связки дополняет файл и список (9h), демонстрационная история построена
// и не трогает файл, листание ряда у края (9i), экран «Что потренировать» по демо-истории,
// строки-карточки вариантов, снимок без клиента модели (9k). Код перенесён слово в слово
// (T111f8sr); обращение к членам окна — через window, к журналу проверок — через checks,
// к проверкам интерфейса — через ui.

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Сегмент «демонстрационная история и «Что потренировать»»: попытка другой связки,
    /// демо-история без чтения файла истории, листание у края, рекомендации по правилам,
    /// строка-карточка варианта, клиент модели в снимке не запускался
    /// (S12, S147, S149, T103d2a, T103d2b, T109ld).</summary>
    internal sealed class PreGameDemoHistoryRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameDemoHistoryRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        private bool HasText(DependencyObject rootObject, string needle) => ui.HasText(rootObject, needle);

        

        private int CountText(DependencyObject rootObject, string needle) => ui.CountText(rootObject, needle);

        

        private string PagerState() => ui.PagerState();

        public void Run(string historyPath)
        {
                    // 9h: попытка другой связки дополняет файл и список в памяти, экран «История»
                    // дополняется строкой; строка-карточка открывает карточку записи попытки (S147)
                    var savedSeq9 = window.opts.Seq;
                    window.opts = window.opts.WithSeq("gLO_sBM_cAll_d13_mLO2_ch01"); // базовая связка 2 есть в наборе регрессии
                    window.attemptOpen = true;
                    window.lastScore = new AttemptScore(0.75, 0.66, 2, 0.8, 0.0);
                    window.soloBody.CoverageSum = 24.0;
                    window.soloBody.CoverageCount = 30;
                    window.AppendAttempt(done: true, sec: 60.0);
                    window.opts = window.opts.WithSeq(savedSeq9);
                    checks.Assert(AttemptHistory.Load(historyPath).Count == 3 && window.history.Count == 3,
                        "третья попытка дописана в файл и в список в памяти",
                        "файл=" + AttemptHistory.Load(historyPath).Count + ", память=" + window.history.Count);
                    window.shell.UpdateLayout();
                    checks.Assert(CountText(window.preGame.GestureRoot!, "Локинг · базовая связка 2 ·") == 1
                            && CountText(window.preGame.GestureRoot!, "Локинг · базовая связка 5 ·") == 2,
                        "экран «История» дополнился строкой новой попытки",
                        "св5=" + CountText(window.preGame.GestureRoot!, "Локинг · базовая связка 5 ·")
                        + ", св2=" + CountText(window.preGame.GestureRoot!, "Локинг · базовая связка 2 ·"));
                    // новые попытки сверху (S5, T103d2b): первая строка — самая свежая попытка
                    checks.Assert(window.preGame.HistoryRowTexts.Count > 0
                            && window.preGame.HistoryRowTexts[0].IndexOf("Локинг · базовая связка 2", StringComparison.Ordinal) >= 0,
                        "первая строка истории — самая свежая попытка",
                        "первая=" + (window.preGame.HistoryRowTexts.Count > 0 ? window.preGame.HistoryRowTexts[0] : "нет"));
                    var combo5RowIndex = -1;
                    for (var i = 0; i < window.preGame.HistoryRowTexts.Count; i++)
                    {
                        if (window.preGame.HistoryRowTexts[i].IndexOf("Локинг · базовая связка 5", StringComparison.Ordinal) >= 0)
                        {
                            combo5RowIndex = i;
                            break;
                        }
                    }

                    checks.Assert(combo5RowIndex >= 0 && combo5RowIndex < window.preGame.HistoryRowButtons.Count,
                        "строка-карточка связки 5 найдена на «Истории»",
                        "строк=" + window.preGame.HistoryRowTexts.Count.ToString(inv));
                    window.preGame.HistoryRowButtons[combo5RowIndex].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    window.shell.UpdateLayout();
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Record && window.cardSeq == window.opts.Seq,
                        "строка-карточка истории открывает карточку записи",
                        "экран=" + window.preGame.CurrentScreen + ", cardSeq=" + window.cardSeq);
                    window.preGame.Show(PreGameScreen.History); // назад к списку попыток
                    window.shell.UpdateLayout();

                    // 9i: демонстрационная история (S12, T103d2a): файл истории не читается и не
                    // меняется; файл временного хранилища — вместо рабочего, регрессия рабочий
                    // файл истории не трогает
                    var historyBytes9 = File.ReadAllBytes(historyPath);
                    var historyModified9 = File.GetLastWriteTimeUtc(historyPath);
                    window.historyFeature.demoHistory = true;
                    window.historyFeature.historyOwner = string.Empty; // смена признака — список перечитывается
                    window.EnsureHistory();
                    checks.Assert(window.history.Count >= 20, "демонстрационная история построена", "попыток=" + window.history.Count);
                    var demoHasBr = false;
                    var demoNotToday = true;
                    foreach (var demoAttempt in window.history)
                    {
                        demoHasBr |= demoAttempt.Style == "BR";
                        demoNotToday &= demoAttempt.T.ToLocalTime().Date != DateTime.Now.Date;
                    }

                    checks.Assert(demoHasBr && demoNotToday, "демонстрационная история — другой список, без сегодняшних попыток",
                        "брейк=" + demoHasBr + ", не сегодня=" + demoNotToday);
                    checks.Assert(File.ReadAllBytes(historyPath).SequenceEqual(historyBytes9)
                            && File.GetLastWriteTimeUtc(historyPath) == historyModified9,
                        "демонстрационная история не читает и не меняет файл истории",
                        "файл=" + historyPath);
                    window.shell.UpdateLayout(); // строки-карточки демо-истории применяются раскладкой
                    // страницы по пять (S147, рамка T110y3a): на первой странице — пять свежих
                    // попыток, «Брейк · базовая связка 2» среди них (вторая сверху)
                    checks.Assert(HasText(window.preGame.GestureRoot!, "Брейк · базовая связка 2"),
                        "экран «История» показывает демонстрационные попытки первой страницы",
                        "экран=" + window.preGame.CurrentScreen);
                    // листание у края ряда «Истории» (S149, T110y3a): рука за правым краем на
                    // высоте ряда (0,449 H) время удержания из настроек (T110ae4) — вторая
                    // страница; назад — за левый край
                    window.DriveGestures(window.GesturePointAt(1.06 * window.shell.ActualWidth, 0.449 * window.shell.ActualHeight), window.HoldTicks(1.5));
                    window.shell.UpdateLayout();
                    checks.Assert(window.preGame.HistoryPage == 1
                            && HasText(window.preGame.GestureRoot!, "Брейк · продвинутая связка 3"),
                        "рука за правым краем время удержания из настроек переворачивает «Историю» на вторую страницу",
                        "страница=" + window.preGame.HistoryPage.ToString(inv)
                        + ", экран=" + window.preGame.CurrentScreen
                        + ", " + PagerState());
                    window.DriveGestures(window.GesturePointAt(window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0), 15); // взвод
                    window.DriveGestures(window.GesturePointAt(-0.06 * window.shell.ActualWidth, 0.449 * window.shell.ActualHeight), window.HoldTicks(1.5));
                    window.shell.UpdateLayout();
                    checks.Assert(window.preGame.HistoryPage == 0, "рука за левым краем возвращает «Историю» на первую страницу",
                        "страница=" + window.preGame.HistoryPage.ToString(inv)
                        + ", " + PagerState());
                    window.shell.UpdateLayout();

                    // 9k: экран «Что потренировать» по демонстрационной истории (history,
                    // разделы 4 и 6, T103d2b; S147, T109ld): строк столько, сколько дали правила
                    // (не больше трёх), в строках названия вариантов, причины и числа; строка-карточка
                    // первого варианта открывает карточку записи; в состоянии снимка клиент модели
                    // не запускался
                    window.preGame.Show(PreGameScreen.Profile);
                    window.shell.UpdateLayout();
                    var nextUpTile = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Что потренировать");
                    checks.Assert(nextUpTile != null, "кнопка «Что потренировать» на «Профиле» найдена",
                        "screen=" + window.preGame.CurrentScreen);
                    nextUpTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    window.shell.UpdateLayout();
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.NextUp,
                        "«Что потренировать» открывает список вариантов", "экран=" + window.preGame.CurrentScreen);
                    ui.AssertScreenFits("что потренировать");
                    var expectedPicks = Recommendations.Build(window.history, window.danceRefs!, DateTime.Now);
                    checks.Assert(window.preGame.RecommendRowTexts.Count == expectedPicks.Count
                            && expectedPicks.Count > 0 && expectedPicks.Count <= 3,
                        "раздел «Что потренировать дальше» показывает столько строк, сколько дали правила",
                        "строк=" + window.preGame.RecommendRowTexts.Count + ", правилами=" + expectedPicks.Count);
                    var recommendRowsOk = true;
                    var recommendStyleFirst = true;
                    var recommendDetail = string.Empty;
                    foreach (var pick in expectedPicks)
                    {
                        var pickDance = window.FindDanceRef(pick.Seq);
                        var pickTitle = pickDance != null ? PreGameChrome.DanceRefTitle(pickDance) : pick.Seq;
                        // причина и числа — построителем продукта (T112z-g1): экран собирает строку
                        // теми же функциями (HistoryTexts.RecommendNumbersText), литерал набора с
                        // обычным пробелом перед «%» не замечает неразрывный пробел продукта
                        var pickReason = Recommendations.RecommendationReasonText(pick.Reason);
                        var pickNumbers = HistoryTexts.RecommendNumbersText(pick);
                        var rowText = window.preGame.RecommendRowTexts.FirstOrDefault(t =>
                            t.StartsWith(pickTitle + ":", StringComparison.Ordinal));
                        var rowOk = rowText != null
                            && rowText.IndexOf(pickReason, StringComparison.Ordinal) >= 0
                            && rowText.IndexOf(pickNumbers, StringComparison.Ordinal) >= 0;
                        // стиль первым в названии (labels, раздел 3, T103d2e):
                        // строка начинается с названия стиля и « · »
                        recommendStyleFirst &= pickDance == null || (rowText != null
                            && rowText.StartsWith(pickDance.GenreName + " · ", StringComparison.Ordinal));
                        recommendRowsOk &= rowOk;
                        recommendDetail += (rowOk ? "+" : "-") + pickTitle;
                        if (!rowOk)
                        {
                            // отказ печатает строку экрана и ожидаемый текст; неразрывный пробел
                            // U+00A0 показан как (#), расхождение пробелов видно в журнале
                            recommendDetail += " экран=«" + (rowText ?? "нет").Replace("\u00A0", "(#)")
                                + "», ждём=«" + (pickReason + ". " + pickNumbers).Replace("\u00A0", "(#)") + "»";
                        }
                        recommendDetail += "; ";
                    }

                    checks.Assert(recommendRowsOk, "в строках рекомендаций есть названия, причины и числа", recommendDetail);
                    checks.Assert(recommendStyleFirst, "в строках рекомендаций название начинается со стиля", recommendDetail);
                    checks.Assert(window.preGame.HeaderText == "Что потренировать",
                        "заголовок шапки называет экран", "header=" + window.preGame.HeaderText);
                    checks.Assert(window.advisor == null || (window.advisor.Status == AdvisorStatus.NotInstalled && !window.advisorEverOpened),
                        "в состоянии снимка клиент модели не запускался",
                        "статус=" + window.advisor?.Status.ToString() + ", запусков=" + window.advisorEverOpened);

                    // примечание по причине отказа модели (history, раздел 5, T103d2c):
                    // «Модель не установлена.» оставляет строку «Модель не установлена: совет
                    // составлен по правилам.», любая другая причина снимает примечание
                    checks.Assert(HistoryFeature.AdvisorFailNote("Модель не установлена.") == "Модель не установлена: совет составлен по правилам."
                            && HistoryFeature.AdvisorFailNote("Готовность не достигнута.") == string.Empty,
                        "примечание по причине отказа: не установлена остаётся, прочая снимается",
                        "не установлена=«" + HistoryFeature.AdvisorFailNote("Модель не установлена.") + "», прочая=«"
                            + HistoryFeature.AdvisorFailNote("Готовность не достигнута.") + "»");
                    var firstPickSeq = expectedPicks[0].Seq;
                    window.shell.UpdateLayout();
                    checks.Assert(window.preGame.NextUpRowButtons.Count > 0,
                        "строка-карточка первого варианта найдена", "строк=" + window.preGame.NextUpRowButtons.Count.ToString(inv));
                    window.preGame.NextUpRowButtons[0].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Record && window.cardSeq == firstPickSeq,
                        "строка-карточка варианта открывает карточку записи",
                        "экран=" + window.preGame.CurrentScreen + ", cardSeq=" + window.cardSeq + ", вариант=" + firstPickSeq);
                    window.preGame.Show(PreGameScreen.NextUp); // назад к вариантам

                    window.historyFeature.demoHistory = false;
                    window.historyFeature.historyOwner = string.Empty;
                    window.EnsureHistory();
                    checks.Assert(window.history.Count == 3, "после снимка история снова читается из файла",
                        "строк=" + window.history.Count);
        }
    }
}
