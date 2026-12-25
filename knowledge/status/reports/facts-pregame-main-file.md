# Разведка ex24: факты по PreGameChrome.cs (главный файл экрана до игры)

Дата: 25.12.2026. Только чтение кода, правок нет. Рабочая копия: C:/work/dancelab-wt/ex24-pg.
Файл: tools/player_trial/PreGameChrome.cs. Счётчик locfile.cjs: 374 строк кода, 924 строки файла.
Метод: чтение файла целиком плюс grep по tools/player_trial и tests. Счётчики ниже: вхождений имени.

## 1. Секции файла

Диапазон | Содержимое | Код
1-28 | Заголовок задач T68-T72a, T109lb-T109t4, ссылки на спеки | 0
30-46 | using | 17
59-60 | namespace и объявление internal sealed partial класса | 2
61-517 | Объявления: поля, 64 переходника к подвидам, 12 событий, статические таблицы, вложенный класс RecordCard, FindBandButton, StatusLineText, HeadAnswer и HasHeadAnswer, GestureRoot, константы. Около 122 членов | 147
519-646 | Конструктор | 69
648-683 | MakeLoginScenePanelTuple; публичные свойства Root, IsBandFrame, BandTitles, BandCount, PageIndicatorVisible, PageRingForwardElement, PageRingBackwardElement, ContentPanel | 13
685-793 | Делегаты рамки и полосы: UseBandFrame, ApplyBandFrameMetrics, SetBand, SetBandButtons, PlaceCardsRow, SetContentRow, PlaceContentRowItems, SetPageIndicator, RefreshBandFrame, FrameAreaSize. Все однострочники к band | 40
795-892 | UpdateGridMetrics (56 кода, диапазон 81 строка файла) и ApplyTableFonts (13, static) | 69
894-920 | SetStatusLine (4) и ContentFieldTop (12) | 16
921-925 | Скобки | 2

## 2. Конструктор по кускам (519-646)

