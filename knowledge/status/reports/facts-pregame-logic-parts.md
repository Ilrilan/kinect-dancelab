# Разведка ex22: пять частей PreGameChrome с логикой

Дата: 25.12.2026
Статус: собрано, см. секции ниже

## Собрано

Общая картина: все пять файлов это partial-части класса PreGameChrome (PlayerTrial).
Рефлексия GetField: 0 вхождений по всем полям пяти файлов в tests и tools.
Общие члены окна, которыми пользуются части: root (PreGameChrome.cs:65), header
(PreGameChrome.cs:87), statusHint (PreGameChrome.cs:90), bandFrame (PreGameChrome.cs:83),
contentPanel (PreGameChrome.cs:69), CurrentScreen (PreGameChrome.cs:257), HeadAnswer
(PreGameChrome.cs:499), SetBand (PreGameChrome.cs:913), SetContentRow (PreGameChrome.cs:947),
PlaceCardsRow (PreGameChrome.cs:935), SetPageIndicator (PreGameChrome.cs:967),
FindBandButton (PreGameChrome.cs:513; Band.cs:78 однофамилец), SetStatusLine
(PreGameChrome.cs:1099), UseBandFrame (PreGameChrome.cs:893), UpdateGridMetrics
(PreGameChrome.cs:997), bandButtons (Profiles.cs:746), contentRowButtons
(Profiles.cs:817), contentRowElements (Profiles.cs:820), contentRowLabel
(PreGameChrome.cs:343), cardsRowElements (PreGameChrome.cs:351), DiagonalSteps
(PreGameChrome.cs:116), RecordSpeedSteps (PreGameChrome.cs:248), SceneSetupTargetFractions
(PreGameChrome.cs:159), LibraryRequested (PreGameChrome.cs:371), ProfileClosed
(PreGameChrome.cs:377), ScreenShown (PreGameChrome.cs:400), breadcrumbs
(PreGameChrome.cs:232), backButton (PreGameChrome.cs:222), voiceButton/voiceBox
(PreGameChrome.cs:460/472), tutorialSoundButton (PreGameChrome.cs:454),
stubTitle (PreGameChrome.cs:215).

### 1. PreGameChrome.Navigation.cs (259 код-строк, файл 349 строк)

Секции:
| Строки | Что | Код-строк | Члены |
|---|---|---|---|
| 33-48 | перенос элемента, видимость панелей, кеш таблицы | 12 | MoveTo, PanelsVisibility, screenRebuilds |
| 51-75 | таблица экран-перестройка, 22 записи | 25 | ScreenRebuildsTable |
| 77-97 | заголовок для проверок, последняя страница карточек | 14 | HeaderText, ShowLastPage, PageCount |
| 100-200 | единый вход смены экрана | 85 | Show |
| 203-207 | назад по таблице переходов | 4 | GoBack |
| 212-304 | листание: есть ли страницы, границы, переворот | 71 | HasPages, CanTurnForward, CanTurnBackward, TurnPage |
| 308-343 | шапка: Нет, Назад, голос, заголовок | 32 | SetBreadcrumbs |
| 347 | свойство возврата профилей | 1 | ProfileReturnScreen |

Методы (читает / пишет / зовёт / кто зовёт вне секции):
- MoveTo (35-38): зовёт ElementMover.Move; зовут SceneSetup.cs:67-70,84-86.
- PanelsVisibility (42-44): читает loginScreen, measuresScreen, statusHint,
  tutorialMentorPanel, sceneCheckScreen, sceneSetupScreen, scene3dScreen,
  sceneParamsTable, sceneSetupPointsLayer, sceneSetupTopStrip; строит тип
  ScreenPanelsVisibility; зовёт только Show.
- ScreenRebuildsTable (51-75): таблица на 22 Rebuild-метода других секций;
  зовут только внутри Show (174).
- HeaderText (77): читает breadcrumbs (PreGameChrome.cs:232); внешних читателей
  не найдено.
- ShowLastPage (80-91): пишет recordsPage (Styles.cs:299); зовёт PageCount,
  RebuildRecords; зовёт MainWindow.Startup.cs:436.
- PageCount (93-97): читает genreCode, classAdvanced, classFull (Styles.cs:283-289),
  CardsPerPage (Styles.cs:291); зовёт BuildCards (Styles.cs:259); зовут Styles.cs:62
  (RecordsPageCount), ShowLastPage, TurnRecordsPage, CanTurnForward.
- Show (100-200): читает UseBandFrame (PreGameChrome.cs:893), IsProfileScreen
  (Profiles.cs:157), CurrentScreen (PreGameChrome.cs:257), bandFrame, SetStatusLine,
  remeasureMode (Login.cs:936), remeasureName (PreGameChrome.cs:354), ProfileById
  (Profiles.cs, строку не уточнил), selectedProfileId (Profiles.cs:756), profileState
  (Profiles.cs:754), HeadAnswer (PreGameChrome.cs:499), loginButtonsKey (Login.cs:898),
  SceneKnown (SceneParams.cs:275), SceneParamsEmptyHint (PreGameChrome.cs, строку не
  уточнил); пишет remeasureMode, remeasureName, stylesPage, recordsPage, profilesPage,
  cameraPage, historyPage, nextUpPage, selectedProfileId, HeadAnswer,
  sceneSetupDoneButton (SceneSetup.cs:372), settingsMinusButton/settingsPlusButton
  (Settings.cs:297-298), recordStatusText (Card.cs:357), loginButtonsKey;
  зовёт UpdateHeaderTargetTags (Header.cs:72), PanelsVisibility, ScreenRebuildsTable,
  UpdateRecordStatusLine (Card.cs:246), UpdateLogin (Login.cs:483), SetBreadcrumbs,
  ScreenShown (PreGameChrome.cs:400). Внешние зовущие: MainWindow.Flow.Scene.cs:145,229;
  MainWindow.Flow.Login.cs:139,207; MainWindow.Flow.Record.cs:74,162,192;
  MainWindow.Flow.Profiles.cs:117; MainWindow.Flow.Misc.cs:73; MainWindow.Media.cs:50;
  MainWindow.Duo.cs:362; MainWindow.Startup.cs (блок 117-565);
  MainWindow.Input.cs:530-533,785; Features/RecordCardFeature.cs:159,198;
  Features/SceneCheckRunner.cs:75,97,218; Features/ProfilesFeature.cs:287;
  тесты tests/DanceLab.View.Tests/GestureTargetsTree.cs:90.
