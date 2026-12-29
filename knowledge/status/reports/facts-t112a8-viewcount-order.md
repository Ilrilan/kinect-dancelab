# Facts: порядок построения окна и SetViewCount

Статус: готов (2026-12-29). Пути от корня копии C:/work/dancelab-wt/t112a8b
(коммит 13995e4c поверх fe204df1). Код не запускался, только чтение.

## 1. SetViewCount во ViewsFeature

- Features/ViewsFeature.cs:129: пересылка одной строкой в secondView.SetViewCount, своего тела нет.
- Тело: Features/SecondViewController.cs:262-287.
  - 264: нормализация next = count == 2 ? 2 : 1.
  - 265-269: раннего выхода при том же значении нет: зовётся ApplyVideoLayout() и return (267).
  - 271: viewCount = next.
  - 272-279 (переход в 1): media2Ok = false, currentVideoFile2 = null, media2.Stop(), media2.Close(), media2.Source = null.
  - 280-284 (переход в 2): ApplySecondViewSource() (282).
  - 286: ApplyVideoLayout().
- Вызовы на хосте (шимы SecondViewController.cs:43-68): ApplyVideoLayout через mediaFactory (45, зовётся на 267 и 286), ApplySecondViewSource (282), члены host: media2, media2Ok, currentVideoFile2, secondViewCorrections, videoOk, currentVideoFile; RestartDiag (43, вызов на 132), FindVideo через mediaFactory (44, вызов на 223); ShowSecondScene трогает secondGhost, secondUserLeft, secondUserRight (171-179).

## 2. ApplyVideoLayout и поле mediaFeature

- Тело: Features/MediaFeature.cs:74-99. Ничего не создаёт. Меняет Grid.SetColumn / SetColumnSpan и Visibility у host.VideoPanel и host.GhostPanel (76-93), затем host.SecondViewPanel.Visibility по host.ViewCount == 2 (98).
- Присваивание mediaFeature: единственное место MainWindow.Media.cs:28: private MediaFeature mediaFeature => _mediaFeature ??= new MediaFeature(this, game, media, debugPanel.SoundValue, и дальше лямбды attempt, recordCard, history, login). Поле _mediaFeature объявлено MainWindow.Media.cs:23 без инициализатора; свойство ленивое, MediaFeature строится при первом вызове пересылки. Прочие вхождения mediaFeature в tools/player: чтения в лямбдах MainWindow.Play.cs:82, MainWindow.Card.cs:29, MainWindow.Views.cs:43 и пересылки MainWindow.Media.cs:32-40.
- Вызовы ApplyVideoLayout в tools/player: MainWindow.Media.cs:32 (пересылка окна); MainWindow.Duo.cs:80 (лямбда applyVideoLayout в конструктор DuoLayoutView, аргументы на 77); Features/RecordCardLoader.cs:200 (Media.ApplyVideoLayout() в StartMedia, метод с 195); Features/SecondViewController.cs:267 и 286 (внутри SetViewCount); шимы и определения: SecondViewController.cs:45, MediaFeature.cs:54 и 74.
- Вызовы в tests: реальные MediaFeatureTests.VideoLayout.cs:76 и 92; стабы AttemptActionsStubs.cs:27, ViewsFeatureTests.Helpers.cs:182, RecordCardLoaderTests.Fakes.cs:23, RecordCardFeatureTests.Stubs.cs:99, RecordCardSpeedTests.Fakes.cs:85, DuoLayoutViewTests.cs:47; проверки вызова CardViewControllerTests.cs:77, RecordCardLoaderTests.cs:79, SecondViewControllerTests.cs:25 и 54, ViewsFeatureTests.ViewsCount.cs:24, DuoLayoutViewTests.cs:90 и 119.

## 3. Порядок в конструкторе окна (MainWindow.cs:267-346)

