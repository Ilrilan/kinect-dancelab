# T111f3c2a: ядро, признаки шага

## Ход работы

- 08:09 — прочитал бриф и файлы: `src/DanceLab.Core/Flow/PlaySteps.cs` (123 строки), `tests/DanceLab.Core.Tests/PlayStepsTests.cs` (143 строки). Решение по тестам: два новых факта дают ~35-40 строк, файл PlayStepsTests.cs (сейчас 143 строки) выйдет за 150 — новые факты кладу в отдельный файл `tests/DanceLab.Core.Tests/PlayStepPredicatesTests.cs`, как предусмотрено брифом.
- 08:11 — добавил в `PlaySteps.cs` две функции `CarrierHalted` и `IsMenuLayer` (после `BaseOf`, перед `State`, остальные члены не тронуты). Создал `PlayStepPredicatesTests.cs` с двумя фактами. Концы строк: все три файла CRLF, UTF-8 без BOM, перевод строки в конце (проверено скриптом `.pm/check-eol.cjs`).
- 08:11 — сборка решения: ошибок 0, предупреждений 0. Тесты решения одним вызовом: не пройдено 0 — Core 583 всего (581 пройдено + 2 пропущено-фикстуры; было 581 всего, стало на 2 больше — мои новые факты), View 754, Capture 57, Voice 10 (9 пройдено + 1 пропущено), exit=0.

## Итог

Сделано (только копия `C:\work\dancelab-wt\af10`):

- `src/DanceLab.Core/Flow/PlaySteps.cs` — добавлены две открытые функции с русскими XML-комментариями, после `BaseOf`, перед `State`: `CarrierHalted(string?)` = `IsPlayStep(name) && name != Playing && name != Preview`; `IsMenuLayer(string?)` = `BaseOf(name)` равно `PauseMenu`, `PauseCamera` или `PauseViews`. Остальные члены класса и шапка файла не менялись. Строк: до 123, после 138.
- `tests/DanceLab.Core.Tests/PlayStepPredicatesTests.cs` — новый файл, 63 строки: факт (1) CarrierHalted — false для `Playing`, `Preview`, `""`, `null`, true для остальных двенадцати имён из `PlaySteps.All` (плюс проверка `Count == 12`); факт (2) IsMenuLayer — true для `PauseMenu`, `PauseCamera`, `PauseViews` и каждого с `.Stop` (шесть имён), false для `Paused`, `Paused.Stop`, `Playing`, `Final`, `WaitStartPose`, `""`, `null`. Файл отдельный, потому что PlayStepsTests.cs (143 строки) с новыми фактами вышел бы за порог 150 строк.
- `tests/DanceLab.Core.Tests/PlayStepsTests.cs` — не менялся (143 строки).
- Отчётный файл и служебные скрипты проверки CRLF — в `knowledge/status/reports/` и `.pm/`.

Проверки:

- Сборка: `dotnet build C:/work/dancelab-wt/af10/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — ошибок 0, предупреждений 0.
- Тесты: `dotnet test C:/work/dancelab-wt/af10/DanceLab.sln -p:NuitrackNet=...` одним вызовом — не пройдено 0; Core 583 (581 пройдено, 2 пропущено), View 754 (754, 0), Capture 57 (57, 0), Voice 10 (9, 1 пропущено); совпадает с ожиданием «Core 581 + новые» (581 всего + 2 новых = 583), View 754, Capture 57, Voice 10. Лог: `.pm/test-run.log`.
- Концы строк: `PlaySteps.cs`, `PlayStepPredicatesTests.cs`, отчёт — CRLF, UTF-8 без BOM, перевод строки в конце (`.pm/check-eol.cjs`, все `ok=true`).

Не подтвердил: ничего. Пропущенные 3 теста (2 Core, 1 Voice) — владельческие фикстуры, пропускались и до задачи (числа бейзлайна 581/754/57/10 сходятся с +2 в Core).
