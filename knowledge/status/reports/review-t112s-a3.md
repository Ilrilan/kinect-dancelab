# Ревью T112s-a3: способности источника позы (первый контур)

Копия C:/work/dancelab-wt/t112sa3, коммит e3f67191 (HEAD копии), 7 файлов, +114/-5.
Контракт сверен по C:/work/dancelab/specs/capture/index.md:116-119. Пути в ответах 1-6 от корня копии.

Вердикт: блокирующего нет. Поведение и контракт в порядке; осталась одна проверка конкретного класса того же рода вне двух названных в брифе мест (Стоит поправить, пункт 1).

Блокирует

Ничего.

Стоит поправить

1. Пропущенное место той же проверки. C:/work/dancelab-wt/t112sa3/tools/player/Regression/CaptureRegression.cs:101: `var duration = s?.Source is ReplayPoseSource replay ? replay.DurationSec : 0.0;`. Это приведение к конкретному классу ради того же DurationSec (принцип 4, specs/player/architecture.md:19). Файл компилируется в сборку игрока: tools/player/Player.csproj:1 `<Project Sdk="Microsoft.NET.Sdk">`, строк Compile Remove нет, второго csproj в tools/player нет. Бриф исполнителя (пункт 3) назвал только PlayerSession.cs:76 и MainWindow.Capture.cs:196, поэтому это не отступление от брифа, а дыра в его постановке. Если папка Regression считается кодом продукта, вопрос 1 брифа ревью не выполнен. Правка той же формы: `is IRecordDurationSource recorded ? recorded.DurationSec : 0.0`.
2. Устаревший комментарий. C:/work/dancelab-wt/t112sa3/tools/player/PlayerSession.cs:55: `лица (KinectPoseSource.FaceBodyId; источники без такой настройки`. Комментарий называет конкретный класс, а код в :76 теперь спрашивает способность IFaceBodyIdSource. Достаточно заменить имя на IFaceBodyIdSource.FaceBodyId.
3. Нет теста на рабочий путь потребителя. После правки сессия передаёт номер любому источнику с IFaceBodyIdSource, но проверены только источники (tests/DanceLab.Capture.Tests/PoseSourceAbilityTests.cs:19, :26) и путь «без способности» (tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs:191 `FaceBodyId_SourceWithoutSetting_DoesNotThrow`). Позитивный путь сеттера (PlayerSession.cs:76-79) не покрыт: заглушка tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs:201 объявляет только `private sealed class FakeSource : IPoseSource`. Раньше путь был непроверяем без сенсора, теперь дешёвая заглушка с IFaceBodyIdSource закроет его. Бриф этого не требовал, поэтому не блокирует.

Заметки

1. PoseSourceAbilityTests.cs:39-41 (`Assert.False(source is IFaceBodyIdSource);` `Assert.False(source is IRecordDurationSource);`) проверяет тестовую заглушку tests/DanceLab.Capture.Tests/FakeSource.cs:7, а не продуктовый источник без умения. Слова контракта «остальные источники её не реализуют» (index.md:116) про NuitrackPoseSource (src/DanceLab.Capture.Nuitrack/NuitrackPoseSource.cs:14) тестом не guarded; тестовый проект ссылается на Nuitrack (tests/DanceLab.Capture.Tests/DanceLab.Capture.Tests.csproj:15), проверка по типу возможна.
2. В рабочем дереве копии (git status --short): ` M knowledge/status/reports/T112s-a3.md` и `?? commit-msg-1.txt`. В коммите отчёт ещё со строкой «Статус: в работе», итоговый текст с результатами тестов не закоммичен; commit-msg-1.txt в коммит не попал.
3. XML-комментарий члена Frames.cs:215 не повторяет слова контракта index.md:117 «set пишет сессия игрока». Так как set это принятое отступление, строка в коде не помешает.
4. SourceWithAbility_AnswersCapabilityInterface (PoseSourceAbilityTests.cs:15-33) проверяет два несвязанных источника в одном тесте (Kinect по типу, Replay по экземпляру): при падении две причины сразу. Стиль.

Ответы по вопросам 1-6