- GoBack (203-207): зовёт BackRoutes.Run (тип T111f8sl4) с Show, LibraryRequested
  (PreGameChrome.cs:371), CameraRowBack (Camera.cs:49), secondRowOpen (Camera.cs:197),
  ProfileClosed (PreGameChrome.cs:377), CancelEditor (Profiles.cs:622). Внешние
  зовущие: MainWindow.Input.cs:518,519,526,534-536,806.
- HasPages (212-229): читает CurrentScreen. Внешние: MainWindow.Input.cs:755,
  PreGameChrome.cs:527.
- CanTurnForward (231-253): читает stylesPage (Styles.cs:296), CountStylesPages
  (Styles.cs:127), cameraPage (Camera.cs:200), CountCameraPages (Camera.cs),
  profilesPage (Profiles.cs:773), CountProfilesPages (Profiles.cs), recordsPage,
  PageCount, historyPage (Profiles.cs:775), history (Profiles.cs:798),
  ListRowsPerPage (Profiles.cs:780), nextUpPage (Profiles.cs:777), recommendations
  (Profiles.cs:801). Внешние: MainWindow.Input.cs:207,218.
- CanTurnBackward (255-277): читает те же поля страниц. Внешние:
  MainWindow.Input.cs:208,218.
- TurnPage (281-304): зовёт TurnStylesPage (Styles.cs:146), TurnCameraPage (Camera.cs),
  TurnProfilesPage (Profiles.cs), TurnRecordsPage (Styles.cs:133), TurnHistoryPage
  (Profiles.cs), TurnNextUpPage (Profiles.cs). Внешние: MainWindow.Input.cs:211,215,814,817;
  MainWindow.Startup.cs:244,389,540; Regression/CatalogRunsRegression.cs:129;
  Regression/CatalogVoiceTabsRegression.cs:106. Однофамилец: PauseCameraScreens.TurnPage
  (PauseCameraScreens.cs:234) из GameChrome.cs:379 - имя.
- SetBreadcrumbs (308-343): читает noButton (Header.cs:36), backButton
  (PreGameChrome.cs:222), header (PreGameChrome.cs:87), backLayoutHooked (Header.cs:41),
  NoButtonPlacement (тип), NoButtonShown (Header.cs:64), UpdatePlateOffsets (Header.cs:151),
  tutorialSoundButton, voiceButton, voiceBox, IsProfileScreen, ProfileReturnScreen,
  editBack/editBackCloses (Profiles.cs:765/768), breadcrumbs, ScreenTitles (тип),
  stubTitle (PreGameChrome.cs:215), genreCode (Styles.cs:283), currentRecord (Card.cs:330),
  RecordTitle (Card.cs:320); пишет backButton.Content, breadcrumbs.Text, видимости
  кнопок. Вне секции зовут: Card.cs:68 (SetRecord), Styles.cs:75,107 (SetRecords,
  SetGenre), Profiles.cs:65.
- ProfileReturnScreen (347): пишет Show:111. Внешние читатели:
  MainWindow.Flow.Profiles.cs:50,88,130; Features/ProfilesFeature.cs:287;
  Features/LoginFeature.cs:865; интерфейсы Features/IProfilesView.cs:27,
  Login/ILoginView.cs:34.

Поля: screenRebuilds (48) - вне секции нет. ProfileReturnScreen (347) - см. выше.

Предложение выноса (цель: убрать 60+ из 259):
1. PagedScreenNavigation: HasPages, CanTurnForward, CanTurnBackward, TurnPage
   (около 71 код-строки). Поверхность: делегат Func<PreGameScreen> на CurrentScreen;
   делегаты-счётчики CountStylesPages, CountCameraPages, CountProfilesPages, PageCount;
   делегаты-перевороты TurnStylesPage, TurnCameraPage, TurnProfilesPage,
   TurnRecordsPage, TurnHistoryPage, TurnNextUpPage; делегаты-чтение history.Count
   и recommendations.Count. Личное: switch-таблицы экранов. В классе остаются
   переходники с прежними именами и сигнатурами (10 строк). Остаток около 195-200.
2. (по желанию) ScreenPageResets: таблица сброса страниц из Show (131-154, около
   20 строк) в чистый тип с делегатами-писателями страниц.
Помехи: поля страниц общие с Styles/Camera/Profiles (Show и CanTurn* читают их
напрямую); TurnPage зовут окно и Regression; PageCount зовётся из Styles.

### 2. PreGameChrome.SceneParams.cs (247 код-строк, файл 397 строк)

Секции:
| Строки | Что | Код-строк | Члены |
|---|---|---|---|
| 35-67 | свойства для проверок и колонки поля сцены | 30 | SceneParamsText, DiagonalButtonTitles, SelectedDiagonalButtonTitle, SelectedDiagonalStep, SelectedSensorHeightStep, SelectedSensorHeightBySensor, HeightButtonTitles, SceneParamsSaveButton, SceneParamsTableVisual, ApplySceneFieldColumns |
| 74-139 | перестройка экрана параметров | 55 | RebuildSceneParams |
| 142-173 | константа и поля высоты сенсора | 18 | SensorHeightRowName, selectedSensorHeight, selectedHeightBySensor, sceneParamsHeightBand, HasScene, HeightBandOpen, measuredSensorHeightM, heightButtonTitles, sensorHeightValueText, sensorHeightMarkText |
| 180-218 | полоса параметров (диагональ и высота) | 33 | BuildSceneParamsBand |
| 222-271 | выбор высоты, измерение, подсветка, строка высоты | 35 | StepSensorHeight, SetMeasuredSensorHeight, ApplyHeightHighlight, RenderSensorHeightRow |
| 275-345 | состояние режима, выбор ступеней, строки таблицы | 40 | SceneKnown, StepOfDiagonal, ApplyDiagonalHighlight, SelectDiagonalStep, OpenHeightBand, StepSensorHeightDown, StepSensorHeightUp, SelectHeightBySensor, ShowDiagonalBand, HasSceneParamsChoice, SceneParamRows, PointM |
| 354-373 | ширина блока и подбор шрифта | 15 | SceneParamsBlockWidth, FitSceneParamsFonts |
| 376-396 | поля таблицы и сцены | 18 | sceneParamsTable, sceneData, diagonalButtons, diagonalButtonTitles, selectedDiagonalButtonTitle, selectedDiagonal, sceneParamsSaveButton, sceneParamsText, sceneParamsFontPx |

