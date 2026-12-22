# A1: ядро — таблица вариантов, Rows/Find (этап A)

- Дата: 2026-12-22, исполнитель: implementer (A1).
- Копия: C:\work\dancelab-wt\flowa1, ветка flowa1, база 0394f40.
- Контракт: specs/player/trial-architecture-change.md, этап A, задача A1.
- Статус: ЗАВЕРШЕНА (в пределах задачи), отчёт дан ПМ в ответе задачи.

## Сделано

1. FlowModel.cs: у FlowEdge и FlowStep последний позиционный параметр `string? Guard = null`
   (после AlsoTo); XML-комментарии дополнены (Guard — имя условия из PlayerFlow.Guards или
   null; на этапе A всегда null; AlsoTo и составные цели временно до этапа B).
2. PlayerFlow.cs: тип таблицы — IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey,
   IReadOnlyList<FlowEdge>>>; Row кладёт список из одной строки; добавлены Guards и
   CollectGuards (сборка из таблицы, как Actions); Actions и States собираются по спискам.
3. PlayerFlow.Screens/Play/PlayStart/PlayPause/PlayScreens.cs: типы полей и помощников под
   списки; BuildRow кладёт на каждый ключ список ровно из одной строки; тела клеток
   (цель, действие, исходы) не менялись ни на символ.
4. FlowMachine.cs: конструктор под новую таблицу; Rows (точный ключ, затем префикс
   составной цели по правилу прежнего FindByPrefix — RowsByPrefix; пусто — пустой список;
   состояние не меняет); Find (первый вариант с истинным pass, состояние не меняет);
   Jump без изменений; Send — обёртка над Find+Jump (тело по брифу), комментарий
   «снимается в задаче A2 этапа A».
5. Тесты ядра сведены к спискам: FlowTests.cs, FlowMachineTargetsTests.cs, PlayTableTests.cs
   (переборы по спискам вариантов, [0] там, где нужна единственная строка). TargetsTests,
   PlayStepsTests, PlayStepPredicatesTests, FlowEdgeTests, PlayTableContract — правки не
   потребовались. Число проверяемых фактов сохранено.
6. Новый файл tests/DanceLab.Core.Tests/FlowMachineRowsFindTests.cs — 8 фактов: Rows точный
   ключ / префикс составной цели / пустой список; Find первый вариант с истинным условием
   (таблица с двумя вариантами на ключе), состояние не меняет, не прошёл никто — null;
   шаг Find+Jump равен шагу Send; инварианты этапа A по настоящей таблице (у каждого
   ключа ровно один вариант, Guard всех строк null, PlayerFlow.Guards пуст, 170 строк).

### Правки вне ядра (механические, только сборка)

| Файл | Правка |
|---|---|
| tests/DanceLab.View.Tests/AttemptFlowTests.cs | строитель Row: список из одной строки |
| tests/DanceLab.View.Tests/AttemptFlowMismatchTests.cs | таблица: 2 клетки в списки |
| tests/DanceLab.View.Tests/FlowCoordinatorBoundaryTests.cs | строитель Row: список |
| tests/DanceLab.View.Tests/FlowCoordinatorMismatchTests.cs | 3 тестовые таблицы в списки |
| tests/DanceLab.View.Tests/FlowCoordinatorTests.cs | 1 тестовая таблица в список |
| tests/DanceLab.View.Tests/MainWindowFlowWiringTests.cs | перебор по спискам вместо одной строки |
| tests/DanceLab.View.Tests/MainWindowPlayWiringTests.cs | перебор по спискам вместо одной строки |

tools/player_trial не менялся вовсе (в т.ч. Flow/): GameChrome.NoButton.cs:34 и
PreGameChrome.Header.cs:64 (row.ContainsKey) и MainWindow.cs:1594
(new FlowMachine(PlayerFlow.Table, …)) компилируются без правок; FlowCoordinator.cs
заглушки не требует (зовёт Send). Спеки, data/, AGENTS.md не тронуты; коммитов нет.

## Прогон (команды и числа)

- dotnet build src/DanceLab.Core (ключ NuitrackNet): ошибок 0, предупреждений 0.
- dotnet build DanceLab.sln (тот же ключ): ошибок 0, предупреждений 0.
- dotnet test tests/DanceLab.Core.Tests (тот же ключ): пройдено 600, не пройдено 0,
  пропущено 2 (хозяйские Owner-фикстуры), всего 602. Было 594, новых фактов 8 — сходится.
- dotnet test tests/DanceLab.View.Tests (тот же ключ): пройдено 792, не пройдено 0, всего 792.

## Доказательства

- П.7 (таблица до/после): разворот настоящей таблицы в канонический вид «шаг | вид[:цель] |
  действие -> исход (+ исход)» — node-скрипт .pm/table_dump.cjs. До (git show HEAD): 170
  строк — 49 до игры + 121 ступень Play. После: 170 — 49 + 121. Мультимножества: расхождений
  0 (вся таблица, до игры и Play отдельно — все по 0). Парсер сверен с буквальным контрактом
  PlayTableContract.Expected (121 строка, расхождений 0) — сравнение не замкнуто на себя.
- П.8 (git diff --numstat): ядро — FlowModel.cs (14/4), FlowMachine.cs (75/28), PlayerFlow.cs
  (55/20), PlayerFlow.Screens.cs (2/2), PlayerFlow.Play.cs (11/9), PlayerFlow.PlayStart.cs
  (1/1), PlayerFlow.PlayPause.cs (1/1), PlayerFlow.PlayScreens.cs (1/1); тесты ядра —
  FlowTests.cs (62/43), FlowMachineTargetsTests.cs (20/20), PlayTableTests.cs (28/16),
  новый FlowMachineRowsFindTests.cs; тесты вида — 7 файлов из таблицы выше. В diff НЕТ
  файлов tools/player_trial/Flow/ и вообще любых файлов tools/; изменения в
  tools/player_trial отсутствуют, в tests/DanceLab.View.Tests ровно перечень пункта 6.
- П.9: сборка решения 0/0; View 792/0 (совпало с ожиданием), Core 602 всего (594+8),
  не пройдено 0.
- Форма файлов: CRLF, UTF-8 без BOM, перевод строки в конце — проверено скриптом .pm/file_check.cjs
  по всем 20 затронутым файлам (нарушений 0; новый тестовый файл переписан с LF на CRLF).
- Норма размера: без комментариев FlowMachine.cs 77, PlayerFlow.cs 108 строк кода — в норме
  150–200, вынос в partial не потребовался.

## Не подтвердил / проблемы

- Не подтверждённых пунктов нет. Замечание: ожидание брифа «Core 594 после задачи больше на
  число новых фактов» сходится как 594 + 8 = 602 всего (600 пройдено + 2 пропущенных
  Owner-фикстуры, они пропускались и до задачи).

