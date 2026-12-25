# Facts: PreGameChrome members and constructor parts

Scope: tools/player_trial/PreGameChrome.cs (1408 lines), PreGameChrome.Profiles.cs (825 lines), neighbors PreGameChrome.*.cs. Branch main, read-only.

## 0. Расхождения с брифом

- Файл уже частично разрезан подвидами: BandFrame (T111f8l) держит полосу и геометрию; ProfilesListScreen, HistoryScreen, NextUpScreen, MeasuresScreen (T111f8sl25) держат тела списков профилей. Часть полей, отнесённых брифом к PreGameChrome.cs, объявлена в партиалах: sceneCheckScreen/sceneCheckViewHost/sceneCheckRing и тексты проверки в PreGameChrome.SceneCheck.cs (209-255); sceneParamsTable, sceneParamsText, sceneParamsFontPx в PreGameChrome.SceneParams.cs (378-395); scene3dScreen в PreGameChrome.Scene.cs (107); sceneSetupHint/Counter/Result/PassLine/PointLine/TopStrip/sceneSetupPair в PreGameChrome.SceneSetup.cs (372-432); tutorialScene/tutorialTitle/tutorialInfoPanel/tutorialDots/tutorialPracticeButton в PreGameChrome.Tutorial.cs (218-235); loginHeading/loginNote/loginProgress/loginButtons/loginStandText/duoLeftLine/duoRightLine в PreGameChrome.Login.cs (887-912); measuresScreen, bandButtons, bandTitles, contentRowButtons, contentRowElements, editorNameField в PreGameChrome.Profiles.cs (746-820).
- Конструктор: строки 567-1139 (бриф: 567-1141), 573 строки.
- Свойства и делегаты к band: 1142-1273; UpdateGridMetrics 1279-1359; ApplyTableFonts 1363-1376; SetStatusLine 1381-1384; ContentFieldTop 1392-1404. Методы каркаса 1175-1273 уже однострочные перенаправления в band.
- События: 387-429 и 520-536 (бриф: 387-429 и 524-536; VoiceToggled стоит на 520).
- Поля основного файла: 65-536 (бриф: 65-554).

## 1. E1: конструктор (567-1139) по кускам

Родители-контейнеры: root (поле 65), header (87), contentPanel (69, заполняет band.Attach), loginScreen (238), sceneSetupScreen (122), sceneCheckScreen (SceneCheck.cs:209), scene3dScreen (Scene.cs:107), measuresScreen (Profiles.cs:752), tutorialMentorPanel (434), loginState, loginDuoPanel, sceneSetupPointsLayer, sceneCheckViewHost.