Методы:
- ApplySceneFieldColumns (64-67): читает root (PreGameChrome.cs:65), LayoutHeight
  (Card.cs:372); зовут PreGameChrome.cs:1021-1022, PreGameChrome.SceneCheck.cs:142.
- RebuildSceneParams (74-139): читает SceneKnown, sceneParamsTable (378),
  contentPanel (PreGameChrome.cs:69), sceneParamsEmptyPx/sceneParamsEmptyText
  (PreGameChrome.cs:207/211), DiagonalSteps (PreGameChrome.cs:116); пишет
  sceneParamsText, selectedDiagonal, sceneParamsEmptyText, sensorHeightValueText,
  sensorHeightMarkText, HeadAnswer; зовёт SetBand (PreGameChrome.cs:913),
  SceneSetupRequested (событие, строку не уточнил), SceneParamsTableContent.Build,
  FitSceneParamsFonts, BuildSceneParamsBand, SetStatusLine. Вне секции зовут:
  PreGameChrome.Scene.cs:66 (SetScene), Navigation.cs:68 (таблица).
- BuildSceneParamsBand (180-218): читает DiagonalSteps, sceneData (380); зовёт
  SetBand, SceneParamsBandItems.Build, FindBandButton, ApplyHeightHighlight,
  ApplyDiagonalHighlight, StepOfDiagonal; пишет sceneParamsSaveButton,
  diagonalButtons, diagonalButtonTitles, heightButtonTitles. Вне секции нет.
- StepSensorHeight (222-229): читает sceneData; зовёт SceneParamStepMath,
  RenderSensorHeightRow; пишет selectedSensorHeight, selectedHeightBySensor.
- SetMeasuredSensorHeight (233-236): пишет measuredSensorHeightM. Внешние:
  Features/SceneCheckFeature.cs:105,133; интерфейс Features/ISceneCheckView.cs:38.
- ApplyHeightHighlight (240-248): зовёт FindBandButton, TargetButtons,
  SensorHeightRowTexts; читает sceneData.
- RenderSensorHeightRow (253-271): читает/пишет sensorHeightValueText,
  sensorHeightMarkText, measuredSensorHeightM, sceneData.
- SceneKnown (275): SceneParamsKnown.HasData(sceneData); внешние читатели:
  Navigation.cs:185.
- StepOfDiagonal (277-280): внешние читатели: PreGameChrome.SceneSetup.cs:249.
- ApplyDiagonalHighlight (282-289): пишет selectedDiagonalButtonTitle; читает
  diagonalButtons, diagonalButtonTitles.
- SelectDiagonalStep (294-298): пишет selectedDiagonal. Внешние:
  MainWindow.Flow.Scene.cs:262.
- OpenHeightBand (302-306): пишет sceneParamsHeightBand. Внешние:
  MainWindow.Flow.Scene.cs:252; тесты tests/DanceLab.View.Tests/FlowSceneButtonsTests.cs:176,
  FlowSceneParamsHeightButtonsTests.cs:36, GestureTargetsTree.Scene.cs:27,
  GestureTargetsTree.cs:90.
- StepSensorHeightDown/Up (309-318), SelectHeightBySensor (321-327),
  ShowDiagonalBand (330-334): внешние MainWindow.Flow.Scene.cs:188-191,253-256;
  заглушки тестов FlowPreGameActionsStubNode.Scene.cs:19-22.
- HasSceneParamsChoice (338-339): читает selectedDiagonal, selectedSensorHeight,
  selectedHeightBySensor. Внешние: MainWindow.Flow.Scene.cs:237.
- SceneParamRows (342-345): зовёт SceneParamRowTexts.Build; читает sceneData,
  measuredSensorHeightM.
- PointM (347-350): обёртка SceneParamRowTexts.PointM; в файле не зовётся,
  внешних зовущих не искал, возможный мёртвый переходник.
- SceneParamsBlockWidth (354-357): читает root.
- FitSceneParamsFonts (363-373): зовёт SceneParamsFontFit.Fit, ApplyTableFonts
  (чужой метод, строку не уточнил); читает root, sceneParamsTable. Внешние:
  PreGameChrome.cs:1065 (UpdateGridMetrics).

Поля вне секции: sceneParamsTable (378) - читают Navigation.cs:44,
PreGameChrome.cs:571,1022; sceneData (380) - пишет PreGameChrome.Scene.cs:63,
читают Scene.cs:100-101, SceneSetup.cs:249; sceneParamsFontPx (395) - пишет
PreGameChrome.cs:1027; sceneParamsEmptyText/sceneParamsEmptyPx объявлены
PreGameChrome.cs:211/207, пишет RebuildSceneParams:112-113 и
PreGameChrome.cs:1066-1068; selectedSensorHeight, selectedHeightBySensor,
sceneParamsHeightBand, measuredSensorHeightM, heightButtonTitles, sensorHeightValueText,
sensorHeightMarkText, diagonalButtons, diagonalButtonTitles, selectedDiagonalButtonTitle,
selectedDiagonal, sceneParamsSaveButton, sceneParamsText - вне секции не найдено.

