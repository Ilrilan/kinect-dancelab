# Разведка T111f7g: переходники ввода внутри фич

Дата: 2026-12-26

Копия: C:/work/dancelab-wt/x3 (только чтение). Источник находки: knowledge/status/reports/arch-critic-final.md:95 (находка 2). Строка задачи T111f7g в specs/player/architecture.md: «сначала разведка». Только факты, без решений.

## 1. Обращения фич к переходникам ввода

### TutorialFeature (tools/player/Features/TutorialFeature.cs)

| file:line | переходник | член | что делает | уже есть узкая поверхность? |
|---|---|---|---|---|
| TutorialFeature.cs:107 | GestureController | поле gestures (объявление) | хранит ссылку постоянно (комментарий :107 «владелец курсора, ссылка постоянная») | нет: ITutorialHost и ITutorialView контроллер не отдают |
| TutorialFeature.cs:147 | GestureController | параметр конструктора gestures | получает из окна (MainWindow.Tutorial.cs:23) | нет |
| TutorialFeature.cs:154 | GestureController | поле gestures | запоминает переданное | нет |
| TutorialFeature.cs:160 | GestureController | событие Activated (GestureController.cs:126) | подписывается OnTutorialMethodActivated | нет: GesturePressSink покрывает нажатия (ActiveElement, Journal, SetConfirmSource, DisarmHold, ActivateTarget, JournalCursor, JournalHead, RaiseFreeNod, RaiseSideArm, RaiseFoot), события Activated в нём нет |
| TutorialFeature.cs:212 | GestureController | метод Reset() (GestureController.cs:151) | зовёт в начале каждого шага | нет |
| TutorialFeature.cs:214 | GestureController | свойство Methods (GestureController.cs:82), запись | сужает маску способов до шага | нет |
| TutorialFeature.cs:239 | GestureController | свойство Methods, запись | возвращает маску к настройкам | нет |
| TutorialFeature.cs:291 | GestureController | свойство LastConfirmSource (GestureController.cs:102), чтение | сверяет источник нажатия с шагом (TutorialActivationRule.Counts) | нет |
| TutorialFeature.cs:162 | (передача) | gestures | передаёт в конструктор TutorialStepTicker | нет |

Другие устройства фичи (в находку 2 не входят, для полноты): SessionJournal? journal (поле :106, параметр :146; сама фича его не зовёт, только передаёт в тикер :162); StopPoseTracker tutorialStopTracker (поле :108, параметр :147; Reset() :211; в тикер :162) — счётчик позы остановки, устройство ввода позы.

### TutorialStepTicker (tools/player/Features/TutorialStepTicker.cs)

| file:line | переходник | член | что делает | уже есть узкая поверхность? |
|---|---|---|---|---|
| TutorialStepTicker.cs:20 | GestureController | поле gestures (объявление) | хранит | нет |
| TutorialStepTicker.cs:36-38 | GestureController | параметр конструктора gestures | получает от TutorialFeature (TutorialFeature.cs:162) | нет |
| TutorialStepTicker.cs:42 | GestureController | поле gestures | запоминает | нет |
| TutorialStepTicker.cs:101 | GestureController | свойство CursorVisible (GestureController.cs:104), чтение | непрерывность показа курсора для счёта наведения | нет |

Другие устройства тикера: StopPoseTracker.Update(...) :112; SessionJournal?.Reason(...) :115 (журнал, не вход).

### UiModeSwitcher (tools/player/Features/UiModeSwitcher.cs)

| file:line | переходник | член | что делает | уже есть узкая поверхность? |
|---|---|---|---|---|
| UiModeSwitcher.cs:21 | InputOptions | член хоста IUiModeSwitchHost.InputOptions { get; } | объявление на поверхности хоста | доступ уже идёт через IUiModeSwitchHost, но тип переходника утекает как тип члена |
| UiModeSwitcher.cs:109 | InputOptions | свойство Mode (InputOptions.cs:10), запись | host.InputOptions.Mode = host.UiMode (режим оформления как включатель источников, К3) | через поверхность хоста; узкой замены (значение/функция) среди существующих поверхностей нет |

### VoiceGate (tools/player/Features/VoiceGate.cs)

