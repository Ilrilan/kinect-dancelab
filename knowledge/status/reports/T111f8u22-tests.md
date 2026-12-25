# T111f8u22: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/u22 (ветка u22)

## Ход работы

1. Файлы прочитаны целиком по одному разу. Группы:

`View/NoButtonTests.cs` (390 строк файла, 287 строк кода): 4 группы-сущности, каждая целиком свой класс:

- NoButtonTableTests, строки 23-83: 3 Fact, 0 Theory (частный помощник StepRowsHaveCancel едет с группой);
- NoButtonWindowTests, строки 85-169: 2 Fact, 0 Theory (помощники CreateWindowInGame, FindBackButton едут с группой);
- NoButtonPlayTests, строки 171-292: 2 Fact, 0 Theory (помощник CollectVisibleButtons едет с группой);
- NoButtonHeaderLayoutTests, строки 294-389: 1 Fact, 0 Theory (константы RootWidth/RootHeight и помощники Arrange, FindBack едут с группой).

Итого по файлу: 8 Fact, 0 Theory. Помощников, читаемых из двух и более групп, нет, поэтому файл View/NoButtonTests.Helpers.cs не создавался.

`View/MainWindowFlowWiringTests.cs` (398 строк файла, 298 строк кода): 1 сущность-коллекция + общий класс, разбитый по сценариям:

- MainWindowSerialCollection (сущность, определение коллекции), строки 26-32: 0 Fact, 0 Theory;
- Helpers (общие члены класса: поле root, конструктор, Dispose, ReadAll, ParseAll, CallPrivate, CreateWindowInGame, AttachJournal), строки 39-108: 0 Fact, 0 Theory;
- RegistrationActions (сценарий, тесты а и а2), строки 110-207: 2 Fact, 0 Theory;
- SceneSetupNod (сценарий, тест б), строки 209-250: 1 Fact, 0 Theory;
- CancelRows (сценарий, тесты в и г), строки 252-285: 2 Fact, 0 Theory;
- BackButton (сценарий, тесты д, е, ё, ж + помощник BackButtonOf, строки 287-372): 4 Fact, 0 Theory;
- VoiceYes (сценарий, тест з), строки 374-396: 1 Fact, 0 Theory.

Итого по файлу: 10 Fact, 0 Theory. Групп больше 200 строк кода нет, деления по сценарию сверх перечисленного не потребовалось.

2. Перенос выполнен скриптом `C:/work/dancelab-wt/u22/.pm/split_tests.cjs` (Node .cjs): исходник читается по строкам, новые файлы собираются из диапазонов строк; в объявлениях классов добавлено слово partial (5 строк: 24, 87, 173, 296 в NoButtonTests.cs и 37 в MainWindowFlowWiringTests.cs); в каждом новом файле повторены прежние директивы using и объявление namespace; заголовочный комментарий NoButtonTests.cs (строки 1-9) стоит в начале первого файла групп NoButtonTests.NoButtonTableTests.cs, заголовочный комментарий MainWindowFlowWiringTests.cs (строки 1-10) стоит в начале первого файла групп класса MainWindowFlowWiringTests.RegistrationActions.cs.

3. Сверка скрипта (VERIFY OK): каждая непустая строка исходника попала ровно в один новый файл; не попали слово в слово только 5 строк объявлений классов (изменены добавлением partial, разрешено брифом) и снятые пустые строки-разделители (6 пустых строк между группами в MainWindowFlowWiringTests.cs: 33, 109, 208, 251, 286, 373); в нескольких файлах повторяются только строки using, namespace и скобки (каркас, повторяемый в каждый файл по брифу: 11 строк в NoButtonTests.cs, 13 в MainWindowFlowWiringTests.cs). Строк содержания, не попавших никуда или попавших более одного раза, нет.

4. Исходные файлы NoButtonTests.cs и MainWindowFlowWiringTests.cs удалены (сами не держат помощников: общие члены переехали в MainWindowFlowWiringTests.Helpers.cs).

5. Внешних ссылок на разобранные классы в коде других файлов нет (только упоминания в комментариях «по образцу MainWindowFlowWiringTests»); состав Test-проекта не менялся, пересобирается тем же csproj.

## Сделано