Предложение выноса (цель: убрать 47+ из 247):
1. SensorHeightEditor: полоса высоты сенсора и её состояние. Личное:
   selectedSensorHeight, selectedHeightBySensor, measuredSensorHeightM,
   heightButtonTitles, sensorHeightValueText, sensorHeightMarkText, методы
   StepSensorHeight, StepSensorHeightDown/Up, SelectHeightBySensor,
   SetMeasuredSensorHeight, ApplyHeightHighlight, RenderSensorHeightRow,
   OpenHeightBand, ShowDiagonalBand. Поверхность: sceneData (данные), FindBandButton
   и SetBand как делегаты, TargetButtons.MarkTargetSelected (тип), SceneParamStepMath/
   SensorHeightRowTexts/SceneParamsBandItems (типы). Около 95-105 код-строк уедет,
   остаток около 145-150. Переходники с прежними именами остаются в классе.
2. (по желанию) SceneParamsTableBuilder: RebuildSceneParams + SceneParamRows +
   FitSceneParamsFonts + SceneParamsBlockWidth. Помеха: много состояния окна
   (contentPanel, HeadAnswer, SetStatusLine, sceneParamsEmpty*).
Помехи: BuildSceneParamsBand ведёт оба режима полосы (диагональ остаётся в классе,
высота уезжает); OpenHeightBand/ShowDiagonalBand переключают общий флаг
sceneParamsHeightBand и зовут общий BuildSceneParamsBand.

### 3. PreGameChrome.Card.cs (241 код-строк, файл 375 строк)

Секции:
| Строки | Что | Код-строк | Члены |
|---|---|---|---|
| 34-57 | свойства для проверок | 20 | ViewCameraNumber, PreviewOfferRoot, TakesCount, RecordStatusText, RecordCameraButton, TakePrevButton, TakeNextButton, CameraPositions, CameraButtonCount |
| 60-150 | входы окна Set* | 75 | SetRecord, SetTakes, SetSpeed, SetCameraPositions, SetViewCamera, SetViewsState |
| 153-172 | подсветка ракурса, порядок исполнений | 15 | ApplyViewCamera, CompareTakes |
| 178-223 | перестройка карточки записи | 40 | RebuildRecord |
| 229-242 | экраны показа | 10 | RebuildPreviewOffer, RebuildPreviewDone |
| 246-289 | строка состояния и карточка сведений | 38 | UpdateRecordStatusLine |
| 294-317 | карточка сведений и её геометрия | 15 | BuildRecordCard, UpdateRecordCardGeometry |
| 320-326 | обёртки текстов и звёзд | 5 | RecordTitle, DanceTitle, MakeStars, FormatDuration |
| 329-372 | поля | 35 | currentRecord, takes, takeCurrent, shownSpeed, duoCardOn, playersCountShown, playersOneButton, playersTwoButton, cameraCardButton, takePrevButton, takeNextButton, shownSecondCamera, recordCard, cameraPositions, recordStatusText, shownViewCamera, shownViewAvailable, shownViewGameForm, SpeedSelected, LayoutHeight |

Методы:
- SetRecord (60-69): пишет currentRecord (330); зовёт RebuildRecord,
  SetBreadcrumbs (Navigation). Внешние: Features/RecordCardFeature.cs:157;
  интерфейс Features/IRecordCardView.cs:40.
- SetTakes (72-80): пишет takes (332), takeCurrent (334). Внешние:
  Features/RecordCardFeature.cs:158; IRecordCardView.cs:41.
- SetSpeed (84-91): пишет shownSpeed (336); зовёт RecordSpeedBand.Highlight.
  Внешние: Features/RecordCardFeature.cs:160, Features/RecordCardSpeed.cs:94;
  IRecordCardView.cs:43. Однофамильцы SetSpeed: BottomBand.cs:185, GameChrome.cs:259,
  Attempt/IAttemptView.cs:61 - имя.
- SetCameraPositions (95-116): пишет cameraPositions (354); зовёт RebuildCamera
  (Camera.cs). Внешние: Features/CardViewController.cs:93; Features/IViewsPreGameView.cs:13.
- SetViewCamera (120-126): пишет shownViewCamera (360), shownViewAvailable (363),
  shownViewGameForm (366); зовёт ApplyViewCamera. Внешние:
  Features/CardViewController.cs:94,180; IViewsPreGameView.cs:16.
- SetViewsState (131-150): пишет shownViewCount (PreGameChrome.cs, около 338,
  поле чужой секции), secondRowOpen (Camera.cs:197, чужое), shownSecondCamera (348);
  зовёт BuildCameraPositionRows (Camera.cs), UpdateRecordStatusLine, RebuildViews
  (Camera.cs). Внешние: MainWindow.Startup.cs:259; Features/CardViewController.cs:95;
  IViewsPreGameView.cs:19.
- ApplyViewCamera (153-169): читает shownViewCount, secondRowOpen, shownSecondCamera,
  shownViewCamera, cameraButtons (Camera.cs); зовёт UpdateRecordStatusLine.
- CompareTakes (172): обёртка TakesOrder.Compare. Внешние: Styles.cs:37
  (конструктор RecordCardsBuilder), Features/RecordCardTakes.cs:44.
- RebuildRecord (178-223): читает/пишет contentPanel, contentRowElements,
  contentRowButtons, contentRowLabel, bandButtons; зовёт SetBand, SetContentRow;
  RecordSpeedBand.Items, RecordCardRow.Build/ApplySteps, duoCardOn (340),
  playersCountShown (341); пишет playersOneButton/playersTwoButton/cameraCardButton/
  takePrevButton/takeNextButton (342-346); зовёт UpdateRecordStatusLine.
  Вне секции зовут: Navigation.cs:56 (таблица), Profiles.cs:81, Login.cs:195,
  SetRecord, SetTakes.
- RebuildPreviewOffer/RebuildPreviewDone (229-242): зовёт PreviewScreens.BuildOffer/
  BuildDone; читает contentPanel, contentRowElements, contentRowButtons,
  cardsRowElements (PreGameChrome.cs:351), contentRowLabel, SetBand, LayoutHeight.
  Вне секции: Navigation.cs:73,74 (таблица).
