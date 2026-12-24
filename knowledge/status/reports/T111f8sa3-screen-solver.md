# T111f8sa3: дробление src/DanceLab.Core/Scene/ScreenSolver.cs

Дата: 24.12.2026
Исполнитель: implementer (s3-solver)

## Ход работы

1. Прочитаны оба брифа, исходный файл прочитан целиком (409 строк кода, три типа,
   у ScreenSolver 15 констант и 18 методов).
2. Зафиксирован перечень сущностей (таблица ниже), базовый прогон тестов Core:
   Passed 595, Skipped 2, Total 597.
3. Вынесены сущности, ScreenSolver.cs сокращён до публичной поверхности.
4. Написаны 4 файла тестов, 22 факта.
5. copy_check: сборка без ошибок и предупреждений, все тесты зелёные,
   Core Tests вырос ровно на 22 (595 к 617).
6. Размеры замерены счётчиком locfile.cjs.

## Перечень сущностей

| Сущность | Обязанность | Что перенесено | Новый файл / тип |
|---|---|---|---|
| Результат решения | плоскость, средняя ошибка, признак годности | класс ScreenSolveResult целиком, слово в слово | ScreenSolveResult.cs / ScreenSolveResult |
| Форма данных показа | точка экрана и луч | record AimPoint целиком | AimPoint.cs / AimPoint |
| Постановка задачи | точки из показов, стороны из диагонали, старт, расстояние до луча | PointsFromAims (из тела SolveByTargets), DefaultStart, Dimensions, DistanceToRay | ScreenTargetProblem.cs / ScreenTargetProblem |
| Приёмка решения | минимум показов и точек, не на одной прямой; угол луча к нормали | TargetsDetermineScreen, FacingAccepts, FitResidual, FrontNormal, константы MinIncidenceCos, MinAimCount, MinDistinctPoints, DistinctPointEpsilon, CollinearEpsilon | ScreenSolveAcceptance.cs / ScreenSolveAcceptance |
| Метод решения | демпфированный Ньютон, остановки, решение системы 5 на 5 | Minimize, Residuals, Sse, MeanResidual, Solve5x5, Clamp, константы PitchLimitDeg, MaxIterations, StagnationLimit, StepFloor, InitialLambda, LambdaFloor, LambdaCeiling | ScreenNewtonSolver.cs / ScreenNewtonSolver |
| Аналитические производные | гессиан и градиент суммы квадратов расстояний | LinearSystem, FillResidualGeometry, Perpendicular | ScreenNewtonDerivatives.cs / ScreenNewtonDerivatives |
| Публичная поверхность | фасад | ScreenSolver: константы MaxResidualM и Aspect, методы SolveByTargets и ResidualM с прежними сигнатурами | остаётся в ScreenSolver.cs |

Вспомогательный новый файл CoreTestsVisibility.cs: assembly-атрибут
InternalsVisibleTo("DanceLab.Core.Tests") для тестов internal сущностей
(прецедент KinectPoseSource.cs); csproj не правился.

## Таблица размеров (строки кода без комментариев и пустых)

| Файл | До | После |
|---|---|---|
| src/DanceLab.Core/Scene/ScreenSolver.cs | 409 | 39 |
| src/DanceLab.Core/Scene/ScreenSolveResult.cs | новый | 15 |
| src/DanceLab.Core/Scene/AimPoint.cs | новый | 4 |
| src/DanceLab.Core/Scene/ScreenTargetProblem.cs | новый | 35 |
| src/DanceLab.Core/Scene/ScreenSolveAcceptance.cs | новый | 92 |
| src/DanceLab.Core/Scene/ScreenNewtonSolver.cs | новый | 167 |
| src/DanceLab.Core/Scene/ScreenNewtonDerivatives.cs | новый | 100 |
| src/DanceLab.Core/Scene/CoreTestsVisibility.cs | новый | 1 |
| tests/DanceLab.Core.Tests/ScreenTargetProblemTests.cs | новый | 46 |
| tests/DanceLab.Core.Tests/ScreenSolveAcceptanceTests.cs | новый | 94 |
| tests/DanceLab.Core.Tests/ScreenNewtonDerivativesTests.cs | новый | 76 |
| tests/DanceLab.Core.Tests/ScreenNewtonSolverTests.cs | новый | 109 |

Все файлы в норме 200 строк кода; самый крупный ScreenNewtonSolver.cs 167.
Методы не длиннее 80 строк кода (крупнейшие Solve5x5 около 59, Minimize около 62).

## Проверка

- bash /c/work/dancelab/.pm/copy_check.sh s3-solver sa3: build exit 0,
  0 Warning(s), 0 строк с ошибками; test exit 0.
- DanceLab.Core.Tests: до 595 passed (2 skipped), после 617 passed (2 skipped),
  рост ровно на 22 новых факта.
- Остальные проекты без изменений и зелёные: Voice Tests 9 passed, Capture Tests
  57 passed, View Tests 901 passed.

## Итог

### Сделано

- ScreenSolver.cs (409 строк кода) разбит на сущности, каждая со своим файлом,
  узкой поверхностью и своими тестами; код перенесён слово в слово, менялись
  только using, объявления типов, видимость членов (private к internal) и
  квалификация обращений к членам других сущностей.
- Публичная поверхность ScreenSolver не изменилась: MaxResidualM, Aspect,
  SolveByTargets, ResidualM с прежними именами, сигнатурами и доступностью;
  поведение не меняется (базовые и новые тесты зелёные на тех же допусках).
- Новые файлы сущностей: ScreenSolveResult.cs (15), AimPoint.cs (4),
  ScreenTargetProblem.cs (35), ScreenSolveAcceptance.cs (92),
  ScreenNewtonSolver.cs (167), ScreenNewtonDerivatives.cs (100),
  CoreTestsVisibility.cs (1), все в src/DanceLab.Core/Scene/.
- Новые тесты: ScreenTargetProblemTests (4 факта), ScreenSolveAcceptanceTests (7),
  ScreenNewtonDerivativesTests (4), ScreenNewtonSolverTests (7), всего 22;
  прежние тесты не менялись.
- Проверка copy_check: build exit 0 без предупреждений, test exit 0, все четыре
  тестовых проекта Passed!, Core Tests 595 к 617 (ровно +22).
- Другие существующие файлы не правились, git не трогался.

### Неверно или неточно

- Предел остатка из кандидата «приёмка» (MaxResidualM) не переехал в приёмку:
  это публичная константа ScreenSolver, публичную поверхность менять нельзя,
  поэтому она осталась на фасаде, а проверка meanResidual <= MaxResidualM
  осталась внутри Minimize со ссылкой ScreenSolver.MaxResidualM.
- Три метода ScreenNewtonSolver (Residuals, Sse, MeanResidual) пришлось сделать
  internal вместо private, чтобы тесты могли звать их напрямую; это расширение
  поверхности внутри сборки, наружу ничего не торчит.

### Пропущено

- нет.
