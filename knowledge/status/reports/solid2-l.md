# SOLID, буква L (подстановка подтипа), второй круг, T112s

Статус: готово

принять

## Объём

tools/player (окно, вход, поток, фичи, виды, голос, регрессии) и src/DanceLab.Core; слой захвата читался как сторона контрактов источников (IPoseSource и умения). Первый круг: knowledge/status/reports/solid-l.md; волна T112s сверена по абзацам «Первый контур T112s-...» в specs/player/arch-critic-t109-change.md (строки 302-356). Среда сбойная, прогонов нет: только чтение, поиск и счётчик.

## Находки

№ | серьёзность | принцип или правило | доказательство | что не так | направление
1 | заметка | Liskov: контракт члена не зависит от режима; запах «тестовые данные в продуктовых путях» | src/DanceLab.Capture/ReplayPoseSource.cs:15 (комментарий «Start/Stop ничего не запускают»), :25 и :36 (manualClock), :93 Start, :111 Stop; потребитель режима только tests/DanceLab.Capture.Tests/ReplayPoseSourceTests.Replay.cs:21 | режим ручных часов живёт внутри рабочего класса: через IPoseSource Start/Stop молча ничего не делают, кадры подаёт Pump, то есть эффект Start зависит от флага конструктора и через контракт неразличим | оставить как есть (документированный шов тестов, семейство разрешённых имитаций сенсора, факты первого круга строка 77) либо при росте вынести ручные часы в тестовую сборку

## Состояние находок первого круга

Находка | состояние | доказательство
L1 (важно: PlayerSession ставил FaceBodyId проверкой is KinectPoseSource) | снята задачей T112s-a3 | умение объявлено src/DanceLab.Capture/Frames.cs:221-224 (IFaceBodyIdSource); tools/player/PlayerSession.cs:76-78 ставит запросом умения; Regression/CaptureRegression.cs:101 тоже переведён на умение; тесты tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs; контракт записан в specs/capture/index.md (абзац T112s-a3, строка 310 журнала изменений)
L2 (желательно: DurationSec проверкой is ReplayPoseSource) | снята задачей T112s-a3 | умение src/DanceLab.Capture/Frames.cs:228-231 (IRecordDurationSource); сессия окна пишет через PlayerSession.FaceBodyId (MainWindow.Capture.cs:103); tools/player/MainWindow.Capture.cs:196 и Regression/CaptureRegression.cs:101 спрашивают умение, ReplayPoseSource.cs:17 его объявляет
L3 (желательно: четыре копии JsonConverter с NotSupportedException в Read) | снята задачей T112s-a4 | один конвертер src/DanceLab.Core/UtcSecondsConverter.cs:13 (только запись, контракт назван и документирован :17); копии убраны из AttemptHistoryStore.cs, ProfileStoreWriter.cs, SceneFileWriter.cs; оставшийся AttemptHistoryStore.cs:159 это RoundedDoubleConverter, не датный, оставлен решением ведущего по T112s-a4 (абзац строки 302 журнала изменений)
факты первого круга: приведения хостов мимо поверхностей (строка 16) | снята T112s-b2 | поиск приведений хостов в tools/player/Features и tools/player/SceneSetup даёт 0 строк
факты: заглушки тестов на широких поверхностях (строка 20) | снята T112s-a5-d и T112s-a4-b | заглушки тестов стоят на узких поверхностях действий: tests/DanceLab.View.Tests/AttemptActionsStubs.cs:12-78 (IRecordCardActions, IMediaActions, IHistoryActions, ILoginActions, IViewsActions, ISceneActions), AttemptBodyStubs.cs:10-38
факты: демо-кадры как члены рабочих поверхностей (строка 32) | снята T112s-a6 | tools/player/Features/AttemptDemoSurfaces.cs:14-43 это декораторы DemoDuoRun и DemoBody: все члены пересылаются внутреннему объекту, LastFrame по одному правилу подстановки из заголовка файла (:3-5)
факты: мёртвый KnownBuildsCount (строка 59) | закрыта T112s-a5-d2 | счётчик используется тестом: tests/DanceLab.View.Tests/LoginEntryStepTests.cs:77 «ApplyKnownBuilds зовётся»
находка S4 первого круга (этап настройки сцены в восьми местах) | снимается задачей T112s-b12 | по заданию диспетчера: не выдаю, заново не подтверждаю