- UpdateRecordStatusLine (246-289): читает cameraPositions, ViewCameraLabels,
  RecordCardTexts, TakesOrder.IndexOf, currentRecord, shownViewCamera,
  shownViewGameForm, shownViewCount, shownSecondCamera, takes, takeCurrent;
  пишет recordStatusText (357), statusHint (PreGameChrome.cs:90); зовёт
  SetStatusLine, BuildRecordCard. Вне секции зовут: Camera.cs:41,55,67,86,179;
  Navigation.cs:178; внутри: SetViewsState, ApplyViewCamera, RebuildRecord.
- BuildRecordCard (294-306): пишет recordCard (351); зовёт RecordInfoCard.Card,
  UpdateRecordCardGeometry; читает contentPanel, LayoutHeight (372).
- UpdateRecordCardGeometry (314-317): зовёт RecordInfoCard.UpdateGeometry;
  читает recordCard, LayoutHeight, contentRowElements, ContentFieldTop (чужой
  метод, строку не уточнил). Внешние: PreGameChrome.cs:526 (список операций
  геометрии).
- RecordTitle (320), DanceTitle (322): обёртки RecordCardTexts. Внешние:
  Navigation.cs:342 (RecordTitle), Styles.cs:230 (DanceTitle).
- MakeStars (324), FormatDuration (326): обёртки RecordCardStars. Внешние:
  Styles.cs:41 (делегаты RecordsCardFactory).

Поля вне секции: currentRecord (330) - читают Navigation.cs:342, Styles.cs:243;
duoCardOn (340), playersCountShown (341) - пишет PreGameChrome.Login.cs:191-192;
playersOneButton/playersTwoButton (342-343) - читают Login.cs:184,186 (свойства);
shownSecondCamera (348) - читает Camera.cs:123; cameraPositions (354) - читают
Camera.cs:73,130; shownViewCamera (360) - читает Camera.cs:123; SpeedSelected (368) -
подписка MainWindow.Flow.Record.cs:89. Однофамильцы: SpeedSelected у BottomBand
(BottomBand.cs:50) и GameChrome (GameChrome.cs:170) - имя; recordCard у
MainWindow.Card.cs:28 (свойство окна RecordCardFeature) - имя. takes, takeCurrent,
shownSpeed, cameraCardButton, takePrevButton, takeNextButton, recordCard,
recordStatusText, shownViewAvailable, shownViewGameForm - вне секции не найдено;
LayoutHeight - найден читатель SceneParams.cs:66, полный список не собирал.

Тесты: Regression/CatalogRingCardsRegression.cs (TakePrevButton:100,102,
RecordStatusText:107-108); регрессии карточек и записей идут через CardTitles,
RecordsPage, RecordsPageCount, ShowLastPage (см. Styles).

Предложение выноса (цель: убрать 41+ из 241):
1. RecordCardState: состояние карточки и входы окна. Личное: currentRecord, takes,
   takeCurrent, shownSpeed, cameraPositions, shownViewCamera, shownViewAvailable,
   shownViewGameForm, shownSecondCamera, recordStatusText + методы SetRecord, SetTakes,
   SetSpeed, SetCameraPositions, SetViewCamera, SetViewsState, ApplyViewCamera,
   UpdateRecordStatusLine. Поверхность: делегат CurrentScreen, делегаты перестроек
   RebuildRecord/RebuildCamera/RebuildViews, элементы statusHint и SetStatusLine как
   вид-операции, RecordCardTexts/TakesOrder/ViewCameraLabels/RecordInfoCard (типы).
   Около 130-150 код-строк уедет. В классе остаются свойства для проверок (39-57)
   и RebuildRecord.
2. (по желанию) RecordCardRowBuilder: RebuildRecord + BuildRecordCard +
   UpdateRecordCardGeometry (около 55 строк); поверхность SetBand/SetContentRow/
   bandButtons/contentRow*/LayoutHeight. Помеха: UpdateRecordCardGeometry зовётся
   из PreGameChrome.cs:526.
Помехи: общие чужие поля shownViewCount (PreGameChrome.cs) и secondRowOpen
(Camera.cs:197); duoCardOn/playersCountShown пишет Login-секция; cameraButtons и
BuildCameraPositionRows живут в Camera-секции; RebuildRecord режет и полосу скорости,
и ряд исполнений.

### 4. PreGameChrome.Styles.cs (213 код-строк, файл 312 строк)

Секции:
| Строки | Что | Код-строк | Члены |
|---|---|---|---|
| 35-41 | поля-строители с делегатами | 7 | recordCards, recordsCard |
| 44-62 | свойства для проверок | 15 | CurrentGenre, StyleButtonTitles, SelectedStyleButtonTitle, StylesPrevButton, StylesNextButton, CardTitles, RecordsPage, RecordsPageCount |
| 65-125 | входы окна: записи, стиль, вкладка класса | 45 | SetRecords, SetGenre, SetClass |
| 127-156 | страницы и листание | 20 | CountStylesPages, TurnRecordsPage, TurnStylesPage |
| 159-167 | поиск связки, страницы стилей | 8 | RecordOfType, StylesPage, StylesPageCount |
| 172-192 | экран стилей | 17 | RebuildStyles |
| 199-254 | экран записей и карточка | 43 | RebuildRecords, MakeRecordsCard |
| 259-277 | группировка карточек | 17 | BuildCards |
| 280-309 | поля | 26 | records, genreCode, classAdvanced, classFull, CardsPerPage, StylesPerPage, stylesPage, recordsPage, cardTitles, stylesPrevButton, stylesNextButton, styleButtonTitles, selectedStyleButtonTitle |

Методы:
- SetRecords (65-77): пишет records (281), genreCode (283), classAdvanced (286),
  classFull (289), recordsPage (299); зовёт RebuildRecords, SetBreadcrumbs.
  Внешние: MainWindow.Startup.cs:112.
- SetGenre (81-113): пишет genreCode, classAdvanced, classFull, recordsPage;
  зовёт BuildCards, RebuildRecords, SetBreadcrumbs, Show (Navigation).
  Внешние: MainWindow.Input.cs:759; интерфейс MainWindow.Flow.Record.cs:57,
  регистрация 135.
