# Факты ex11: хвосты T111f5d2z (кнопки с собственным действием и мост жеста)

Дата: 2026-12-25. Только чтение, поиск по tools/player_trial, src/DanceLab.Core/Flow, tests/DanceLab.View.Tests, tests/DanceLab.Core.Tests.

## 1. Конструкторы BandItem (tools/player_trial/BandItem.cs)

| Строка | Сигнатура | Носит |
| --- | --- | --- |
| BandItem.cs:17 | (string text, Action? click, bool selected = false, bool isTarget = true) | действие |
| BandItem.cs:30 | (string text, Action? click, FrameworkElement? view, bool selected = false) | действие + содержимое |
| BandItem.cs:44 | (string text, CommandKind kind, string target, bool selected = false, bool isTarget = true) | команда |
| BandItem.cs:57 | (string text, CommandKind kind, string target, FrameworkElement? view, bool selected = false) | команда + содержимое |

## 2. Места вызова конструкторов (92 всего; вид цели указан для команд)

| Файл:строки | Аргументы цели | Носит |
| --- | --- | --- |
| CameraRowsBuilder.cs:36-43 | Press: secondRow ? PauseSecond(position) : PauseCamera("c"+NN) | команда |
| CameraRowsBuilder.cs:44 | Press: PauseViewsScreen | команда |
| CameraRowsBuilder.cs:45 | Press: PauseMainRow | команда |
| CameraRowsBuilder.cs:54-55 | Press: PauseViewsCount(count) | команда |
| CameraRowsBuilder.cs:56 | Press: PauseSecondRow | команда |
| PreGameChrome.Camera.cs:99-100 | Press: ViewsCount(count) | команда |
| PreGameChrome.Camera.cs:101 | Press: CameraSecondRow | команда |
| PreGameChrome.Camera.cs:131-135 | Press: CameraSecond(position) или CameraPick(position) | команда |
| PreGameChrome.Camera.cs:136 | Press: CameraViews | команда |
| PreGameChrome.Camera.cs:137 | Press: CameraMain | команда |
| RecordSpeedBand.cs:34 | (Action)Pick, вызов из PreGameChrome.Card.cs:199 | ДЕЙСТВИЕ |
| RecordSpeedBand.cs:41 | Press: RecordCamera | команда |
| RecordSpeedBand.cs:42 | Press: RecordStart, selected | команда |
| RecordCardRow.cs:33-34 | Press: PlayersCount(1/2) | команда |
| RecordCardRow.cs:38 | Action = null, текст пустой | пустой слот |
| RecordCardRow.cs:51 | Press: RecordTake(prevSeq); иначе Action = null | команда / выкл. |
| RecordCardRow.cs:52 | Action = null + view (подпись) | не кнопка |
| RecordCardRow.cs:54 | Press: RecordTake(nextSeq); иначе Action = null | команда / выкл. |
| RecordTabsBuilder.cs:25,30,35 | Press: RecordClassBasic / Advanced / Full | команда |
| PreGameChrome.Menu.cs:49-54 | Press: RecordDance, TutorialOpen, SceneSetupRequested, SceneParamsOpen, Scene3dOpen, SettingsOpen | команда |
| PreGameChrome.Settings.cs:165-167 | Press: SettingsHoldStep(-1/+1), SettingsMethodsPage | команда |
| PreGameChrome.Settings.cs:176 | Press: SettingsHoldPage | команда |
| ProfilesListScreen.cs:111,155 | Press: ProfileNew, ProfileCard(id) | команда |
| PreGameChrome.Profiles.cs:287-292 | Press: ProfileSelect(id), ProfileEdit, ProfileDeleteScreen, ProfileHistory, ProfileNextUp, ProfileMeasures | команда |
| PreGameChrome.Profiles.cs:431-434 | Press: ProfileColours, RemeasureMeasures, ProfileSave, ProfileEditCancel | команда |
| PreGameChrome.Profiles.cs:525 | Press: ProfileColour(index) | команда |
| PreGameChrome.Profiles.cs:566-567 | Press: ProfileDelete, ProfileDeleteCancel | команда |
| PreGameChrome.SceneSetup.cs:269,275,282-283,289 | Press: SceneSetupReady, SceneSetupRetry, SceneSetupRestart, SceneSetupKeep, SceneSetupFinish | команда |
| PreGameChrome.SceneParams.cs:120 | Press: SceneSetupRequested | команда |
| PreGameChrome.SceneCheck.cs:190-191,200 | Press: SceneSetupRequested, SceneCheckSkipped | команда |
| PreviewScreens.cs:41-42,69-70 | Press: PreviewWatch, PreviewDance, PreviewDoneDance, PreviewDoneLibrary | команда |
| SceneParamsBandItems.cs:32-35,43,48,52 | Press: SceneParamsHeightDown/Up/BySensor, DiagonalMode, DiagonalStep(title), Height, Save | команда |
| SceneSetupDiagonalBand.cs:30,33 | Press: SceneSetupDiagonalStep(title), SceneSetupNext | команда |
| StylesGridModel.cs:63 | Press: RecordGenre(code) | команда |
| Tests: BandTests.cs:56-58,85-86,93-94; BandFrameTests.cs:94,149; BandCommandTests.cs:132,139; ContentRowsTests.cs:85-87,94 | Action = null | тесты |
| Tests: BandCommandTests.cs:102,118 | действие (лямбда) | тесты |
| Tests: BandCommandTests.cs:52,70,86,145,153 | команды | тесты |