| Кусок | Строки | Что строит и куда добавляет (по порядку) | Пишет в поля | Зовёт |
|---|---|---|---|---|
| band | 569-572 | band = BandFrame(root, header, statusHint, contentPanel + 5 действий) | band | SetStatusLine, UpdateGridMetrics, UpdateRecordCardGeometry (Card.cs:314), лямбды CurrentScreen, HasPages |
| каркас | 574-599 | 5 строк root (733/33/8/164/62); header.Height NaN, VerticalAlignment Top; statusHint: SetRow 1, Center, Margin, NoWrap, Ellipsis; band.Attach() кладёт header/contentPanel/bandPanel/индикатор в root; затем root.Children.Add(statusHint) | root, header, statusHint | band.Attach() (596) |
| шапка | 601-657 | backButton -> header; breadcrumbs -> header; локал right (StackPanel) -> headerRightPanel; в right: voiceButton, voiceBox (voiceText + voiceLevelTrack(Child=voiceLevelFill)), tutorialSoundButton, profileButton, headerGearButton; header.Children.Add(right); Grid.SetRow(header,0); root.Children.Add(header) | backButton, headerRightPanel, headerGearButton | FlowDecl.SetKind/SetTarget (backButton=Back, profileButton=ProfileOpen), GameStyle.MakeRoundButton |
| параметры сцены | 659-670 | sceneParamsTable: 5 пар колонок (Star + нулевая) | sceneParamsTable (объявлен SceneParams.cs:378) | нет |
| настройка сцены, пара | 672-707 | sceneSetupView.Background; sceneSetupHint.TextWrapping; sceneSetupTexts = new StackPanel, в неё sceneSetupHint, sceneSetupCounter, sceneSetupResult, sceneSetupLowInstructions (в неё строки sceneSetupLowInstructionLines); локал setupPanel (StackPanel); sceneSetupFrame = Border(Child=sceneSetupView); setupPanel.Add(sceneSetupFrame, sceneSetupTexts); sceneSetupPair = setupPanel; sceneSetupScreen.Add(setupPanel) | sceneSetupTexts, sceneSetupFrame, sceneSetupPair (SceneSetup.cs:376) | GameStyle.Solid |
| настройка сцены, место | 709-721 | sceneSetupPlaceTitle.TextWrapping; sceneSetupPlacePanel = new StackPanel, в неё sceneSetupPlaceTitle, sceneSetupPlaceRemaining; sceneSetupScreen.Add(sceneSetupPlacePanel) | sceneSetupPlacePanel | нет |
| настройка сцены, показы | 723-755 | 5 кружков в sceneSetupDots[i] и sceneSetupPointsLayer; смена Stroke у sceneSetupRingTrack и sceneSetupRing; pointsLayer.Add(ringTrack, ring); SetRow/RowSpan(pointsLayer); sceneSetupScreen.Add(pointsLayer); sceneSetupTopStrip: Center, SetRow/Span, Add; sceneSetupScreen.IsHitTestVisible=false; SetRow(sceneSetupScreen,0), RowSpan 5; root.Add(sceneSetupScreen) | sceneSetupDots, sceneSetupRingTrack, sceneSetupRing | GameStyle.Solid |
| 3d сцена | 757-763 | scene3dCaption: Center по обеим осям; scene3dScreen.Add(scene3dCanvas, scene3dCaption); в root не добавлен здесь | scene3dCaption | нет |
| подписки корня | 765-769 | без элементов; root.SizeChanged += UpdateGridMetrics; root.AreaResized += UpdateGridMetrics | нет | нет |
| мерки | 771-774 | Grid.SetRow(measuresScreen,2), RowSpan 3; root.Add(measuresScreen) | measuresScreen (объявлен Profiles.cs:752) | нет |
| поле имени | 776-796 | локал nameField (TextBox, 8 свойств); TextChanged += лямбда; editorNameField = nameField | editorNameField (объявлен Profiles.cs:812), editorName | UpdateSaveAvailability (Profiles.cs:665) |
| вход соло | 798-851 | loginScreen: 6 строк + 3 колонки; loginLeaderScene = MakeLoginSceneCanvas, loginUserScene = MakeLoginSceneCanvas (ReferenceOpacity 0); loginLeaderFrame = Border(Child=loginLeaderScene); loginUserFrame = Border(Child=BuildLoginUserSceneHost()); loginLeaderPanel = MakeLoginScenePanel("Эталон", frame, out loginLeaderLabel); loginUserPanel = MakeLoginScenePanel("Вы", frame, out loginUserLabel); обоим панелям SetColumn 0/2, SetRow 1, RowSpan 5, loginScreen.Add; loginScreen.SizeChanged += UpdateLoginPanelSizes | loginLeaderScene, loginUserScene (объявлены Login.cs), loginLeaderFrame, loginUserFrame, loginLeaderPanel, loginUserPanel, loginLeaderLabel, loginUserLabel | MakeLoginSceneCanvas (Login.cs:218), BuildLoginUserSceneHost (Login.cs:239), MakeLoginScenePanel (Login.cs:256) |
| вход вдвоём, сцена | 853-923 | loginDuoLeft/Center/Right = GhostCanvas (180/240/180, настройки, SetLengths, SetGroundShift); локал duoSceneRow (Grid 600x520, 3 колонки), в неё три холста; loginDuoSceneFrame = Border(Child=duoSceneRow, Collapsed); SetColumn 0, SetRow 1, RowSpan 5; loginScreen.Add(loginDuoSceneFrame) | loginDuoLeft, loginDuoCenter, loginDuoRight, loginDuoSceneFrame | GhostLengths.FromLeg |
| блок входа | 925-973 | loginState = StackPanel; loginHeading = MakeText, Wrap, Add; loginNote = MakeText, Wrap, Margin, Add; локал digitPlace (StackPanel 140): loginDigit (96), loginDigitCaption (22); Add в loginState; локал progressFill (LinearGradientBrush, Freeze); loginProgress = Border(Child=Border с progressFill); Add; loginButtons = WrapPanel; Add | loginState, loginHeading (Login.cs:887), loginNote (889), loginDigit, loginDigitCaption, loginProgress (891), loginButtons (894) | GameStyle.MakeText |
| вход вдвоём, панель | 975-1020 | duoLeftSoloButton, duoRightSoloButton = MakeSecondaryButton + SetKind(Press) + SetTarget(DuoSolo); duoPlayButton = MakePrimaryButton + SetTarget(DuoPlay); duoConfirmButton = MakePrimaryButton + SetTarget(DuoConfirm); duoDeclineButton = MakeSecondaryButton + SetTarget(DuoDecline); duoLeftBar = MakeDuoBar, duoRightBar = MakeDuoBar; BuildDuoSideRow(duoLeftRow, duoLeftLine, duoLeftSoloButton), то же справа; loginDuoPanel.Add(duoLeftRow, duoLeftBar, duoLeftExtra, duoRightRow, duoRightBar, duoRightExtra, duoPlayButton); loginState.Add(loginDuoPanel); SetColumn(loginState,1), SetRow 2, RowSpan 4; loginScreen.Add(loginState) | duoLeftSoloButton, duoRightSoloButton, duoPlayButton, duoConfirmButton, duoDeclineButton, duoLeftBar, duoRightBar | FlowDecl, MakeDuoBar (Login.cs:591), BuildDuoSideRow (Login.cs:538) |
| обучение, наставник | 1022-1069 | tutorialScene = GhostCanvas (UserAtReferenceRoot), SetLengths, SetGroundShift; локал tutorialStage (Grid 420x520, RenderTransform=tutorialStageScale): Add(tutorialScene); tutorialCursorLayer.Add(tutorialCursorLine, tutorialCursorRing); tutorialStage.Add(tutorialCursorLayer); tutorialHoldText: Center, Bottom, Margin, Collapsed; локал tutorialMentorHost: Add(tutorialStage, tutorialHoldText); tutorialMentorPanel: рамка, Margin, Left, Stretch, Child=tutorialMentorHost; SetRow 2, RowSpan 3; root.Add(tutorialMentorPanel) | tutorialScene (Tutorial.cs:218), tutorialStageScale | GhostLengths.FromLeg |
| обучение, колонка | 1071-1091 | tutorialInfoPanel.Add(tutorialTitle); tutorialCaption: Wrap, Margin, Add; Add(tutorialDotsPanel); BuildTutorialDots(); tutorialStepsLeft.Margin, Add; локал skip = MakeTargetButton("Пропустить") + SetKind(Press) + SetTarget(TutorialSkip) -> tutorialSkipButton; локал practice = MakeTargetButton -> tutorialPracticeButton, Collapsed | tutorialSkipButton, tutorialPracticeButton | BuildTutorialDots (Tutorial.cs:193), FlowDecl |
| проверка сцены | 1093-1133 | sceneCheckScreen: 3 строки + 5 пар колонок; sceneCheckView.Background; sceneCheckPoint 24x24 акцент; sceneCheckRingTrack.Stroke, sceneCheckRing.Stroke, ringTrack.Visible; sceneCheckView.Add(ringTrack, ring, point); sceneCheckFrame = Border(Child=sceneCheckView, акцент 2px); sceneCheckViewHost.SizeChanged += UpdateSceneCheckMockSize; sceneCheckViewHost.Add(sceneCheckFrame); sceneCheckScreen.Add(sceneCheckViewHost) | sceneCheckFrame, sceneCheckView, sceneCheckPoint, sceneCheckRingTrack, sceneCheckRing (SceneCheck.cs:238) | нет |
| вход поверх | 1135-1138 | Grid.SetRow(loginScreen,0), RowSpan 5; root.Add(loginScreen) | loginScreen | нет |

