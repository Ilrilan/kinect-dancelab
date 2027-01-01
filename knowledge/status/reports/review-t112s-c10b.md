# Ревью T112s-c10b (первый контур)

Вердикт: не блокирует. Замечаний 7, блокирующих 0; из них 3 стоят правки (два как отдельная задача), 4 заметки.
Две просьбы брифа не выполнены по правилам роли (мутация с пересборкой и базовая линия до правки), см. «Не подтверждено».

Копия C:/work/dancelab-wt/t112sc10b, ветка t112sc10b: 471d17b3 (код и тесты), b76312a8 (отчёт задачи); main = 1ad779e.
Пути ниже даны от корня копии. Числа строк новые, если не указано «main».

## Блокирует

Пусто.

## Стоит поправить

1. Не блокирующее, вне рамок c10b (отдельной задачей). Две одинаковые реализации IRestartClockGuardOps над одним полем.
   tools/player/MainWindow.Card.cs:128 `void IRestartClockGuardOps.ClearRestartClockGuard() => restartState.ClockGuardUtc = DateTime.MinValue;` и :129 (Arm);
   tools/player/Features/AttemptOwnerHost.cs:134-135 с теми же телами.
   Логика не расходится (то же поле, те же значения), но операция владельца живёт в двух классах, а сеттер поля открыт:
   tools/player/Attempt/RestartState.cs:32 `public DateTime ClockGuardUtc { get; set; }`. Это правило единственного писателя и правило 7 AGENTS.md (одно знание в одном месте).
   Относительно main это шаг вперёд: писателей поля было три (два set окна и AttemptOwnerHost), стало два.
   Мой вариант (решение за ведущим): отдать фичам самого владельца хранилища. Класс RestartState (tools/player/Attempt/RestartState.cs:21, sealed) создаётся инициализатором поля раньше всех фич (tools/player/MainWindow.cs:99) и может сам реализовать IRestartClockGuardOps над своим полем, закрыв сеттер; окно и AttemptOwnerHost тогда только делегируют ему, реализация одна. Затрагивает файлы c10a и сущности попытки (задача c11a), поэтому не в этой задаче. Более дешёвый вариант: оставить реализацию окна, а строки AttemptOwnerHost.cs:134-135 перевести на вызов окна.

2. Не блокирующее. Мёртвый член: tools/player/MainWindow.Card.cs:129 `void IRestartClockGuardOps.ArmRestartClockGuard(DateTime nowUtc) => restartState.ClockGuardUtc = nowUtc;`.
   Через реализацию окна Arm не зовёт никто: единственный вызов Arm в tools/player это tools/player/Attempt/RestartMedia.cs:72 `owner.ArmRestartClockGuard(now);`, где owner это AttemptOwnerHost; фичи зовут только Clear (RecordCardSpeed.cs:121, ViewsFeature.cs:225). Член обязан интерфейсу, уходит вместе с замечанием 1.

3. Не блокирующее. Слабая опора на значение: tests/DanceLab.View.Tests/RecordCardSpeedTests.cs:79 `Assert.Equal(DateTime.MinValue, r.Guard);` не может упасть при снятом вызове, потому что поле заглушки не предустановлено: tests/DanceLab.View.Tests/RecordCardSpeedTests.Fakes.cs:123 `public DateTime RestartClockGuardUtcValue;` (умолчание и есть MinValue).
   Тест держится только на :80 `Assert.Contains("ClearRestartClockGuard", r.GuardLog);`. Этого достаточно, но симметрично GhostYaw (tests/DanceLab.View.Tests/ViewsFeatureTests.GhostYaw.cs:46 `RestartClockGuardUtcValue = DateTime.UtcNow`) стоит предустановить поле и здесь.

## Заметки

