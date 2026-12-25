# Разведка ex15: разрез пяти остатков PreGameChrome (факты)

Данные: строки кода по .pm/locfile.cjs (совпадают с брифом: 586, 259, 241, 279, 247); номера строк по файлам ветки main. Обращения: grep -w по tools/player_trial и tests/DanceLab.View.Tests минус собственный файл. Совпадения имён с одноимёнными чужими членами помечены как шум. «Разн.» в таблицах - разница номеров строк (включает комментарии и пустые строки).

## Отклонения от брифа
- DuoScreenView.cs и HudShellView.cs в tools/player_trial отсутствуют. Из названных образцов есть только FinalScreenView.cs (177 строк) и SensorPanelView.cs (87 строк); рядом по смыслу MainWindow.Views.cs, GameChrome.Views.cs, SceneViews.cs, PauseScreensView.cs.
- Set-методы в проде зовутся фичами через интерфейсы, не только тестами: Features/ProfilesFeature.cs 3, Features/HistoryFeature.cs 2, Features/IHistoryView.cs 3, Features/NextUpAdvisor.cs 5, Features/IProfilesView.cs 1 (по пакету имён SetProfiles, SetHistory, SetRecommendations, SetAdvice, GoBack, TurnPage, ShowLastPage; распределение по именам внутри пакета не проверялось).
- Чтение поля history вне файла не проверено (слово history шумит в комментариях).

## 1. PreGameChrome.Profiles.cs (825 строк, 586 кода)

| N | Секция | Строки | Разн. | Члены (вид) |
|---|---|---|---|---|
| 1 | Шапка, usings, объявление partial : IProfilesView, IHistoryView | 1-34 | 34 | нет |
| 2 | Публичная поверхность Set и геттеры состояния | 35-148 | 114 | SetProfiles, SetHistory, SetRecommendations, SetAdvice, ProfileCardButton (методы); RecommendVisible, RecommendRowTexts, NextUpRowButtons, HistoryRowTexts, HistoryPage, HistoryRowButtons, ProfileCardNames, MarkedProfileCard, ProfileStatusText, ProfileCancelButtonElement (свойства) |
| 3 | Точки входа экранов профилей | 150-251 | 102 | OpenNewProfileScreen, OpenProfileEdit, OpenProfileColours, OpenProfileDelete, CountProfilesPages, OpenProfileEditor, SelectProfileRow, EditorStep (методы); IsProfileScreen (статич. метод) |
| 4 | Rebuild «Кто играет» и «Профиль» | 252-341 | 90 | RebuildProfiles, TurnProfilesPage, RebuildProfile, BuildProfileCard, ProfileById (методы) |
| 5 | Rebuild «История», «Что потренировать», «Мерки» | 342-416 | 75 | RebuildHistory, TurnHistoryPage, RebuildNextUp, TurnNextUpPage, UpdateNextUpStatusLine, MakeRowCard (2 перегрузки), RebuildMeasures (методы) |
| 6 | Rebuild «Изменить» | 417-512 | 96 | RebuildProfileEdit, BuildEditorContent (методы) |
| 7 | Rebuild «Цвета» | 513-553 | 41 | RebuildProfileColours (метод), SelectedSpotLabel (статич. метод) |
| 8 | Rebuild «Удалить», действия правки, помощники | 554-682 | 129 | RebuildProfileDelete, ConfirmProfileDelete, CancelProfileDelete, SaveEditorFromBand, PickEditorColour, CancelEditor, SaveEditor, UpdateSaveAvailability (методы); DanceRefTitle, ColorBrush (статич. методы) |
| 9 | Ленивые адаптеры подвидов-экранов (T111f8sl25) | 683-743 | 61 | profilesListScreen, historyScreen, nextUpScreen, measuresScreenBuilder (поля); ProfilesList, HistoryList, NextUpList, MeasuresTable (свойства) |
| 10 | Поля, перенесённые из PreGameChrome.cs (T111f8pg) | 744-823 | 80 | поля: bandButtons, bandTitles, measuresScreen, profileState, selectedProfileId, editingProfileId, deleteProfileId, editorColorIndex, editBack, editBackCloses, profilesPage, historyPage, nextUpPage, profileCardNames, profileCardButtons, markedProfileCard, profileStatusText, historyRowTexts, historyRowButtons, nextUpRowButtons, history, recommendations, recommendCatalog, adviceMain, adviceNote, recommendRowTexts, profileCancelButton, editorNameField, editorSaveButton, contentRowButtons, contentRowElements, profileCard; константы: ProfilesPerPage, ListRowsPerPage |