Строки | Что строится | Поля (главный файл, кроме отмеченных) | Кто читает вне конструктора
521-524 | band = new BandFrame(root, header, statusHint, contentPanel, SetStatusLine, UpdateGridMetrics, UpdateRecordCardGeometry, CurrentScreen, HasPages) | band; UpdateRecordCardGeometry (Card), HasPages (Navigation) | band: 4 переходника и 67 мест в партиалах (раздел 3)
526-533 | Пять строк рамки 733/33/8/164/62 в root.RowDefinitions | root | 12 мест в 9 партиалах
535-544 | header.Height = NaN, прижатие к верху; statusHint в строку 1 | header, statusHint | header: Header 1, Navigation 1; statusHint: Card 1, Navigation 1, Settings 1
548-551 | band.Attach(); root.Children.Add(statusHint) | - | -
553-563 | headerView = new HeaderView(root, header); подписки: backButton и profileButton SizeChanged ведут UpdatePlateOffsets (Header); voiceButton ведёт VoiceToggled; tutorialSoundButton ведёт TutorialSpeakerToggled; headerGearButton ведёт DebugRequested | headerView | 11 переходников к headerView, 29 мест; рефлексия теста по backButton (4e)
565-568 | sceneParamsView = new SceneParamsView(sceneParamsTable) | sceneParamsView; sceneParamsTable (SceneParams) | sceneParamsView: 0 читателей, поле мёртвое; sceneParamsTable: SceneParams partial и UpdateGridMetrics главного (820)
570-575 | sceneSetupScreenView = new SceneSetupView(root, sceneSetupHint, sceneSetupCounter, sceneSetupResult, sceneSetupPlaceTitle, sceneSetupPlaceRemaining, sceneSetupTopStrip); sceneSetupPair = Pair | sceneSetupScreenView, sceneSetupPlaceTitle, sceneSetupPlaceRemaining; sceneSetupHint, Counter, Result, TopStrip, Pair (SceneSetup) | 11 переходников к sceneSetupScreenView, 18 мест; sceneSetupPlaceTitle и Remaining: SceneSetup по 2
577-579 | scene3dView = new Scene3dView(scene3dScreen, scene3dCanvas) | scene3dView, scene3dCanvas; scene3dScreen (Scene) | scene3dCaption 2 (Scene); scene3dCanvas: Scene 2 и UpdateGridMetrics 828-831
581-585 | root.SizeChanged и root.AreaResized ведут UpdateGridMetrics | - | -
587-590 | measuresScreen (Profiles) в строки 2-4 корня | measuresScreen (Profiles) | Profiles, ScreenPanelsVisibility
592-612 | Локальный TextBox nameField; TextChanged ведёт editorName и UpdateSaveAvailability (Profiles); editorNameField = nameField | editorName; editorNameField (Profiles) | editorName: Profiles 2; editorNameField передаётся в ProfileEditorView через Func
614-628 | loginUserScene = MakeLoginSceneCanvas(); loginScenesView, loginStateBlockView, loginDuoPanelView = new ...; loginScreen.SizeChanged ведёт UpdateLoginPanelSizes; loginState в колонку 1 строку 2 | loginScenesView, loginStateBlockView, loginDuoPanelView, loginScreen; loginUserScene, loginNote, loginHeading (Login) | loginScenesView 1 и 10 переходников; loginStateBlockView 4 и 3 переходника; loginDuoPanelView 2 и 12 переходников; loginScreen: Login 5, Navigation 1
630-632 | tutorialView = new TutorialView(root, tutorialInfoPanel, tutorialTitle, tutorialDotsPanel, BuildTutorialDots) | tutorialView, tutorialDotsPanel; tutorialInfoPanel, tutorialTitle (Tutorial) | tutorialView 2 и 9 переходников; tutorialDotsPanel 1
634-637 | sceneCheckMockView = new SceneCheckMockView(sceneCheckScreen, sceneCheckView, sceneCheckRing, sceneCheckViewHost); SizeChanged ведёт UpdateSceneCheckMockSize | sceneCheckMockView, sceneCheckView; sceneCheckScreen, Ring, ViewHost (SceneCheck) | 3 переходника по 1 месту; sceneCheckView: SceneCheck 2
642-645 | loginScreen в строки 0-4 корня (RowSpan 5) | loginScreen | Login 5, Navigation 1

## 3. Методы групп рамки, метрик, полосы и рядов

Все тела уже в BandFrame, методы главного файла однострочные. Вне группы: вызовы имени минус файл определения PreGameChrome.cs; однофамильцы других классов помечены.

