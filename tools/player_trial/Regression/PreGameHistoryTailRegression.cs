// Regression/PreGameHistoryTailRegression.cs — сегмент «хвост серии истории» прогона pregame
// (нарезка водителей регрессий, specs/player/trial-architecture.md): пустая история даёт
// «стиль ещё не пробовали» и раздел без вариантов (9l), живая проверка модели по
// --live-advisor одним запросом до 150 секунд (10), подтверждение удаления говорит про
// историю, удаление профиля удаляет файл истории (9e). Код перенесён слово в слово (T111f8sr);
// обращение к членам окна — через window, к журналу проверок — через checks,
// к проверкам интерфейса — через ui.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Сегмент «хвост серии истории»: правила на пустой истории, живой советчик
    /// (--live-advisor, один запрос, лимит 150 секунд), удаление профиля вместе с файлом
    /// истории (trial-history, разделы 4, 5 и 8, T103d2b, T103d2c).</summary>
    internal sealed class PreGameHistoryTailRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly CultureInfo inv;

        public PreGameHistoryTailRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.inv = inv;
        }

        private bool HasText(DependencyObject rootObject, string needle) => ui.HasText(rootObject, needle);

        

        private int CountText(DependencyObject rootObject, string needle) => ui.CountText(rootObject, needle);

        public async Task Run(string historyPath)
        {
                    // 9l: пустая история — профиль временного хранилища без попыток. Правила ядра
                    // (trial-history, раздел 4, правило 5) при пустой истории дают «стиль ещё не
                    // пробовали» по непробованным стилям каталога — раздел показывает их с числами
                    // «ещё не танцевали». Строка «Пока нечего посоветовать» по спеке видна только
                    // когда вариантов нет — проверяется отдельной сборкой раздела без вариантов.
                    // (Ожидание брифа «при пустой истории — "Пока нечего посоветовать"» с правилом 5
                    // ядра расходится; ядро по брифу не меняется — записано в отчёт.)
                    var savedProfilesL = window.profiles;
                    var savedAppliedL = window.Profiles.appliedProfileId;
                    var emptyProfile = UserProfile.Create("Пустой", "#FFC24A", DateTime.UtcNow);
                    window.profiles = new ProfileStoreState(new List<UserProfile> { emptyProfile }, emptyProfile.Id);
                    window.Profiles.appliedProfileId = emptyProfile.Id;
                    window.preGame.SetProfiles(window.profiles);
                    window.historyFeature.historyOwner = string.Empty; // новый владелец — история перечитывается
                    window.EnsureHistory();
                    var emptyPicks = Recommendations.Build(window.history, window.danceRefs!, DateTime.Now);
                    checks.Assert(window.history.Count == 0 && window.preGame.RecommendRowTexts.Count == emptyPicks.Count,
                        "при пустой истории строк рекомендаций столько, сколько дали правила",
                        "попыток=" + window.history.Count + ", строк=" + window.preGame.RecommendRowTexts.Count
                        + ", правилами=" + emptyPicks.Count);
                    checks.Assert(emptyPicks.Count > 0 && emptyPicks.All(p => p.Reason == RecommendationReason.NewStyle),
                        "при пустой истории правила дают только «стиль ещё не пробовали»",
                        "вариантов=" + emptyPicks.Count
                        + ", причины=" + string.Join(",", emptyPicks.Select(p => p.Reason.ToString())));
                    checks.Assert(window.preGame.RecommendRowTexts.All(t => t.IndexOf("ещё не танцевали", StringComparison.Ordinal) >= 0),
                        "у вариантов пустой истории вместо чисел «ещё не танцевали»",
                        "строк=" + window.preGame.RecommendRowTexts.Count);

                    // вариантов нет: «Пока нечего посоветовать: станцуйте любой танец», кнопок нет
                    window.preGame.SetRecommendations(new Recommendation[0], window.danceRefs!);
                    window.preGame.SetAdvice(string.Empty, null);
                    window.shell.UpdateLayout();
                    checks.Assert(window.preGame.RecommendRowTexts.Count == 0
                            && HasText(window.preGame.GestureRoot!, "Пока нечего посоветовать: станцуйте любой танец"),
                        "без вариантов раздел пишет «Пока нечего посоветовать»",
                        "строк=" + window.preGame.RecommendRowTexts.Count);
                    checks.Assert(CountText(window.preGame.GestureRoot!, "Открыть") == 0,
                        "без вариантов кнопок «Открыть» нет", "кнопок=" + CountText(window.preGame.GestureRoot!, "Открыть"));

                    window.profiles = savedProfilesL;
                    window.Profiles.appliedProfileId = savedAppliedL;
                    window.preGame.SetProfiles(window.profiles);
                    window.historyFeature.historyOwner = string.Empty;
                    window.EnsureHistory();
                    checks.Assert(window.history.Count == 3 && window.preGame.RecommendRowTexts.Count > 0,
                        "после пустого профиля история и варианты временного хранилища вернулись",
                        "строк=" + window.history.Count + ", вариантов=" + window.preGame.RecommendRowTexts.Count);

                    // 10: живая проверка модели (--live-advisor, trial-history, разделы 5 и 8, T103d2b):
                    // раздел показан по истории временного хранилища, один запрос к модели, исход до
                    // 150 секунд строкой журнала. Не уложилась в лимит или ответ не прошёл проверку —
                    // это результат замера, в вердикт регрессии он не входит; без флага шаг пропущен
                    if (window.opts.LiveAdvisor)
                    {
                        window.preGame.Show(PreGameScreen.NextUp); // варианты показаны на «Что потренировать» (S147, T109ld)
                        window.shell.UpdateLayout();
                        window.advisorLast = null;
                        window.AdvisorOpenAndAsk(); // один запрос на текущие варианты (раздел 5)
                        var liveAnswered = await MainWindow.WaitFor(() => window.advisorLast != null, TimeSpan.FromSeconds(150));
                        var outcome = window.advisorLast;
                        var outcomeText = outcome == null
                            ? "нет исхода"
                            : outcome.Text.Replace("\r", " ").Replace("\n", " ");
                        if (outcomeText.Length > 300)
                        {
                            outcomeText = outcomeText.Substring(0, 300);
                        }

                        string advisorLine;
                        if (outcome == null)
                        {
                            advisorLine = "нет исхода";
                        }
                        else
                        {
                            var checkText = outcome.Answered
                                ? outcome.CheckOk ? "прошла" : "не прошла: " + outcome.CheckReason
                                : "не проводилась";
                            advisorLine = (outcome.Answered ? "ответ" : "нет ответа")
                                + " " + outcome.Seconds.ToString("0.0", inv) + " с"
                                + " «" + outcomeText + "»"
                                + " проверка: " + checkText;
                        }

                        checks.Say("ADVISOR: " + advisorLine);
                        checks.Assert(liveAnswered && outcome != null, "модель дала исход до 150 секунд",
                            "исход=" + (outcome != null ? "есть" : "нет"));
                    }

                    // 9e: подтверждение удаления говорит про историю; удаление профиля удаляет файл истории
                    window.preGame.Show(PreGameScreen.Profile);
                    window.shell.UpdateLayout();
                    var detailsDelete = window.preGame.GestureRoot == null ? null : MainWindow.FindButtonByText(window.preGame.GestureRoot, "Удалить");
                    checks.Assert(detailsDelete != null, "кнопка «Удалить» на экране профиля найдена",
                        "screen=" + window.preGame.CurrentScreen);
                    detailsDelete!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    window.shell.UpdateLayout();
                    checks.Assert(window.preGame.CurrentScreen == PreGameScreen.ProfileDelete,
                        "«Удалить» открывает подтверждение удаления", "screen=" + window.preGame.CurrentScreen);
                    ui.AssertScreenFits("удалить");
                    checks.Assert(HasText(window.preGame.GestureRoot!, "История попыток профиля будет удалена."),
                        "подтверждение удаления говорит про историю попыток", "screen=" + window.preGame.CurrentScreen);
                    checks.Assert(File.Exists(historyPath), "файл истории есть перед удалением профиля", "path=" + historyPath);
                    var confirmDelete = window.preGame.GestureRoot == null ? null : MainWindow.FindButtonByText(window.preGame.GestureRoot, "Удалить");
                    checks.Assert(confirmDelete != null, "кнопка «Удалить» подтверждения найдена",
                        "screen=" + window.preGame.CurrentScreen);
                    confirmDelete!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    checks.Assert(!File.Exists(historyPath), "удаление профиля удаляет файл истории",
                        "файл=" + (File.Exists(historyPath) ? "остался" : "удалён"));
        }
    }
}
