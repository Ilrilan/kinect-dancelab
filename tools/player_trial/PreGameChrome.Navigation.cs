// PreGameChrome.Navigation.cs — навигация: Show, GoBack, страницы, хлебные крошки.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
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

namespace PlayerTrial
{
    /// <summary>
    /// Часть класса PreGameChrome: навигация: Show, GoBack, страницы, хлебные крошки (specs/player/trial-pre-game.md,
    /// specs/player/trial-layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome
    {
        /// <summary>Перенос элемента в новую панель (S112, T110s2): логика в ElementMover.Move
        /// (T111f8sl27); обвязка осталась — MoveTo зовут части класса (SceneSetup).</summary>
        private static void MoveTo(FrameworkElement element, Panel target)
        {
            ElementMover.Move(element, target);
        }
        /// <summary>Показ и скрытие фиксированных панелей по экрану (S140): набор панелей
        /// экранов до трека, ScreenPanelsVisibility (T111f8sl27); тип без состояния, строится
        /// на вызов, элементы берутся с мест.</summary>
        private ScreenPanelsVisibility PanelsVisibility => new ScreenPanelsVisibility(
            loginScreen, measuresScreen, statusHint, tutorialMentorPanel, sceneCheckScreen,
            sceneSetupScreen, scene3dScreen, sceneParamsTable, sceneSetupPointsLayer, sceneSetupTopStrip);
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
            [PreGameScreen.Settings] = RebuildSettings, // настройки (specs/player/trial-settings.md, S2, T110ae3)
            [PreGameScreen.Tutorial] = RebuildTutorial, // обучение в сетке жестов (раскладка «Обучение», T109ze)
            [PreGameScreen.PreviewOffer] = RebuildPreviewOffer, // предложение показа (S106, T109o2)
            [PreGameScreen.PreviewDone] = RebuildPreviewDone, // «Показ закончен» (S106, T109o2)
        });
        /// <summary>Текст шапки (заголовок экрана) — для проверок регрессии (S142, T96).</summary>
        public string HeaderText => breadcrumbs.Text;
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
            UseBandFrame(BandFrameScreens.Includes(screen));
            // вход в поддерево профилей с чужого экрана запоминает, куда ведёт «‹ Назад» (S67, S142);
            // возврат с входа в режиме перезаписи экран возврата не меняет: «Назад» ведёт туда,
            // откуда профили были открыты до перезаписи (S67)
            if (IsProfileScreen(screen) && !IsProfileScreen(CurrentScreen) && !remeasureMode)
            {
                ProfileReturnScreen = CurrentScreen;
            }

            CurrentScreen = screen;
            UpdateHeaderTargetTags(); // плашки шапки вне целей на шаге показов настройки (T110y3b)
            if (bandFrame)
            {
                // на экранах рамки, пока строку не заняло особое сообщение экрана, стоит
                // подсказка жестов из словаря (правка первого контура T110y1b); сообщение,
                // оставшееся от прежнего экрана, сбрасывается
                SetStatusLine(string.Empty);
            }

            remeasureMode = remeasureProfileId != null;
            remeasureName = remeasureMode ? ProfileById(remeasureProfileId!)?.Name ?? string.Empty : string.Empty;
            if (screen == PreGameScreen.Styles)
            {
                stylesPage = 0; // вход на экран — первая страница (S142, контракт «Листание»)
            }

            if (screen == PreGameScreen.Records)
            {
                recordsPage = 0; // вход на экран — первая страница (S142, контракт «Листание»)
            }

            if (screen == PreGameScreen.Profiles)
            {
                profilesPage = 0; // вход на экран — первая страница (S147, контракт «Листание»)
            }

            if (screen == PreGameScreen.Camera)
            {
                cameraPage = 0; // вход на экран — первая страница (S146, контракт «Листание», T110y2)
            }

            if (screen == PreGameScreen.History)
            {
                historyPage = 0;
            }

            if (screen == PreGameScreen.NextUp)
            {
                nextUpPage = 0;
            }

            PanelsVisibility.Show(screen, sceneSetupStep); // показ и скрытие панелей экранов (S140, T111f8sl27)
            if (screen == PreGameScreen.Profile
                && selectedProfileId == null && profileState.CurrentId != null)
            {
                // на «Профиле» без выбора показан текущий профиль (S67, T72a)
                selectedProfileId = profileState.CurrentId;
            }

            // вопроса на новом экране нет, пока его не поставит перестройка экрана-вопроса
            // (S121, T110b); Show — единый вход смены экрана, перестройки ставят вопрос после него
            HeadAnswer = (null, null);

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
            else if (!IsProfileScreen(screen))
            {
                // профильные экраны ведут строку состояния сами (S147), прочим она пуста;
                // «Параметры сцены» без сцены зовут ответить кивком (S121, T110b)
                recordStatusText = string.Empty;
                SetStatusLine(screen == PreGameScreen.SceneParams && !SceneKnown
                    ? SceneParamsEmptyHint
                    : string.Empty); // пустая строка на экране рамки — подсказка жестов (T110y1b)
            }

            if (screen == PreGameScreen.Login)
            {
                // ключ ряда сбрасывается (T110z4): Show выше снял HeadAnswer, ряд должен собраться
                // заново, чтобы вопрос экрана вернулся сразу при показе, а не при следующем тике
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
        /// <summary>Есть ли листаемый список на текущем экране (T110y2, S149; T110y3a): «Стиль»,
        /// «Ракурс», «Кто играет», «Записи», «История», «Что потренировать»; листаемому нужны
        /// поля 0,113 H и индикатор (у «Записей», «Истории» и «Что потренировать» — на высоте
        /// ряда карточек).</summary>
        public bool HasPages
        {
            get
            {
                switch (CurrentScreen)
                {
                    case PreGameScreen.Styles:
                    case PreGameScreen.Camera:
                    case PreGameScreen.Profiles:
                    case PreGameScreen.Records:
                    case PreGameScreen.History:
                    case PreGameScreen.NextUp:
                        return true;
                    default:
                        return false;
                }
            }
        }
        /// <summary>Есть ли следующая страница у листаемого списка текущего экрана (T110y2, S149; T110y3a).</summary>
        public bool CanTurnForward
        {
            get
            {
                switch (CurrentScreen)
                {
                    case PreGameScreen.Styles:
                        return stylesPage < CountStylesPages() - 1;
                    case PreGameScreen.Camera:
                        return cameraPage < CountCameraPages() - 1;
                    case PreGameScreen.Profiles:
                        return profilesPage < CountProfilesPages() - 1;
                    case PreGameScreen.Records:
                        return recordsPage < PageCount() - 1;
                    case PreGameScreen.History:
                        return historyPage < (history.Count + ListRowsPerPage - 1) / ListRowsPerPage - 1;
                    case PreGameScreen.NextUp:
                        return nextUpPage < (recommendations.Count + ListRowsPerPage - 1) / ListRowsPerPage - 1;
                    default:
                        return false;
                }
            }
        }
        /// <summary>Есть ли предыдущая страница у листаемого списка текущего экрана (T110y2, S149; T110y3a).</summary>
        public bool CanTurnBackward
        {
            get
            {
                switch (CurrentScreen)
                {
                    case PreGameScreen.Styles:
                        return stylesPage > 0;
                    case PreGameScreen.Camera:
                        return cameraPage > 0;
                    case PreGameScreen.Profiles:
                        return profilesPage > 0;
                    case PreGameScreen.Records:
                        return recordsPage > 0;
                    case PreGameScreen.History:
                        return historyPage > 0;
                    case PreGameScreen.NextUp:
                        return nextUpPage > 0;
                    default:
                        return false;
                }
            }
        }
        /// <summary>Листание листаемого списка текущего экрана (T110y2, S149; T110y3a): «Стиль»,
        /// «Ракурс», «Кто играет», «Записи», «История», «Что потренировать»; шаг −1 или +1.
        /// Событие переворота от листания у края и листание голосом (T110x2).</summary>
        public void TurnPage(int delta)
        {
            switch (CurrentScreen)
            {
                case PreGameScreen.Styles:
                    TurnStylesPage(delta);
                    break;
                case PreGameScreen.Camera:
                    TurnCameraPage(delta);
                    break;
                case PreGameScreen.Profiles:
                    TurnProfilesPage(delta);
                    break;
                case PreGameScreen.Records:
                    TurnRecordsPage(delta);
                    break;
                case PreGameScreen.History:
                    TurnHistoryPage(delta);
                    break;
                case PreGameScreen.NextUp:
                    TurnNextUpPage(delta);
                    break;
            }
        }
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
            tutorialSoundButton.Visibility = CurrentScreen == PreGameScreen.Tutorial ? Visibility.Visible : Visibility.Collapsed;
            // индикатор голоса (S86): виден на экранах стиля, записей, карточки записи, экранах
            // профилей и обучения
            var voiceScreen = CurrentScreen == PreGameScreen.Styles || CurrentScreen == PreGameScreen.Records
                || CurrentScreen == PreGameScreen.Record || CurrentScreen == PreGameScreen.Tutorial
                || IsProfileScreen(CurrentScreen);
            voiceButton.Visibility = voiceScreen ? Visibility.Visible : Visibility.Collapsed;
            voiceBox.Visibility = voiceScreen ? Visibility.Visible : Visibility.Collapsed;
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
            breadcrumbs.Text = ScreenTitles.For(CurrentScreen, stubTitle, genreCode,
                currentRecord == null ? null : RecordTitle(currentRecord));
        }

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Экран, с которого открыты профили: «Назад» возвращает на него (S67, T72a).</summary>
        public PreGameScreen ProfileReturnScreen { get; private set; } = PreGameScreen.Records;
    }
}
