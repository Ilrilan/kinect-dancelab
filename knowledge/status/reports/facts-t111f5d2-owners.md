# Факты для T111f5d2: владельцы действий кнопок до игры

Дата: 24.12.2026. Разведка только чтение. Формат: файл:строка: что там.

## Раздел 1. Состав таблицы переходов

## Раздел 2. Регистрация действий (FlowActions)

## Раздел 3. Владельцы действий

## Раздел 4. Кнопки

## Раздел 5. Экраны (PreGameScreen)

### Сборка PlayerFlow.Table

- src/DanceLab.Core/Flow/PlayerFlow.cs:38: `public static partial class PlayerFlow`.
- PlayerFlow.cs:62: поле `TableData` (состояние -> ключ строки -> список строк).
- PlayerFlow.cs:64-81: статический конструктор собирает всё один раз при первом обращении; порядок: сначала цикл по `ScreensRows` (строки 67-70), затем по `PlayRows` (строки 72-75), результат в `TableData` (77); затем `Actions = CollectActions()` (78), `Guards = CollectGuards()` (79), `States = CollectStates()` (80).
- PlayerFlow.cs:85-88: публичное свойство `Table` отдаёт `TableData`.
- Части: поле `ScreensRows` в src/DanceLab.Core/Flow/PlayerFlow.Screens.cs:16 (строки экранов до игры; по заголовку 13 - 23 экрана, Menu строк не имеет); поле `PlayRows` в src/DanceLab.Core/Flow/PlayerFlow.Play.cs:21-22 (`PlayRows = BuildPlayRows()`).
- PlayerFlow.Play.cs:26-33: `BuildPlayRows()` наполняет словарь в порядке: `PlayStartRows(play)` (29), `PlayPauseRows(play)` (30), `PlayScreensRows(play)` (31). Заголовок файла (6-9): шаги WaitStartPose, Countdown, Prepare, Playing, Final, Preview - PlayerFlow.PlayStart.cs; Paused, PauseMenu - PlayerFlow.PlayPause.cs; PauseCamera, PauseViews - PlayerFlow.PlayScreens.cs.
- Состояния без строк: PlayerFlow.cs:104 `RowlessStates = { S(PreGameScreen.Menu) }` (Menu ключом таблицы не является).
- Ключ строки: FlowModel.cs:92 `readonly record struct FlowKey(CommandKind Kind, string? TargetId)`; строка: FlowModel.cs:100 `sealed record FlowEdge(string? Guard, FlowState To, string Action)`.

### Помощники объявления строки и состояния до игры

- src/DanceLab.Core/Flow/PlayerFlow.cs:40-43: `private static FlowState S(PreGameScreen screen)` возвращает `FlowState.PreGame(screen)`; фабрика `FlowState.PreGame(PreGameScreen screen, string step = "")` - src/DanceLab.Core/Flow/FlowModel.cs:14-17 (`new FlowState(Stage.PreGame, screen, step)`).
- PlayerFlow.cs:49-60: `private static IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> Row(params (CommandKind Kind, FlowState To, string Action)[] cells)`; в словарь кладётся ключ `(cell.Kind, null)` и `FlowEdge(null, cell.To, cell.Action)` (строка 56).
- Пример строки: PlayerFlow.Screens.cs:20-22 `[S(PreGameScreen.Login)] = Row((CommandKind.Confirm, S(PreGameScreen.Login), "LegacyHeadYes"), (CommandKind.Cancel, S(PreGameScreen.Login), "LegacyHeadNo"))` - кортеж (вид, цель, действие), состояние через `S(...)`.
- Помощники ступени Play (те же файлы семейства): PlayerFlow.Play.cs:37-54 структура `PlayVariant(Guard, Action, To)`; 59-76 `PlayCell(Kind, Target, Variants)`; 79-82 фабрика `Cell(kind, target, action, to)`; 86-89 `When(guard, action, to)`; 94-97 `Plain(action, to)`.