Локальные переменные через границу кусков: не подтвердил. Все локалы кусков (right 614, setupPanel 689, nameField 779, duoSceneRow 896, digitPlace 937, progressFill 948, tutorialStage 1040, tutorialMentorHost 1057, skip 1085, practice 1089) используются внутри своего куска. Через границу идут только поля: переприсвоение sceneSetupTexts (677), sceneSetupFrame (696), sceneSetupPlacePanel (713) поверх инициализаторов 122-206.

Подписки на события внутри конструктора:

| Строка | Элемент | Событие | Что зовёт |
|---|---|---|---|
| 610 | backButton.SizeChanged | SizeChanged | UpdatePlateOffsets (Header.cs:151) |
| 627 | voiceButton.Click | Click | VoiceToggled?.Invoke |
| 638 | tutorialSoundButton.Click | Click | TutorialSpeakerToggled?.Invoke |
| 648 | profileButton.SizeChanged | SizeChanged | UpdatePlateOffsets |
| 652 | headerGearButton.Click | Click | DebugRequested?.Invoke |
| 766 | root.SizeChanged | SizeChanged | UpdateGridMetrics |
| 769 | root.AreaResized | AreaResized | UpdateGridMetrics |
| 791 | nameField.TextChanged | TextChanged | editorName = Text; UpdateSaveAvailability (Profiles.cs:665) |
| 851 | loginScreen.SizeChanged | SizeChanged | UpdateLoginPanelSizes (Login.cs:276) |
| 1128 | sceneCheckViewHost.SizeChanged | SizeChanged | UpdateSceneCheckMockSize (SceneCheck.cs:112) |

Предложение выноса E1 (куски конструктора): каждый кусок уходит целиком в Build-метод своего подвида, как у BandFrame (создание в конструкторе, Attach-метод добавляет в дерево). Кандидаты и объём кода конструктора: HeaderChrome build 601-657 (57 строк); SceneSetupChrome build 659-755 (97); Scene3dChrome build 757-763 (7); MeasuresChrome 771-774 (4); LoginChrome build 776-1020 (245, включая поле имени); TutorialChrome build 1022-1091 (70); SceneCheckChrome build 1093-1133 (41); SceneParamsChrome колонки 659-670 (12). Остаток конструктора: 569-599 и 1135-1138, около 35 строк. Мешает: действия в BandFrame передаются лямбдами членов класса (SetStatusLine, UpdateGridMetrics и др.), подвиду нужен интерфейс IPreGameFrameHost с этими методами; поля имени editorName/editorNameField crossing с Profiles.cs.

## 2. E2: поля PreGameChrome.cs 65-536 по экранам

Формат: поле (объявление файл:строка): кто читает или пишет вне конструктора, по файлам. Пометка [конструктор-только] означает: вне конструктора не читает никто, кандидат уехать в подвид целиком.