1. Не подтвердилось полностью. `grep -rnE "(is|as) (KinectPoseSource|ReplayPoseSource)" tools/player src` даёт одну строку в коде: tools/player/Regression/CaptureRegression.cs:101 (см. Стоит поправить, 1). В src ноль. Других приведений нет: grep имён классов по tools/player даёт только конструкторы (PlayerSession.cs:114 `new KinectPoseSource("viewer")`, :128 `new ReplayPoseSource(path, speed, loop)`) и комментарии.
2. Подтверждается. Контракт index.md:116 `interface IFaceBodyIdSource`, :117 `int? FaceBodyId { get; set; }`, :118 `interface IRecordDurationSource`, :119 `double DurationSec { get; }`. Код: src/DanceLab.Capture/Frames.cs:213 `public interface IFaceBodyIdSource`, :216 `int? FaceBodyId { get; set; }`, :220 `public interface IRecordDurationSource`, :223 `double DurationSec { get; }`. Способность лица объявляет только src/DanceLab.Capture.Kinect/KinectPoseSource.cs:16 (существующий член :56 `public int? FaceBodyId { get; set; }`), длительности только src/DanceLab.Capture/ReplayPoseSource.cs:17 (член :86 `public double DurationSec => durationSec;`). NuitrackPoseSource.cs:14 `public sealed class NuitrackPoseSource : IPoseSource, IRawImageSource`. Grep имён способностей по tests находит только PoseSourceAbilityTests.cs:19, :26, :40, :41: ни одна заглушка их не объявляет.
3. Подтверждается по диффу. PlayerSession.cs:73-79: под lock `faceBodyId = value;`, затем `if (pose is IFaceBodyIdSource faceSource)` и `faceSource.FaceBodyId = value;`; заменился только тип шаблона, порядок прежний, без способности молча пропускается. MainWindow.Capture.cs:194-198: `double sec = ReplaySec();`, затем `var duration = s.Source is IRecordDurationSource recorded ? recorded.DurationSec : 0;`, затем SetStatus; тип результата по-прежнему double. Путь «без способности» в сессии закрыт прежним тестом tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs:191-197 (не менялся).
4. Подтверждается. Коммит csproj не трогает (в --stat их нет). tools/player/Player.csproj:10-15 ссылки прежние: DanceLab.Capture, DanceLab.Capture.Kinect, DanceLab.Capture.Nuitrack, DanceLab.Core, DanceLab.View, DanceLab.Voice. В csproj src/DanceLab.Capture строк ProjectReference нет. Using в затронутых файлах: MainWindow.Capture.cs:25 только `using DanceLab.Capture;` из проектов захвата; PlayerSession.cs:5-7 прежние (Kinect нужен для :114); Frames.cs:1-2 и ReplayPoseSource.cs:1-6 только System; в KinectPoseSource.cs дифф меняет одну строку 16, using не тронуты.
5. Подтверждается. Тесты спрашивают интерфейс: PoseSourceAbilityTests.cs:19 `Assert.Contains(typeof(IFaceBodyIdSource), typeof(KinectPoseSource).GetInterfaces());`, :26 `Assert.IsAssignableFrom<IRecordDurationSource>(source)`, :40-41 `Assert.False(source is ...)`. Два [Fact] (:15, :35), без Skip, #if, Conditional. `node tools/code_size/code_size.ts 200` из корня копии: `files: 1858; over 200 code lines: 0; 151-200: 247`.
6. Подтверждается. `git show --stat e3f67191`: 7 файлов (отчёт задачи, KinectPoseSource.cs, Frames.cs, ReplayPoseSource.cs, PoseSourceAbilityTests.cs, MainWindow.Capture.cs, PlayerSession.cs), commit-msg*.txt в коммите нет.

Не подтверждено

- Прогоны тестов (отчёт исполнителя: capture Tests Passed 95 Failed 0, view Tests Passed 2751 Failed 0) и сборка с TreatWarningsAsErrors: в этом ревью сборки и тесты не запускались.
- Поведение CaptureRegression.cs:101 в окне: player не запускался, вывод по чтению строки (значение и запасное 0.0 те же, что и в MainWindow.Capture.cs:196).
- Спека в копии: grep имён способностей по specs/capture/index.md копии даёт 0; контракт сверен по main, как велит бриф ревью (контракт дописывает ведущий после отчёта).

Просмотрено: дифф e3f67191 целиком (7 файлов), specs/capture/index.md:114-126, specs/player/architecture.md:19, tools/player/Player.csproj, tools/player/Regression/CaptureRegression.cs:92-104, tests/DanceLab.Capture.Tests/DanceLab.Capture.Tests.csproj, tests/DanceLab.Capture.Tests/FakeSource.cs:7, tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs:186-201, .pm/briefs/t112s-a3.md, отчёт исполнителя (вызовов инструментов: 7)
