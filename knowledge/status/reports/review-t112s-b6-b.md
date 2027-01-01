# Ревью T112s-b6-b (первый контур)

Вердикт первого прохождения: блокирует (замечание 1). По правке 36a8caaa: не блокирует, см. раздел «Дополнение по правке 36a8caaa» в конце файла.
Замечаний первого прохождения 11: одно блокирующее (побочная правка меняет выход таблицы StatsTable), пять не блокирующих, пять заметок.
Копия C:/work/dancelab-wt/t112sb6b, ветка t112sb6b. Пути ниже внутри копии, если не сказано иное.

## Блокирует

1. Блокирующее. tools/player/StatsTable.cs:39: строка записи без показателей потеряла один столбец.
Было (git show main:tools/player/StatsTable.cs, строка 38): `+ "\t" + entry.Source + "\t-\t-\t-\t-\t-\t-");` (6 прочерков).
Стало в a74de84d (строка 39): `+ "\t" + entry.Source + "\t-\t-\t-\t-\t-");` (5 прочерков).
Заголовок StatsTable.cs:18 `seq\tgenre\tlevel\ttype\tsource\tdurationSec\ttempoRadPerSec\tlowPoseFrac\turnsPerMin\tarmsUpFrac\tstars` насчитывает 11 столбцов, полная строка StatsTable.cs:44-47 даёт 11, строка без показателей стала давать 10.
Внесено коммитом a74de84d (git show a74de84d:tools/player/StatsTable.cs, строка 39, уже 5 прочерков), в отчёте исполнителя не упомянуто. Нарушает требование 5 брифа (поведение продукта не меняется) и принцип 11 спецификации (specs/player/architecture.md:26). Исправление: вернуть шестой `\t-`.

## Стоит поправить

2. Не блокирующее. Вне исключений осталось чтение статического умолчания: tools/player/SceneSetup/SceneSetupState.cs:96 `public SceneSetupShowAccept SceneSetupAccept { get; } = new SceneSetupShowAccept(TuningSettings.DefaultHoldSec, SceneSetupHoldDriftDeg);`. Это тот же узор, что MainWindow.cs:169, который бриф перевёл на параметр; в перечень брифа место не попало, исполнитель его честно перечислил. Загрузчик перекрывает значение (tools/player/Startup/WindowSettingsLoader.cs:36), поведение прежнее. Решение ведущего: дополнить эту задачу или завести следующую. Той же семьи, вне четырёх шаблонов: tools/player/PreGameChrome.Profiles.cs:394 `private static int ListRowsPerPage => ProfilesLibrary.ListRowsPerPage;`.
3. Не блокирующее. Побочная переформатка и неточная формулировка отчёта. Коммит 91ca7ceb сжал прежний трёхстрочный вызов `band = new BandFrame(root, header, statusHint, contentPanel,` в одну строку (tools/player/PreGameChrome.cs:268); этот код задаче не принадлежал, а отчёт говорил о «компрессии строк сборки, добавленных этой же задачей». Там же PreGameChrome.cs:264: три оператора и комментарий в одной строке, тип был написан полностью `DanceLab.Core.Settings.TuningSettings`, хотя `using DanceLab.Core.Settings;` есть в файле (PreGameChrome.cs:45).
4. Не блокирующее. Тесты достают не всё. (а) Для доставки параметром метода (tools/player/RecordsCardFactory.cs:35 Create, tools/player/StatsTable.cs:25 Run) теста нет. (б) tests/DanceLab.View.Tests/DefaultsDeliveryTests.cs:94-104 WithoutParameter_DefaultScaleWorks сравнивает два пути одного класса (без параметра и с явным DifficultyScale.Default) и пройдёт, даже если конструктор параметр игнорирует; надёжнее сверить со значением из источника, entry.Stats.Difficulty(DifficultyScale.Default) в том же оформлении. (в) Строки 78-90 PassedScale_IsUsed проверяли только NotEqual и Contains, «сложность максимальная» из комментария значением не сверялась.
5. Не блокирующее. Класс RecordCardStateTestsDefaults на этой машине не идёт без WPF: заглушка создаёт `new TextBlock()` (DefaultsDeliveryTests.cs:46), оба теста падают по среде. Заголовок файла говорил «окно не создаётся»: это верно, но тест всё равно зависит от статики WPF. Нужен прогон ведущего на здоровой машине; в заголовке стоило оговорить зависимость.
6. Не блокирующее. Процесс: бриф требовал один коммит, в ветке было два кодовых (a74de84d не собирал тестовый проект: не хватало `using DanceLab.Core.Flow;`, добавлен в 91ca7ceb) и docs f6a169f5; в копии остался незачтённый файл (git status: `?? commit-msg-1.txt`).