- SetClass (116-125): пишет classAdvanced, classFull, recordsPage; зовёт
  RebuildRecords. Внешние: MainWindow.Input.cs:762-768;
  MainWindow.Flow.Record.cs:136-138; MainWindow.Startup.cs:427,433.
- CountStylesPages (127-130): StylesGridModel.PageCount, StylesPerPage (294).
  Внешние: Navigation.cs:238, StylesPageCount, TurnStylesPage.
- TurnRecordsPage (133-143): пишет recordsPage; зовёт RebuildRecords. Внешние:
  Navigation.cs:295 (TurnPage).
- TurnStylesPage (146-156): пишет stylesPage; зовёт RebuildStyles. Внешние:
  Navigation.cs:286; MainWindow.Startup.cs:552,557; Regression/CatalogUi.cs:85.
- RecordOfType (159-163): зовёт recordCards.FindOfType (37); читает records,
  genreCode, classAdvanced, classFull. Внешние: MainWindow.Input.cs:771.
- RebuildStyles (172-192): пишет styleButtonTitles (307), selectedStyleButtonTitle
  (309), stylesPrevButton/stylesNextButton (303,305); читает stylesPage,
  StylesPerPage; зовёт StylesGridModel.Items, SetBand, SetPageIndicator
  (PreGameChrome.cs:967); пишет contentPanel. Внешние: Navigation.cs:54 (таблица),
  TurnStylesPage.
- RebuildRecords (199-248): пишет contentPanel, contentRowElements,
  contentRowButtons, contentRowLabel, cardTitles (301); читает genreCode,
  classAdvanced, classFull, recordsPage, CardsPerPage (291), records (281),
  currentRecord (Card.cs:330); зовёт BuildCards, RecordTabsBuilder.Build,
  MakeRecordsCard, DanceTitle (Card.cs:322), PlaceCardsRow (PreGameChrome.cs:935),
  SetBand, SetPageIndicator, entry.ReleaseTrack. Внешние: Navigation.cs:55,88
  (таблица и ShowLastPage), SetRecords, SetGenre, SetClass, TurnRecordsPage.
- MakeRecordsCard (251-254): зовёт recordsCard.Create (41). Внутри: RebuildRecords.
- BuildCards (259-277): зовёт recordCards.Build; читает records. Внешние:
  Navigation.cs:95 (PageCount), SetGenre, RebuildRecords.

Поля вне секции: genreCode (283) - читают Navigation.cs:95,341; classAdvanced/
classFull (286,289) - читает Navigation.cs:95; CardsPerPage (291) - читает
Navigation.cs:96; stylesPage (296) - читают/пишут Navigation.cs:128,238,262;
recordsPage (299) - читают/пишут Navigation.cs:85,133,244,268; records (281),
recordCards (37), recordsCard (41), cardTitles, stylesPrevButton, stylesNextButton,
styleButtonTitles, selectedStyleButtonTitle, StylesPerPage - вне секции не найдено
(локальные переменные-однофамильцы records в MainWindow.Input.cs:747, FrameScan.cs:42 -
имена).

Тесты: Regression/PreGameStylesRecordsRegression.cs (StylesPage, StylesPageCount,
StyleButtonTitles, SelectedStyleButtonTitle), Regression/CatalogBrowseRegression.cs
(CurrentGenre, RecordsPage, RecordsPageCount), Regression/CatalogVoiceTabsRegression.cs
(CardTitles, RecordsPage, RecordsPageCount), Regression/CatalogRunsRegression.cs
(CardTitles, RecordsPage, RecordsPageCount), Regression/CatalogUi.cs (StylesPage,
StylesPageCount, TurnStylesPage).

Предложение выноса (цель: убрать 13+ из 213):
1. RecordsPageView: RebuildRecords + MakeRecordsCard (около 43 код-строк).
   Поверхность: BuildCards как делегат-данные, RecordTabsBuilder/RecordsCardFactory
   (типы), вид-операции SetBand, SetPageIndicator, PlaceCardsRow, contentRow*;
   cardTitles остаётся в классе или уезжает со свойством. Остаток около 170-180.
2. (по желанию) GenreClassSelector: fallback выбора класса из SetGenre (85-102,
   около 15 строк) в чистый тип с делегатом BuildCards.
Помехи: RebuildRecords читает records и currentRecord (чужое поле Card-секции),
освобождение треков (ReleaseTrack) в хвосте RebuildRecords смешано с постройкой.

### 5. PreGameChrome.SceneSetup.cs (279 код-строк, файл 435 строк)

Секции:
| Строки | Что | Код-строк | Члены |
|---|---|---|---|
| 33-50 | свойства для проверок | 15 | SceneSetupDoneButton, SceneSetupRoot, SetupStep, SelectedSetupDiagonalStep, SceneSetupHintText, SceneSetupCounterText, SceneSetupPassLineText, SceneSetupResultText |
| 55-110 | смена шага и видимость панелей | 46 | SetSceneSetupStep, ApplySceneSetupStepVisuals |
| 112-159 | тексты шагов, удержание, точка, прямоугольники | 33 | SetSceneSetupHint, SetSceneSetupCounter, SetSceneSetupPassLine, SetSceneSetupHold, SetSceneSetupPoint, SceneSetupMockRect, SceneSetupTextRect |
| 161-211 | результат, место, строка состояния, сброс диагонали | 35 | SetSceneSetupResult, SetSceneSetupPlaceHint, SceneSetupPlaceTitleText, SceneSetupPlaceRemainingText, SceneSetupPointLineText, SetSceneSetupStatus, ResetSetupDiagonal |
| 221-319 | перестройка экрана и диагональ шага Diagonal | 72 | RebuildSceneSetup, ApplySetupDiagonalHighlight, SelectSetupDiagonalStep |
| 327-368 | метрики, кружки точек, кольцо | 31 | UpdateSceneSetupMetrics, ApplySceneSetupDots, ApplySceneSetupPoint, ApplySceneSetupRing |
| 371-433 | поля | 45 | sceneSetupDoneButton, sceneSetupPair, sceneSetupPointIndex, sceneSetupPointU, sceneSetupPointV, sceneSetupHint, sceneSetupCounter, sceneSetupPassLine, sceneSetupResult, sceneSetupPointLine, sceneSetupPointLineText, sceneSetupTopStrip, sceneSetupRingProgress, sceneSetupAreaWidth, sceneSetupAreaHeight, sceneSetupStep, selectedSetupDiagonal, setupDiagonalSteps, sceneSetupHintText, sceneSetupCounterText, sceneSetupPassLineText, sceneSetupResultText, sceneSetupPlaceTitleText, sceneSetupPlaceRemainingText |

