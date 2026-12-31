# Факты: T112a3, три холста второй сцены (карта по коду, коммит c6c9bf08)

Статус: готово

## Вопрос 1: поля окна и создание

1. tools/player/MainWindow.cs:114: internal readonly GhostCanvas secondGhost = new GhostCanvas { ShowFloor = false, ShowLabels = false, ShowDirectionArrow = false, UserAtReferenceRoot = true }; xml-doc 111-113: вторая сцена второго вида, призрак эталона и человек под углом второй камеры; internal из-за Regression.
2. tools/player/MainWindow.cs:120-121: secondUserLeft и secondUserRight, те же настройки плюс ReferenceOpacity = 0 (своего эталона нет); xml-doc 116-119: слои игроков парной игры поверх secondGhost; internal из-за Regression (T109ze-b).
3. tools/player/MainWindow.cs:122: private readonly GhostCanvas[] secondSceneCanvases; комментарий: один массив на все тики, присваивает конструктор (S6, T109ze-b2).
4. tools/player/MainWindow.cs:270 (конструктор с 267): secondSceneCanvases = new[] { secondGhost, secondUserLeft, secondUserRight }.
5. tools/player/Startup/WindowViewParts.cs:45-47: secondGhost ставится в строку 1 сетки secondViewHost и добавляется в неё (media2 в строке 0).
6. tools/player/Startup/WindowViewParts.cs:51-56: слои создаются свёрнутыми (Collapsed), строка 1, добавляются после secondGhost, поверх него; комментарий 48-50: видимость ставит только правило окна (T109ze-a7).

## Вопрос 2: все места перечисления трёх холстов в tools/player

1. MainWindow.cs:270: единственный массив-список secondSceneCanvases.
2. MainWindow.Startup.cs:145-150, UpdateSecondSceneView (начало 142): foreach по secondSceneCanvases, каждому SetReference и SetFrame; вызов правила на строке 144.
3. MainWindow.Startup.cs:110: тик окна: ветка второй сцены включена проверкой secondGhost.Visibility == Visible.
4. MainWindow.Startup.cs:164-171, ShowSecondSceneLayers: читает secondGhost.Visibility (167), пишет видимость secondUserLeft/Right (169-170).
5. Features/SecondViewController.cs:171-174, ShowSecondScene (начало 169): угол второй камеры всем трём через инлайн-массив new[] { secondGhost, secondUserLeft, secondUserRight }; строка 176: видимость только secondGhost; строка 177: host.ShowSecondSceneLayers().
6. Features/SecondViewController.cs:56-58: линзы secondGhost/secondUserLeft/secondUserRight => host.Second*; строка 103: secondGhost.Height = layout.PartHeight (ApplyVideoLayout).
7. Features/RecordCardLoader.cs:92-95 и 102-105: foreach по SecondSceneCanvases(): SetLengths и SetGroundShift; строки 128-133: приватный итератор yield return secondGhost, secondUserLeft, secondUserRight.
8. Features/RecordCardHostBridge.cs:63-65: protected-линзы => host.Second* (мост карточки).
9. Features/CarrierEvents.cs:163-165, Media2Failed (начало 157): media2 сворачивается, host.secondGhost.Visibility = Visible, зовёт host.ShowSecondSceneLayers().
10. CarrierWindowHost.cs:29-30: пересылка ICarrierEventsHost.secondGhost => window.secondGhost и ShowSecondSceneLayers => window; слоя в интерфейсе больше нет (T112a1).
11. MainWindow.Views.cs:82-84: пересылка IViewsHost.SecondGhost/SecondUserLeft/SecondUserRight => поля окна.
12. MainWindow.Card.cs:78-80: пересылка IRecordCardHost.SecondGhost/SecondUserLeft/SecondUserRight => поля окна.
13. MainWindow.Play.cs:79: game.AttachSecondScene(secondGhost): вторая сцена кормится вместе с призраком.
14. MainWindow.Duo.cs:82-91: лямбды clearZoneGhostLeft/Right очищают и слои (SetUser(null, null)); строки 98-99: secondUserLeft/Right передаются в конструктор DuoZoneRenderer.
15. Features/DuoZoneRenderer.cs: поля 25-26, параметр ctor 40, присваивание 48-49, очистка 72-73, обход UpdateZoneSide 88-89.
16. Startup/StartupRecordShots.cs и Shots/GameScreenShots.cs: вхождений имён нет (grep в обоих регистрах).
17. Regression: UiStartGateRegression.cs:101-114 (видимость и границы secondGhost); DuoNoVideoRegression.cs:90-150 (видимость, yaw, якоря и кадры всех трёх); DuoPlayStartRegression.cs:203-232 (то же на старте пары); MediaRegression.cs:86-88 (видимость secondGhost).

## Вопрос 3: поверхности и их читатели