Внешние читатели (вне PreGameChrome*.cs):
- Окно: MainWindow.Flow.Profiles.cs: EditorStep 2, OpenProfileDelete 1, SelectProfileRow 1, ConfirmProfileDelete 2, CancelProfileDelete 1, SaveEditorFromBand 1, PickEditorColour 1, CancelEditor 1. MainWindow.Input.cs: IsProfileScreen 1, editBack 1, editBackCloses 1. MainWindow.Startup.cs: OpenProfileColours 1. MainWindow.Flow.Login.cs: editingProfileId 2.
- Фичи: ProfilesFeature через IProfilesView (SetProfiles); HistoryFeature и IHistoryView (SetHistory, SetRecommendations, SetAdvice); NextUpAdvisor: RecommendVisible 2; IHistoryView: RecommendVisible 1; LoginFeature: OpenNewProfileScreen 1.
- Регрессии: RecommendRowTexts 11 (DemoHistory 3, HistoryTail 8), HistoryRowTexts 10, HistoryPage 6, NextUpRowButtons 3, HistoryRowButtons 2, ProfileCardNames 2, MarkedProfileCard 2, ProfileStatusText 2, ProfileCardButton 1, ProfileCancelButtonElement 3.
- Тесты: SetProfiles 4+ файлов, SetHistory 5, SetRecommendations 5+, SetAdvice 5+, OpenProfileEdit 7+, OpenNewProfileFromList 5, OpenProfileDelete 3, SelectProfileRow 2, PickEditorColour 1, CancelEditor 2, TurnProfilesPage/TurnHistoryPage/TurnNextUpPage по 1 (LayoutFitsPages), BuildEditorContent 1, deleteProfileId 1, editingProfileId 1, editBack и editBackCloses по 1 (BackButtonLabelsTests).
- Другие части класса: Navigation.cs: IsProfileScreen 3, CountProfilesPages 1, по 1 у RebuildProfiles, TurnProfilesPage, RebuildProfile, ProfileById, RebuildHistory, TurnHistoryPage, RebuildNextUp, TurnNextUpPage, RebuildMeasures, RebuildProfileEdit, RebuildProfileColours, RebuildProfileDelete, по 3 у profilesPage/historyPage/nextUpPage, ListRowsPerPage 2, profileState 2, selectedProfileId 2, editBack 1, editBackCloses 1, recommendations 1, CancelEditor 1. PreGameChrome.cs: BuildEditorContent 1, UpdateSaveAvailability 1, editorNameField 1. Header.cs: profileState 1. Login.cs: editingProfileId 3.
- Шум одноимённых тёзок: bandButtons, bandTitles, contentRowButtons, contentRowElements (Band.cs, BandFrameGeometry.cs, ContentRows.cs), measuresScreen (параметр в MeasuresScreen.cs, ScreenPanelsVisibility.cs), selectedProfileId (параметр в MeasuresScreen.cs), DanceRefTitle (своя в HistoryTexts.cs), ColorBrush (свои в PlayerCardFactory.cs, ProfilePlateContent.cs, Header.cs).