- 269: opts; 270: secondSceneCanvases; 271 и 273: WindowJournal; 277: ApplyTuning; 278-281: Make*-объекты; 284: WindowSettingsLoader.ApplyAppearance(this); 290: ApplyWindowChrome; 291: debugPanel = WindowChromeSetup.MakeDebugPanel(this); 292: SubscribeDebugPanel; 293-294: cameraRing и подписка; 298-299: carrierEvents и подписка; 305-311: BuildVideo, final, sensorPanel, duoScreen, BuildMainArea, hudShell, FinishBuild; 317-335: WindowCommandInput (machine, actions, guards, coordinator, attemptFlow, preGameFlow и др.); 339: SubscribeScreens; 340: ApplyStartValues; 341-345: подписки PreviewKeyDown, timer.Tick, Closing, Loaded.
- debugPanel: объявление MainWindow.cs:47 (internal readonly DebugPanelView debugPanel = null!), присваивание только MainWindow.cs:291, то есть после ApplyAppearance (284).
- MediaFeature в конструкторе окна не строится: только лениво (MainWindow.Media.cs:23, 28).
- Что ещё из ApplyAppearance читает члены, готовые позже строки 284: window.viewsFeature (WindowSettingsLoader.cs:51-55). viewsFeature: ленивое свойство (MainWindow.Views.cs:38, 42), строится при первом обращении прямо из ApplyAppearance; его фабрика тянет () => mediaFeature (MainWindow.Views.cs:43). Цепь: ApplyAppearance (WindowSettingsLoader.cs:52) -> viewsFeature (MainWindow.Views.cs:42) -> ViewsFeature.SetViewCount (ViewsFeature.cs:129) -> SecondViewController.SetViewCount (SecondViewController.cs:262) -> шим ApplyVideoLayout (SecondViewController.cs:45) на 267 или 286 -> mediaFactory() -> mediaFeature (MainWindow.Media.cs:28) -> new MediaFeature(..., debugPanel.SoundValue, ...) при debugPanel == null. Итог: NullReferenceException на вычислении аргумента MainWindow.Media.cs:28.
- Поля, передаваемые в конструкторы фич, к строке 284 готовы (инициализаторы полей): media (MainWindow.cs:73), media2 (MainWindow.cs:109), game (MainWindow.Input.cs:211), preGame (MainWindow.Startup.cs:217), secondViewPanel (MainWindow.Duo.cs:138). Единственный null в цепи: debugPanel.
- settingsState: точную строку присваивания не подтвердил; ApplyTuning (277) уже пишет в него, значит готов до 284.
- Не проверял: тела конструкторов AngleRing и CardViewController (строятся в конструкторе ViewsFeature, ViewsFeature.cs:87-89).

## 4. Конструктор MediaFeature и debugPanel.SoundValue

- Features/MediaFeature.cs:36-46: принимает host, game, media, soundValue, attempt, card, history, login; только раскладывает ссылки: preview = new PreviewFlow(host, game, media, attempt, login, history) (43), speed = new SpeedSoundController(host, media, soundValue, attempt) (44), files = new MediaFiles(host) (45). Других чтений членов окна в конструкторе нет.
- debugPanel.SoundValue читается в одном месте кода: MainWindow.Media.cs:28 (аргумент конструктора).
- soundValue хранится полем SpeedSoundController (SpeedSoundController.cs:26, присваивание в конструкторе 37). В ApplySpeedSound (SpeedSoundController.cs:48-95) ссылка из окна не перечитывается. На каждом тике из окна debugPanel.SoundValue не берётся: используется сохранённая ссылка TextBlock. Чтения soundValue.Text в методах после строки 95 файла SpeedSoundController.cs: не читал, не подтвердил.

## 5. Все писатели числа ракурсов

- Старт окна: Startup/WindowSettingsLoader.cs:52 (appearance.ViewCount) и 55 (перекрытие --views) в ApplyAppearance (45), вызов из MainWindow.cs:284.
- Команда пользователя: Features/CardViewController.cs:114-119 SetViewsCount: SetViewCount(count) на 116, SaveAppearance на 117. Путь: MainWindow.Views.cs:49 -> ViewsFeature.cs:138 -> cardView.SetViewsCount. Кнопки «Один ракурс»/«Два ракурса» экрана «Ракурсы эталона» и голос (комментарий CardViewController.cs:109-113).
- Регрессия: Regression/MediaRegression.cs:176 SetViewCount(1). Файл: partial class MainWindow (MediaRegression.cs:34), вызов на самом окне, шаг «один ракурс» (комментарий 172-173, условие viewsFeature.ViewCount == 2 на 174).
- Снимки: Shots/GameScreenShots.cs:145 window.SetViewCount(2) в TwoViewsForShot (143); Startup/StartupRecordShots.cs:97 window.SetViewCount(2) для сценария two-views-duo до загрузки записи (комментарий 92-94).
- Пересылки: MainWindow.Views.cs:48 (окно), ViewsFeature.cs:129 (фича), CardViewController.cs:41 (карточка).
- Тесты: ViewsFeatureTests.ViewsCount.cs:18 (feature.SetViewCount(1)), SecondViewControllerTests.cs:23 (controller.SetViewCount(1)), SecondSceneSoloTests.cs:32 и 58 (window.viewsFeature.SetViewCount(2)), WindowSettingsLoaderTests.cs:41, 64, 86 (число пишет ApplyAppearance при создании окна).
- Свойство SecondViewController.ViewCount (SecondViewController.cs:38, с установщиком): в tools/player писателей свойства нет; значение пишется только приватному полю viewCount внутри SetViewCount (271). Установщик используют только тесты: SecondViewControllerTests.cs:37, 65, 82, 109, 138, 163, 208; SecondViewControllerLayersTests.cs:22, 40, 44. Свойство ViewsFeature.ViewCount установщика не имеет (ViewsFeature.cs:115, комментарий T112a8-b В8: запись только через SetViewCount).