## 3. Gesture.SetAction и читатели GetAction

| Файл:строка | Метод | Что делает |
| --- | --- | --- |
| Band.cs:148 | Band.SetBand, ветка else | кнопке без команды вешает Click и жест-действие item.Click |
| ContentRows.cs:179 | ContentRows.SetContentRow | то же для ряда содержания |
| PauseBandLayout.cs:90 | PauseBandLayout.PlacePauseBand | то же для полосы паузы |
| Gesture.cs:15,20 | GetAction / SetAction | присоединённое свойство Gesture.Action |

Читатели GetAction (production):

| Файл:строка | Метод | Роль |
| --- | --- | --- |
| GestureController.cs:349 | Activate, ветка else | мост: элемент не Button, зовёт действие |
| MainWindow.Input.cs:407 | CollectGestureTargets | некнопочный элемент с действием тоже цель жеста |

Читатели в тестах: LayoutFitsTargets.cs:168 (зеркало правила целей), около 30 Assert.Null по файлам Flow*ButtonsTests, BandCommandTests.cs:56,106, RecordCardCommandTests.cs:72,84.

## 4. Мост в GestureController.Activate

| Файл:строки | Текст |
| --- | --- |
| GestureController.cs:338-355 | Activated?.Invoke(element); if (FlowDecl.GetKind(element) != null) return; if (element is Button button) button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); else Gesture.GetAction(element)?.Invoke(); |
| GestureController.cs:366 | вход: GesturePressSink.ActivateTarget зовёт Activate при нажатии цели (S76) |
| GestureController.cs:333-337 | документ: элемент с FlowDecl.Kind контроллер не ведёт (команду подаёт GestureInput); без команды временный мост Click или Gesture.Action |
| GestureInput.cs:72 | то же словами источника нажатий |

Срабатывает: нажатие цели жестом, у элемента нет FlowDecl.Kind; Button получает поднятый ClickEvent, не кнопка получает Gesture.Action. Все носители действия сейчас кнопки, поэтому живая ветка одна: ClickEvent.

## 5. Кнопки и цели с собственным действием

| Кнопка | Место | Действие | Ряд в ядре | Жесты слушают |
| --- | --- | --- | --- | --- |
| Ступени скорости карточки «0,5x 1x 1,5x 2x», 4 шт | RecordSpeedBand.cs:32-36, вызов PreGameChrome.Card.cs:199 | Pick замыкает speed; speedSelected.Invoke; событие SpeedSelected (PreGameChrome.Card.cs:368); подписка MainWindow.Flow.Record.cs:89 ставит speedSlider.Value | Нет: grep Speed по src/DanceLab.Core/Flow даёт только комментарий FlowModel.cs:96; цели Speed в Targets*.cs нет | Да: Button, Tag band-target, включена (MainWindow.Input.cs:407); мост зовёт Click |
| «Отмена» в перезаписи мерок (экран Login) | PreGameChrome.Login.cs:848, AddLoginButton Login.cs:886-892 | () => ProfileClosed?.Invoke(); подписка MainWindow.Flow.Profiles.cs:47 зовёт CloseProfiles | Да: клетка Press ProfileClose на шаге Login Remeasure (PlayerFlow.PreGame.Login.cs:143); действие то же: Register(ProfileClose) зовёт CloseProfiles (MainWindow.Flow.Profiles.cs:99) | Нет: на Login GestureRoot = null (PreGameChrome.cs:539) |
| «‹»/«›» без соседа | RecordCardRow.cs:51,54 | Action = null, кнопка выключается ApplyTakeSteps (комментарий RecordCardRow.cs:44-47, T111f5d2z1) | Не нужен: выключенная кнопка не цель (MainWindow.Input.cs:407 требует IsEnabled) | Нет |

