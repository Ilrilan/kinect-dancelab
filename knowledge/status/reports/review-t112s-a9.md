# Ревью T112s-a9 (первый контур): время из тика окна, часть 4 (D2)

Копия C:/work/dancelab-wt/t112sa9, диапазон main..t112sa9: один коммит cd3e2851, 46 файлов
(33 tools/player, 12 tests/DanceLab.View.Tests, отчёт задачи). Сборку и тесты не запускал (по брифу).

Вердикт: блокирующее есть, 2 замечания. Два класса в продукции остаются на системных часах:
окно принимает их через параметр, но себе не оставляет (LoginFeature), либо часы им никто не передаёт
(GhostUserAnchor). Остальное по вопросам 1-6 подтверждается, замечания уровнем ниже.
(Актуальное состояние после правок 8209186c и 2bf6cff2 и после перебазирований см. в разделах
«Дополнение», «Проверка после перебазирования» и «Финальная проверка» ниже.)

## Блокирует

1. LoginFeature не получает часы окна для собственного чтения. Окно часы передаёт:
   tools/player/MainWindow.Login.cs:41 `new LoginFeature(this, preGame, journal, () => Profiles, sceneCheckFeature, preGameFlow, Clock)`.
   Конструктор раздаёт их только шагу входа: tools/player/Features/LoginFeature.cs:73
   `entry.Clock = clock ?? SystemClock.Instance;`. Свойство самой фичи остаётся на умолчании:
   LoginFeature.cs:58 `internal IClock Clock { get; set; } = SystemClock.Instance;`, а читается в
   LoginFeature.cs:313-315 (`EnterAs`): `var updated = profile.WithLastUsed(Clock.UtcNow);`.
   Штамп «профиль использован» в продукции идёт от системных часов, а не от часов окна.
   Для сравнения ProfilesFeature.cs:59 и TutorialFeature.cs:77 делают `Clock = clock ?? SystemClock.Instance;`.
   Замечание ревью a6 (review-t112s-a6.md:23, список из 12 свойств, куда входит LoginFeature.cs)
   для этого класса не закрыто. Теста на проводку нет. Поправка: в конструкторе присвоить Clock и
   шагу входа давать уже его.

2. GhostUserAnchor в игре остаётся на умолчании SystemClock.Instance, комментарии утверждают обратное.
   Свойство: tools/player/GhostUserAnchor.cs:24 `internal IClock Clock { get; set; } = SystemClock.Instance;`,
   чтение GhostUserAnchor.cs:40 `var now = Clock.UtcNow;`. Единственная продукционная точка присваивания:
   tools/player/GhostCanvas.cs:125 `internal IClock AnchorClock` (GhostCanvas.cs:128 `set => userAnchor.Clock = value;`).
   Grep `AnchorClock|AnchorUtcNow` по tools/player и tests: в продукции только объявление GhostCanvas.cs:125,
   присваивают одни тесты (GhostCanvasRootTests.cs:55, GhostCanvasAnchorResetTests.Helpers.cs:39).
   Экземпляры GhostCanvas в продукции (DuoScreenView.cs:30-31, поле якоря GhostCanvas.cs:122) часы не получают.
   Комментарии GhostUserAnchor.cs:9 «(IClock) подставляются для безоконных тестов, в игре окно передаёт часы
   окна (T112s-a9)» и GhostCanvas.cs:124 («Часы для перерыва якоря (T110j, T112s-a9): тесты подставляют свои»,
   дальше утверждается, что в игре часы окна) коду не соответствуют. Исполнитель считает это свойство среди
   27 проведённых (отчёт T112s-a9.md:16-17). Поведение в игре сегодня не меняется: умолчание окна и якоря
   один и тот же SystemClock.Instance. Нарушен контракт «одно устройство часов по всем местам», подмена
   через окно до якоря не доходит. Поправка: в конструкторе окна задать AnchorClock каждого холста.

## Стоит поправить

3. Тесты трёх мест пункта 2 проверяют вызываемого, а не вызывающего. ClockTestsD2.cs:52
   `Assert.Equal("нога: калибрую 2 с", HudTexts.LegLine(Inv, false, true, cal, clock));`,
   :74 `RestartMedia.FromZero(owner, media, media2, speedMedia, stoppedAtZero: false, clock);`,
   :91 `UserBodyStep.Step(() => track, body, 1.0, pose, LegLengths(), null, 1000, 0.8, paused: false, score: false,`:
   подставные часы подаются прямо в вызываемый метод. Проводка на местах вызова (AttemptHudOps.cs:127,
   AttemptRestart.cs:266, AttemptLiveRun.cs:175) тестом не покрыта: убрать там аргумент Clock, и все
   тесты останутся зелёными. Summary ClockTestsD2.cs:57-58 «(AttemptRestart получает часы окна и передаёт
   их дальше)» утверждает то, чего тест не делает.

4. Комментарий LocalStamp неполный. Clock.cs:38-41 перечисляет потребителей «(T112s-a7/a8, части B1 и B2):
   AdvisorCheck ..., DemoHistory ..., SessionJournal ..., SessionRecorder ..., NextUpAdvisor ...». Grep
   `LocalStamp\.` по tools/player вне Regression даёт ещё tools/player/RegressionLog.cs:50 и :76
   (`LocalStamp.Text(Clock.UtcNow, "HH:mm:ss.fff")`), файл продукционный, лежит в корне tools/player.

5. Чужой summary над тестом ворот. ClockTestsD2.cs:106-108: «Сторож не проверяется подставными часами:
   путь к строкам attemptDeadSince требует живой сессии сенсора с Elapsed за стартовым грейсом (20 с),
   без окна такой сеанс не собирается; место записано в отчёт как непроверяемое здесь.» Стоит над
   AttemptStartGateOps_FakeClock_HoldFromClock (:110), тело которого сторожа не касается.

6. Старое имя в комментарии теста, файл в дифф не входил: tests/DanceLab.View.Tests/GhostCanvasAnchorResetTests.Break.cs:16
   «Время подставляется через GhostCanvas.AnchorUtcNow», такого члена больше нет.

## Заметки

7. FixedUtc = `new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc)` (ClockTestsD2.cs:23) совпадает с датой
   задачи. Для LegLine (целые секунды от T-2 с) ложное прохождение возможно только в ту же секунду
   12:00:00 UTC этого дня; остальные сравнения точных моментов и интервалов от системных часов не зависят.
   Надёжно, но момент «далёк от системного», как в ClockTests.B1.cs, было бы чище.

8. Три класса с именем FakeClock в тестовом проекте: общая FakeClock.cs:11 (IClock) и две вложенных
   private подкладки журнальных секунд `Func<double> Seconds` (GestureControllerJournalTests.cs:56,
   SessionJournalTests.Helpers.cs:16). Часами IClock они не являются, оговорены в FakeClock.cs:8-10.
   Дублирования устройства нет, осталось только имя.

9. AdvisorCheck (консольный режим, Program.cs:46) создаёт клиента без часов: AdvisorCheck.cs:54
   `var client = new AdvisorClient(root, msg => log("[debug] " + msg));`. Окна там нет, умолчание уместно.

10. Подмена window.Clock после конструктора доходит только до ленивых фич (читают Clock при первом
    обращении). Четыре службы, получившие часы в конструкторе (MainWindow.cs:270-273: sessionRecord,
    sensorSession, solver, tracker), сохранят прежние часы. Тесты окна не смотрел.