4. Неточности file:line в отчёте задачи (knowledge/status/reports/T112s-c10b.md в копии). Строка 11: «MainWindow.Card.cs:121» для объявления интерфейса, фактически объявление в tools/player/MainWindow.Card.cs:21, а на строке 121 `string? IRecordCardLoaderHost.ViewCamera => viewCamera;` (в строке 40 отчёта цифра верная). Строка 84: «RecordCardCarrierViewTests.cs:153/:168» для мест конструирования, фактически 155 и 170.
5. Заглушка CarrierSpeedHost не записывает вызовы операций: tests/DanceLab.View.Tests/RecordCardCarrierViewTests.cs:115-116, тела в одну строку без журнала; пункт 4 брифа просит журнал. Утверждений по часам в этом классе нет, на поведение не влияет.
6. Комментарий tools/player/Attempt/IRestartStateOps.cs:3 называет писателем только AttemptOwnerHost; после c10b у IRestartClockGuardOps есть вторая реализация (окно). Файл трогать было запрещено, поправить вместе с замечанием 1.
7. В тестах остались два set-члена с тем же именем у заглушек другой поверхности (ITrackClockHost), вне рамок задачи: tests/DanceLab.View.Tests/TrackClockTests.cs:33 и tests/DanceLab.View.Tests/ClockTests.B1.cs:28 `public DateTime RestartClockGuardUtc { get; set; }`, записи TrackClockTests.cs:87, :108.

## Ответы на вопросы

Вопрос 1. Детекторы в копии.
- `grep -rnE "RestartClockGuardUtc *\{[^}]*set" tools/player` -> 0 строк (exit=1).
- `grep -rnE "restartClockGuardUtc *=|RestartClockGuardUtc *=" tools/player/Features` -> 1 строка: tools/player/Features/CarrierEvents.cs:86 `else if (reopened && host.RestartClockGuardUtc == DateTime.MinValue)`. Это сравнение (==), не запись; шаблон из брифа ловит == наравне с =.
- Тот же шаблон с исключением ==: `grep -rnE "restartClockGuardUtc *= *[^=]|RestartClockGuardUtc *= *[^=]" tools/player/Features` -> 0 строк (exit=1).
- Члены только для чтения: tools/player/Features/IViewsHost.cs:40 и tools/player/Features/IRecordCardSpeedHost.cs:22 `DateTime RestartClockGuardUtc { get; }`. Явные реализации окна потеряли set: tools/player/MainWindow.Views.cs:82 и tools/player/MainWindow.Card.cs:123 `=> restartState.ClockGuardUtc;`. Остатков имени переходника restartClockGuardUtc в tools/player и tests нет (grep, exit=1).
- Тот же детектор по tests даёт 2 строки, обе вне рамок (заметка 7).

Вопрос 2. Писатели.
- RecordCardSpeed: старое (main) tools/player/Features/RecordCardSpeed.cs:120 `restartClockGuardUtc = DateTime.MinValue;`, новое :121 `guardOps.ClearRestartClockGuard();`. Соседи те же: сверху блок `if (musicEnded) { ... host.MusicTailClock.SetRate(...) }` (114-119), снизу `RecomputeStopPoseIntervals();` (новая 125, старая 124), далее `ApplySpeedSound();`.
- ViewsFeature: старое (main) tools/player/Features/ViewsFeature.cs:224 `restartClockGuardUtc = DateTime.MinValue;`, новое :225 `guardOps.ClearRestartClockGuard();`. Соседи те же: сверху `switchingCamera = true;` (224), снизу `currentVideoFile = newPath;` (226).
- Старое тело писало через переходник `set => host.RestartClockGuardUtc = value`, то есть окном в restartState.ClockGuardUtc; новое пишет окно (MainWindow.Card.cs:128). Поле и значение те же.
- Чтение прежнее: явные get-теры окна возвращают то же поле (MainWindow.Views.cs:82, MainWindow.Card.cs:123: из `{ get => ...; set => ...; }` стало `=> ...`), прочие читатели не менялись (tools/player/CarrierWindowHost.cs:33, tools/player/MainWindow.Startup.cs:283, tools/player/TrackClock.cs:179, tools/player/Features/CarrierEvents.cs:86).
- Переходники: в main по одному, tools/player/Features/ViewsFeature.cs:149 и tools/player/Features/RecordCardSpeed.cs:74 `private DateTime restartClockGuardUtc { get => host.RestartClockGuardUtc; set => host.RestartClockGuardUtc = value; }`, использовались только для записи (224 и 120). В копии оба удалены. Нового хранилища значения нет: новые поля только `guardOps` (ViewsFeature.cs:68, RecordCardSpeed.cs:50), это ссылка на поверхность.

