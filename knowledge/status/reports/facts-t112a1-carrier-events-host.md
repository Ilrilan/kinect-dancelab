# T112a1: факты о членах ICarrierEventsHost

Статус: готово

## Факты

### Вопрос 1. Состав ICarrierEventsHost

Файл C:/work/dancelab/tools/player/Features/ICarrierEventsHost.cs, интерфейс объявлен в строке 13. Пять членов под удаление:

- secondUserLeft: GhostCanvas secondUserLeft { get; }, строка 18.
- secondUserRight: GhostCanvas secondUserRight { get; }, строка 18.
- ApplyStepToCarrier: bool ApplyStepToCarrier(), строка 67.
- ResumeOrHold: void ResumeOrHold(bool resume), строка 68.
- HoldAtZero: bool HoldAtZero(bool previewScreenOpen), строка 69.

Остальные члены (имя, сигнатура, строка): media { get; } (16), media2 { get; } (16), speedMedia { get; } (17), secondGhost { get; } (18), ShowSecondSceneLayers() (18), mediaOk { set; } (21), media2Ok { get; set; } (22), videoOk { get; } (23), speedFactor { get; } (24), uiMode { get; } (25), currentVideoFile { get; } (26), currentVideoFile2 { get; } (26), pendingRestore { get; set; } (29), pendingResume { get; set; } (30), switchingCamera { set; } (31), stage { get; } (32), CurrentScreen { get; } (33), paused { get; } (34), viewCount { get; } (35), journal { get; } (38), PauseCameraOpen { get; } (39), PauseViewsOpen { get; } (39), mediaEndedCount { get; set; } (42), musicEndSeconds { set; } (43), musicEnded { set; } (43), musicTailClock { get; } (44), speedSoundOpened { set; } (47), speedSoundRetries { set; } (48), speedMediaOpenedCount { get; set; } (49), speedMediaFailedCount { get; set; } (50), speedSoundFailMessage { set; } (51), speedSoundFailedFile { get; set; } (52), speedSoundFailedStep { set; } (53), speedSoundFile { get; } (54), speedSoundStep { get; } (55), SetStatus(string) (59), RestartDiag(string, string) (60), UpdatePlayButton() (61), ClockSeconds() (62), ClosePauseCameraScreens() (63), PauseScreensClosedByWindow() (64), FinishPlayback() (65), ApplySpeedSound() (66).

Интерфейс реализуют ровно два класса. Первый: переходник CarrierWindowHost, C:/work/dancelab/tools/player/CarrierWindowHost.cs, строка 14 (internal sealed class CarrierWindowHost : ICarrierEventsHost), явные реализации членов в строках 26-73, окно хранит в поле window (строка 20, конструктор 22-24). Второй: тестовая заглушка StubCarrierEventsHost, C:/work/dancelab/tests/DanceLab.View.Tests/CarrierEventsTests.cs, строка 17. Других реализаций поиск не нашёл: 63 вхождения ICarrierEventsHost по tools/player и tests раскладываются в файл интерфейса, CarrierWindowHost.cs, CarrierEvents.cs (комментарий, поле host строки 19 и конструктор 21) и эти два класса.

### Вопрос 2. Кто читает и зовёт пять членов

Поиск: скрипты Node C:/work/dancelab/.pm/out/scan-t112a1.cjs и scan2-t112a1.cjs, обход tools/player и tests с фильтрами env DIRS/EXCLUDE, печать путь:строка:первые 100 символов строки. Полный прогон по пяти именам дал 50 строк совпадений (лимит вывода скрипта), значимые места перечислены ниже, выжимка вывода приложена в конце.

Через обращение к интерфейсу (префикс host.) пять членов читает только CarrierEvents, все вызовы в одном методе MediaOpened:

- C:/work/dancelab/tools/player/Features/CarrierEvents.cs:54, метод MediaOpened: haltedAfterSwitch = host.ApplyStepToCarrier();
- C:/work/dancelab/tools/player/Features/CarrierEvents.cs:58, метод MediaOpened: host.ResumeOrHold(resume);
- C:/work/dancelab/tools/player/Features/CarrierEvents.cs:81, метод MediaOpened: host.ApplyStepToCarrier() в тернарнике ветки ожидания;
- C:/work/dancelab/tools/player/Features/CarrierEvents.cs:82, метод MediaOpened: host.HoldAtZero(...) в тернарнике ветки ожидания.

