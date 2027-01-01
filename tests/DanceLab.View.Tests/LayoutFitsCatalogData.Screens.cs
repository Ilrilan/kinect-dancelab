// T112z-e4-c-c: данные-фабрики, часть 2 — перечни экранов (NarrowScreens,
// BandScreensExtra, VoiceScreensExtra) и помощники входа на экраны обучения,
// второго ряда ракурса, предложения показа и «Показ закончен» (замечание 5
// первого контура: файл разбит по смыслу, каждый в пределах 200 строк кода).
// Часть 1 — LayoutFitsCatalogData.cs.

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
    /// <summary>Данные-фабрики, часть 2 (T112z-e4-c-c): перечни экранов — общий каталог
    /// узкого корня NarrowScreens и экраны вне его BandScreensExtra/VoiceScreensExtra —
    /// и помощники входа: обучение, ряд второго ракурса, предложение показа,
    /// «Показ закончен».</summary>
    internal static partial class LayoutFitsCatalogData
    {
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
        /// (tools/player/Features/RecordCardStart.cs:91). Новый помощник T112z-e4-c-b,
        /// читается HeaderVoiceHalosTests (T112z-e4-c-c).</summary>
        internal static void PreviewOfferInto(PreGameChrome chrome)
        {
            RecordCardInto(chrome, false, false);
            chrome.Show(PreGameScreen.PreviewOffer);
        }

        /// <summary>Экран «Показ закончен» (S106, T109o2): после показа окно вызывает
        /// ShowPreviewDoneScreen → Show(PreviewDone) (tools/player/MainWindow.Media.cs:50).
        /// Новый помощник T112z-e4-c-b, читается HeaderVoiceHalosTests (T112z-e4-c-c).</summary>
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
    }
}