Вопрос 3. Передача поверхности.
- Способ для обеих фич: параметр конструктора; метод передачи не применялся, тест на два шага не требуется.
- ViewsFeature: tools/player/MainWindow.Views.cs:44-45 `internal ViewsFeature viewsFeature => _viewsFeature ??= new ViewsFeature(this, this, game, preGame, () => recordCard, () => attemptFeature, () => mediaFeature, this);`
- RecordCardSpeed: внутри RecordCardFeature. tools/player/MainWindow.Card.cs:37-39 (MakeRecordCard) `new RecordCardFeature(this, preGame, game, () => attemptFeature, () => mediaFeature, () => historyFeature, () => viewsFeature, () => login, this, this, this, ...)`, далее tools/player/Features/RecordCardFeature.cs:93 `speed = new RecordCardSpeed(speedHost, preGame, game, attempt, media, guardOps);`
- Порядок. Объект операций это само окно, хранилище создаётся инициализатором поля tools/player/MainWindow.cs:99 `internal readonly RestartState restartState = new RestartState(new StopwatchLike());`, то есть до тела конструктора. Самый ранний путь записи идёт из конструктора окна: MainWindow.cs:300-304 (WindowChromeSetup.ApplyWindowChrome, MakeDebugPanel, SubscribeDebugPanel, MakeCameraRing, SubscribeUiButton) -> tools/player/Startup/WindowChromeSetup.cs:62 `window.OnSpeedChanged(window.opts.Speed ?? 1.0);` -> tools/player/MainWindow.Card.cs:50 `internal void OnSpeedChanged(double value) => recordCard.SetSpeed(value);` -> RecordCardSpeed.cs:121. Это и есть случай T112s-c8a (фича создаётся в конструкторе окна), но нужный объект здесь окно, и оно вместе с restartState уже существует. Пути записи раньше нет: конструкторы фич только запоминают параметры (RecordCardSpeed.cs:57-64, ViewsFeature.cs:77-82), SwitchAngle зовут только команда потока и регрессионные сценарии. Не блокирует.
- Совпадение с AttemptOwnerHost: тела идентичны буквально (MainWindow.Card.cs:128-129 и AttemptOwnerHost.cs:134-135), поле и значения те же. Второго писателя с расходящейся логикой нет; есть второй класс-писатель с той же логикой (замечание 1).
- Можно ли отдать фичам AttemptOwnerHost лениво: не без риска. AttemptOwnerHost создаётся только внутри графа попытки, tools/player/Features/AttemptParts.cs:122 `ownerHost = new AttemptOwnerHost(host, restartState, carrierState, state, soloBody, mediaActions, views, ...)`. ViewsFeature.SwitchAngle попытку не создаёт, ленивая передача собрала бы граф попытки при смене ракурса, в том числе на свежем окне в регрессиях (tools/player/Regression/CatalogRingCardsRegression.cs:69, DuoNoVideoRegression.cs:176, UiOpenRaceAngleRegression.cs:130): это изменение поведения. В RecordCardSpeed.SetSpeed граф попытки и так создаётся соседней строкой 125 (RecomputeStopPoseIntervals -> Attempt); ленивый вариант перенёс бы создание на строку раньше, до снятия окна, то есть изменил бы порядок относительно соседних инструкций (пункт 3 требований). Вывод: в рамках запретов задачи (не трогать IRestartStateOps, AttemptOwnerHost, сущности попытки) собственная реализация окна единственный вариант, точно сохраняющий поведение. В принципе возможен и один писатель, вариант в замечании 1.

