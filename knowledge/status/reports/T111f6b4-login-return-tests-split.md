# T111f6b-4: заглушки проверок возврата вынесены в LoginReturnTests.Helpers.cs

Дата: 2026-12-26

## Ход работы

- Бриф прочитан.
- Файл отчёта создан первым действием.
- Создан `tests/DanceLab.View.Tests/LoginReturnTests.Helpers.cs`: помощники класса LoginReturnTests (T111f6b-4), вложенные классы StubProfiles и StubHost перенесены слово в слово вместе с итоговыми комментариями; класс объявлен как `public partial class LoginReturnTests` без итогового комментария; using только предположительно нужные (другие файлы читать запрещено, точные пространства имён не проверить).
- В `LoginReturnTests.cs`: класс объявлен `public partial ... : IDisposable`, вложенные классы StubProfiles и StubHost удалены вместе с итоговыми комментариями, строка заголовка про копию StubHost заменена на указание на `LoginReturnTests.Helpers.cs`, из using убраны DanceLab.Core.Reconstruction и DanceLab.Core.Settings (TuningSettings и BodyMeasures жили только в StubHost). Четыре факта, конструктор, Dispose, поле root и помощник FlowLines не менялись.

## Итоги

- Строки кода (locfile.cjs): `LoginReturnTests.cs` 141 (лимит 200), `LoginReturnTests.Helpers.cs` 73 (лимит 200).
- Прогон класса: `bash /c/work/dancelab/.pm/copy_test.sh f6bw f6bwa view LoginReturn`: error lines in build: 0, build exit 0, `Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4` (журнал C:/work/dancelab/.pm/out/f6bwa_one.out).
- Прогон всех тестов окна: `bash /c/work/dancelab/.pm/copy_test.sh f6bw f6bwb view DanceLab`: error lines in build: 0, build exit 0, `Passed!  - Failed:     0, Passed:  2499, Skipped:     0, Total:  2499` (журнал C:/work/dancelab/.pm/out/f6bwb_one.out).
- `git status --short` + `git diff --stat`: изменён `tests/DanceLab.View.Tests/LoginReturnTests.cs` (2 вставки, 73 удаления), новый `tests/DanceLab.View.Tests/LoginReturnTests.Helpers.cs`; других изменений по коду нет, плюс файл этого отчёта (так и задумано брифом). Коммитов нет.

## Неверно или неточно

- Числа строк кода 141 и 73 отличаются от ожидания брифа «около 139» и «около 80» (142 и 8 строк разницы в счётчике); оба файла в пределах 200, факт переноса не меняется.
- Состав using в новом файле подобран по содержимому перенесённых классов без чтения других файлов (запрещено брифом): имена пространств взяты по типам (System, System.Collections.Generic, Core.Flow, Core.Play, Core.Profiles, Core.Reconstruction, Core.Settings, Player). Сборка проходит без ошибок и без предупреждений, но точная минимальность using не подтверждена.
- В основном файле убраны только Core.Reconstruction и Core.Settings; остальные using оставлены, у каждого есть пользователь в оставшемся коде (SessionJournal, PlayerFlow, PreGameScreen, Stage), но принадлежность пространствам проверена только сборкой.

## Пропущено

Нет: все пункты порядка работы выполнены (отчёт, перенос, обе проверки строк, два прогона, git-сверка).

## Добор T111f6b-4b (второй исполнитель)

Дата: 2026-12-26

### Сделано

- Сняты три строки using: в `tests/DanceLab.View.Tests/LoginReturnTests.cs` удалены `using DanceLab.Capture;` и `using DanceLab.Core.Play;`; в `tests/DanceLab.View.Tests/LoginReturnTests.Helpers.cs` удалена `using DanceLab.Core.Reconstruction;`. Других правок нет.
- Прогон класса: `bash /c/work/dancelab/.pm/copy_test.sh f6bw f6bwc view LoginReturn`: build: 0 Warning(s), 0 Error(s), build exit 0; строка прогона: `Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4, Duration: 15 ms - DanceLab.View.Tests.dll (net48)`, test exit 0.
- Прогон всех тестов окна: `bash /c/work/dancelab/.pm/copy_test.sh f6bw f6bwd view DanceLab`: build: 0 Warning(s), 0 Error(s), build exit 0; строка прогона: `Passed!  - Failed:     0, Passed:  2499, Skipped:     0, Total:  2499, Duration: 27 s - DanceLab.View.Tests.dll (net48)`, test exit 0.
- `git status --short`: ровно три записи, как ожидалось: ` M tests/DanceLab.View.Tests/LoginReturnTests.cs`, `?? knowledge/status/reports/T111f6b4-login-return-tests-split.md`, `?? tests/DanceLab.View.Tests/LoginReturnTests.Helpers.cs`. Коммитов нет.
- CS0246 не возник, строки using возвращать не потребовалось.

### Неверно или неточно

- Журнал `C:/work/dancelab/.pm/out/f6bwd_one.out` инструментом Read не прочитался («Unsupported or binary text encoding», файл, видимо, в UTF-16). Содержимое взято из вывода самого скрипта: сборка 0 ошибок и 0 предупреждений, строка `Passed!` с числами 2499 приведена выше дословно.

### Пропущено

Нет: все пункты порядка работы выполнены (чтение отчёта и обоих файлов, три удаления, оба прогона, git-сверка, этот раздел).


## Первый контур (ведущий, 03:03 мск)

- Повод: после T111f6b-3 файл `tests/DanceLab.View.Tests/LoginReturnTests.cs` стал 202 строки кода при пределе 200; при приёмке T111f6b-3 размер файла не пересчитывался (ошибка ведущего), превышение найдено итоговым замером счётчика.
- Сверка переноса: заглушки `StubProfiles` и `StubHost` в новом файле `LoginReturnTests.Helpers.cs` совпадают с прежними слово в слово (построчное сравнение, различий 0); четыре факта совпадают слово в слово (различий 0); в конструкторе, `Dispose` и помощнике `FlowLines` изменилось только объявление класса (`partial`).
- Директивы `using`: после выноса в основном файле остались `DanceLab.Capture` и `DanceLab.Core.Play` без пользователей, в файле помощников `DanceLab.Core.Reconstruction` без пользователей (проверено поиском имён типов этих пространств по обоим файлам). Сняты добором T111f6b-4b (второй исполнитель); сборка без ошибок подтвердила, что ни одна строка не нужна.
- Итоговые размеры по счётчику: `LoginReturnTests.cs` 139 строк кода (172 строки файла), `LoginReturnTests.Helpers.cs` 72 строки кода (88 строк файла). Числа 141 и 73 в отчёте первого исполнителя относятся к состоянию до снятия лишних директив; фраза о разнице в счётчике в разделе «Неверно или неточно» первого исполнителя неточна: разница с ожиданием брифа 2 и 7 строк, ожидание было оценкой ведущего.
- Проверки в копии: сборка без ошибок и предупреждений; класс `LoginReturnTests` 4 из 4; все тесты окна 2499 из 2499 (прогоны f6bwc и f6bwd). Журнал `f6bwd_one.out` у исполнителя инструментом Read не открылся; ведущий прочитал журнал: строки сборки и прогона соответствуют отчёту.
- Код игры не менялся. Способ для файла проверок тот же, что в разборах тестов T111f8u1, u3, u4, u6 (частичный класс, помощники в файле Helpers); для рабочих файлов правило прежнее: дробление на сущности, а не на части класса.
- Расход: два исполнителя, 15 и 10 вызовов (бюджет добора 9, превышение на один вызов), около 0,17 и 0,10 миллиона токенов.