Предложение разреза (один partial PreGameChrome, видимость членов не меняется):
- PreGameChrome.Profiles.cs остаётся: секции 2, 3, 9 + общие поля секции 10 (profileState, selectedProfileId, measuresScreen, bandButtons, bandTitles, contentRowButtons, contentRowElements, profileCard): около 175 кода.
- Новый PreGameChrome.ProfileLists.cs: секции 4, 5 + поля списков (ProfilesPerPage, profilesPage, historyPage, nextUpPage, ListRowsPerPage, profileCardNames, profileCardButtons, markedProfileCard, profileStatusText, historyRowTexts, historyRowButtons, nextUpRowButtons, history, recommendations, recommendCatalog, adviceMain, adviceNote, recommendRowTexts): около 115 кода + около 60 строк полей.
- Новый PreGameChrome.ProfileEditor.cs: секции 6, 7, 8 + поля правки (editingProfileId, deleteProfileId, editorColorIndex, editBack, editBackCloses, profileCancelButton, editorNameField, editorSaveButton): около 190 кода + около 35 строк полей.
- Препятствия: геттеры секции 2 возвращают поля списков и правки; SetProfiles зовёт Rebuild секций 4-8; MakeRowCard (секц. 5) передаётся в адаптеры секции 9; статичные IsProfileScreen, DanceRefTitle, ColorBrush зовутся из чужих частей (Navigation 3, Header 1); profileState и selectedProfileId читают Header и Navigation.
- Внутренними ничего делать не нужно: перенос в новую часть того же partial класса сохраняет private. При будущем выделении отдельных типов по образцу ProfilesListScreen (строки 689-742) поля уйдут в конструкторы параметрами и делегатами; им понадобится internal либо доступ только через переданные делегаты.

## 2. PreGameChrome.Navigation.cs (349 строк, 259 кода)

| N | Секция | Строки | Разн. | Члены (вид) |
|---|---|---|---|---|
| 1 | Шапка, usings, объявление partial | 1-34 | 34 | нет |
| 2 | MoveTo | 35-38 | 4 | MoveTo (статич. метод; тело зовёт ElementMover.Move) |
| 3 | PanelsVisibility | 39-47 | 9 | PanelsVisibility (свойство; строит ScreenPanelsVisibility из 10 элементов: loginScreen, measuresScreen, statusHint, tutorialMentorPanel, sceneCheckScreen, sceneSetupScreen, scene3dScreen, sceneParamsTable, sceneSetupPointsLayer, sceneSetupTopStrip) |
| 4 | Таблица перестроек | 48-76 | 29 | screenRebuilds (поле), ScreenRebuildsTable (свойство): словарь 22 экранов в Rebuild-методы других частей (Menu, Styles, Records, Record, Camera, Views, Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete, History, NextUp, Measures, SceneCheck, SceneParams, SceneSetup, Scene3d, Settings, Tutorial, PreviewOffer, PreviewDone) |
| 5 | Шапка и страницы карточек | 77-97 | 21 | HeaderText (свойство), ShowLastPage, PageCount (методы) |
| 6 | Show | 98-202 | 105 | Show (метод; смена экрана, remeasureProfileId) |
| 7 | GoBack | 203-211 | 9 | GoBack (метод) |
| 8 | Листание | 212-307 | 96 | HasPages, CanTurnForward, CanTurnBackward (свойства); TurnPage (метод) |
| 9 | Хлебные крошки | 308-344 | 37 | SetBreadcrumbs (метод) |
| 10 | T111f8pg | 345-349 | 5 | ProfileReturnScreen (свойство) |

Внешние читатели:
- Show: 32 файла tools/player_trial вне PreGameChrome* и 80 файлов тестов (приёмники chrome.Show, preGame.Show, c.Show, window.preGame.Show). Крупнейшая внешняя поверхность из пяти файлов.
- GoBack: MainWindow.Input.cs 10, BackRoutes.cs 2, тесты BackRoutesTests 1 и MainWindowFlowWiringTests.BackButton 2.
- TurnPage: тесты 6+ файлов (GestureInputPagingTests 7, LayoutBandRecordsTests по 3 и 2 и др.), MainWindow.Input.
- HasPages: тесты BandFrameTests 4, MainWindow.Input 1, PreGameChrome.cs 1. CanTurnForward/CanTurnBackward: MainWindow.Input по 2, CatalogVoiceTabsRegression 3 и 4.
- SetBreadcrumbs: Header.cs 5, NoButtonPlacement.cs 2, Card.cs 1, тест ScreenTitlesTests 1.
- HeaderText: тесты LayoutFits* 6+ (список усечён). ShowLastPage: MainWindow.Startup.cs 1, тесты 2. ProfileReturnScreen: тесты FlowPreGameActions*, LoginFeatureTests и др. (список усечён).
- MoveTo: SceneSetup.cs 7 (та же часть класса). PageCount: приватный, зовётся только внутри файла; совпадения в StylesGridModel.cs и Styles.cs - чужие одноимённые (шум). PanelsVisibility, ScreenRebuildsTable, screenRebuilds вне файла не читаются.