## 6. Как тесты создают окно

- Прямо полный конструктор new MainWindow(new Options()): FlowCameraStepsTests.cs:29, FlowLoginSoloStepsTests.cs:31, FlowProfilesStepsTests.cs:32, FlowRecordStartStepsTests.cs:27, FlowProfileEditorStepsTests.cs:29, FlowProfileCardStepsTests.cs:29, FlowSceneCheckStepsTests.cs:28, FlowSettingsStepsTests.cs:26, FlowTutorialEventsTests.cs:53, FlowSceneSetupStepsTests.cs:32, FlowTutorialStepsTests.cs:37, FlowSceneSetupClockTests.cs:55, FlowSceneSetupSolverTests.cs:53, InputWindowHostTests.cs:20, LoginLayoutTests.cs:186 и 210, MainWindowStartValuesTests.cs:20, 34, 46, 58, MainWindowPlayWiringTests.cs:71, MainWindowModeViewTests.cs:23, 43, 64, 76, 88, 102, 114, 128, 145.
- Общие помощники CreateWindowInGame: FlowCameraStepsTests.cs:27-38, InputWindowHostTests.cs:18, NoButtonTests.NoButtonWindowTests.cs:20. Внутри тот же полный конструктор (FlowCameraStepsTests.cs:29) плюс рефлексия SetUiMode и ShowPreGame (30-33).
- Новый тест задачи: WindowSettingsLoaderTests.cs:41, 64, 86: полный конструктор new MainWindow(new Options { Regress = "views", Views = ... }), без Show, через StaRunner (36, 59, 81; шапка 1-8).
- Иным путём (стаб-хост без окна) идут тесты уровня фич: SecondViewControllerTests.cs (controller.SetViewCount на 23, ViewCount на 37 и далее), SecondViewControllerLayersTests.cs:22, 40, 44, ViewsFeatureTests.ViewsCount.cs:18, MediaFeatureTests.VideoLayout.cs:76 и 92.

## 7. ShowSecondScene и ApplySecondViewSource

- ShowSecondScene: приватный, SecondViewController.cs:169-180. Ставит угол и видимость secondGhost; оба слоя игроков кладёт в Collapsed (177-179); их видимость решает только правило окна.
- Зовётся только из ApplySecondViewSource: строка 200 (Collapsed при viewCount != 2) и 206 (Visible с YawRad(secondViewCamera) при 2).
- ApplySecondViewSource: SecondViewController.cs:192-254. Из SetViewCount зовётся напрямую (282). Остальные вызовы в tools/player: CardViewController.cs:134 (PickSecondView) и RecordCardLoader.cs:199 (StartMedia, через RecordCardHostBridge.cs:78); шимы ViewsFeature.cs:128 и CardViewController.cs:42.
- Правило окна ShowSecondSceneLayers: MainWindow.Startup.cs:162-168: видимость secondUserLeft/secondUserRight по SecondViewLayout.UserLayersVisible(DuoAttemptOn()).
- SetViewCount ShowSecondSceneLayers не зовёт ни напрямую, ни через хост: из него выходят только ApplySecondViewSource (282) и ApplyVideoLayout (267, 286). Вызовы правила: MainWindow.Startup.cs:144 (UpdateSecondSceneView, тик второй сцены) и Features/CarrierEvents.cs:157 (Media2Failed, метод с 149) через ICarrierEventsHost: Features/CarrierWindowHost.cs:32 -> window.ShowSecondSceneLayers; член интерфейса Features/ICarrierEventsHost.cs:18.

## Изменение задачи (git diff fe204df1 13995e4c, только stat)

- knowledge/status/reports/T112a8-b.md (+30), tests/DanceLab.View.Tests/ViewsFeatureTests.ViewsCount.cs (2 строки), tests/DanceLab.View.Tests/WindowSettingsLoaderTests.cs (+98), tools/player/Features/ViewsFeature.cs (2 строки), tools/player/Startup/WindowSettingsLoader.cs (6 строк).
