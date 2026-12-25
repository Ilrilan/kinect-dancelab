# T111f7f-solve-split: разрез SceneSetupSolver.Solve по швам разведки

Дата: 2026-12-26

Бриф: `.pm/briefs/audit/T111f7f-d.md`. Файл: `tools/player/Features/SceneSetupSolver.cs` (копия `C:/work/dancelab-wt/f7sd`, ветка `f7sd`).

## Сделано

`Solve` разрезан по четырём швам разведки на закрытые методы того же класса
(одна замена блока строк 99-209; операторы и комментарии перенесены слово в
слово, порядок и исходы те же, тесты не тронуты):

- `private void ReportSolve(ISceneSetupSolverHost host, double diagonal, ScreenSolveResult result, string placeName)`: шаг 2 (строки 104-114), строка журнала и отладки;
- `private void FailRound(ISceneSetupSolverHost host, ScreenSolveResult result, string placeName, double diagonal)`: шаг 3 (строки 116-136), подготовительные правки ветки неуспеха; исход `Retry` и `return` остались в `Solve` (условие ветки, вызов `FailRound`, затем прежний `EmitSceneSolved(SolvedRetry)` и возврат);
- `private double BookSuccess(ISceneSetupSolverHost host, ScreenPlane plane)`: шаги 4-5 (строки 141-177), решённый экран, среднее смещение, центр настройки; возвращает локальную `mean`;
- `private void RouteOutcome(ISceneSetupSolverHost host, double mean, string placeName, double diagonal, ScreenPlane plane)`: шаги 6-9 (строки 179-208), маршрут исхода с записью сцены в ветке `Saved`.

В `Solve` осталось по пункту 4 брифа: шаг 1 (три локальные `diagonal`, `result`,
`placeName`), `ReportSolve(...)`, условие неуспеха с `FailRound(...)` и возвратом,
`var mean = BookSuccess(host, result.Plane)`, `RouteOutcome(host, mean, placeName, diagonal, result.Plane)`.

Счёт строк кода (способ разведки: тело без пустых строк и строк комментариев;
сигнатуры и собственные скобки метода не считаются):

- `Solve` 12 (норма не больше 25);
- `ReportSolve` 11, `FailRound` 14, `BookSuccess` 31, `RouteOutcome` 23 (норма не больше 40).

Тип `result` подтверждён по `src/DanceLab.Core/Scene/ScreenSolver.cs:28`: `ScreenSolveResult`.

Проверка (`bash /c/work/dancelab/.pm/copy_check.sh f7sd f7sd`), второй прогон:
build exit 0, в логе сборки `0 Warning(s)`, `0 Error(s)`; четыре строки `Passed!`:
Core 1085 (пропусков 2, всего 1087), Capture 93, Voice 22 (пропущен 1, всего 23),
View 2480; test exit 0, отказов 0. `git diff --stat`: изменён только
`tools/player/Features/SceneSetupSolver.cs` (49 вставок, 24 удаления); тесты
(`SceneSetupSolverTests`) не менялись.

## Неверно или неточно

- `BookSuccess` и `RouteOutcome` приняли `ScreenPlane plane` вместо заявленного
  брифом `<тип result> result`. Причина: CS8604 при первом прогоне: факт
  «`result.Plane` не null» не проходит через шов метода, компилятор видит
  `result.Plane` в новых методах как возможно null (`ResidualM` и `WithScreen`
  требуют не-null). По пункту 5 брифа не-null значение передано через шов
  собственным параметром из `Solve`, где оно после проверки точно не null;
  поведение не меняется. В перенесённых операторах изменился только приёмник
  `result.Plane` → `plane`.