Метод | Строки | Читает | Вне группы
UseBandFrame | 691-694 | - | Navigation 1; Band.cs, ContentRows.cs: однофамильцы
ApplyBandFrameMetrics | 700-703 | - | Card 1; зовётся UpdateGridMetrics главного (811); однофамильцы BandFrame, Band, ContentRows, BandFrameGeometry
SetBand | 711-714 | - | 28 мест в 9 партиалах: Camera 2, Menu 1, Scene 1, SceneCheck 2, SceneParams 2, SceneSetup 6, Settings 2, Styles 2, Profiles 10; тесты Band, BandFrame, ContentRows, PreviewScreens: однофамильцы
SetBandButtons | 721-724 | - | Tutorial 3; Band.cs: однофамилец
PlaceCardsRow | 733-736 | - | Profiles 3, Styles 1; RecordsCardFactory, ContentRows: однофамильцы
SetContentRow | 745-748 | - | Card 1; ContentRows: однофамилец
PlaceContentRowItems | 755-758 | - | Card 1; BandFrameGeometry: однофамилец
SetPageIndicator | 765-768, public | - | Camera 1, Profiles 3, Styles 2; внешний MainWindow.Input 2; GameChrome, PauseCameraScreens, ShotBeams: однофамильцы
RefreshBandFrame | 776-779, public | - | в партиалах 0; внешний Features/LoginFeature 1 и тест LayoutBandFixTests.MainMenu 1; вызов окном в ApplyStage не подтвердился
FrameAreaSize | 786-789 | - | только главный файл (UpdateGridMetrics 797); BandFrame: однофамилец
UpdateGridMetrics | 795-875, 56 кода | FrameAreaSize (band), bandFrame, backButton, profileButton (headerView), UpdatePlateOffsets (Header), loginNote, loginHeading (Login), ApplySceneFieldColumns, sceneParamsTable (SceneParams), sceneCheckScreen, Hint, Counter, Result (SceneCheck), sceneCheckHintPx, sceneCheckInfoPx, sceneParamsEmptyPx, sceneParamsEmptyText, scene3dCanvas, bandPanel (band), CameraRowsBuilder (внешний), UpdateSceneSetupMetrics (SceneSetup), MentorPanelGeometry, PlaceTutorialColumn (Tutorial), tutorialMentorPanel, tutorialStageScale, FitSceneParamsFonts (SceneParams), CurrentScreen | Camera 1, SceneParams 1; ctor 581-585; однофамильцы GameChrome, HudShellView 2, Band, BandFrameGeometry 3, LoginStateBlockView, TutorialColumnPlacer 2, TutorialView
ApplyTableFonts | 879-892, static | VisualTreeHelper | SceneParams 1; в главном рекурсивный вызов
SetStatusLine | 897-900 | statusHint, CurrentScreen, sceneSetupStep (SceneSetup), bandFrame, confirmMethods (Settings); зовёт StatusTexts.Resolve (внешний класс) | 16 мест в 7 партиалах: Card 2, Navigation 2, Profiles 6, SceneCheck 2, SceneParams 1, SceneSetup 2, Settings 1; делегат в BandFrame (ctor 523); RecordCardState, SceneSetupStepTexts, StatusTexts, тест RecordCardStateTests: однофамильцы
ContentFieldTop | 908-920 | LayoutHeight (Card partial, не BandFrame), root.RowDefinitions, contentPanel | Card 1 (UpdateRecordCardGeometry)
FindBandButton | 510-513 | - | 12 мест в 5 партиалах: Menu 1, SceneCheck 3, SceneParams 3, SceneSetup 1, Settings 4; тесты FlowSceneParamsHeightButtonsTests и SceneParamsHeightScreenTests.HeightSteps имеют свои static-хелперы с тем же именем, этот метод не зовут
MakeLoginScenePanelTuple | 651-655 | MakeLoginScenePanel (Login) | только главный файл (ctor 621)

## 4. Поля

### a) Переходники к подвидам: 64 однострочника, 62 имени читаются, 148 мест в 14 партиалах

Подвид | Переходники | Места в партиалах
headerView | 11: backButton, breadcrumbs, profileButton, headerRightPanel, headerGearButton, tutorialSoundButton, voiceButton, voiceText, voiceLevelTrack, voiceLevelFill, voiceBox | 29: backButton 7, profileButton 5, voiceButton 5, headerGearButton 4, breadcrumbs 4, tutorialSoundButton 2, остальные по 1; voiceLevelTrack 0, мёртвый
tutorialView | 9: tutorialMentorPanel, tutorialStageScale, tutorialCursorLayer, tutorialCursorRing, tutorialCursorLine, tutorialCaption, tutorialStepsLeft, tutorialHoldText, tutorialSkipButton | 16: mentorPanel 4, holdText 4, stepsLeft 3, cursorLayer 2, caption 2, soundButton 2, skipButton 2, ring 1, line 1; tutorialStageScale читает только сам файл (857-858)
sceneSetupScreenView | 11: sceneSetupScreen, sceneSetupView, sceneSetupFrame, sceneSetupTexts, sceneSetupPointsLayer, sceneSetupDots, sceneSetupRingTrack, sceneSetupRing, sceneSetupPlacePanel, sceneSetupLowInstructions, sceneSetupLowInstructionLines | 18: texts 5, placePanel 5, pointsLayer 3, screen 2, view 2, frame 2, остальные по 1
loginScenesView | 10: loginDuoSceneFrame, loginLeaderFrame, loginUserFrame, loginLeaderPanel, loginUserPanel, loginLeaderLabel, loginUserLabel, loginDuoLeft, loginDuoCenter, loginDuoRight | 14: duoSceneFrame 4, labels по 2, остальные по 1
loginDuoPanelView | 12: loginDuoPanel, duoLeftBar, duoRightBar, duoPlayButton, duoLeftSoloButton, duoRightSoloButton, duoLeftRow, duoRightRow, duoLeftExtra, duoRightExtra, duoConfirmButton, duoDeclineButton | 20: panel 4, duoConfirm 4, duoDecline 4, duoPlay 3, extras по 2, solo 2 и 1, rows и bars по 1
loginStateBlockView | 3: loginDigit, loginDigitCaption, loginState | 7: 3, 3, 1
sceneCheckMockView | 3: sceneCheckFrame, sceneCheckPoint, sceneCheckRingTrack | 3 по 1 (SceneCheck)
scene3dView | 1: scene3dCaption | 2 (Scene)
band | 4: bandPanel, bandFrame, contentRowLabel, cardsRowElements | 21: contentRowLabel 13, cardsRowElements 4, bandPanel 2, bandFrame 2