Вопрос 4. Тесты (статически, по диффу).
- Заглушки потеряли только set и держат значение в поле: tests/DanceLab.View.Tests/RecordCardSpeedTests.Fakes.cs:136 `DateTime IRecordCardSpeedHost.RestartClockGuardUtc => RestartClockGuardUtcValue;` (:112 класс), ViewsFeatureTests.Helpers.cs:152 (:113 класс), RecordCardFeatureTests.Helpers.cs:143, RecordCardCarrierViewTests.cs:114, AngleRingTests.cs:161, RecordCardStartTests.SplitHostFakes.cs:130.
- Заглушка операций пишет журнал и обнуляет то же поле: RecordCardSpeedTests.Fakes.cs:138 `void IRestartClockGuardOps.ClearRestartClockGuard() { GuardLog.Add("ClearRestartClockGuard"); RestartClockGuardUtcValue = DateTime.MinValue; }`, ViewsFeatureTests.Helpers.cs:154, RecordCardFeatureTests.Helpers.cs:144 (журнал в общем Log). Исключение в заметке 5.
- Прежние утверждения сохранены: в диффе tests нет удалённых строк с Assert; добавлены три: RecordCardSpeedTests.cs:80 и ViewsFeatureTests.GhostYaw.cs:58-59 `Assert.Equal(DateTime.MinValue, host.RestartClockGuardUtcValue);`, `Assert.Contains("ClearRestartClockGuard", host.GuardLog);`. Остальные правки тестов это подстановка аргумента конструктора (11 мест в RecordCardSpeedTests.cs, 2 в RecordCardCarrierViewTests.cs, 3 в ViewsFeatureTests, 1 в RecordCardFeatureTests.Helpers.cs:183).
- Умение падать (рассуждением, не прогоном): без вызова в ViewsFeature падают GhostYaw.cs:58-59 (поле предустановлено в :46); без вызова в RecordCardSpeed падает RecordCardSpeedTests.cs:80, а :79 не падает (замечание 3).
- RecordCardStartTests.SplitHostFakes.cs:130 с этим хостом RecordCardSpeed не строится (поиск `new RecordCardSpeed(` по tests и tools/player), комментарий правдив.

Вопрос 5. Прогон без сборки (--no-build, `export DOTNET_CLI_UI_LANGUAGE=en`), копия на tip.
- Бинарники актуальны: tests/DanceLab.View.Tests/bin/Debug/net48/DanceLab.View.Tests.dll от 2027-01-01 19:17:29, моложе всех .cs в tools/player, tests/DanceLab.View.Tests, src.
- `dotnet test tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj --no-build --filter "(FullyQualifiedName~ViewsFeature&FullyQualifiedName!~GhostYaw)|FullyQualifiedName~RecordCardCarrierViewTests" -v n --nologo` -> `Passed!  - Failed:     0, Passed:    25, Skipped:     0, Total:    25, Duration: 295 ms - DanceLab.View.Tests.dll (net48)`
- `dotnet test ... --no-build --filter "FullyQualifiedName~GhostYaw" -v n --nologo` -> `Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 7 ms - DanceLab.View.Tests.dll (net48)`
- Итого 27 passed, 0 failed; провалов утверждений нет, потому что падений нет.
- До правки: не гнал (см. «Не подтверждено», пункт 2).

Вопрос 6. Гигиена.
- `node tools/code_size/code_size.ts 200` -> `files: 1915; over 200 code lines: 0; 151-200: 255; total code lines: 157739`. По физическим строкам три тронутых файла длиннее 200 (ViewsFeature.cs 281, RecordCardFeature.cs 214, MainWindow.Card.cs 208), лимит проекта считается по строкам кода.
- История: `git diff --name-status main...t112sc10b` -> 1 A (отчёт задачи, вторым коммитом) и 14 M, новых файлов кода нет, ничего не забыто. `git status --porcelain` копии до и после ревью одинаков: только `?? commit-msg-1.txt`, `?? commit-msg-2.txt` (по брифу задачи их не коммитят).
- Посторонних правок нет: все 14 файлов это два интерфейса, две фичи, их обёртка RecordCardFeature, окно и 8 тестовых файлов, реализующих изменённые интерфейсы или строящих фичи.
- Комментарии правдивы (IRecordCardSpeedHost.cs:10-12, MainWindow.Card.cs:125-127, RecordCardFeature.cs:93, SplitHostFakes.cs:130, AngleRingTests.cs:161); отстающий комментарий IRestartStateOps.cs:3 в заметке 6.
- Отчёт задачи не утверждает лишнего: сверенные ссылки совпадают, кроме двух (заметка 4); детектор требования 2 описан честно (1 строка, сравнение). Перерасход бюджета исполнителем указан им самим (строки 143-149 отчёта: около 100 вызовов против 25).

