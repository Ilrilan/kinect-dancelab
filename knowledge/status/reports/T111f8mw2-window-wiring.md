# T111f8mw2: главный файл окна, шаг 2 (сборка вида, подписки экранов, общий вход команд)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/mw2-wiring (ветка mw2-wiring)
Отчёт: три секции в конце (Сделано, Неверно или неточно, Пропущено).

## План
1. Замер LOC и чтение MainWindow.cs
2. WindowViewParts.cs (Startup): куски конструктора «сборка» и «подписки экранов»
3. WindowCommandInput.cs (Startup): кусок «общий вход команд»
4. Правки конструктора MainWindow.cs, открытие закрытых членов
5. dead_fwd2, самопроверка отступов, copy_check

## Факты по ходу
- MainWindow.cs: 595 строк кода (locfile), 1124 строки файла.
- Конструктор: строки 756-1017. Кусок A «сборка вида» 861-912; кусок C «общий вход команд» 914-982; кусок B «подписки игрового экрана и финала, --mode scene, строка состояния» 984-1011; после B остаются 1012-1016 (PreviewKeyDown, timer, Closing, Loaded).
- Readonly-поля куска A: final, sensorPanel, duoScreen, hudShell. Readonly-поля куска C: inputOptions, machine, actions, guards, stepReaders, coordinator, userInput, pointerInput, voiceInput, keyboardInput. Для них присваивание остаётся в конструкторе, значение строит метод Make*(window).
- Дополнительно readonly оказались attemptFlow (MainWindow.Play.cs:46), preGameFlow (MainWindow.Solver.cs:73), gestureInput (MainWindow.Input.cs:858), voice (MainWindow.Input.cs:850): для них тоже Make* в конструкторе; сами поля не открывал (присваивание только в конструкторе).

## Ход работ
- Созданы Startup/WindowViewParts.cs (76 строк кода) и Startup/WindowCommandInput.cs (122 строки кода). Куски перенесены слово в слово, обращения через window.; порядок строк конструктора сохранён (A 861-912, C 914-982, B 984-1011).
- Конструктор: кусок A заменён 7 строками (BuildVideo, MakeFinal, MakeSensorPanel, MakeDuoScreen, BuildMainArea, MakeHudShell, FinishBuild); кусок C 19 строками (Make* входных частей и WireFlows, WireActions, WireVoiceHandlers, WireProfiles; preGame.VoiceToggled осталась строкой в конструкторе); кусок B одной строкой (SubscribeScreens, включая --mode scene и SetStatus("Загрузка...")).
- Открыто internal 29 членов окна с пометкой (T111f8mw2): в MainWindow.cs Text, RingIdle (static), modeBox, sceneView, playButton, restartButton, attemptButton, finalRetryButton, finalCloseButton, videoZoom, videoPan, secondViewBorder, secondViewLabel, mainArea, hud (WindowViewParts); в MainWindow.Input.cs ReadFlowState, RegisterFlowActions, RegisterFlowGuards, OnGestureActivated, OnVoiceStatusChanged, LegacyVoiceCommand; в MainWindow.Flow.Misc.cs SubscribeMiscTutorialFlow, SubscribeMiscSettingsFlow; в MainWindow.Flow.Scene.cs SubscribeSceneCheckFlow, SubscribeSceneParamsFlow, SubscribeSceneSetupFlow; в MainWindow.Flow.Record.cs SubscribeRecordFlow, SubscribeRecordPreviewFlow; в MainWindow.Flow.Profiles.cs SubscribeProfilesFlow, SubscribeProfilesEditFlow, SubscribeProfilesHistoryFlow; в MainWindow.Flow.Login.cs SubscribeLoginFlow, SubscribeLoginDuoFlow; в MainWindow.Settings.cs ApplyPlayArea (WindowViewParts); в MainWindow.Advisor.cs AdvisorDebug (WindowCommandInput).
- Размеры: MainWindow.cs 595 -> 521 строк кода (-74); WindowViewParts.cs 76; WindowCommandInput.cs 122.
- Самопроверка отступов (wsonly): MainWindow.cs 0; Input 0; Flow.Misc 0; Flow.Scene 0; Flow.Record 0; Flow.Profiles 0; Flow.Login 0; Settings 0; Advisor 0.
- dead_fwd2: unused 3, все до задачи и вне области (MainWindow.Input.cs:171 UpdatePauseEdgePager; PreGameChrome.Card.cs:188,190): не удалял.
- Тесты с новыми фактами не требуются (частный бриф, п. 6); регрессии с окном гоняют copy_check.