11. 27-е свойство RegressionLog.cs:21 создаётся только сценариями Regression (например
    Regression/E2eRegression.cs:30), окном не проводятся; это согласуется с Clock.cs:9 о том, что
    Regression часам игры не подчиняется. В отчёте исполнителя (T112s-a9.md:114) «30 файлов продукции»,
    в коммите 33. Отдельного коммита отчёта в диапазоне нет, отчёт уже внутри cd3e2851.

## Ответы по вопросам 1-6

1. Grep `IClock Clock` по tools/player даёт 27 свойств (26 в файлах вне папки Regression плюс
   RegressionLog.cs:21). Откуда часы:
   - корень: MainWindow.Journal.cs:40 (свойство Clock окна);
   - параметр конструктора фичи, окно передаёт Clock: HistoryFeature.cs:44 (HistoryFeature.cs:57,
     окно MainWindow.Advisor.cs:20), LoginFeature.cs:58 (не присвоено, см. блок 1),
     ProfilesFeature.cs:71 (ProfilesFeature.cs:59, окно MainWindow.Profiles.cs:18-19),
     TutorialFeature.cs:228 (TutorialFeature.cs:77, окно MainWindow.Tutorial.cs:22-24),
     SensorSessionController.cs:32 (MainWindow.cs:271);
   - присваивание подчинённым внутри создателя: AdvisorServer.cs:168 (AdvisorClient.cs:56, окно
     WindowCommandInput.cs:150), GhostUserAnchor.cs:24 (в продукции никто, см. блок 2),
     TrackClock.cs:68 (MainWindow.Startup.cs:265), VoicePhraseWindow.cs:13 (VoiceController.cs:35,
     окно WindowCommandInput.cs:114), AttemptRestart.cs:40 (AttemptParts.cs:144),
     AttemptLiveRun.cs:57 (AttemptParts.cs:145), AttemptHudOps.cs:52 (AttemptParts.cs:146),
     AttemptSessionWatchdog.cs:31 (SensorSessionController.cs:37), AttemptStartGateOps.cs:53
     (AttemptParts.cs:143), AttemptStopPoseOps.cs:66 (AttemptParts.cs:142), LoginEntryStep.cs:36
     (LoginFeature.cs:73), NextUpAdvisor.cs:51 (HistoryFeature.cs:57), PreviewFlow.cs:129
     (MediaFeature.cs:45), SceneCheckFinish.cs:47 (SceneCheckFeature.cs:76),
     SceneSetupRoundSteps.cs:36 (SceneSetupFeature.cs:73), SpeedSoundController.cs:29
     (MediaFeature.cs:47), TutorialStepTicker.cs:53 (TutorialFeature.cs:91); цепочка AttemptParts:
     параметр AttemptFeature.cs:88, передача AttemptFeature.cs:96, окно MainWindow.Play.cs:83;
   - присваивание окном в конструкторе: CaptureGestureTracker.cs:50 (MainWindow.cs:273),
     SceneSetupSolver.cs:202 (MainWindow.cs:272), SessionRecorder.cs:30 (MainWindow.cs:270);
   - RegressionLog.cs:21: только сценарии Regression (заметка 11).
   Путь к умолчанию в продукции остался у двух классов: LoginFeature (блок 1) и GhostUserAnchor (блок 2).
   Других создателей перечисленных классов вне Regression нет (grep `new (...)(`): все окна и службы
   получают часы окна. Полей-инициализаторов, зависящих от sensorSession, нет.

2. Вызовы в продукции, по одному на место:
   - HudTexts.LegLine: tools/player/Features/AttemptHudOps.cs:127 `HudTexts.LegLine(inv, opts.NoSensor || session == null, seen, soloBody.Calibration, Clock);`,
     часы AttemptHudOps.Clock (AttemptParts.cs:146);
   - RestartMedia.FromZero: tools/player/Attempt/AttemptRestart.cs:266 `RestartMedia.FromZero(owner, media, media2, speedMedia, stoppedAtZero, Clock);`,
     часы AttemptRestart.Clock (AttemptParts.cs:144);
   - UserBodyStep.Step: tools/player/Features/AttemptLiveRun.cs:174-175 `..., ReferenceEquals(body, soloBody) ? FollowSoloCalibration : null, out userFrame, Clock);`,
     часы AttemptLiveRun.Clock (AttemptParts.cs:145).
   Все три доходят от window.Clock через MainWindow.Play.cs:83. Тесты с подставными часами есть на
   каждое место: ClockTestsD2.cs:52-54 (2 с и 3 с от момента T-2 с), :74-77 (оба штампа равны clock.UtcNow),
   :91-101 (0 с и 1 с окно не закрывают, 10 с закрывают). Слабость покрытия: см. пункт 3.

3. Интервалы из двух мест читают одно устройство:
   - запись tools/player/Features/SensorSessionController.cs:186 `created.Source.FrameReceived += t => host.LastSensorFrameUtc = Clock.UtcNow;`
     (часы контроллера из конструктора, MainWindow.cs:271), чтение tools/player/MainWindow.Journal.cs:110
     `var nowUtc = Clock.UtcNow;` (часы окна);
   - запись tools/player/Features/AttemptLiveRun.cs:154 `lastUserSeen = Clock.UtcNow;`, чтение
     tools/player/Features/AttemptHudOps.cs:85 `(Clock.UtcNow - lastUserSeen.Value).TotalSeconds <= 1.0`;
     обеим присвоен один opsClock (AttemptParts.cs:145-146);
   - запись tools/player/Attempt/RestartMedia.cs:87 `owner.SpeedSoundAppliedUtc = now;` (now от
     параметра, AttemptRestart.cs:266), чтение tools/player/Features/SpeedSoundController.cs:97
     `(Clock.UtcNow - host.SpeedSoundAppliedUtc).TotalSeconds > SpeedSoundOpenTimeoutSec`; оба от
     window.Clock (AttemptParts и MediaFeature.cs:47), оба владельца пишут в CarrierState.SpeedSoundAppliedUtc
     (AttemptOwnerHost.cs:91, MainWindow.Media.cs:84).
   Тестов на первую и третью пару нет (исполнитель заявил, причины не проверял).

4. tools/player/GhostUserAnchor.cs:24 делегат заменён на `internal IClock Clock`, вызов GhostUserAnchor.cs:40
   `Clock.UtcNow`; GhostCanvas.cs:125 `AnchorClock` вместо AnchorUtcNow. Подкладка часов якоря из
   GhostCanvasAnchorResetTests.Helpers.cs удалена, там и в GhostCanvasRootTests.cs:55, GhostUserAnchorTests.cs
   используется общая FakeClock (имена Utc, Now, AdvanceSec и момент по умолчанию сохранены в FakeClock.cs:19-40);
   ClockTests.FakeClock перенесена туда же. Дублирования IClock-подкладок нет; две одноимённые подкладки
   `Func<double> Seconds` (GestureControllerJournalTests.cs:56, SessionJournalTests.Helpers.cs:16) остались,
   часами IClock они не были (заметка 8).

5. Комментарии:
   - Clock.cs:4-9 и :22-23 верны: grep `DateTime\.(Utc)?Now|DateTimeOffset\.(Utc)?Now|DateTime\.Today`
     по tools/player вне папки Regression даёт одно чтение, Clock.cs:34 `public DateTime UtcNow => DateTime.UtcNow;`
     (остальные совпадения текст комментариев на :5, :6, :22);
   - LocalStamp (Clock.cs:36-41): неполный, нет RegressionLog.cs:50, :76 (пункт 4);
   - MainWindow.Journal.cs:37-40 верен: часы передаются фичам и службам при создании, строка gap
     читает их же (MainWindow.Journal.cs:110).