## Не подтверждено

1. Мутация из вопроса 4 (снять вызов, показать падение, вернуть, пересобрать): не выполнял. Правила этой роли: только чтение, без правок и сборок (AGENTS.md: ревьюер ничего не правит). Просьба выходит за рамки роли, её стоит отдать критику второго круга или исполнителю. Копия не тронута, статус до и после одинаков.
2. Базовая линия до правки: не гналась. В MAIN сборка старше исходников: DanceLab.View.Tests.dll от 2027-01-01 18:21:41, моложе её AttemptPlayback.cs, AttemptRestart.cs, AttemptViewParts.cs, IAttemptView.cs, ICarrierDiagnostics.cs (tools/player/Attempt). Собирать роли запрещено. Числа исполнителя (до: 21 failed, 40 passed; после: 29/20/19/29/18/22 failed, все среда) не проверял.
3. STA-классы RecordCardSpeedTests, RecordCardStartTests, RecordCardFeatureTests и класс AngleRingTests не гнал: создают элементы WPF (RecordCardSpeedTests.Fakes.cs:115 `new TextBlock`, RecordCardFeatureTests.Helpers.cs:39, AngleRingTests.cs:127-137). Сборка «0 ошибок, 0 предупреждений» независимо не подтверждена (не собирал); косвенно: dll моложе исходников, тесты грузятся и идут.
4. Строку создания attemptFeature MainWindow.Play.cs:53 из отчёта исполнителя не открывал; подтверждено только место создания AttemptOwnerHost (AttemptParts.cs:122) и путь первой записи.

Просмотрено: дифф main...t112sc10b целиком (15 файлов), IRestartStateOps.cs, AttemptOwnerHost.cs:132-135, RestartState.cs:21,32, MainWindow.cs:99,267-337, WindowChromeSetup.cs:50,62, AttemptParts.cs:122, бриф задачи, отчёт исполнителя, solid2-i.md:15 - 15 вызовов

## Дополнение после правки (второй заход)

Вердикт: не блокирует, к слиянию готово. Новых замечаний 3, все не блокирующие. Из первых семи снято 5 (1, 3, 4, 5, 6), причём замечание 1 снято с остатком (публичный сеттер, новое замечание 8); замечание 2 осталось по необходимости интерфейса, замечание 7 признано вне рамок.

Смотрено: та же копия, merge-base с main = 0f279ce9 (HEAD main). Коммиты над main: dd429f07 (код раунда 1 после перебазировки), b0b97518 (отчёт), 332d65f9 (код по ревью), d125eb23 (отчёт раунда). В этом заходе роль только чтение: сборку и тесты не запускал, правок не делал. `git status --porcelain` копии: только `?? commit-msg-1.txt` ... `commit-msg-4.txt`.

### Что снято

- Замечание 1 (две копии логики записи): операции переехали в состояние. tools/player/Attempt/RestartState.cs:37 `public void ClearClockGuard() => ClockGuardUtc = DateTime.MinValue;`, :40 `public void ArmClockGuard(DateTime nowUtc) => ClockGuardUtc = nowUtc;`. Обе реализации стали пересылками без логики: tools/player/MainWindow.Card.cs:130-131 и tools/player/Features/AttemptOwnerHost.cs:135-136 `void IRestartClockGuardOps.ClearRestartClockGuard() => restartState.ClearClockGuard();`.
- Замечание 2 (мёртвый Arm в окне): член остался, потому что его требует IPlaybackOwner : IRestartClockGuardOps; теперь это пересылка без логики. Отдельной работы не стоит.
- Замечание 3 (слабое утверждение): tests/DanceLab.View.Tests/RecordCardSpeedTests.cs:75 `host.RestartClockGuardUtcValue = DateTime.UtcNow;`; tests/DanceLab.View.Tests/RecordCardCarrierViewTests.cs:155 предустановка, :161-162 утверждения значения и журнала.
- Замечание 4 (строки отчёта): исправлены; сверено, места конструирования tests/DanceLab.View.Tests/RecordCardCarrierViewTests.cs:156 и :173 совпадают с фактом.
- Замечание 5 (журнал CarrierSpeedHost): tests/DanceLab.View.Tests/RecordCardCarrierViewTests.cs:115-117, GuardLog и записи в обеих операциях.
- Замечание 6 (комментарий IRestartStateOps): обновлён, tools/player/Attempt/IRestartStateOps.cs:4-5.
- Замечание 7 (set у заглушек ITrackClockHost): не делалось, другая поверхность, вне рамок; согласен.

