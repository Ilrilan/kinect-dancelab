// MainWindow.Advisor.cs — рекомендации и советчик (Advisor*).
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

        /// <summary>Пересчёт вариантов «Что потренировать дальше» (trial-history, разделы 4-5,
        /// T103d2b): правила ядра по истории окна и сегодняшней местной дате; раздел получает
        /// варианты и пояснение сразу — шаблонную фразу, строку про модель под ней; текст модели
        /// придёт позже и заменит шаблонную фразу (S9).</summary>
        private void RefreshRecommendations()
        {
            EnsureDanceRefs();
            recommendations = Recommendations.Build(history, danceRefs!, DateTime.Now);
            recommendGen++;
            advisorFallback = recommendations.Count > 0
                ? AdvisorPrompts.FallbackText(recommendations, danceRefs!)
                : string.Empty;
            string? note = null;
            if (recommendations.Count > 0 && AdvisorAutoEnabled)
            {
                note = advisor == null || !advisor.Installed
                    ? "Модель не установлена: совет составлен по правилам."
                    : "Модель загружается…";
            }

            preGame.SetRecommendations(recommendations, danceRefs!);
            preGame.SetAdvice(advisorFallback, note);
        }


        /// <summary>Список танцев каталога для правил рекомендаций (trial-history, раздел 4, T103d2b):
        /// строится по записям каталога игры, порядок списка — порядок каталога, по нему правила
        /// перебирают танцы. Длительность — какая известна окну (показатели записи), название —
        /// какое показывает карточка записи.</summary>
        private void EnsureDanceRefs()
        {
            if (danceRefs != null && ReferenceEquals(danceRefsSource, catalog))
            {
                return;
            }

            var refs = new List<DanceRef>();
            foreach (var entry in catalog)
            {
                refs.Add(new DanceRef(
                    entry.Seq,
                    entry.GenreCode,
                    entry.GenreName,
                    entry.Advanced,
                    entry.Full,
                    entry.TypeNo,
                    entry.Stats?.DurationSec ?? 0.0,
                    DanceRefCardTitle(entry)));
            }

            danceRefs = refs;
            danceRefsSource = catalog;
        }


        /// <summary>Название танца, каким его показывает карточка записи (trial-history, раздел 4):
        /// у связки — название стиля, у полного танца — песня или «Танец N».</summary>
        private static string DanceRefCardTitle(RecordEntry entry)
        {
            return entry.Full
                ? (entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo)
                : entry.GenreName;
        }


        /// <summary>Танец каталога рекомендаций с заданным seq; нет — null.</summary>
        private DanceRef? FindDanceRef(string seq)
        {
            if (danceRefs == null)
            {
                return null;
            }

            foreach (var dance in danceRefs)
            {
                if (dance.Seq == seq)
                {
                    return dance;
                }
            }

            return null;
        }


        /// <summary>Отладка клиента модели (trial-history, раздел 5, T103d2b): AdvisorClient зовёт
        /// её и из фоновых потоков (запуск, ожидание готовности), поэтому в поток интерфейса.</summary>
        private void AdvisorDebug(string line)
        {
            if (Dispatcher.CheckAccess())
            {
                SayDebug(line);
            }
            else
            {
                Dispatcher.InvokeAsync(() => SayDebug(line));
            }
        }


        /// <summary>Переход между экранами до трека (trial-history, раздел 5, T103d2b): при показе
        /// экрана «Что потренировать» модель запускается, при уходе с него — отложенная выгрузка
        /// через пять минут.</summary>
        private void OnPreGameScreenShown(PreGameScreen screen)
        {
            if (sceneSetupActive && screen != PreGameScreen.SceneSetup)
            {
                AbandonSceneSetup(); // «‹ Назад» с полной настройки — выход без сохранения (S112, T109t3); шапка ведёт сама
            }

            if (sceneCheckActive && screen != PreGameScreen.SceneCheck)
            {
                sceneCheckActive = false; // уход с проверки шапкой («‹ Главное») — как «Позже», без записи (T109t4)
                preGame.SetSceneCheckOverTolerance(false); // состояние ошибки сбрасывается (T110s3)
            }

            if (sceneCheckDoneUntil > 0.0 && screen != PreGameScreen.SceneCheck)
            {
                sceneCheckDoneUntil = -1.0; // уход с итога проверки шапкой: автоуход отменяется (S126, T110ac)
            }

            if (screen == PreGameScreen.NextUp)
            {
                AdvisorOnSectionShown();
                return;
            }

            advisor?.Close();
        }


        /// <summary>Раздел «Что потренировать дальше» показан с вариантами (trial-history, раздел 5,
        /// T103d2b): модель запускается и спрашивается — но только в обычной игре, не в снимках
        /// и не по демонстрационной истории.</summary>
        private void AdvisorOnSectionShown()
        {
            if (!AdvisorAutoEnabled || !preGame.RecommendVisible)
            {
                return;
            }

            AdvisorOpenAndAsk();
        }


        /// <summary>Запуск модели и один запрос на текущие варианты (trial-history, раздел 5,
        /// T103d2b): повторные показы раздела не дублируют запрос — пояснение одной генерации
        /// вариантов уже посчитано или ждётся; в состояниях снимков и по демонстрационной истории
        /// модель не спрашивают (S12).</summary>
        private void AdvisorOpenAndAsk()
        {
            if (advisor == null || demoHistory || recommendations.Count == 0)
            {
                return;
            }

            advisorEverOpened = true;
            advisor.Open(); // повторный вызов безвреден: процесс не дублируется
            if (!advisor.Installed)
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
            var userPrompt = AdvisorPrompts.BuildUserPrompt(TrialHistory.Summary(history), history, recommendations, danceRefs!);
            var names = new List<string>();
            foreach (var pick in recommendations)
            {
                var dance = FindDanceRef(pick.Seq);
                names.Add(dance != null ? AdvisorPrompts.RecommendationName(dance) : pick.Seq);
            }

            var sw = System.Diagnostics.Stopwatch.StartNew();
            _ = AdvisorAskAsync(gen, userPrompt, names, sw);
        }


        /// <summary>Применение ответа модели (trial-history, разделы 5-6, T103d2b): годный ответ
        /// заменяет шаблонную фразу; неуспех — шаблонная фраза остаётся без дополнительной строки,
        /// причина отладочной печатью (S9). Результат применяется в потоке интерфейса (await
        /// захватывает контекст окна) и только если раздел ещё показан и варианты не сменились.</summary>
        private async Task AdvisorAskAsync(int gen, string userPrompt, List<string> names, System.Diagnostics.Stopwatch sw)
        {
            var answer = await advisor!.AskAsync(AdvisorPrompts.SystemPrompt, userPrompt);
            sw.Stop();
            if (gen != recommendGen || !preGame.RecommendVisible)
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
                    preGame.SetAdvice(answer.Text, null);
                    advisorLast = new AdvisorAskOutcome
                    {
                        Answered = true,
                        Seconds = sw.Elapsed.TotalSeconds,
                        Text = answer.Text,
                        CheckOk = true,
                    };
                    return;
                }

                SayDebug("Совет модели не прошёл проверку: " + check.Reason);
                preGame.SetAdvice(advisorFallback, null);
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

            SayDebug("Модель не ответила: " + answer.Reason);
            preGame.SetAdvice(advisorFallback, AdvisorFailNote(answer.Reason));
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
        private static string AdvisorFailNote(string reason)
        {
            return reason == "Модель не установлена."
                ? "Модель не установлена: совет составлен по правилам."
                : string.Empty;
        }
    }
}
