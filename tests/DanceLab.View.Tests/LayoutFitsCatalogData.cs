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
using static DanceLab.View.Tests.LayoutFitsProfilesData;
using static DanceLab.View.Tests.LayoutFitsPages;

namespace DanceLab.View.Tests
{
    /// <summary>Данные-фабрики: каталог игры, сцена, карточка записи, «Ракурс», «Ракурсы эталона», перечень экранов узкого окна.</summary>
    internal static class LayoutFitsCatalogData
    {
        /// <summary>Карточка записи с несколькими исполнениями (S145): LO advanced m0 в каталоге
        /// игры — три исполнения, текущее среднее, листание «‹»/«›» включено.</summary>
        internal const string CardSeq = "gLO_sFM_cAll_d13_mLO0_ch01";

        /// <summary>Карточка записи в состояниях брифа T109lt3 (S145): несколько исполнений —
        /// LO advanced m0 (три, текущее среднее, листание включено) или одно исполнение
        /// (полный танец); duo — как окно в парном режиме: SetDuoHeader + SetPlayersSwitch.
        /// Завершает как окно при открытии карточки: SetSpeed, SetCameraPositions (без видео —
        /// все девять положений) и SetViewCamera.</summary>
        internal static void RecordCardInto(PreGameChrome chrome, bool duo, bool multipleTakes)
        {
            var catalog = GameCatalogInto(chrome);
            chrome.SetHistory(DemoHistory.Build()); // EnsureHistory у окна: демо-история снимков
            RecordEntry current;
            List<RecordEntry> takes;
            if (multipleTakes)
            {
                var entry = catalog.First(e => e.Seq == CardSeq);
                takes = TakesOf(catalog, entry);
                current = takes.Count > 2 ? takes[1] : entry; // среднее: включены «‹» и «›»
            }
            else
            {
                current = catalog.FirstOrDefault(e => e.Full && e.GenreCode == "LO") ?? catalog.First(e => e.Full);
                takes = TakesOf(catalog, current);
            }

            chrome.SetRecord(current);
            chrome.SetTakes(takes, current);
            if (duo)
            {
                chrome.SetDuoHeader(true, "Аня и Михаил"); // как окно в парной записи (duel)
                chrome.SetPlayersSwitch(true, 2);
            }
            else
            {
                chrome.SetDuoHeader(false, string.Empty);
                chrome.SetPlayersSwitch(false, 1);
            }

            chrome.Show(PreGameScreen.Record);
            chrome.SetSpeed(1.0);
            chrome.SetCameraPositions(AllNinePositions()); // без видео: CardViewCameras даёт 1-9
            chrome.SetViewCamera("c01", 9, true);
        }

        /// <summary>Экран «Ракурс» в состояниях брифа T109lt3 (S146): путь окна — карточка,
        /// затем «Ракурс ›»; список положений окно передаёт SetCameraPositions (CardViewCameras:
        /// с видео только положения с файлом). Пустой список chrome заменяет на все девять.</summary>
        internal static void CameraScreenInto(PreGameChrome chrome, List<int> positions)
        {
            var catalog = GameCatalogInto(chrome);
            chrome.SetHistory(DemoHistory.Build());
            var entry = catalog.FirstOrDefault(e => e.Full && e.GenreCode == "LO") ?? catalog.First(e => e.Full);
            chrome.SetRecord(entry);
            chrome.SetTakes(TakesOf(catalog, entry), entry);
            chrome.Show(PreGameScreen.Record);
            chrome.SetSpeed(1.0);
            chrome.SetCameraPositions(positions);
            chrome.SetViewCamera("c01", Math.Max(positions.Count, 1), true);
            chrome.Show(PreGameScreen.Camera);
        }

        /// <summary>Экран «Ракурсы эталона» (S146, T109zc2): путь окна — карточка, «Ракурс ›»,
        /// затем «Ракурсы ›»; число ракурсов окно задаёт SetViewsState.</summary>
        internal static void ViewsScreenInto(PreGameChrome chrome, int viewCount)
        {
            CameraScreenInto(chrome, AllNinePositions());
            chrome.SetViewsState(viewCount, "c03");
            chrome.Show(PreGameScreen.Views);
        }