Предложение разреза (один partial PreGameChrome):
- PreGameChrome.Navigation.cs остаётся: секции 2-7 (MoveTo, PanelsVisibility, таблица перестроек, Show, GoBack): около 125 кода.
- Новый PreGameChrome.Paging.cs: секции 5, 8, 9, 10 (HeaderText, ShowLastPage, PageCount, HasPages, CanTurnForward, CanTurnBackward, TurnPage, SetBreadcrumbs, ProfileReturnScreen): около 115 кода.
- Препятствия: ShowLastPage и PageCount читают recordsPage, BuildCards, CardsPerPage из PreGameChrome.cs; SetBreadcrumbs читает breadcrumbs (PreGameChrome.cs 241); Show зовёт 22 Rebuild-метода из четырёх других частей (работает без изменений, один класс); MoveTo нужен части SceneSetup.

## 3. PreGameChrome.Card.cs (374 строки, 241 кода)

| N | Секция | Строки | Разн. | Члены (вид) |
|---|---|---|---|---|
| 1 | Шапка, usings, объявление partial | 1-34 | 34 | нет |
| 2 | Публичные геттеры | 35-59 | 25 | ViewCameraNumber (статич. обёртка ViewCameraLabels), PreviewOfferRoot, TakesCount, RecordStatusText, RecordCameraButton, TakePrevButton, TakeNextButton, CameraPositions, CameraButtonCount (свойства) |
| 3 | Set-методы окна и фич | 60-130 | 71 | SetRecord, SetTakes, SetSpeed, SetCameraPositions, SetViewCamera (методы) |
| 4 | Ракурсы эталона | 131-177 | 47 | SetViewsState, ApplyViewCamera (методы); CompareTakes (статич. метод, зовёт TakesOrder.Compare) |
| 5 | Rebuild карточки записи и предпросмотра | 178-293 | 116 | RebuildRecord, RebuildPreviewOffer, RebuildPreviewDone, UpdateRecordStatusLine (методы) |
| 6 | Построение карточки | 294-327 | 34 | BuildRecordCard, UpdateRecordCardGeometry (методы); RecordTitle, DanceTitle, MakeStars, FormatDuration (статич. обёртки над RecordCardTexts и RecordCardStars) |
| 7 | Поля T111f8pg | 328-366 | 39 | currentRecord, takes, takeCurrent, shownSpeed, duoCardOn, playersCountShown, playersOneButton, playersTwoButton, cameraCardButton, takePrevButton, takeNextButton, shownSecondCamera, recordCard, cameraPositions, recordStatusText (поля) |
| 8 | Событие и геометрия | 367-374 | 8 | SpeedSelected (событие), LayoutHeight (свойство) |