1. Features/ICarrierEventsHost.cs:18: из холстов остался только GhostCanvas secondGhost { get; } плюс ShowSecondSceneLayers(); secondUserLeft/Right сняты T112a1. Пишет Features/CarrierEvents.cs:164; пересылка CarrierWindowHost.cs:29; заглушка tests/DanceLab.View.Tests/CarrierEventsTests.cs:88.
2. Features/IViewsHost.cs:40-42: SecondGhost, SecondUserLeft, SecondUserRight. Читатель Features/SecondViewController.cs:56-58 (использование 103, 171-176); реализация MainWindow.Views.cs:82-84; заглушки tests: AngleRingTests.cs:138-140, ViewsFeatureTests.Helpers.cs:119-121.
3. Features/IRecordCardHost.cs:79-81: те же три члена. Читатели Features/RecordCardHostBridge.cs:63-65, далее RecordCardLoader.cs:92, 102, 130-132; реализация MainWindow.Card.cs:78-80; заглушки tests: RecordCardStartTests.Fakes.cs:112-114, RecordCardFeatureTests.Helpers.cs:123-125, RecordCardSpeedTests.Fakes.cs:152-154.

## Вопрос 4: тесты

1. CarrierEventsTests.cs: заглушка ICarrierEventsHost: строки 58 (поле SecondGhostValue), 66 (создание в SetupWpf), 88 (член интерфейса), всего 3 строки; только secondGhost; использование host.secondGhost на 218.
2. AngleRingTests.cs:138-140: заглушка IViewsHost, авто-свойства трёх холстов, 3 строки.
3. ViewsFeatureTests.Helpers.cs:119-121: заглушка IViewsHost, 3 строки (null!); обращения host.SecondGhost в тестах: SecondViewControllerTests.cs:116, 144, 170, 179, 182, 185, 225, 228; SecondViewControllerLayersTests.cs:27, 42, 48.
4. RecordCardStartTests.Fakes.cs: заглушка IRecordCardHost: поля 59-61 (3 строки) и члены интерфейса 112-114 (3 строки), всего 6.
5. RecordCardFeatureTests.Helpers.cs: поля 71-73 и члены 123-125, всего 6 строк.
6. RecordCardSpeedTests.Fakes.cs:152-154: члены интерфейса с инлайн-созданием new GhostCanvas(), 3 строки.
7. DuoZoneRendererTests.cs:26-27 и SecondSceneDuoTests.cs:192-193: фейковые аргументы DuoZoneRenderer, по 2 строки (только слои).
8. Прямые обращения к окну: SecondSceneDuoTests.cs:31-45, 74-77, 93-102, 123-132, 150-155, 171-183, 219-220; SecondSceneSoloTests.cs:33-43, 59-67, 71; SecondSceneLayersRuleTests.cs:28-35, 51-56, 74-81; LoginLayoutTests.cs:188, 204-214 (компоновка secondGhost).

## Вопрос 5: цена четвёртого холста второй сцены

11 файлов tools/player, 18 точек правки: MainWindow.cs:120-122 (новое поле) и 270 (массив); Startup/WindowViewParts.cs:51-56 (создание, сворачивание, строка, Children); MainWindow.Views.cs:83-84; Features/IViewsHost.cs:41-42; MainWindow.Card.cs:79-80; Features/IRecordCardHost.cs:80-81; Features/RecordCardHostBridge.cs:64-65; Features/RecordCardLoader.cs:130-132 (yield); Features/SecondViewController.cs:57-58 (линза) и 171 (инлайн-массив); MainWindow.Duo.cs:85, 90 (очистка) и 99 (ctor); Features/DuoZoneRenderer.cs:25-26, 40, 48-49, 72-73, 88-89. Плюс заглушки тестов: AngleRingTests.cs, ViewsFeatureTests.Helpers.cs, RecordCardStartTests.Fakes.cs, RecordCardFeatureTests.Helpers.cs, RecordCardSpeedTests.Fakes.cs, DuoZoneRendererTests.cs, SecondSceneDuoTests.cs.

## Вопрос 6: размеры файлов (node .pm/locfile.cjs, первое число)

MainWindow.cs 177; Features/SecondViewController.cs 192; Features/RecordCardLoader.cs 165; Features/IViewsHost.cs 48; Features/IRecordCardHost.cs 85; Features/CarrierEvents.cs 170; MainWindow.Startup.cs 182.

## Не подтвердил

1. Упоминаний трёх холстов в Startup/StartupRecordShots.cs и Shots/GameScreenShots.cs нет: имена не встречаются ни в одном регистре.
2. Чтение SecondViewController.cs:50-62 упало по таймауту; состав строк 56-58 подтверждён выводом grep (линзы через host.Second*).

## Заметки

1. Состояние после T112a1 и T112a8: ICarrierEventsHost держит один холст (secondGhost), слои через него не ходят; писатель видимости слоёв один, правило окна MainWindow.Startup.cs:164, контроллер и CarrierEvents только зовут его (SecondViewController.cs:177, CarrierEvents.cs:165).
2. Список трёх холстов живёт в трёх формах: массив окна (MainWindow.cs:270), итератор карточки (RecordCardLoader.cs:128) и инлайн-массив контроллера (SecondViewController.cs:171).