## Раздел 2. Регистрация действий (FlowActions)

- Класс: tools/player_trial/Flow/FlowActions.cs:15 `internal sealed class FlowActions`. Поиск `class FlowActions` по src/DanceLab.Core/Flow и tools/player_trial дал только этот файл (в src/DanceLab.Core/Flow класса нет).
- Хранилище: FlowActions.cs:17-18 `Dictionary<string, (Action<FlowStep> Handler, string? Reason)> handlers` (StringComparer.Ordinal).
- Register: FlowActions.cs:23 `public void Register(string action, Action<FlowStep> handler, string? reason = null)`; пустое имя - ArgumentException (25-28); повтор имени - InvalidOperationException (30-33); добавляет `(handler, reason)` (35).
- Остальные члены: `ReasonOf(string action)` (40-43); `Execute(FlowStep step)` (46-54, зовёт `entry.Handler(step)`, незарегистрированное имя - InvalidOperationException); `IsRegistered(string action)` (58-61).
- Что доступно из step внутри действия: src/DanceLab.Core/Flow/FlowModel.cs:106 `public sealed record FlowStep(FlowState From, FlowCommand Command, FlowState To, string Action, string? Guard)` - свойства step.From, step.Command, step.To, step.Action, step.Guard; FlowModel.cs:86 `readonly record struct FlowCommand(CommandKind Kind, string? TargetId, FlowSource Source)` - step.Command.Kind, step.Command.TargetId, step.Command.Source.
- Чтение цели и аргумента: `Targets.AfterColon(FlowStep step)` - src/DanceLab.Core/Flow/Targets.cs:80-83 (часть цели после двоеточия, `step.Command.TargetId`); `Targets.Number(FlowStep step)` - Targets.cs:88-91 (`int.Parse(AfterColon(step), CultureInfo.InvariantCulture)`). Класс `Targets` объявлен Targets.cs:15.
- Подключение в окне: MainWindow.cs:1620 `machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login))`; 1621 `actions = new FlowActions()`; 1622 `guards = new FlowGuards()`; 1623 `coordinator = new FlowCoordinator(machine, actions, guards, journal, ReadFlowState)`; 1639 `RegisterFlowActions()`.

## Раздел 3. Владельцы действий

Источник перечня событий: knowledge/status/reports/facts-t111f5d2-buttons.md, раздел 1 (строки 5-68). Подписки: MainWindow.cs:1614-1742. Сокращения: МВ = MainWindow.cs. Колонка «чей член»: окно = частичный файл MainWindow; фича = класс из tools/player_trial/Features. Обёртки окна - expression-bodied методы вида `void X() => feature.X();`: у них указаны обе стороны.