Методы:
- SetSceneSetupStep (55-102): пишет sceneSetupStep (417); читает/пишет
  sceneSetupPointsLayer (PreGameChrome.cs:144), sceneSetupTopStrip (405),
  sceneSetupTexts (PreGameChrome.cs:141), sceneSetupPassLine, sceneSetupPointLine;
  зовёт MoveTo (Navigation.cs:35), SetStatusLine, ApplySceneSetupDots/Point/Ring,
  ApplySceneSetupStepVisuals, UpdateHeaderTargetTags (Header.cs:72),
  RebuildSceneSetup, CurrentScreen. Внешние: Features/SceneSetupPlaceStep.cs:47;
  Features/SceneSetupStartSteps.cs:65,94,125,166; Features/SceneSetupFeature.cs:238;
  Regression/PreGameSceneSetupAnswersRegression.cs:206.
- ApplySceneSetupStepVisuals (106-110): зовёт SceneSetupStepPanels.Apply; читает
  sceneSetupPair, sceneSetupPlacePanel (PreGameChrome.cs:167),
  sceneSetupLowInstructions (PreGameChrome.cs:181), sceneSetupFrame
  (PreGameChrome.cs:137), sceneSetupStep.
- SetSceneSetupHint/Counter/PassLine (112-129): пишет sceneSetupHintText,
  sceneSetupCounterText, sceneSetupPassLineText и TextBlock'ы; SetSceneSetupCounter
  зовёт SceneSetupCounterFormat. Внешние: Features/SceneSetupStartSteps.cs:66-68,95-97,167-169;
  Features/SceneSetupPointsStep.cs:41,42; Features/SceneSetupPlaceStep.cs:48.
- SetSceneSetupHold (132-136): пишет sceneSetupRingProgress (411); зовёт
  ApplySceneSetupRing, SceneSetupPointSelection.ClampProgress. Внешние:
  Features/SceneSetupPlaceStep.cs:49; SceneSetupPointsStep.cs:86,93;
  SceneSetupStartSteps.cs:69,128,170.
- SetSceneSetupPoint (139-147): пишет sceneSetupPointIndex/U/V (378-382); зовёт
  SceneSetupPointSelection.Select, ApplySceneSetupDots, ApplySceneSetupPoint;
  читает SceneSetupTargetFractions (PreGameChrome.cs:159). Внешние:
  Features/SceneSetupPointsStep.cs:40.
- SceneSetupMockRect/SceneSetupTextRect (150-159): зовёт SceneSetupRects.Of;
  читает sceneSetupView (PreGameChrome.cs:133), sceneSetupTexts, root. Внешних
  читателей не найдено.
- SetSceneSetupResult (161-166): пишет sceneSetupResultText, sceneSetupResult.
  Внешние: Features/SceneSetupPlaceStep.cs:50; SceneSetupPointsStep.cs:117;
  SceneSetupStartSteps.cs:70,127,171; Features/SceneSetupTickRouter.cs:53.
- SetSceneSetupPlaceHint (171-177): пишет sceneSetupPlaceTitleText,
  sceneSetupPlaceRemainingText, sceneSetupPlaceTitle/sceneSetupPlaceRemaining
  (PreGameChrome.cs:171,176). Внешние: Features/SceneSetupPlaceStep.cs:93.
- SetSceneSetupStatus (188-201): зовёт SceneSetupStatusRoute.ToPointLine,
  SetStatusLine; пишет sceneSetupPointLineText, sceneSetupPointLine. Внешние:
  Features/SceneSetupPlaceStep.cs:51; SceneSetupPointsStep.cs:43,87;
  SceneSetupStartSteps.cs:72,98,172.
- ResetSetupDiagonal (204-211): пишет selectedSetupDiagonal (420); зовёт
  RebuildSceneSetup. Внешние: Features/SceneSetupStartSteps.cs:50.
- RebuildSceneSetup (221-299): читает sceneSetupStep, sceneData (SceneParams.cs:380),
  StepOfDiagonal (SceneParams.cs:277), DiagonalSteps (PreGameChrome.cs:116);
  пишет sceneSetupDoneButton (372), selectedSetupDiagonal, HeadAnswer
  (PreGameChrome.cs:499); зовёт ApplySceneSetupStepVisuals, SetBand, bandButtons
  (Profiles.cs:746), TargetButtons, SceneSetupDiagonalBand, FindBandButton.
  Внешние: Navigation.cs:69 (таблица), SetSceneSetupStep, ResetSetupDiagonal;
  Regression/PreGameSceneSetupAnswersRegression.cs:203 (комментарий).
- ApplySetupDiagonalHighlight (303-310): читает bandButtons, setupDiagonalSteps (424).
- SelectSetupDiagonalStep (315-319): пишет selectedSetupDiagonal. Внешние:
  MainWindow.Flow.Scene.cs:270.
- UpdateSceneSetupMetrics (327-344): читает/пишет sceneSetupAreaWidth/Height
  (414-415), root; зовёт SceneSetupMetrics.Apply, ApplySceneSetupDots/Point/Ring.
  Внешние: PreGameChrome.cs:1042 (UpdateGridMetrics).
- ApplySceneSetupDots/Point/Ring (347-368): зовёт SceneSetupPointMarkers.Apply*;
  читает sceneSetupDots (PreGameChrome.cs:147), sceneSetupRingTrack
  (PreGameChrome.cs:151), sceneSetupRing (PreGameChrome.cs:154),
  SceneSetupTargetFractions, sceneSetupPointsLayer. Внутри: SetSceneSetupStep,
  SetSceneSetupPoint, SetSceneSetupHold, UpdateSceneSetupMetrics.