Внешние читатели:
- Фичи: Features/CardViewController.cs 5, Features/RecordCardFeature.cs 3, Features/RecordCardSpeed.cs 2 (Set-методы через IRecordCardView, IRecordCardGameView); SpeedSelected слушают BottomBand.cs 4, GameChrome.cs 2, MainWindow, тесты 2 файлов.
- Регрессии, 9 файлов: TakesCount 9 (CatalogBrowse 3, CatalogRuns 3, StylesRecords 3), RecordStatusText 15+ (CatalogBrowse 7 и др.), TakeNextButton 12+, TakePrevButton 10+, PreviewOfferRoot 5, RecordCameraButton 3, CameraPositions 3.
- Тесты: SetRecord, SetTakes, SetSpeed, SetCameraPositions, SetViewCamera, SetViewsState по 4+ файла (FlowRecordButtonsTests, FlowRecordExtraButtonsTests, CardViewControllerTests, LayoutBandFixTests.RecordCard, LayoutBandTests.RecordCardScreens, LayoutFits*, BottomBandTests, HudTextsTests); CompareTakes: 5 вызовов PreGameChrome.CompareTakes; CameraButtonCount 7+.
- Другие части класса: Navigation (RebuildRecord, RebuildPreviewOffer, RebuildPreviewDone, RecordTitle, recordStatusText, currentRecord), Camera (UpdateRecordStatusLine 5, shownSecondCamera, shownViewCamera, cameraPositions, ViewCameraNumber), Login (RebuildRecord, duoCardOn, playersCountShown, playersOneButton, playersTwoButton), Styles (DanceTitle 1, MakeStars 2, FormatDuration 2, currentRecord), Profiles 3 + Scene 1 + SceneSetup 1 (LayoutHeight), PreGameChrome.cs (UpdateRecordCardGeometry 1).
- Шум: recordCard в MainWindow.Card.cs 11 и ещё 4 файлах окна - собственные поля окна; takes, takeCurrent, shownSpeed, duoCardOn, playersCountShown, cameraPositions, RecordTitle, DanceTitle, MakeStars, FormatDuration имеют одноимённых тёзок в RecordCardRow.cs, RecordSpeedBand.cs, RecordCardTexts.cs, RecordCardStars.cs, PauseCameraScreens.cs, тестах; часть чисел выше может приходиться на тёзок.

Предложение разреза (один partial PreGameChrome):
- PreGameChrome.Card.cs остаётся: секции 2, 3, 7, 8 + поля shownViewCamera, shownViewAvailable, shownViewGameForm (35-130 и 328-374): около 100 кода + около 20 строк полей.
- Новый PreGameChrome.RecordScreen.cs: секции 4, 5, 6 + поля shownViewCamera, shownViewAvailable, shownViewGameForm, shownSecondCamera (131-327): около 140 кода + 4 поля.
- Препятствия: Rebuild-секции читают все поля секции 7 (один класс, не блокирует); LayoutHeight нужен частям Profiles, Scene, SceneSetup - оставить в Card.cs либо перенести в PreGameChrome.cs; CompareTakes зовут тесты напрямую, сигнатуру не менять; SetViewsState пишет shownView* - поля уезжают вместе с методом.

## 4. PreGameChrome.SceneSetup.cs (434 строки, 279 кода)

| N | Секция | Строки | Разн. | Члены (вид) |
|---|---|---|---|---|
| 1 | Шапка, usings, объявление partial | 1-34 | 34 | нет |
| 2 | Геттеры для окна, фич и регрессий | 35-54 | 20 | SceneSetupDoneButton, SceneSetupRoot, SetupStep, SelectedSetupDiagonalStep, SceneSetupHintText, SceneSetupCounterText, SceneSetupPassLineText, SceneSetupResultText (свойства) |
| 3 | Шаг настройки | 55-111 | 57 | SetSceneSetupStep, ApplySceneSetupStepVisuals (методы) |
| 4 | Текстовые сеттеры, удержание, точка, прямые | 112-160 | 49 | SetSceneSetupHint, SetSceneSetupCounter, SetSceneSetupPassLine, SetSceneSetupHold, SetSceneSetupPoint, SceneSetupMockRect, SceneSetupTextRect (методы) |
| 5 | Результат и место | 161-203 | 43 | SetSceneSetupResult, SetSceneSetupPlaceHint, SetSceneSetupStatus (методы); SceneSetupPlaceTitleText, SceneSetupPlaceRemainingText, SceneSetupPointLineText (свойства) |
| 6 | Диагональ и Rebuild экрана | 204-326 | 123 | ResetSetupDiagonal, RebuildSceneSetup, ApplySetupDiagonalHighlight, SelectSetupDiagonalStep (методы) |
| 7 | Метрики, точки, кольцо | 327-369 | 43 | UpdateSceneSetupMetrics, ApplySceneSetupDots, ApplySceneSetupPoint, ApplySceneSetupRing (методы) |
| 8 | Поля T111f8pg | 370-434 | 65 | sceneSetupDoneButton, sceneSetupPair, sceneSetupPointIndex, sceneSetupPointU, sceneSetupPointV, sceneSetupHint, sceneSetupCounter, sceneSetupPassLine, sceneSetupResult, sceneSetupPointLine, sceneSetupPointLineText, sceneSetupTopStrip, sceneSetupRingProgress, sceneSetupAreaWidth, sceneSetupAreaHeight, sceneSetupStep, selectedSetupDiagonal, setupDiagonalSteps, sceneSetupHintText, sceneSetupCounterText, sceneSetupPassLineText, sceneSetupResultText, sceneSetupPlaceTitleText, sceneSetupPlaceRemainingText (поля) |