| Событие | Подписка | Что вызывает обработчик | Определение вызываемого | Чей член |
|---|---|---|---|---|
| DebugRequested | МВ 1614, лямбда | SetUiMode(UiMode.Debug) | MainWindow.Input.cs:904 | окно (MainWindow.Input.cs), тело в окне |
| TutorialRequested | МВ 1645 | OpenTutorialFromHeader | MainWindow.Tutorial.cs:31 -> Features/TutorialFeature.cs:195 | окно-переходник (MainWindow.Tutorial.cs); фича TutorialFeature |
| TutorialSkipRequested | МВ 1646 | FinishTutorial | MainWindow.Tutorial.cs:34 -> Features/TutorialFeature.cs:403 | окно-переходник; фича TutorialFeature |
| TutorialSpeakerToggled | МВ 1647 | ToggleTutorialSpeaker | MainWindow.Tutorial.cs:35 -> Features/TutorialFeature.cs:429 | окно-переходник; фича TutorialFeature |
| SceneCheckSkipped | МВ 1648 | SkipSceneCheck | MainWindow.SceneCheck.cs:33 -> Features/SceneCheckFeature.cs:513 | окно-переходник (MainWindow.SceneCheck.cs); фича SceneCheckFeature |
| gestures.Activated | МВ 1649 | OnGestureActivated | MainWindow.Input.cs:652 | окно (MainWindow.Input.cs) |
| VoiceToggled | МВ 1651 | ToggleVoice | MainWindow.Input.cs:707 | окно (MainWindow.Input.cs) |
| voice.StatusChanged | МВ 1653 | OnVoiceStatusChanged | MainWindow.Input.cs:698 | окно (MainWindow.Input.cs) |
| RecordOpened | МВ 1655, лямбда | OpenRecord(ResolveTake(seq)) | OpenRecord: MainWindow.Card.cs:33 -> Features/RecordCardFeature.cs:311; ResolveTake: MainWindow.Card.cs:35 -> Features/RecordCardFeature.cs:354 | окно-переходники (MainWindow.Card.cs); фича RecordCardFeature |
| TakeSelected | МВ 1656, лямбда | OpenRecord(seq) | как RecordOpened | окно-переходник; фича RecordCardFeature |
| LibraryRequested | МВ 1657, лямбда | preGame.Show(PreGameScreen.Records) | Show - член вида PreGameChrome (строку определения не искал) | вид PreGameChrome (поле preGame окна) |
| StartRequested | МВ 1658, лямбда | StartFromCard() | MainWindow.Card.cs:36 -> Features/RecordCardFeature.cs:367 | окно-переходник; фича RecordCardFeature |
| PreviewWatchSelected | МВ 1663 | StartPreview | MainWindow.Media.cs:33 -> Features/MediaFeature.cs:264 | окно-переходник (MainWindow.Media.cs); фича MediaFeature |
| PreviewDanceSelected | МВ 1664, лямбда | ShowPreGame(false); StartAttempt() | ShowPreGame: MainWindow.Login.cs:94 -> Features/LoginFeature.cs:127; StartAttempt: MainWindow.Play.cs:204 -> Features/AttemptFeature.cs:679 | окно-переходники; фичи LoginFeature, AttemptFeature |
| PreviewDoneDanceSelected | МВ 1665, лямбда | ShowPreGame(false); StartAttempt() | как PreviewDanceSelected | окно-переходники; фичи LoginFeature, AttemptFeature |
| PreviewDoneLibrarySelected | МВ 1666, лямбда | BackToLibrary() | MainWindow.Card.cs:37 -> Features/RecordCardFeature.cs:420 | окно-переходник; фича RecordCardFeature |
| SpeedSelected | МВ 1667, лямбда | speedSlider.Value = v | поле окна speedSlider | окно (MainWindow) |
| ViewCameraSelected | МВ 1668 | PickCardView | MainWindow.Views.cs:54 -> Features/ViewsFeature.cs:736 | окно-переходник (MainWindow.Views.cs); фича ViewsFeature |
| ViewsCountSelected | МВ 1669 | SetViewsCount | MainWindow.Views.cs:50 -> Features/ViewsFeature.cs:748 | окно-переходник; фича ViewsFeature |
| SecondViewSelected | МВ 1670 | PickSecondView | MainWindow.Views.cs:51 -> Features/ViewsFeature.cs:759 | окно-переходник; фича ViewsFeature |
| ProfileOpened | МВ 1676, лямбда | OpenProfiles() | MainWindow.Profiles.cs:25 -> Features/ProfilesFeature.cs:141 | окно-переходник (MainWindow.Profiles.cs); фича ProfilesFeature |
| ProfileClosed | МВ 1677 | CloseProfiles | MainWindow.Profiles.cs:39 -> Features/ProfilesFeature.cs:295 | окно-переходник; фича ProfilesFeature |
| LoginAccepted | МВ 1678-1689, лямбда | EnterAs(ritualMatch.Profile, ritualMeasures); иначе remeasureProfileId = null; preGame.Show(PreGameScreen.Menu) | EnterAs: MainWindow.Duo.cs:53 -> Features/LoginFeature.cs:734; Show - PreGameChrome | окно-переходник (MainWindow.Duo.cs); фича LoginFeature; поля окна ritualMatch, ritualMeasures, remeasureProfileId |
| RitualRequested | МВ 1690-1694, лямбда | remeasureProfileId = id; ShowLogin() | ShowLogin: MainWindow.Login.cs:96 -> Features/LoginFeature.cs:148 | окно-переходник; фича LoginFeature; поле окна remeasureProfileId |
| DuoPlayRequested | МВ 1695 | EnterDuo | MainWindow.Duo.cs:471 | окно (MainWindow.Duo.cs), тело в окне |
| DuoSoloRequested | МВ 1696 | EnterSolo | MainWindow.Duo.cs:45 -> Features/LoginFeature.cs:607 | окно-переходник; фича LoginFeature |
| DuoSlotAccepted | МВ 1697 | AcceptDuoSlot | MainWindow.Duo.cs:46 -> Features/LoginFeature.cs:633 | окно-переходник; фича LoginFeature |
| DuoSlotProfile | МВ 1698 | OpenDuoSlotProfiles | MainWindow.Duo.cs:47 -> Features/LoginFeature.cs:650 | окно-переходник; фича LoginFeature |
| DuoSlotNewProfile | МВ 1699 | OpenDuoSlotNewProfile | MainWindow.Duo.cs:48 -> Features/LoginFeature.cs:659 | окно-переходник; фича LoginFeature |
| DuoAnswerRequested | МВ 1700, лямбда | ApplyDuoAnswer(null, yes) | MainWindow.Duo.cs:42 -> Features/LoginFeature.cs:538 | окно-переходник; фича LoginFeature |
| DuoJoinRequested | МВ 1701, лямбда | SwitchLoginMode(toDuo: true) | MainWindow.Login.cs:101 -> Features/LoginFeature.cs:290 | окно-переходник (MainWindow.Login.cs); фича LoginFeature |
| DuoConfirmRequested | МВ 1702, лямбда | SwitchLoginMode(toDuo: true) | как DuoJoinRequested | окно-переходник; фича LoginFeature |
| DuoDeclineRequested | МВ 1703-1707, лямбда | duoConfirmDeclined = true; preGame.SetDuoConfirmOffer(false) | поле окна duoConfirmDeclined; SetDuoConfirmOffer - член PreGameChrome (строку не искал) | окно (поле) + вид PreGameChrome |
| SceneParamsRequested | МВ 1708-1712, лямбда | preGame.SetScene(scene); preGame.Show(PreGameScreen.SceneParams) | SetScene, Show - члены PreGameChrome (строки не искал) | вид PreGameChrome |
| SceneParamsSaveRequested | МВ 1713 | ApplySceneParamsSave | MainWindow.SceneCheck.cs:28 -> Features/SceneCheckFeature.cs:303 | окно-переходник; фича SceneCheckFeature |
| SceneSetupRequested | МВ 1714 | StartSceneSetup | MainWindow.SceneSetup.cs:66 -> Features/SceneSetupFeature.cs:134 | окно-переходник (MainWindow.SceneSetup.cs); фича SceneSetupFeature |
| Scene3dRequested | МВ 1715 | OpenScene3d | MainWindow.SceneSetup.cs:67 -> Features/SceneSetupFeature.cs:173 | окно-переходник; фича SceneSetupFeature |
| SettingsRequested | МВ 1716, лямбда | preGame.Show(PreGameScreen.Settings) | Show - PreGameChrome | вид PreGameChrome |
| SettingsHoldStepRequested | МВ 1717, лямбда | ApplyTuning(tuning.StepHold(steps)) | ApplyTuning: MainWindow.Settings.cs:43 -> Features/SettingsFeature.cs:415; StepHold - метод tuning (TuningSettings), строку не искал | окно-переходник (MainWindow.Settings.cs); фича SettingsFeature |
| SettingsMethodToggled | МВ 1718 | ApplyMethodToggle | MainWindow.Settings.cs:47 -> Features/SettingsFeature.cs:471 | окно-переходник; фича SettingsFeature |
| SceneSetupNext | МВ 1719 | GoSceneSetupNext | MainWindow.SceneSetup.cs:68 -> Features/SceneSetupFeature.cs:181 | окно-переходник; фича SceneSetupFeature |
| SceneSetupReady | МВ 1720 | GoSceneSetupReady | MainWindow.SceneSetup.cs:69 -> Features/SceneSetupFeature.cs:215 | окно-переходник; фича SceneSetupFeature |
| SceneSetupRetry | МВ 1721 | RestartSceneSetupShow | MainWindow.SceneSetup.cs:72 -> Features/SceneSetupFeature.cs:328 | окно-переходник; фича SceneSetupFeature |
| SceneSetupRestart | МВ 1722 | RestartSceneSetup | MainWindow.SceneSetup.cs:73 -> Features/SceneSetupFeature.cs:427 | окно-переходник; фича SceneSetupFeature |
| SceneSetupKeep | МВ 1723 | KeepSceneSetupAsIs | MainWindow.SceneSetup.cs:80 -> Features/SceneSetupFeature.cs:461 | окно-переходник; фича SceneSetupFeature |
| SceneSetupFinishRequested | МВ 1724-1730, лямбда | при sceneSetupActive && sceneSetupStage == SceneSetupStage.Done: FinishSceneSetup() | FinishSceneSetup: MainWindow.SceneSetup.cs:83 -> Features/SceneSetupFeature.cs:641 | окно-переходник; фича SceneSetupFeature; поля окна sceneSetupActive, sceneSetupStage |
| PlayersCountSelected | МВ 1731 | SetPlayersCount | MainWindow.Duo.cs:49 -> Features/LoginFeature.cs:668 | окно-переходник; фича LoginFeature |
| ProfileCreated | МВ 1732, лямбда | CreateProfile(name, color) | MainWindow.Profiles.cs:27 -> Features/ProfilesFeature.cs:155 | окно-переходник; фича ProfilesFeature |
| ProfileEdited | МВ 1733, лямбда | EditProfile(id, name, color) | MainWindow.Profiles.cs:29 -> Features/ProfilesFeature.cs:185 | окно-переходник; фича ProfilesFeature |
| ProfileSelected | МВ 1734, лямбда | SelectProfile(id) | MainWindow.Profiles.cs:31 -> Features/ProfilesFeature.cs:197 | окно-переходник; фича ProfilesFeature |
| ProfileDeleted | МВ 1735, лямбда | DeleteProfile(id) | MainWindow.Profiles.cs:33 -> Features/ProfilesFeature.cs:238 | окно-переходник; фича ProfilesFeature |
| RecommendationOpened | МВ 1740, лямбда | OpenRecord(ResolveTake(seq)) | как RecordOpened (1655) | окно-переходники; фича RecordCardFeature |
| RecommendSectionShown | МВ 1741 | AdvisorOnSectionShown | MainWindow.Advisor.cs:31 -> Features/HistoryFeature.cs:516 | окно-переходник (MainWindow.Advisor.cs); фича HistoryFeature |
| ScreenShown | МВ 1742 | OnPreGameScreenShown | MainWindow.Advisor.cs:29 -> Features/HistoryFeature.cs:486 | окно-переходник; фича HistoryFeature |