Вне перечня записи (не BandItem, найдено поиском .Click +=):

| Кнопка | Место | Примечание |
| --- | --- | --- |
| Сегменты скорости игрового экрана | BottomBand.cs:139-145 | событие SpeedSelected; решение ведущего 25.12.2026: командой таблицы не становится (GestureTargetsTree.cs:120-128); корень полосы Tag no-gesture (BottomBand.cs:90) |
| Тулбар окна: сенсор, запись, режим UI | MainWindow.cs:975,976,1038 | свои действия окна |
| Оверлей игры: пауза, сначала, старт, финал | MainWindow.cs:1505-1509 | двойной режим: в Play подают FlowCommand, вне Play зовут методы окна |
| Кнопки шапки: голос, звук обучения, отладка | PreGameChrome.cs:627,638,652 | Tag no-gesture (PreGameChrome.cs:624,635,650), вне жестов |
| Кнопка круга ракурса | tools/player_trial/Features/AngleRing.cs:125 | Click зовёт anglePicked |
| Учебная «Нажмите жестом» | PreGameChrome.cs:1088-1091 | нет команды и нет действия; шаг ведёт кивок через Activated (MainWindow.Input.cs:657-668); разрешена проверками (GestureTargetsTree.cs:199-203) |

## 6. Таблица вывода

| Элемент | Вердикт | Основание |
| --- | --- | --- |
| Ступени скорости карточки записи (RecordSpeedBand.cs:34, вызов PreGameChrome.Card.cs:199) | исключение, не переводить | решение ведущего 25.12.2026: «командой таблицы не становится» (GestureTargetsTree.cs:120-128,156); цели Speed в Targets*.cs нет; жесты слушают, мост поднимает Click |
| «Отмена» перезаписи мерок (PreGameChrome.Login.cs:848) | перевести сейчас на Press Targets.ProfileClose | клетка уже в таблице (PlayerFlow.PreGame.Login.cs:143), действие совпадает (MainWindow.Flow.Profiles.cs:47,99); в комментарии PlayerFlow.PreGame.Login.cs:132-133 источник команды заявлен «в следующей задаче»; жесты на Login не слушают (PreGameChrome.cs:539) |
| RecordCardRow.cs:38 пустой слот | исключение, оставить | не кнопка: слот держит место, элемента нет (ContentRows.cs:157-160); удалять нельзя |
| RecordCardRow.cs:52 подпись «Исполнение N из M» | исключение, оставить | TextBlock-подпись, не цель (ContentRows.cs:140-155) |
| RecordCardRow.cs:51,54 «‹»/«›» без соседа | исключение, оставить | кнопка выключается (T111f5d2z1), без команды и действия; тест AssertNoCommandAndAction (FlowRecordExtraButtonsTests.cs:79-85) |
| Учебная кнопка «Нажмите жестом» (PreGameChrome.cs:1088-1091) | исключение, оставить | нет команды и нет действия, шаг ведёт кивок (MainWindow.Input.cs:657-668); разрешена как исключение (GestureTargetsTree.cs:199-203) |
| Удалить читателей GetAction | не подтвердил | читатели живы: мост GestureController.cs:349, сбор целей MainWindow.Input.cs:407, зеркало тестов LayoutFitsTargets.cs:168 |
| Прочие кнопки с действием вне BandItem (тулбар, оверлей игры, круг ракурса) | без вердикта, вне перечня записи | MainWindow.cs:975-976,1038,1505-1509; Features/AngleRing.cs:125; требует отдельного решения |

## Отклонения номеров от записи ведущего

| В записи | Фактически |
| --- | --- |
| PreGameChrome.Card.cs около 243 | вызов RecordSpeedBand.Items на PreGameChrome.Card.cs:199 |
| GestureController.cs около 769 | читатель GetAction на GestureController.cs:349 |
