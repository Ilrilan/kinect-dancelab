# Критик, партия 76: второй контур ядра шагов экранов и подготовки окна (25.12.2026)

Смысл проверки: две задачи контракта T111f4, каждая проверена своим критиком. a: T111f4a, ядро (99f93a7): имена шагов экранов до игры, копирование клеток экрана в шаги, пять видов-событий. b: T111f4b, окно (6e3d36f): реестр читателей шага, линза с шагом, поверхность событий, крюки условий семейств, строка журнала «шаг догнан».

Как проверяли: чтение кода, диффы git, поиск по ASCII-шаблонам, пересчёт строк; сборку и тесты критики не запускали. Прогон ведущего в основной ветке: после T111f4a (проверка 138) сборка 0 ошибок и 0 предупреждений, Core 996, View 1365, Capture 93, Voice 23, отказов 0, пропущенных 0; после T111f4b (проверка 139) сборка 0 и 0, Core 996, View 1373, Capture 93, Voice 23, отказов 0; прогон с окном двух наборов: экраны до игры 730, игровое оформление 197, отказов 0, строк расхождения и строк «шаг догнан» в журналах нет. Расход критиков: около 0,76 млн токенов, 51 вызов (a: 0,59 млн, 34 вызова; b: 0,18 млн, 17 вызовов). Расход исполнителей: T111f4a 2,47 млн, 78 вызовов, 14 минут; T111f4b 1,03 млн, 55 вызовов, 5 минут.

Разбор различий ведущего (25.12.2026): по коду замечаний нет, обе задачи приняты. Неточности ведущего: в брифе задачи a написано «49 шагов у 11 экранов, состояний станет 87», по таблице контракта 48 шагов у 10 экранов, состояний 86 (у быстрой проверки шесть шагов, а не семь); та же ошибка стоит в разборе архитектурного критика (`knowledge/status/reports/arch-critic-pregame-states.md`, строка 30); верные числа записаны в отчёте задачи a и в комментариях ядра. Отчёты исполнителей назвали секции иначе, чем просил бриф (a: четыре секции, b: три секции с другими заголовками), содержание полное. Пропущенные тесты в копиях (Core 2, Voice 1): тесты с условным пропуском по отсутствующим в копии данным (`SkippableFact`), в основной папке пропущенных 0.

## Отчёт критика, партия 76, часть a

Отчёт, партия 76a, коммит 99f93a7

Подтверждено:

1: подтверждено, diff `git diff 99f93a7^ 99f93a7 -- src/DanceLab.Core/Flow/FlowModel.cs`: после `PauseScreensClosed` добавлены `Elapsed`, `SceneSolved`, `SceneCheckPoint`, `TutorialStepDone`, `LoginOutcome` (текущие строки 74-78 файла FlowModel.cs); кроме них в диффе только дополнение комментария над enum (строки 52-54).

2: подтверждено, `src/DanceLab.Core/Flow/PreGameSteps.cs`:20,23,64,70,89 (All, Screens, Of, Has, State), статический конструктор 29-33; части: Camera 2 (PreGameSteps.Record.cs:10), Login 11 в том же порядке (PreGameSteps.Login.cs:12-25), Profiles 4 / Profile 2 / ProfileEdit 4 (PreGameSteps.Profiles.cs:10,13,16), SceneSetup 7 / SceneCheck 6 / SceneParams 3 (PreGameSteps.Scene.cs:10-33), Tutorial 7 / Settings 2 (PreGameSteps.Misc.cs:10-22); итого 48 шагов на 10 экранах, состав и порядок совпадают с таблицей спеки specs/player/trial-pregame-states.md:29-64.

3: подтверждено, src/DanceLab.Core/Flow/PlayerFlow.PreGameSteps.cs: (а) неизвестный шаг, InvalidOperationException с именем состояния, строки 29-33; (б) копия строки экрана на каждый шаг, поверх клетки шага из таблицы, замена клетки целиком и добавление нового ключа, результат под состоянием шага, строки 36-58; CopyRow копирует словарь, списки вариантов те же объекты (PlayerFlow.PreGame.cs:45-51); (в) строка экрана не пишется, цикл только по PreGame-экранам; (г) нет строки, InvalidOperationException с именем экрана, строки 39-42; порядок: сначала проверка всех состояний (27-34), потом разлив (36-58).