| Группа | Поле | Вне конструктора трогают |
|---|---|---|
| каркас | root (65) | Camera.cs:1, SceneSetup.cs:4, SceneCheck.cs:1, Header.cs:2, Card.cs:2, SceneParams.cs:3, Login.cs:2, Navigation.cs (LayoutHeight Card.cs:372), сам cs (Root, ContentFieldTop) |
| каркас | contentPanel (69) | Card.cs:5, Menu.cs:1, Profiles.cs:12, Camera.cs:2, Scene.cs:3, SceneCheck.cs:3, Tutorial.cs:4 (TutorialInfoPanelAttached:39), SceneSetup.cs:4 |
| каркас | band (74) | Profiles.cs:4 (bandButtons 746, bandTitles 749, contentRowButtons 817, contentRowElements 820), cs 26 (все делегаты 1142-1273) |
| каркас | bandPanel (78) | cs 3 (комментарий, UpdateGridMetrics:1319), Camera.cs:1 (CameraRowsBuilder) |
| каркас | bandFrame (83) | cs 2 (UpdateGridMetrics:1293, SetStatusLine:1383), Navigation.cs:1, Settings.cs:1 |
| каркас | header (87) | Navigation.cs:1, Header.cs:1, cs 7 |
| каркас | statusHint (90) | cs 8 (UpdateGridMetrics нет, SetStatusLine:1383, ContentFieldTop нет; SetStatusLine зовут из партиалов), Settings.cs:1, Card.cs:2, Navigation.cs:1 |
| шапка | breadcrumbs (241) | Header.cs:2, Navigation.cs:2 (SetBreadcrumbs:341), cs 1 |
| шапка | headerRightPanel (255) | Header.cs:1 (UpdatePlateOffsets:151), cs 1 |
| шапка | headerGearButton (259) | Header.cs:4 (видимость и отступы), cs 4 (конструктор) |
| шапка | backButton (231) | Header.cs:4, Navigation.cs:3, cs 4 |
| шапка | profileButton (251) | Header.cs:5, cs 3 |
| проверка сцены | sceneCheckView (94) | SceneCheck.cs:49 (SceneCheckViewRect), 253 (MockLayout); cs 5 (конструктор) |
| проверка сцены | sceneCheckFrame (98) | SceneCheck.cs:253 (MockLayout); cs 2 (конструктор) |
| проверка сцены | sceneCheckPoint (101) | SceneCheck.cs:253; cs 4 (конструктор) |
| проверка сцены | sceneCheckRingTrack (106) | SceneCheck.cs:253; cs 3 (конструктор) |
| проверка сцены | sceneCheckHintPx (214) | SceneCheck.cs:158, cs 2 (UpdateGridMetrics:1307 пишет, 1355 читает) |
| проверка сцены | sceneCheckInfoPx (217) | SceneCheck.cs:165,171,174; cs 3 |
| параметры сцены | sceneParamsEmptyPx (220) | SceneParams.cs:106, cs 2 |
| параметры сцены | sceneParamsEmptyText (224) | SceneParams.cs:81 (сброс), 112 (запись); cs 2 (чтение 1348-1350) |
| параметры сцены | stubTitle (228) | Navigation.cs:341 (SetBreadcrumbs пишет); cs 1 объявление |
| 3d сцена | scene3dCanvas (207) | Scene.cs:76 (свойство Scene3dCanvas), 99 (SetAxonScene); cs 3 |
| 3d сцена | scene3dCaption (210) | Scene.cs:78 (видимость), 101 (запись); cs 3 |
| настройка сцены | sceneSetupScreen (122) | SceneSetup.cs:1 (SceneSetupRoot), Navigation.cs:1; cs 7 |
| настройка сцены | sceneSetupView (126) | SceneSetup.cs:2; cs 2 |
| настройка сцены | sceneSetupFrame (130) | SceneSetup.cs:2; cs 1 |
| настройка сцены | sceneSetupTexts (134) | SceneSetup.cs:5; cs 4 |
| настройка сцены | sceneSetupPointsLayer (139) | Navigation.cs:1, SceneSetup.cs:2; cs 4 |
| настройка сцены | sceneSetupDots (147) | SceneSetup.cs:1 (ApplySceneSetupPoint); cs 2 |
| настройка сцены | sceneSetupRingTrack (151) | SceneSetup.cs:2; cs 2 |
| настройка сцены | sceneSetupRing (161) | SceneSetup.cs:1 (ApplySceneSetupRing); cs 2 |
| настройка сцены | SceneSetupTargetFractions (170) | SceneSetup.cs:3; cs 0 вне объявления |
| настройка сцены | sceneSetupPlacePanel (178) | SceneSetup.cs:4; cs 1 |
| настройка сцены | sceneSetupPlaceTitle (182) | SceneSetup.cs:2; cs 1 |
| настройка сцены | sceneSetupPlaceRemaining (187) | SceneSetup.cs:2; cs 1 |
| настройка сцены | sceneSetupLowInstructions (193) | SceneSetup.cs:1; cs 2 |
| настройка сцены | sceneSetupLowInstructionLines (198) | SceneSetup.cs:1; cs 1 |
| настройка сцены | DiagonalSteps (118) | SceneSetup.cs:1, SceneParams.cs:3; cs 0 вне объявления |
| вход | loginScreen (238) | Login.cs:5 (габариты, колонки), Navigation.cs:1; cs 12 |
| вход | loginDigit (279) | Login.cs:3 (SetScore); cs 2 |
| вход | loginDigitCaption (282) | Login.cs:3; cs 3 |
| вход | loginDuoSceneFrame (287) | Login.cs:3 (границы, видимость); cs 3 |
| вход | loginLeaderFrame (290) | Login.cs:1 (границы); cs 2 |
| вход | loginUserFrame (292) | Login.cs:1; cs 2 |
| вход | loginLeaderPanel (295) | Login.cs:1; cs 3 |
| вход | loginUserPanel (297) | Login.cs:1; cs 2 |
| вход | loginLeaderLabel (301) | Login.cs:2 (границы подписи); cs 1 |
| вход | loginUserLabel (303) | Login.cs:2; cs 1 |
| вход | loginState (307) | Login.cs:1 (границы); cs 11 |
| вход | loginDuoLeft (309) | Login.cs:1; cs 5 |
| вход | loginDuoCenter (311) | Login.cs:1; cs 5 |
| вход | loginDuoRight (313) | Login.cs:1; cs 5 |
| вход | loginDuoPanel (315) | Login.cs:4; cs 5 |
| вход | duoLeftBar (317) | Login.cs:1; cs 2 |
| вход | duoRightBar (319) | Login.cs:1; cs 2 |
| вход | duoPlayButton (321) | Login.cs:2 (LoginDuoPlayButton:52); cs 3 |
| вход | duoLeftSoloButton (323) | Login.cs:2; cs 3 |
| вход | duoRightSoloButton (325) | Login.cs:1; cs 4 |
| вход | duoLeftRow (328) | Login.cs:1 (RebuildLoginButtons перестраивает); cs 2 |
| вход | duoRightRow (330) | Login.cs:1; cs 2 |
| вход | duoLeftExtra (333) | Login.cs:2; cs 1 |
| вход | duoRightExtra (335) | Login.cs:2; cs 1 |
| вход | duoConfirmButton (339) | Login.cs:3 (LoginDuoConfirmButton:55); cs 3 |
| вход | duoDeclineButton (342) | Login.cs:3; cs 2 |
| вход | loginDuoCreateMode (346) | Login.cs:2 (SetLoginDuoCreateMode:86, LoginDuoCreateMode:79), Profiles.cs:2 (EditorStep:201, CancelEditor:624); cs 0 вне объявления |
| карточки | recordSpeedButtons (352) | Card.cs:3 (SetSpeed:84, RebuildRecord); cs 1 объявление |
| карточки | shownViewCount (355) | Card.cs:3 (SetViewsState:131, ApplyViewCamera:153), Camera.cs:3; cs 1 объявление |
| карточки | contentRowLabel (359, делегат band) | Card.cs:3, Camera.cs:1, Tutorial.cs:1, Styles.cs:1, Profiles.cs:8; cs 0 |
| карточки | cardsRowElements (367, делегат band) | Profiles.cs:1 (MeasuresTable:740); cs 0 вне объявления |
| карточки | remeasureName (370) | Navigation.cs:1, Login.cs:1; cs 0 вне объявления |
| карточки | ProfilePalette (373, static) | Profiles.cs:7; cs 1 объявление |
| карточки | RecordCard (377, вложенный тип) | Styles.cs:4; cs 1 объявление |
| карточки | RecordSpeedSteps (264, static) | Card.cs:4; cs 1 объявление |
| обучение | tutorialMentorPanel (434) | Tutorial.cs:3 (визуал, геометрия), Navigation.cs:1; cs 10 |
| обучение | tutorialStageScale (438) | cs 3 (UpdateGridMetrics:1341-1342); чтение из Tutorial.cs не подтвердил |
| обучение | tutorialCursorLayer (441) | Tutorial.cs:2 (аниматор:71, видимость:55); cs 3 |
| обучение | tutorialCursorRing (448) | Tutorial.cs:1 (аниматор); cs 1 |
| обучение | tutorialCursorLine (456) | Tutorial.cs:1; cs 1 |
| обучение | tutorialCaption (463) | Tutorial.cs:2; cs 3 |
| обучение | tutorialDotsPanel (466) | Tutorial.cs:1 (Dots:69); cs 1 |
| обучение | tutorialStepsLeft (470) | Tutorial.cs:3; cs 2 |
| обучение | TutorialColumnGapFrac (474, const) | Tutorial.cs:1; cs 0 вне объявления |
| обучение | tutorialHoldText (480) | Tutorial.cs:4; cs 2 |
| обучение | tutorialSoundButton (483) | Navigation.cs:1 (видимость), Tutorial.cs:1; cs 3 |
| обучение | tutorialSkipButton (485) | Tutorial.cs:2 (PlaceTutorialBand:162,166); cs 1 |
| голос | voiceButton (488) | Header.cs:4 (SetVoice, видимость), Navigation.cs:1; cs 2 |
| голос | voiceText (491) | Header.cs:1 (SetVoice); cs 1 |
| голос | voiceLevelTrack (494) | [конструктор-только] cs 3, все в конструкторе 629-631 |
| голос | voiceLevelFill (504) | Header.cs:1 (SetVoice ширина); cs 1 |
| голос | voiceBox (512) | Navigation.cs:1 (видимость); cs 3 |