## Заметки

7. Фильтр из дополнения `FullyQualifiedName~DefaultsDeliveryTests` не находит ничего: классы называются GestureHoldTestsDefaults и RecordCardStateTestsDefaults, имени файла в них нет. Вывод: «Нет тестов, соответствующих указанному фильтру тестовых случаев "FullyQualifiedName~DefaultsDeliveryTests" в C:\work\dancelab-wt\t112sb6b\tests\DanceLab.View.Tests\bin\Debug\net48\DanceLab.View.Tests.dll». Рабочий фильтр: `FullyQualifiedName~GestureHoldTestsDefaults|FullyQualifiedName~RecordCardStateTestsDefaults`.
8. В рабочем коде ни один вызов не передаёт значения явно (MainWindow.cs:90, MainWindow.Input.cs:218, MainWindow.Startup.cs:225, PreGameChrome.cs:321, PreGameChrome.Card.cs:189, RecordsLibrary.cs:54, StatsLaunch.cs:22, Program.cs:80 и :130): работают умолчания, затем WindowSettingsLoader.cs:30-40 ставит значения из файла. Бриф это допускает («или явной установкой из загрузчика»); параметры пока использует только тест.
9. Порядок инициализации не сломан: ни один инициализатор поля не читает settingsTuning и holdSec (PreGameChrome*: только методы, PreGameChrome.Settings.cs:146, 150, 226-231, 247-250), _holdText (TutorialView.cs:87, 120-126, 175), RitualLeader (MainWindow.Startup.cs:232, свойство с телом-выражением).
10. В таблице исполнителя строка «до» RecordCardState.cs:260 верна; в брифе и в knowledge/status/reports/solid-d.md:14 стоит :259, фактически 260.
11. Бюджет первого прохождения превышен на 2 вызова (18 при лимите 16): выгрузка доказательств дважды уходила в файл из-за размера, чтение файла упало по кодировке. В папке .pm читал только два названных брифом файла (бриф ревью и бриф задачи); противоречие с запретом «файлы .pm не читать» решено в пользу явного указания в пункте «Контракт».

## Ответы на вопросы 1-6

1. Требование 1 выполнено для всех 10 мест (слева строка «до» из брифа, справа где теперь):
   - PreGameChrome.Settings.cs:58: поле без инициализатора (:59), значение из параметра startupTuning (PreGameChrome.cs:262, присваивание :264).
   - PreGameChrome.Settings.cs:284: поле :286, holdSec = settingsTuning.HoldSec (PreGameChrome.cs:264).
   - MainWindow.cs:169: параметр sceneCheckHoldSec (:267), присваивание :270, первым в теле конструктора.
   - GestureController.cs:76: параметр :58, HoldSec = holdSec (:61), свойство :77.
   - Features/WindowRitualState.cs:16: параметр :19, RitualLeader = new RitualLeader(ritualHoldSec) (:21).
   - TutorialView.cs:74: параметр :84, текст строится в конструкторе (:87).
   - PreGameChrome.Profiles.cs:391: свойство экземпляра :392, значение из параметра profilesPerPage (PreGameChrome.cs:262, :264).
   - RecordCardState.cs:260: параметр :94, запасное значение :97, использование :265.
   - RecordsCardFactory.cs:33 и :55: параметр :35, запасное значение :37, использование :57.
   - StatsTable.cs:46: параметр :25, запасное значение :27, использование :47.
   Таблица «до и после» в отчёте исполнителя верна: строки «до» совпали с заголовками кусков диффа по всем десяти местам.
   Требование 2 выполнено: src/DanceLab.Core/Settings/TuningSettings.cs:18, ProfilesLibrary.cs:110, DifficultyScale.cs (:116) в диффе отсутствуют.
   Требование 3 выполнено: в tools/player/Features/AttemptParts.cs 0 вхождений четырёх шаблонов (grep, код возврата 1); пустой перечень в отчёте верен.
   Требование 4 выполнено частично: два класса, четыре теста (DefaultsDeliveryTests.cs:16-32 и :35-105), только доставка параметром конструктора; для параметра метода теста нет (пункт 4). Существующие тесты не правлены (в диффе только новый файл), их прохождение не подтверждено.
   Требование 5 нарушено в одном месте (пункт 1). Остальное без смены поведения: TuningSettings.Default построен из DefaultHoldSec (TuningSettings.cs:56 `public static TuningSettings Default { get; } = new TuningSettings(DefaultHoldSec);`), поэтому holdSec = settingsTuning.HoldSec (PreGameChrome.cs:264) равен прежнему TuningSettings.DefaultHoldSec; умолчания параметров те же константы; Regression, загрузчик и пути данных в диффе отсутствуют.
   Требование 6 выполнено: node tools/code_size/code_size.ts 200 из копики дал «files: 1876; over 200 code lines: 0; 151-200: 248; total code lines: 155253». Побочные правки были (пункты 1 и 3), дублей знаний нет.