| file:line | переходник | член | что делает | уже есть узкая поверхность? |
|---|---|---|---|---|
| VoiceGate.cs:41 | VoiceInput | член хоста IVoiceGateHost.VoiceInput { get; } | объявление на поверхности хоста | доступ уже идёт через IVoiceGateHost, но тип переходника утекает |
| VoiceGate.cs:114 | VoiceInput | метод Command(VoiceCommand) (VoiceInput.cs:64) | host.VoiceInput.Command(command): голосовая команда в общий вход | через поверхность хоста |
| VoiceGate.cs:39 | VoiceController (другой) | член хоста IVoiceGateHost.Voice { get; } | объявление; контроллер устройства голоса, в находку 2 не входит | - |
| VoiceGate.cs:76-79 | VoiceController | SetAllowed (:101), Status (:56), Level01 (:59), LastPhrase (:62) | разрешение слушания и индикатор | - |
| VoiceGate.cs:83 | VoiceController | LastPhrase (:62) | последняя фраза на паузе | - |
| VoiceGate.cs:91 | VoiceController | Level01 (:59), LastPhrase (:62) | индикатор по событию статуса | - |
| VoiceGate.cs:99-106 | VoiceController | VoiceAllowed (:85), Enabled (:65), чтение и запись | переключение голоса; включатель Microphone пишется на хосте :105 | - |

## 2. Образец узкой поверхности: GesturePressSink

Определение: tools/player/GesturePresses.cs:9-41, internal interface, 10 членов:

| член | сигнатура | file:line |
|---|---|---|
| ActiveElement | FrameworkElement? { get; } | GesturePresses.cs:12 |
| Journal | SessionJournal? { get; } | GesturePresses.cs:15 |
| SetConfirmSource | void SetConfirmSource(string source) | GesturePresses.cs:18 |
| DisarmHold | void DisarmHold() | GesturePresses.cs:21 |
| ActivateTarget | void ActivateTarget(FrameworkElement element) | GesturePresses.cs:24 |
| JournalCursor | string JournalCursor() | GesturePresses.cs:27 |
| JournalHead | string JournalHead() | GesturePresses.cs:30 |
| RaiseFreeNod | void RaiseFreeNod() | GesturePresses.cs:33 |
| RaiseSideArm | void RaiseSideArm() | GesturePresses.cs:37 |
| RaiseFoot | void RaiseFoot(FootSide side) | GesturePresses.cs:40 |

Реализует: GestureController (tools/player/GestureController.cs:39, «internal sealed class GestureController : GesturePressSink»; явные реализации членов :360-379).
Потребляет: GesturePresses — Handle(GesturePressSink sink, bool nodPressed, bool sideArmPressed, bool footPressed) (GesturePresses.cs:105), дальше HandleNodPress :114, HandleSideArmPress :137, HandleFootPress :159; источник вызова — GestureController.HandlePresses (GestureController.cs:316, presses.Handle(this, ...)).
Тест: StubSink : GesturePressSink (tests/DanceLab.View.Tests/GesturePressesTests.cs:18, используется с :76).

## 3. Кто создаёт фичи

