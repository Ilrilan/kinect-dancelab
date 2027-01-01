// PreGameChrome.Navigation.cs — навигация: Show, GoBack, страницы, хлебные крошки.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Navigation» в partial-класс, без изменения кода.
// Чистые таблицы вынесены в отдельные типы (T111f8sl4): BandFrameScreens, BackRoutes,
// ScreenTitles, BackButtonLabels. Сущности вынесены (T111f8sl27): ElementMover,
// ScreenPanelsVisibility, ScreenRebuilds, NoButtonPlacement.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    /// <summary>
    /// Часть класса PreGameChrome: навигация: Show, GoBack, страницы, хлебные крошки (specs/player/pre-game.md,
    /// specs/player/layout-gesture.md). Вынесено из PreGameChrome.cs (T111f5d1); чистые таблицы — отдельные
    /// типы (T111f8sl4), сущности — отдельные типы (T111f8sl27), видимость панелей — словарь (T112s-c2).
    /// </summary>
    internal sealed partial class PreGameChrome : IScreenPagingHost
    {
        /// <summary>Перенос элемента в новую панель (S112, T110s2): логика в ElementMover.Move
        /// (T111f8sl27); обвязка осталась — MoveTo зовут части класса (SceneSetup).</summary>
        private static void MoveTo(FrameworkElement element, Panel target)
        {
            ElementMover.Move(element, target);
        }
        /// <summary>Показ и скрытие фиксированных панелей по экрану (S140): набор панелей
        /// экранов до трека, ScreenPanelsVisibility (T111f8sl27); тип без состояния, строится
        /// на вызов. Регистрация панелей в одном месте (T112s-c2): одна запись на панель,
        /// порядок записей равен порядку членов PanelId, полноту стерегёт конструктор.</summary>
        private ScreenPanelsVisibility PanelsVisibility => new ScreenPanelsVisibility(
            new Dictionary<PanelId, UIElement>
            {
                [PanelId.Login] = loginScreen,
                [PanelId.Measures] = measuresScreen,
                [PanelId.Mentor] = tutorialView.MentorPanel,
                [PanelId.SceneCheck] = sceneCheckScreen,
                [PanelId.SceneSetup] = sceneSetupScreenView.Screen,
                [PanelId.Scene3d] = scene3dScreen,
                [PanelId.SceneParamsTable] = sceneParamsTable,
                [PanelId.PointsLayer] = sceneSetupScreenView.PointsLayer,
                [PanelId.TopStrip] = sceneSetupTopStrip,
            },
            statusHint);
        /// <summary>Перестройки по экрану (S140): перечень Rebuild-вызовов одной смены экрана,
        /// ScreenRebuilds (T111f8sl27); таблица строится лениво — инициализатор поля не может
        /// звать методы экземпляра.</summary>
        private ScreenRebuilds? screenRebuilds;

        /// <summary>Таблица «экран — перестройка»: перестройки — закрытые методы класса.</summary>
        private ScreenRebuilds ScreenRebuildsTable => screenRebuilds ??= new ScreenRebuilds(new Dictionary<PreGameScreen, Action>
        {
            [PreGameScreen.Menu] = RebuildMenu,
            [PreGameScreen.Styles] = RebuildStyles,
            [PreGameScreen.Records] = RebuildRecords,
            [PreGameScreen.Record] = RebuildRecord, // карточка записи двумя рядами целей (S145, T109lc)
            [PreGameScreen.Camera] = RebuildCamera, // экран положений ракурса (S146, T109lc)
            [PreGameScreen.Views] = RebuildViews, // экран «Ракурсы эталона» (S146, T109zc2)
            [PreGameScreen.Profiles] = RebuildProfiles, // «Кто играет» (S147, T109ld)
            [PreGameScreen.Profile] = RebuildProfile,
            [PreGameScreen.ProfileEdit] = RebuildProfileEdit,
            [PreGameScreen.ProfileColours] = RebuildProfileColours,
            [PreGameScreen.ProfileDelete] = RebuildProfileDelete,
            [PreGameScreen.History] = RebuildHistory,
            [PreGameScreen.NextUp] = RebuildNextUp,
            [PreGameScreen.Measures] = RebuildMeasures,
            [PreGameScreen.SceneCheck] = RebuildSceneCheck, // быстрая проверка в сетке жестов (S114, T109t4)
            [PreGameScreen.SceneParams] = RebuildSceneParams, // параметры сцены (S117, T109t1)
            [PreGameScreen.SceneSetup] = RebuildSceneSetup, // полная настройка сцены (S112, T109t2)
            [PreGameScreen.Scene3d] = RebuildScene3d, // 3D сцена (S118, T109t2)
            [PreGameScreen.Settings] = RebuildSettings, // настройки (specs/player/settings.md, S2, T110ae3)
            [PreGameScreen.Tutorial] = RebuildTutorial, // обучение в сетке жестов (раскладка «Обучение», T109ze)
            [PreGameScreen.PreviewOffer] = RebuildPreviewOffer, // предложение показа (S106, T109o2)
            [PreGameScreen.PreviewDone] = RebuildPreviewDone, // «Показ закончен» (S106, T109o2)
        });
        /// <summary>Текст шапки (заголовок экрана) — для проверок регрессии (S142, T96).</summary>
        public string HeaderText => headerView.Breadcrumbs.Text;
        /// <summary>Открывает последнюю страницу листания карточек (T98, раздел 12): состояние
        /// снимка library-full-last.</summary>
        public void ShowLastPage()
        {
            var pageCount = PageCount();
            if (pageCount > 0)
            {
                recordsPage = pageCount - 1;
                if (CurrentScreen == PreGameScreen.Records)
                {
                    RebuildRecords();
                }
            }
        }
        /// <summary>Число страниц карточек открытой вкладки (S144; T98, раздел 12).</summary>
        private int PageCount()
        {
            var count = BuildCards(genreCode, classAdvanced, classFull).Count;
            return (count + CardsPerPage - 1) / CardsPerPage;
        }
        /// <summary>Показывает экран до трека (S140, T68, T71, T72a): вход, главное меню, стиль,
        /// записи, карточка записи, экраны профилей, обучение.</summary>
        public void Show(PreGameScreen screen, string? remeasureProfileId = null)
        {
            // рамка первым действием (T110y1, T110y2, T110y3a, T110y3b): перечень экранов
            // рамки в BandFrameScreens (T111f8sl4); вход (и неоткрытая более заглушка,
            // T110y3c) — без рамки
            band.UseBandFrame(BandFrameScreens.Includes(screen));
            // вход в поддерево профилей с чужого экрана запоминает, куда ведёт «‹ Назад» (S67, S142);
            // возврат с входа в режиме перезаписи экран возврата не меняет: «Назад» ведёт туда,
            // откуда профили были открыты до перезаписи (S67)
            if (ProfilesLibrary.IsProfileScreen(screen) && !ProfilesLibrary.IsProfileScreen(CurrentScreen) && !remeasureMode)
            {
                ProfileReturnScreen = CurrentScreen;
            }

            CurrentScreen = screen;
            UpdateHeaderTargetTags(); // плашки шапки вне целей на шаге показов настройки (T110y3b)
            if (band.IsBandFrame)
            {
                // на экранах рамки, пока строку не заняло особое сообщение экрана, стоит
                // подсказка жестов из словаря (правка первого контура T110y1b); сообщение,
                // оставшееся от прежнего экрана, сбрасывается
                SetStatusLine(string.Empty);
            }

            remeasureMode = remeasureProfileId != null;
            remeasureName = remeasureMode ? ProfileById(remeasureProfileId!)?.Name ?? string.Empty : string.Empty;
            paging.ResetOnShow(screen); // вход на экран — первая страница (S142, контракт «Листание»)

            PanelsVisibility.Show(screen, sceneSetupStep); // показ и скрытие панелей экранов (S140, T111f8sl27)
            if (screen == PreGameScreen.Profile
                && selectedProfileId == null && profileState.CurrentId != null)
            {
                // на «Профиле» без выбора показан текущий профиль (S67, T72a)
                selectedProfileId = profileState.CurrentId;
            }

            // кнопки-аксессоры экранов ставят перестройки и сбрасываются при любой смене экрана:
            // после ухода с экрана они дают null (замечание критика T110ac, пункт 6, T110ae3)
            sceneSetupDoneButton = null;
            settingsMinusButton = null;
            settingsPlusButton = null;

            ScreenRebuildsTable.Run(screen); // перестройка экрана по таблице ScreenRebuilds (T111f8sl27)

            if (screen == PreGameScreen.Record || screen == PreGameScreen.Camera)
            {
                UpdateRecordStatusLine(); // сведения записи и «Ракурса» (S145, S146)
            }
            else if (!ProfilesLibrary.IsProfileScreen(screen))
            {
                // профильные экраны ведут строку состояния сами (S147), прочим она пуста;
                // «Параметры сцены» без сцены зовут ответить кивком (S121, T110b);
                // «Записи»: индикатор страницы у ряда (ux-menu, замечание 2, T112z-e3-b);
                // «Ракурсы эталона»: слово про голос добавляет общее правило (HintTextFor,
                // шлюз голоса S84) — безусловной сборки больше нет (ревью T112z-e3-b, п. 7)
                recordStatusText = string.Empty;
                SetStatusLine(screen == PreGameScreen.SceneParams && !SceneKnown
                    ? SceneParamsEmptyHint
                    : screen == PreGameScreen.Records ? RecordsPageHint()
                    : string.Empty); // пустая строка на экране рамки — подсказка жестов (T110y1b)
            }

            if (screen == PreGameScreen.Login)
            {
                // ключ ряда сбрасывается (T110z4): ряд должен собраться заново, чтобы вопрос
                // экрана вернулся сразу при показе, а не при следующем тике
                loginButtonsKey = null;
                UpdateLogin();
            }

            SetBreadcrumbs();
            ScreenShown?.Invoke(screen); // окно ведёт модель по переходам экрана профиля (T103d2b)
        }
        /// <summary>«‹ Назад» шапки (S142): текст уровня решает, куда вести, и там же «нет» головой.
        /// Таблица переходов в BackRoutes (T111f8sl4).</summary>
        public void GoBack()
        {
            BackRoutes.Run(CurrentScreen, screen => Show(screen), () => LibraryRequested?.Invoke(),
                CameraRowBack, () => secondRowOpen = false, () => ProfileClosed?.Invoke(), CancelEditor);
        }
        /// <summary>Листание страниц экранов (T111f8pgn1): состояние и операции окна
        /// приходят поверхностью IScreenPagingHost, реализованной явно ниже.</summary>
        private ScreenPaging? pagingField;
        /// <summary>Листание страниц экранов: ленивый экземпляр (образец DuoLayoutView).</summary>
        private ScreenPaging paging => pagingField ??= new ScreenPaging(this);
        /// <summary>Есть ли листаемый список на текущем экране (T110y2, S149; T110y3a): «Стиль»,
        /// «Ракурс», «Кто играет», «Записи», «История», «Что потренировать»; переходник
        /// к ScreenPaging.HasPages (T111f8pgn1).</summary>
        public bool HasPages => paging.HasPages;
        /// <summary>Есть ли следующая страница у листаемого списка текущего экрана (T110y2, S149; T110y3a).</summary>
        public bool CanTurnForward => paging.CanTurnForward;
        /// <summary>Есть ли предыдущая страница у листаемого списка текущего экрана (T110y2, S149; T110y3a).</summary>
        public bool CanTurnBackward => paging.CanTurnBackward;
        /// <summary>Листание листаемого списка текущего экрана (T110y2, S149; T110y3a): переходник
        /// к ScreenPaging.TurnPage (T111f8pgn1).</summary>
        public void TurnPage(int delta) => paging.TurnPage(delta);
        // --- явная реализация IScreenPagingHost (T111f8pgn1): счётчики страниц, числа
        // --- страниц и перевороты остаются в классе, тип зовёт их через поверхность
        PreGameScreen IScreenPagingHost.CurrentScreen => CurrentScreen;
        int IScreenPagingHost.StylesPage { get => stylesPage; set => stylesPage = value; }
        int IScreenPagingHost.RecordsPage { get => recordsPage; set => recordsPage = value; }
        int IScreenPagingHost.ProfilesPage { get => profilesPage; set => profilesPage = value; }
        int IScreenPagingHost.CameraPage { get => cameraPage; set => cameraPage = value; }
        int IScreenPagingHost.HistoryPage { get => historyPage; set => historyPage = value; }
        int IScreenPagingHost.NextUpPage { get => nextUpPage; set => nextUpPage = value; }
        int IScreenPagingHost.CountStylesPages() => CountStylesPages();
        int IScreenPagingHost.CountCameraPages() => CountCameraPages();
        int IScreenPagingHost.CountProfilesPages() => CountProfilesPages();
        int IScreenPagingHost.PageCount() => PageCount();
        int IScreenPagingHost.HistoryCount => history.Count;
        int IScreenPagingHost.RecommendationsCount => recommendations.Count;
        int IScreenPagingHost.ListRowsPerPage => ListRowsPerPage;
        void IScreenPagingHost.TurnStylesPage(int delta) => TurnStylesPage(delta);
        void IScreenPagingHost.TurnRecordsPage(int delta) => TurnRecordsPage(delta);
        void IScreenPagingHost.TurnProfilesPage(int delta) => TurnProfilesPage(delta);
        void IScreenPagingHost.TurnCameraPage(int delta) => TurnCameraPage(delta);
        void IScreenPagingHost.TurnHistoryPage(int delta) => TurnHistoryPage(delta);
        void IScreenPagingHost.TurnNextUpPage(int delta) => TurnNextUpPage(delta);
        /// <summary>Шапка по текущему экрану (S142): слева «Нет» (S155, T155) и «‹ Назад»
        /// с текстом уровня, по центру заголовок экрана, справа индикатор голоса; на входе
        /// и в главном меню «Назад» нет.</summary>
        private void SetBreadcrumbs()
        {
            // кнопка «Нет» (S155, T155): первое место слева, видна на экране, у состояния
            // которого в таблице переходов есть строка Cancel; своя подписка Click не нужна —
            // команда Cancel ведёт таблица (PointerInput и жесты нажимают наведённую цель)
            if (noButton.Parent == null)
            {
                // первичная укладка кнопки «Нет» в NoButtonPlacement (T111f8sl27): разметка,
                // содержание, команда Cancel и привязки пересчёта отступов плашек
                NoButtonPlacement.PlaceOnce(noButton, backButton, header, ref backLayoutHooked, UpdatePlateOffsets);
            }

            noButton.Visibility = NoButtonShown(CurrentScreen) ? Visibility.Visible : Visibility.Collapsed;
            UpdatePlateOffsets(); // отступы плашек слева по видимой «Нет» (S155, T155)
            // кнопка звука обучения (S81): только на обучении
            headerView.TutorialSoundButton.Visibility = CurrentScreen == PreGameScreen.Tutorial ? Visibility.Visible : Visibility.Collapsed;
            // индикатор голоса (S86, S88; T111f11c): виден там, где микрофон слушает, все экраны до игры, кроме входа и главного меню
            var voiceScreen = CurrentScreen != PreGameScreen.Login && CurrentScreen != PreGameScreen.Menu;
            headerView.VoiceButton.Visibility = voiceScreen ? Visibility.Visible : Visibility.Collapsed;
            headerView.VoiceBox.Visibility = voiceScreen ? Visibility.Visible : Visibility.Collapsed;
            // «‹ Назад» (S142): на входе и в главном меню кнопки нет, на остальных текст по
            // уровню; на быстрой проверке шапка общая — «‹ Главное» (S114, T109t4)
            backButton.Visibility = CurrentScreen == PreGameScreen.Login || CurrentScreen == PreGameScreen.Menu
                ? Visibility.Collapsed
                : Visibility.Visible;
            backButton.Content = GameStyle.MakeText(
                BackButtonLabels.For(CurrentScreen, ProfileReturnScreen, editBack, editBackCloses),
                15, GameStyle.Solid(GameStyle.TextColor));
            // заголовок по экрану: чистая таблица ScreenTitles (T111f8sl4); название записи
            // карточки даёт RecordTitle (S145, уточнение 18.12.2026; T109lm)
            headerView.Breadcrumbs.Text = ScreenTitles.For(CurrentScreen, stubTitle, genreCode,
                currentRecord == null ? null : RecordTitle(currentRecord), history.Count);
            if (CurrentScreen == PreGameScreen.Camera && secondRowOpen)
            {
                // ряд второго ракурса подписан в титуле (ux-scene, замечание 9, T112z-e3-b)
                headerView.Breadcrumbs.Text = "Второй ракурс";
            }
        }

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Экран, с которого открыты профили: «Назад» возвращает на него (S67, T72a).</summary>
        public PreGameScreen ProfileReturnScreen { get; private set; } = PreGameScreen.Records;
    }
}