### Новые замечания

8. Не блокирующее, стоит поправить. tools/player/Attempt/RestartState.cs:33 `public DateTime ClockGuardUtc { get; set; }`: сеттер остался публичным, и слова комментария «Пишется только операциями ниже» (:31-32) держатся только на договорённости. Внешних записей нет (команда в ответе на вопрос 1), значит `private set` безопасно и отдаёт правило компилятору. Одна строка, можно в этой же задаче.
9. Не блокирующее, заметка. В сообщении ведущего методы названы добавленными в IRestartStateOps; фактически они в классе RestartState, а в файле интерфейса изменился только комментарий-заголовок (tools/player/Attempt/IRestartStateOps.cs:4-5). Отчёт задачи говорит правильно. Для кода это лучше: заглушки интерфейса менять не пришлось.
10. Не блокирующее, заметка. После перебазировки в отчёте задачи (knowledge/status/reports/T112s-c10b.md в копии) устарели ссылки на MainWindow.Views.cs: строки отчёта 15 и 46 (44 и 44-45, фактически tools/player/MainWindow.Views.cs:41-42), строки 29 и 39 (82, фактически :79).

### Ответы по вопросам

Вопрос 1. Подтверждается.
- Поле пишется только состоянием: `grep -rnE "ClockGuardUtc *= *[^=]" tools tests src --include=*.cs` даёт присваивания только в tools/player/Attempt/RestartState.cs:37 и :40; остальные совпадения это выражения-чтения (`=>`) и комментарии.
- Пересылки не содержат логики: tools/player/MainWindow.Card.cs:130-131, tools/player/Features/AttemptOwnerHost.cs:135-136, тела `=> restartState.ClearClockGuard();` и `=> restartState.ArmClockGuard(nowUtc);`.
- Поведение то же: место вызова не менялось, tools/player/Features/ViewsFeature.cs:225 между `switchingCamera = true;` (224) и `currentVideoFile = newPath;` (226); tools/player/Features/RecordCardSpeed.cs:121 перед `RecomputeStopPoseIntervals();` (125). Значение то же (MinValue) в тот же момент, добавился один вызов без логики. Путь AttemptOwnerHost (tools/player/Attempt/RestartMedia.cs:43, :72, tools/player/Attempt/PrepareCountdown.cs:62) идёт в те же два метода состояния.
- Детекторы по-прежнему пустые: `grep -rnE "RestartClockGuardUtc *\{[^}]*set" tools/player` -> exit=1; `grep -rnE "restartClockGuardUtc *= *[^=]|RestartClockGuardUtc *= *[^=]" tools/player/Features` -> exit=1.
- Остаток один: публичный сеттер (замечание 8).

Вопрос 2. Достаточно для «тесты умеют падать»; «не подтверждено до перезагрузки машины» нужно записать про другое, про зелёность самих STA-классов.
- Оба места записи покрыты безоконными тестами, и падение без вызова следует из кода. ViewsFeature: tests/DanceLab.View.Tests/ViewsFeatureTests.GhostYaw.cs:46 предустановка, :58-59 утверждения. RecordCardSpeed: tests/DanceLab.View.Tests/RecordCardCarrierViewTests.cs:155 предустановка, :161 `Assert.Equal(DateTime.MinValue, host.RestartClockGuardUtcValue);`, :162 `Assert.Contains("ClearRestartClockGuard", host.GuardLog);`. Тип падения из отчёта (Assert.Equal Failure: Values differ) соответствует первым из этих утверждений; числа отчёта сходятся (1 из 2 и 1 из 13 упали, 2 из 2 и 15 из 15 зелёные после возврата).
- Класс RecordCardSpeedTests создаёт элементы WPF (tests/DanceLab.View.Tests/RecordCardSpeedTests.Fakes.cs:115 `new TextBlock`), поэтому его зелёность, как и зелёность RecordCardStartTests и RecordCardFeatureTests, по требованию 4 брифа задачи остаётся «не подтверждено до перезагрузки машины». Внутри этого класса оба утверждения теперь умеют падать (RecordCardSpeedTests.cs:75, :80-81).
- Снимать и возвращать вызов сам не повторял (в этом заходе без правок и сборки), суждение по коду и отчёту.