Кандидаты уехать в подвид целиком (только один кусок конструктора и ни один метод класса): voiceLevelTrack (494). Частичные кандидаты: поля, чьи единственные читатели вне конструктора один партиал: sceneCheckView/Frame/Point/RingTrack (SceneCheck.cs:49,253), scene3dCanvas/Caption (Scene.cs:76-101), sceneSetup* (SceneSetup.cs), tutorial* (Tutorial.cs), voice* (Header.cs), login*/duo* (Login.cs), profile-поля (Profiles.cs).

Предложение выноса E2: поля уходят вместе со своим куском конструктора в подвид; классу остаются только root, contentPanel, band, bandFrame, statusHint, header и CurrentScreen. Объём: объявления полей 65-536 минус каркас и шапка, около 380 строк файла (с комментариями) уезжают в 7 подвидов; остаток файла около 90 строк объявлений.

## 3. E3: методы каркаса и свойства

| Член | Строки | Читает | Пишет | Зовёт | Кто зовёт член |
|---|---|---|---|---|---|
| GestureRoot (свойство) | 539 | CurrentScreen, root | нет | нет | окно |
| HeadAnswer (свойство) | 544 | нет | set: Login.cs:393, 748, 760 (RebuildLoginButtons) | нет | Login.cs, окно |
| HasHeadAnswer | 547 | HeadAnswer | нет | нет | окно |
| SceneCheckHoldHint (const) | 551 | нет | нет | нет | SceneCheck.cs:157 (строка в SetStatusLine) |
| SceneParamsEmptyHint (const) | 554 | нет | нет | нет | SceneParams.cs:125, Navigation.cs:186 |
| FindBandButton | 558-561 | band | нет | band.FindBandButton | Menu.cs:36, Settings.cs:97,99,168,169, SceneParams.cs:195,204,242, SceneCheck.cs:192,193,201, SceneSetup.cs:290 |
| StatusLineText | 565 | statusHint | нет | нет | проверки регрессии (окно/тесты); в партиалах не подтвердил |
| Root | 1142 | root | нет | нет | окно |
| IsBandFrame | 1146 | bandFrame | нет | band.IsBandFrame | Navigation.cs:1 (через bandFrame) |
| BandTitles | 1150 | band | нет | band.BandTitles | Profiles.cs (адаптер 697), окно |
| BandCount | 1153 | band | нет | band.BandCount | окно (регрессия) |
| PageIndicatorVisible | 1157 | band | нет | band.PageIndicatorVisible | окно (регрессия) |
| PageRingForwardElement | 1161 | band | нет | band | проверки регрессии |
| PageRingBackwardElement | 1163 | band | нет | band | проверки регрессии |
| ContentPanel | 1167 | contentPanel | нет | нет | окно |
| UseBandFrame | 1175-1178 | нет | нет | band.UseBandFrame | Navigation.cs:105 |
| ApplyBandFrameMetrics | 1184-1187 | нет | нет | band.ApplyBandFrameMetrics | cs:1295 (UpdateGridMetrics) |
| SetBand | 1195-1198 | нет | нет | band.SetBand | Camera.cs:2, Card.cs:4, Menu.cs:1, Profiles.cs:9, Scene.cs:1, SceneCheck.cs:2, SceneParams.cs:2, SceneSetup.cs:6, Settings.cs:2, Styles.cs:2, cs:2 |
| SetBandButtons | 1205-1208 | нет | нет | band.SetBandButtons | Tutorial.cs:162,166 |
| PlaceCardsRow | 1217-1220 | нет | нет | band.PlaceCardsRow | Styles.cs:239, Profiles.cs:710,724 (адаптеры) |
| SetContentRow | 1229-1232 | нет | нет | band.SetContentRow | Card.cs:212 |
| PlaceContentRowItems | 1239-1242 | нет | нет | band.PlaceContentRowItems | внешние зовущие не найдены: не подтвердил |
| SetPageIndicator | 1249-1252 | нет | нет | band.SetPageIndicator | Camera.cs:140, Styles.cs:191,240, Profiles.cs:695,711,726 (адаптеры) |
| RefreshBandFrame | 1260-1263 | нет | нет | band.RefreshBandFrame | окно (ApplyStage, по комментарию 1258); в партиалах не подтвердил |
| FrameAreaSize | 1270-1273 | band | нет | band.FrameAreaSize | cs:1281 |
| UpdateGridMetrics | 1279-1359 | FrameAreaSize, bandFrame, backButton, profileButton, loginNote, sceneCheckScreen, sceneParamsTable, scene3dCanvas, bandPanel, loginHeading, MentorPanelGeometry, tutorialMentorPanel, CurrentScreen, sceneParamsEmptyText, sceneCheckHint, sceneCheckCounter, sceneCheckResult, LayoutHeight (ContentFieldTop нет) | sceneCheckHintPx, sceneCheckInfoPx, sceneParamsFontPx, sceneParamsEmptyPx, tutorialStageScale, tutorialMentorPanel (Width, Margin), scene3dCanvas (HintFontSize, LabelFontSize), backButton/profileButton (MinHeight), loginNote (Margin, FontSize) | UpdatePlateOffsets, ApplyBandFrameMetrics, ApplySceneFieldColumns (SceneParams.cs:64), UpdateSceneCheckMockSize, UpdateSceneSetupMetrics, CameraRowsBuilder.ApplyDirectionFonts, FitSceneParamsFonts, PlaceTutorialColumn, MentorPanelGeometry (Tutorial.cs:205) | root.SizeChanged 766, root.AreaResized 769, Camera.cs:1, SceneParams.cs:1 |
| ApplyTableFonts (static) | 1363-1376 | VisualTreeHelper | FontSize детей | сам рекурсивно | SceneParams.cs:372 |
| SetStatusLine | 1381-1384 | CurrentScreen, sceneSetupStep, bandFrame, confirmMethods, StatusTexts.Resolve | statusHint.Text | StatusTexts.Resolve | Card.cs:2, Navigation.cs:2, Profiles.cs:6, SceneCheck.cs:2, SceneParams.cs:1, SceneSetup.cs:2, Settings.cs:1, BandFrame (действие конструктора 571) |
| ContentFieldTop | 1392-1404 | LayoutHeight, root (ActualHeight, RowDefinitions), contentPanel.Height | нет | нет | внешние зовущие не найдены: не подтвердил |

