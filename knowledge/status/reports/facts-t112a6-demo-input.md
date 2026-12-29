# T112a6: факты о суррогатах регрессий в IAttemptDemoInput

Статус: готово

## Факты

### Вопрос 1: интерфейс IAttemptDemoInput

Файл tools/player/Attempt/IAttemptDemoInput.cs (10 строк кода, 21 строка всего) содержит один интерфейс internal interface IAttemptDemoInput (строка 15, namespace DanceLab.Player) ровно с тремя членами, все только для чтения: StopPoseDemoFrame типа CanonicalFrame? (строка 17), StartGateDemoFrame типа CanonicalFrame? (строка 18), StartGateSessionDemo типа bool (строка 19). Других членов в интерфейсе нет. Шапка файла (строки 1-6) называет контракт узким контрактом чтения суррогатов регрессий и снимков (T111f8sl37): состояние проверок живёт в Regression/, пишут водители регрессий и снимки через свойства окна, фича попытки читает только здесь; члены сняты с IAttemptHost.

Реализации, три штуки:

- Окно, MainWindow.Play.cs:240-242: все три члена реализованы явной реализацией интерфейса, каждый возвращает одноимённое внутреннее поле окна: stopPoseDemoFrame, startGateDemoFrame, startGateSessionDemo. Поля объявлены в MainWindow.cs:234-240 с пометкой internal и комментариями о потребителях: stopPoseDemoFrame нужен Regression/UiStopPosePauseRegression и UiPauseContinueRegression (T111f8sr), startGateDemoFrame и startGateSessionDemo нужны Regression/UiStartGateRegression.cs (T111f8sr). Окно отдаёт контракт фиче членом IAttemptHost.DemoInput => this (MainWindow.Play.cs:239).
- AttemptOpsHost, AttemptOpsHost.cs:142 (StopPoseDemoFrame на поверхности IAttemptStopPoseHost), :163 и :164 (StartGateDemoFrame и StartGateSessionDemo на поверхности IAttemptStartGateHost): каждый член одной строкой читает значение из demoInput и отдаёт его узкой поверхности соответствующей сущности (правило 9 шаблона выноса, T111f8af1 и T111f8af2, комментарии :133-134 и :152-154). Поле demoInput объявлено в AttemptOpsHost.cs:49 как readonly IAttemptDemoInput с комментарием «суррогаты регрессий и снимков: чтение через узкий контракт», приходит параметром конструктора (строка 70) и запоминается (строка 81).
- Заглушка тестов StubAttemptHost, StubAttemptHost.cs:94-96: три члена реализованы свойствами с геттером и сеттером над публичными полями StopPoseDemoFrameValue, StartGateDemoFrameValue, StartGateSessionDemoValue (строки 32-33).

### Вопрос 2: зовущие в tools/player

- StopPoseDemoFrame читает AttemptStopPoseOps.cs:105 в методе UpdateStopPoseTick: значение host.StopPoseDemoFrame передаётся четвёртым аргументом в stopPose.Update наблюдателя StopPoseWatcher, это синтетический кадр вместо кадров игроков, когда сенсора нет.
- StartGateDemoFrame читают два метода AttemptStartGateOps: StartGateWanted (строка 68, член входит в условие host.Session != null || host.StartGateSessionDemo || host.StartGateDemoFrame != null, то есть включает ожидание начальной позы без сенсора) и UpdateStartGateTick (строка 97 сохраняет значение в demo, строки 104 и 110 подставляют его вместо кадра игрока: demo ?? DuoPlayers[i].LastFrame и demo ?? SoloBody.LastFrame).
- StartGateSessionDemo читает только StartGateWanted (AttemptStartGateOps.cs:68); другого чтения по tools/player grep не нашёл.
- Транзит, а не потребление: AttemptOpsHost.cs:142, 163, 164 читают те же члены у demoInput ради поверхностей IAttemptStopPoseHost и IAttemptStartGateHost. AttemptFeature.cs:443-444 упоминает оба start-gate члена только в комментарии к StartGateWanted.

Файлы регрессий члены интерфейса не зовут: grep по трём именам в PascalCase по tools/player даёт ноль вхождений в папке Regression. Водители пишут внутренние поля окна напрямую: stopPoseDemoFrame пишут DuoNoVideoRegression.cs:214, 230; UiCountdownRestartRegression.cs:77, 90; UiPauseContinueRegression.cs:69, 74, 89, 95, 110; UiPauseVoiceViewsRegression.cs:93, 99; UiPreviewStopRegression.cs:60, 66; UiStopPosePauseRegression.cs:51, 62, 79, 99, 111. startGateDemoFrame и startGateSessionDemo пишет UiStartGateRegression.cs:56, 57, 71, 84, 129, 146, 166, 175, 176. Помимо регрессий поля пишут снимки Shots/GameScreenShots.cs:239-240 (startGateSessionDemo и startGateDemoFrame) и стартовый сценарий Startup/WindowStartupDirect.cs:26 (stopPoseDemoFrame = StopPoseDemo.Pose()).

