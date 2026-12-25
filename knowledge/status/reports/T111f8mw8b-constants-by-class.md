# T111f8mw8b: доводка шага 4 держателей (константы со ссылкой на класс окна)

Дата: 2026-12-25. Статус: выполнено.

Бриф: `C:/work/dancelab/.pm/briefs/fix/T111f8mw8b.md`. Копия: `C:/work/dancelab-wt/mw8-ritual-login`.

## Ход работы

- старт: читаю отчёт T111f8mw8, запускаю пробный прогон переименования.
- Пробный прогон плана mw8b: DRY files 2, replacements 7, report lines 4 (DuoPlayerLossRegression.cs 3: DuoDemoRightId 1 + DuoDemoReturnId 2; DuoPlayStartRegression.cs 4: DuoDemoLeftId 2 + DuoDemoRightId 2). Строк SUSPECT, WARN, MISSING, ERROR нет. Совпало с ожиданием брифа.
- Рабочий прогон: APPLIED files 2, replacements 7.
- Сборка tools/player_trial/PlayerTrial.csproj (свойство -p:NuitrackNet=... из copy_check.sh): exit 0, 0 ошибок, предупреждений нет. Ручные правки не потребовались.
- Самопроверка отступов (git diff от базы копии + pairs_norm.cjs): DuoPlayerLossRegression.cs: pairs 3, same 0, wsonly 0, differs 3, unpaired 0; DuoPlayStartRegression.cs: pairs 2, same 0, wsonly 0, differs 2, unpaired 0.
- Полная проверка copy_check.sh (тег mw8b): сборка зелёная, тесты зелёные, отказов 0.

## Сделано

- Числа утилиты: пробный прогон DRY files 2, replacements 7, report lines 4, строк SUSPECT, WARN, MISSING, ERROR нет; рабочий прогон APPLIED files 2, replacements 7. Раскладка по файлам совпала с ожиданием брифа: DuoPlayerLossRegression.cs 3 замены (DuoDemoRightId 1, DuoDemoReturnId 2), DuoPlayStartRegression.cs 4 замены (DuoDemoLeftId 2, DuoDemoRightId 2). Константы в обоих файлах регрессий переведены с MainWindow. на WindowLoginState.
- Правки руками: не потребовались, сборка проекта PlayerTrial.csproj зелёная сразу после рабочего прогона (exit 0, ошибок 0, предупреждений 0). Свойство сборки взято из copy_check.sh: -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll.
- Самопроверка отступов (git diff от базы копии, pairs_norm.cjs): DuoPlayerLossRegression.cs: pairs 3, same 0, wsonly 0, differs 3, unpaired 0; DuoPlayStartRegression.cs: pairs 2, same 0, wsonly 0, differs 2, unpaired 0.
- Полная проверка copy_check.sh mw8-ritual-login mw8b: сборка без ошибок и предупреждений (build exit 0), четыре строки Passed!:
  - DanceLab.Core.Tests: Passed! Failed 0, Passed 1085, Skipped 2, Total 1087
  - DanceLab.Capture.Tests: Passed! Failed 0, Passed 93, Skipped 0, Total 93
  - DanceLab.Voice.Tests: Passed! Failed 0, Passed 22, Skipped 1, Total 23
  - DanceLab.View.Tests: Passed! Failed 0, Passed 2480, Skipped 0, Total 2480
  test exit 0, отказов 0. Числа тестов совпали с брифом (Core 1085 при 2 пропусках, Capture 93, Voice 22 при 1 пропуске, View 2480).
- Размеры (locfile.cjs, строки кода): MainWindow.cs 226; Features/WindowRitualState.cs 23; Features/WindowLoginState.cs 39; MainWindow.Startup.cs 167. Совпало с ожиданиями брифа (около 226; держатели 23 и 39).

## Неверно или неточно

нет

## Пропущено

нет
