# Факты: жест и кнопки экранов до игры (T111f5d2)

Дата: 2026-12-24. Разведка по брифу .pm/briefs/task-facts-f5d2-gesture.md. Только чтение.
Пути без префикса: tools/player_trial/, tests/DanceLab.View.Tests/.

## Вопрос 1. Режимы оформления (UiMode)

| Факт | Ссылка |
|---|---|
| Перечисление UiMode: два значения Debug, Game | UiMode.cs:8-12 |
| Поле окна с умолчанием Debug | MainWindow.cs:814 (private UiMode uiMode = UiMode.Debug) |
| Включатель источников InputOptions.Mode | Input/InputOptions.cs:10 |
| SetUiMode: пишет uiMode и inputOptions.Mode только тут; в Debug прячет preGame.Root, в игре ApplyStage | MainWindow.Input.cs:904-924 (912 запись Mode; 916-918 комментарий «экраны до трека существуют только в игровом оформлении») |
| Зовущие SetUiMode: кнопка «Игра» отладочной панели | MainWindow.cs:1229 |
| Кнопка отладки на экранах до игры | MainWindow.cs:1614 |
| Кнопка отладки игрового экрана | MainWindow.cs:1685 |
| Клавиша F4 переключает Debug/Game | MainWindow.cs:1768-1772 |
| Старт: Game при (opts.Ui == "game" или regress == "capture") и не playDirectly | MainWindow.Startup.cs:65-67 |
| playDirectly: тур, регрессии кроме pregame/catalog/duo/capture, game-state вне PreGameShotStates | MainWindow.Startup.cs:61-64 |
| Ступень Play: Game при opts.Ui == "game" | MainWindow.Startup.cs:701 |
| Умолчание --ui: "debug", обычный запуск остаётся в Debug даже на ступени PreGame (preGame.Root скрыт) | Options.cs:35; MainWindow.cs:814; MainWindow.Input.cs:916-918 |
| Регрессии pregame/duo/catalog/media запускаются с --ui game | knowledge/zettel/general-working-rules.md:124 |
| Регрессия ui пишется из отладки, окно само ставит Debug перед первым шагом, F4 включает игру и возвращает отладку | Regression/UiRegression.cs:116-118, 153, 156, 1252, 1255; knowledge/zettel/dev-environment-pitfalls.md:23 |
| Регрессия pregame переключает оформление сама: шаг «F4: отладка», возврат в игру | Regression/PreGameRegression.cs:240-249 |
| Тур всегда Debug перед каждым снимком | Shots/GameShots.cs:302; specs/player/trial.md:123 (S57) |
| Снимки до игры: --ui game + --game-state из PreGameShotStates (пример команды) | MainWindow.Startup.cs:57-67; specs/player/trial-fullscreen.md:44 |
| --tour-set: очередь окон того же процесса, копия Options | Options.cs:97-98, 154-160 |

Читатели Options.Mode (полный перечень по tools, src, tests): writer MainWindow.Input.cs:912; читатели Input/GestureInput.cs:47, 60, 75, 100, 118, 138; Input/VoiceInput.cs:58; tests/UserInputTests.cs:185.
Читатели uiMode/UiMode (все вхождения UiMode.Game и UiMode.Debug, 64 места): MainWindow.Input.cs:61, 65, 437, 679, 913; MainWindow.cs:814, 1259, 1745, 1771, 1778, 1784; MainWindow.Duo.cs:253, 307; MainWindow.Views.cs:95 (IViewsHost.UiMode); MainWindow.Play.cs:231 (IAttemptHost.UiMode); Attempt/AttemptPlayback.cs:270; Attempt/AttemptRestart.cs:63; Attempt/RestartMedia.cs:94; Features/HistoryFeature.cs:161, 265; Features/AttemptFeature.cs:413, 498, 500, 741, 768; Features/LoginFeature.cs:199; Features/MediaFeature.cs:121, 134; Features/PreviewFlow.cs:157; Features/RecordCardFeature.cs:470, 545, 552; Features/SettingsFeature.cs:448; Features/TutorialFeature.cs:165, 184, 302; Features/ViewsFeature.cs:310, 426, 454, 473, 611, 660, 728, 783, 814; Regression/UiRegression.cs:116, 156, 1255; Regression/PreGameRegression.cs:240, 242, 249; Shots/GameShots.cs:302; тесты: AttemptPlaybackTests.cs:321, AttemptFeatureTests.cs:478, 494, 501, UserInputTests.cs:185, Setup(UiMode...) в жестовых тестах (вопрос 5).

## Вопрос 2. Путь жеста до игры сегодня