6. Тесты:
   - новые надёжны: моменты фиксированы, сравнения либо точные (штампы, тики: ClockTestsD2.cs:75-76, :128,
     SceneSetupSolverTests.cs:169, SessionRecorderTests.cs:56-58), либо интервальные, которые системные
     часы за время теста не наберут (ClockTestsD2.cs:91-101, :120-128); оговорка о дате в заметке 7;
   - ожидания старых тестов не менялись: ClockTests.B1.cs, HistoryFeatureTests.AppendAttempt.cs:68,
     NextUpAdvisorTests.cs:71 (только имя типа FakeClock), ClockTests.cs (класс вынесен),
     GhostUserAnchorTests.cs и GhostCanvasRootTests.cs (механизм подачи времени, значения те же),
     RestartOwnerStub.cs:24-25 (сеттеры стали запоминать значения);
   - отключений нет: в диффе tests и tools/player нет Skip, pragma, SuppressMessage, Ignore;
   - src и tools/player/Regression не тронуты: `git diff --stat de850a9e..t112sa9 -- src tools/player/Regression` пусто;
   - code_size из корня копии: «over 200 code lines: 0»;
   - в диапазоне один коммит cd3e2851, только файлы задачи, commit-msg*.txt нет.

## Не подтверждено

1. Сборка (0 ошибок, 0 предупреждений) и прогоны тестов (37 из 52, 15 падений средовые; SessionRecorderTests
   5 из 5): не запускал по брифу.
2. «Сценарии Regression читают системное время сами» (Clock.cs:9): папку Regression не читал, проверено
   только отсутствие прямых чтений вне её.
3. Причины отказа от тестов сторожа, таймаутов SpeedSoundController и LoginEntryStep (отчёт T112s-a9.md:99-110):
   строки не читал, оценку не даю.
4. Закрытие пунктов 1-6 и заметок 3-4 ревью a6 по одному: из review-t112s-a6.md читал только строки 23, 41,
   50-51, 60, 62 (grep).
5. Бриф задачи t112s-a9.md в первом круге не читал (прочитан при второй правке, см. раздел «Дополнение по правке 2bf6cff2»).
6. Присваивания `.Clock =` внутри Regression: смотрел первые 8 строк grep, там только создания RegressionLog.

Просмотрено: дифф main..t112sa9 целиком (46 файлов), фрагменты LoginFeature.cs, MainWindow.Journal.cs, RegressionLog.cs, specs/player/architecture.md:16,19,97, grep-фрагменты review-t112s-a6.md и отчёта T112s-a9.md; вызовов инструментов: 14

## Дополнение по правке 8209186c

Коммит 8209186c, 6 файлов: новый tests/DanceLab.View.Tests/ClockTestsWiring.cs (134 строки),
GhostCanvasAnchorResetTests.Break.cs, tools/player/Clock.cs, Features/LoginFeature.cs, MainWindow.cs,
отчёт задачи. src и tools/player/Regression не тронуты (`git diff --stat cd3e2851..t112sa9 -- src tools/player/Regression`
пусто); code_size из корня копии: «over 200 code lines: 0». Сборку и тесты не запускал, оценку тестов
делал по коду.

Вердикт по правке: блокирующее 1 снято. Блокирующее 2 снято частично: два холста окна со слоями
игроков второй сцены остались на умолчании. Новое блокирующее: один из трёх новых тестов проводки
не может пройти ни в какой среде, его падение не только средовое.

### Сняты ли блокирующие

1. Блокирующее 1 (LoginFeature) снято. tools/player/Features/LoginFeature.cs:73
   `entry.Clock = Clock = clock ?? SystemClock.Instance;`: часы окна попадают в свойство самой фичи,
   чтение LoginFeature.cs:315 `var updated = profile.WithLastUsed(Clock.UtcNow);` идёт от него. Окно
   передаёт часы по-прежнему (MainWindow.Login.cs:41). Теста на эту проводку правка не добавила (пункт 3 ниже).

2. Блокирующее 2 (GhostUserAnchor) снято частично. tools/player/MainWindow.cs:274-275
   `ghost.AnchorClock = Clock;` и `secondGhost.AnchorClock = Clock;`: главный холст и холст эталона
   второй сцены получают часы окна. Не получают два холста, которые окно создаёт само и которые
   показывают фигуры игроков вдвоём: MainWindow.cs:120-121
   `internal readonly GhostCanvas secondUserLeft = new GhostCanvas { ShowFloor = false, ShowLabels = false, ShowDirectionArrow = false, UserAtReferenceRoot = true, ReferenceOpacity = 0 };`
   и так же secondUserRight. Они получают кадры игроков: Features/DuoZoneRenderer.cs:25-26 «слои игроков
   второй сцены (S6, T109ze-b): тот же кадр и отклонения, что боковая зона», вызовы DuoZoneRenderer.cs:88-89
   `UpdateZoneSide(zoneGhostLeft, secondUserLeft, ...)` и `UpdateZoneSide(zoneGhostRight, secondUserRight, ...)`;
   каждый непустой кадр читает часы якоря (GhostCanvas.cs:166 `userAnchor.Observe(frame);`,
   GhostUserAnchor.cs:40 `var now = Clock.UtcNow;`). Холсты зон DuoScreenView.cs:30-31 правка тоже не
   проводит. Отчёт исполнителя («Правка по ревью», пункт 2) объясняет отказ только холстами внутри
   DuoScreenView и DuoZoneRenderer, холсты окна secondUserLeft и secondUserRight не называет. По тому же
   критерию, что и исходное замечание (контракт одного устройства часов), остаток блокирующий; правка
   две строки в конструкторе окна. Комментарии GhostUserAnchor.cs:9 и GhostCanvas.cs:124 («в игре окно
   передаёт часы окна») стали фактическими для ghost и secondGhost, для двух слоёв игроков нет.

### Новые замечания

Блокирует

1. Тест ClockTestsWiring.RestartFromZero_FakeClock_StampsFromRestartClock не может пройти ни в какой
   среде. Тест создаёт рестарт с пустыми вторым носителем и носителем звука скорости:
   tests/DanceLab.View.Tests/ClockTestsWiring.cs, строка создания (около :81)
   `var restart = new AttemptRestart(view, state, flags, carrier, media, null!, null!, timer, null, owner);`
   и тут же включает ветку звука скорости: `owner.MediaOk = true;`, `owner.VideoOk = false;`,
   `owner.SpeedSoundFile = "x.wav";`, `owner.SpeedSoundOpened = true;`. Путь: AttemptRestart.cs:266
   -> RestartMedia.FromZero: tools/player/Attempt/RestartMedia.cs:80
   `if (owner.SpeedSoundFile != null && owner.SpeedSoundOpened)` -> :84 `speedMedia.Close();` на null
   -> NullReferenceException до строки :87 `owner.SpeedSoundAppliedUtc = now;`. Ветка стоит вне условий
   stoppedAtZero и VideoOk, поэтому обойти её, не убрав проверку штампа, нельзя. Тест
   ClockTestsD2.RestartMedia_FromZero_FakeClock_StampsFromCallerClock (ClockTestsD2.cs:65-68) передаёт
   настоящие MediaElement и этой ошибки не имеет. Поправка: настоящие media2 и speedMedia, как в
   ClockTestsD2. Вывод исполнителя «логика верна» по коду не подтверждается: в исправной среде тест
   останется красным.

Стоит поправить