### Вопрос 3: зовущие в тестах

Заглушка tests/DanceLab.View.Tests/StubAttemptHost.cs: записывающая заглушка окна (комментарий :16-18), реализует IAttemptHost и IAttemptDemoInput одновременно (строка 18); три суррогата держит как поля-значения (строки 32-33) и открывает свойствами с сеттером (строки 94-96), поэтому тесты пишут их присваиванием, а фича читает через DemoInput => this (строка 97). Остальные члены заглушки возвращают простые поля или добавляют вызовы в список Calls.

Тесты, что пишут и что проверяют:

- AttemptFeatureTests.DemoInput.cs, три факта: DemoInputContract_NodeSurfaceLostDemoMembers (строки 16-28) отражением проверяет, что IAttemptHost не объявляет три члена (Assert.Null, строки 19-21), IAttemptDemoInput объявляет (23-26), StartGateSessionDemo только для чтения (CanWrite false, строка 27); DemoInputContract_ImplementedOverHostProperties (32-46) проверяет, что записанное заглушке свойствами видно через host.DemoInput без потерь; DemoInputContract_FeatureReadsSurrogatesViaContract (50-62) проверяет, что feature.StartGateWanted() реагирует на StartGateSessionDemo и StartGateDemoFrame.
- AttemptFeatureTests.StartGate.cs: факт StartGateWanted_SessionSurrogate (строки 30-31), пишет host.StartGateSessionDemo и host.StartGateDemoFrame (36-39).
- AttemptStartGateOpsTests.cs: заглушка с полями StartGateDemoFrameValue и StartGateSessionDemoValue (29-30) и свойствами (40-41); факты: Tick_GateOff_NoViewCalls_NoEvent (66, пишет кадр 71), Tick_NoPose_NoEvent_HintShown_ProgressZero (82, пишет 102), Tick_PoseHeld_ShowsProgress_EmitsStartPoseHeld (122, пишет 126), StartGateWanted_SessionSurrogates (144, пишет 149-152).
- AttemptStopPoseOpsTests.cs: поле StopPoseDemoFrameValue (25) и свойство (40); факты: Tick_PoseHeld_ShowsHold_EmitsStopPoseFired (80, пишет 85), ResetTrackers_ClearsState_HidesIndicator (102, пишет 107).
- AttemptEventTests.cs: StartGateHeld_EmitsStartPoseHeld_FeatureDoesNotStartCountdown (56, пишет StartGateDemoFrameValue 62 и StartGateSessionDemoValue 64), CountdownRestart_ExitsGateHidesHint_StartsFullCountdown (84, пишет 89), StopPoseTick_Fired_EmitsStopPoseFired_FeatureDoesNotPause (108, пишет StopPoseDemoFrameValue 114).
- AttemptProgramStepTests.cs: StartAttempt_WithGate_NotesProgramTransitionToWaitStartPose (141, пишет StartGateSessionDemoValue 147).
- AttemptStepTests.cs: RestartFromZero_DoesNotWriteStep (128, пишет StartGateSessionDemoValue 87).

### Вопрос 4: отчёт архитектурного критика

knowledge/status/reports/arch-critic-t109.md (66 строк):

- Вердикт (строка 3) среди замечаний называет «открытые пункты предыдущих разборов (T111f7i, суррогаты регрессий)».
- Раздел «Открытое из предыдущих разборов», пункт 2 (строка 40): «Суррогаты регрессий в рабочей поверхности (arch-critic-attempt-feature-wave2.md, замечание 8; волна 3, вопрос 4): StopPoseDemoFrame, StartGateDemoFrame, StartGateSessionDemo остаются членами IAttemptDemoInput (Attempt/IAttemptDemoInput.cs:17-19, реализация MainWindow.Play.cs:240-242); задача-владелец и срок не названы. Осталось открытым.»
- Раздел «Предлагаемые задачи», задача 6 (строка 54): «Суррогаты регрессий из рабочей поверхности (открытое 2): Attempt/IAttemptDemoInput.cs:17-19, MainWindow.Play.cs:240-242; демо-вход передавать только водителям проверок или завести задачу-владельца. Цена: малая-средняя. Риск: низкий.» Вместо суррогатов в рабочей поверхности критик предлагает передавать демо-вход только водителям проверок либо завести задачу-владельца.