| вызов | file:line | аргументы (имена и типы по конструктору) |
|---|---|---|
| new TutorialFeature( | tools/player/MainWindow.Tutorial.cs:22-24 (ленивое свойство tutorial) | this (MainWindow, ITutorialHost), preGame (ITutorialView; интерфейс реализует PreGameChrome, TutorialFeature.cs:4), journal (SessionJournal?), gestures (GestureController), tutorialStopTracker (StopPoseTracker), () => Profiles (Func<IProfilesActions>), settingsFeature (SettingsFeature, ISettingsActions), sceneCheckFeature (SceneCheckFeature, ISceneCheckActions), preGameFlow (PreGameFlow, IPreGameFlow) |
| new TutorialStepTicker( | tools/player/Features/TutorialFeature.cs:162-163 | host (ITutorialHost), preGame (ITutorialView), gestures (GestureController), journal (SessionJournal?), tutorialStopTracker (StopPoseTracker), tutorialSpeaker (TutorialSpeaker), flow (IPreGameFlow), TutorialUserFrame (Func<CanonicalFrame?>), ShowTutorialStep (Action), RestoreMethodsMask (Action) |
| new UiModeSwitcher( | tools/player/MainWindow.Input.cs:228 (ленивое свойство) | inputHost (InputWindowHost, IUiModeSwitchHost) |
| new VoiceGate( | tools/player/MainWindow.Input.cs:226 (ленивое свойство) | inputHost (InputWindowHost, IVoiceGateHost) |

Хост: InputWindowHost (tools/player/InputWindowHost.cs:20) реализует IEdgePagerHost, IGestureScanHost, IGesturePlaneHost, IGesturePoseHost, IVoiceGateHost, IUiModeSwitchHost; поле inputHost объявлено в MainWindow.Input.cs:217. InputWindowHost.cs:96 — IVoiceGateHost.VoiceInput => window.voiceInput; InputWindowHost.cs:100 — IUiModeSwitchHost.InputOptions => window.inputOptions.

## 4. Поверхности (интерфейсы), которые фичи уже принимают

| фича | поверхность | определение | членов |
|---|---|---|---|
| TutorialFeature | ITutorialHost | TutorialFeature.cs:57 | 8 (UiMode, Stage, Session, Profiles, FloorYm, Opts, Tuning, NearestPoseForGestures) |
| TutorialFeature | ITutorialView | TutorialFeature.cs:23 | 8 (Show, CurrentScreen, ShowTutorial, SetTutorialSpeaker, SetProfiles, TutorialPracticeButton, ShowTutorialPlan, SetConfirmMethods) |
| TutorialFeature | ITutorialActions (реализует) | TutorialFeature.cs:87 | 2 (TutorialDue, OpenTutorial) |
| TutorialFeature | IProfilesActions | Features/IProfilesActions.cs:17 | 3 (SaveProfiles, OpenProfiles, ApplyProfiles) |
| TutorialFeature | ISettingsActions | Features/SettingsFeature.cs:96 | 1 (MethodsMask) |
| TutorialFeature | ISceneCheckActions | Features/ISceneCheckActions.cs:12 | 5 (SaveScene, SceneCheckActive, SceneCheckDoneUntil, OpenSceneCheckAfterLogin, CalibrateSceneFromRitual) |
| TutorialFeature | IPreGameFlow | Flow/PreGameFlow.cs:14 | 1 (Emit) |
| TutorialStepTicker | ITutorialHost | TutorialFeature.cs:57 | 8 |
| TutorialStepTicker | ITutorialView | TutorialFeature.cs:23 | 8 |
| TutorialStepTicker | IPreGameFlow | Flow/PreGameFlow.cs:14 | 1 |
| UiModeSwitcher | IUiModeSwitchHost | UiModeSwitcher.cs:16 | 29 (19 свойств + 10 методов; среди них InputOptions) |
| VoiceGate | IVoiceGateHost | VoiceGate.cs:14 | 13 (среди них Voice и VoiceInput) |

Кроме поверхностей, конструкторы принимают и конкретные типы: TutorialFeature — SessionJournal?, GestureController, StopPoseTracker; TutorialStepTicker — те же плюс TutorialSpeaker, Func<CanonicalFrame?>, Action.

## 5. Члены переходников и другие читатели среди фич

| член (определение) | другие читатели среди фич | файлов фич всего |
|---|---|---|
| GestureController.Methods (GestureController.cs:82, get+set) | SettingsFeature.cs:217 (запись), SettingsFeature.cs:236 (чтение) | 3 (TutorialFeature, TutorialStepTicker, SettingsFeature). Замечание: комментарий GestureController.cs:33 называет окно единственным писателем маски, фактически пишут две фичи (:214, :239 фичи обучения; SettingsFeature.cs:217) |
| GestureController.LastConfirmSource (GestureController.cs:102) | нет | 1 (TutorialFeature.cs:291) |
| GestureController.CursorVisible (GestureController.cs:104) | нет | 1 (TutorialStepTicker.cs:101) |
| GestureController.Activated (GestureController.cs:126, event) | нет | 1 (TutorialFeature.cs:160) |
| GestureController.Reset (GestureController.cs:151) | нет | 1 (TutorialFeature.cs:212) |
| InputOptions.Mode (InputOptions.cs:10) | нет среди фич; читают вне фич: Input/GestureInput.cs (6 мест: 47, 60, 75, 100, 118, 138), Input/VoiceInput.cs:67; создаётся Startup/WindowCommandInput.cs:20 | 1 (UiModeSwitcher.cs:109) |
| VoiceInput.Command (VoiceInput.cs:64) | нет; поверхность отдаёт InputWindowHost.cs:96, зовёт только VoiceGate.cs:114 | 1 (VoiceGate) |
| VoiceController.SetAllowed (VoiceController.cs:101) и перечисленные выше | нет среди фич | 1 (VoiceGate) |

Упоминаний типа GestureController в tools/player: 16 файлов (ElementLabels.cs, Features/SettingsFeature.cs, Features/TutorialFeature.cs, Features/TutorialStepTicker.cs, GestureController.cs, GestureHoldState.cs, GestureJournalState.cs, GesturePresses.cs, GestureSelection.cs, GestureTarget.cs, HaloLayout.cs, Input/GestureInput.cs, MainWindow.Input.cs, MainWindow.Journal.cs, MainWindow.Settings.cs, RayCursor.cs).

## 6. Тесты (tests/DanceLab.View.Tests/)

| файл | строка | что передают вместо переходников |
|---|---|---|
| TutorialFeatureTests.Helpers.cs | :170-181 | MakeFeature(host, view, controller) зовёт new TutorialFeature(host, view, null, controller, new StopPoseTracker(new StopPoseParams()), () => host.ProfilesActions, host.SettingsActions, host.SceneCheckActions, flow): journal = null, настоящий GestureController идёт параметром хелпера (создание в вызывающих тестах), host — стаб TutorialHostStub, view — TutorialViewStub, flow — RecordingPreGameFlow |
| TutorialStepTickerTests.cs | :21-23 | new TutorialStepTicker(host, view, new GestureController(), null, new StopPoseTracker(new StopPoseParams()), new TutorialSpeaker(), flow, () => null, () => { }, () => maskRestored = true): настоящий GestureController, journal = null, стабы TutorialHostStub и TutorialViewStub (использование :29) |
| UiModeSwitcherTests.cs | :23, :53, :100-194 | стаб-хост отдаёт настоящий переходник: InputOptions IUiModeSwitchHost.InputOptions => OptionsValue, public InputOptions OptionsValue = new InputOptions(); шесть тестов зовут new UiModeSwitcher(host) |
| VoiceGateTests.cs | :46-50, :53-58, :75-179 | стаб-хост отдаёт настоящие переходники: VoiceController IVoiceGateHost.Voice => VoiceInstance, VoiceInput IVoiceGateHost.VoiceInput => InputInstance; MakeVoiceInput строит new VoiceController("нет-такого-корня") (:55) и new VoiceInput(null, input, null, command => legacy?.Add(command), () => false) (:58); :137 — new VoiceGate(new JournalHost(host, journal)), JournalHost (:189) пробрасывает Voice/Input внутреннего хоста (:211-212) |
| GesturePressesTests.cs | :18 | StubSink : GesturePressSink — ручная реализация поверхности вместо GestureController (образец поведения для узкой поверхности) |

## Не подтвердил и границы

- TutorialFeatureTests.Helpers.cs: место создания экземпляра GestureController для параметра controller не прослежено до строки (за пределами хелпера, в вызывающих тестах); сам факт «настоящий GestureController» подтверждён сигнатурой :170.
- Использование GestureController в окне (MainWindow.Input.cs и остальные 14 файлов) вне четырёх фич не картировано: задача ограничена фичами; есть только список файлов с упоминанием типа (раздел 5).
- Подписки на GestureController.Activated вне TutorialFeature не искали.
- git-статус репозитория не проверялся сверх работы; сборка и тесты не запускались; из файлов менялся только этот отчёт.

## Разбор ведущего (00:26 мск)

- Находка 2 подтверждена построчно. Решение (задача T111f7g): фичи обучения получают узкую поверхность `ITutorialGestures` (событие нажатия цели, сброс, маска способов, источник последнего нажатия, видимость курсора), её реализует `GestureController`; фича голоса получает вместо члена-переходника операцию хоста `SendVoiceCommand`; часть про `InputOptions` уходит в задачу T111f7h (общий файл поверхности переключения оформления).
- Побочная неточность комментария `GestureController.cs:33-34` (окно названо единственным писателем маски) исправляется в той же задаче.
- Заголовок отчёта разведчик написал по-английски; при переносе в основную ветку ведущий заменил три строки заголовка на русские, остальной текст без изменений.