2. Комментарий LocalStamp поправлен не по замечанию 4: RegressionLog по-прежнему не назван, добавлена
   неточная фраза. tools/player/Clock.cs:38-43: перечень остался «AdvisorCheck ..., DemoHistory ...,
   SessionJournal ..., SessionRecorder ..., NextUpAdvisor ...», добавлено «Показание приходит с часов
   окна, проведённых классу при создании (T112s-a9)». Grep `LocalStamp\.` даёт и tools/player/RegressionLog.cs:50
   и :76 (продукционный файл, вне перечня). Для AdvisorCheck новая фраза неверна: это консольный режим
   без окна, Program.cs:46 `return AdvisorCheck.Run(RepoRoot());`, AdvisorCheck.cs:38
   `(clock ?? SystemClock.Instance)`.

3. Теста на проводку LoginFeature нет: правка LoginFeature.cs:73 ничем не покрыта, три новых теста
   относятся только к трём параметрам.

4. Комментарий Break.cs:16 исправлен (см. ниже), остальных правок старых замечаний 3 и 5 это не касается:
   тесты проводки добавлены (пункт 3 снят для двух мест из трёх), чужой summary над тестом ворот
   (ClockTestsD2.cs:106-108) остался на месте.

### Оценка трёх тестов проводки (по коду, без запуска)

- LegHudLine_FakeClock_SecondsFromOpsClock: умеет падать. Часы подставляются сущности (`ops.Clock = clock;`),
  строка считается на месте вызова AttemptHudOps.cs:127
  `HudTexts.LegLine(inv, opts.NoSensor || session == null, seen, soloBody.Calibration, Clock);`.
  Без аргумента Clock секунды пошли бы от системного времени, и ожидания «калибрую 2 с» и «калибрую 3 с»
  не сошлись бы (кроме той же секунды 01.01.2027 12:00:00 UTC). Заглушки корректны: сессия не пустая,
  иначе строка была бы null; окно сбора открыто на T-2 с тем же телом, которое передано как soloBody.
- StepUserBody_FakeClock_CalibrationByLiveRunClock: умеет падать. Первый вызов открывает окно на
  показании подставных часов, шаг на 10 с закрывает; на системных часах между двумя подряд идущими
  вызовами окно не закроется, `Assert.True(body.Calibration.Calibrated)` упадёт.
- RestartFromZero_FakeClock_StampsFromRestartClock: падает всегда, см. «Блокирует», пункт 1.
- Зелёные прогоны первых двух у исполнителя не подтверждаю.

### Исправленные комментарии

- GhostCanvasAnchorResetTests.Break.cs:16 исправлен: «Время подставляется через GhostCanvas.AnchorClock».
- Clock.cs LocalStamp: не исправлен по существу замечания (пункт 2 выше).
- GhostUserAnchor.cs:9 и GhostCanvas.cs:124 не менялись; фактические для ghost и secondGhost, не для
  secondUserLeft и secondUserRight.

### Не подтверждено

1. Сборка (0 ошибок, 0 предупреждений) и прогоны тестов правки: не запускал.
2. Получают ли непустые кадры игроков холсты зон DuoScreenView.cs:30-31: тело UpdateZoneSide после
   DuoZoneRenderer.cs:112 не читал. Вывод про secondUserLeft и secondUserRight опирается на комментарий
   полей DuoZoneRenderer.cs:25-26 и вызовы :88-89, а не на строки SetUser внутри UpdateZoneSide.
3. Проходит ли путь RestartCore (AttemptRestart.cs:236-265) на заглушке RecordingRestartOwner до
   FromZero: члены заглушки после RestartOwnerStub.cs:30 не читал. Даже с настоящим speedMedia тест
   останется непроверенным по этой части.
4. Тождественность attemptGhost, loginUserScene и tutorialScene (GameChrome.Attempt.cs:195,
   LoginRitualState.cs:115, PreGameChrome.Tutorial.cs:118) холсту ghost окна не проверял.

Просмотрено (дополнение): коммит 8209186c целиком (6 файлов), фрагменты RestartMedia.cs:19-100, AttemptRestart.cs:145-160, DuoZoneRenderer.cs:60-112, RestartOwnerStub.cs:14-30, grep по tools/player и tests/DanceLab.View.Tests; вызовов инструментов: 5

## Дополнение по правке 2bf6cff2

Коммиты 2bf6cff2 (код и тесты, 4 файла: ClockTestsWiring.cs, новый LoginFeatureTests.Clock.cs,
tools/player/Clock.cs, tools/player/MainWindow.cs) и 27436d88 (отчёт задачи). Дифф 8209186c..27436d88:
5 файлов, +72/-6. src и tools/player/Regression не тронуты (`git diff --stat 8209186c..27436d88 -- src tools/player/Regression`
пусто); code_size из корня копии: «over 200 code lines: 0»; commit-msg*.txt в диффе нет. Сборку и
тесты не запускал, оценку делал по коду.

Вердикт по правке: блокирующие 1 и 2 первого круга сняты, блокирующее первой правки (тест рестарта)
снято. Все замечания «Стоит поправить», кроме одного старого комментария, закрыты. Открыт один
вопрос решения: холсты зон DuoScreenView (вопрос 5).

### Сняты ли блокирующие

1. Блокирующее 1 (LoginFeature): снято в правке 8209186c, теперь есть тест (пункт 4 ниже).
2. Блокирующее 2 (GhostUserAnchor): снято для всех четырёх холстов, которые создаёт окно.
   tools/player/MainWindow.cs:274-277: `ghost.AnchorClock = Clock;`, `secondGhost.AnchorClock = Clock;`,
   `secondUserLeft.AnchorClock = Clock;`, `secondUserRight.AnchorClock = Clock;`. Оба поля имеют
   инициализаторы (MainWindow.cs:120-121), к строкам 276-277 уже созданы.
3. Блокирующее правки 8209186c (тест рестарта с null-носителем): снято, см. пункт 1.

### Ответы по пунктам 1-4

1. Тест RestartFromZero_FakeClock_StampsFromRestartClock: по коду зелёный в исправной среде и честно
   проверяет штамп от часов рестарта. Доказательства:
   - настоящие носители: tests/DanceLab.View.Tests/ClockTestsWiring.cs:82-84
     `var media2 = new MediaElement { ... }`, `var speedMedia = new MediaElement { ... }`,
     `var restart = new AttemptRestart(view, state, flags, carrier, media, media2, speedMedia, timer, null, owner);`,
     пустого speedMedia больше нет, `speedMedia.Close()` (RestartMedia.cs:84) безопасен;
   - вход: ClockTestsWiring.cs:92 `restart.RestartFromZeroCore();`. AttemptRestart.cs:157
     `var gateHere = viaStartGate && owner.StartGateWanted();` при viaStartGate = false даёт false,
     таймер не запущен, исход Playing; AttemptRestart.cs:217
     `var stoppedAtZero = duringCountdown || gateHere;` даёт false; ранних выходов до FromZero нет
     (блок диагностики AttemptRestart.cs:218 `if (owner.Regress != null)` на заглушке пропущен);
   - FromZero: MediaOk = true, stoppedAtZero = false, VideoOk = false, заходит музыкальная ветка,
     RestartMedia.cs:66 `owner.RestartClockGuardUtc = now;`, затем ветка звука скорости
     RestartMedia.cs:87 `owner.SpeedSoundAppliedUtc = now;`. Оба штампа равны clock.UtcNow
     (ClockTestsWiring.cs:93-94, точное равенство момента);
   - честность: часы читаются только из аргумента Clock на месте вызова AttemptRestart.cs:266. Убрать
     его, и оба штампа станут системными, точное равенство с FixedUtc не сойдётся;
   - заглушка проходит путь: RecordingRestartOwner (RestartOwnerStub.cs:15-62): Regress = null,
     Track = null (`SetTrackScorer` без действия), SoloBody = new StubAttemptBody(), DuoAttemptOn() = false,
     остальные члены только пишут в журнал;
   - после FromZero обе ветки (gateHere, duringCountdown) пропущены, зван только owner.UpdatePlayButton().
   В этой среде тест по-прежнему падает средово на создании MediaElement, зелёный прогон не подтверждаю.
   Замечание к комментарию теста (ClockTestsWiring.cs:92 «доходит до FromZero безусловно»): до FromZero
   действительно безусловно, но штамп защиты ставится только в музыкальной ветке; для исхода Playing
   это выполнено. Существа не меняет.