Внешние читатели:
- Фичи: Features/SceneSetupFeature.cs (SceneSetupPlaceRemainingText 1); Set-методы через SceneSetup/ISceneSetupView.cs зовут SceneSetupRoundSteps.cs 8, SceneSetupStartSteps.cs 7, SceneSetupTickRouter.cs 1, SceneSetupPointsStep.cs 1, SceneSetupPlaceStep.cs 1.
- Регрессии: SetupStep 35+ (PreGameSceneDemos 4, PreGameSceneSetupAccuracyRegression 11, PreGameSceneSetupAnswersRegression 11 и др.), SceneSetupHintText 12+, SceneSetupCounterText 6+, SceneSetupPassLineText 4, SceneSetupPlaceTitleText 8+, SceneSetupPlaceRemainingText 3+, SceneSetupPointLineText 6 (PointsRegression), SceneSetupDoneButton 5+.
- Тесты, около 20 файлов: SetSceneSetupStep, SetSceneSetupHint, SetSceneSetupCounter, SetSceneSetupPassLine, SetSceneSetupHold, SetSceneSetupPoint, SetSceneSetupResult, SetSceneSetupPlaceHint, SetSceneSetupStatus, ResetSetupDiagonal, SceneSetupMockRect, SceneSetupTextRect, SelectedSetupDiagonalStep, SceneSetupResultText и текстовые геттеры по 4-5+ вызовов (FlowSceneButtonsTests, FlowSceneSetupClockTests, FlowSceneSetupSolverTests, LayoutBandSceneTests.*, LayoutFits*, Scene3dUserFeedTests, SceneSetupFeatureTests.*, SceneSetupFinishExitTests, SceneSetupRectsTests, SettingsScreenTests).
- Другие части класса: PreGameChrome.cs: ApplySceneSetupStepVisuals 2, RebuildSceneSetup 5, UpdateSceneSetupMetrics 6, ApplySceneSetupRing 1, sceneSetupPair 1, sceneSetupHint 2, sceneSetupCounter 1, sceneSetupResult 1, sceneSetupStep 1; Navigation: RebuildSceneSetup 1, sceneSetupDoneButton 1, sceneSetupTopStrip 1, sceneSetupStep 1; Header: sceneSetupStep 1.
- Шум: ApplySceneSetupStepVisuals, UpdateSceneSetupMetrics, ApplySceneSetupPoint, ApplySceneSetupRing, SceneSetupMockRect - приватные методы партиала, совпадения в SceneSetupStepPanels.cs, SceneSetupMetrics.cs, SceneSetupPointMarkers.cs, SceneSetupRects.cs это тёзки или комментарии; sceneSetupTopStrip и sceneSetupTable - имена параметров в ScreenPanelsVisibility.cs.