| Факт | Ссылка |
|---|---|
| Activate приватный; зовут: кивок с выбранной целью | GestureController.cs:443 (HandleNodPress, 430-443) |
| вторая рука с целью | GestureController.cs:466 (HandleSideArmPress) |
| нога правая с целью | GestureController.cs:494 |
| удержание (hold) по накоплению | GestureController.cs:581 |
| Activate: сначала событие Activated всегда; на элементе с FlowDecl.Kind больше ничего (return); иначе мост: Button → RaiseEvent(ClickEvent), прочий элемент → Gesture.GetAction(element)() | GestureController.cs:755-771 |
| Подписчики Activated: GestureInput (источник команд) | Input/GestureInput.cs:37, обработчик 73-94: проверка Mode == Game на 75; Press: input.Press(GetTarget, Gesture) на 86-89; прочий вид: input.Submit на 90-93; без FlowDecl.Kind выход на 80-84 |
| Подписчики Activated: окно OnGestureActivated: строка журнала «activate» (текст, курсор, голова, суффикс источника) и зачёт шага обучения | MainWindow.cs:1647; MainWindow.Input.cs:652-666 |
| Кивок без цели: FreeNod → GestureInput.Nod, только Game → Confirm(Gesture) | Input/GestureInput.cs:36, 57-66 |
| Покачивание: Shake → GestureInput.Shake, только Game → Cancel(Gesture) | Input/GestureInput.cs:35, 44-53 |
| Собственные подписки окна на Shake и FreeNod сняты: жест идёт через общий вход | MainWindow.cs:1641 (комментарий) |
| Команды Confirm/Cancel ведёт FlowCoordinator.Handle: очередь, переход | Flow/FlowCoordinator.cs:70-92 |
| Вне ступени Play автомат прыгает по состоянию окна | Flow/FlowCoordinator.cs:101-105 |
| Мосты окна: LegacyHeadYes (для Gesture задержка кивка на шаге «Точность низка») → AnswerHead(true); LegacyHeadNo → AnswerHead(false) | MainWindow.Input.cs:492-503 |
| Настоящие строки «нет» через CancelRow: сначала AnswerHead(false), потом действие экрана | MainWindow.Input.cs:621-632 |
| AnswerHead: требует uiMode == Game, stage == PreGame, gestures.Enabled; исполняет preGame.HeadAnswer | MainWindow.Input.cs:435-451 |
| Элемент с Gesture.SetAction без FlowDecl: контроллер зовёт действие (769); GestureInput выходит рано (80-84); в Debug команда не подаётся вовсе | GestureController.cs:767-770; Input/GestureInput.cs:80-84, 75-78 |
| Элемент с Click без FlowDecl: контроллер поднимает ClickEvent (765); свой обработчик кнопки исполняется; PointerInput слушает Click с handledEventsToo, но без FlowDecl ничего не делает | GestureController.cs:763-766; Input/PointerInput.cs:29, 35-51 |

## Вопрос 3. Единый вход UserInput

| Факт | Ссылка |
|---|---|
| Класс UserInput | Input/UserInput.cs:13 |
| Confirm 30-33, Cancel 36-39, Back 42-45, Press 49-57 (пустая цель: ArgumentException, в раковину ничего) | Input/UserInput.cs |
| Submit 64-75: условия только два: виды-события попытки только с источником Program (66-71), маршалинг в поток интерфейса (73-74) | Input/UserInput.cs |
| Проверок режима оформления в UserInput нет: команда с источником Gesture в Debug доходит до раковины, если источник её подал; заградительный клапан только в GestureInput | Input/UserInput.cs:30-85 (сравнить GestureInput.cs:47-78) |
| Координатор получает readState (Func<FlowState>) и зовёт в начале перехода и в сверке исхода | Flow/FlowCoordinator.cs:38, 47, 53, 101, 146-150 |
| Поставщик состояния окна ReadFlowState: вне Play возвращает FlowState.PreGame(preGame.CurrentScreen); текущий экран поставляет свойство preGame.CurrentScreen | MainWindow.Input.cs:470-481 |

## Вопрос 4. Как регрессии и снимки нажимают кнопки до игры

| Способ | Пример | Через GestureController.Activate |
|---|---|---|
| Имитация жеста: DriveGestures(поза, тики) → UpdateGestures → gestures.Step → Activate | Regression/Drivers.cs:65-74; Regression/PreGameRegression.cs:228 (кивок на «К трекам»); Shots/GameShots.cs:55, 190 | Да: кивок, вторая рука, нога, удержание доходят до Activate (GestureController.cs:443, 466, 494, 581) |
| Прямой подъём Click на найденной кнопке | Regression/CatalogBrowseRegression.cs:87, 126, 321; Regression/CatalogUi.cs:52, 79; Shots/GameShots.cs:234 (preGame.SettingsMethodsForwardButton) | Нет |
| Прямые вызовы методов окна и вида | Regression/CatalogBrowseRegression.cs:276, 301 (window.OnGestureShake()); Regression/PreGameRegression.cs:240, 249 (SetUiMode) | Нет (OnGestureShake идёт сразу в GestureInput.Shake, MainWindow.Input.cs:456-459) |
| Клавиши: KeyInput.Send чере
| Клавиши: KeyInput.Send через RaiseEvent KeyDown/Up и текст | Regression/KeyInput.cs:23, 40, 47; примеры Regression/PreGameRegression.cs:260 (F11); Regression/UiRegression.cs:153, 1252 (F4) | Нет |
| Мышь через PointerInput как способ прокрутки регрессий | Не подтвердил: в Regression/ и Shots/ синтезированной мыши нет; PointerInput (Input/PointerInput.cs:17-30) подключён окном (MainWindow.cs:1021) и слушает Click корня, поэтому подъём ClickEvent регрессией доходит и в него, если на кнопке есть FlowDecl.Kind | Нет (свой путь в UserInput) |