### b) Реальные поля: писатели и читатели вне главного файла

Поле | Строка | Пишут вне | Читают вне
root | 65 | нет | 12 мест в 9 партиалах
contentPanel | 69 | нет | 25 мест в 10 партиалах
header | 87 | нет (Height в ctor) | Header 1, Navigation 1
statusHint | 90 | нет (Text через SetStatusLine) | Card 1, Navigation 1, Settings 1
sceneCheckView | 100 | нет | SceneCheck 2
sceneCheckHintPx | 201 | главный 823 | SceneCheck 1
sceneCheckInfoPx | 204 | главный 824 | SceneCheck 3
sceneParamsEmptyPx | 207 | главный 826 | SceneParams 1
sceneParamsEmptyText | 211 | SceneParams 81 и 112 | главный 864-867, SceneParams
sceneSetupPlaceTitle | 171 | нет | SceneSetup 2
sceneSetupPlaceRemaining | 176 | нет | SceneSetup 2
scene3dCanvas | 189 | нет (свойства в UpdateGridMetrics) | Scene 2
stubTitle | 215 | нет: после инициализации пустой строкой не пишется | 1 место: Navigation 254 (ScreenTitles.For). Фактически константа
loginScreen | 238 | нет | Login 5, Navigation 1
editorName | 269 | ctor 609, Profiles 101 | Profiles 2
loginDuoCreateMode | 339 | Login 89 | Login 2, Profiles 2
recordSpeedButtons | 345 | нет (только Add) | Card 3
shownViewCount | 348 | Card 239 | Camera 3, Card 2
remeasureName | 363 | Navigation 125 | Login 2, Navigation 1
tutorialDotsPanel | 438 | нет | Tutorial 1
sceneParamsView | 120 | ctor 568 | 0 читателей, мёртвое поле

### c) Статические данные и константы (16 кода)

Имя | Строка | Читают вне главного файла
DiagonalSteps | 116 | SceneParams 3, SceneSetup 1
SceneSetupTargetFractions | 159 | SceneSetup 1
RecordSpeedSteps | 257 | Card 5
ProfilePalette | 366 | Profiles 3
TutorialColumnGapFrac | 445 | Tutorial 1
SceneCheckHoldHint, internal const | 503 | SceneCheck 1; тест LayoutFitsScreen 1 через InternalsVisibleTo
SceneParamsEmptyHint, internal const | 506 | Navigation 1, SceneParams 1; внешних 0

### d) Вложенный тип и события

