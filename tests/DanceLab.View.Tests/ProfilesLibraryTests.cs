// T111f8pr2: проверка типа ProfilesLibrary (вынесен из PreGameChrome.Profiles.cs): входы окна
// SetProfiles/SetHistory/SetRecommendations/SetAdvice хранят свои списки и состояния, выбор
// игрока переживает присылку того же хранилища и сбрасывается на текущего, отметка карточки
// пересобирается через перестройку «Кто играет», страницы списков зажимаются перестройкой,
// строка состояния «Что потренировать» читает совет модели, IsProfileScreen. Без окна,
// WPF-элементы в STA-потоке.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Библиотека профилей (T111f8pr2): хранение входов окна, выбор игрока,
    /// отметка карточки, страницы списков, строка состояния «Что потренировать».</summary>
    public class ProfilesLibraryTests
    {
        /// <summary>Запись вызовов рамки класса-держателя: перестройки, шапка, показ экрана.</summary>
        private sealed class Recorder
        {
            public int PlateCalls, ProfilesCalls, ProfileCalls, HistoryCalls, RecordCalls, NextUpCalls, BreadcrumbsCalls;
            public PreGameScreen Screen = PreGameScreen.Profiles;
            public readonly List<PreGameScreen> Shown = new List<PreGameScreen>();
        }

        private static ProfilesLibrary MakeLibrary(Recorder rec,
            Func<string, UserProfile?>? profileById = null,
            Action? rebuildProfiles = null,
            Action? rebuildHistory = null,
            Action? rebuildNextUp = null,
            Func<ProfilesListScreen>? profilesList = null,
            Func<HistoryScreen>? historyList = null,
            Func<NextUpScreen>? nextUpList = null)
        {
            return new ProfilesLibrary(
                () => rec.Screen,
                screen => rec.Shown.Add(screen),
                () => rec.PlateCalls++,
                rebuildProfiles ?? (() => rec.ProfilesCalls++),
                () => rec.ProfileCalls++,
                () => { },
                () => { },
                () => { },
                rebuildHistory ?? (() => rec.HistoryCalls++),
                () => rec.RecordCalls++,
                rebuildNextUp ?? (() => rec.NextUpCalls++),
                () => rec.BreadcrumbsCalls++,
                profileById ?? (_ => null),
                profilesList ?? (() => throw new NotSupportedException()),
                historyList ?? (() => throw new NotSupportedException()),
                nextUpList ?? (() => throw new NotSupportedException()));
        }

        private static ProfileStoreState Profiles(int count, int current = 0)
        {
            var profiles = new List<UserProfile>();
            for (var i = 0; i < count; i++)
            {
                profiles.Add(UserProfile.Create("Игрок " + i.ToString(CultureInfo.InvariantCulture), "#7FD3FF",
                    new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc).AddMinutes(i)));
            }

            return new ProfileStoreState(profiles, profiles[current].Id);
        }

        private static TrialAttempt Attempt(int seq)
        {
            return new TrialAttempt(new DateTime(2026, 12, 1, 10, 0, 0).AddMinutes(seq),
                "s" + seq.ToString(CultureInfo.InvariantCulture), "Локинг", "базовая связка", "3",
                "Локинг · базовая связка 3", 0.72, 4, 0.86, 95.0, 1.2, done: true);
        }

        private static List<TrialAttempt> Attempts(int count, int firstSeq)
        {
            var attempts = new List<TrialAttempt>();
            for (var i = 0; i < count; i++)
            {
                attempts.Add(Attempt(firstSeq + i));
            }

            return attempts;
        }

        private static Recommendation Pick(int index)
        {
            return new Recommendation("p" + index.ToString(CultureInfo.InvariantCulture),
                RecommendationReason.NextStep, 0.5, 3);
        }

        private static List<Recommendation> Picks(int count)
        {
            var picks = new List<Recommendation>();
            for (var i = 0; i < count; i++)
            {
                picks.Add(Pick(i));
            }

            return picks;
        }

        private static List<DanceRef> Catalog(int count)
        {
            var dances = new List<DanceRef>();
            for (var i = 0; i < count; i++)
            {
                dances.Add(new DanceRef("p" + i.ToString(CultureInfo.InvariantCulture), "lock", "Локинг",
                    advanced: false, full: false, "3", 95.0, "Локинг · базовая связка 3"));
            }

            return dances;
        }

        private static UserProfile? FindIn(ProfileStoreState state, string id)
        {
            foreach (var profile in state.Profiles)
            {
                if (profile.Id == id)
                {
                    return profile;
                }
            }

            return null;
        }

        /// <summary>SetProfiles запоминает хранилище, выбирает текущего и перестраивает
        /// только видимый экран профилей.</summary>
        [Fact]
        public void SetProfiles_StoresStateSelectsCurrentAndRebuildsVisibleScreen()
        {
            var rec = new Recorder { Screen = PreGameScreen.Profiles };
            var lib = MakeLibrary(rec);
            var store = Profiles(2, current: 1);
            lib.SetProfiles(store);
            Assert.Same(store, lib.profileState);
            Assert.Equal(store.CurrentId, lib.selectedProfileId);
            Assert.Equal(1, rec.PlateCalls);
            Assert.Equal(1, rec.BreadcrumbsCalls);
            Assert.Equal(1, rec.ProfilesCalls); // видимый экран «Кто играет» перестроен
            Assert.Equal(0, rec.ProfileCalls);  // «Профиль» не тронут
            Assert.Empty(rec.Shown);
            rec.Screen = PreGameScreen.Profile;
            lib.SetProfiles(store);
            Assert.Equal(1, rec.ProfileCalls); // перестроился «Профиль»
            Assert.Equal(1, rec.ProfilesCalls);
        }

        /// <summary>SetProfiles сохраняет выбор, пока такой профиль есть, иначе сбрасывает
        /// на текущего.</summary>
        [Fact]
        public void SetProfiles_KeepsSelectionWhileProfileExists()
        {
            var rec = new Recorder();
            var state = Profiles(3);
            var lib = MakeLibrary(rec, profileById: id => FindIn(state, id));
            lib.selectedProfileId = state.Profiles[1].Id;
            lib.SetProfiles(state);
            Assert.Equal(state.Profiles[1].Id, lib.selectedProfileId); // выбор сохранён
            state = Profiles(2, current: 1);
            lib.SetProfiles(state);
            Assert.Equal(state.CurrentId, lib.selectedProfileId); // прежнего профиля нет — текущий
        }

        /// <summary>SetProfiles сбрасывает отметку карточки и заново отмечает текущего
        /// через перестройку «Кто играет».</summary>
        [Fact]
        public void SetProfiles_RebuildsListAndRemarksCurrentCard()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder { Screen = PreGameScreen.Profiles };
                ProfilesLibrary lib = null!;
                ProfilesListScreen screen = null!;
                var store = Profiles(2, current: 1);
                lib = MakeLibrary(rec,
                    rebuildProfiles: () => lib.profilesPage = screen.Rebuild(lib.profileState, lib.profilesPage, ProfilesLibrary.ProfilesPerPage),
                    profileById: id => FindIn(store, id),
                    profilesList: () => screen);
                screen = new ProfilesListScreen(
                    new Grid(),
                    new List<FrameworkElement?>(),
                    new List<Button>(),
                    _ => { },
                    (_, _) => { },
                    (_, _, _, _) => { },
                    _ => { },
                    () => new[] { "Игрок 0", "Игрок 1" },
                    () => new List<Button> { new Button(), new Button() },
                    lib.profileCardNames,
                    lib.profileCardButtons,
                    value => lib.markedProfileCard = value);
                lib.markedProfileCard = "Было"; // отметка прошлой сборки
                lib.SetProfiles(store);
                Assert.Equal(store.Current!.Name, lib.MarkedProfileCard); // отмечен текущий
                Assert.Equal(2, lib.ProfileCardNames.Count);
                Assert.Equal(2, lib.profileCardButtons.Count);
            });
        }

        /// <summary>SetHistory и SetRecommendations запоминают списки и зажимают страницу
        /// к первой через перестройку; на карточке записи перестраивается она; без каталога
        /// каталог рекомендаций сбрасывается.</summary>
        [Fact]
        public void SetHistoryAndSetRecommendations_StoreListsAndResetPages()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder { Screen = PreGameScreen.History };
                ProfilesLibrary lib = null!;
                HistoryScreen historyScreen = null!;
                lib = MakeLibrary(rec,
                    rebuildHistory: () =>
                    {
                        rec.HistoryCalls++;
                        lib.historyPage = historyScreen.Rebuild(lib.history, lib.historyPage, ProfilesLibrary.ListRowsPerPage);
                    },
                    historyList: () => historyScreen);
                historyScreen = new HistoryScreen(
                    new Grid(),
                    new List<FrameworkElement?>(),
                    new List<Button>(),
                    _ => { },
                    (_, _) => { },
                    (_, _) => { },
                    (_, _, _, _) => { },
                    _ => { },
                    (_, _, _) => new Button(),
                    lib.historyRowTexts,
                    lib.historyRowButtons);
                lib.SetHistory(Attempts(11, 1));
                lib.TurnHistoryPage(1);
                Assert.Equal(1, lib.HistoryPage);
                Assert.Equal(1, rec.HistoryCalls); // листание перестраивает экран внутри себя, мимо обёртки
                lib.SetHistory(Attempts(3, 20));   // экран «История»: страница зажимается к первой
                Assert.Equal(2, rec.HistoryCalls);
                Assert.Equal(0, lib.HistoryPage);
                Assert.Equal(3, lib.history.Count);
                Assert.Equal(3, lib.HistoryRowTexts.Count);
                rec.Screen = PreGameScreen.Record;
                lib.SetHistory(Attempts(3, 20));
                Assert.Equal(1, rec.RecordCalls); // карточка записи перестраивается

                rec.Screen = PreGameScreen.NextUp;
                NextUpScreen nextUpScreen = null!;
                lib = MakeLibrary(rec,
                    rebuildNextUp: () => lib.nextUpPage = nextUpScreen.Rebuild(lib.recommendations, lib.recommendCatalog, lib.nextUpPage, ProfilesLibrary.ListRowsPerPage),
                    nextUpList: () => nextUpScreen);
                nextUpScreen = new NextUpScreen(
                    new Grid(),
                    new List<FrameworkElement?>(),
                    new List<Button>(),
                    _ => { },
                    (_, _) => { },
                    (_, _) => { },
                    (_, _, _, _) => { },
                    _ => { },
                    (_, _, _) => new Button(),
                    lib.nextUpRowButtons,
                    lib.recommendRowTexts,
                    () => { },
                    () => { });
                lib.SetRecommendations(Picks(6), Catalog(6));
                lib.TurnNextUpPage(1);
                Assert.Equal(1, lib.nextUpPage);
                Assert.Equal(6, lib.recommendCatalog.Count);
                lib.SetRecommendations(Picks(2), Catalog(2)); // страница зажимается к первой
                Assert.Equal(0, lib.nextUpPage);
                Assert.Equal(2, lib.RecommendRowTexts.Count);
                Assert.True(lib.RecommendVisible); // экран «Что потренировать» с вариантами
                rec.Screen = PreGameScreen.Menu;
                lib.SetRecommendations(Picks(2), null!);
                Assert.Empty(lib.recommendCatalog); // каталог сброшен
                Assert.False(lib.RecommendVisible);          // не на экране вариантов
            });
        }

        /// <summary>SetAdvice запоминает тексты: строка состояния «Что потренировать» читает
        /// совет и примечание; вне экрана вариантов обновления нет.</summary>
        [Fact]
        public void SetAdvice_StoresTextsAndUpdatesNextUpStatusLine()
        {
            var rec = new Recorder { Screen = PreGameScreen.Menu };
            var status = new List<string>();
            var lib = MakeLibrary(rec, nextUpList: () => new NextUpScreen(
                null!,
                new List<FrameworkElement?>(),
                new List<Button>(),
                _ => { },
                (_, _) => { },
                (_, _) => { },
                (_, _, _, _) => { },
                status.Add,
                (_, _, _) => null!,
                new List<Button>(),
                new List<string>(),
                () => { },
                () => { }));
            lib.SetRecommendations(Picks(1), Catalog(1));
            lib.SetAdvice("Совет модели", "нота");
            lib.UpdateNextUpStatusLine();
            Assert.Empty(status); // не на экране вариантов — обновления нет
            rec.Screen = PreGameScreen.NextUp;
            lib.UpdateNextUpStatusLine();
            Assert.Equal("Совет модели · нота", status[status.Count - 1]);
            lib.SetAdvice("Шаблон", null);
            lib.UpdateNextUpStatusLine();
            Assert.Equal("Шаблон", status[status.Count - 1]);
        }

        /// <summary>Число страниц «Кто играет» растёт с числом профилей; листание не
        /// выходит за границы списка.</summary>
        [Fact]
        public void CountProfilesPages_GrowsWithProfilesAndTurnsStayInBounds()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                ProfilesLibrary lib = null!;
                ProfilesListScreen screen = null!;
                lib = MakeLibrary(rec, profilesList: () => screen);
                screen = new ProfilesListScreen(
                    new Grid(),
                    new List<FrameworkElement?>(),
                    new List<Button>(),
                    _ => { },
                    (_, _) => { },
                    (_, _, _, _) => { },
                    _ => { },
                    () => Array.Empty<string>(),
                    () => new List<Button>(),
                    lib.profileCardNames,
                    lib.profileCardButtons,
                    _ => { });
                lib.SetProfiles(Profiles(1));
                Assert.Equal(1, lib.CountProfilesPages());
                lib.SetProfiles(Profiles(5));
                Assert.Equal(2, lib.CountProfilesPages());
                lib.TurnProfilesPage(-1);
                Assert.Equal(0, lib.profilesPage); // за левым краем
                lib.TurnProfilesPage(1);
                Assert.Equal(1, lib.profilesPage);
                lib.TurnProfilesPage(1);
                Assert.Equal(1, lib.profilesPage); // за правым краем
            });
        }

        /// <summary>IsProfileScreen истинно на восьми экранах поддерева профилей
        /// и ложно на остальных.</summary>
        [Fact]
        public void IsProfileScreen_CoversProfileSubtree()
        {
            var profileScreens = new[]
            {
                PreGameScreen.Profiles, PreGameScreen.Profile, PreGameScreen.ProfileEdit,
                PreGameScreen.ProfileColours, PreGameScreen.ProfileDelete, PreGameScreen.History,
                PreGameScreen.NextUp, PreGameScreen.Measures,
            };
            foreach (var screen in profileScreens)
            {
                Assert.True(ProfilesLibrary.IsProfileScreen(screen));
            }

            Assert.False(ProfilesLibrary.IsProfileScreen(PreGameScreen.Record));
            Assert.False(ProfilesLibrary.IsProfileScreen(PreGameScreen.SceneSetup));
        }
    }
}