Предложение выноса E3: тела UpdateGridMetrics распадаются по подвидам (шапка: 1289-1292; вход: 1300, 1322-1323; сцена: 1301-1315, 1343-1358; обучение: 1325-1342; каркас: 1293-1296 в BandFrame). Остаётся диспетчер около 20 строк, зовущий Update<Подвид>Metrics каждого подвида через IPreGameFrameHost. Делегаты 1142-1273 остаются на классе (публичная поверхность). Объём: около 65 строк уезжает, остаток раздела около 55 строк.

## 4. E4: события

| Событие | Объявление | Поднимают | Кто ставит обработчик |
|---|---|---|---|
| LibraryRequested | cs:387 | нет прямых Invoke: не подтвердил; читается лямбдой Navigation.cs:205 (BackRoutes.Run) | окно |
| ProfileOpened | cs:390 | Login.cs:779 (кнопка места «Выбрать профиль») | окно |
| ProfileClosed | cs:393 | Profiles.cs:626 (CancelEditor), лямбда Navigation.cs:206 | окно |
| LoginAccepted | cs:396 | Login.cs:774 (кнопка «Это я») | окно |
| ProfileCreated | cs:399 | Profiles.cs:661 (SaveEditor) | окно |
| ProfileEdited | cs:402 | Profiles.cs:656 (SaveEditor) | окно |
| ProfileDeleted | cs:405 | Profiles.cs:593 (ConfirmProfileDelete) | окно |
| DebugRequested | cs:408 | cs:652 (Click headerGearButton) | окно |
| RecommendSectionShown | cs:412 | Profiles.cs:730 (аргумент адаптера NextUpList) | окно |
| ScreenShown | cs:416 | Navigation.cs:199 (Show) | окно |
| DuoConfirmRequested | cs:425 | Login.cs:756 | окно |
| DuoDeclineRequested | cs:429 | Login.cs:761 | окно |
| VoiceToggled | cs:520 | cs:627 (Click voiceButton) | окно |
| SceneCheckSkipped | cs:524 | SceneCheck.cs:125 (покачивание) | окно |
| SceneSetupRequested | cs:528 | SceneParams.cs:117, SceneCheck.cs:130 (кивки) | окно |
| TutorialSpeakerToggled | cs:536 | cs:638 (Click tutorialSoundButton) | окно |

Предложение выноса E4: события остаются на PreGameChrome (это его наружная поверхность для окна); подъёмы уезжают вместе с методами своих подвидов (профильные в IProfilesViewHost с событиями ProfileCreated/Edited/Deleted/Closed, входные в ILoginViewHost с LoginAccepted/DuoConfirmRequested/DuoDeclineRequested). Переподписок на события класса нет.

## 5. F1: публичная поверхность Profiles.cs 35-148

| Метод или свойство | Строки | Читает (объявление) | Пишет | Зовёт |
|---|---|---|---|---|
| SetProfiles | 36-66 | profileState (754), selectedProfileId (756), CurrentScreen (cs:273) | profileState, selectedProfileId | RebuildProfilePlate (Header.cs:89), RebuildProfiles, RebuildProfile, RebuildProfileEdit, RebuildProfileColours, RebuildProfileDelete, SetBreadcrumbs (Navigation.cs:308) |
| SetHistory | 71-83 | CurrentScreen | history (798) | RebuildHistory, RebuildRecord (Card.cs:178) |
| SetRecommendations | 87-106 | CurrentScreen | recommendations (801), recommendCatalog (802) | RebuildNextUp |
| SetAdvice | 111-119 | CurrentScreen | adviceMain (806), adviceNote (807) | UpdateNextUpStatusLine |
| RecommendVisible | 122-123 | CurrentScreen, recommendations | нет | окно |
| RecommendRowTexts | 125 | recommendRowTexts (809) | нет | регрессия |
| NextUpRowButtons | 127 | nextUpRowButtons (795) | нет | регрессия |
| HistoryRowTexts | 129 | historyRowTexts (791) | нет | регрессия |
| HistoryPage | 131 | historyPage (775) | нет | регрессия |
| HistoryRowButtons | 133 | historyRowButtons (793) | нет | регрессия |
| ProfileCardNames | 135 | profileCardNames (782) | нет | регрессия |
| MarkedProfileCard | 137 | markedProfileCard (786) | нет | регрессия |
| ProfileStatusText | 139 | profileStatusText (788) | нет | регрессия |
| ProfileCardButton | 141-144 | profileCardButtons (784) | нет | регрессия |
| ProfileCancelButtonElement | 146 | profileCancelButton (810) | нет | регрессия |

Чужие типы: ProfileStoreState, TrialAttempt, Recommendation, DanceRef. Поверхность уже совпадает с IProfilesView и IHistoryView (объявление класса:33).

Предложение выноса F1: остаётся на PreGameChrome как адаптер окна; при выносе профилей в отдельный подвид поверх уже есть IProfilesView (Features/ProfilesFeature.cs), переносится вместе с F2-F5.

