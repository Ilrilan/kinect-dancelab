using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsCatalogData;

namespace DanceLab.View.Tests
{
    /// <summary>Данные-фабрики: профили, история и рекомендации («Кто играет», «История», «Что потренировать»).</summary>
    internal static class LayoutFitsProfilesData
    {
        /// <summary>Демо-профили в chrome, как у состояний снимков (S68): в памяти, «Демо» текущий.</summary>
        internal static void DemoProfilesInto(PreGameChrome chrome)
        {
            chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: true));
        }

        /// <summary>Хранилище из десяти профилей (S147: больше девяти игроков — страницы по
        /// семь, листание): демо-хранилище коротко (три профиля), список построен тестом
        /// через общедоступные UserProfile.Create и ProfileStoreState ядра; текущий — первый.</summary>
        internal static void PagedProfilesInto(PreGameChrome chrome)
        {
            var names = new[] { "Аня", "Борис", "Вера", "Глеб", "Даша", "Егор", "Женя", "Игорь", "Лена", "Миша" };
            var profiles = new List<UserProfile>();
            foreach (var name in names)
            {
                profiles.Add(UserProfile.Create(name, "#FFC24A",
                    new DateTime(2026, 12, 15, 10, 40, 0, DateTimeKind.Utc)));
            }

            chrome.SetProfiles(new ProfileStoreState(profiles, profiles[0].Id));
        }

        /// <summary>История из трёх попыток (одна страница «Истории», S147): демо-история
        /// длиннее (22 попытки, три страницы), короткая построена тестом по конструктору
        /// AttemptRecord, как DemoHistory.Add.</summary>
        internal static IReadOnlyList<AttemptRecord> ShortHistory()
        {
            var attempts = new List<AttemptRecord>();
            for (var i = 1; i <= 3; i++)
            {
                var local = DateTime.Now.Date.AddDays(-i).AddHours(20);
                attempts.Add(new AttemptRecord(local.ToUniversalTime(), "gLO_sBM_cAll_d14_mLO5_ch01",
                    "LO", "basic", "5", "Локинг", 0.6 + 0.05 * i, 2, 0.8, 90.0, 1.0, true));
            }

            return attempts;
        }

        /// <summary>Демо-история 22 попыток в chrome и экран «История» (три страницы, S147).</summary>
        internal static void DemoHistoryInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            chrome.SetHistory(DemoHistory.Build());
            chrome.Show(PreGameScreen.History);
        }

        /// <summary>Танцы каталога для рекомендаций в chrome (дубль EnsureDanceRefs окна:
        /// порядок каталога, длительность — какая известна окну, название — какое показывает
        /// карточка записи). Возвращает список.</summary>
        internal static List<DanceRef> DanceRefsInto(PreGameChrome chrome)
        {
            var catalog = GameCatalogInto(chrome);
            var refs = new List<DanceRef>();
            foreach (var entry in catalog)
            {
                refs.Add(new DanceRef(entry.Seq, entry.GenreCode, entry.GenreName, entry.Advanced,
                    entry.Full, entry.TypeNo, entry.Stats?.DurationSec ?? 0.0, DanceRefCardTitle(entry)));
            }

            return refs;
        }

        /// <summary>Название танца для рекомендаций (дубль DanceRefCardTitle окна): у связки —
        /// название стиля, у полного танца — песня или «Танец N».</summary>
        internal static string DanceRefCardTitle(RecordEntry entry)
        {
            return entry.Full
                ? (entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo)
                : entry.GenreName;
        }

        /// <summary>«Что потренировать» по пути окна (S147, T103d2b): танцы каталога,
        /// SetHistory демо-истории, SetRecommendations с правилами ядра
        /// (Recommendations.Build, как RefreshRecommendations окна) и SetAdvice;
        /// Show(NextUp). Возвращает варианты.</summary>
        internal static List<Recommendation> RecommendationsInto(PreGameChrome chrome)
        {
            var danceRefs = DanceRefsInto(chrome);
            var history = DemoHistory.Build();
            chrome.SetHistory(history);
            var picks = new List<Recommendation>(Recommendations.Build(history, danceRefs, DateTime.Now));
            chrome.SetRecommendations(picks, danceRefs);
            chrome.SetAdvice("Совет по правилам: станцуйте первый вариант", null); // шаблонная фраза окна
            chrome.Show(PreGameScreen.NextUp);
            return picks;
        }

        /// <summary>«Что потренировать» с полной страницей листания: десять вариантов тем же
        /// методом окна SetRecommendations; правилами ядра столько не даётся (MaxPicks три),
        /// состояние проверяет раскладку полной страницы.</summary>
        internal static void ManyRecommendationsInto(PreGameChrome chrome)
        {
            var danceRefs = DanceRefsInto(chrome);
            chrome.SetHistory(DemoHistory.Build());
            var picks = new List<Recommendation>();
            for (var i = 0; i < 10; i++)
            {
                picks.Add(new Recommendation(danceRefs[i % danceRefs.Count].Seq,
                    RecommendationReason.Progress, 0.6 + 0.02 * i, 3));
            }

            chrome.SetRecommendations(picks, danceRefs);
            chrome.SetAdvice("Совет по правилам: станцуйте первый вариант", null);
            chrome.Show(PreGameScreen.NextUp);
        }
    }
}