2. tools/player/MainWindow.cs:276-277 `secondUserLeft.AnchorClock = Clock; // слой игрока слева второй сцены: те же часы (T112s-a9)`
   и `secondUserRight.AnchorClock = Clock;`. Grep `AnchorClock` по tools/player: в продукции четыре
   присваивания (MainWindow.cs:274-277) и объявление GhostCanvas.cs:125. Подтверждено.

3. Комментарий LocalStamp (tools/player/Clock.cs:39-44): исправлен по существу. RegressionLog назван со
   строками: «RegressionLog (штампы строк журнала, RegressionLog.cs:50 и :76)»; фраза про часы окна снята;
   AdvisorCheck помечен: «(штамп строки проверки; консольный режим без окна, часы системные по умолчанию)».
   Сверка с grep `LocalStamp\.` по tools/player вне папки Regression: AdvisorCheck.cs:38, DemoHistory.cs:95,
   SessionJournal.cs:69, RegressionLog.cs:50 и :76, NextUpAdvisor.cs:55, SessionRecorder.cs:44. Все семь
   вызовов шести классов в перечне, лишних нет.

4. Тест tests/DanceLab.View.Tests/LoginFeatureTests.Clock.cs: умеет падать. :22
   `var feature = new LoginFeature(host, view, null, () => host.ProfilesActions, host.SceneCheckActions, host.Flow, clock);`,
   :24 `Assert.Same(clock, feature.Clock);`. Если конструктор перестанет присваивать Clock (вернётся
   `entry.Clock = clock ?? SystemClock.Instance`), свойство останется SystemClock.Instance, ссылка не
   совпадёт, тест упадёт. Сборка заглушек та же, что в соседних тестах класса (LoginFeatureTests.Surface.cs:48
   собирает фичу так же, только с другой раковиной событий). Тест проверяет ссылку в свойстве, а не штамп
   EnterAs; для этой проводки достаточно, чтение LoginFeature.cs:315 идёт прямо из свойства. Шаг входа
   (entry.Clock) тест не проверяет, предметом блокирующего он не был. Зелёный прогон не подтверждаю:
   StubView собирает WPF-элементы (заявлено в заголовке файла), в этой среде тест падает средово.

### Вопрос 5: холсты зон DuoScreenView

Факты.
- Холсты: tools/player/DuoScreenView.cs:30-31 `private readonly GhostCanvas _ghostLeft = new GhostCanvas();`
  и `_ghostRight = new GhostCanvas();`, наружу отдаются только чтением: DuoScreenView.cs:106
  `public GhostCanvas ZoneGhostLeft => _ghostLeft;`, :109 `ZoneGhostRight => _ghostRight;`.
- Создание в продукции: tools/player/MainWindow.cs:317 `duoScreen = WindowViewParts.MakeDuoScreen(this);`,
  Startup/WindowViewParts.cs:85-88 `MakeDuoScreen(MainWindow window) { return new DuoScreenView(window.views, window.mainArea, window.duoCenter, window.game); }`,
  без условий и без null.
- Непустые кадры игрока: да, заявление исполнителя верно. Features/DuoZoneRenderer.cs:128
  `if (run.LastFrame is CanonicalFrame frame)` -> :138 `zoneGhost.SetUser(frame, deviation);`,
  :139 `secondUser.SetUser(frame, deviation);`. Холсты зон приходят рендереру из окна:
  MainWindow.Duo.cs:98-99 `new DuoZoneRenderer(duoScreen.ZoneGhostLeft, duoScreen.ZoneGhostRight, secondUserLeft, secondUserRight, ghost, mainArea, ...)`.
  GhostCanvas.cs:166 `userAnchor.Observe(frame);` -> GhostUserAnchor.cs:40 `var now = Clock.UtcNow;`.
  Тем самым моё «не подтверждено» из прошлого дополнения снято: якоря холстов зон читают часы в
  продукции и стоят на умолчании SystemClock.Instance. Это последние непроведённые экземпляры
  GhostUserAnchor в продукции.

Входят ли в части A, B1, B2 задачи. По букве брифа C:/work/dancelab/.pm/briefs/t112s-a9.md входят:
- пункт 1 (строка 6): «в продукции каждое свойство Clock фич и служб частей A, B1, B2 возвращает часы
  окна», умолчание разрешено «только там, где класс создаётся без окна в тестах». Холсты зон создаются
  внутри окна (MainWindow.cs:317 -> WindowViewParts.cs:87 -> DuoScreenView.cs:30-31), не без окна;
- приём (строка 15): «классы со свойством Clock найди grep -n "IClock Clock" по tools/player»; этот
  grep находит GhostUserAnchor.cs:24, экземпляры не различаются;
- пункт 4 (строка 9) требует для GhostUserAnchor «свойством IClock (умолчание в системные часы)»:
  умолчание описано как значение свойства, то же самое написано у остальных 26 свойств, которые
  проведены. Отдельного исключения для холстов зон бриф не делает.
Оговорка: бриф не перечисляет холсты и не называет DuoScreenView и DuoZoneRenderer; разбиение на части
идёт по классам с чтением времени, а чтение здесь одно, в GhostUserAnchor. Отнести эти два экземпляра
к осознанному исключению может только ПМ, зафиксировав это в отчёте и в комментариях.

Какая цепочка нужна для проводки. Длинной цепочки через DuoScreenView не нужно: холсты уже открыты
наружу, а свойство внутреннее для той же сборки.
- DuoScreenView.cs:106 и :109 (`ZoneGhostLeft`, `ZoneGhostRight`, публичные геттеры);
- GhostCanvas.cs:125-129 `internal IClock AnchorClock { get; set; }`, MainWindow уже пользуется им
  на строках 274-277;
- экран вдвоём создаётся в конструкторе окна позже блока проводки: MainWindow.cs:317, часы окна там доступны.
Итого две строки после MainWindow.cs:317: `duoScreen.ZoneGhostLeft.AnchorClock = Clock;` и
`duoScreen.ZoneGhostRight.AnchorClock = Clock;`. Правок DuoScreenView, DuoZoneRenderer и WindowViewParts
не требуется. Второй способ из пункта 1 брифа (параметр конструктора) тоже возможен: параметр IClock в
MakeDuoScreen (WindowViewParts.cs:85) и в конструкторе DuoScreenView присвоить приватным полям (:30-31),
но он длиннее. Если холсты остаются на умолчании, нужно поправить комментарии GhostUserAnchor.cs:9 и
GhostCanvas.cs:124 («в игре окно передаёт часы окна») и формулировку отчёта о 27 проведённых свойствах.

### Новые замечания

Блокирует

1. Остаток блокирующего 2 по холстам зон DuoScreenView.cs:30-31: факты и объём в вопросе 5. По букве
   пункта 1 брифа это оставшееся нарушение контракта; правка две строки в tools/player/MainWindow.cs
   после :317. Если ПМ принимает осознанное исключение, замечание снимается условием из вопроса 5
   (комментарии и отчёт).

Стоит поправить

