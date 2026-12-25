// PreGameChrome.Navigation.cs — навигация: Show, GoBack, страницы, хлебные крошки.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Navigation» в partial-класс, без изменения кода.
// Чистые таблицы вынесены в отдельные типы (T111f8sl4): BandFrameScreens, BackRoutes,
// ScreenTitles, BackButtonLabels.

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
        /// <summary>Перенос элемента в новую панель (S112, T110s2): WPF не переносит сам —
        /// Add на занятого родителя бросает исключение; элемент уже там — ничего не делает.</summary>
        private static void MoveTo(FrameworkElement element, Panel target)
        {
            if (ReferenceEquals(element.Parent, target))
            {
                return;
            }

            (element.Parent as Panel)?.Children.Remove(element);
            target.Children.Add(element);
        }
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

            loginScreen.Visibility = screen == PreGameScreen.Login ? Visibility.Visible : Visibility.Collapsed;
            measuresScreen.Visibility = screen == PreGameScreen.Measures ? Visibility.Visible : Visibility.Collapsed;
            statusHint.Visibility = Visibility.Visible; // подсказка видна и на «Изменить» (правка T110y2f)
            tutorialMentorPanel.Visibility = screen == PreGameScreen.Tutorial ? Visibility.Visible : Visibility.Collapsed;
            sceneCheckScreen.Visibility = screen == PreGameScreen.SceneCheck ? Visibility.Visible : Visibility.Collapsed;
            sceneSetupScreen.Visibility = screen == PreGameScreen.SceneSetup ? Visibility.Visible : Visibility.Collapsed;
            scene3dScreen.Visibility = screen == PreGameScreen.Scene3d ? Visibility.Visible : Visibility.Collapsed;
            sceneParamsTable.Visibility = screen == PreGameScreen.SceneParams ? Visibility.Visible : Visibility.Collapsed;
            sceneSetupPointsLayer.Visibility = screen == PreGameScreen.SceneSetup
                && sceneSetupStep == SceneSetupStep.Points ? Visibility.Visible : Visibility.Hidden;
            sceneSetupTopStrip.Visibility = screen == PreGameScreen.SceneSetup
                && sceneSetupStep == SceneSetupStep.Points ? Visibility.Visible : Visibility.Hidden;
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

            switch (screen)
            {
                case PreGameScreen.Menu:
                    RebuildMenu();
                    break;
                case PreGameScreen.Styles:
                    RebuildStyles();
                    break;
                case PreGameScreen.Records:
                    RebuildRecords();
                    break;
                case PreGameScreen.Record:
                    RebuildRecord(); // карточка записи двумя рядами целей (S145, T109lc)
                    break;
                case PreGameScreen.Camera:
                    RebuildCamera(); // экран положений ракурса (S146, T109lc)
                    break;
                case PreGameScreen.Views:
                    RebuildViews(); // экран «Ракурсы эталона» (S146, T109zc2)
                    break;
                case PreGameScreen.Profiles:
                    RebuildProfiles(); // «Кто играет» (S147, T109ld)
                    break;
                case PreGameScreen.Profile:
                    RebuildProfile();
                    break;
                case PreGameScreen.ProfileEdit:
                    RebuildProfileEdit();
                    break;
                case PreGameScreen.ProfileColours:
                    RebuildProfileColours();
                    break;
                case PreGameScreen.ProfileDelete:
                    RebuildProfileDelete();
                    break;
                case PreGameScreen.History:
                    RebuildHistory();
                    break;
                case PreGameScreen.NextUp:
                    RebuildNextUp();
                    break;
                case PreGameScreen.Measures:
                    RebuildMeasures();
                    break;
                case PreGameScreen.SceneCheck:
                    RebuildSceneCheck(); // быстрая проверка в сетке жестов (S114, T109t4)
                    break;
                case PreGameScreen.SceneParams:
                    RebuildSceneParams(); // параметры сцены (S117, T109t1)
                    break;
                case PreGameScreen.SceneSetup:
                    RebuildSceneSetup(); // полная настройка сцены (S112, T109t2)
                    break;
                case PreGameScreen.Scene3d:
                    RebuildScene3d(); // 3D сцена (S118, T109t2)
                    break;
                case PreGameScreen.Settings:
                    RebuildSettings(); // настройки (specs/player/trial-settings.md, S2, T110ae3)
                    break;
                case PreGameScreen.Tutorial:
                    RebuildTutorial(); // обучение в сетке жестов (раскладка «Обучение», T109ze)
                    break;
                case PreGameScreen.PreviewOffer:
                    RebuildPreviewOffer(); // предложение показа (S106, T109o2)
                    break;
                case PreGameScreen.PreviewDone:
                    RebuildPreviewDone(); // «Показ закончен» (S106, T109o2)
                    break;
                default:
                    break; // вход и заглушка: панелей перестройка не требует
            }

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
                noButton.HorizontalAlignment = HorizontalAlignment.Left;
                noButton.VerticalAlignment = VerticalAlignment.Top;
                noButton.Margin = new Thickness(8, 4, 0, 0);
                noButton.Content = GameStyle.MakeText("Нет", 15, GameStyle.Solid(GameStyle.TextColor));
                FlowDecl.SetKind(noButton, CommandKind.Cancel);
                noButton.SizeChanged += (s, e) => UpdatePlateOffsets(); // «‹ Назад» уходит правее (T109lb2)
                // доводка отступа «‹ Назад» в правой группе: промежуточные кнопки меняют
                // ширину после разметки, SizeChanged от смены отступа не приходит (S155)
                if (!backLayoutHooked)
                {
                    backLayoutHooked = true;
                    backButton.LayoutUpdated += (s, e) => UpdatePlateOffsets();
                }

                header.Children.Add(noButton);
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