- RecordCard, вложенный sealed class, 370-377, 8 кода: читает Styles partial, 5 мест; вне класса не используется.
- События, 12 объявлены (380-488): LibraryRequested, ProfileClosed, ProfileCreated, ProfileEdited, ProfileDeleted, DebugRequested, RecommendSectionShown, ScreenShown, VoiceToggled, SceneCheckSkipped, SceneSetupRequested, TutorialSpeakerToggled. Подписчики вне класса: MainWindow.cs (DebugRequested, VoiceToggled), MainWindow.Flow.Profiles (6 событий), MainWindow.Flow.Record (LibraryRequested), MainWindow.Flow.Scene (SceneCheckSkipped 2, SceneSetupRequested 3), MainWindow.Flow.Misc (TutorialSpeakerToggled). Тесты-подписчики: FlowMenuButtonsTests, FlowSceneButtonsTests, FlowPreGameActionsTests.Scene, GestureHeadTests.HeadAnswer. Хиты в tests/DanceLab.Core.Tests/PlayerFlowPreGame*: однофамильцы событий таблиц шагов, не эти события.

### e) Рефлексия по членам класса

Место | Что
tests/DanceLab.View.Tests/FlowLoginSoloStepsTests.cs 40-43 | typeof(PreGameChrome).GetField(name, Private).SetValue: пишет поля remeasureMode, ritualMatch (3), ritualState, sensorRunning (3), все объявлены в PreGameChrome.Login.cs
tests/DanceLab.View.Tests/FlowLoginSoloStepsTests.cs 47 | GetMethod("UpdateLoginState"), приватный метод, объявлен PreGameChrome.Login.cs:615
tests/DanceLab.View.Tests/MainWindowFlowWiringTests.BackButton.cs 22 | GetProperty("backButton", NonPublic), читает переходник backButton по имени
GetField по полям главного файла | ни одного: совпадений в tests и tools нет

## 5. Предложение выноса (4 сущности)

Масса: объявления 147 (из них переходники 64), конструктор 69, UpdateGridMetrics 56, делегаты полосы 40, ApplyTableFonts 13, прочее 49.

E1. Статические таблицы и тексты: новый static-тип (PreGameTargetTables): DiagonalSteps, SceneSetupTargetFractions, RecordSpeedSteps, ProfilePalette, SceneCheckHoldHint, SceneParamsEmptyHint, TutorialColumnGapFrac. Личное: все данные. Поверхность: нет. Уедет 16 кода. Перевод зовущих: 17 мест (SceneParams 4, SceneSetup 2, Card 5, Profiles 3, SceneCheck 1, Navigation 1, Tutorial 1) и 1 тест (LayoutFitsScreen.SceneCheckHoldHint); если константы оставить в классе, тест не трогается.

E2. RecordCard в RecordsLibrary.cs: тип уже существует, модель карточки библиотеки по T95. Личное: весь класс. Поверхность: нет. Уедет 8 кода. Перевод: 5 мест в Styles partial.

E3. ApplyTableFonts в существующий SceneParamsFontFit.cs: static-хелпер шрифтов той же таблицы. Личное: метод. Поверхность: нет. Уедет 13 кода. Перевод: 3 места (SceneParams 1 и рекурсивный вызов в самом методе).

E4. Удаление приватных делегатов полосы с переводом зовущих на band.X: UseBandFrame, ApplyBandFrameMetrics, SetBand, SetBandButtons, PlaceCardsRow, SetContentRow, PlaceContentRowItems, FrameAreaSize, FindBandButton. Личное: ничего, чистая пересылка. Уедет 9 кода. Перевод: 67 мест в партиалах, весь тот же класс, механика. Публичные SetPageIndicator и RefreshBandFrame остаются переходниками: внешние зовущие MainWindow.Input 2, Features/LoginFeature 1, тест 1.

Арифметика остатка (цель не больше 200 кода):
- Только E1-E3, новые типы без перевода зовущих: 374 минус 37 = 337. Цель не достигается.
- Плюс E4, перевод 67 мест делегатов: 328.
- Плюс удаление 64 переходников с переводом 148 мест в партиалах: 264. Все переходники приватные, вне класса читателей нет, кроме backButton через рефлексию по имени.
- Плюс разнос UpdateGridMetrics по существующим партиалам по месту использования: минус 40, остаётся диспетчер около 16: 224. Прецедент практики: комментарий T111f8pg в Navigation.cs 258, члены уже переносились так.
- Плюс постройка nameField (592-612, 16 кода) в Profiles partial рядом с editorNameField: минус 16: 208.
- Плюс MakeLoginScenePanelTuple в Login partial (минус 4) и ContentFieldTop в Card partial (минус 12): 192.