2. Из первого круга осталось без правки: чужой summary над тестом ворот, tests/DanceLab.View.Tests/ClockTestsD2.cs:106-108
   («Сторож не проверяется подставными часами ...»), стоит над AttemptStartGateOps_FakeClock_HoldFromClock.

Заметки

3. LoginFeatureTests.Clock.cs проверяет ссылку в свойстве, а не результат EnterAs и не entry.Clock;
   для снятого блокирующего достаточно.
4. Строка комментария теста рестарта (ClockTestsWiring.cs:92) говорит о безусловном пути до FromZero;
   верно, но штамп защиты ставится только в музыкальной ветке RestartMedia.cs:59-75, что для исхода
   Playing выполнено. Правки не требует.
5. В отчёте задачи (коммит 27436d88) содержимое не читал, смотрел только stat.

### Не подтверждено

1. Сборка (0 ошибок, 0 предупреждений) и прогоны тестов второй правки: не запускал. Оба теста с WPF
   (рестарт с MediaElement, вход с StubView) в этой среде падают средово; их зелёный прогон вне этой
   среды подтверждён только по коду.
2. Члены StubAttemptView.ShowPrepare и StubAttemptBody.Heading на пути RestartCore: не читал, полагал,
   что они не бросают, как в остальных тестах рестарта.
3. StubHost.Flow и конструктор StubView (LoginFeatureTests.Helpers.cs) не читал; сборку фичи в новом
   тесте считаю той же, что в LoginFeatureTests.Surface.cs:48.
4. Шаг входа entry.Clock после правки LoginFeature.cs:73 получает тот же объект, что свойство фичи
   (присваивание цепочкой), но тестом это не покрыто.
5. Содержимое коммита отчёта 27436d88: только stat (34 строки).

Просмотрено (вторая правка): дифф 8209186c..27436d88 целиком (код и тесты), бриф C:/work/dancelab/.pm/briefs/t112s-a9.md, фрагменты AttemptRestart.cs:155-290, RestartOwnerStub.cs:15-64, WindowViewParts.cs:80-90, MainWindow.cs:314-319, DuoZoneRenderer.cs:112-145, DuoScreenView.cs:24-34 и 100-112, Clock.cs:36-46, grep по tools/player и tests/DanceLab.View.Tests; вызовов инструментов: 5

## Проверка после перебазирования

main = bfb63de9. Ветка: 3d241c1e (бывший cd3e2851), 0d7fd40d, 432eb420, 26179c9b, db3cd4ea, bd7e1ccc
(отчёт). Дифф main...t112sa9: 49 файлов, +820/-99. src и tools/player/Regression не тронуты
(`git diff --stat main...t112sa9 -- src tools/player/Regression` пусто); code_size из корня копии:
«over 200 code lines: 0»; commit-msg*.txt в коммитах ветки нет. Сборку и тесты не запускал.

Вердикт: требования брифа не потеряны, обе стороны в местах сведения сохранены, в продукции рестарт
получает часы окна. Одно новое блокирующее: после перебазирования тест проводки рестарта не может
пройти ни в какой среде (main перевёл запись прерванной попытки на history(), а тест передаёт
бросающую заглушку). Тесты проводки звено доставки часов рестарту не фиксируют (так было и до сведения).

### 1. Места сведения

HistoryFeature.cs: обе стороны сохранены.
- От main: признак демо-истории рядом с проводкой, HistoryFeature.cs:63
  `advisorFlow = new NextUpAdvisor(advisorHost, view, this); // советнику — его поверхность окна и признак демо-истории (T112a4-c, T112s-b8)`;
  путь истории, HistoryFeature.cs:126
  `: profileId.Length == 0 ? Array.Empty<AttemptRecord>() : AttemptHistory.Load(CarrierFiles.HistoryPath(host.ProfilesPath, profileId));`
  и условие `history = demoHistory ? ...`.
- От a9: параметр `IClock? clock = null` (HistoryFeature.cs:55), HistoryFeature.cs:64
  `advisorFlow.Clock = Clock = clock ?? SystemClock.Instance;`, HistoryFeature.cs:125 `? DemoHistory.Build(Clock)`.
- Единственный вызов DemoHistory.Build в продукции этот; других создателей NextUpAdvisor и HistoryFeature
  вне Regression нет (grep).

AttemptRestart.cs: обе стороны сохранены.
- От main (T112s-b11): поля `Func<IHistoryActions> history`, `Func<IRecordCardActions> card` и параметры
  конструктора; `card` уходит в FromZero.
- От a9: AttemptRestart.cs:43 `internal IClock Clock { get; set; } = SystemClock.Instance;`, AttemptRestart.cs:273
  `RestartMedia.FromZero(owner, media, media2, speedMedia, card, stoppedAtZero, Clock);`.
- О формулировке исполнителя «параметр конструктора clock у AttemptRestart не вошёл»: у a9 такого
  параметра не было. В исходном коммите дифф AttemptRestart.cs состоял из свойства Clock и вызова FromZero,
  а часы присваивались в AttemptParts. Потери нет, конструкция та же, что проверена в первом круге.

### 2. Рестарт получает часы окна

Цепочка в продукции, по коду:
- tools/player/MainWindow.Play.cs:80-83 `return new AttemptFeature(this, ..., attemptFlow, Clock);`:
  окно передаёт своё свойство Clock;
- tools/player/Features/AttemptFeature.cs:88 `IAtemptFlow flow, IClock? clock = null`, :93-96 `flow, core: this, clock);`;
- tools/player/Features/AttemptParts.cs:118 параметр `IClock? clock = null`, :141
  `var opsClock = clock ?? SystemClock.Instance;`, :144 `restart.Clock = opsClock;`: присваивается та же
  ссылка, новых часов не создаётся;
- tools/player/Attempt/AttemptRestart.cs:273 передаёт `Clock` в FromZero.
Создатель AttemptRestart в продукции один (AttemptParts.cs:134), AttemptParts один (AttemptFeature.cs:93),
AttemptFeature один (MainWindow.Play.cs:80). В продукции clock не равен null, ветка `?? SystemClock.Instance`
не срабатывает: рестарт получает тот же объект, что свойство Clock окна. Не умолчание и не отдельные часы.

Тесты проводки фиксируют это лишь частично:
- тест рестарта после перебазирования красный в любой среде («Блокирует», пункт 1);
- тесты проводки ставят часы сущности напрямую (ClockTestsWiring.cs:93 `restart.Clock = clock;`, так же
  у AttemptHudOps и AttemptLiveRun), то есть проверяют передачу Clock на месте вызова. Звено
  AttemptParts.cs:144 не покрыто ничем: AttemptParts в тестах не создаётся, AttemptFeature создаётся в
  тестах main (не меньше восьми мест). Убрать строку AttemptParts.cs:144, и тесты останутся зелёными,
  а рестарт в продукции уйдёт на умолчание. Это не потеря сведения: до перебазирования покрытие было тем же.

### 3. Тесты обеих сторон

- NextUpAdvisorTests.cs: дифф против main одна строка (:71 `advisor.Clock = new FakeClock(...)` вместо
  ClockTests.FakeClock). Содержание main сохранено (индекс файла на main другой, чем на прежней базе:
  dce6d941 против 00357f86), правка a9 наложена.
- RestartOwnerStub.cs: дифф против main две строки (:26-27, сеттеры SpeedSoundAppliedUtc и
  RestartClockGuardUtc запоминают значения); остальное от main (индекс dad58622 против прежнего 6d13d689).
  RecordingRestartOwner реализует IRestartOwner, IHistoryActions, IRecordCardActions (RestartOwnerStub.cs:17).