4: подтверждено, src/DanceLab.Core/Flow/PlayerFlow.cs:98: `ExpandStepRows(table)` после цикла слияния семейств (84-94) и перед добавлением PlayRows (100-103); CollectStates: один `AppendKeys(states, TableData)` плюс RowlessStates (135-141); прочие изменения файла в диффе только комментарии (шапка 21-26, док-коммент States 123-129).

5: подтверждено, tools/player_trial/Input/UserInput.cs:80 метод `IsProgramEvent`, десять видов в строках 82-91, единственный вызов в `Submit` строка 67, текст исключения строка 70 начинается с «событие подаётся только с источником Program: »; grep `IsAttemptEvent` по tools/player_trial и tests: 0 вхождений; `git show --stat 99f93a7`: ровно 18 файлов, из окна один UserInput.cs.

6: подтверждено, PreGameStepsTests.cs: 6 фактов (строки 40, 56, 77, 96, 110, 127: состав 10/48, 14 экранов без шагов, Has, имена, State, Screens); PreGameStepRowsTests.cs: 5 фактов (39, 62, 113, 133, 148); FlowTests.cs факт 8: 86 состояний и 86 ключей плюс обход правила столбцов по PreGameSteps.All (дифф), фильтры «непустой шаг» в подсчётах Legacy, Back и ProfileBack; PlayTableTests.cs: `Counts_86States_86TableKeys_14StepsPresent`; PlayerFlowPreGameBridgeTests.cs: факты 4, 5, 6 с пропуском состояний с непустым шагом, 14 (строка 141) и 29 как PathBridges.Length + 14 (строка 203; в массиве 17-34 ровно 15 мостов); FlowMachineRowsFindTests.cs: 841 вариант и 58 мультивариантных ключей; удалённых проверок в диффе тестов нет, снятые строки Assert только замена чисел 38 на 86 и 390 на 841, каждый пропуск снабжён комментарием «шаги, копии строк экрана (T111f4a)».

7: подтверждено, tests/DanceLab.View.Tests/UserInputTests.cs: новый факт `Submit_PreGameEvents_ProgramReachesSink_InputSourcesThrow` (дифф, строки 137-183): 5 видов от Program доходят до раковины, 20 бросаний ArgumentException (5 видов на Gesture, Voice, Pointer, Keyboard), маршалер пуст; дифф файла только вставки (47 добавлений, 0 удалений), прежние факты не тронуты.

8: подтверждено частично, таблица чисел есть: knowledge/status/reports/T111f4a-pre-game-steps.md:53-64 (Core 985 → 996, View 1364 → 1365, состояния и ключи 38 → 86, варианты 390 → 841). Неточно: секций не три, а четыре («Сделал» 5, «Прогнал» 47, «Неверно или неточно» 66, «Пропущено» 76).

Проверка известной неточности: подтверждено, knowledge/status/reports/arch-critic-pregame-states.md:30: «49 новых состояний-шагов (SceneSetup 7, SceneCheck 7, SceneParams 3, Tutorial 7, Settings 2, Camera 2, Profiles 4, Profile 2, ProfileEdit 4, Login 11)», сумма 49 и SceneCheck 7 расходятся с таблицей контракта (SceneCheck 6, specs/player/trial-pregame-states.md:36-39; всего 48). В facts-t111f4-*.md таких мест нет: «SceneCheck 7» 0 вхождений, standalone «49» только в ссылках на строки кода (:49-67, :47-49, :49-51).

Неверно или неточно:

8: «три секции», в отчёте четыре секции (файл T111f4a-pre-game-steps.md, заголовки на строках 5, 47, 66, 76). Числа в таблице верны.

Пропущено:

9: по брифу не проверяется (прогон ведущего, «сверять не нужно»). Сборку и тесты не запускал по запрету брифа. Других пропусков нет.

## Отчёт критика, партия 76, часть b

Отчёт по брифу crit-76b (коммит 6e3d36f, main).

Подтверждено:
1: подтверждено. `tools/player_trial/Flow/PreGameStepReaders.cs:24-27` (ArgumentException «у экрана нет шагов»), :29-32 (InvalidOperationException при повторе), :34 (ArgumentNullException на null-читатель), :42-45 (Read без читателя возвращает string.Empty), :48-51 (InvalidOperationException «читатель вернул шаг не из экрана: экран, шаг»), :57 (Screens перечисляет readers.Keys).
2: подтверждено. `MainWindow.Input.cs:475-478` (вне Play возвращает FlowState.PreGame(preGame.CurrentScreen, stepReaders.Read(...))), комментарий дополнен :468-471 (реестр читателей, линза снимается в T111f5d). `MainWindow.cs:1018-1020` (поля guards, stepReaders, preGameFlow рядом), :1625-1626 (stepReaders до координатора), :1641-1642 (preGameFlow строкой после attemptFlow).
3: подтверждено. `Flow/PreGameFlow.cs:14-19` (internal interface IPreGameFlow, Emit(CommandKind, string?)), :22-30 (internal sealed class PreGameFlow, конструктор с null-проверкой), :36 (input.Submit(new FlowCommand(kind, targetId, FlowSource.Program))); других членов у класса нет.
4: подтверждено. Пустые крюки: `MainWindow.Flow.Misc.cs:90-92`, `Scene.cs:98-100`, `Record.cs:88-90`, `Profiles.cs:56-58`, `Login.cs:111-113`; вызовы `MainWindow.cs:1644-1649` после RegisterFlowGuards() в порядке Misc, Scene, Record, Profiles, Login.
5: подтверждено. `git diff 6e3d36f^ 6e3d36f -- Flow/FlowCoordinator.cs`: 2 хунка, добавлены только `var before`, условие (оба PreGame, экран равен, шаг различается) и `journal?.Note("flow", before.Name + " → " + lens.Name + "; Program; шаг догнан")` сразу после machine.Jump(lens) и до `var from = machine.State;` (подбор строки ниже), плюс правка комментария метода.
6: подтверждено. `PreGameStepReadersTests.cs:19,27,38,46,58` (5 фактов по пункту 1), `PreGameFlowTests.cs:19` (1 факт; вид и цель те же, Program, маршалер 3 вызова на 3 Emit, :30-36), `FlowCoordinatorBoundaryTests.cs:137` (Handle_BothPreGame_SameScreen_StepDiffers_CatchUpLineFirst) и :162 (Handle_ScreenDiffers_OrBothOnPlay_NoCatchUpLine); диф тестового файла: 0 удалённых строк, три прежних факта (:73, :94, :115) не тронуты.
7: подтверждено. `git diff ... -- src/`: единственный файл `src/DanceLab.Core/Flow/PreGameSteps.cs`, правка только в комментарии («T111f4b и далее» заменено на «T111f4c-j»).
8: подтверждено. `knowledge/status/reports/T111f4b-window-lens.md` существует, секции «Сделал» (:27), «Прогнал» (:38), «Не подтвердил / проблемы» (:43); числа :41: Core 996, View 1373 (1365 старых + 8 новых), Capture 93, Voice 23.
9: подтверждено. `git diff --stat 6e3d36f^ 6e3d36f`: ровно 15 файлов, 366 вставок, 4 удаления, других нет.

Неверно или неточно: нет.

Пропущено: пункт 10 не проверял, по брифу это готовые строки прогона ведущего и сверка не требуется. Сборку и тесты не запускал (запрет брифа, в основной папке идёт прогон ведущего). Остальное проверено полностью, отчёт исполнителя по коду расходится с фактом только в одном слове: в отчёте сказано «preGameFlow после attemptFlow», фактически он на следующей строке, что брифом и требуется.
