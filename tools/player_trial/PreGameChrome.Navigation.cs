// PreGameChrome.Navigation.cs — навигация: Show, GoBack, страницы, хлебные крошки.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Navigation» в partial-класс, без изменения кода.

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
            // рамка первым действием (T110y1, T110y2): полоса снизу — для Menu, Styles,
            // Record, Camera, Views, Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete;
            // экраны сцены — T110y3b; с T110y3a — ещё Records, History, NextUp, Measures, Tutorial,
            // PreviewOffer, PreviewDone; вход (и неоткрытая более заглушка, T110y3c) — без рамки
            UseBandFrame(screen == PreGameScreen.Menu || screen == PreGameScreen.Styles
                || screen == PreGameScreen.Record || screen == PreGameScreen.Camera
                || screen == PreGameScreen.Views || screen == PreGameScreen.Profiles
                || screen == PreGameScreen.Profile || screen == PreGameScreen.ProfileEdit
                || screen == PreGameScreen.ProfileColours || screen == PreGameScreen.ProfileDelete
                || screen == PreGameScreen.SceneCheck || screen == PreGameScreen.SceneParams
                || screen == PreGameScreen.SceneSetup || screen == PreGameScreen.Scene3d
                || screen == PreGameScreen.Settings
                || screen == PreGameScreen.Records
                || screen == PreGameScreen.History
                || screen == PreGameScreen.NextUp
                || screen == PreGameScreen.Measures
                || screen == PreGameScreen.Tutorial
                || screen == PreGameScreen.PreviewOffer
                || screen == PreGameScreen.PreviewDone);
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
        /// <summary>«‹ Назад» шапки (S142): текст уровня решает, куда вести, и там же «нет» головой.</summary>
        public void GoBack()
        {
            switch (CurrentScreen)
            {
                case PreGameScreen.Styles:
                case PreGameScreen.SceneCheck: // общий выход шапки: как «Позже», без записи (T109t4)
                case PreGameScreen.SceneParams: // «‹ Главное»: параметры открыты из меню (S117, T109t1)
                case PreGameScreen.Settings: // «‹ Главное»: настройки открыты из меню (S2, T110ae3)
                case PreGameScreen.SceneSetup: // выход без сохранения (S112, T109t2)
                case PreGameScreen.Scene3d:
                case PreGameScreen.Stub:
                    Show(PreGameScreen.Menu);
                    break;
                case PreGameScreen.Records:
                    Show(PreGameScreen.Styles);
                    break;
                case PreGameScreen.Record:
                    LibraryRequested?.Invoke(); // «‹ Записи»: тот же путь, что прежняя кнопка «Назад» карточки
                    break;
                case PreGameScreen.Camera:
                    CameraRowBack(); // из ряда второго ракурса — в основной, из основного на карточку (S146, T109zc2)
                    break;
                case PreGameScreen.Views:
                    secondRowOpen = false; // «‹ Назад» с «Ракурсов эталона» ведёт в основной ряд (S146, T109zc2)
                    Show(PreGameScreen.Camera);
                    break;
                case PreGameScreen.Tutorial:
                    Show(PreGameScreen.Menu); // уход из обучения иначе, чем по шагам: не отмечается (S80)
                    break;
                case PreGameScreen.Profiles:
                    ProfileClosed?.Invoke(); // «‹ Главное» и «нет» головой: туда, откуда открыты (S142)
                    break;
                case PreGameScreen.Profile:
                    Show(PreGameScreen.Profiles); // «‹ Кто играет» (S147, T109ld)
                    break;
                case PreGameScreen.ProfileEdit:
                    CancelEditor(); // «‹ Профиль», у создания со входа закрытие экранов (S147, T109ld)
                    break;
                case PreGameScreen.ProfileColours:
                    Show(PreGameScreen.ProfileEdit); // выбор цвета возвращает на «Изменить» (S147)
                    break;
                case PreGameScreen.ProfileDelete:
                case PreGameScreen.History:
                case PreGameScreen.NextUp:
                case PreGameScreen.Measures:
                    Show(PreGameScreen.Profile); // «‹ Профиль» (S147, T109ld)
                    break;
                case PreGameScreen.PreviewOffer:
                case PreGameScreen.PreviewDone:
                    Show(PreGameScreen.Record); // «‹ Назад» шапки экранов показа ведёт на карточку (S106, T109o2; подпись T109lm)
                    break;
            }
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
            backButton.Content = GameStyle.MakeText(BackButtonText(), 15, GameStyle.Solid(GameStyle.TextColor));
            switch (CurrentScreen)
            {
                case PreGameScreen.Login:
                    breadcrumbs.Text = "Вход";
                    break;
                case PreGameScreen.Menu:
                    breadcrumbs.Text = "Главное меню";
                    break;
                case PreGameScreen.Styles:
                    breadcrumbs.Text = "Стиль";
                    break;
                case PreGameScreen.Records:
                    breadcrumbs.Text = "Записи: " + RecordCatalog.GenreName(genreCode);
                    break;
                case PreGameScreen.Record:
                    // заголовок карточки — название записи («Связка 1»), стиль называют «‹ Записи»
                    // и строка состояния (S145, уточнение 18.12.2026; T109lm)
                    breadcrumbs.Text = currentRecord == null
                        ? "Записи"
                        : RecordTitle(currentRecord);
                    break;
                case PreGameScreen.Camera:
                    breadcrumbs.Text = "Ракурс"; // экран положений (S146, T109lc)
                    break;
                case PreGameScreen.Views:
                    breadcrumbs.Text = "Ракурсы эталона"; // экран числа ракурсов (S146, T109zc2)
                    break;
                case PreGameScreen.Tutorial:
                    breadcrumbs.Text = "Обучение";
                    break;
                case PreGameScreen.SceneCheck:
                    breadcrumbs.Text = "Проверка сцены";
                    break;
                case PreGameScreen.SceneParams:
                    breadcrumbs.Text = "Параметры сцены"; // S117, T109t1
                    break;
                case PreGameScreen.SceneSetup:
                    breadcrumbs.Text = "Настройка сцены"; // S112, T109t2
                    break;
                case PreGameScreen.Scene3d:
                    breadcrumbs.Text = "3D сцена"; // S118, T109t2
                    break;
                case PreGameScreen.Settings:
                    breadcrumbs.Text = "Настройки"; // specs/player/trial-settings.md, S2, T110ae3
                    break;
                case PreGameScreen.Profiles:
                    breadcrumbs.Text = "Кто играет"; // S147, T109ld
                    break;
                case PreGameScreen.Profile:
                    breadcrumbs.Text = "Профиль";
                    break;
                case PreGameScreen.ProfileEdit:
                    breadcrumbs.Text = "Изменить"; // S147, T109ld
                    break;
                case PreGameScreen.ProfileColours:
                    breadcrumbs.Text = "Цвет";
                    break;
                case PreGameScreen.ProfileDelete:
                    breadcrumbs.Text = "Удалить";
                    break;
                case PreGameScreen.History:
                    breadcrumbs.Text = "История";
                    break;
                case PreGameScreen.NextUp:
                    breadcrumbs.Text = "Что потренировать";
                    break;
                case PreGameScreen.Measures:
                    breadcrumbs.Text = "Мерки";
                    break;
                case PreGameScreen.PreviewOffer:
                    breadcrumbs.Text = "Показ"; // предложение показа (S106, T109o2)
                    break;
                case PreGameScreen.PreviewDone:
                    breadcrumbs.Text = "Показ закончен"; // конец показа (S106, T109o2)
                    break;
                case PreGameScreen.Stub:
                    breadcrumbs.Text = stubTitle;
                    break;
                default:
                    breadcrumbs.Text = string.Empty;
                    break;
            }
        }
        /// <summary>Текст «‹ Назад» по уровню (S142, словарь меток): куда ведёт кнопка шапки.</summary>
        private string BackButtonText()
        {
            switch (CurrentScreen)
            {
                case PreGameScreen.Styles:
                case PreGameScreen.Tutorial:
                case PreGameScreen.SceneCheck: // шапка общая на быстрой проверке (S114, T109t4)
                case PreGameScreen.SceneParams: // параметры сцены открыты из главного меню (S117, T109t1)
                case PreGameScreen.Settings: // настройки открыты из главного меню — экран первого уровня (S2, specs/player/trial-settings.md, T110ae4)
                case PreGameScreen.SceneSetup:
                case PreGameScreen.Scene3d:
                case PreGameScreen.Stub:
                    return "‹ Главное";
                case PreGameScreen.Records:
                    return "‹ Стили";
                case PreGameScreen.Record:
                    return "‹ Записи";
                case PreGameScreen.Views:
                    return "‹ Ракурс"; // «‹ Назад» с «Ракурсов эталона» ведёт на «Ракурс» (S146, T109zc2)
                case PreGameScreen.Profiles:
                    return ProfileReturnScreen == PreGameScreen.Menu
                        ? "‹ Главное"
                        : ProfileReturnScreen == PreGameScreen.Login ? "‹ Назад"
                        : ProfileReturnScreen == PreGameScreen.Styles ? "‹ Стили" : "‹ Записи";
                case PreGameScreen.Profile:
                    return "‹ Кто играет"; // S147, T109ld
                case PreGameScreen.ProfileEdit:
                    if (editBackCloses)
                    {
                        return "‹ Назад"; // создание со входа: закрытие экранов профилей (S67, T107c3)
                    }

                    return editBack == PreGameScreen.Profiles ? "‹ Кто играет" : "‹ Профиль";
                case PreGameScreen.ProfileColours:
                case PreGameScreen.ProfileDelete:
                case PreGameScreen.History:
                case PreGameScreen.NextUp:
                case PreGameScreen.Measures:
                    return "‹ Профиль"; // S147, T109ld
                case PreGameScreen.PreviewOffer:
                case PreGameScreen.PreviewDone:
                    return "‹ Назад"; // ведёт на карточку записи, подпись без уровня (S106, 19.12.2026; T109lm)
                default:
                    return "‹ Назад";
            }
        }
    }
}