## Раздел 4. Кнопки

### BandItem (tools/player_trial/BandItem.cs)

- BandItem.cs:13 `internal readonly struct BandItem`.
- Конструктор 1: BandItem.cs:15 `public BandItem(string text, Action? click, bool selected = false, bool isTarget = true)`; тело 16-22: Text = text; Click = click; Selected = selected; IsTarget = isTarget; View = null.
- Конструктор 2: BandItem.cs:26 `public BandItem(string text, Action? click, FrameworkElement? view, bool selected = false)`; тело 27-33: Text/Click/Selected как выше; IsTarget = true; View = view.
- Свойства: Text 36, Click 39 (комментарий 38: «клик мышью и жест зовут одно»), Selected 42, IsTarget 45, View 48.

### Band.SetBand (tools/player_trial/Band.cs)

- Band.cs:95 `internal void SetBand(bool paged, params BandItem[] items)`.
- Band.cs:130 `button.Tag = item.IsTarget ? "band-target" : "no-gesture";`
- Присоединение обработчика и жеста: Band.cs:131 `var click = item.Click;`; 132 `if (click != null)`; 134 `button.Click += (s, e) => click();`; 135 `Gesture.SetAction(button, click); // клик мышью и жест зовут одно действие (S74)`.
- Кнопка строится: Band.cs:129 `TargetButtons.MakeBandButton(item.Text, slotWidth, StripMath.BandHeightFrac * Math.Max(1.0, height), item.View)`.

