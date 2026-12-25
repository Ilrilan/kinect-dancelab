# T111f8pg: перенос членов общего файла экранов до игры

Дата: 25.12.2026
Статус: завершено, все проверки пройдены

## Размеры до и после (строки кода)

| Файл | До | После |
|---|---|---|
| tools/player_trial/PreGameChrome.cs | 967 | 792 |
| tools/player_trial/PreGameChrome.Profiles.cs | 816 | 850 |
| tools/player_trial/PreGameChrome.SceneCheck.cs | 223 | 241 |
| tools/player_trial/PreGameChrome.SceneParams.cs | 478 | 487 |
| tools/player_trial/PreGameChrome.SceneSetup.cs | 263 | 291 |
| tools/player_trial/PreGameChrome.Settings.cs | 190 | 194 |
| tools/player_trial/PreGameChrome.Scene.cs | 60 | 61 |
| tools/player_trial/PreGameChrome.Styles.cs | 200 | 213 |
| tools/player_trial/PreGameChrome.Navigation.cs | 326 | 327 |
| tools/player_trial/PreGameChrome.Card.cs | 367 | 387 |
| tools/player_trial/PreGameChrome.Login.cs | 648 | 679 |
| tools/player_trial/PreGameChrome.Camera.cs | 134 | 140 |
| tools/player_trial/PreGameChrome.Header.cs | 98 | 101 |
| tools/player_trial/PreGameChrome.Tutorial.cs | 138 | 145 |

Ожидание брифа для PreGameChrome.cs: 967 до, 792 после. Совпало.

## Вывод утилиты переноса

```
PreGameChrome.Profiles.cs: +79 lines (34 members moved text lines)
PreGameChrome.SceneCheck.cs: +42 lines (18 members moved text lines)
PreGameChrome.SceneParams.cs: +20 lines (9 members moved text lines)
PreGameChrome.SceneSetup.cs: +62 lines (28 members moved text lines)
PreGameChrome.Settings.cs: +9 lines (4 members moved text lines)
PreGameChrome.Scene.cs: +3 lines (1 members moved text lines)
PreGameChrome.Styles.cs: +30 lines (13 members moved text lines)
PreGameChrome.Navigation.cs: +2 lines (1 members moved text lines)
PreGameChrome.Card.cs: +44 lines (20 members moved text lines)
PreGameChrome.Login.cs: +61 lines (31 members moved text lines)
PreGameChrome.Camera.cs: +18 lines (6 members moved text lines)
PreGameChrome.Header.cs: +5 lines (3 members moved text lines)
PreGameChrome.Tutorial.cs: +19 lines (7 members moved text lines)
moved 167 members from PreGameChrome.cs; holder lines 1969 -> 1409
skipped 2: DiagonalSteps (static, kept for initializer order); ProfilePalette (static, kept for initializer order)
```

Совпадает с ожиданием брифа: 167 членов, 1969 -> 1409, пропущены 2 статических поля.

## Изменённые файлы (git status --short)

```
 M tools/player_trial/PreGameChrome.Camera.cs
 M tools/player_trial/PreGameChrome.Card.cs
 M tools/player_trial/PreGameChrome.Header.cs
 M tools/player_trial/PreGameChrome.Login.cs
 M tools/player_trial/PreGameChrome.Navigation.cs
 M tools/player_trial/PreGameChrome.Profiles.cs
 M tools/player_trial/PreGameChrome.Scene.cs
 M tools/player_trial/PreGameChrome.SceneCheck.cs
 M tools/player_trial/PreGameChrome.SceneParams.cs
 M tools/player_trial/PreGameChrome.SceneSetup.cs
 M tools/player_trial/PreGameChrome.Settings.cs
 M tools/player_trial/PreGameChrome.Styles.cs
 M tools/player_trial/PreGameChrome.Tutorial.cs
 M tools/player_trial/PreGameChrome.cs
?? knowledge/status/reports/T111f8pg-pre-game-members.md
```

Изменённых PreGameChrome-файлов ровно 14, как ожидалось; отдельной строкой идёт сам файл отчёта (новый, к переносу отношения не имеет).

## Строки Passed! из проверки

```
Passed!  - Failed:     0, Passed:  1065, Skipped:     2, Total:  1067, Duration: 3 s - DanceLab.Core.Tests.dll (net48)
Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)
Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 1 s - DanceLab.Voice.Tests.dll (net48)
Passed!  - Failed:     0, Passed:  1787, Skipped:     0, Total:  1787, Duration: 36 s - DanceLab.View.Tests.dll (net48)
```

Сборка: в T111f8pg_build.out нет строк error, сводка «0 Warning(s)». Строк Failed! нет.

## Подтверждено

- Перенос: 167 членов, строки держателя 1969 -> 1409, пропущены 2 статических поля (DiagonalSteps, ProfilePalette) с той же формулировкой, что в брифе.
- Размеры PreGameChrome.cs: 967 строк кода до, 792 после, как в брифе.
- git status: ровно 14 изменённых файлов tools/player_trial/PreGameChrome*.
- Сборка без ошибок и предупреждений.
- Тесты: Core 1067 всего (2 пропуска), View 1787, Capture 93, Voice 23 всего (1 пропуск), отказов 0. Совпадает с брифом.

## Неверно или неточно

Не найдено: все числа проверки совпали с ожиданиями брифа.

## Пропущено

Ничего из списка шагов брифа не пропущено. Коммиты не делались (по запрету).