        /// <summary>Девять положений ракурса 1-9 (без видео, S146).</summary>
        internal static List<int> AllNinePositions()
        {
            var list = new List<int>();
            for (var i = 1; i <= 9; i++)
            {
                list.Add(i);
            }

            return list;
        }

        /// <summary>Экраны прогона узкого корня 990 на 780 (пункт 3 брифа T109lt3): все экраны
        /// новой раскладки, карточка записи и «Ракурс» в состояниях карточки; пункт 2 брифа
        /// T109lt4 — экраны профилей (S147) во всех состояниях.</summary>
        internal static IEnumerable<(string Label, Action<PreGameChrome> Feed, Action<PreGameChrome, Grid>? Interact)> NarrowScreens()
        {
            yield return ("Главное меню", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Menu); }, null);
            yield return ("Стиль, страница 1", chrome => CatalogIntoStyles(chrome), null);
            yield return ("Стиль, страница 2", chrome => CatalogIntoStyles(chrome), TurnStylesForward);
            yield return ("Стиль, страница 3", chrome => CatalogIntoStyles(chrome), TurnStylesForwardTwice);
            yield return ("Записи, базовые, страница 1", chrome => CatalogIntoRecords(chrome), null);
            yield return ("Записи, базовые, последняя страница", chrome => CatalogIntoRecords(chrome), (chrome, root) => chrome.ShowLastPage());
            yield return ("Записи, полные, страница 1", chrome => CatalogIntoRecords(chrome), (chrome, root) => chrome.SetClass(false, true));
            yield return ("Карточка записи: три исполнения, парный режим", chrome => RecordCardInto(chrome, true, true), null);
            yield return ("Карточка записи: одно исполнение, вне парного", chrome => RecordCardInto(chrome, false, false), null);
            yield return ("Ракурс: девять положений", chrome => CameraScreenInto(chrome, AllNinePositions()), null);
            yield return ("Ракурс: положения 1, 3, 5, 7", chrome => CameraScreenInto(chrome, new List<int> { 1, 3, 5, 7 }), null);
            yield return ("Кто играет: три профиля", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Profiles); }, null);
            yield return ("Кто играет: десять профилей, страница 1", chrome => { PagedProfilesInto(chrome); chrome.Show(PreGameScreen.Profiles); }, null);
            yield return ("Кто играет: десять профилей, страница 2", chrome => { PagedProfilesInto(chrome); chrome.Show(PreGameScreen.Profiles); }, (chrome, root) => chrome.TurnPage(1));
            yield return ("Профиль: шесть плиток", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Profile); }, null);
            yield return ("Изменить: поле имени", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Profile); chrome.SetSensor(true); chrome.OpenProfileEdit(); }, null);
            yield return ("Цвет: шесть пятен", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Profile); chrome.OpenProfileEdit(); chrome.Show(PreGameScreen.ProfileColours); }, null);
            yield return ("Удалить: подтверждение", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Profile); chrome.Show(PreGameScreen.ProfileDelete); }, null);
            yield return ("История: три попытки, одна страница", chrome => { DemoProfilesInto(chrome); chrome.SetHistory(ShortHistory()); chrome.Show(PreGameScreen.History); }, null);
            yield return ("История: 22 попытки, страница 1", chrome => DemoHistoryInto(chrome), null);
            yield return ("История: 22 попытки, последняя страница", chrome => DemoHistoryInto(chrome), TurnRowForwardTwice);
            yield return ("Что потренировать: варианты по демо-истории", chrome => RecommendationsInto(chrome), null);
            yield return ("Что потренировать: десять вариантов, страница 1", chrome => ManyRecommendationsInto(chrome), null);
            yield return ("Что потренировать: десять вариантов, страница 2", chrome => ManyRecommendationsInto(chrome), TurnRowForward);
            yield return ("Мерки: таблица", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Measures); }, null);
            // экраны сцены в сетке (S112-S118, T109t4): все состояния на узком корне
            yield return ("Проверка сцены", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneCheck); chrome.SetSceneCheck(1, 3, string.Empty); }, null);
            yield return ("Проверка сцены: ошибка выше допуска", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneCheck); chrome.SetSceneCheckOverTolerance(true); chrome.SetSceneCheck(0, 3, "Средняя ошибка 16.3 см — точность ниже допуска"); }, null);
            yield return ("Параметры сцены: со сценой", chrome => { DemoProfilesInto(chrome); chrome.SetScene(DemoScene()); chrome.Show(PreGameScreen.SceneParams); }, null);
            yield return ("Параметры сцены: без сцены", chrome => { DemoProfilesInto(chrome); chrome.SetScene(SceneSettings.Empty); chrome.Show(PreGameScreen.SceneParams); }, null);
            yield return ("Полная настройка: диагональ", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneSetup); }, null);
            yield return ("Полная настройка: готовность", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneSetup); chrome.SetSceneSetupStep(SceneSetupStep.Ready); }, null);
            yield return ("Полная настройка: шаг места", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneSetup); chrome.SetSceneSetupStep(SceneSetupStep.Place); chrome.SetSceneSetupPlaceHint("Сместитесь на шаг влево", "Осталось 40 см"); }, null);
            yield return ("Полная настройка: показы точек", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneSetup); chrome.SetSceneSetupStep(SceneSetupStep.Points); }, null);
            yield return ("Полная настройка: повтор показа", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneSetup); chrome.SetSceneSetupStep(SceneSetupStep.Retry); }, null);
            yield return ("Полная настройка: точность низка", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneSetup); chrome.SetSceneSetupStep(SceneSetupStep.AccuracyLow); chrome.SetSceneSetupResult("Точность низка (12 см)"); }, null);
            yield return ("Полная настройка: настроено", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneSetup); chrome.SetSceneSetupStep(SceneSetupStep.Done); }, null);
            yield return ("3D сцена", chrome => { DemoProfilesInto(chrome); chrome.SetScene(DemoScene()); chrome.Show(PreGameScreen.Scene3d); }, null);
        }

        /// <summary>Экран обучения (T109ze, S82): как окно — «Показ» с наставником, шаг
        /// шагом регрессии раскладки (ShowTutorialStep). Повторно используют
        /// HintAboveBandZoneTests и T112z-e4-c-b.</summary>
        internal static void TutorialInto(PreGameChrome chrome, TutorialStep step)
        {
            DemoProfilesInto(chrome);
            chrome.Show(PreGameScreen.Tutorial);
            chrome.SetTutorialSpeaker(true);
            LayoutFitsAsserts.ShowTutorialStep(chrome, step);
        }

        /// <summary>Ряд второго ракурса экрана «Ракурс» (S146): «Второй ›» из «Ракурсов
        /// эталона» возвращает на «Ракурс» с «Основной ›». Повторно используют
        /// HintAboveBandZoneTests и T112z-e4-c-b.</summary>
        internal static void SecondCameraRowInto(PreGameChrome chrome)
        {
            CameraScreenInto(chrome, AllNinePositions());
            chrome.OpenSecondRow();
        }

        /// <summary>Экраны с полосой вне каталога NarrowScreens (T112z-e4-b): «Ракурсы
        /// эталона», ряд второго ракурса, обучение (шаги наведения и кивка). Повторно
        /// использует T112z-e4-c-b.</summary>
        internal static IEnumerable<(string Label, Action<PreGameChrome> Feed, Action<PreGameChrome, Grid>? Interact)> BandScreensExtra()
        {
            yield return ("Ракурсы эталона: два ракурса", chrome => ViewsScreenInto(chrome, 2), null);
            yield return ("Ракурс: ряд второго ракурса", SecondCameraRowInto, null);
            yield return ("Обучение: наведение", chrome => TutorialInto(chrome, TutorialStep.Point), null);
            yield return ("Обучение: кивок", chrome => TutorialInto(chrome, TutorialStep.Nod), null);
        }

        /// <summary>Экран предложения показа (S106, T109o2): путь окна — карточка записи,
        /// строка «Старта» с предложением показа уводит на PreviewOffer
        /// (tools/player/Features/RecordCardStart.cs:91). Повторно используют
        /// HeaderVoiceHalosTests и HintAboveBandZoneTests.</summary>
        internal static void PreviewOfferInto(PreGameChrome chrome)
        {
            RecordCardInto(chrome, false, false);
            chrome.Show(PreGameScreen.PreviewOffer);
        }

        /// <summary>Экран «Показ закончен» (S106, T109o2): после показа окно вызывает
        /// ShowPreviewDoneScreen → Show(PreviewDone) (tools/player/MainWindow.Media.cs:50).
        /// Повторно используют HeaderVoiceHalosTests и HintAboveBandZoneTests.</summary>
        internal static void PreviewDoneInto(PreGameChrome chrome)
        {
            RecordCardInto(chrome, false, false);
            chrome.Show(PreGameScreen.PreviewDone);
        }

        /// <summary>Экраны голоса вне каталога NarrowScreens (T112z-e4-c-b): «Ракурсы
        /// эталона», предложение показа, «Показ закончен», обучение (шаг наведения).
        /// Повторно используют HeaderVoiceHalosTests.</summary>
        internal static IEnumerable<(string Label, Action<PreGameChrome> Feed, Action<PreGameChrome, Grid>? Interact)> VoiceScreensExtra()
        {
            yield return ("Ракурсы эталона: два ракурса", chrome => ViewsScreenInto(chrome, 2), null);
            yield return ("Показ: предложение", PreviewOfferInto, null);
            yield return ("Показ: закончен", PreviewDoneInto, null);
            yield return ("Обучение: наведение", chrome => TutorialInto(chrome, TutorialStep.Point), null);
        }

        /// <summary>Каталог игры по specs/player (RecordCatalog.LoadGame, как у снимков и обычного
        /// запуска), открыт стиль LO; корень данных — временный каталог без data (каталог не
        /// создаётся): эталоны и видео не читаются, записи без Stats и без видео.</summary>
        internal static List<RecordEntry> GameCatalogInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                Path.Combine(Path.GetTempPath(), "dancelab-tests-no-data"));
            chrome.SetRecords(catalog, "LO");
            return catalog;
        }

        /// <summary>Известная сцена для экранов сцены (T109t4): демо-экран 65″ (GestureDemo.Scene),
        /// пол 1,2 метра, направление 0, точка игрока (0; 0,95; 0), проверка 0,05 метра —
        /// как DemoSceneParams окна (MainWindow.cs).</summary>
        internal static SceneSettings DemoScene() => SceneSettings.Empty
            .WithScreen(GestureDemo.Scene, DateTime.UtcNow)
            .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
            .WithFacing(0.0, new Vec3(0.0, 0.95, 0.0))
            .WithCheck(0.05, DateTime.UtcNow);

        /// <summary>Каталог и экран «Стиль» (S143): страница 1, стиль LO выбран.</summary>
        internal static void CatalogIntoStyles(PreGameChrome chrome)
        {
            GameCatalogInto(chrome);
            chrome.Show(PreGameScreen.Styles);
        }

        /// <summary>Каталог и экран «Записи» (S144): вкладка базовых, страница 1.</summary>
        internal static void CatalogIntoRecords(PreGameChrome chrome)
        {
            GameCatalogInto(chrome);
            chrome.Show(PreGameScreen.Records);
        }

        /// <summary>Дубль TakesOf окна (MainWindow.cs): исполнения связки записи — тот же стиль,
        /// класс и номер; полный танец — единственное исполнение сам.</summary>
        internal static List<RecordEntry> TakesOf(List<RecordEntry> catalog, RecordEntry entry)
        {
            if (entry.Full)
            {
                return new List<RecordEntry> { entry };
            }

            var takes = catalog.Where(e => !e.Full
                && e.GenreCode == entry.GenreCode
                && e.Advanced == entry.Advanced
                && e.TypeNo == entry.TypeNo).ToList();
            takes.Sort(PreGameChrome.CompareTakes);
            return takes;
        }
    }
}