### FlowDecl (tools/player_trial/Input/FlowDecl.cs)

- FlowDecl.cs:13 `internal static class FlowDecl` - присоединённые свойства «какая команда объявлена на элементе» (комментарий 1-4: логики нет, только Get и Set).
- FlowDecl.cs:16-17 `KindProperty = DependencyProperty.RegisterAttached("Kind", typeof(CommandKind?), typeof(FlowDecl), new PropertyMetadata(null))`.
- FlowDecl.cs:20-21 `TargetProperty = DependencyProperty.RegisterAttached("Target", typeof(string), typeof(FlowDecl), new PropertyMetadata(null))`.
- FlowDecl.cs:28-31 `public static void SetKind(DependencyObject element, CommandKind? value) { element.SetValue(KindProperty, value); }`; GetKind 23-26.
- FlowDecl.cs:38-41 `public static void SetTarget(DependencyObject element, string value) { element.SetValue(TargetProperty, value); }`; GetTarget 33-36.

### Три места FlowDecl.SetKind

- GameChrome.NoButton.cs:55: `FlowDecl.SetKind(_noButton, CommandKind.Cancel);` (контекст 53-57: кнопка «Нет» игрового экрана, ToolTip «Нет (пауза и итоги): как покачивание головой»).
- PreGameChrome.Navigation.cs:428: `FlowDecl.SetKind(noButton, CommandKind.Cancel);` (контекст 426-429: кнопка «Нет» шапки до игры, Content «Нет»).
- PreGameChrome.cs:1265: `FlowDecl.SetKind(backButton, CommandKind.Back); // «назад» шапки - команда Back: мышь и жест ведёт таблица (T111f2c2)`.
- SetTarget: вызовов `SetTarget(` в tools/player_trial grep не нашёл, единственное совпадение - само объявление FlowDecl.cs:38. Как на элементы ставится цель Press - не подтвердил.

## Раздел 5. Экраны (PreGameScreen)

- Перечисление: src/DanceLab.Core/Flow/Screens.cs:18 `public enum PreGameScreen` (заголовок файла 1-3: перенесён из окна с теми же именами членов, второго списка экранов в коде не остаётся).
- Члены по порядку (строка в Screens.cs): Login 20, Menu 22, Styles 24, Records 26, Record 28, Camera 32, Views 35, Profiles 38, Profile 40, ProfileEdit 42, ProfileColours 44, ProfileDelete 46, History 48, NextUp 50, Measures 52, PreviewOffer 55, PreviewDone 58, Tutorial 60, SceneCheck 63, SceneParams 66, SceneSetup 69, Scene3d 72, Settings 76, Stub 80. Всего 24 члена.
- Комментарий PlayerFlow.cs:98-99 согласуется: «24 экрана до игры с пустым шагом и 14 именованных шагов ступени Play».