## Сделано
- Тип WindowViewParts, internal static class, файл tools/player_trial/Startup/WindowViewParts.cs (76 строк кода): BuildVideo (строки 861-893 конструктора слово в слово), MakeFinal, MakeSensorPanel, MakeDuoScreen, MakeHudShell (значения readonly-полей, присваивания остались в конструкторе), BuildMainArea (905-907), FinishBuild (911-912), SubscribeScreens (984-1011: подписки игрового экрана и финала, --mode scene, SetStatus("Загрузка...")).
- Тип WindowCommandInput, internal static class, файл tools/player_trial/Startup/WindowCommandInput.cs (122 строки кода): MakeInputOptions, MakeMachine, MakeActions, MakeGuards, MakeStepReaders, MakeCoordinator, MakeUserInput, MakeAttemptFlow, MakePreGameFlow, MakeGestureInput, MakePointerInput, MakeKeyboardInput, MakeVoice, MakeVoiceInput (readonly-поля) и WireFlows (939-945), WireActions (950-954), WireVoiceHandlers (958-963), WireProfiles (966-982).
- Порядок строк конструктора сохранён, вызовы стоят на местах бывших кусков; строки 1012-1016 (PreviewKeyDown, timer, Closing, Loaded) остались на месте.
- Открыто internal 30 членов окна (список в разделе «Ход работ», плюс hudShell в MainWindow.cs после исправления CS0122).
- Таблица размеров (locfile, строки кода): MainWindow.cs 595 -> 521 (-74); Startup/WindowViewParts.cs 76 (новый); Startup/WindowCommandInput.cs 122 (новый); 9 частичных файлов MainWindow*.cs +1 строка на открытый член.
- Тесты: числа проекта прежние. Проверка copy_check: build exit 0, test exit 0, четыре строки Passed!: Core 1085 passed / 2 skipped, Capture 93/0, Voice 22/1, View 2420/0.
- Самопроверка отступов: wsonly 0 у всех девяти изменённых файлов (MainWindow.cs: pairs 166, same 7, wsonly 0, differs 43, unpaired 116; Input 6/0/0; Flow.Misc 2/0/0; Flow.Scene 3/0/0; Flow.Record 2/0/0; Flow.Profiles 3/0/0; Flow.Login 2/0/0; Settings 1/0/0; Advisor 1/0/0).
- Таблица «строки конструктора: уехали или остались»: 861-912 (30 строк кода) уехали, осталось 7 вызовов; 914-982 (52) уехали, осталось 19; 984-1011 (14) уехал, осталась 1.

## Неверно или неточно
- Ожидалось сокращение MainWindow.cs на 85-105 строк кода, фактически на 74: 18 полей кусков оказались readonly (final, sensorPanel, duoScreen, hudShell, inputOptions, machine, actions, guards, stepReaders, coordinator, userInput, pointerInput, voiceInput, keyboardInput, attemptFlow, preGameFlow, gestureInput, voice), и каждое держит в конструкторе строку присваивания со значением от Make* (частный бриф, п. 3).
- Обращение к статическим членам через window. невозможно (CS0176): Text, RingIdle и RepoRoot переведены на MainWindow.Text / MainWindow.RingIdle / MainWindow.RepoRoot().
- Первая сборка упала на четырёх ошибках (CS0176 x3, CS0122 hudShell); после правок сборка и тесты зелёные. hudShell открыт internal, стал 30-м членом в списке.
- dead_fwd2: unused 3 (MainWindow.Input.cs:171 UpdatePauseEdgePager; PreGameChrome.Card.cs:188,190): существовали до задачи, лежат вне разрешённых файлов брифа, не удалялись.

## Пропущено
- Нет.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка mw2): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2420 (2340 факта и 80 строк проверок с данными; новых фактов нет, тесты задача не трогала), отказов 0.
- Прочитаны целиком `WindowViewParts.cs` и `WindowCommandInput.cs`; конструктор нового `MainWindow.cs` прочитан на всём протяжении и сверен по порядку строк со старым (строки 755-905 нового против 755-1016 старого): порядок выполнения прежний, строка в строку.
- Сверка строк (split_norm.cjs): 44 строки старого файла, которых нет в новых, это 16 объявлений (открыты `internal` с пометкой), 18 присваиваний полям только для чтения (значение теперь строит метод типа) и 10 строк регистраций (уехали в методы подписок). Сверка отступов (pairs_norm.cjs) по девяти файлам: 0 пар, изменившихся только пробелами; в восьми частях окна правки только сменой модификатора в 20 строках.
- Открытых членов по диффу 36 (в коротком итоге исполнителя названо 30; по отчёту и диффу сходится 36).
- Ожидание 85-105 строк короче: факт 74 (595 стало 521). Причина названа исполнителем верно: у 18 полей модификатор только для чтения, присваивание остаётся в конструкторе.
- Размеры новых файлов в норме: 76 и 122 строки кода.
- Замечание для архитектурного критика: 18 одноразовых методов `Make*`, у части из них параметр окна не используется; главный файл окна после задачи 521 строка кода, следующие шаги цепочки выносят держатели состояния.
- Расход: один исполнитель, 64 вызова, около 1,80 миллиона токенов.