### Вопрос 5: интерфейсы папки tools/player/Attempt

Десять интерфейсов: IAttemptActions (IAttemptActions.cs:12), узкая поверхность фичи хода танца для чужих фич и окна, действия по попытке и носителю; IAttemptBody (IAttemptBody.cs:11), личное состояние человека, закрытый вложенный тип окна: последний кадр, калибровка тела, признак попытки в ходу; IAttemptClock (IAttemptClock.cs:9), часы трека окна: смена скорости без скачка времени и сброс; IAttemptDemoInput (IAttemptDemoInput.cs:15), суррогаты сенсора и сессии для регрессий и снимков, только чтение; IAttemptDuoRun (IAttemptDuoRun.cs:10), игрок пары, закрытый вложенный тип окна; IAttemptFlow (IAttemptFlow.cs:15), поверхность хода фичи попытки: события в автомат, текущий шаг ступени Play, программный переход; IAttemptHost (IAttemptHost.cs:15), широкая поверхность окна на время переноса (шаблон выноса, п. 3), после T111f8sl37 не содержит трёх суррогатов и отдаёт их через член DemoInput; IAttemptView (IAttemptView.cs:10), поверхность показа хода танца: подсказка паузы, меню паузы, экраны ракурсов; IPlaybackOwner (IPlaybackOwner.cs:10), узкая поверхность владельца фичи для AttemptPlayback; IRestartOwner (IRestartOwner.cs:15), узкая поверхность владельца для RestartMedia и AttemptRestart.

Интерфейса для регрессий среди десяти нет: ни один не адресует водителей проверок, они пишут поля окна напрямую без интерфейса (MainWindow.cs:234-240 с пометками internal: Regression/...). Ближайшая по духу поверхность окна для водителей это IGameChecks (комментарий MainWindow.Play.cs:245-249: «Поверхность проверок IGameChecks (T111f5a2): записи состояния хода танца от водителей проверок и снимков»), но она про записи состояния хода танца и объявлена вне папки Attempt.
### Вопрос 6: строки кода (node .pm/locfile.cjs, первое число)

tools/player/Attempt/IAttemptDemoInput.cs 10; tools/player/Features/AttemptOpsHost.cs 158; tools/player/Features/AttemptFeature.cs 176; tools/player/Features/AttemptStartGateOps.cs 77; tools/player/Features/AttemptStopPoseOps.cs 96; tools/player/MainWindow.Play.cs 154; tests/DanceLab.View.Tests/StubAttemptHost.cs 80; tests/DanceLab.View.Tests/AttemptStartGateOpsTests.cs 120.

## Не подтвердил

- Строку 445 спеки specs/player/architecture.md подтвердил только по началу строки: это список задач T112a-T112h по разбору критика со ссылкой на arch-critic-t109.md и решениями ведущего 29.12.2026; упоминание T112a6 внутри строки не выписывал, строка очень длинная.
- Место объявления IGameChecks не искал: бриф спрашивает про папку Attempt и «рядом», точное место поверхности проверок в области не названо.
- Сборку, тесты и окно не запускал (запрет брифа): поведение кода не проверялось, сверялось устройство кода.

## Заметки

- Контракт IAttemptDemoInput уже только для чтения, и это фиксируется тестом (AttemptFeatureTests.DemoInput.cs:27, CanWrite false), поэтому снятие трёх членов с рабочей поверхности затронет в первую очередь чтение фичей: AttemptStartGateOps.cs:68 и 97 через поверхность IAttemptStartGateHost, AttemptStopPoseOps.cs:105 через IAttemptStopPoseHost, плюс транзит AttemptOpsHost.cs:142, 163, 164 и сами декларации этих членов на IAttemptStartGateHost (AttemptStartGateOps.cs:37, 39) и IAttemptStopPoseHost (AttemptStopPoseOps.cs:36).
- Писатели от интерфейса не зависят: водители регрессий, снимки и стартовый сценарий пишут поля окна (MainWindow.cs:234-240, Regression/, Shots/GameScreenShots.cs:239-240, Startup/WindowStartupDirect.cs:26), их правка при переносе суррогатов сводится к смене места записи, если рабочая поверхность уйдёт.
- Вариант «интерфейса для регрессий» в папке Attempt отсутствует, поэтому направление задачи 6 критика («демо-вход передавать только водителям проверок») требует либо новой узкой поверхности, либо записи в спеке, деталей критик не даёт.
