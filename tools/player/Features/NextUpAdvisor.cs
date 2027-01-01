// NextUpAdvisor — раздел «Что потренировать дальше» и советчик (T111f8sd7): пересчёт
// вариантов, запуск локальной модели и применение её ответа переехали из HistoryFeature
// слово в слово. Показ — через IHistoryView, окно — через INextUpAdvisorHost. Состояние
// советчика — его собственное (advisorEverOpened, advisorLast, T112s-b8): их читают
// проверки регрессии через окно. Признак демо-истории советчик читает через
// INextUpAdvisorHistory, которую реализует владелец HistoryFeature; историю и танцы
// каталога владелец передаёт параметрами методов советчика (правило 9, T112s-b8).

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Threading;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Раздел «Что потренировать дальше» фичи истории (history, разделы 4-5):
    /// состояние вариантов и генераций, запуск модели и применение ответа (T111f8sd7);
    /// владелец своего состояния (T112s-b8).</summary>
    internal sealed class NextUpAdvisor
    {
        private readonly INextUpAdvisorHost host;

        private readonly IHistoryView view;

        private readonly INextUpAdvisorHistory historyOwner; // признак демо-истории: поверхность владельца HistoryFeature (правило 9, T112s-b8)

        /// <summary>Модель запускалась хотя бы раз за прогон окна: проверка снимков в регрессии (T103d2b).</summary>
        internal bool advisorEverOpened;

        /// <summary>Исход последнего запроса к модели; шаг --live-advisor пишет его строкой журнала (T103d2b).</summary>
        internal AdvisorAskOutcome? advisorLast;

        /// <summary>Текущие варианты «Что потренировать дальше» (history, раздел 4): пересчитываются
        /// при каждой смене истории; recommendGen растёт вместе с ними.</summary>
        private IReadOnlyList<Recommendation> recommendations = Array.Empty<Recommendation>();

        private int recommendGen;

        /// <summary>Генерация вариантов, для которой запрос к модели уже ушёл: ответ применяется
        /// только если варианты с тех пор не изменились (history, раздел 5).</summary>
        private int advisorAskGen = -1;

        /// <summary>Шаблонная фраза текущих вариантов: ею раздел отвечает на неудачу модели (S9).</summary>
        private string advisorFallback = string.Empty;

        internal NextUpAdvisor(INextUpAdvisorHost host, IHistoryView view, INextUpAdvisorHistory historyOwner)
        {
            this.host = host;
            this.view = view;
            this.historyOwner = historyOwner;
        }

        /// <summary>Исход запроса к модели для шага живой проверки: ответ или причина, секунды,
        /// итог проверки ответа (T103d2b). Переехал из HistoryFeature вместе с состоянием
        /// советчика (T112s-b8).</summary>
        internal sealed class AdvisorAskOutcome
        {
            public bool Answered;

            public double Seconds;

            public string Text = string.Empty;

            public bool CheckOk;

            public string CheckReason = string.Empty;
        }

        /// <summary>Часы сегодняшней местной даты рекомендаций (T112s-a7).</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Пересчёт вариантов «Что потренировать дальше» (history, разделы 4-5,
        /// T103d2b): правила ядра по истории окна и сегодняшней местной дате; раздел получает
        /// варианты и пояснение сразу — шаблонную фразу, строку про модель под ней; текст модели
        /// придёт позже и заменит шаблонную фразу (S9). Историю и список танцев каталога
        /// строит владелец и передаёт готовыми (T111f8sd7).</summary>
        internal void RefreshRecommendations(IReadOnlyList<AttemptRecord> history, List<DanceRef> danceRefs)
        {
            recommendations = Recommendations.Build(history, danceRefs, LocalStamp.FromUtc(Clock.UtcNow));
            recommendGen++;
            advisorFallback = recommendations.Count > 0
                ? AdvisorPrompts.FallbackText(recommendations, danceRefs)
                : string.Empty;
            string? note = null;
            if (recommendations.Count > 0 && host.AdvisorAutoEnabled)
            {
                note = host.Advisor == null || !host.Advisor.Installed
                    ? "Модель не установлена: совет составлен по правилам."
                    : "Модель загружается…";
            }

            view.SetRecommendations(recommendations, danceRefs);
            view.SetAdvice(advisorFallback, note);
        }

        /// <summary>Отладка клиента модели (history, раздел 5, T103d2b): AdvisorClient зовёт
        /// её и из фоновых потоков (запуск, ожидание готовности), поэтому в поток интерфейса.</summary>
        internal void AdvisorDebug(string line)
        {
            if (host.Dispatcher.CheckAccess())
            {
                host.SayDebug(line);
            }
            else
            {
                host.Dispatcher.InvokeAsync(() => host.SayDebug(line));
            }
        }

        /// <summary>Маршрут советчика при смене экрана до трека (часть HistoryFeature.OnPreGameScreenShown,
        /// history, раздел 5, T103d2b; T111f8sd7): при показе экрана «Что потренировать» модель
        /// запускается, при уходе с него — отложенная выгрузка через пять минут. Историю и танцы
        /// каталога владелец передаёт параметрами (T112s-b8).</summary>
        internal void OnPreGameScreen(PreGameScreen screen, IReadOnlyList<AttemptRecord> history,
            List<DanceRef>? danceRefs, Func<string, DanceRef?> findDanceRef)
        {
            if (screen == PreGameScreen.NextUp)
            {
                AdvisorOnSectionShown(history, danceRefs, findDanceRef);
                return;
            }

            host.Advisor?.Close();
        }

        /// <summary>Раздел «Что потренировать дальше» показан с вариантами (history, раздел 5,
        /// T103d2b): модель запускается и спрашивается — но только в обычной игре, не в снимках
        /// и не по демонстрационной истории. Историю и танцы каталога владелец передаёт
        /// параметрами (T112s-b8).</summary>
        internal void AdvisorOnSectionShown(IReadOnlyList<AttemptRecord> history,
            List<DanceRef>? danceRefs, Func<string, DanceRef?> findDanceRef)
        {
            if (!host.AdvisorAutoEnabled || !view.RecommendVisible)
            {
                return;
            }

            AdvisorOpenAndAsk(history, danceRefs, findDanceRef);
        }

        /// <summary>Запуск модели и один запрос на текущие варианты (history, раздел 5,
        /// T103d2b): повторные показы раздела не дублируют запрос — пояснение одной генерации
        /// вариантов уже посчитано или ждётся; в состояниях снимков и по демонстрационной истории
        /// модель не спрашивают (S12). Историю и танцы каталога владелец передаёт параметрами,
        /// поиск по каталогу — функцией (T112s-b8).</summary>
        internal void AdvisorOpenAndAsk(IReadOnlyList<AttemptRecord> history,
            List<DanceRef>? danceRefs, Func<string, DanceRef?> findDanceRef)
        {
            if (host.Advisor == null || historyOwner.DemoHistory || recommendations.Count == 0)
            {
                return;
            }

            advisorEverOpened = true;
            host.Advisor.Open(); // повторный вызов безвреден: процесс не дублируется
            if (!host.Advisor.Installed)
            {
                // запрос не посылается (T103d2c): строка «Модель не установлена: совет составлен
                // по правилам.» от RefreshRecommendations остаётся и не снимается ответом
                return;
            }

            if (advisorAskGen == recommendGen)
            {
                return;
            }

            advisorAskGen = recommendGen;
            var gen = recommendGen;
            var userPrompt = AdvisorPrompts.BuildUserPrompt(AttemptHistory.Summary(history), history, recommendations, danceRefs!);
            var names = new List<string>();
            foreach (var pick in recommendations)
            {
                var dance = findDanceRef(pick.Seq);
                names.Add(dance != null ? AdvisorPrompts.RecommendationName(dance) : pick.Seq);
            }

            var sw = System.Diagnostics.Stopwatch.StartNew();
            _ = AdvisorAskAsync(gen, userPrompt, names, sw);
        }

        /// <summary>Применение ответа модели (history, разделы 5-6, T103d2b): годный ответ
        /// заменяет шаблонную фразу; неуспех — шаблонная фраза остаётся без дополнительной строки,
        /// причина отладочной печатью (S9). Результат применяется в потоке интерфейса (await
        /// захватывает контекст окна) и только если раздел ещё показан и варианты не сменились.
        /// Исход запроса пишется в своё поле advisorLast: его пишет строкой журнала шаг
        /// --live-advisor (T103d2b; T111f8sd7; T112s-b8).</summary>
        internal async Task AdvisorAskAsync(int gen, string userPrompt, List<string> names, System.Diagnostics.Stopwatch sw)
        {
            var answer = await host.Advisor!.AskAsync(AdvisorPrompts.SystemPrompt, userPrompt);
            sw.Stop();
            if (gen != recommendGen || !view.RecommendVisible)
            {
                // варианты те же, но раздел скрыт: переспросить при следующем показе
                if (gen == recommendGen)
                {
                    advisorAskGen = -1;
                }

                advisorLast = new AdvisorAskOutcome
                {
                    Answered = false,
                    Seconds = sw.Elapsed.TotalSeconds,
                    Text = "раздел скрыт или варианты сменились",
                };
                return;
            }

            if (answer.Ok)
            {
                var check = AdvisorPrompts.ValidateAnswer(answer.Text, userPrompt, names);
                if (check.Ok)
                {
                    view.SetAdvice(answer.Text, null);
                    advisorLast = new AdvisorAskOutcome
                    {
                        Answered = true,
                        Seconds = sw.Elapsed.TotalSeconds,
                        Text = answer.Text,
                        CheckOk = true,
                    };
                    return;
                }

                host.SayDebug("Совет модели не прошёл проверку: " + check.Reason);
                view.SetAdvice(advisorFallback, null);
                advisorLast = new AdvisorAskOutcome
                {
                    Answered = true,
                    Seconds = sw.Elapsed.TotalSeconds,
                    Text = answer.Text,
                    CheckOk = false,
                    CheckReason = check.Reason,
                };
                return;
            }

            host.SayDebug("Модель не ответила: " + answer.Reason);
            view.SetAdvice(advisorFallback, AdvisorFailNote(answer.Reason));
            advisorLast = new AdvisorAskOutcome
            {
                Answered = false,
                Seconds = sw.Elapsed.TotalSeconds,
                Text = answer.Reason,
            };
        }

        /// <summary>Примечание под шаблонной фразой при отказе модели (T103d2c): причина «Модель
        /// не установлена.» — строка «Модель не установлена: совет составлен по правилам.»,
        /// любая другая причина — пустая строка (примечание снимается, причина в отладке).</summary>
        internal static string AdvisorFailNote(string reason)
        {
            return reason == "Модель не установлена."
                ? "Модель не установлена: совет составлен по правилам."
                : string.Empty;
        }
    }
}
