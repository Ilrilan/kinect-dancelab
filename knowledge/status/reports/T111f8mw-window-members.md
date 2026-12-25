# T111f8mw: перенос членов главного файла окна

Дата: 25.12.2026
Статус: выполнено, проверка зелёная

## Размеры до и после (строки кода, locfile.cjs)

| Файл | До | После | Разница |
|---|---|---|---|
| MainWindow.cs | 1135 | 1038 | -97 |
| MainWindow.Advisor.cs | 39 | 42 | +3 |
| MainWindow.Capture.cs | 402 | 420 | +18 |
| MainWindow.Card.cs | 116 | 120 | +4 |
| MainWindow.Duo.cs | 410 | 429 | +19 |
| MainWindow.Input.cs | 681 | 702 | +21 |
| MainWindow.Journal.cs | 163 | 166 | +3 |
| MainWindow.Solver.cs | 199 | 209 | +10 |
| MainWindow.Startup.cs | 735 | 754 | +19 |

## Вывод move_members.cjs

```
MainWindow.Startup.cs: +34 lines (19 members moved text lines)
MainWindow.Capture.cs: +23 lines (18 members moved text lines)
MainWindow.Input.cs: +43 lines (21 members moved text lines)
MainWindow.Duo.cs: +32 lines (19 members moved text lines)
MainWindow.Solver.cs: +14 lines (10 members moved text lines)
MainWindow.Card.cs: +10 lines (4 members moved text lines)
MainWindow.Advisor.cs: +10 lines (3 members moved text lines)
MainWindow.Journal.cs: +3 lines (3 members moved text lines)
moved 89 members from MainWindow.cs; holder lines 1864 -> 1650
skipped 1: SceneCheckTolM (static, kept for initializer order)
```

## git status --short

```
 M tools/player_trial/MainWindow.Advisor.cs
 M tools/player_trial/MainWindow.Capture.cs
 M tools/player_trial/MainWindow.Card.cs
 M tools/player_trial/MainWindow.Duo.cs
 M tools/player_trial/MainWindow.Input.cs
 M tools/player_trial/MainWindow.Journal.cs
 M tools/player_trial/MainWindow.Solver.cs
 M tools/player_trial/MainWindow.Startup.cs
 M tools/player_trial/MainWindow.cs
```

## Полная проверка

copy_check.sh mwa T111f8mw: build exit 0, test exit 0.

Строки Passed! из C:/work/dancelab/.pm/out/T111f8mw_test.out:

```
Passed!  - Failed:     0, Passed:  1065, Skipped:     2, Total:  1067, Duration: 3 s - DanceLab.Core.Tests.dll (net48)
Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)
Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 1 s - DanceLab.Voice.Tests.dll (net48)
Passed!  - Failed:     0, Passed:  1787, Skipped:     0, Total:  1787, Duration: 24 s - DanceLab.View.Tests.dll (net48)
```

В журнале сборки: `0 Warning(s)`, `0 Error(s)`. Строк Failed! нет.

## Подтверждено

- Перенос выполнен утилитой, код руками не правился: перенесено 89 членов, файл MainWindow.cs 1864 -> 1650 строк, пропущен 1 статический член SceneCheckTolM с пометкой `skipped 1: SceneCheckTolM (static, kept for initializer order)`; вывод утилиты совпал с ожиданием из брифа.
- git status: ровно девять строк ` M tools/player_trial/MainWindow...` (плюс новый файл отчёта, он не в счёт).
- Сборка без ошибок и предупреждений (exit 0, `0 Warning(s)`, `0 Error(s)`).
- Тесты: Core 1067 всего, 2 пропуска; View 1787; Capture 93; Voice 23 всего, 1 пропуск; отказов 0. Все четыре числа совпали с брифом.

## Неверно или неточно

- Не найдено: все ожидания брифа совпали с фактическим выводом.

## Пропущено

- Ничего не пропущено: все пять пунктов брифа выполнены по порядку, коммит не делался (по запрету).
