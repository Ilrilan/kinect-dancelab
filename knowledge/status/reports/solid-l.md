# SOLID, буква L (подстановка подтипа), T112s

Статус: готово

принять с замечаниями

## Находки

№ | серьёзность | принцип или правило | доказательство | что не так | направление
1 | важно | Liskov (principles.md: «callers that test is ConcreteType or cast before calling»); эталон, поверхности узкие | контракт: tools/player/PlayerSession.cs:21 `private readonly IPoseSource pose;` и :51 `public IPoseSource Source => pose;`; нарушение: tools/player/PlayerSession.cs:76 `if (pose is KinectPoseSource kinect) { kinect.FaceBodyId = value; }`; тип: src/DanceLab.Capture.Kinect/KinectPoseSource.cs:16 `KinectPoseSource : IPoseSource, IRawImageSource` | умение задать тело для распознавания лица существует только у конкретного KinectPoseSource; PlayerSession ставит его проверкой типа, а источники Nuitrack и записи молча игнорируют значение (комментарий :55-57 подтверждает пропуск) | объявить умение на поверхности источника (отдельный интерфейс с FaceBodyId) и ставить его через IPoseSource без проверки типа
2 | желательно | Liskov: базовый тип неполон, вызывающий различает реализации | контракт: tools/player/PlayerSession.cs:51 (Source имеет тип IPoseSource); нарушение: tools/player/MainWindow.Capture.cs:196 `var duration = s.Source is ReplayPoseSource replay ? replay.DurationSec : 0;`; тип: src/DanceLab.Capture/ReplayPoseSource.cs:17 `ReplayPoseSource : IPoseSource` | отладочная строка статуса достаёт длину записи проверкой конкретного типа, потому что IPoseSource не несёт длительность; любой другой источник с известной длиной покажет 0 без ошибки | отдать длительность через поверхность источника или игроку при старте (--replay знает файл)
3 | желательно | Liskov: наследник бросает исключение там, где контракт базового требует работы (бриф, проверка 1) | src/DanceLab.Core/Profiles/AttemptHistoryStore.cs:155 и :170; src/DanceLab.Core/Profiles/ProfileStoreWriter.cs:150; src/DanceLab.Core/Scene/SceneFileWriter.cs:187 | четыре класса JsonConverter<DateTime> бросают NotSupportedException в Read (сообщение: «чтение идёт вручную через JsonDocument»); контракт System.Text.Json требует обе половины; сегодня не стреляет (JsonSerializer.Deserialize в этих файлах нет, замер пуст), но переиспользование опций записи на чтении бросит далеко от конвертеров | один общий конвертер только для записи (один тип вместо четырёх копий), контракт назван в имени типа

## Известно (файл facts-solid-known.md, переоткрытия нет)

- приведения хостов фичами к нужной поверхности: решено T112a4-b2/c2, строка 16
- заглушки тестов на узких поверхностях вместо всех членов: решено T112a5-d и T112a4-b, строка 20
- демо-кадры регрессий как члены рабочих поверхностей: решено T112a6, строка 32
- проверки регрессий читают поля окна напрямую: принято как есть, строка 34
- восемь копий приватной заглушки FakeSource: принято как есть, строка 35
- мёртвый KnownBuildsCount в заглушке LoginReturnTests: открыто T112a5-d2, строка 59
- подмены e2e разрешены как имитация сенсора: строка 77

## Метрики

- node tools/code_size/code_size.ts 200: files: 1857; over 200: 0; 151-200: 247; total code lines: 154135
- наследование рабочего кода игрока: 93 строки `class X : Y` (grep -rnE "class [A-Za-z0-9_]+ +: +[A-Z]" tools/player, без Regression/Shots): почти все это реализации поверхностей (виды I*View, хосты, пересылки) и три WPF-элемента (GhostCanvas, RootGrid, SceneCanvas); единственное классовое наследование: PlayerRun : UserBody (tools/player/PlayerRun.cs:16, UserBody.cs:17), у обоих нет virtual-членов
- ядро src/DanceLab.Core: 4 строки наследования, все JsonConverter (находка 3)
- virtual: 0 вхождений в объёме; пустых переопределений (multiline awk и однострочный grep): 0
- NotSupportedException: 4 (все в ядре, находка 3); NotImplementedException в tools/player и tests: 0
- as-приведения рабочего кода игрока: 26, все к типам визуального дерева WPF (Panel, Border, TextBlock, Button, DependencyObject); приведений хостов и фич мимо поверхностей: 0 (известное снято T112a4-b2/c2)
- is-проверки: все по визуальному дереву WPF, кроме двух проверок источника позы (находки 1 и 2)
- подменки попытки: DemoBody и DemoDuoRun (tools/player/Features/AttemptDemoSurfaces.cs:14-43) пересылают все члены своих интерфейсов (9 и 5) по одному правилу подстановки (:3-4); пересылки ClockForward, AttemptClockForward, DuoRunForward, AttemptBodyForward (MainWindow.Card.cs:136-177, MainWindow.Play.cs:114-158) без пустых тел

## Не подтвердил

- полную сверку поведения всех заглушек tests/DanceLab.View.Tests и tools/player/Regression с настоящими классами не делал: бюджет ушёл на замеры; известные пункты фактов (строки 20, 34, 35, 59, 77) остальное покрывают
- поведенческое «усиление предусловий» в каждом из 93 наследниках интерфейсов не читалось построчно; механические сигналы (броски, пустые тела, virtual, приведения) дали только находки выше

вне буквы: MainWindow.Flow.Login.cs:181 RegisterLoginFlowGuards с пустым телом зовётся из Startup/WindowCommandInput.cs:84 со всей широкой ILoginFlowNode, узел не используется: мёртвый крючок регистрации и лишний широкий параметр (буква I и единый источник).
