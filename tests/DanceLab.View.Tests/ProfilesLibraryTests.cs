// T111f8pr2: проверка типа ProfilesLibrary (вынесен из PreGameChrome.Profiles.cs): входы окна
// SetProfiles/SetHistory/SetRecommendations/SetAdvice хранят свои списки и состояния, выбор
// игрока переживает присылку того же хранилища и сбрасывается на текущего, отметка карточки
// пересобирается через перестройку «Кто играет», страницы списков зажимаются перестройкой,
// строка состояния «Что потренировать» читает совет модели. Без окна,
// WPF-элементы в STA-потоке.
// T111f8tf2: помощники вынесены в ProfilesLibraryTests.Helpers.cs, страницы списков
// и IsProfileScreen вынесены в ProfilesLibraryPagingTests.cs; тела слово в слово.

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Библиотека профилей (T111f8pr2): хранение входов окна, выбор игрока,
    /// отметка карточки, страницы списков, строка состояния «Что потренировать».</summary>
    public partial class ProfilesLibraryTests
    {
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
                    () => string.Empty,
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
                    () => string.Empty,
                    (_, _, _) => new Button(),
                    () => 780.0,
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

        /// <summary>SetAdvice запоминает тексты: на экране «Что потренировать» строка
        /// состояния получает подсказку (совет ушёл в поле содержания, T112z-e3-c);
        /// вне экрана вариантов обновления нет.</summary>
        [Fact]
        public void SetAdvice_StoresAdviceAndHintsNextUpStatusLine()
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
                () => HintStub,
                (_, _, _) => null!,
                () => 780.0,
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
            Assert.Equal(HintStub, status[status.Count - 1]);
            lib.SetAdvice("Шаблон", null);
            lib.UpdateNextUpStatusLine();
            Assert.Equal(HintStub, status[status.Count - 1]);
        }

        /// <summary>Литерал слова строки состояния в тесте выше: подсказка приходит
        /// целиком от общего правила (T112z-e3-c).</summary>
        private const string HintStub = "ПОДСКАЗКА";
    }
}