- ClockTests.cs: дифф против main только удаляет вложенный класс FakeClock (18 строк); тесты main не тронуты.
- Новые файлы a9 на месте: ClockTestsWiring.cs (138 строк), ClockTestsD2.cs (214), FakeClock.cs,
  LoginFeatureTests.Clock.cs. Чужой summary над тестом ворот убран (ClockTestsD2.cs:112
  AttemptStartGateOps_FakeClock_HoldFromClock, строки «Сторож не проверяется» больше нет).

### 4. Требования брифа в диффе против main

Сверено с тем, что подтверждалось раньше; всё на месте, номера строк сдвинулись из-за правок main:
- 27 свойств `IClock Clock` (grep по tools/player вне папки Regression), те же классы; AttemptRestart.cs:43,
  AttemptHudOps.cs:53, HistoryFeature.cs:47, NextUpAdvisor.cs:72 (были :40, :52, :44, :51);
- присваивания: MainWindow.cs:270-277 и :318-319, MainWindow.Startup.cs:265, AttemptParts.cs:142-146,
  HistoryFeature.cs:64, VoiceController.cs:35, ProfilesFeature.cs:59, LoginFeature.cs:73,
  MediaFeature.cs:46 и :48, SceneCheckFeature.cs:76, SceneSetupFeature.cs:73, TutorialFeature.cs:77 и :91,
  SensorSessionController.cs:36-37, AdvisorClient.cs:56; создатели фич в окне передают Clock
  (MainWindow.Advisor.cs:23, MainWindow.Play.cs:83, WindowCommandInput.cs:114 и :150, WindowJournal.cs:33,
  StartupProfileShots.cs:134, :182, :205; остальные создатели с теми же диффами в 2 строки, что в первом круге);
- холсты: ghost, secondGhost, secondUserLeft, secondUserRight (MainWindow.cs:274-277) и ZoneGhostLeft,
  ZoneGhostRight (MainWindow.cs:318-319 `duoScreen.ZoneGhostLeft.AnchorClock = Clock;`,
  `duoScreen.ZoneGhostRight.AnchorClock = Clock;`), последние после создания экрана вдвоём
  (MainWindow.cs:317, WindowViewParts.cs:87 возвращает не null). Все шесть экземпляров GhostCanvas
  продукции проведены (создатели: MainWindow.Duo.cs:133, MainWindow.cs:114, :120, :121, DuoScreenView.cs:30-31).
  Замечание о холстах зон из раздела по правке 2bf6cff2 снято;
- три необязательных параметра: AttemptHudOps.cs:128, AttemptRestart.cs:273, AttemptLiveRun.cs:174-175;
- прямые чтения времени вне Regression: только Clock.cs:34; потребители LocalStamp: те же семь вызовов
  (AdvisorCheck.cs:38, DemoHistory.cs:95, SessionJournal.cs:69, RegressionLog.cs:50 и :76,
  NextUpAdvisor.cs:81, SessionRecorder.cs:44);
- code_size: 0 файлов длиннее 200 строк кода; src и Regression не тронуты.

### Новые замечания

Блокирует

1. Тест ClockTestsWiring.RestartFromZero_FakeClock_StampsFromRestartClock после перебазирования не может
   пройти ни в какой среде. Main (T112s-b11) перевёл запись прерванной попытки с владельца на историю:
   tools/player/Attempt/AttemptRestart.cs:243 `history().AppendAttemptsForAll(done: false, sec: owner.ClockSeconds());`,
   строка безусловная (после блока диагностики), идёт до FromZero (:273). Тест передаёт бросающие заглушки:
   tests/DanceLab.View.Tests/ClockTestsWiring.cs:84-86
   `var restart = new AttemptRestart(view, state, flags, carrier, media, media2, speedMedia, timer, null, owner,`
   `() => throw new NotSupportedException("history не зовётся в тесте рестарта"),`
   `() => throw new NotSupportedException("card не зовётся в тесте рестарта"));`.
   Вызов ClockTestsWiring.cs:94 `restart.RestartFromZeroCore();` бросит NotSupportedException на
   AttemptRestart.cs:243, до штампов и проверок (:95-96) дело не дойдёт. Утверждение в заглушке «history
   не зовётся в тесте рестарта» после сведения неверно; про card верно (в AttemptRestart.cs `card()` не
   зовётся, в FromZero используется только в ветке «носитель не открыт», RestartMedia.cs:98, куда тест
   не заходит). Поправка: передать `() => owner, () => owner`, как в тестах main (AttemptRestartTests.cs:39,
   AttemptStageOpsTests.cs:53); RecordingRestartOwner реализует IHistoryActions и IRecordCardActions
   (RestartOwnerStub.cs:17). В этой среде падение выглядит средовым (MediaElement), поэтому оно и осталось
   незамеченным.

Стоит поправить

2. Звено доставки часов рестарту не покрыто тестом: AttemptParts.cs:144 `restart.Clock = opsClock;` и
   передача AttemptFeature.cs:96. Не потеря сведения, состояние прежнее; записано, чтобы «тесты фиксируют
   проводку» не читалось шире факта.

Заметки

3. Устаревшие номера в комментарии теста: ClockTestsWiring.cs:94 «путь RestartCore (AttemptRestart.cs:209-266)»,
   теперь RestartCore начинается на :216, FromZero на :273.

### Не подтверждено

1. Сборка (0 ошибок, 0 предупреждений) и прогоны тестов после перебазирования: не запускал. Тесты
   LegHudLine и StepUserBody по коду не менялись, но не прогонялись.
2. Содержимое отчёта bd7e1ccc: не читал.
3. AttemptRestart.cs после перебазирования читал только в диапазонах 236-246 и по grep; ветки после
   FromZero и диагностику полностью не смотрел.
4. Передают ли тесты main, создающие AttemptFeature, подставные часы: видны только первые строки вызовов.
5. Номера строк в комментариях и отчёте, уехавшие после перебазирования (кроме перечисленных), не сверял.

Просмотрено (после перебазирования): дифф main...t112sa9 по HistoryFeature.cs, AttemptRestart.cs, AttemptParts.cs, AttemptFeature.cs, ClockTestsWiring.cs, LoginFeatureTests.Clock.cs, NextUpAdvisorTests.cs, RestartOwnerStub.cs, ClockTests.cs целиком; stat всего диффа; grep по tools/player и tests/DanceLab.View.Tests; фрагменты MainWindow.Play.cs:78-84, AttemptRestart.cs:236-246; вызовов инструментов: 6

## Финальная проверка после четвёртой правки

main = 411c6e3f (второе перебазирование). Ветка: c53b3350, b2361d90, b9b34be5, 6a0d4882, 067949f3,
68645ba1, e01625cf (четвёртая правка), 5a37f30d (отчёт). Дифф main...t112sa9: 49 файлов, +875/-99.
src и tools/player/Regression не тронуты (`git diff --stat main...t112sa9 -- src tools/player/Regression`
пусто); code_size из корня копии: «over 200 code lines: 0». Сборку и тесты не запускал, оценку делал по коду.

Вердикт: блокирующее снято. Замечание про непокрытое звено AttemptParts.cs:144 закрыто новым тестом,
акцессор поверхность продукта не расширяет. Разрешение конфликта в конструкторе окна корректно, обе
стороны на месте. Замечаний, требующих правки, нет; остались две заметки.

### 1. Тест RestartFromZero: путь до штампов достижим, по коду зелёный