## Вопрос 5. Тесты (tests/DanceLab.View.Tests)

| Файл:строки | Что проверяет |
|---|---|
| GestureInputTests.cs:74-84 (Setup(mode)), 122, 140, 158, 176 | Shake в Game: один Cancel(Gesture) и строка ввода (122); Nod в Game: один Confirm(Gesture) (140); в Debug команд нет, строки ввода пишутся (158, Setup(UiMode.Debug) на 160); Dispose снимает подписки (176) |
| GestureInputActivatedTests.cs:35-43, 76, 93, 115 | Setup c InputOptions{Mode = UiMode.Game} (41); кивок на кнопке с командой Back: раковина получает Back с источником Gesture, Click не поднимается (93); кивок на кнопке без команды: Click поднимается, раковина пуста (115) |
| GestureInputPagingTests.cs:35, 49, 63-65 | Листание у края: PageNext/PagePrev с источником Gesture (35, 49); в Debug ничего (63, Setup(UiMode.Debug) 65) |
| GestureSideArmFootInputTests.cs:90-101, 219, 238, 260, 296, 313, 333, 348, 378, 402, 421 | Setup(mode); вторая рука без цели: Confirm в Game (219), с целью: Activated и Click, без Confirm (260); нога правая Confirm (296), с целью Activated (348), левая Cancel (333, 378); DebugMode_NoCommands_InputLinesFromController (402, Setup(UiMode.Debug) 404); Dispose (421) |
| ConfirmMethodsMaskTests.cs:195, 280, 315, 350, 388 | Подсчёт срабатываний controller.Activated при разных способах подтверждения |
| GestureHoldTests.cs:166, 212, 240, 280, 306, 335 | Удержание: Activated один раз, повтор после ухода и возврата курсора |
| GestureHeadWithoutHandTests.cs:38 | Кивок без руки в кадре доходит до Activated |
| UserInputTests.cs:185 | InputOptions.Mode == UiMode.Game доезжает до input.Options |
| AttemptFeatureTests.cs:478, 494, 501 | host.UiModeValue = Game/Debug: ветки AttemptFeature по оформлению |
| AttemptPlaybackTests.cs:321 | Заглушка хоста с UiMode = Debug |
| MainWindowFlowWiringTests.cs:311-321, 323-339 | Клик по кнопке шапки ведёт на соседний экран (317); жестовый путь: прямой вызов window.gestureInput.Activated(backButton) на «Настройках» ведёт в меню (335) |

## Выводы

1. Заградительный клапан жеста один и живёт в переходнике: все команды жеста подаются только при UiMode.Game (Input/GestureInput.cs:47, 60, 75, 100, 118, 138); UserInput проверок режима не имеет (Input/UserInput.cs:30-85), тот же клапан у голоса (Input/VoiceInput.cs:58), у мыши его сознательно нет (Input/PointerInput.cs:5-6).
2. Сегодня жест нажимает кнопку в отладке мостом контроллера: Activate поднимает Click или зовёт Gesture.Action до всякой проверки режима (GestureController.cs:757-770), а GestureInput.Activated выходит рано (75-84).
3. Если кнопки получат FlowDecl.Kind, а GestureInput останется как есть: Activate завершится на 758-761, то есть ни команды (режим не Game), ни Click: в отладочном оформлении жест по таким кнопкам молча перестанет работать; это вопрос 1 владельцу, решено по умолчанию «ничего не делает» (specs/player/trial-architecture.md:343, К3).
4. В игровом оформлении путь меняется с обработчика Click на строку таблицы; пока строки семейств не добавлены (задачи d…h), координатор отвечает «строки нет: команда ничего не делает» (Flow/FlowCoordinator.cs:120-124), и кнопки до игры, нажимаемые кивком в регрессии pregame (запуск с --ui game, knowledge/zettel/general-working-rules.md:124), перестанут нажиматься до появления строк.
5. Регрессии, жмущие кнопки подъёмом ClickEvent (CatalogBrowseRegression.cs:87, 126, 321; Shots/GameShots.cs:234), начнут кормить и PointerInput (handledEventsToo, без проверки режима, Input/PointerInput.cs:29, 39-49): при живом собственном обработчике Click действие исполнится дважды, риск прямо назван в задаче b (specs/player/trial-architecture.md:339).
6. Строка журнала «activate» останется (окно подписано на Activated, MainWindow.cs:1647; MainWindow.Input.cs:654-656), но без действия; строки flow изменятся (нажатие жестом теперь Press/Back в таблице, FlowCoordinator.cs:157-166), базели регрессий перезаписываются в задаче z (specs/player/trial-architecture.md:342).
7. Кивок и покачивание на экранах-вопросах (AnswerHead через Confirm/Cancel и мосты LegacyHeadYes/No) от перевода кнопок не зависят, но в Debug по-прежнему молчат (MainWindow.Input.cs:435-451, 492-503; Input/GestureInput.cs:60).