## Метрики

- node tools/code_size/code_size.ts 200: files: 1883; over 200: 0; 151-200: 250; total code lines: 156005
- наследование в рабочем коде игрока: 95 строк class X : Y вне Regression (реализации поверхностей, пересылки, WPF-элементы); virtual: 0 вхождений; пустых тел методов в рабочем коде: 0 (35 совпадений шаблона все вида is { }); NotImplementedException в tools/player и tests: 0
- NotSupportedException в src/DanceLab.Core: 2 (UtcSecondsConverter.cs:17, AttemptHistoryStore.cs:159), оба конвертера только записи, контракт документирован
- проверки конкретных классов источников: 0; остались только запросы умений IFaceBodyIdSource и IRecordDurationSource (PlayerSession.cs:76, MainWindow.Capture.cs:196, Regression/CaptureRegression.cs:101)
- прямых чтений DateTime.UtcNow/Now в рабочем коде игрока вне Clock.cs: 0 (проводка часов T112s-a6/a9 подтверждена)
- реализации IPoseSource: 3 (KinectPoseSource.cs:16, NuitrackPoseSource.cs:14, ReplayPoseSource.cs:17) плюс тестовая заглушка; у всех трёх Start и Stop с рабочими телами
- механика: grep « is [A-Z]» и « as » в tools/player вне визуального дерева WPF даёт только перечисления CommandKind (Band.cs:135, PauseBandLayout.cs:76) и PlayerSide (LoginDuoAnswers.cs:115), not-null образцы is { } и запросы умений; GetType() в рабочем коде только для диагностических строк (ElementLabels.cs:30, SessionJournal.cs:216)

## Проверено и чисто

- источники позы слоя захвата: базовый контракт IPoseSource (Frames.cs:202-218), умения отдельными интерфейсами, три реализации с рабочими Start/Stop, precondition скорости у ReplayPoseSource в конструкторе (:38-41), вне контракта интерфейса
- часы: IClock с одним членом (Clock.cs:16-20), SystemClock единственная рабочая реализация, пересылки ClockForward и AttemptClockForward (MainWindow.Card.cs:136-155, MainWindow.Play.cs:147-158) без пустых тел и без усиления предусловий
- демо-обёртки DemoBody и DemoDuoRun: полная пересылка членов, одно правило подстановки (AttemptDemoSurfaces.cs:1-5); пересылки AttemptBodyForward и AttemptDuoRunForward (MainWindow.Play.cs:114-146) полные
- хранилища и решатель ядра: статические классы без поверхности подстановки; броски InvalidDataException только на границе разбора (ProfileStoreReader.cs:36-92, AttemptHistoryLineParser.cs:65-101)
- заглушки тестов: на узких поверхностях, без NotImplementedException и без брошенных контрактов
- ветвление по типу реализации вместо контракта: не найдено вне визуального дерева WPF
- фейки и заглушки в продуктовом коде tools/player: не найдены

## Не подтвердил

- построчную сверку девяти тестовых видов ISceneSetupView с контрактом не делал: механика (броски, пустые тела, NotImplementedException) нарушений не дала
- T112s-b12 сливается параллельно с моим чтением (SceneSetup*, MainWindow.Flow.Scene.cs): мои находки на этих файлах не опираются; при расхождении файла с цитатой цитаты взяты из прочитанной версии
- поведенческий прогон невозможен (сбой среды с 08:36 01.01.2027): поведение подтверждено только чтением кода

вне чек-листа: нет.