secondUserLeft и secondUserRight: читателей через интерфейс нет, подтверждено. Поиск host.secondUserLeft и host.secondUserRight по tools/player и tests дал 0 совпадений (счётчики скрипта пусты по этим терминам). Остальные вхождения имён это собственные одноимённые члены других объектов, интерфейс они не читают: реализация-переходник CarrierWindowHost.cs:30-31 читает window.secondUserLeft/window.secondUserRight; поле окна существует отдельно (MainWindow.Card.cs:79 отдаёт его наружу как IRecordCardHost.SecondUserLeft); собственные поля и параметры конструктора DuoZoneRenderer.cs:25-26, :40, :48-49, :88-89; члены через другие хосты RecordCardHostBridge.cs:64-65, SecondViewController.cs:57-58, :171, :177-179 и обход элементов RecordCardLoader.cs:131-132.

В tests одноимённые обращения делятся на три группы. Первая: SecondSceneDuoTests.cs:31-32, :152-155, :171-183 и SecondSceneSoloTests.cs:34-66 зовут window.secondUserLeft/window.secondUserRight, то есть член самого окна, а не член интерфейса; на удаление членов интерфейса они не влияют. Вторая: тесты уровней IAttemptActions и AttemptFlowCommands с одноимёнными методами: AttemptCarrierOpenReasonTests.cs:75, :84, :90, :99 (ResumeOrHold_ReasonOnlyWhenPauseChanges), :112, :121, :127, :133 (HoldAtZero_ReasonOnlyWhenPauseChanges); AttemptFeatureTests.Actions.cs:120 (AttemptActions_ResumeOrHold), :138 (AttemptActions_HoldAtZero_AndApplyStepToCarrier); AttemptFlowCommandsTests.cs:151 (ResumeOrHold_FromHalted_Resumes_AndReasonsJournal), :169 (ResumeOrHold_OnMoving_SetsHold), :181 (HoldAtZero_InStartGate_Holds_AndReasonsJournal), :200 (ApplyStepToCarrier_SetsHaltedByPauseFlag); заглушки этих уровней MediaFeatureTests.Helpers.cs:154-156 (StubMediaAttempt) и ProfilesFeatureTests.Helpers.cs:128. Третья: сама заглушка ICarrierEventsHost, см. вопрос 5; вызовов stub.secondUserLeft и stub.secondUserRight ни один тест не делает.

### Вопрос 3. Реализация пяти членов: кому передаётся вызов

C:/work/dancelab/tools/player/CarrierWindowHost.cs:

- строка 71: bool ICarrierEventsHost.ApplyStepToCarrier() => window.attempt.ApplyStepToCarrier();
- строка 72: void ICarrierEventsHost.ResumeOrHold(bool resume) => window.attempt.ResumeOrHold(resume);
- строка 73: bool ICarrierEventsHost.HoldAtZero(bool previewScreenOpen) => window.attempt.HoldAtZero(previewScreenOpen);

Все три члена передают вызов объекту window.attempt. Его тип: MainWindow.Play.cs:69 internal IAttemptActions attempt => attemptFeature, где attemptFeature это AttemptFeature (MainWindow.Play.cs:53, ленивое свойство). Значит целевой объект это IAttemptActions, а не IAttemptCommands: интерфейса с именем IAttemptCommands нет, есть другой интерфейс IAttemptCommandsHost (AttemptOpsHost.cs:43, поверхность окна для AttemptFlowCommands). Полная цепочка: CarrierWindowHost, IAttemptActions (реализация AttemptFeature), AttemptFlowCommands: явные реализации IAttemptActions в AttemptFeature.cs:517, :519, :521 пересылают parts.Commands.ResumeOrHold / HoldAtZero / ApplyStepToCarrier, тела в AttemptFlowCommands.cs:118 (ResumeOrHold), :134 (HoldAtZero), :152 (ApplyStepToCarrier).

### Вопрос 4. Зависимости CarrierEvents сегодня и Func IAttemptActions

C:/work/dancelab/tools/player/Features/CarrierEvents.cs: единственное поле host строки 19 (private readonly ICarrierEventsHost host), единственный конструктор строки 21: internal CarrierEvents(ICarrierEventsHost host) { this.host = host; }.

Образец получения IAttemptActions другими фичами: параметр конструктора Func<IAttemptActions> attempt с ленивым вызовом через поле attemptFactory. Примеры: SpeedSoundController.cs:24 (поле с комментарием про ленивость) и :32 (параметр Func<IAttemptActions> attempt); MediaFeature.cs:37; PreviewFlow.cs:19 и :33; ViewsFeature.cs:65 и :79; RecordCardFeature.cs:53 и :76. Способ закреплён контрактом: IAttemptActions.cs:9-10 говорит, что RecordCardFeature и MediaFeature получают IAttemptActions отложенно, Func<IAttemptActions> в конструкторе.