## 6. F2: точки входа 150-251

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| OpenNewProfileScreen | 150-154 | нет | через OpenProfileEditor | OpenProfileEditor (183), Show (Navigation.cs:100) |
| IsProfileScreen (static) | 157-173 | нет | нет | Navigation.cs (BackRoutes и панель видимости) |
| CountProfilesPages | 176-179 | profileState, ProfilesPerPage (771) | нет | ProfilesList.CountPages (статика ProfilesListScreen) |
| OpenProfileEditor | 183-194 | ProfilePalette (373), ProfileById (325) | editingProfileId (758), editBack (765), editBackCloses (768), editorName (cs:276), editorColorIndex (762) | Array.IndexOf |
| EditorStep (internal) | 199-212 | loginDuoCreateMode (cs:346), editingProfileId, editBackCloses | нет | таблица шагов (окно) |
| OpenProfileEdit | 215-219 | selectedProfileId | через OpenProfileEditor | OpenProfileEditor, Show |
| OpenNewProfileFromList (internal) | 222-226 | нет | через OpenProfileEditor | OpenProfileEditor, Show; зовёт таблица переходов (Targets) |
| OpenProfileColours | 228-231 | нет | нет | Show |
| OpenProfileDelete | 233-241 | selectedProfileId | deleteProfileId (760) | Show |
| SelectProfileRow (internal) | 243-247 | нет | selectedProfileId | Show; зовёт клик карточки (ProfilesListScreen) |

Предложение выноса F2: вместе с F1 в подвид ProfilesFlowView или в существующий ProfilesFeature хост; состоянию редактора нужен свой тип ProfileEditorState (editingProfileId, editBack, editBackCloses, editorName, editorColorIndex), чистый, тестируется без окна. Объём: около 70 строк.

## 7. F3: списки и «Профиль» 252-416

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| RebuildProfiles | 252-255 | profileState, profilesPage (773), ProfilesPerPage | profilesPage | ProfilesList.Rebuild (адаптер 689) |
| TurnProfilesPage | 258-261 | то же | profilesPage | ProfilesList.Turn; зовёт Navigation.cs:292 |
| RebuildProfile | 266-296 | selectedProfileId, ProfileById, LayoutHeight (Card.cs:372) | contentPanel, contentRowElements, contentRowButtons, contentRowLabel, profileStatusText (788) | SetStatusLine, SetBand (BandItem, Targets), ProfileTexts.MeasuresText, BuildProfileCard |
| BuildProfileCard | 299-323 | LayoutHeight, profileCard (823) | profileCard, contentPanel | GameStyle, ColorBrush (674), ProfileTexts |
| ProfileById | 325-336 | profileState | нет | нет |
| RebuildHistory | 342-345 | history, historyPage, ListRowsPerPage (780) | historyPage | HistoryList.Rebuild (704) |
| TurnHistoryPage | 348-351 | то же | historyPage | HistoryList.Turn; зовёт Navigation.cs:298 |
| RebuildNextUp | 358-361 | recommendations, recommendCatalog, nextUpPage (777) | nextUpPage | NextUpList.Rebuild (718) |
| TurnNextUpPage | 364-367 | то же | nextUpPage | NextUpList.Turn; зовёт Navigation.cs:301 |
| UpdateNextUpStatusLine | 372-380 | CurrentScreen, recommendations, adviceMain, adviceNote | нет | NextUpList.UpdateStatusLine |
| MakeRowCard (2 перегрузки) | 383-405 | нет | нет | TargetButtons, GameStyle, FlowDecl.SetKind/SetTarget; зовут адаптеры HistoryList и NextUpList (713, 727) |
| RebuildMeasures | 409-412 | selectedProfileId | нет | MeasuresTable.Rebuild (734); зовёт таблицу экранов Navigation.cs:66 |

Предложение выноса F3: тела уже уехали в ProfilesListScreen, HistoryScreen, NextUpScreen, MeasuresScreen; остались обёртки-страницы около 60 строк. Состояние страниц (profilesPage, historyPage, nextUpPage) и регрессионные списки (historyRowTexts, historyRowButtons, nextUpRowButtons, recommendRowTexts) уезжают в те же подвиды; PreGameChrome остаётся с профилями и страницами. Препятствие: адаптеры держат лямбды над полями класса (contentRowLabel, markedProfileCard), это ок.

## 8. F4: редактор «Изменить» и «Цвета» 417-553

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| RebuildProfileEdit | 417-453 | editingProfileId, ProfileById, sensorRunning (Login.cs), bandButtons (746), editorNameField (812), editorName | contentPanel, contentRowElements, contentRowButtons, contentRowLabel, editorSaveButton (814), profileCancelButton, editorNameField.Text | SetBand (BandItem: ProfileColours, RemeasureMeasures, ProfileSave, ProfileEditCancel), BuildEditorContent (456), UpdateSaveAvailability (665) |
| BuildEditorContent | 456-509 | editorNameField, LayoutHeight | contentPanel | VisualTreeHelper.GetParent, GameStyle, ProfileTexts |
| RebuildProfileColours | 513-542 | ProfilePalette, editorColorIndex, editingProfileId, ProfileById, bandButtons | contentPanel, contentRowElements, contentRowButtons, contentRowLabel, bandButtons (Background, BorderBrush, BorderThickness) | SetBand (Targets.ProfileColour), SelectedSpotLabel (544), SetStatusLine |
| SelectedSpotLabel (static) | 544-551 | нет | нет | GameStyle |

Предложение выноса F4: подвид ProfileEditorView (файл PreGameChrome.ProfileEditorView.cs), поверхность IProfileEditorView (contentPanel, band-кнопки, поле имени) и IProfileEditorHost (ProfileById, sensorRunning, SetStatusLine, LayoutHeight). Чистая часть: расчёт доступности «Сохранить» и выбор индекса цвета, тестируется без окна. Препятствия: editorNameField живёт вне дерева и переезжает между родителями (476-487); поле имени строится в конструкторе PreGameChrome (779-796). Объём: около 105 строк уезжает, Profiles.cs сокращается до 720.

## 9. F5: «Удалить», действия правки, помощники 554-682