Поля вне секции: sceneSetupDoneButton (372) - пишет Navigation.cs:170;
sceneSetupPair (376) - пишет PreGameChrome.cs:578 (присваивает из
SceneSetupView.Pair); sceneSetupHint/sceneSetupCounter/sceneSetupResult/
sceneSetupPlaceTitle/sceneSetupPlaceRemaining/sceneSetupTopStrip - читают
PreGameChrome.cs:576-577 (конструктор SceneSetupView) и Navigation.cs:44 (topStrip);
sceneSetupStep (417) - читают Navigation.cs:156, PreGameChrome.Header.cs:74,
PreGameChrome.cs:1101 (StatusTexts.Resolve); остальные поля (sceneSetupPointIndex,
sceneSetupPointU/V, sceneSetupPointLine/Text, sceneSetupRingProgress,
sceneSetupAreaWidth/Height, selectedSetupDiagonal, setupDiagonalSteps,
sceneSetupHintText, sceneSetupCounterText, sceneSetupPassLineText,
sceneSetupResultText, sceneSetupPlaceTitleText, sceneSetupPlaceRemainingText) -
вне секции не найдено.

Тесты: Regression/PreGameSceneDemos.cs (SetupStep),
Regression/PreGameSceneSetupAnswersRegression.cs (SetupStep, SceneSetupHintText,
SceneSetupDoneButton, SetSceneSetupStep), Regression/CaptureRunRegression.cs:78
(SceneSetupResultText).

Предложение выноса (цель: убрать 79+ из 279):
1. SceneSetupMarks: кружки точек, подсвеченная точка, кольцо, метрики площади.
   Личное: sceneSetupPointIndex, sceneSetupPointU/V, sceneSetupRingProgress,
   sceneSetupAreaWidth/Height + ApplySceneSetupDots/Point/Ring, SetSceneSetupHold,
   SetSceneSetupPoint. Поверхность: элементы sceneSetupDots/RingTrack/Ring/
   PointsLayer (данные-вид, сейчас берутся из SceneSetupView), SceneSetupTargetFractions,
   SceneSetupPointMarkers (типы). Около 55-65 код-строк уедет.
2. SceneSetupStepTexts: подсказка, счётчик, строка прохода, результат, строка точки,
   панель места. Личное: текстовые поля и TextBlock'ы + SetSceneSetupHint/Counter/
   PassLine/Result/PlaceHint/Status. Поверхность: SetStatusLine как делегат,
   SceneSetupStatusRoute/SceneSetupCounterFormat (типы). Около 45-50 код-строк уедет.
3. (по желанию) SceneSetupDiagonalStepChoice: RebuildSceneSetup +
   SelectSetupDiagonalStep + ApplySetupDiagonalHighlight + selectedSetupDiagonal +
   setupDiagonalSteps (около 75). Поверхность: SetBand/bandButtons/FindBandButton
   как делегаты, sceneData, DiagonalSteps, StepOfDiagonal (SceneParams).
Вместе 1+2 убирают около 100-115, остаток около 165-180. Переходники с прежними
именами и сигнатурами остаются в классе.
Помехи: SetSceneSetupStep режет всё сразу (перенос текстов MoveTo, видимость
слоёв, сброс строки состояния, перестройка) - общий узел между 1 и 2;
sceneSetupStep читают Navigation, Header, PreGameChrome.cs:1101 - поле остаётся
в классе; sceneSetupPair присваивается окном из SceneSetupView.Pair
(PreGameChrome.cs:578); RebuildSceneSetup пользуется contentPanel, SetBand,
bandButtons, HeadAnswer.

Образцы выноса в этом же классе (подтверждено): адаптеры ProfilesList, HistoryList,
NextUpList, MeasuresTable в конце PreGameChrome.Profiles.cs; подвиды HeaderView.cs,
SceneSetupView.cs, TutorialView.cs; поля вида PreGameChrome.cs:129-181 раскрываются
в SceneSetupView (sceneSetupView, sceneSetupFrame, sceneSetupTexts,
sceneSetupPointsLayer, sceneSetupDots, sceneSetupRingTrack, sceneSetupRing,
sceneSetupPlacePanel, sceneSetupLowInstructions) - новый тип может получать
элементы так же.

## Неверно или неточно

- Счётчики строк брифа подтверждены точно: 259/247/241/213/279 (locfile.cjs).
- Grep из брифа по tests: тесты вью лежат в tests/DanceLab.View.Tests (и другие
  DanceLab.*.Tests), регрессионные проверки окна лежат в tools/player_trial/Regression,
  а не в отдельной папке tests.
- В Navigation.cs свойства LayoutHeight нет (оно объявлено в Card.cs:372);
  Navigation им не пользуется.
- В Card.cs SetViewsState пишет не только свои поля: shownViewCount объявлен в
  PreGameChrome.cs (около 338), secondRowOpen - в Camera.cs:197; это чужие поля
  для секции Card.
- PointM в SceneParams.cs внешних зовущих не имеет и в самом файле не зовётся;
  похоже на мёртвый переходник (точечный grep по имени PointM не делал).

## Пропущено

- Объявление ProfileById не уточнено (PreGameChrome.Profiles.cs, строка не снята).
- Объявления SceneParamsEmptyHint, ApplyTableFonts, ContentFieldTop и события
  SceneSetupRequested не уточнены (все в PreGameChrome*.cs, строки не сняты).
- Полный список читателей LayoutHeight (Card.cs:372) вне Card не собран; найден
  SceneParams.cs:66.
- HeaderText: внешних читателей в G1 не найдено; глубже не проверял.
- Рефлексия GetField: 0 вхождений; другие формы рефлексии (GetProperty и прочее)
  не искал.
- Внешние пользователи PointM, SceneSetupMockRect, SceneSetupTextRect искались
  только в общих списках G3/G9 (не найдены); отдельного точечного поиска не делал.
