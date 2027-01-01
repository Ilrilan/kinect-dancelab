# explore-c6g: полный остаток типов окна в хост-интерфейсах фич (tools/player, main)
## 1. Область и команда
- Области: корень tools/player/*.cs, Features, Attempt, SceneSetup; имена I*Host/I*View/I*Owner/I*DriverHost.
  Команда перечня: `grep -rlE '\binterface\s+I\w*(Host|View|Owner|DriverHost)\b'` → 63 файла, 82 объявления.
- Детектор (50 типов окна из брифа, граница слова) по этим файлам, фильтр до членов интерфейсов.
  Интерфейсных файлов с `using System.Windows`: 21; из них с остатком членов — 8 (перечислены в п.2).
## 2. Остаток: 22 члена в 8 интерфейсах (включая Grid Shell из списка доработок; без него 21)
### ISensorSessionHost — Features/ISensorSessionHost.cs:16
- ComboBox ModeBox :19. Impl: MainWindow.Capture.cs:263 (=> debugPanel.ModeBox; DebugPanelView.cs:165).
  Читатель: Features/SensorSessionController.cs:44 — чтение ModeBox.SelectedIndex == 1.
  Тесты: SensorSessionControllerTests.cs стаб :57 (члены :62,71,79); :226-233 ItemsSource+SelectedIndex=1,
  OnModeChanged, assert ViewsShownCalls/SceneViewShownCalls.
- ComboBox TrackerBox :20. Impl: MainWindow.Capture.cs:264 (debugPanel.TrackerBox; DebugPanelView.cs:163).
  Читатели: SensorSessionController.cs:142,207,214,246 — записи TrackerBox.IsEnabled.
  Тесты: стаб :63,72,80; ассертов на TrackerBox стаба нет (DebugPanelViewTests.cs:45-46,98 и
  SensorViewSessionManagerTests.cs:15 — конкретный view, не интерфейс).
- Button SensorButton :21 — не в остатке (T112s-c6f); строка подтверждена, impl MainWindow.Capture.cs:265.
### IGestureScanHost — GestureTargetScanner.cs:20; impl InputWindowHost.cs:21, явные члены :47-56 (ведут к window.game.*, поле game — GameChrome, MainWindow.Input.cs:212)
- Panel FinalBandRoot :25 / PauseViewsRoot :29 / PauseCameraRoot :33 / PauseMenuRoot :35 → impl :48,50,52,53.
  Читатель: GestureTargetScanner.cs:69-75 — CollectGestureTargets(соответствующий корень).
- Button NoButton :37 → impl :54. Читатель: GestureTargetScanner.cs:77 (Visibility == Visible), :81-82 (первая цель).
- Grid Shell :41 → impl :56. Читатель: GestureTargetScanner.cs:82 — TransformToAncestor(host.Shell) (координаты цели).
  Тесты: GestureTargetScannerTests.cs стаб HostStub :21 (члены :28,44,46,48,49,50; Shell в тестах :84,106,140):
  :76-90 видимый NoButton при итогах — Assert.Equal(NoButton, single.Element); :98-112 то же на паузе-ракурсе;
  :119 вне Shell — не цель, без throw; :134-140 скрытый NoButton и ничего не открыто — целей нет.
  Регресс читает конкретный window.game, интерфейс не трогает: UiStopPosePauseRegression.cs:126,153;
  UiPauseContinueRegression.cs:41,64-65,150; UiGameScreensRegression.cs:87-170,211; DuoPlayFinalRegression.cs:101-102;
  UiRegression.cs:177-178; DuoNoVideoRegression.cs:225-228; E2eGamePause.cs:26 — FindButtonByText(панель, текст) и Visibility.
### IProfileContentHost — ProfileContentBuilder.cs:20; impl PreGameChrome.Profiles.cs:48, явные члены :306-318
- Panel ContentPanel :23 → impl :307. Читатели: ProfileContentBuilder.cs:71 (Children.Clear), :106 (Children.Remove), :125,219 (Children.Add).
- List<FrameworkElement?> ContentRowElements :25 → impl :308; List<Button> ContentRowButtons :27 → impl :309;
  TextBlock? ContentRowLabel {set;} :29 → impl :310. Читатели/писатель: ProfileContentBuilder.cs:72,73 (Clear), :74 (= null).
- TextBox? EditorNameField :43 → impl :317. Читатели: ProfileContentBuilder.cs:169 (null-check), :187-195
  (VisualTreeHelper.GetParent + удаление из Panel/Border/ContentControl), :199-200 (MinWidth, HorizontalAlignment), :211 (Child = в новое поле).
- Brush ColorBrush(string) :45 → impl :318. Читатель: ProfileContentBuilder.cs:112 (GameStyle.MakeText с host.ColorBrush).
  Тесты: ProfileContentBuilderTests.cs стаб StubHost :24 (члены :28-37); asserts :64 Empty(ContentPanel.Children),
  :81-82 Single+IsType<Border>, :100 Single, :153/:156 EditorNameField=null → Empty.
### IPreGameCardHost — RecordCardState.cs:20; impl PreGameChrome.Card.cs:35, явные члены :252-254
- Dictionary<int,Button> CameraButtons :29 → impl :252. Читатель: RecordCardState.cs:224-227 — foreach pair,
  TargetButtons.MarkTargetSelected(pair.Value, pair.Key == number) (подсветка кнопки ракурса по номеру).
- List<(Button,double)> RecordSpeedButtons :31 → impl :253. Читатель: RecordCardState.cs:154 —
  RecordSpeedBand.Highlight(host.RecordSpeedButtons, shownSpeed).
- TextBlock StatusHint :33 → impl :254. Читатели: RecordCardState.cs:250 (запись .Text), :279 (Inlines.Clear()).
  Тесты: RecordCardStateTests.cs стаб :18 (члены :24-26); :85 добавление (button,1.5)+подсветка;
  :139 Assert.Equal("1 из 2 · Рука: ...", StatusHint.Text). DefaultsDeliveryTests.cs стаб :58 (члены :64-66); asserts :116,:118,:132.
### ITutorialView — Features/ITutorialView.cs:13; impl PreGameChrome.Tutorial.cs:32, член :50 (=> tutorialPracticeButton)
- Button? TutorialPracticeButton :33. Читатель: TutorialFeature.cs:217-220 — передаёт кнопку в TutorialActivationRule.Counts;
  TutorialActivationRule.cs:35 ReferenceEquals(element, practiceButton) (сравнение источника нажатия).
  Тесты: TutorialFeatureTests.Helpers.cs стаб TutorialViewStub :21 (PracticeButton :41); TutorialFeatureTests.Practice.cs
  :50,86 задают кнопку; asserts :97-101 (Single(activations), LastConfirmSource "hold", TutorialStepDone).
  Обходчики читают конкретный chrome: GestureTargetsTree.cs:164,168; LayoutFitsScreen.cs:157.
### ISettingsHost — Features/SettingsFeature.cs:58; impl MainWindow.Settings.cs:17 (RingIdle :62, Text :64 => WindowBrushes.*)
- Brush RingIdle :77 / Brush Text :78. Читатели: SettingsFeature.cs:125,126 (private RingIdle/Text => host.*) →
  :203 SettingsStyles.CreateDarkButtonStyle(RingIdle, Text).
  Тесты: SettingsFeatureTests.Helpers.cs стаб StubSettingsHost :36 (RingIdle :88 => RingIdleValue :53; Text :90);
  SettingsFeatureTests.Styles.cs :27-37 — asserts :34 TargetType Button, :35 Assert.Same(ringIdle, Background),
  :36 Assert.Same(text, Foreground). Прочие читатели RingIdle берут WindowBrushes напрямую:
  GameChrome.Views.cs:57,76; Startup/WindowViewParts.cs:73.
### IAttemptCommandsHost — Features/AttemptFlowCommands.cs:18; impl AttemptOpsHost.cs:50, член :221 (=> countdownTimer)
- DispatcherTimer CountdownTimer :34. Читатели: AttemptFlowCommands.cs:73,86,97 — host.CountdownTimer.Stop().
  Тесты: AttemptFlowCommandsTests.cs стаб StubFlowCommandsHost :18 (:34 => CountdownTimerValue :25);
  :98-103,:114-119,:131-144 — после вызова фичи Assert.False(IsEnabled).
### INextUpAdvisorHost — Features/INextUpAdvisorHost.cs:10; impl MainWindow.Advisor.cs:18, член :61 (=> Dispatcher)
- System.Windows.Threading.Dispatcher Dispatcher :21. Читатели: NextUpAdvisor.cs:102 (CheckAccess()),
  :108 (InvokeAsync(() => host.SayDebug(line))).
  Тесты: HistoryFeatureTests.Helpers.cs стаб StubHistoryHost :64 (Dispatcher :104 => DispatcherValue :80; SayDebug :88);
  HistoryFeatureTests.Advisor.cs:117-121 — Assert.Contains("SayDebug advisor: проверка", host.Calls).
## 3. Подтверждение известных строк из брифа
- ComboBox ModeBox/TrackerBox — Features/ISensorSessionHost.cs:19-20: подтверждено.
- Grid Shell IGestureScanHost — GestureTargetScanner.cs:41, impl InputWindowHost.cs:56: подтверждено; читатель найден
  (GestureTargetScanner.cs:82, TransformToAncestor) — в брифе числился «без описания читателей».
- Снятое/снимающееся в main: Button SensorButton ISensorSessionHost.cs:21; Grid VideoPanel Features/MediaHost.cs:56;
  Grid Shell SceneSetup/ISceneSetupHost.cs:28 и SceneSetup/ISceneSetupDriverHost.cs:16 — строки на месте, не в остатке.
## 4. Ложные срабатывания детектора (отброшены с доказательством)
- Features/ICarrierView.cs:31 `TimeSpan Duration { get; }` — совпадение по имени члена; тип TimeSpan, не System.Windows.Duration.
- Features/SessionRecorder.cs:44,47 — System.IO.Path (Path.Combine, recorder.Path), не Shape.Path.
- Features/AttemptHudOps.cs:107 — тело реализации (media.Duration в комментарии), не член интерфейса.
- Комментарии/док-текст: IAngleRingView.cs:17,27; ICarrierEventsHost.cs:16; ICarrierView.cs:2,17,38; IGhostCanvasView.cs:4,13,51;
  IPlayAreaView.cs:8-9; ISecondSceneView.cs:19-68; IViewsHost.cs:4; UiModeSwitcher.cs:66; TrackClock.cs:130; SettingsFeature.cs:201-220.
- Тела классов, не интерфейсы: AttemptOpsHost.cs:64,84; GestureTargetScanner.cs:95-110; ProfileContentBuilder.cs:58-216.
## 5. Предложения по образцу c6e/c6f (элемент остаётся у окна; готовой поверхности рядом нет, если не указано)
- ModeBox → `bool SceneModeSelected()`; TrackerBox → `void SetTrackerBoxEnabled(bool)` (чтение SelectedIndex / запись IsEnabled).
- Панели IGestureScanHost: единственный читатель собирает цели жестов → `List<GestureTarget> GestureTargets()` у окна:
  окно знает открытый корень и включает видимый NoButton с координатами через Shell; регресс не трогается (читает конкретный game.*).
- IProfileContentHost: `void ClearContent()` (:71-74 одним вызовом); `void AddContent(FrameworkElement)` (:125,:219);
  `void RemoveContent(FrameworkElement)` (:106); ColorBrush(string) остаётся; EditorNameField →
  `void PlaceNameEditor(double minWidth)` (переезд из строки состояния и MinWidth делает окно, :187-211).
- IPreGameCardHost: `void MarkCameraButtonSelected(int number)`; `void HighlightSpeedButtons(double shownSpeed)`;
  `void SetStatusHint(string)` (+ очистка :279).
- ITutorialView → `bool IsPracticeButton(FrameworkElement source)` (ReferenceEquals остаётся у окна).
- ISettingsHost → готовый стиль `Style DarkButtonStyle()` (сборка уже в SettingsStyles.CreateDarkButtonStyle).
- IAttemptCommandsHost → `void StopCountdownTimer()` (зовут только Stop()); INextUpAdvisorHost → `void PostToUi(Action)`
  (CheckAccess+InvokeAsync у окна; SayDebug уже идёт через host).
## 6. Сводка
| Член | Интерфейс | Читатель (продукт) | Обращений |
|---|---|---|---|
| FinalBandRoot/PauseViewsRoot/PauseCameraRoot/PauseMenuRoot | IGestureScanHost | GestureTargetScanner.cs:69-75 (CollectGestureTargets) | по 1 |
| NoButton | IGestureScanHost | GestureTargetScanner.cs:77,81,82 | 4 |
| Shell | IGestureScanHost | GestureTargetScanner.cs:82 | 1 |
| ModeBox | ISensorSessionHost | SensorSessionController.cs:44 | 1 |
| TrackerBox | ISensorSessionHost | SensorSessionController.cs:142,207,214,246 | 4 |
| ContentPanel | IProfileContentHost | ProfileContentBuilder.cs:71,106,125,219 | 4 |
| ContentRowElements/ContentRowButtons/ContentRowLabel | IProfileContentHost | ProfileContentBuilder.cs:72,73,74 | по 1 |
| EditorNameField | IProfileContentHost | ProfileContentBuilder.cs:169,187-211 | 8 |
| ColorBrush | IProfileContentHost | ProfileContentBuilder.cs:112 | 1 |
| CameraButtons | IPreGameCardHost | RecordCardState.cs:224-227 | 1 |
| RecordSpeedButtons | IPreGameCardHost | RecordCardState.cs:154 | 1 |
| StatusHint | IPreGameCardHost | RecordCardState.cs:250,279 | 2 |
| TutorialPracticeButton | ITutorialView | TutorialFeature.cs:220 | 1 |
| RingIdle | ISettingsHost | SettingsFeature.cs:125→203 | 1 |
| Text | ISettingsHost | SettingsFeature.cs:126→203 | 1 |
| CountdownTimer | IAttemptCommandsHost | AttemptFlowCommands.cs:73,86,97 | 3 |
| Dispatcher | INextUpAdvisorHost | NextUpAdvisor.cs:102,108 | 2 |
- Числа остатка: 22 члена (без Shell — 21) в 8 интерфейсах; ~41 обращение через интерфейс в продукте.
  Файлы продукта: 19 уникальных (8 объявлений, 8 реализаций, читатели-фичи SensorSessionController/TutorialFeature/NextUpAdvisor).
  Файлы тестов: 12 (перечислены в п.2).
- Итог: 19 + 12 = 31 файл > 25 — в одну задачу до 25 файлов не укладывается; резать по группам (IGestureScanHost;
  IProfileContentHost+IPreGameCardHost; мелкие скалярные: ISensorSessionHost/ISettingsHost/IAttemptCommandsHost/
  INextUpAdvisorHost/ITutorialView).
- Самые дорогие читатели: ProfileContentBuilder.cs (6 членов, 17 обращений), GestureTargetScanner.cs (6 членов, 10),
  RecordCardState.cs (3 члена, 5), SensorSessionController.cs (2 члена, 5).

## 7. Уточнения
1. SettingsFeature.cs:203 — SettingsStyles.CreateDarkButtonStyle(RingIdle, Text) возвращает Style. Цепочка:
   MainWindow.Settings.cs:35 (settingsFeature.CreateDarkButtonStyle(), internal для WindowChromeSetup) →
   Startup/WindowChromeSetup.cs:37-40 MakeDebugPanel(window): стиль передаётся конструктору DebugPanelView
   вместе с window.Resources; DebugPanelView.cs:93,100-105 ApplyWindowStyles — windowResources.Add(typeof(Button),
   darkButtonStyle): регистрируется как умолчание окна в ResourceDictionary окна MainWindow (панель отладки —
   подвид окна, WindowChromeSetup.cs:33-35). Тест SettingsFeatureTests.Styles.cs:23-43 ([Fact], прогон StaRunner
   STA :25): создаёт только 2 замороженные кисти SolidColorBrush (:27-28) и Style (:32), WPF-элементов (new
   Button/окно) не создаёт; через стаб StubSettingsHost (SettingsFeatureTests.Helpers.cs:36) host.RingIdleValue/
   TextValue :29-30. Утверждения: :34 TargetType == typeof(Button); :35-36 Assert.Same кисти Background/Foreground;
   :37-41 ControlTemplate с 3 триггерами (IsMouseOver→Opacity 0.12, IsPressed→0.24, IsEnabled→0.4).
2. TutorialActivationRule.cs:19-20 — сигнатура: Counts(FrameworkElement element, TutorialStep step, bool tutorialOn,
   string? lastConfirmSource, Button? practiceButton); element — FrameworkElement. Значение приходит из события
   GestureController.Activated (GestureController.cs:127 `event Action<FrameworkElement>?`; поднятие :337 при
   нажатии цели S76) — элемент цели жеста; подписка TutorialFeature.cs:87. В тестах Practice.cs:50/:86
   view.PracticeButton = button, button из BuildTarget(controller) — настоящая WPF Button: ConfirmMethodsMaskTests.
   Helpers.cs:156-159 new Button {Width 220, Height 64, Content "Цель"} в Grid с Measure/Arrange (:158-163).
3. DebugPanelView.cs:121-123 — пункты ModeBox: индекс 0 = «Игра», 1 = «Сцена сенсора», умолчание SelectedIndex = 0.
   Значит SensorSessionController.cs:44 (SelectedIndex == 1) — режим «Сцена сенсора». Свойство ModeBox — :165.
4. Настоящие объекты: SensorSessionControllerTests — да, new ComboBox() :71-72 (STA, SetupWpf, комментарий :62);
   AttemptFlowCommandsTests — да, new DispatcherTimer() :25; HistoryFeatureTests.Helpers — да,
   Dispatcher.CurrentDispatcher :80; TutorialFeatureTests.Helpers — PracticeButton типа Button? (:30), сама
   заглушка кнопку не создаёт, настоящую даёт тест через BuildTarget (Helpers.cs:159).
5. Реализации: MainWindow.Capture.cs:39 — MainWindow, само окно (не лениво); MainWindow.Settings.cs:17 — MainWindow,
   окно; MainWindow.Advisor.cs:18 — MainWindow, окно; AttemptOpsHost.cs:50 — AttemptOpsHost, держатель поверхностей
   сущностей, создаётся AttemptParts.cs:127 при создании AttemptFeature, сама фича ленивая — MainWindow.Play.cs:53
   (attemptFeature => _attemptFeature ??= CreateAttemptFeature()); PreGameChrome.Tutorial.cs:32 — PreGameChrome
   (вид), создаётся полем окна MainWindow.Startup.cs:225 (new PreGameChrome(), не лениво).