| Метод | Строки | Читает | Пишет | Зовёт |
|---|---|---|---|---|
| RebuildProfileDelete | 554-585 | deleteProfileId, ProfileById, LayoutHeight, bandButtons | contentPanel, contentRowElements, contentRowButtons, contentRowLabel | SetBand (Targets.ProfileDelete, ProfileDeleteCancel), GameStyle |
| ConfirmProfileDelete (internal) | 589-598 | deleteProfileId | deleteProfileId | ProfileDeleted?.Invoke, Show; зовёт таблица |
| CancelProfileDelete (internal) | 601-605 | нет | deleteProfileId | Show; зовёт таблица |
| SaveEditorFromBand (internal) | 608-611 | editingProfileId | нет | ProfileById, SaveEditor (644); зовёт таблица |
| PickEditorColour (internal) | 614-618 | нет | editorColorIndex | Show; зовёт таблица |
| CancelEditor (internal) | 622-632 | editBackCloses, loginDuoCreateMode, editBack | editingProfileId | ProfileClosed?.Invoke, Show; зовут «Отмена», «‹ Назад», таблица |
| DanceRefTitle (static internal) | 636-639 | нет | нет | HistoryTexts.DanceRefTitle |
| SaveEditor | 644-663 | editorNameField, ProfilePalette, editorColorIndex | editingProfileId | ProfileEdited?.Invoke, ProfileCreated?.Invoke, Show |
| UpdateSaveAvailability | 665-672 | editorSaveButton, editorNameField | editorSaveButton.IsEnabled | RebuildProfileEdit 452, конструктор 794 (TextChanged) |
| ColorBrush (static) | 674-677 | нет | нет | PlayerCardFactory.ColorBrush; зовут BuildProfileCard 309, RebuildProfileColours 532 |

Предложение выноса F5: действия таблицы (ConfirmProfileDelete, CancelProfileDelete, SaveEditorFromBand, PickEditorColour, CancelEditor) и SaveEditor уходят в тот же ProfileEditorView и в ProfileDeleteView; им нужен IProfileFlowHost с Show, ProfileById и событиями ProfileCreated/Edited/Deleted/Closed. Объём: около 100 строк.

## 10. F6: адаптеры и поля 683-823

Как устроены адаптеры (образец для новых подвидов): ленивое свойство, строящее экран один раз (689, 704, 718, 734); параметры конструктора делятся на четыре группы: панели и ряды рамки (contentPanel, contentRowElements, contentRowButtons), операции рамки как делегаты или лямбды (contentRowLabel setter, SetBand, PlaceCardsRow, SetPageIndicator, SetStatusLine, MakeRowCard), данные экрана (profileState, history, recommendations, recommendCatalog, adviceMain, adviceNote), регрессионные коллекции по ссылке (profileCardNames, profileCardButtons, historyRowTexts, historyRowButtons, nextUpRowButtons, recommendRowTexts) и лямбды-связки (bandTitles, bandButtons, markedProfileCard setter, RecommendSectionShown invoker, UpdateNextUpStatusLine, ProfileById).

| Адаптер | Строки | Параметры сверх общего набора |
|---|---|---|
| ProfilesList | 688-701 | bandTitles getter, bandButtons getter, profileCardNames, profileCardButtons, markedProfileCard setter |
| HistoryList | 703-715 | PlaceCardsRow, MakeRowCard, historyRowTexts, historyRowButtons |
| NextUpList | 717-731 | PlaceCardsRow, MakeRowCard, nextUpRowButtons, recommendRowTexts, RecommendSectionShown invoker, UpdateNextUpStatusLine |
| MeasuresTable | 733-742 | cardsRowElements (cs:367), measuresScreen (752), ProfileById |

Поля 744-823: bandButtons (746, делегат band.BandButtons), bandTitles (749), measuresScreen (752), profileState (754), selectedProfileId (756), editingProfileId (758), deleteProfileId (760), editorColorIndex (762), editBack (765), editBackCloses (768), ProfilesPerPage (771, const), profilesPage (773), historyPage (775), nextUpPage (777), ListRowsPerPage (780, const), profileCardNames (782), profileCardButtons (784), markedProfileCard (786), profileStatusText (788), historyRowTexts (791), historyRowButtons (793), nextUpRowButtons (795), history (798), recommendations (801), recommendCatalog (802), adviceMain (806), adviceNote (807), recommendRowTexts (809), profileCancelButton (810), editorNameField (812), editorSaveButton (814), contentRowButtons (817, делегат band), contentRowElements (820, делегат band), profileCard (823).

Читатели вне Profiles.cs: editingProfileId тоже читает Login.cs (EditingProfileId:83); loginDuoCreateMode связан с EditorStep и CancelEditor; history и RebuildRecord зовёт Card.cs:81; measuresScreen строится конструктором cs:774.

Предложение выноса F6: по образцу адаптеров. Новый подвид получает конструктор с панелями, операциями-делегатами и данными; регрессионные коллекции передаются по ссылке и остаются доступны классу через свойства только с get. Порядок любой, адаптеры не мешают.

## 11. Порядок выносов

1. Первый и независимый: TutorialChrome (куски конструктора 1022-1091 + поля 431-486 + UpdateGridMetrics 1325-1342): Tutorial.cs уже содержит почти всю логику (ITutorialView), подвид забирает только построение; мешает tutorialStageScale, который пишет UpdateGridMetrics.
2. Параллельно с ним SceneCheckChrome (1093-1133 + поля 94-106, 214-217): SceneCheck.cs уже держит логику, читатели полей только он.
3. LoginChrome (798-1020 + поля 236-346 + UpdateGridMetrics 1300, 1322-1323 и UpdateLoginPanelSizes уже в Login.cs): самый крупный, около 320 строк; делать после шапки, потому что voiceButton и tutorialSoundButton стоят в headerRightPanel шапки.
4. HeaderChrome (601-657 + поля 87, 230-259 + UpdateGridMetrics 1289-1292): до входа; voice поля 488-517 уезжают с Header.cs (UpdateVoiceButtonVisibility, SetVoice уже там).
5. SceneSetupChrome (659-755 + поля 118-206 + UpdateGridMetrics 1301-1315, 1343-1358): после SceneCheck, общий член sceneSetupPair и полоса.
6. ProfileEditorView (F4+F5, около 205 строк): независим от пунктов 1-5, но зависит от решения по editorNameField, который строит конструктор 779-796.
7. MeasuresChrome и Scene3dChrome: мелкие, по 4-11 строк, вместе с любым шагом.
Независимые: 1, 2, 6. Остальные требуют порядка: 3 до 4 (поля входа читают headerRightPanel), 5 после 2 (общая геометрия в UpdateGridMetrics).