Все новые файлы в `tests/DanceLab.View.Tests/`.

По NoButtonTests.cs (было 287 строк кода):

- NoButtonTests.NoButtonTableTests.cs: 56 строк кода, 3 Fact + 0 Theory
- NoButtonTests.NoButtonWindowTests.cs: 78 строк кода, 2 Fact + 0 Theory
- NoButtonTests.NoButtonPlayTests.cs: 99 строк кода, 2 Fact + 0 Theory
- NoButtonTests.NoButtonHeaderLayoutTests.cs: 90 строк кода, 1 Fact + 0 Theory

По MainWindowFlowWiringTests.cs (было 298 строк кода):

- MainWindowFlowWiringTests.MainWindowSerialCollection.cs: 18 строк кода, 0 Fact + 0 Theory
- MainWindowFlowWiringTests.RegistrationActions.cs: 104 строки кода, 2 Fact + 0 Theory
- MainWindowFlowWiringTests.Helpers.cs: 71 строка кода, 0 Fact + 0 Theory
- MainWindowFlowWiringTests.SceneSetupNod.cs: 49 строк кода, 1 Fact + 0 Theory
- MainWindowFlowWiringTests.CancelRows.cs: 43 строки кода, 2 Fact + 0 Theory
- MainWindowFlowWiringTests.BackButton.cs: 77 строк кода, 4 Fact + 0 Theory
- MainWindowFlowWiringTests.VoiceYes.cs: 35 строк кода, 1 Fact + 0 Theory

Сумма атрибутов Fact и Theory: до задачи NoButtonTests.cs 8 (8 Fact, 0 Theory), MainWindowFlowWiringTests.cs 10 (10 Fact, 0 Theory), всего 18; после задачи 8 + 10 = 18, совпало (Theory 0 и до, и после). Максимальный новый файл 104 строки кода, все не больше 200.

Прогон `bash /c/work/dancelab/.pm/copy_check.sh u22 T111f8u22`: build exit 0, ошибок 0 и предупреждений 0 (в проекте TreatWarningsAsErrors=true, поэтому отсутствие ошибок означает и отсутствие предупреждений); test exit 0. Строки Passed!:

- `Passed!  - Failed:     0, Passed:  1419, Skipped:     0, Total:  1419, Duration: 30 s - DanceLab.View.Tests.dll (net48)` (Total ровно 1419, как ожидал бриф)
- `Passed!  - Failed:     0, Passed:  1024, Skipped:     2, Total:  1026, Duration: 3 s - DanceLab.Core.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 1 s - DanceLab.Voice.Tests.dll (net48)`

## Неверно или неточно

Тексты тестов, помощники и комментарии перенесены слово в слово (скрипт по диапазонам строк, сверка в п. 3). Отличия от исходника только в каркасе, все в рамках разрешения брифа:

- 4 строки объявлений классов NoButtonTests.cs переписаны добавлением partial: NoButtonTests.NoButtonTableTests.cs:24, NoButtonTests.NoButtonWindowTests.cs:17, NoButtonTests.NoButtonPlayTests.cs:17, NoButtonTests.NoButtonHeaderLayoutTests.cs:17.
- Строка 37 MainWindowFlowWiringTests.cs переписана добавлением partial с сохранением `: IDisposable` только в первом файле групп: MainWindowFlowWiringTests.RegistrationActions.cs:29; в остальных частях класса строка объявления синтезирована без базового списка (частям частичного класса интерфейс достаточно указать один раз): MainWindowFlowWiringTests.Helpers.cs:16, MainWindowFlowWiringTests.SceneSetupNod.cs:16, MainWindowFlowWiringTests.CancelRows.cs:16, MainWindowFlowWiringTests.BackButton.cs:16, MainWindowFlowWiringTests.VoiceYes.cs:16.
- Синтезированы открывающие и закрывающие скобки класса и namespace там, где их нет в диапазонах источника (каркас каждой части).
- Атрибут `[Collection("MainWindowSerial")]` оставлен на одной части класса MainWindowFlowWiringTests (RegistrationActions.cs:28), как в исходнике; атрибуты `[Collection]`/`[CollectionDefinition]` и все документирующие комментарии классов стоят слово в слово.

## Пропущено

нет