Цель 200 достижима только пакетом: E1-E4, перевод 148 мест переходников и 67 мест делегатов, разнос UpdateGridMetrics, nameField и ContentFieldTop по существующим партиалам. Выносом только новыми типами верхнего уровня потолок около 330: цель без перевода зовущих недостижима.

Что мешает чистому разрезу:
- UpdateGridMetrics трогает 8 групп элементов 7 экранов; поверхность выноса целиком около 18 членов, не узкая.
- Конструктор - композиционный корень: собирает 9 подвидов и раздаёт им поля из 8 партиалов; вынос кусков означает перенос присваиваний readonly-полей.
- Рефлексия по имени backButton и полям Login partial: переименование backButton ломает MainWindowFlowWiringTests.BackButton.
- Мёртвые члены без перевода зовущих: voiceLevelTrack (0 читателей), sceneParamsView (0 читателей), stubTitle (фактическая константа): 3 кода.

## 6. Тесты: что читают из этого файла

Член | Тесты
Root | около 40 файлов Layout*, Flow*, Login*, NoButton*, Settings*, MainWindowFlowWiring*, Regression; более 200 мест
CurrentScreen | Flow*Steps, GestureTargetsTree, MainWindowFlowWiring*, Scene3dUserFeed, RecordsLibrary, TutorialFeature*, около 25 файлов Regression; более 300 мест
GestureRoot | Regression около 15 файлов, Layout*, Flow*; около 60 мест
HeadAnswer и HasHeadAnswer | GestureHeadTests.HeadAnswer 8 и 12, GestureHeadTests.Step 1, FlowSceneButtonsTests 2, LoginDuoAnswerTests 2, LoginRowStabilityTests 2, LoginDuoConfirmTests.ConfirmOffer 1, SettingsScreenTests 1
ContentPanel | LayoutBandFixTests.RecordCard 1, ProfileEdit 6, LayoutBandRecordsTests.Helpers 4, LayoutBandTests.Helpers 3, LayoutFitsTargets 1, ProfileEditorViewTests 1
IsBandFrame, BandTitles, BandCount, PageIndicatorVisible, PageRingForwardElement, PageRingBackwardElement | LayoutBand*, LayoutFits*, PreGameStylesRecords; около 40 мест суммарно
StatusLineText | LayoutBandSceneTests.SceneSetup 2, SceneSetupAccuracyPoints 3, SettingsSwitchesScreenTests.Hints 6; Regression PreGameTutorialSteps 6, UiSettingsRegression 6
SceneCheckHoldHint | LayoutFitsScreen 1
RefreshBandFrame | LayoutBandFixTests.MainMenu 1
События SceneSetupRequested, SceneCheckSkipped | FlowMenuButtonsTests, FlowSceneButtonsTests, FlowPreGameActionsTests.Scene, GestureHeadTests.HeadAnswer
Рефлексия | раздел 4e

## 7. Сверка с брифом

Ожидалось по брифу | Факт
около 140 членов | около 144: 122 объявления в 61-517 и 22 члена после конструктора
событий около 15 | 12 объявлено; ещё 7 сняты ранее (комментарии 405-410 и 482-485)
переходников к обучению и шапке около 25 | переходников всего 64: шапка 11, обучение 9, экраны сцены 15, вход 25, полоса 4
конструктор 519-650 | 519-646: 128 строк файла, 69 кода
UpdateGridMetrics около 80 строк | диапазон 795-875: 81 строка файла, 56 кода
HeadAnswer и HasHeadAnswer снимает другая задача | в предложение выноса не включены (496-499)
RefreshBandFrame зовёт окно в ApplyStage | не подтвердил: вызовов RefreshBandFrame в MainWindow.* нет; зовут Features/LoginFeature 1 и один тест