Предложение разреза (один partial PreGameChrome):
- PreGameChrome.SceneSetup.cs остаётся: секции 2-5 + текстовые поля (sceneSetupHintText, sceneSetupCounterText, sceneSetupPassLineText, sceneSetupResultText, sceneSetupPlaceTitleText, sceneSetupPlaceRemainingText, sceneSetupPointLineText): около 120 кода + 7 полей.
- Новый PreGameChrome.SceneSetupBuild.cs: секции 6, 7 + поля сборки (sceneSetupStep, selectedSetupDiagonal, setupDiagonalSteps, sceneSetupPointIndex, sceneSetupPointU, sceneSetupPointV, sceneSetupRingProgress, sceneSetupAreaWidth, sceneSetupAreaHeight): около 125 кода + 9 полей.
- Препятствия: RebuildSceneSetup строит из элементов, объявленных в PreGameChrome.cs (sceneSetupScreen 122, sceneSetupPointsLayer 139, sceneSetupDots 147, sceneSetupRingTrack 151, sceneSetupRing 161, sceneSetupPlaceTitle 182, sceneSetupPlaceRemaining 187, sceneSetupLowInstructionLines 198) - не блокирует (один класс), но связь стоит отметить; секция 6 зовёт StepOfDiagonal и читает sceneData из части SceneParams; SelectSetupDiagonalStep зовёт MainWindow.Flow.Scene.cs; UpdateSceneSetupMetrics и ApplySceneSetupRing зовутся из PreGameChrome.cs.

## 5. PreGameChrome.SceneParams.cs (397 строк, 247 кода)

| N | Секция | Строки | Разн. | Члены (вид) |
|---|---|---|---|---|
| 1 | Шапка, usings, объявление partial | 1-36 | 36 | нет |
| 2 | Геттеры | 37-63 | 27 | SceneParamsText, DiagonalButtonTitles, SelectedDiagonalButtonTitle, SelectedDiagonalStep, SelectedSensorHeightStep, SelectedSensorHeightBySensor, HeightButtonTitles, SceneParamsSaveButton (свойства); SceneParamsTableVisual (внутреннее свойство) |
| 3 | Перестройка таблицы параметров | 64-141 | 78 | ApplySceneFieldColumns, RebuildSceneParams (методы) |
| 4 | Поля и состояние высоты | 142-179 | 38 | SensorHeightRowName (константа); selectedSensorHeight, selectedHeightBySensor, sceneParamsHeightBand, measuredSensorHeightM, heightButtonTitles, sensorHeightValueText, sensorHeightMarkText (поля); HasScene, HeightBandOpen (внутренние свойства) |
| 5 | Полоса высоты сенсора | 180-274 | 95 | BuildSceneParamsBand, StepSensorHeight, SetMeasuredSensorHeight, ApplyHeightHighlight, RenderSensorHeightRow (методы); SceneKnown (свойство) |
| 6 | Диагональ, выбор, строки, шрифты | 275-374 | 100 | StepOfDiagonal, ApplyDiagonalHighlight, SelectDiagonalStep, OpenHeightBand, StepSensorHeightDown, StepSensorHeightUp, SelectHeightBySensor, ShowDiagonalBand, SceneParamRows, SceneParamsBlockWidth, FitSceneParamsFonts (методы); PointM (статич. метод); HasSceneParamsChoice (свойство) |
| 7 | Поля T111f8pg | 375-397 | 23 | sceneParamsTable, sceneData, diagonalButtons, diagonalButtonTitles, selectedDiagonalButtonTitle, selectedDiagonal, sceneParamsSaveButton, sceneParamsText, sceneParamsFontPx (поля) |