Место создания CarrierEvents: C:/work/dancelab/tools/player/Startup/WindowChromeSetup.cs, строки 83-86: MakeCarrierEvents(MainWindow window) возвращает new CarrierEvents(new CarrierWindowHost(window)); поле окна carrierEvents readonly, присваивает конструктор (комментарий строк 80-82). Подходящий объект для Func<IAttemptActions> на месте создания уже есть: у окна есть internal IAttemptActions attempt (MainWindow.Play.cs:69), лениво ведущий к AttemptFeature, поэтому фабрика выглядит как () => window.attempt; ленивые фабрики окно уже передаёт в том же духе (MainWindow.Play.cs:83: () => login, () => viewsFeature, () => sceneFeature).

### Вопрос 5. Заглушка ICarrierEventsHost в тестах

Заглушка одна: StubCarrierEventsHost, C:/work/dancelab/tests/DanceLab.View.Tests/CarrierEventsTests.cs, строка 17, internal sealed class : ICarrierEventsHost. Что она делает для пяти членов:

- ApplyStepToCarrier: строка 93, добавляет "ApplyStepToCarrier" в Calls, возвращает публичное поле ApplyStepToCarrierReturnValue (объявлено строкой 28, по умолчанию false).
- ResumeOrHold: строка 94, добавляет "ResumeOrHold " + resume в Calls.
- HoldAtZero: строка 95, добавляет "HoldAtZero " + previewScreenOpen в Calls, возвращает публичное поле HoldAtZeroReturnValue (объявлено строкой 25).
- secondUserLeft: строка 102, возвращает поле SecondUserLeftValue (объявлено строкой 65, создаётся в SetupWpf строкой 75).
- secondUserRight: строка 103, возвращает поле SecondUserRightValue (объявлено строкой 66, создаётся в SetupWpf строкой 76).

Тесты, которые проверяют эти члены через CarrierEvents (файл, строки, имя факта):

- CarrierEventsDiagTests.cs:19-36, MediaOpened_WithPendingRestore_ReportsRestoreBranch.
- CarrierEventsDiagTests.cs:39-59, MediaOpened_WithHoldAtZero_ReportsHoldBranch (ставит HoldAtZeroReturnValue = true в строке 44).
- CarrierEventsDiagTests.cs:62-83, MediaOpened_WithApplyStepHoldAtPlay_ReportsHoldBranch (ставит ApplyStepToCarrierReturnValue = true в строке 67, проверяет Assert.Contains("ApplyStepToCarrier", host.Calls) в строке 81).
- CarrierEventsDiagTests.cs:86-103, MediaOpened_WithoutRestoreOrHold_ReportsOpenBranch (проверяет Assert.DoesNotContain("HoldAtZero", host.Calls) в строке 101).
- CarrierEventsTests.cs:141-156 MediaOpened_SetsOpenFlag, :159-170 MediaFailed_SetsStatusWithMessage, :173-187 MediaEnded_MusicOnly_SetsMusicEndedWithoutFinish, :190-200 MediaEnded_Video_CallsFinishPlayback, :203-216 SpeedMediaFailed_MarksTargetAndReappliesSpeedSound, :222-236 Media2Failed_ShowsSecondScene_AndUserLayers (последний использует host.secondGhost в строке 232, а secondUser* не трогает).

Отдельных тестов, зовущих secondUserLeft/secondUserRight у заглушки, нет: единственные вхождения в CarrierEventsTests.cs это сами свойства 102-103.

### Вопрос 6. Число строк кода

node C:/work/dancelab/.pm/locfile.cjs, первое напечатанное число:

- tools/player/Features/ICarrierEventsHost.cs: 50
- tools/player/Features/CarrierEvents.cs: 164
- tools/player/CarrierWindowHost.cs: 62
- tools/player/Startup/WindowChromeSetup.cs (файл, где создаётся CarrierEvents): 65
- tests/DanceLab.View.Tests/CarrierEventsTests.cs (файл заглушки StubCarrierEventsHost): 192

### Вывод скрипта поиска (выжимка, меньше 50 строк)

Скрипт C:/work/dancelab/.pm/out/scan2-t112a1.cjs, поиск host.secondUserLeft, host.secondUserRight, host.ApplyStepToCarrier, host.ResumeOrHold, host.HoldAtZero по tools/player и tests:

COUNTS {"host.ApplyStepToCarrier":2,"host.ResumeOrHold":1,"host.HoldAtZero":1}
C:/work/dancelab/tools/player/Features/CarrierEvents.cs:54: haltedAfterSwitch = host.ApplyStepToCarrier(); // на ступени Play носитель следует шагу автомата; пр
C:/work/dancelab/tools/player/Features/CarrierEvents.cs:58: host.ResumeOrHold(resume); // вне ступени Play: операция носителя с прежней причиной «смена ракурса»
C:/work/dancelab/tools/player/Features/CarrierEvents.cs:81: ? host.ApplyStepToCarrier()
C:/work/dancelab/tools/player/Features/CarrierEvents.cs:82: : host.HoldAtZero(host.stage == Stage.PreGame

Скрипт C:/work/dancelab/.pm/out/scan2-t112a1.cjs, поиск secondUserLeft, secondUserRight, DIRS=tests:

COUNTS {"secondUserLeft":11,"secondUserRight":11}
C:/work/dancelab/tests/DanceLab.View.Tests/CarrierEventsTests.cs:102: public GhostCanvas secondUserLeft => SecondUserLeftValue;
C:/work/dancelab/tests/DanceLab.View.Tests/CarrierEventsTests.cs:103: public GhostCanvas secondUserRight => SecondUserRightValue;
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneDuoTests.cs:31: var left = window.secondUserLeft;
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneDuoTests.cs:32: var right = window.secondUserRight;
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneDuoTests.cs:152: Assert.Null(window.secondUserLeft.UserAnchor);   // слои парной игры не кормятся (S7)
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneDuoTests.cs:153: Assert.Null(window.secondUserRight.UserAnchor);
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneDuoTests.cs:171: window.secondUserLeft.SetUser(f, null);
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneDuoTests.cs:172: window.secondUserRight.SetUser(f, null);
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneDuoTests.cs:175: Assert.NotNull(window.secondUserLeft.UserBounds());
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneDuoTests.cs:176: Assert.NotNull(window.secondUserRight.UserBounds());
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneSoloTests.cs:34: Arrange(window.secondUserLeft, 256, 141);
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneSoloTests.cs:35: Arrange(window.secondUserRight, 256, 141);
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneSoloTests.cs:42: Assert.Equal(Visibility.Collapsed, window.secondUserLeft.Visibility);
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneSoloTests.cs:43: Assert.Equal(Visibility.Collapsed, window.secondUserRight.Visibility);
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneSoloTests.cs:60: Arrange(window.secondUserLeft, 256, 141);
C:/work/dancelab/tests/DanceLab.View.Tests/SecondSceneSoloTests.cs:65: Assert.Equal(Visibility.Collapsed, window.secondUserLeft.Visibility);

Прочие совпадения пяти имён в tests относятся к IAttemptActions и AttemptFlowCommands (actions., commands.): AttemptCarrierOpenReasonTests.cs:75, :84, :90, :99, :112, :121, :127, :133; AttemptFeatureTests.Actions.cs:120, :126, :128, :138, :143, :145, :149, :152, :156, :161; AttemptFlowCommandsTests.cs:151, :158, :169, :173, :181, :188, :200, :205, :209; MediaFeatureTests.Helpers.cs:154-156; ProfilesFeatureTests.Helpers.cs:128.

## Не подтвердил

Опровержений предположений брифа нет. Подтверждено отсутствие читателей secondUserLeft и secondUserRight через интерфейс. Уточнение: в tests имена secondUserLeft/secondUserRight встречаются ещё в SecondSceneDuoTests.cs и SecondSceneSoloTests.cs, но это обращения к одноимённому члену самого окна (window.secondUserLeft), а не к члену ICarrierEventsHost, поэтому на удаление членов интерфейса они не влияют. Полного списка всех 63 вхождений ICarrierEventsHost пофайлово я не перечислял (лимит вывода скрипта 50 строк), но состав реализаций подтверждён суммой счётчиков и поиском по tests: других классов с наследованием ICarrierEventsHost нет.

## Заметки

- Комментарий в ICarrierEventsHost.cs:1-3: интерфейс вынесен из CarrierEvents.cs без изменения состава членов (T112w-d, сценарий SW8), потому что файл обработчиков стоял на пределе 200 строк; сегодня CarrierEvents.cs держит 164 строки, так что перенос трёх членов внутрь CarrierEvents с Func<IAttemptActions> размер файла не ломает.
- Сигнатуры трёх проходных членов интерфейса дословно совпадают с IAttemptActions (IAttemptActions.cs:46, :52, :61), а контракт IAttemptActions.cs:42-61 описывает ровно те ветки MediaOpened, из которых их зовёт CarrierEvents. Это согласуется с планом брифа: CarrierEvents получит Func<IAttemptActions> и будет звать ApplyStepToCarrier, ResumeOrHold и HoldAtZero напрямую.
- При удалении secondUserLeft/secondUserRight из интерфейса правки потребуют CarrierWindowHost.cs:30-31 и заглушка CarrierEventsTests.cs:102-103 вместе с полями SecondUserLeftValue/SecondUserRightValue (строки 65-66 и создание в SetupWpf строки 75-76); сами члены окна и DuoZoneRenderer, SecondViewController, RecordCard* не затрагиваются.
- Скрипты поиска оставлены в C:/work/dancelab/.pm/out/scan-t112a1.cjs и C:/work/dancelab/.pm/out/scan2-t112a1.cjs.