- Заглушки истории и карточки больше не бросают: tests/DanceLab.View.Tests/ClockTestsWiring.cs, тест
  RestartFromZero_FakeClock_StampsFromRestartClock (строки создания около :84-85 по диффу):
  `var restart = new AttemptRestart(view, state, flags, carrier, media, media2, speedMedia, timer, null, owner,`
  `() => owner, () => owner); // main зовёт history() безусловно до FromZero: RecordingRestartOwner реализует оба интерфейса`.
- Заглушка подходит: tests/DanceLab.View.Tests/RestartOwnerStub.cs:17
  `internal sealed class RecordingRestartOwner : IRestartOwner, IHistoryActions, IRecordCardActions`;
  AppendAttemptsForAll (:53) пишет в журнал, SetStatus (:47) тоже, остальные члены интерфейсов пустые.
- Путь: tools/player/Attempt/AttemptRestart.cs:162 RestartFromZeroCore -> :216 RestartCore, исход Playing
  (viaStartGate = false, таймер не запущен), stoppedAtZero = false; :243
  `history().AppendAttemptsForAll(done: false, sec: owner.ClockSeconds());` попадает в заглушку, не бросает;
  `card()` в AttemptRestart.cs не зовётся (grep), в FromZero только в ветке «носитель не открыт»
  (RestartMedia.cs:98), куда тест не заходит (MediaOk = true); :273
  `RestartMedia.FromZero(owner, media, media2, speedMedia, card, stoppedAtZero, Clock);`: музыкальная ветка,
  RestartMedia.cs:70 `owner.RestartClockGuardUtc = now;`, затем ветка звука скорости с настоящим speedMedia,
  RestartMedia.cs:88 `owner.SpeedSoundAppliedUtc = now;`.
- Проверки (около :94-95): оба штампа точно равны clock.UtcNow. Честность та же: часы читаются только из
  аргумента Clock на AttemptRestart.cs:273, без него штампы системные и равенство не сходится.
- В этой среде тест падает средово на создании MediaElement; зелёный прогон не подтверждаю.

### 2. Новый тест и акцессор AttemptFeature.Parts

Тест AttemptParts_FakeClock_RestartKeepsWiredClock (tests/DanceLab.View.Tests/ClockTestsWiring.cs:129-149):
закрывает замечание про AttemptParts.cs:144.
- :147 `Assert.Same(clock, feature.Parts.Restart.Clock);`. Фича собирается с подставными часами через
  настоящий конструктор (последний аргумент clock), дальшеprodukционный путь: AttemptFeature.cs:92
  параметр `IClock? clock = null`, :100 `flow, core: this, clock);`, AttemptParts.cs:141
  `var opsClock = clock ?? SystemClock.Instance;`, :144 `restart.Clock = opsClock;`.
- Умеет падать дважды: убрать AttemptParts.cs:144, и рестарт останется на SystemClock.Instance; перестать
  передавать clock с AttemptFeature.cs:100, и opsClock станет умолчанием. Оба случая дают разные ссылки.
- Сборка та же, что в тестах main на AttemptFeature (AttemptFeatureTests.Helpers.cs:78-81): StubAttemptHost
  с SetupWpf (tests/DanceLab.View.Tests/CarrierEventsTests.cs:61-67 создаёт MediaElement), те же заглушки
  действий (AttemptActionsStubs.cs:12-62). В этой среде падает средово на MediaElement.
- Акцессор: tools/player/Features/AttemptFeature.cs:36-39
  `internal AttemptParts Parts => parts; // internal: тесты часов рестарта (T112s-a9)`, только чтение.
  Класс AttemptFeature internal (AttemptFeature.cs:33), AttemptParts internal (AttemptParts.cs:58),
  доступ к Restart уже был (AttemptParts.cs:83 `internal AttemptRestart Restart => restart;`). Новых
  видимых снаружи членов нет: сборка открывает internal только тестам
  (tools/player/InternalsVisibleTo.cs:3 `InternalsVisibleTo("DanceLab.View.Tests")`). Потребителей акцессора
  в продукции нет (grep `\.Parts\.` по tools/player вне Regression пусто). Поверхность продукта не расширена;
  акцессор следует принятой в проекте пометке «internal: читатели напрямую».

### 3. Конструктор MainWindow.cs после второго перебазирования

- Обе стороны на месте: tools/player/MainWindow.cs:267
  `public MainWindow(Options options, double sceneCheckHoldSec = TuningSettings.DefaultHoldSec)` и :270
  `sceneCheckAccept = new(sceneCheckHoldSec, SceneSetupState.SceneSetupHoldDriftDeg);` от main (T112s-b6-b);
  строки часов от a9: :271 `sessionRecord.Clock = Clock;`, :272 `sensorSession = new SensorSessionController(Clock);`,
  :273 `solver.Clock = Clock;`, :274 `tracker.Clock = Clock;`, :275-278 якоря ghost, secondGhost,
  secondUserLeft, secondUserRight; дальше :279 secondSceneCanvases, :280 WindowJournal.Start(this);
  холсты зон в том же конструкторе после создания экрана вдвоём (:319-320).
- Порядок корректен. Присваивание sceneCheckAccept вторая строка тела, после `opts = options`; входной
  параметр sceneCheckHoldSec, а не поле, значения по умолчанию TuningSettings.DefaultHoldSec, второй
  конструктор (:263 `public MainWindow(Options opts, string seq) : this(opts.WithSeq(seq))`) приходит через
  него. Потребители sceneCheckAccept лежат вне конструктора и читают его позже: MainWindow.Settings.cs:92
  (свойство поверхности), MainWindow.SceneCheck.cs:22 (ленивая фича проверки), Startup/WindowSettingsLoader.cs:37,
  Features/SettingsFeature.cs:132 и :221, SceneCheckFeature.cs:74, SceneCheckRunner.cs:94, :151, :152.
  Поле MainWindow.cs:169 без инициализатора, инициализаторы полей его не читают. Строки часов его не касаются.
  Ничего не читает поле до строки :270.

### Новые замечания

Блокирует: нет.

Стоит поправить: нет.

Заметки

1. Устаревшие номера в комментарии остались: ClockTestsWiring.cs, строка вызова RestartFromZeroCore
   «путь RestartCore (AttemptRestart.cs:209-266)»; сейчас RestartCore на :216, FromZero на :273.
2. Новый тест проверяет одно из пяти присваиваний в AttemptParts (:142-143, :145-146 у startGateOps,
   stopPoseOps, liveRun, hudOps остаются без автоматической проверки); предметом замечания было :144,
   оно закрыто.

### Не подтверждено

1. Сборка (0 ошибок, 0 предупреждений) и прогоны тестов: не запускал. Три теста с MediaElement
   (рестарт, AttemptParts) и тест входа со StubView зелёные только по коду.
2. Строки AttemptRestart.cs между :244 и :272 после второго перебазирования не перечитывал: номера
  ключевых строк те же, что после первого сведения (:162, :216, :243, :273), считаю файл неизменным.
3. Содержимое отчёта 5a37f30d не читал.
4. Тела тестов main на AttemptFeature не читал; вывод, что составка фичи работает на заглушках, опирается
   на их существование (AttemptEventTests.cs:42, AttemptFinalModeTests.cs:25, AttemptCarrierOpenReasonTests.cs:47).

Просмотрено (финальная проверка): дифф main...t112sa9 по ClockTestsWiring.cs, AttemptFeature.cs, AttemptParts.cs, MainWindow.cs целиком; фрагменты MainWindow.cs:263-282, RestartOwnerStub.cs:14-66, CarrierEventsTests.cs:55-67; grep по tools/player и tests/DanceLab.View.Tests (sceneCheckAccept, sceneCheckHoldSec, history()/card(), Parts, InternalsVisibleTo, заглушки); code_size; вызовов инструментов: 5