2. Остаточные вхождения grep по четырём шаблонам в tools/player, с разбором:
   - Умолчания параметров (разрешено): GestureController.cs:58, MainWindow.cs:267, PreGameChrome.cs:262, TutorialView.cs:84, Features/WindowRitualState.cs:19.
   - Запасное значение в теле для ссылочных типов (эквивалент умолчания параметра: C# требует константу времени компиляции, а TuningSettings.Default и DifficultyScale.Default статические свойства, TuningSettings.cs:56, DifficultyScale.cs:116): PreGameChrome.cs:264, RecordCardState.cs:97, RecordsCardFactory.cs:37, StatsTable.cs:27.
   - Источник константы: ProfilesLibrary.cs:110 (объявление), :273, :284 (владелец пользуется своей константой).
   - Свойство экземпляра, больше не статическое: PreGameChrome.Profiles.cs:392 (объявление), :113 (чтение в методе).
   - Комментарии: RecordCardState.cs:91, RecordsCardFactory.cs:34.
   - Корень сборки: Startup/WindowSettingsState.cs:24 `public TuningSettings Tuning { get; set; } = TuningSettings.Default;` (хранилище состояния, перекрывается в WindowSettingsLoader.cs:30).
   - Вне исключений: одно, SceneSetupState.cs:96 (пункт 2).
   - Regression (исключено брифом): DuoRegression.cs:55, 139; E2eRegression.cs:58, 126; PreGameMenuRegression.cs:57, 58, 76, 85, 135; PreGameRegression.cs:51; PreGameTutorialStepsRegression.cs:51, 223; UiSettingsRegression.cs:42, 67; UiRegression.cs:108, 277; UiOpenRaceRegression.cs:40, 81.

3. Источники не переносились (см. требование 2), умолчания параметров взяты из них же. Поведение изменилось только в строке без показателей StatsTable (пункт 1).

4. В AttemptParts.cs статических умолчаний нет, перечень пуст обоснованно.

5. Новые тесты по коду умеют падать: PassedHoldSec_IsUsed (:20-24) да, при игнорировании параметра HoldSec остался бы 2.5; WithoutParameter_DefaultHoldSecWorks (:28-31) да, сверяет именно с TuningSettings.DefaultHoldSec; PassedScale_IsUsed (:78-90) да, через NotEqual; WithoutParameter_DefaultScaleWorks (:94-104) сам по себе нет, только в паре (пункт 4б).
   Прогон фильтром по двум классам, без сборки: тестов 4, пройдено 2, не пройдено 2:
   «Пройден DanceLab.View.Tests.GestureHoldTestsDefaults.WithoutParameter_DefaultHoldSecWorks [154 ms]»
   «Пройден DanceLab.View.Tests.GestureHoldTestsDefaults.PassedHoldSec_IsUsed [1 ms]»
   «Не пройден DanceLab.View.Tests.RecordCardStateTestsDefaults.WithoutParameter_DefaultScaleWorks [213 ms]»
   «Не пройден DanceLab.View.Tests.RecordCardStateTestsDefaults.PassedScale_IsUsed [2 ms]»
   Причина обоих падений, строки 96 и 80: «System.TypeInitializationException : Инициализатор типа "System.Windows.Controls.TextBlock" выдал исключение.», внутри «System.ComponentModel.Win32Exception : Недостаточно ресурсов памяти для обработки этой команды». Это сбой среды машины, не логика теста.

6. Лимит строк выдержан (см. требование 6). Побочные правки: StatsTable.cs:39 и переформатка PreGameChrome.cs:268. Дублирования знаний нет. Комментарии и имена правдивы, кроме двух мест: фраза отчёта о компрессии (пункт 3) и заголовок тестового файла о безоконности (пункт 5).

## Не подтверждено (первое прохождение)

- Инициализаторы полей MainWindow*, читающие sceneCheckFeature (его аргумент sceneCheckAccept, tools/player/MainWindow.SceneCheck.cs:22) до MainWindow.cs:270. Снято проверкой по правке 36a8caaa, см. дополнение ниже.
- Прохождение существующих тестов (полный набор запрещён).
- Чистота сборки (не собирал). В использованной сборке новые классы есть, они исполнялись.
- Итоговая строка сводки прогона в вырезку вывода не попала; приведены строки четырёх тестов.
- Утверждение отчёта о AttemptParts.cs:109, :131 (StopPoseParams параметром) не проверял.
- Переносит ли читатель StatsTable.cs:94, :112 короткую строку, не смотрел; пункт 1 от этого не зависит.

Просмотрено: .pm/briefs/audit/review-t112s-b6-b.md, .pm/briefs/t112s-b6-b.md, knowledge/status/reports/T112s-b6-b.md, knowledge/status/reports/solid-d.md, specs/player/architecture.md, дифф main...t112sb6b (12 файлов), tests/DanceLab.View.Tests/DefaultsDeliveryTests.cs, src/DanceLab.Core/Settings/TuningSettings.cs, grep по tools/player; вызовов: 18 (лимит 16)

## Дополнение по правке 36a8caaa

Вердикт по правке: не блокирует. Блокирующее замечание 1 снято. Из не блокирующих 2, 4, 5 сняты, 3 снято с оговоркой, 6 остаётся заметкой о процессе. Новых блокирующих нет, одно новое не блокирующее (пункт 12).

Снятие замечаний по номерам первого прохождения:
1. Снято. tools/player/StatsTable.cs:39: `+ "\t" + entry.Source + "\t-\t-\t-\t-\t-\t-");` (6 прочерков). Дифф файла против main (git diff -U0 main...HEAD -- tools/player/StatsTable.cs) содержит только три строки: подпись Run (:25), запасное значение шкалы (:27), строку Difficulty (:47); другие строки таблицы не менялись.
2. Снято. tools/player/SceneSetup/SceneSetupState.cs:97 `public SceneSetupShowAccept SceneSetupAccept { get; }`, конструктор :99-102 `public SceneSetupState(double acceptHoldSec = TuningSettings.DefaultHoldSec)`. Внутри файла SceneSetupAccept читается только в конструкторе (:101), инициализаторов поля с ним нет. Вызов MainWindow.cs:92 `new SceneSetupState()` не менялся, перекрытие загрузчиком WindowSettingsLoader.cs:36 на месте. Остаточных чтений вне исключений (Regression, умолчания параметров, корень сборки) по grep больше нет. ListRowsPerPage (PreGameChrome.Profiles.cs:394) оставлен: вне четырёх шаблонов брифа, остаётся в списке D6 за ведущим.
3. Снято с оговоркой. Тип сокращён до TuningSettings (PreGameChrome.cs:262, :264), неточность отчёта исправлена. Однострочник band (PreGameChrome.cs:268) оставлен ради лимита, и обоснование подтверждается: счёт тех же строк кода даёт в main 200, сейчас 199, возврат трёхстрочной формы даёт 201; node tools/code_size/code_size.ts 200 из копии: «files: 1876; over 200 code lines: 0; 151-200: 248; total code lines: 155300». Файл стоит у предела: следующее добавление потребует выноса, а не сжатия строк.
4. Снято. Тест на параметр метода есть: Create_PassedScale_IsUsed и Create_WithoutParameter_DefaultScaleWorks (tests/DanceLab.View.Tests/DefaultsDeliveryTests.cs:140 и :156, запуск в StaRunner) через фабрику с делегатами-ловушками звёзд; ожидания сверяются со значением источника stats.Difficulty(DifficultyScale.Default) и с литералом [5]. WithoutParameter_DefaultScaleWorks (:127) сверяет текст со значением источника, PassedScale_IsUsed (:111) сверяет литерал «Сложность 5/5». Отсутствие теста StatsTable.Run принято с обоснованием отчёта: Run требует файл каталога и корень эталонов, фикстуры в tests нет; способ доставки тот же, что в Create.
5. Снято. Заголовок тестового файла (строки 1-6) теперь прямо говорит, какие тесты идут без WPF, а какие зависят от статиков и падают на сбойной машине.
6. Остаётся заметкой: три кодовых коммита вместо одного (a74de84d, 91ca7ceb, 36a8caaa) и два служебных незачтённых файла в копии (git status: `?? commit-msg-1.txt`, `?? commit-msg-2.txt`).

Инициализаторы окна (пункт «Не подтверждено» первого прохождения закрыт). grep sceneCheckAccept и sceneCheckFeature по tools/player/MainWindow*.cs даёт только: объявление и присваивание в конструкторе (MainWindow.cs:169, :270); ленивое свойство (MainWindow.SceneCheck.cs:18 `private SceneCheckFeature? _sceneCheckFeature;`, :21-22 `sceneCheckFeature => _sceneCheckFeature ??= new SceneCheckFeature(` с аргументом sceneCheckAccept); другие ленивые свойства (MainWindow.Advisor.cs:23, MainWindow.Login.cs:41); тела методов (MainWindow.Journal.cs:61-62, MainWindow.Tutorial.cs:24, MainWindow.Flow.Scene.cs:108-111, 234-236, MainWindow.SceneCheck.cs:26-31); реализацию интерфейса (MainWindow.Settings.cs:92). Инициализаторов поля, читающих их прямо или через ленивые свойства historyFeature, sceneSetupFeature, tutorialFeature, login, нет: эти свойства вне своих объявлений используются только в телах методов (MainWindow.Advisor.cs:36, MainWindow.Login.cs:142, MainWindow.Flow.Login.cs:114, 116, 118). Доказательство в отчёте (MainWindow.SceneCheck.cs:18 и :21) верно.

Прогон по правке: фильтр FullyQualifiedName~TestsDefaults, без сборки; сборка свежая (DanceLab.View.Tests.dll и player.exe в bin/Debug/net48 датированы 13:36, коммит в 13:36:29, имена новых тестов в DLL есть). Тестов 8, пройдено 4, не пройдено 4:
«Пройден DanceLab.View.Tests.GestureHoldTestsDefaults.SceneSetupState_PassedHoldSec_IsUsed [158 ms]»
«Пройден DanceLab.View.Tests.GestureHoldTestsDefaults.SceneSetupState_WithoutParameter_DefaultHoldSecWorks [1 ms]»
«Пройден DanceLab.View.Tests.GestureHoldTestsDefaults.PassedHoldSec_IsUsed [1 ms]»
«Пройден DanceLab.View.Tests.GestureHoldTestsDefaults.WithoutParameter_DefaultHoldSecWorks [4 ms]»
«Не пройден DanceLab.View.Tests.RecordCardStateTestsDefaults.PassedScale_IsUsed»
«Не пройден DanceLab.View.Tests.RecordCardStateTestsDefaults.WithoutParameter_DefaultScaleWorks»
«Не пройден DanceLab.View.Tests.RecordCardStateTestsDefaults.Create_PassedScale_IsUsed»
«Не пройден DanceLab.View.Tests.RecordCardStateTestsDefaults.Create_WithoutParameter_DefaultScaleWorks»
Причина всех четырёх, строки 111, 127, 140, 156: «System.TypeInitializationException : Инициализатор типа "System.Windows.Controls.TextBlock" выдал исключение.» (для Create: "System.Windows.Controls.StackPanel"), внутри «System.ComponentModel.Win32Exception : Недостаточно ресурсов памяти для обработки этой команды». Это сбой среды машины, не логика тестов.

Новые замечания:
12. Не блокирующее. В разделе «По ревью» отчёта задачи нет результата сборки и тестов после правки, а форма отчёта брифа его требует. Косвенно сборка после правки была (даты файлов и имена тестов в DLL выше), чистота сборки (0 ошибок, 0 предупреждений) по журналу не подтверждена.

Не подтверждено по правке:
- Четыре теста RecordCardStateTestsDefaults на этой машине не исполнились до утверждений (падение по среде), их ожидания проверены только по коду. Литералы «Сложность 5/5» и [5] опираются на формулу DifficultyScale (вне моей области чтения) и ни разу не исполнены на здоровой машине; при расхождении упадут на полном прогоне ведущего.
- Итоговая строка сводки прогона в вырезку вывода не попала; приведены строки восьми тестов.
- Прохождение существующих тестов и чистота сборки: не проверялись (запреты роли).

Просмотрено по правке 36a8caaa: git show 36a8caaa (дифф четырёх файлов кода и тестов), раздел «По ревью» knowledge/status/reports/T112s-b6-b.md, git diff main...HEAD по tools/player/StatsTable.cs, grep по tools/player (MainWindow*.cs, SceneSetup/SceneSetupState.cs, остаточные шаблоны), node tools/code_size/code_size.ts 200; вызовов: 5 (лимит 6)