- `diagonal` дополнительно передан в `RouteOutcome` (так и предсказывал пункт 5 брифа: нужен в `WithDiagonal`, строка 194).
- Параметры `diagonal` в `ReportSolve` и `placeName`, `diagonal` в `FailRound` перенесёнными операторами не читаются (строки 104-114 не используют `diagonal`; строки 116-136 не используют `placeName` и `diagonal`); сигнатуры оставлены ровно как в брифе, предупреждений сборки нет.
- Первая попытка полной проверки упала (2 CS8604, View-тесты не собирались), после передачи `plane` через шов второй прогон чистый.
- Четырём приватным методам добавлены однострочные XML-summary (конвенция файла); в счёт строк кода не входят.

## Пропущено

Нет.

## Дополнение T111f7f-d2 (2026-12-26)

### Сделано

- Сняты неиспользуемые параметры (каждый перед снятием проверен глазами по телу
  метода: имя в теле не встречается). Поведение не меняется, код ограничен
  сигнатурами и вызовами в `Solve`.
- `ReportSolve` минус `diagonal`; новая сигнатура
  `private void ReportSolve(ISceneSetupSolverHost host, ScreenSolveResult result, string placeName)`.
- `FailRound` минус `placeName` и `diagonal`; новая сигнатура
  `private void FailRound(ISceneSetupSolverHost host, ScreenSolveResult result)`.
- В `Solve` соответствующие аргументы убраны из вызовов:
  `ReportSolve(host, result, placeName)`, `FailRound(host, result)`. Вызовы
  `BookSuccess(host, result.Plane)` и `RouteOutcome(host, mean, placeName, diagonal, result.Plane)`
  не тронуты: в `RouteOutcome` оба имени читаются (строка журнала и `WithDiagonal`).
- Проверка `bash /c/work/dancelab/.pm/copy_test.sh f7sd f7sd2 view SceneSetupSolver`
  (журнал `C:/work/dancelab/.pm/out/f7sd2_one.out`): сборка Build succeeded,
  0 Warning(s), 0 Error(s), exit 0; тесты DanceLab.View.Tests.dll (net48):
  `Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7`,
  test exit 0.

### Неверно или неточно

- Бриф в шаге 3 называет в `ReportSolve` неиспользуемыми и `placeName`, но по
  телу метода имя встречается (строки журнала и отладки, «место " + placeName»,
  две строки); параметр оставлен, как требует бриф при встречении имени.
  Снят только `diagonal`, что совпадает со строкой 48 основного отчёта.

### Пропущено

Нет.


## Первый контур (ведущий, 00:48 мск; время поправлено 26.12.2026 по часам, сначала было написано наугад)

- Сверка с брифом: `Solve` разрезан на четыре закрытых метода того же класса (`ReportSolve` 11 строк кода, `FailRound` 14, `BookSuccess` 31, `RouteOutcome` 23); в `Solve` осталось 12 строк кода: три локальные, строка журнала, условие неуспеха с повтором и возвратом, успех и маршрут исхода.
- Дифф прочитан целиком: операторы и комментарии перенесены слово в слово, порядок и исходы те же; приёмник `result.Plane` заменён параметром `plane` (по проверке компилятора на пустоту), проверка `result.Plane == null` осталась в `Solve` до вызовов, так что пустое значение в новые методы не попадает.
- Хвост T111f7f-d2: сняты три параметра, которые не читались (`diagonal` в `ReportSolve`; `placeName`, `diagonal` в `FailRound`). В `RouteOutcome` `placeName` и `diagonal` читаются (строка отладки и `WithDiagonal`), оставлены.
- Проверки в копии: полный прогон после первого шага (Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, сборка без предупреждений); после снятия параметров сборка без предупреждений и тесты решателя 7 из 7.
- Неточности: сигнатуры в моём брифе были угаданы (параметр `result` вместо `plane`, три лишних параметра), поэтому понадобился хвост; в брифе хвоста `placeName` в `ReportSolve` назван неиспользуемым ошибочно, исполнитель верно оставил его.
- Расход: один исполнитель 17 вызовов, около 0,54 миллиона токенов; хвост один исполнитель 10 вызовов, около 0,13 миллиона.