Вопрос 3. Перебазировка выполнена верно.
- Файлы, которых касались обе стороны: tools/player/MainWindow.Card.cs, tools/player/MainWindow.Views.cs, tests/DanceLab.View.Tests/RecordCardFeatureTests.Helpers.cs, tests/DanceLab.View.Tests/AngleRingTests.cs, tests/DanceLab.View.Tests/RecordCardStartTests.SplitHostFakes.cs. `git diff main t112sc10b` по ним содержит только правки c10b: каждая удалённая строка это прежний вид члена или вызова, каждая добавленная это c10b; отменённых строк main нет.
- Конфликты решены объединением правильно. tools/player/MainWindow.Card.cs:37-39: третий `this` для RecordCardFeature и `this` как ISecondSceneView для RecordCardLoader, порядок аргументов сходится с tools/player/Features/RecordCardLoader.cs:26-29. tests/DanceLab.View.Tests/RecordCardFeatureTests.Helpers.cs:179-180: `new StubSecondSceneView()` от c6e в загрузчике и третий `host` для фичи, сигнатура tools/player/Features/RecordCardFeature.cs:77-80.
- Второй раз та же строка не появилась: `grep -aE "^.{45,}$" <файл> | sort | uniq -d` и `grep -aE "^using " <файл> | sort | uniq -d` пусты для трёх слитых файлов; в диффе против main каждая изменённая строка встречается один раз.
- Члены только для чтения на месте: tools/player/Features/IViewsHost.cs:40, tools/player/Features/IRecordCardSpeedHost.cs:22 `DateTime RestartClockGuardUtc { get; }`; чтение окна tools/player/MainWindow.Views.cs:79, tools/player/MainWindow.Card.cs:123. Операции вида c6e в диффе против main стоят контекстом, то есть не тронуты.
- Для справки: точка ответвления первого круга d25ddf0f старше, чем main на тот момент (1ad779e); `git diff --stat d25ddf0f 1ad779e` по файлам первого круга пуст, значит старые тела из первого захода взяты верно.
- `node tools/code_size/code_size.ts 200` -> `files: 1916; over 200 code lines: 0; 151-200: 255; total code lines: 157780`.

Вопрос 4. Не сняты из первых: замечание 2 (Arm в окне, член обязан интерфейсу, теперь пересылка) и замечание 7 (set у заглушек другой поверхности, вне рамок); остаток замечания 1 вынесен в замечание 8. Слияние ни одно из них не блокирует: поведение не меняется, правило единственного писателя выполнено по факту (внешних записей в поле нет), закрытие сеттера можно сделать одной строкой в этой же задаче или при следующем касании файла.

### Не подтверждено

1. Мутацию и прогоны раунда не повторял: в этом заходе роль только чтение, без правок, сборки и тестов.
2. Зелёность STA-классов RecordCardSpeedTests, RecordCardStartTests, RecordCardFeatureTests не подтверждена до перезагрузки машины. Прогон после перебазирования (29 failed, 32 passed из 61, все среда) известен только из отчёта; мой прогон первого круга (27 passed) был до перебазирования.
3. Сборка «0 ошибок, 0 предупреждений» после правки и перебазировки по отчёту, не проверял.
4. tools/player/MainWindow.Play.cs:53 не открывал, как и в первом заходе.

Просмотрено: диффы 332d65f9 и d125eb23, диапазон 471d17b3..dd429f07 (stat), diff main..t112sc10b по 5 общим файлам, RestartState.cs, IRestartStateOps.cs, MainWindow.Card.cs, MainWindow.Views.cs, AttemptOwnerHost.cs, ViewsFeature.cs, RecordCardSpeed.cs, RecordCardFeature.cs, RecordCardLoader.cs, RecordCardCarrierViewTests.cs, отчёт задачи (ссылки) - 5 вызовов