Внешние читатели:
- Окно: MainWindow.Flow.Scene.cs 18 (HasScene 2, HeightBandOpen 1, SelectDiagonalStep 1, StepSensorHeightDown 3, StepSensorHeightUp 3, SelectHeightBySensor 3, ShowDiagonalBand 3, HasSceneParamsChoice 2).
- Фичи: SceneCheckFeature и ISceneCheckView (SelectedDiagonalStep, SelectedSensorHeightStep, SelectedSensorHeightBySensor, SetMeasuredSensorHeight), тесты SceneCheck* 5+.
- Регрессии: PreGameMenuRegression.cs 22 (SceneParamsText 12, DiagonalButtonTitles 4, SelectedDiagonalButtonTitle 6).
- Тесты: SceneParamsHeightScreenTests.Helpers 4+, HeightSteps 10+, FlowSceneButtonsTests 1 (OpenHeightBand), FlowPreGameActionsStubNode.Scene по 1 у StepSensorHeightDown/Up, SelectHeightBySensor, ShowDiagonalBand, GestureTargetsTree.Scene 1, SceneParamsTableVisual 2, HeightButtonTitles 1.
- Другие части класса: PreGameChrome.cs: ApplySceneFieldColumns 2, RebuildSceneParams 1, FitSceneParamsFonts 1, sceneParamsTable 3, sceneParamsFontPx 1; Navigation: RebuildSceneParams 1, SceneKnown 1, sceneParamsTable 1; Scene.cs: RebuildSceneParams 1, sceneData 3; SceneCheck.cs: ApplySceneFieldColumns 1; SceneSetup.cs: StepOfDiagonal 1, sceneData 1.
- Шум: SceneParamRowTexts.cs имеет свои measuredSensorHeightM (3) и PointM (3); SceneParamStepMath.cs упоминает PreGameChrome.StepSensorHeight в комментарии (вызов не подтверждён, метод приватный); SceneParamsFontFit.cs и ScreenPanelsVisibility.cs содержат sceneParamsTable как имена параметров.

Предложение разреза (один partial PreGameChrome):
- PreGameChrome.SceneParams.cs остаётся: секции 2, 3, 6, 7: около 165 кода.
- Новый PreGameChrome.SceneParamsHeight.cs: секции 4, 5: около 95 кода + 8 полей и константа.
- Препятствия: полоса высоты читает sceneParamsTable и sceneData из секции 7 (один класс, не блокирует); SceneKnown нужен Navigation; MainWindow зовёт команды обеих групп, поверхность класса не меняется; SetMeasuredSensorHeight зовут фичи и тесты.

## Порядок задач

Пересечения файлов через общие члены PreGameChrome.cs (не переносить в новые файлы; доступны любой части класса): root (65), contentPanel (69), band (74), breadcrumbs (241), CurrentScreen (273), contentRowLabel (359), cardsRowElements (367), элементы сцены (106-198), SetBand (1195), PlaceCardsRow (1217), SetPageIndicator (1249), SetStatusLine (1381), recordsPage, BuildCards, CardsPerPage.
Межфайловые связи частей:
- Navigation.Show и таблица перестроек зовут Rebuild-методы Profiles (12 имён), Card (3), SceneSetup (1), SceneParams (1); имена методов менять нельзя.
- SceneSetup читает StepOfDiagonal и sceneData из SceneParams.
- Card.LayoutHeight читают Profiles, Scene, SceneSetup.
- Profiles.IsProfileScreen читают Navigation (3) и MainWindow.Input.
Независимость и порядок:
- Все пять разрезов независимы: каждый переносит методы и поля внутри одного partial PreGameChrome, имена и видимость не меняются, внешние читатели не затронуты, порядок любой.
- Предлагаемый порядок от простого к сложному: 1) Card (чёткая граница RecordScreen), 2) SceneParams (высота), 3) SceneSetup (сборка), 4) Navigation (листание), 5) Profiles (самый большой, больше всего внешних читателей и общих полей).
- Единственная явная стыковка: при разрезе Card решить, где остаётся LayoutHeight (читают ещё три части); либо не трогать его в Card.cs.

## Не покрыто
- Точное распределение 13 вызовов в Features по именам Set* (пакетный grep, имена внутри пакета не разделялись).
- Внешние читатели поля history (шум слова history в комментариях).
- Списки тестов для HeaderText, ProfileReturnScreen и части Set-методов усечены в выводе; суммарные числа по ним приблизительные.
